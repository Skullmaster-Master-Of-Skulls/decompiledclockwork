using System;
using System.Web.Configuration;

namespace System.Web
{
	/// <summary>The <see cref="T:System.Web.SiteMap" /> class is an in-memory representation of the navigation structure for a site, which is provided by one or more site map providers. This class cannot be inherited. </summary>
	// Token: 0x020000F2 RID: 242
	public static class SiteMap
	{
		/// <summary>Gets a <see cref="T:System.Web.SiteMapNode" /> control that represents the currently requested page.</summary>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> instance that represents the currently requested page; otherwise, <see langword="null" />, if no representative node exists in the site map information. </returns>
		/// <exception cref="T:System.InvalidOperationException">The site map feature is not enabled.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The default provider specified in the configuration does not exist.</exception>
		/// <exception cref="T:System.Web.HttpException">The feature is supported only when running in Low trust or higher.</exception>
		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06000E7E RID: 3710 RVA: 0x00029694 File Offset: 0x00027894
		public static SiteMapNode CurrentNode
		{
			get
			{
				return SiteMap.Provider.CurrentNode;
			}
		}

		/// <summary>Gets a Boolean value indicating if a site map provider is specified in the Web.config file and if the site map provider is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if a site map provider is configured and enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x000296A0 File Offset: 0x000278A0
		public static bool Enabled
		{
			get
			{
				if (!SiteMap._configEnabledEvaluated)
				{
					SiteMapSection siteMap = RuntimeConfig.GetAppConfig().SiteMap;
					SiteMap._enabled = siteMap != null && siteMap.Enabled;
					SiteMap._configEnabledEvaluated = true;
				}
				return SiteMap._enabled;
			}
		}

		/// <summary>Gets the default <see cref="T:System.Web.SiteMapProvider" /> object for the current site map.</summary>
		/// <returns>The default site map provider for the <see cref="T:System.Web.SiteMap" />. </returns>
		/// <exception cref="T:System.InvalidOperationException">The site map feature is not enabled.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The default provider specified in the configuration does not exist.</exception>
		/// <exception cref="T:System.Web.HttpException">The feature is supported only when running in Low trust or higher.</exception>
		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06000E80 RID: 3712 RVA: 0x000296DB File Offset: 0x000278DB
		public static SiteMapProvider Provider
		{
			get
			{
				SiteMap.Initialize();
				return SiteMap._provider;
			}
		}

		/// <summary>Gets a read-only collection of named <see cref="T:System.Web.SiteMapProvider" /> objects that are available to the <see cref="T:System.Web.SiteMap" /> class.</summary>
		/// <returns>A <see cref="T:System.Web.SiteMapProviderCollection" /> of named <see cref="T:System.Web.SiteMapProvider" /> objects.</returns>
		/// <exception cref="T:System.InvalidOperationException">The site map feature is not enabled.</exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The default provider specified in the configuration does not exist.</exception>
		/// <exception cref="T:System.Web.HttpException">The feature is supported only when running in Low trust or higher.</exception>
		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06000E81 RID: 3713 RVA: 0x000296E7 File Offset: 0x000278E7
		public static SiteMapProviderCollection Providers
		{
			get
			{
				SiteMap.Initialize();
				return SiteMap._providers;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.SiteMapNode" /> object that represents the top-level page of the navigation structure for the site.</summary>
		/// <returns>A <see cref="T:System.Web.SiteMapNode" /> that represents the top-level page of the site's navigation structure; otherwise, <see langword="null" />, if security trimming is enabled and the node cannot be returned to the current user.</returns>
		/// <exception cref="T:System.InvalidOperationException">The site map feature is not enabled.- or -The <see cref="P:System.Web.SiteMap.RootNode" /> resolves to <see langword="null" />, which occurs if security trimming is enabled and the root node is not visible to the current user. </exception>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">The default provider specified in the configuration does not exist.</exception>
		/// <exception cref="T:System.Web.HttpException">The feature is supported only when running in Low trust or higher.</exception>
		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06000E82 RID: 3714 RVA: 0x000296F4 File Offset: 0x000278F4
		public static SiteMapNode RootNode
		{
			get
			{
				SiteMapProvider rootProvider = SiteMap.Provider.RootProvider;
				SiteMapNode rootNode = rootProvider.RootNode;
				if (rootNode == null)
				{
					string name = rootProvider.Name;
					throw new InvalidOperationException(SR.GetString("SiteMapProvider_Invalid_RootNode", new object[] { name }));
				}
				return rootNode;
			}
		}

		/// <summary>Occurs when the <see cref="P:System.Web.SiteMap.CurrentNode" /> property is accessed. </summary>
		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06000E83 RID: 3715 RVA: 0x00029738 File Offset: 0x00027938
		// (remove) Token: 0x06000E84 RID: 3716 RVA: 0x00029745 File Offset: 0x00027945
		public static event SiteMapResolveEventHandler SiteMapResolve
		{
			add
			{
				SiteMap.Provider.SiteMapResolve += value;
			}
			remove
			{
				SiteMap.Provider.SiteMapResolve -= value;
			}
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x00029754 File Offset: 0x00027954
		private static void Initialize()
		{
			if (SiteMap._providers != null)
			{
				return;
			}
			HttpRuntime.CheckAspNetHostingPermission(AspNetHostingPermissionLevel.Low, "Feature_not_supported_at_this_level");
			object lockObject = SiteMap._lockObject;
			lock (lockObject)
			{
				if (SiteMap._providers == null)
				{
					SiteMapSection siteMap = RuntimeConfig.GetAppConfig().SiteMap;
					if (siteMap == null)
					{
						SiteMap._providers = new SiteMapProviderCollection();
					}
					else
					{
						if (!siteMap.Enabled)
						{
							throw new InvalidOperationException(SR.GetString("SiteMap_feature_disabled", new object[] { "system.web/siteMap" }));
						}
						siteMap.ValidateDefaultProvider();
						SiteMap._providers = siteMap.ProvidersInternal;
						SiteMap._provider = SiteMap._providers[siteMap.DefaultProvider];
						SiteMap._providers.SetReadOnly();
					}
				}
			}
		}

		// Token: 0x040005A1 RID: 1441
		internal const string SectionName = "system.web/siteMap";

		// Token: 0x040005A2 RID: 1442
		private static SiteMapProviderCollection _providers;

		// Token: 0x040005A3 RID: 1443
		private static SiteMapProvider _provider;

		// Token: 0x040005A4 RID: 1444
		private static object _lockObject = new object();

		// Token: 0x040005A5 RID: 1445
		private static bool _configEnabledEvaluated;

		// Token: 0x040005A6 RID: 1446
		private static bool _enabled;
	}
}
