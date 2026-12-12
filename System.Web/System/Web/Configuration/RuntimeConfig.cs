using System;
using System.Collections;
using System.Configuration;
using System.Configuration.Internal;
using System.Net.Configuration;
using System.Security.Permissions;
using System.Web.Hosting;

namespace System.Web.Configuration
{
	// Token: 0x0200074C RID: 1868
	internal class RuntimeConfig
	{
		// Token: 0x060059EA RID: 23018 RVA: 0x00139A48 File Offset: 0x00137C48
		internal static RuntimeConfig GetConfig()
		{
			if (!HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return RuntimeConfig.GetClientRuntimeConfig();
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				return RuntimeConfig.GetConfig(httpContext);
			}
			return RuntimeConfig.GetAppConfig();
		}

		// Token: 0x060059EB RID: 23019 RVA: 0x00139A77 File Offset: 0x00137C77
		internal static RuntimeConfig GetConfig(HttpContext context)
		{
			if (!HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return RuntimeConfig.GetClientRuntimeConfig();
			}
			return context.GetRuntimeConfig();
		}

		// Token: 0x060059EC RID: 23020 RVA: 0x00139A8C File Offset: 0x00137C8C
		internal static RuntimeConfig GetConfig(HttpContext context, VirtualPath path)
		{
			if (!HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return RuntimeConfig.GetClientRuntimeConfig();
			}
			return context.GetRuntimeConfig(path);
		}

		// Token: 0x060059ED RID: 23021 RVA: 0x00139AA2 File Offset: 0x00137CA2
		internal static RuntimeConfig GetConfig(string path)
		{
			return RuntimeConfig.GetConfig(VirtualPath.CreateNonRelativeAllowNull(path));
		}

		// Token: 0x060059EE RID: 23022 RVA: 0x00139AAF File Offset: 0x00137CAF
		internal static RuntimeConfig GetConfig(VirtualPath path)
		{
			if (!HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return RuntimeConfig.GetClientRuntimeConfig();
			}
			return CachedPathData.GetVirtualPathData(path, true).RuntimeConfig;
		}

		// Token: 0x060059EF RID: 23023 RVA: 0x00139ACA File Offset: 0x00137CCA
		internal static RuntimeConfig GetAppConfig()
		{
			if (!HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return RuntimeConfig.GetClientRuntimeConfig();
			}
			return CachedPathData.GetApplicationPathData().RuntimeConfig;
		}

		// Token: 0x060059F0 RID: 23024 RVA: 0x00139AE3 File Offset: 0x00137CE3
		internal static RuntimeConfig GetRootWebConfig()
		{
			if (!HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return RuntimeConfig.GetClientRuntimeConfig();
			}
			return CachedPathData.GetRootWebPathData().RuntimeConfig;
		}

		// Token: 0x060059F1 RID: 23025 RVA: 0x00139AFC File Offset: 0x00137CFC
		internal static RuntimeConfig GetMachineConfig()
		{
			if (!HttpConfigurationSystem.UseHttpConfigurationSystem)
			{
				return RuntimeConfig.GetClientRuntimeConfig();
			}
			return CachedPathData.GetMachinePathData().RuntimeConfig;
		}

		// Token: 0x060059F2 RID: 23026 RVA: 0x00139B18 File Offset: 0x00137D18
		internal static RuntimeConfig GetLKGConfig(HttpContext context)
		{
			RuntimeConfig runtimeConfig = null;
			bool flag = false;
			try
			{
				runtimeConfig = RuntimeConfig.GetConfig(context);
				flag = true;
			}
			catch
			{
			}
			if (!flag)
			{
				runtimeConfig = RuntimeConfig.GetLKGRuntimeConfig(context.Request.FilePathObject);
			}
			return runtimeConfig.RuntimeConfigLKG;
		}

		// Token: 0x060059F3 RID: 23027 RVA: 0x00139B64 File Offset: 0x00137D64
		internal static RuntimeConfig GetAppLKGConfig()
		{
			RuntimeConfig runtimeConfig = null;
			bool flag = false;
			try
			{
				runtimeConfig = RuntimeConfig.GetAppConfig();
				flag = true;
			}
			catch
			{
			}
			if (!flag)
			{
				runtimeConfig = RuntimeConfig.GetLKGRuntimeConfig(global::System.Web.Hosting.HostingEnvironment.ApplicationVirtualPathObject);
			}
			return runtimeConfig.RuntimeConfigLKG;
		}

