using System;
using System.Configuration;
using System.Threading;
using System.Web;
using Microsoft.Web.Services3.Diagnostics.Configuration;
using Microsoft.Web.Services3.Messaging.Configuration;
using Microsoft.Web.Services3.Referral.Configuration;
using Microsoft.Web.Services3.Security.Configuration;

namespace Microsoft.Web.Services3.Configuration
{
	// Token: 0x0200006A RID: 106
	public sealed class WebServicesConfiguration : ConfigurationSection
	{
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x0000EF00 File Offset: 0x0000DF00
		private static WebServicesConfiguration Current
		{
			get
			{
				if (WebServicesConfiguration._configuration == null)
				{
					lock (WebServicesConfiguration._configurationLock)
					{
						if (WebServicesConfiguration._configuration == null)
						{
							WebServicesConfiguration webServicesConfiguration = null;
							if (WebServicesConfiguration._configurationException == null)
							{
								if (Interlocked.CompareExchange(ref WebServicesConfiguration._recursionGuard, 1, 0) > 0)
								{
									throw new ConfigurationErrorsException(SR.GetString("WSE018"));
								}
								try
								{
									if (Thread.GetDomain().GetData(".appDomain") != null)
									{
										HttpContext httpContext = HttpContext.Current;
										if (httpContext != null)
										{
											webServicesConfiguration = (WebServicesConfiguration)httpContext.GetSection("microsoft.web.services3");
										}
									}
									if (webServicesConfiguration == null)
									{
										webServicesConfiguration = (WebServicesConfiguration)ConfigurationManager.GetSection("microsoft.web.services3");
									}
									goto IL_00B5;
								}
								catch (Exception ex)
								{
									WebServicesConfiguration._configurationException = ex;
									throw new ConfigurationErrorsException(SR.GetString("WSE032"), ex);
								}
								goto IL_00A0;
								IL_00B5:
								if (webServicesConfiguration == null)
								{
									webServicesConfiguration = new WebServicesConfiguration();
								}
								WebServicesConfiguration._configuration = webServicesConfiguration;
								if (Interlocked.CompareExchange(ref WebServicesConfiguration._recursionGuard, 2, 1) != 1)
								{
									throw new ConfigurationErrorsException(SR.GetString("WSE1500"));
								}
								goto IL_00E3;
							}
							IL_00A0:
							throw new ConfigurationErrorsException(SR.GetString("WSE032"), WebServicesConfiguration._configurationException);
						}
						IL_00E3:;
					}
				}
				return WebServicesConfiguration._configuration;
			}
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0000F01C File Offset: 0x0000E01C
		public WebServicesConfiguration()
		{
			this._properties.Add(this._diagnosticsConfiguration);
			this._properties.Add(this._referralConfiguration);
			this._properties.Add(this._securityConfiguration);
			this._properties.Add(this._policyConfiguration);
			this._properties.Add(this._tokenIssuerConfiguration);
			this._properties.Add(this._messagingConfiguration);
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x0000F148 File Offset: 0x0000E148
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0000F150 File Offset: 0x0000E150
		private static void Initialize()
		{
			WebServicesConfiguration webServicesConfiguration = WebServicesConfiguration.Current;
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x0000F158 File Offset: 0x0000E158
		public static DiagnosticsConfiguration DiagnosticsConfiguration
		{
			get
			{
				WebServicesConfiguration.Initialize();
				return (DiagnosticsConfiguration)WebServicesConfiguration._configuration[WebServicesConfiguration._configuration._diagnosticsConfiguration];
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0000F178 File Offset: 0x0000E178
		internal static bool IsInitialized()
		{
			return Interlocked.CompareExchange(ref WebServicesConfiguration._recursionGuard, 2, 2) == 2;
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x0000F189 File Offset: 0x0000E189
		public static MessagingConfiguration MessagingConfiguration
		{
			get
			{
				WebServicesConfiguration.Initialize();
				return (MessagingConfiguration)WebServicesConfiguration._configuration[WebServicesConfiguration._configuration._messagingConfiguration];
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060003CA RID: 970 RVA: 0x0000F1A9 File Offset: 0x0000E1A9
		public static PolicyConfiguration PolicyConfiguration
		{
			get
			{
				WebServicesConfiguration.Initialize();
				return (PolicyConfiguration)WebServicesConfiguration._configuration[WebServicesConfiguration._configuration._policyConfiguration];
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060003CB RID: 971 RVA: 0x0000F1C9 File Offset: 0x0000E1C9
		public static ReferralConfiguration ReferralConfiguration
		{
			get
			{
				WebServicesConfiguration.Initialize();
				return (ReferralConfiguration)WebServicesConfiguration._configuration[WebServicesConfiguration._configuration._referralConfiguration];
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060003CC RID: 972 RVA: 0x0000F1E9 File Offset: 0x0000E1E9
		public static SecurityConfiguration SecurityConfiguration
		{
			get
			{
				WebServicesConfiguration.Initialize();
				return (SecurityConfiguration)WebServicesConfiguration._configuration[WebServicesConfiguration._configuration._securityConfiguration];
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060003CD RID: 973 RVA: 0x0000F209 File Offset: 0x0000E209
		public static TokenIssuerConfiguration TokenIssuerConfiguration
		{
			get
			{
				WebServicesConfiguration.Initialize();
				return (TokenIssuerConfiguration)WebServicesConfiguration._configuration[WebServicesConfiguration._configuration._tokenIssuerConfiguration];
			}
		}

		// Token: 0x04000403 RID: 1027
		private const string SectionName = "microsoft.web.services3";

		// Token: 0x04000404 RID: 1028
		private ConfigurationProperty _diagnosticsConfiguration = new ConfigurationProperty("diagnostics", typeof(DiagnosticsConfiguration), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000405 RID: 1029
		private ConfigurationProperty _referralConfiguration = new ConfigurationProperty("referral", typeof(ReferralConfiguration), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000406 RID: 1030
		private ConfigurationProperty _securityConfiguration = new ConfigurationProperty("security", typeof(SecurityConfiguration), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000407 RID: 1031
		private ConfigurationProperty _policyConfiguration = new ConfigurationProperty("policy", typeof(PolicyConfiguration), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000408 RID: 1032
		private ConfigurationProperty _tokenIssuerConfiguration = new ConfigurationProperty("tokenIssuer", typeof(TokenIssuerConfiguration), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000409 RID: 1033
		private ConfigurationProperty _messagingConfiguration = new ConfigurationProperty("messaging", typeof(MessagingConfiguration), null, ConfigurationPropertyOptions.None);

		// Token: 0x0400040A RID: 1034
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x0400040B RID: 1035
		private static WebServicesConfiguration _configuration = null;

		// Token: 0x0400040C RID: 1036
		private static Exception _configurationException = null;

		// Token: 0x0400040D RID: 1037
		private static object _configurationLock = new object();

		// Token: 0x0400040E RID: 1038
		private static int _recursionGuard = 0;
	}
}
