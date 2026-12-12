using System;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Represents the configuration section for Web proxy server usage. This class cannot be inherited.</summary>
	// Token: 0x0200032F RID: 815
	public sealed class DefaultProxySection : ConfigurationSection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.DefaultProxySection" /> class.</summary>
		// Token: 0x06001D20 RID: 7456 RVA: 0x0008AC2C File Offset: 0x00088E2C
		public DefaultProxySection()
		{
			this.properties.Add(this.bypasslist);
			this.properties.Add(this.module);
			this.properties.Add(this.proxy);
			this.properties.Add(this.enabled);
			this.properties.Add(this.useDefaultCredentials);
		}

		// Token: 0x06001D21 RID: 7457 RVA: 0x0008AD38 File Offset: 0x00088F38
		protected override void PostDeserialize()
		{
			if (base.EvaluationContext.IsMachineLevel)
			{
				return;
			}
			try
			{
				ExceptionHelper.WebPermissionUnrestricted.Demand();
			}
			catch (Exception ex)
			{
				throw new ConfigurationErrorsException(SR.GetString("net_config_section_permission", new object[] { "defaultProxy" }), ex);
			}
		}

		/// <summary>Gets the collection of resources that are not obtained using the Web proxy server.</summary>
		/// <returns>A <see cref="T:System.Net.Configuration.BypassElementCollection" /> that contains the addresses of resources that bypass the Web proxy server.</returns>
		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06001D22 RID: 7458 RVA: 0x0008AD90 File Offset: 0x00088F90
		[ConfigurationProperty("bypasslist")]
		public BypassElementCollection BypassList
		{
			get
			{
				return (BypassElementCollection)base[this.bypasslist];
			}
		}

		/// <summary>Gets the type information for a custom Web proxy implementation.</summary>
		/// <returns>The type information for a custom Web proxy implementation.</returns>
		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06001D23 RID: 7459 RVA: 0x0008ADA3 File Offset: 0x00088FA3
		[ConfigurationProperty("module")]
		public ModuleElement Module
		{
			get
			{
				return (ModuleElement)base[this.module];
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06001D24 RID: 7460 RVA: 0x0008ADB6 File Offset: 0x00088FB6
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		/// <summary>Gets the URI that identifies the Web proxy server to use.</summary>
		/// <returns>The URI that identifies the Web proxy server.</returns>
		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06001D25 RID: 7461 RVA: 0x0008ADBE File Offset: 0x00088FBE
		[ConfigurationProperty("proxy")]
		public ProxyElement Proxy
		{
			get
			{
				return (ProxyElement)base[this.proxy];
			}
		}

		/// <summary>Gets or sets whether a Web proxy is used.</summary>
		/// <returns>
		///   <see langword="true" /> if a Web proxy will be used; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06001D26 RID: 7462 RVA: 0x0008ADD1 File Offset: 0x00088FD1
		// (set) Token: 0x06001D27 RID: 7463 RVA: 0x0008ADE4 File Offset: 0x00088FE4
		[ConfigurationProperty("enabled", DefaultValue = true)]
		public bool Enabled
		{
			get
			{
				return (bool)base[this.enabled];
			}
			set
			{
				base[this.enabled] = value;
			}
		}

		/// <summary>Gets or sets whether default credentials are to be used to access a Web proxy server.</summary>
		/// <returns>
		///   <see langword="true" /> if default credentials are to be used; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06001D28 RID: 7464 RVA: 0x0008ADF8 File Offset: 0x00088FF8
		// (set) Token: 0x06001D29 RID: 7465 RVA: 0x0008AE0B File Offset: 0x0008900B
		[ConfigurationProperty("useDefaultCredentials", DefaultValue = false)]
		public bool UseDefaultCredentials
		{
			get
			{
				return (bool)base[this.useDefaultCredentials];
			}
			set
			{
				base[this.useDefaultCredentials] = value;
			}
		}

		// Token: 0x06001D2A RID: 7466 RVA: 0x0008AE20 File Offset: 0x00089020
		protected override void Reset(ConfigurationElement parentElement)
		{
			DefaultProxySection defaultProxySection = new DefaultProxySection();
			defaultProxySection.InitializeDefault();
			base.Reset(defaultProxySection);
		}

		// Token: 0x04001C11 RID: 7185
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C12 RID: 7186
		private readonly ConfigurationProperty bypasslist = new ConfigurationProperty("bypasslist", typeof(BypassElementCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C13 RID: 7187
		private readonly ConfigurationProperty module = new ConfigurationProperty("module", typeof(ModuleElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C14 RID: 7188
		private readonly ConfigurationProperty proxy = new ConfigurationProperty("proxy", typeof(ProxyElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C15 RID: 7189
		private readonly ConfigurationProperty enabled = new ConfigurationProperty("enabled", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04001C16 RID: 7190
		private readonly ConfigurationProperty useDefaultCredentials = new ConfigurationProperty("useDefaultCredentials", typeof(bool), false, ConfigurationPropertyOptions.None);
	}
}