		// Token: 0x17001A08 RID: 6664
		// (get) Token: 0x060059F4 RID: 23028 RVA: 0x00139BA8 File Offset: 0x00137DA8
		internal ConnectionStringsSection ConnectionStrings
		{
			get
			{
				return (ConnectionStringsSection)this.GetSection("connectionStrings", typeof(ConnectionStringsSection), RuntimeConfig.ResultsIndex.ConnectionStrings);
			}
		}

		// Token: 0x17001A09 RID: 6665
		// (get) Token: 0x060059F5 RID: 23029 RVA: 0x00139BC5 File Offset: 0x00137DC5
		internal SmtpSection Smtp
		{
			get
			{
				return (SmtpSection)this.GetSection("system.net/mailSettings/smtp", typeof(SmtpSection));
			}
		}

		// Token: 0x17001A0A RID: 6666
		// (get) Token: 0x060059F6 RID: 23030 RVA: 0x00139BE1 File Offset: 0x00137DE1
		internal AnonymousIdentificationSection AnonymousIdentification
		{
			get
			{
				return (AnonymousIdentificationSection)this.GetSection("system.web/anonymousIdentification", typeof(AnonymousIdentificationSection));
			}
		}

		// Token: 0x17001A0B RID: 6667
		// (get) Token: 0x060059F7 RID: 23031 RVA: 0x00139BFD File Offset: 0x00137DFD
		internal ProtocolsSection Protocols
		{
			get
			{
				return (ProtocolsSection)this.GetSection("system.web/protocols", typeof(ProtocolsSection));
			}
		}

		// Token: 0x17001A0C RID: 6668
		// (get) Token: 0x060059F8 RID: 23032 RVA: 0x00139C19 File Offset: 0x00137E19
		internal AuthenticationSection Authentication
		{
			get
			{
				return (AuthenticationSection)this.GetSection("system.web/authentication", typeof(AuthenticationSection), RuntimeConfig.ResultsIndex.Authentication);
			}
		}

		// Token: 0x17001A0D RID: 6669
		// (get) Token: 0x060059F9 RID: 23033 RVA: 0x00139C36 File Offset: 0x00137E36
		internal AuthorizationSection Authorization
		{
			get
			{
				return (AuthorizationSection)this.GetSection("system.web/authorization", typeof(AuthorizationSection), RuntimeConfig.ResultsIndex.Authorization);
			}
		}

		// Token: 0x17001A0E RID: 6670
		// (get) Token: 0x060059FA RID: 23034 RVA: 0x00139C53 File Offset: 0x00137E53
		internal HttpCapabilitiesDefaultProvider BrowserCaps
		{
			get
			{
				return (HttpCapabilitiesDefaultProvider)this.GetHandlerSection("system.web/browserCaps", typeof(HttpCapabilitiesDefaultProvider), RuntimeConfig.ResultsIndex.BrowserCaps);
			}
		}

		// Token: 0x17001A0F RID: 6671
		// (get) Token: 0x060059FB RID: 23035 RVA: 0x00139C70 File Offset: 0x00137E70
		internal ClientTargetSection ClientTarget
		{
			get
			{
				return (ClientTargetSection)this.GetSection("system.web/clientTarget", typeof(ClientTargetSection), RuntimeConfig.ResultsIndex.ClientTarget);
			}
		}

		// Token: 0x17001A10 RID: 6672
		// (get) Token: 0x060059FC RID: 23036 RVA: 0x00139C8D File Offset: 0x00137E8D
		internal CompilationSection Compilation
		{
			get
			{
				return (CompilationSection)this.GetSection("system.web/compilation", typeof(CompilationSection), RuntimeConfig.ResultsIndex.Compilation);
			}
		}

		// Token: 0x17001A11 RID: 6673
		// (get) Token: 0x060059FD RID: 23037 RVA: 0x00139CAA File Offset: 0x00137EAA
		internal CustomErrorsSection CustomErrors
		{
			get
			{
				return (CustomErrorsSection)this.GetSection("system.web/customErrors", typeof(CustomErrorsSection));
			}
		}

