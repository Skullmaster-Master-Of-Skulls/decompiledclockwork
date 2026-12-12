using System;
using System.Configuration;
using System.Web.Services.Configuration;

namespace Microsoft.Web.Services3.Configuration
{
	// Token: 0x02000069 RID: 105
	internal sealed class SysWebServicesConfiguration
	{
		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x0000EE30 File Offset: 0x0000DE30
		internal static WebServiceProtocols EnabledProtocols
		{
			get
			{
				if (SysWebServicesConfiguration._protocols == WebServiceProtocols.Unknown)
				{
					lock (SysWebServicesConfiguration._configurationLock)
					{
						if (SysWebServicesConfiguration._protocols == WebServiceProtocols.Unknown)
						{
							WebServicesSection webServicesSection = ConfigurationManager.GetSection("system.web/webServices") as WebServicesSection;
							if (webServicesSection != null)
							{
								WebServiceProtocols webServiceProtocols = WebServiceProtocols.Unknown;
								foreach (object obj in webServicesSection.Protocols)
								{
									ProtocolElement protocolElement = (ProtocolElement)obj;
									webServiceProtocols |= protocolElement.Name;
								}
								SysWebServicesConfiguration._protocols = webServiceProtocols;
							}
						}
					}
				}
				return SysWebServicesConfiguration._protocols;
			}
		}

		// Token: 0x04000400 RID: 1024
		private const string SectionName = "system.web/webServices";

		// Token: 0x04000401 RID: 1025
		private static object _configurationLock = new object();

		// Token: 0x04000402 RID: 1026
		private static WebServiceProtocols _protocols = WebServiceProtocols.Unknown;
	}
}
