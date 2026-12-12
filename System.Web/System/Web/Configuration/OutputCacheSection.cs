using System;
using System.Configuration;
using System.Security.Permissions;
using System.Web.Caching;

namespace System.Web.Configuration
{
	/// <summary>Configures the output cache for a Web application. This class cannot be inherited.</summary>
	// Token: 0x02000720 RID: 1824
	public sealed class OutputCacheSection : ConfigurationSection
	{
		// Token: 0x060057D4 RID: 22484 RVA: 0x001333F4 File Offset: 0x001315F4
		static OutputCacheSection()
		{
			OutputCacheSection._properties.Add(OutputCacheSection._propEnableOutputCache);
			OutputCacheSection._properties.Add(OutputCacheSection._propEnableFragmentCache);
			OutputCacheSection._properties.Add(OutputCacheSection._propSendCacheControlHeader);
			OutputCacheSection._properties.Add(OutputCacheSection._propOmitVaryStar);
			OutputCacheSection._properties.Add(OutputCacheSection._propEnableKernelCacheForVaryByStar);
			OutputCacheSection._properties.Add(OutputCacheSection._propDefaultProviderName);
			OutputCacheSection._properties.Add(OutputCacheSection._propProviders);
		}

		// Token: 0x17001953 RID: 6483
		// (get) Token: 0x060057D6 RID: 22486 RVA: 0x00133554 File Offset: 0x00131754
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return OutputCacheSection._properties;
			}
		}

		/// <summary>Gets or sets a value indicating whether the output cache is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if the output cache is enabled; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001954 RID: 6484
		// (get) Token: 0x060057D7 RID: 22487 RVA: 0x0013355B File Offset: 0x0013175B
		// (set) Token: 0x060057D8 RID: 22488 RVA: 0x00133588 File Offset: 0x00131788
		[ConfigurationProperty("enableOutputCache", DefaultValue = true)]
		public bool EnableOutputCache
		{
			get
			{
				if (!this.enableOutputCacheCached)
				{
					this.enableOutputCache = (bool)base[OutputCacheSection._propEnableOutputCache];
					this.enableOutputCacheCached = true;
				}
				return this.enableOutputCache;
			}
			set
			{
				base[OutputCacheSection._propEnableOutputCache] = value;
				this.enableOutputCache = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the fragment cache is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if the fragment cache is enabled; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001955 RID: 6485
		// (get) Token: 0x060057D9 RID: 22489 RVA: 0x001335A2 File Offset: 0x001317A2
		// (set) Token: 0x060057DA RID: 22490 RVA: 0x001335B4 File Offset: 0x001317B4
		[ConfigurationProperty("enableFragmentCache", DefaultValue = true)]
		public bool EnableFragmentCache
		{
			get
			{
				return (bool)base[OutputCacheSection._propEnableFragmentCache];
			}
			set
			{
				base[OutputCacheSection._propEnableFragmentCache] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see langword="cache-control:private" /> header is sent by the output cache module by default.</summary>
		/// <returns>
		///     <see langword="true" /> if the sending of <see langword="cache-control:private" /> header is enabled; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001956 RID: 6486
		// (get) Token: 0x060057DB RID: 22491 RVA: 0x001335C7 File Offset: 0x001317C7
		// (set) Token: 0x060057DC RID: 22492 RVA: 0x001335F4 File Offset: 0x001317F4
		[ConfigurationProperty("sendCacheControlHeader", DefaultValue = true)]
		public bool SendCacheControlHeader
		{
			get
			{
				if (!this.sendCacheControlHeaderCached)
				{
					this.sendCacheControlHeaderCache = (bool)base[OutputCacheSection._propSendCacheControlHeader];
					this.sendCacheControlHeaderCached = true;
				}
				return this.sendCacheControlHeaderCache;
			}
			set
			{
				base[OutputCacheSection._propSendCacheControlHeader] = value;
				this.sendCacheControlHeaderCache = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see langword="vary" /> header is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see langword="vary" /> header is enabled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17001957 RID: 6487
		// (get) Token: 0x060057DD RID: 22493 RVA: 0x0013360E File Offset: 0x0013180E
		// (set) Token: 0x060057DE RID: 22494 RVA: 0x0013363B File Offset: 0x0013183B
		[ConfigurationProperty("omitVaryStar", DefaultValue = false)]
		public bool OmitVaryStar
		{
			get
			{
				if (!this.omitVaryStarCached)
				{
					this.omitVaryStar = (bool)base[OutputCacheSection._propOmitVaryStar];
					this.omitVaryStarCached = true;
				}
				return this.omitVaryStar;
			}
			set
			{
				base[OutputCacheSection._propOmitVaryStar] = value;
				this.omitVaryStar = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether kernel caching is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if kernel caching is enabled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17001958 RID: 6488
		// (get) Token: 0x060057DF RID: 22495 RVA: 0x00133655 File Offset: 0x00131855
		// (set) Token: 0x060057E0 RID: 22496 RVA: 0x00133682 File Offset: 0x00131882
		[ConfigurationProperty("enableKernelCacheForVaryByStar", DefaultValue = false)]
		public bool EnableKernelCacheForVaryByStar
		{
			get
			{
				if (!this.enableKernelCacheForVaryByStarCached)
				{
					this.enableKernelCacheForVaryByStar = (bool)base[OutputCacheSection._propEnableKernelCacheForVaryByStar];
					this.enableKernelCacheForVaryByStarCached = true;
				}
				return this.enableKernelCacheForVaryByStar;
			}
			set
			{
				base[OutputCacheSection._propEnableKernelCacheForVaryByStar] = value;
				this.enableKernelCacheForVaryByStar = value;
			}
		}

		/// <summary>Gets or sets the name of the ASP.NET default output-cache provider that is stored in the <see cref="T:System.Web.Configuration.OutputCacheSection" /> element of a configuration file.</summary>
		/// <returns>The name of the default provider.</returns>
		// Token: 0x17001959 RID: 6489
		// (get) Token: 0x060057E1 RID: 22497 RVA: 0x0013369C File Offset: 0x0013189C
		// (set) Token: 0x060057E2 RID: 22498 RVA: 0x001336AE File Offset: 0x001318AE
		[ConfigurationProperty("defaultProvider", DefaultValue = "AspNetInternalProvider")]
		[StringValidator(MinLength = 1)]
		public string DefaultProviderName
		{
			get
			{
				return (string)base[OutputCacheSection._propDefaultProviderName];
			}
			set
			{
				base[OutputCacheSection._propDefaultProviderName] = value;
			}
		}

		/// <summary>Gets or sets the collection of output-cache providers that are stored in the <see cref="T:System.Web.Configuration.OutputCacheSection" /> element of a configuration file. </summary>
		/// <returns>The collection of providers.</returns>
		// Token: 0x1700195A RID: 6490
		// (get) Token: 0x060057E3 RID: 22499 RVA: 0x001336BC File Offset: 0x001318BC
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base[OutputCacheSection._propProviders];
			}
		}

		// Token: 0x060057E4 RID: 22500 RVA: 0x001336D0 File Offset: 0x001318D0
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		internal OutputCacheProviderCollection CreateProviderCollection()
		{
			ProviderSettingsCollection providers = this.Providers;
			if (providers == null || providers.Count == 0)
			{
				return null;
			}
			OutputCacheProviderCollection outputCacheProviderCollection = new OutputCacheProviderCollection();
			ProvidersHelper.InstantiateProviders(providers, outputCacheProviderCollection, typeof(OutputCacheProvider));
			outputCacheProviderCollection.SetReadOnly();
			return outputCacheProviderCollection;
		}

		// Token: 0x060057E5 RID: 22501 RVA: 0x00133710 File Offset: 0x00131910
		internal OutputCacheProvider GetDefaultProvider(OutputCacheProviderCollection providers)
		{
			string defaultProviderName = this.DefaultProviderName;
			if (defaultProviderName == "AspNetInternalProvider")
			{
				return null;
			}
			OutputCacheProvider outputCacheProvider = ((providers == null) ? null : providers[defaultProviderName]);
			if (outputCacheProvider == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("Def_provider_not_found"), base.ElementInformation.Properties["defaultProvider"].Source, base.ElementInformation.Properties["defaultProvider"].LineNumber);
			}
			return outputCacheProvider;
		}

		// Token: 0x04002EA1 RID: 11937
		internal const bool DefaultOmitVaryStar = false;

		// Token: 0x04002EA2 RID: 11938
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002EA3 RID: 11939
		private static readonly ConfigurationProperty _propEnableOutputCache = new ConfigurationProperty("enableOutputCache", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002EA4 RID: 11940
		private static readonly ConfigurationProperty _propEnableFragmentCache = new ConfigurationProperty("enableFragmentCache", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002EA5 RID: 11941
		private static readonly ConfigurationProperty _propSendCacheControlHeader = new ConfigurationProperty("sendCacheControlHeader", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002EA6 RID: 11942
		private static readonly ConfigurationProperty _propOmitVaryStar = new ConfigurationProperty("omitVaryStar", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002EA7 RID: 11943
		private static readonly ConfigurationProperty _propEnableKernelCacheForVaryByStar = new ConfigurationProperty("enableKernelCacheForVaryByStar", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002EA8 RID: 11944
		private static readonly ConfigurationProperty _propDefaultProviderName = new ConfigurationProperty("defaultProvider", typeof(string), "AspNetInternalProvider", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002EA9 RID: 11945
		private static readonly ConfigurationProperty _propProviders = new ConfigurationProperty("providers", typeof(ProviderSettingsCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002EAA RID: 11946
		private bool sendCacheControlHeaderCached;

		// Token: 0x04002EAB RID: 11947
		private bool sendCacheControlHeaderCache;

		// Token: 0x04002EAC RID: 11948
		private bool omitVaryStarCached;

		// Token: 0x04002EAD RID: 11949
		private bool omitVaryStar;

		// Token: 0x04002EAE RID: 11950
		private bool enableKernelCacheForVaryByStarCached;

		// Token: 0x04002EAF RID: 11951
		private bool enableKernelCacheForVaryByStar;

		// Token: 0x04002EB0 RID: 11952
		private bool enableOutputCacheCached;

		// Token: 0x04002EB1 RID: 11953
		private bool enableOutputCache;
	}
}