		// Token: 0x17001A12 RID: 6674
		// (get) Token: 0x060059FE RID: 23038 RVA: 0x00139CC6 File Offset: 0x00137EC6
		internal GlobalizationSection Globalization
		{
			get
			{
				return (GlobalizationSection)this.GetSection("system.web/globalization", typeof(GlobalizationSection), RuntimeConfig.ResultsIndex.Globalization);
			}
		}

		// Token: 0x17001A13 RID: 6675
		// (get) Token: 0x060059FF RID: 23039 RVA: 0x00139CE3 File Offset: 0x00137EE3
		internal DeploymentSection Deployment
		{
			get
			{
				return (DeploymentSection)this.GetSection("system.web/deployment", typeof(DeploymentSection));
			}
		}

		// Token: 0x17001A14 RID: 6676
		// (get) Token: 0x06005A00 RID: 23040 RVA: 0x00139CFF File Offset: 0x00137EFF
		internal FullTrustAssembliesSection FullTrustAssemblies
		{
			get
			{
				return (FullTrustAssembliesSection)this.GetSection("system.web/fullTrustAssemblies", typeof(FullTrustAssembliesSection));
			}
		}

		// Token: 0x17001A15 RID: 6677
		// (get) Token: 0x06005A01 RID: 23041 RVA: 0x00139D1B File Offset: 0x00137F1B
		internal HealthMonitoringSection HealthMonitoring
		{
			get
			{
				return (HealthMonitoringSection)this.GetSection("system.web/healthMonitoring", typeof(HealthMonitoringSection));
			}
		}

		// Token: 0x17001A16 RID: 6678
		// (get) Token: 0x06005A02 RID: 23042 RVA: 0x00139D37 File Offset: 0x00137F37
		internal HostingEnvironmentSection HostingEnvironment
		{
			get
			{
				return (HostingEnvironmentSection)this.GetSection("system.web/hostingEnvironment", typeof(HostingEnvironmentSection));
			}
		}

		// Token: 0x17001A17 RID: 6679
		// (get) Token: 0x06005A03 RID: 23043 RVA: 0x00139D53 File Offset: 0x00137F53
		internal HttpCookiesSection HttpCookies
		{
			get
			{
				return (HttpCookiesSection)this.GetSection("system.web/httpCookies", typeof(HttpCookiesSection), RuntimeConfig.ResultsIndex.HttpCookies);
			}
		}

		// Token: 0x17001A18 RID: 6680
		// (get) Token: 0x06005A04 RID: 23044 RVA: 0x00139D70 File Offset: 0x00137F70
		internal HttpHandlersSection HttpHandlers
		{
			get
			{
				return (HttpHandlersSection)this.GetSection("system.web/httpHandlers", typeof(HttpHandlersSection), RuntimeConfig.ResultsIndex.HttpHandlers);
			}
		}

		// Token: 0x17001A19 RID: 6681
		// (get) Token: 0x06005A05 RID: 23045 RVA: 0x00139D8E File Offset: 0x00137F8E
		internal HttpModulesSection HttpModules
		{
			get
			{
				return (HttpModulesSection)this.GetSection("system.web/httpModules", typeof(HttpModulesSection), RuntimeConfig.ResultsIndex.HttpModules);
			}
		}

		// Token: 0x17001A1A RID: 6682
		// (get) Token: 0x06005A06 RID: 23046 RVA: 0x00139DAC File Offset: 0x00137FAC
		internal HttpRuntimeSection HttpRuntime
		{
			get
			{
				return (HttpRuntimeSection)this.GetSection("system.web/httpRuntime", typeof(HttpRuntimeSection), RuntimeConfig.ResultsIndex.HttpRuntime);
			}
		}

		// Token: 0x17001A1B RID: 6683
		// (get) Token: 0x06005A07 RID: 23047 RVA: 0x00139DCA File Offset: 0x00137FCA
		internal IdentitySection Identity
		{
			get
			{
				return (IdentitySection)this.GetSection("system.web/identity", typeof(IdentitySection), RuntimeConfig.ResultsIndex.Identity);
			}
		}

		// Token: 0x17001A1C RID: 6684
		// (get) Token: 0x06005A08 RID: 23048 RVA: 0x00139DE8 File Offset: 0x00137FE8
		internal MachineKeySection MachineKey
		{
			get
			{
				return (MachineKeySection)this.GetSection("system.web/machineKey", typeof(MachineKeySection), RuntimeConfig.ResultsIndex.MachineKey);
			}
		}

