using System;
using System.Configuration;
using System.Web.Services.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Allows the user to programmatically access the <see langword="system.web" /> group of the configuration file. This class cannot be inherited.</summary>
	// Token: 0x0200075A RID: 1882
	public sealed class SystemWebSectionGroup : ConfigurationSectionGroup
	{
		/// <summary>Gets the <see langword="anonymousIdentification" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.AnonymousIdentificationSection" /> object.</returns>
		// Token: 0x17001A71 RID: 6769
		// (get) Token: 0x06005AAF RID: 23215 RVA: 0x0013B784 File Offset: 0x00139984
		[ConfigurationProperty("anonymousIdentification")]
		public AnonymousIdentificationSection AnonymousIdentification
		{
			get
			{
				return (AnonymousIdentificationSection)base.Sections["anonymousIdentification"];
			}
		}

		/// <summary>Gets the <see langword="authentication" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.AuthenticationSection" /> object.</returns>
		// Token: 0x17001A72 RID: 6770
		// (get) Token: 0x06005AB0 RID: 23216 RVA: 0x0013B79B File Offset: 0x0013999B
		[ConfigurationProperty("authentication")]
		public AuthenticationSection Authentication
		{
			get
			{
				return (AuthenticationSection)base.Sections["authentication"];
			}
		}

		/// <summary>Gets the <see langword="authorization" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.AuthorizationSection" /> object.</returns>
		// Token: 0x17001A73 RID: 6771
		// (get) Token: 0x06005AB1 RID: 23217 RVA: 0x0013B7B2 File Offset: 0x001399B2
		[ConfigurationProperty("authorization")]
		public AuthorizationSection Authorization
		{
			get
			{
				return (AuthorizationSection)base.Sections["authorization"];
			}
		}

		/// <summary>Gets the <see langword="browserCaps" /> section.</summary>
		/// <returns>The <see cref="T:System.Configuration.DefaultSection" /> object.</returns>
		// Token: 0x17001A74 RID: 6772
		// (get) Token: 0x06005AB2 RID: 23218 RVA: 0x0013B7C9 File Offset: 0x001399C9
		[ConfigurationProperty("browserCaps")]
		public DefaultSection BrowserCaps
		{
			get
			{
				return (DefaultSection)base.Sections["browserCaps"];
			}
		}

		/// <summary>Gets the <see langword="clientTarget" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.ClientTargetSection" /> object.</returns>
		// Token: 0x17001A75 RID: 6773
		// (get) Token: 0x06005AB3 RID: 23219 RVA: 0x0013B7E0 File Offset: 0x001399E0
		[ConfigurationProperty("clientTarget")]
		public ClientTargetSection ClientTarget
		{
			get
			{
				return (ClientTargetSection)base.Sections["clientTarget"];
			}
		}

		/// <summary>Gets the <see langword="compilation" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.CompilationSection" /> object.</returns>
		// Token: 0x17001A76 RID: 6774
		// (get) Token: 0x06005AB4 RID: 23220 RVA: 0x0013B7F7 File Offset: 0x001399F7
		[ConfigurationProperty("compilation")]
		public CompilationSection Compilation
		{
			get
			{
				return (CompilationSection)base.Sections["compilation"];
			}
		}

		/// <summary>Gets the <see langword="customErrors" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.CustomErrorsSection" /> object.</returns>
		// Token: 0x17001A77 RID: 6775
		// (get) Token: 0x06005AB5 RID: 23221 RVA: 0x0013B80E File Offset: 0x00139A0E
		[ConfigurationProperty("customErrors")]
		public CustomErrorsSection CustomErrors
		{
			get
			{
				return (CustomErrorsSection)base.Sections["customErrors"];
			}
		}

		/// <summary>Gets the <see langword="deployment" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.DeploymentSection" /> object.</returns>
		// Token: 0x17001A78 RID: 6776
		// (get) Token: 0x06005AB6 RID: 23222 RVA: 0x0013B825 File Offset: 0x00139A25
		[ConfigurationProperty("deployment")]
		public DeploymentSection Deployment
		{
			get
			{
				return (DeploymentSection)base.Sections["deployment"];
			}
		}

		/// <summary>Gets the <see langword="deviceFilters" /> section.</summary>
		/// <returns>The <see cref="T:System.Configuration.DefaultSection" /> object.</returns>
		// Token: 0x17001A79 RID: 6777
		// (get) Token: 0x06005AB7 RID: 23223 RVA: 0x0013B83C File Offset: 0x00139A3C
		[ConfigurationProperty("deviceFilters")]
		public DefaultSection DeviceFilters
		{
			get
			{
				return (DefaultSection)base.Sections["deviceFilters"];
			}
		}

		/// <summary>Gets the <see langword="FullTrustAssemblies" /> section of the configuration file. </summary>
		/// <returns>The <see langword="FullTrustAssemblies" /> section of the configuration file.</returns>
		// Token: 0x17001A7A RID: 6778
		// (get) Token: 0x06005AB8 RID: 23224 RVA: 0x0013B853 File Offset: 0x00139A53
		[ConfigurationProperty("fullTrustAssemblies")]
		public FullTrustAssembliesSection FullTrustAssemblies
		{
			get
			{
				return (FullTrustAssembliesSection)base.Sections["fullTrustAssemblies"];
			}
		}

		/// <summary>Gets the <see langword="globalization" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.GlobalizationSection" /> object.</returns>
		// Token: 0x17001A7B RID: 6779
		// (get) Token: 0x06005AB9 RID: 23225 RVA: 0x0013B86A File Offset: 0x00139A6A
		[ConfigurationProperty("globalization")]
		public GlobalizationSection Globalization
		{
			get
			{
				return (GlobalizationSection)base.Sections["globalization"];
			}
		}

		/// <summary>Gets the <see langword="healthMonitoring" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.HealthMonitoringSection" /> object.</returns>
		// Token: 0x17001A7C RID: 6780
		// (get) Token: 0x06005ABA RID: 23226 RVA: 0x0013B881 File Offset: 0x00139A81
		[ConfigurationProperty("healthMonitoring")]
		public HealthMonitoringSection HealthMonitoring
		{
			get
			{
				return (HealthMonitoringSection)base.Sections["healthMonitoring"];
			}
		}

		/// <summary>Gets the <see langword="hostingEnvironment" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.HostingEnvironmentSection" /> object refers to the <see langword="hostingEnvironment" /> section of the configuration file. </returns>
		// Token: 0x17001A7D RID: 6781
		// (get) Token: 0x06005ABB RID: 23227 RVA: 0x0013B898 File Offset: 0x00139A98
		[ConfigurationProperty("hostingEnvironment")]
		public HostingEnvironmentSection HostingEnvironment
		{
			get
			{
				return (HostingEnvironmentSection)base.Sections["hostingEnvironment"];
			}
		}

		/// <summary>Gets the <see langword="httpCookies" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.HttpCookiesSection" /> object.</returns>
		// Token: 0x17001A7E RID: 6782
		// (get) Token: 0x06005ABC RID: 23228 RVA: 0x0013B8AF File Offset: 0x00139AAF
		[ConfigurationProperty("httpCookies")]
		public HttpCookiesSection HttpCookies
		{
			get
			{
				return (HttpCookiesSection)base.Sections["httpCookies"];
			}
		}

		/// <summary>Gets the <see langword="httpHandlers" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.HttpHandlersSection" /> object.</returns>
		// Token: 0x17001A7F RID: 6783
		// (get) Token: 0x06005ABD RID: 23229 RVA: 0x0013B8C6 File Offset: 0x00139AC6
		[ConfigurationProperty("httpHandlers")]
		public HttpHandlersSection HttpHandlers
		{
			get
			{
				return (HttpHandlersSection)base.Sections["httpHandlers"];
			}
		}

		/// <summary>Gets the <see langword="httpModules" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.HttpModulesSection" /> object.</returns>
		// Token: 0x17001A80 RID: 6784
		// (get) Token: 0x06005ABE RID: 23230 RVA: 0x0013B8DD File Offset: 0x00139ADD
		[ConfigurationProperty("httpModules")]
		public HttpModulesSection HttpModules
		{
			get
			{
				return (HttpModulesSection)base.Sections["httpModules"];
			}
		}

		/// <summary>Gets the <see langword="httpRuntime" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.HttpRuntimeSection" /> object.</returns>
		// Token: 0x17001A81 RID: 6785
		// (get) Token: 0x06005ABF RID: 23231 RVA: 0x0013B8F4 File Offset: 0x00139AF4
		[ConfigurationProperty("httpRuntime")]
		public HttpRuntimeSection HttpRuntime
		{
			get
			{
				return (HttpRuntimeSection)base.Sections["httpRuntime"];
			}
		}

		/// <summary>Gets the <see langword="identity" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.IdentitySection" /> object.</returns>
		// Token: 0x17001A82 RID: 6786
		// (get) Token: 0x06005AC0 RID: 23232 RVA: 0x0013B90B File Offset: 0x00139B0B
		[ConfigurationProperty("identity")]
		public IdentitySection Identity
		{
			get
			{
				return (IdentitySection)base.Sections["identity"];
			}
		}

		/// <summary>Gets the <see langword="machineKey" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.MachineKeySection" /> object.</returns>
		// Token: 0x17001A83 RID: 6787
		// (get) Token: 0x06005AC1 RID: 23233 RVA: 0x0013B922 File Offset: 0x00139B22
		[ConfigurationProperty("machineKey")]
		public MachineKeySection MachineKey
		{
			get
			{
				return (MachineKeySection)base.Sections["machineKey"];
			}
		}

		/// <summary>Gets the <see langword="membership" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.MembershipSection" /> object.</returns>
		// Token: 0x17001A84 RID: 6788
		// (get) Token: 0x06005AC2 RID: 23234 RVA: 0x0013B939 File Offset: 0x00139B39
		[ConfigurationProperty("membership")]
		public MembershipSection Membership
		{
			get
			{
				return (MembershipSection)base.Sections["membership"];
			}
		}

		/// <summary>Gets the <see langword="mobileControls" /> section.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationSection" /> object refers to the <see langword="mobileControls" /> section of the configuration file.</returns>
		// Token: 0x17001A85 RID: 6789
		// (get) Token: 0x06005AC3 RID: 23235 RVA: 0x0013B950 File Offset: 0x00139B50
		[ConfigurationProperty("mobileControls")]
		[Obsolete("System.Web.Mobile.dll is obsolete.")]
		public ConfigurationSection MobileControls
		{
			get
			{
				return base.Sections["mobileControls"];
			}
		}

		/// <summary>Gets the <see langword="pages" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.PagesSection" /> object.</returns>
		// Token: 0x17001A86 RID: 6790
		// (get) Token: 0x06005AC4 RID: 23236 RVA: 0x0013B962 File Offset: 0x00139B62
		[ConfigurationProperty("pages")]
		public PagesSection Pages
		{
			get
			{
				return (PagesSection)base.Sections["pages"];
			}
		}

		/// <summary>Gets the <see langword="PartialTrustVisibleAssemblies" /> section of the configuration file. </summary>
		/// <returns>The <see langword="PartialTrustVisibleAssemblies" /> section of the configuration file.</returns>
		// Token: 0x17001A87 RID: 6791
		// (get) Token: 0x06005AC5 RID: 23237 RVA: 0x0013B979 File Offset: 0x00139B79
		[ConfigurationProperty("partialTrustVisibleAssemblies")]
		public PartialTrustVisibleAssembliesSection PartialTrustVisibleAssemblies
		{
			get
			{
				return (PartialTrustVisibleAssembliesSection)base.Sections["partialTrustVisibleAssemblies"];
			}
		}

		/// <summary>Gets the <see langword="processModel" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.ProcessModelSection" /> object.</returns>
		// Token: 0x17001A88 RID: 6792
		// (get) Token: 0x06005AC6 RID: 23238 RVA: 0x0013B990 File Offset: 0x00139B90
		[ConfigurationProperty("processModel")]
		public ProcessModelSection ProcessModel
		{
			get
			{
				return (ProcessModelSection)base.Sections["processModel"];
			}
		}

		/// <summary>Gets the <see langword="profile" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.ProfileSection" /> object.</returns>
		// Token: 0x17001A89 RID: 6793
		// (get) Token: 0x06005AC7 RID: 23239 RVA: 0x0013B9A7 File Offset: 0x00139BA7
		[ConfigurationProperty("profile")]
		public ProfileSection Profile
		{
			get
			{
				return (ProfileSection)base.Sections["profile"];
			}
		}

		/// <summary>Gets the <see langword="protocols" /> section.</summary>
		/// <returns>The <see cref="T:System.Configuration.DefaultSection" /> object refers to the <see langword="protocols" /> section of the configuration file. </returns>
		// Token: 0x17001A8A RID: 6794
		// (get) Token: 0x06005AC8 RID: 23240 RVA: 0x0013B9BE File Offset: 0x00139BBE
		[ConfigurationProperty("protocols")]
		public DefaultSection Protocols
		{
			get
			{
				return (DefaultSection)base.Sections["protocols"];
			}
		}

		/// <summary>Gets the <see langword="roleManager" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.RoleManagerSection" /> object.</returns>
		// Token: 0x17001A8B RID: 6795
		// (get) Token: 0x06005AC9 RID: 23241 RVA: 0x0013B9D5 File Offset: 0x00139BD5
		[ConfigurationProperty("roleManager")]
		public RoleManagerSection RoleManager
		{
			get
			{
				return (RoleManagerSection)base.Sections["roleManager"];
			}
		}

		/// <summary>Gets the <see langword="securityPolicy" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.SecurityPolicySection" /> object.</returns>
		// Token: 0x17001A8C RID: 6796
		// (get) Token: 0x06005ACA RID: 23242 RVA: 0x0013B9EC File Offset: 0x00139BEC
		[ConfigurationProperty("securityPolicy")]
		public SecurityPolicySection SecurityPolicy
		{
			get
			{
				return (SecurityPolicySection)base.Sections["securityPolicy"];
			}
		}

		/// <summary>Gets the <see langword="sessionState" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.SessionStateSection" /> object.</returns>
		// Token: 0x17001A8D RID: 6797
		// (get) Token: 0x06005ACB RID: 23243 RVA: 0x0013BA03 File Offset: 0x00139C03
		[ConfigurationProperty("sessionState")]
		public SessionStateSection SessionState
		{
			get
			{
				return (SessionStateSection)base.Sections["sessionState"];
			}
		}

		/// <summary>Gets the <see langword="siteMap" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.SiteMapSection" /> object.</returns>
		// Token: 0x17001A8E RID: 6798
		// (get) Token: 0x06005ACC RID: 23244 RVA: 0x0013BA1A File Offset: 0x00139C1A
		[ConfigurationProperty("siteMap")]
		public SiteMapSection SiteMap
		{
			get
			{
				return (SiteMapSection)base.Sections["siteMap"];
			}
		}

		/// <summary>Gets the <see langword="trace" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.TraceSection" /> object.</returns>
		// Token: 0x17001A8F RID: 6799
		// (get) Token: 0x06005ACD RID: 23245 RVA: 0x0013BA31 File Offset: 0x00139C31
		[ConfigurationProperty("trace")]
		public TraceSection Trace
		{
			get
			{
				return (TraceSection)base.Sections["trace"];
			}
		}

		/// <summary>Gets the <see langword="trust" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.TrustSection" /> object.</returns>
		// Token: 0x17001A90 RID: 6800
		// (get) Token: 0x06005ACE RID: 23246 RVA: 0x0013BA48 File Offset: 0x00139C48
		[ConfigurationProperty("trust")]
		public TrustSection Trust
		{
			get
			{
				return (TrustSection)base.Sections["trust"];
			}
		}

		/// <summary>Gets the <see langword="urlMappings" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.UrlMappingsSection" /> object refers to the <see langword="urlMappings" /> section of the configuration file. </returns>
		// Token: 0x17001A91 RID: 6801
		// (get) Token: 0x06005ACF RID: 23247 RVA: 0x0013BA5F File Offset: 0x00139C5F
		[ConfigurationProperty("urlMappings")]
		public UrlMappingsSection UrlMappings
		{
			get
			{
				return (UrlMappingsSection)base.Sections["urlMappings"];
			}
		}

		/// <summary>Gets the <see langword="webControls" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.WebControlsSection" /> object refers to the <see langword="webControls" /> section of the configuration file. </returns>
		// Token: 0x17001A92 RID: 6802
		// (get) Token: 0x06005AD0 RID: 23248 RVA: 0x0013BA76 File Offset: 0x00139C76
		[ConfigurationProperty("webControls")]
		public WebControlsSection WebControls
		{
			get
			{
				return (WebControlsSection)base.Sections["webControls"];
			}
		}

		/// <summary>Gets the <see langword="webParts" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.WebPartsSection" /> object refers to the <see langword="webParts" /> section of the configuration file.</returns>
		// Token: 0x17001A93 RID: 6803
		// (get) Token: 0x06005AD1 RID: 23249 RVA: 0x0013BA8D File Offset: 0x00139C8D
		[ConfigurationProperty("webParts")]
		public WebPartsSection WebParts
		{
			get
			{
				return (WebPartsSection)base.Sections["WebParts"];
			}
		}

		/// <summary>Gets the <see langword="webServices" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Configuration.WebServicesSection" /> object refers to the <see langword="webServices" /> section of the configuration file.</returns>
		// Token: 0x17001A94 RID: 6804
		// (get) Token: 0x06005AD2 RID: 23250 RVA: 0x0013BAA4 File Offset: 0x00139CA4
		[ConfigurationProperty("webServices")]
		public WebServicesSection WebServices
		{
			get
			{
				return (WebServicesSection)base.Sections["webServices"];
			}
		}

		/// <summary>Gets the <see langword="xhtmlConformance" /> section.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.XhtmlConformanceSection" /> object refers to the <see langword="xhtmlConformance" /> section of the configuration file. </returns>
		// Token: 0x17001A95 RID: 6805
		// (get) Token: 0x06005AD3 RID: 23251 RVA: 0x0013BABB File Offset: 0x00139CBB
		[ConfigurationProperty("xhtmlConformance")]
		public XhtmlConformanceSection XhtmlConformance
		{
			get
			{
				return (XhtmlConformanceSection)base.Sections["xhtmlConformance"];
			}
		}
	}
}