		// Token: 0x17001A1D RID: 6685
		// (get) Token: 0x06005A09 RID: 23049 RVA: 0x00139E06 File Offset: 0x00138006
		internal MembershipSection Membership
		{
			get
			{
				return (MembershipSection)this.GetSection("system.web/membership", typeof(MembershipSection), RuntimeConfig.ResultsIndex.Membership);
			}
		}

		// Token: 0x17001A1E RID: 6686
		// (get) Token: 0x06005A0A RID: 23050 RVA: 0x00139E24 File Offset: 0x00138024
		internal PagesSection Pages
		{
			get
			{
				return (PagesSection)this.GetSection("system.web/pages", typeof(PagesSection), RuntimeConfig.ResultsIndex.Pages);
			}
		}

		// Token: 0x17001A1F RID: 6687
		// (get) Token: 0x06005A0B RID: 23051 RVA: 0x00139E42 File Offset: 0x00138042
		internal PartialTrustVisibleAssembliesSection PartialTrustVisibleAssemblies
		{
			get
			{
				return (PartialTrustVisibleAssembliesSection)this.GetSection("system.web/partialTrustVisibleAssemblies", typeof(PartialTrustVisibleAssembliesSection));
			}
		}

		// Token: 0x17001A20 RID: 6688
		// (get) Token: 0x06005A0C RID: 23052 RVA: 0x00139E5E File Offset: 0x0013805E
		internal ProcessModelSection ProcessModel
		{
			get
			{
				return (ProcessModelSection)this.GetSection("system.web/processModel", typeof(ProcessModelSection));
			}
		}

		// Token: 0x17001A21 RID: 6689
		// (get) Token: 0x06005A0D RID: 23053 RVA: 0x00139E7A File Offset: 0x0013807A
		internal ProfileSection Profile
		{
			get
			{
				return (ProfileSection)this.GetSection("system.web/profile", typeof(ProfileSection), RuntimeConfig.ResultsIndex.Profile);
			}
		}

		// Token: 0x17001A22 RID: 6690
		// (get) Token: 0x06005A0E RID: 23054 RVA: 0x00139E98 File Offset: 0x00138098
		internal RoleManagerSection RoleManager
		{
			get
			{
				return (RoleManagerSection)this.GetSection("system.web/roleManager", typeof(RoleManagerSection));
			}
		}

		// Token: 0x17001A23 RID: 6691
		// (get) Token: 0x06005A0F RID: 23055 RVA: 0x00139EB4 File Offset: 0x001380B4
		internal SecurityPolicySection SecurityPolicy
		{
			get
			{
				return (SecurityPolicySection)this.GetSection("system.web/securityPolicy", typeof(SecurityPolicySection));
			}
		}

		// Token: 0x17001A24 RID: 6692
		// (get) Token: 0x06005A10 RID: 23056 RVA: 0x00139ED0 File Offset: 0x001380D0
		internal SessionPageStateSection SessionPageState
		{
			get
			{
				return (SessionPageStateSection)this.GetSection("system.web/sessionPageState", typeof(SessionPageStateSection), RuntimeConfig.ResultsIndex.SessionPageState);
			}
		}

		// Token: 0x17001A25 RID: 6693
		// (get) Token: 0x06005A11 RID: 23057 RVA: 0x00139EEE File Offset: 0x001380EE
		internal SessionStateSection SessionState
		{
			get
			{
				return (SessionStateSection)this.GetSection("system.web/sessionState", typeof(SessionStateSection));
			}
		}

		// Token: 0x17001A26 RID: 6694
		// (get) Token: 0x06005A12 RID: 23058 RVA: 0x00139F0A File Offset: 0x0013810A
		internal SiteMapSection SiteMap
		{
			get
			{
				return (SiteMapSection)this.GetSection("system.web/siteMap", typeof(SiteMapSection));
			}
		}

		// Token: 0x17001A27 RID: 6695
		// (get) Token: 0x06005A13 RID: 23059 RVA: 0x00139F26 File Offset: 0x00138126
		internal TraceSection Trace
		{
			get
			{
				return (TraceSection)this.GetSection("system.web/trace", typeof(TraceSection));
			}
		}

		// Token: 0x17001A28 RID: 6696
		// (get) Token: 0x06005A14 RID: 23060 RVA: 0x00139F42 File Offset: 0x00138142
		internal TrustSection Trust
		{
			get
			{
				return (TrustSection)this.GetSection("system.web/trust", typeof(TrustSection));
			}
		}

		// Token: 0x17001A29 RID: 6697
		// (get) Token: 0x06005A15 RID: 23061 RVA: 0x00139F5E File Offset: 0x0013815E
		internal UrlMappingsSection UrlMappings
		{
			get
			{
				return (UrlMappingsSection)this.GetSection("system.web/urlMappings", typeof(UrlMappingsSection), RuntimeConfig.ResultsIndex.UrlMappings);
			}
		}

		// Token: 0x17001A2A RID: 6698
		// (get) Token: 0x06005A16 RID: 23062 RVA: 0x00139F7C File Offset: 0x0013817C
		internal Hashtable WebControls
		{
			get
			{
				return (Hashtable)this.GetSection("system.web/webControls", typeof(Hashtable), RuntimeConfig.ResultsIndex.WebControls);
			}
		}

		// Token: 0x17001A2B RID: 6699
		// (get) Token: 0x06005A17 RID: 23063 RVA: 0x00139F9A File Offset: 0x0013819A
		internal WebPartsSection WebParts
		{
			get
			{
				return (WebPartsSection)this.GetSection("system.web/webParts", typeof(WebPartsSection), RuntimeConfig.ResultsIndex.WebParts);
			}
		}

		// Token: 0x17001A2C RID: 6700
		// (get) Token: 0x06005A18 RID: 23064 RVA: 0x00139FB8 File Offset: 0x001381B8
		internal XhtmlConformanceSection XhtmlConformance
		{
			get
			{
				return (XhtmlConformanceSection)this.GetSection("system.web/xhtmlConformance", typeof(XhtmlConformanceSection), RuntimeConfig.ResultsIndex.XhtmlConformance);
			}
		}

		// Token: 0x17001A2D RID: 6701
		// (get) Token: 0x06005A19 RID: 23065 RVA: 0x00139FD6 File Offset: 0x001381D6
		internal CacheSection Cache
		{
			get
			{
				return (CacheSection)this.GetSection("system.web/caching/cache", typeof(CacheSection));
			}
		}

		// Token: 0x17001A2E RID: 6702
		// (get) Token: 0x06005A1A RID: 23066 RVA: 0x00139FF2 File Offset: 0x001381F2
		internal OutputCacheSection OutputCache
		{
			get
			{
				return (OutputCacheSection)this.GetSection("system.web/caching/outputCache", typeof(OutputCacheSection), RuntimeConfig.ResultsIndex.OutputCache);
			}
		}

		// Token: 0x17001A2F RID: 6703
		// (get) Token: 0x06005A1B RID: 23067 RVA: 0x0013A010 File Offset: 0x00138210
		internal OutputCacheSettingsSection OutputCacheSettings
		{
			get
			{
				return (OutputCacheSettingsSection)this.GetSection("system.web/caching/outputCacheSettings", typeof(OutputCacheSettingsSection), RuntimeConfig.ResultsIndex.OutputCacheSettings);
			}
		}

		// Token: 0x17001A30 RID: 6704
		// (get) Token: 0x06005A1C RID: 23068 RVA: 0x0013A02E File Offset: 0x0013822E
		internal SqlCacheDependencySection SqlCacheDependency
		{
			get
			{
				return (SqlCacheDependencySection)this.GetSection("system.web/caching/sqlCacheDependency", typeof(SqlCacheDependencySection));
			}
		}

		// Token: 0x17001A31 RID: 6705
		// (get) Token: 0x06005A1D RID: 23069 RVA: 0x0013A04A File Offset: 0x0013824A
		// (set) Token: 0x06005A1E RID: 23070 RVA: 0x0013A052 File Offset: 0x00138252
		internal bool IgnoreConfigErrors { get; set; }

		// Token: 0x06005A1F RID: 23071 RVA: 0x0013A05B File Offset: 0x0013825B
		static RuntimeConfig()
		{
			RuntimeConfig.GetErrorRuntimeConfig();
		}

		// Token: 0x06005A20 RID: 23072 RVA: 0x0013A06D File Offset: 0x0013826D
		internal RuntimeConfig(IInternalConfigRecord configRecord)
			: this(configRecord, false)
		{
		}

		// Token: 0x06005A21 RID: 23073 RVA: 0x0013A078 File Offset: 0x00138278
		protected RuntimeConfig(IInternalConfigRecord configRecord, bool permitNull)
		{
			this._configRecord = configRecord;
			this._permitNull = permitNull;
			this._results = new object[24];
			for (int i = 0; i < this._results.Length; i++)
			{
				this._results[i] = RuntimeConfig.s_unevaluatedResult;
			}
		}

		// Token: 0x17001A32 RID: 6706
		// (get) Token: 0x06005A22 RID: 23074 RVA: 0x0013A0C8 File Offset: 0x001382C8
		private RuntimeConfigLKG RuntimeConfigLKG
		{
			get
			{
				if (this._runtimeConfigLKG == null)
				{
					lock (this)
					{
						if (this._runtimeConfigLKG == null)
						{
							this._runtimeConfigLKG = new RuntimeConfigLKG(this._configRecord);
						}
					}
				}
				return this._runtimeConfigLKG;
			}
		}

		// Token: 0x17001A33 RID: 6707
		// (get) Token: 0x06005A23 RID: 23075 RVA: 0x0013A124 File Offset: 0x00138324
		internal IInternalConfigRecord ConfigRecord
		{
			get
			{
				return this._configRecord;
			}
		}

		// Token: 0x06005A24 RID: 23076 RVA: 0x0013A12C File Offset: 0x0013832C
		private static RuntimeConfig GetClientRuntimeConfig()
		{
			if (RuntimeConfig.s_clientRuntimeConfig == null)
			{
				RuntimeConfig.s_clientRuntimeConfig = new ClientRuntimeConfig();
			}
			return RuntimeConfig.s_clientRuntimeConfig;
		}

		// Token: 0x06005A25 RID: 23077 RVA: 0x0013A144 File Offset: 0x00138344
		private static RuntimeConfig GetNullRuntimeConfig()
		{
			if (RuntimeConfig.s_nullRuntimeConfig == null)
			{
				RuntimeConfig.s_nullRuntimeConfig = new NullRuntimeConfig();
			}
			return RuntimeConfig.s_nullRuntimeConfig;
		}

		// Token: 0x06005A26 RID: 23078 RVA: 0x0013A15C File Offset: 0x0013835C
		internal static RuntimeConfig GetErrorRuntimeConfig()
		{
			if (RuntimeConfig.s_errorRuntimeConfig == null)
			{
				RuntimeConfig.s_errorRuntimeConfig = new ErrorRuntimeConfig();
			}
			return RuntimeConfig.s_errorRuntimeConfig;
		}

		// Token: 0x06005A27 RID: 23079 RVA: 0x0013A174 File Offset: 0x00138374
		[ConfigurationPermission(SecurityAction.Assert, Unrestricted = true)]
		protected virtual object GetSectionObject(string sectionName)
		{
			return this._configRecord.GetSection(sectionName);
		}

		// Token: 0x06005A28 RID: 23080 RVA: 0x0013A184 File Offset: 0x00138384
		private object GetHandlerSection(string sectionName, Type type, RuntimeConfig.ResultsIndex index)
		{
			object obj = this._results[(int)index];
			if (obj != RuntimeConfig.s_unevaluatedResult)
			{
				return obj;
			}
			obj = this.GetSectionObject(sectionName);
			if (obj != null && obj.GetType() != type)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_unable_to_get_section", new object[] { sectionName }));
			}
			if (index != RuntimeConfig.ResultsIndex.UNUSED)
			{
				this._results[(int)index] = obj;
			}
			return obj;
		}

		// Token: 0x06005A29 RID: 23081 RVA: 0x0013A1E4 File Offset: 0x001383E4
		private object GetSection(string sectionName, Type type)
		{
			return this.GetSection(sectionName, type, RuntimeConfig.ResultsIndex.UNUSED);
		}

		// Token: 0x06005A2A RID: 23082 RVA: 0x0013A1F0 File Offset: 0x001383F0
		private object GetSection(string sectionName, Type type, RuntimeConfig.ResultsIndex index)
		{
			object obj = this._results[(int)index];
			if (obj != RuntimeConfig.s_unevaluatedResult)
			{
				return obj;
			}
			try
			{
				obj = this.GetSectionObject(sectionName);
			}
			catch (ConfigurationErrorsException obj2) when (this.IgnoreConfigErrors)
			{
				return null;
			}
			if (obj == null)
			{
				if (!this._permitNull)
				{
					throw new ConfigurationErrorsException(SR.GetString("Config_unable_to_get_section", new object[] { sectionName }));
				}
			}
			else if (obj.GetType() != type)
			{
				throw new ConfigurationErrorsException(SR.GetString("Config_unable_to_get_section", new object[] { sectionName }));
			}
			if (index != RuntimeConfig.ResultsIndex.UNUSED)
			{
				this._results[(int)index] = obj;
			}
			return obj;
		}

		// Token: 0x06005A2B RID: 23083 RVA: 0x0013A2A4 File Offset: 0x001384A4
		private static RuntimeConfig GetLKGRuntimeConfig(VirtualPath path)
		{
			try
			{
				path = path.Parent;
				goto IL_0029;
			}
			catch
			{
				path = global::System.Web.Hosting.HostingEnvironment.ApplicationVirtualPathObject;
				goto IL_0029;
			}
			IL_0014:
			try
			{
				return RuntimeConfig.GetConfig(path);
			}
			catch
			{
				path = path.Parent;
			}
			IL_0029:
			if (!(path != null))
			{
				try
				{
					return RuntimeConfig.GetRootWebConfig();
				}
				catch
				{
				}
				try
				{
					return RuntimeConfig.GetMachineConfig();
				}
				catch
				{
				}
				return RuntimeConfig.GetNullRuntimeConfig();
			}
			goto IL_0014;
		}

		// Token: 0x04002FB9 RID: 12217
		private static RuntimeConfig s_clientRuntimeConfig;

		// Token: 0x04002FBA RID: 12218
		private static RuntimeConfig s_nullRuntimeConfig;

		// Token: 0x04002FBB RID: 12219
		private static RuntimeConfig s_errorRuntimeConfig;

		// Token: 0x04002FBC RID: 12220
		private static object s_unevaluatedResult = new object();

		// Token: 0x04002FBD RID: 12221
		private object[] _results;

		// Token: 0x04002FBE RID: 12222
		private RuntimeConfigLKG _runtimeConfigLKG;

		// Token: 0x04002FBF RID: 12223
		protected IInternalConfigRecord _configRecord;

		// Token: 0x04002FC0 RID: 12224
		private bool _permitNull;

		// Token: 0x02000A47 RID: 2631
		internal enum ResultsIndex
		{
			// Token: 0x04003B11 RID: 15121
			UNUSED,
			// Token: 0x04003B12 RID: 15122
			Authentication,
			// Token: 0x04003B13 RID: 15123
			Authorization,
			// Token: 0x04003B14 RID: 15124
			BrowserCaps,
			// Token: 0x04003B15 RID: 15125
			ClientTarget,
			// Token: 0x04003B16 RID: 15126
			Compilation,
			// Token: 0x04003B17 RID: 15127
			ConnectionStrings,
			// Token: 0x04003B18 RID: 15128
			Globalization,
			// Token: 0x04003B19 RID: 15129
			HttpCookies,
			// Token: 0x04003B1A RID: 15130
			HttpHandlers,
			// Token: 0x04003B1B RID: 15131
			HttpModules,
			// Token: 0x04003B1C RID: 15132
			HttpRuntime,
			// Token: 0x04003B1D RID: 15133
			Identity,
			// Token: 0x04003B1E RID: 15134
			MachineKey,
			// Token: 0x04003B1F RID: 15135
			Membership,
			// Token: 0x04003B20 RID: 15136
			OutputCache,
			// Token: 0x04003B21 RID: 15137
			OutputCacheSettings,
			// Token: 0x04003B22 RID: 15138
			Pages,
			// Token: 0x04003B23 RID: 15139
			Profile,
			// Token: 0x04003B24 RID: 15140
			SessionPageState,
			// Token: 0x04003B25 RID: 15141
			WebControls,
			// Token: 0x04003B26 RID: 15142
			WebParts,
			// Token: 0x04003B27 RID: 15143
			UrlMappings,
			// Token: 0x04003B28 RID: 15144
			XhtmlConformance,
			// Token: 0x04003B29 RID: 15145
			SIZE
		}
	}
}
