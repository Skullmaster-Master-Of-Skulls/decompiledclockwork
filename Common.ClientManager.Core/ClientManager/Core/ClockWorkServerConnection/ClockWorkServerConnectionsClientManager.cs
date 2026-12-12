using System;
using System.IO;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using ClockWorkLogger;
using TechnoPro.ClockWorkServer.Client.Services.Adapters;
using TechnoPro.ClockWorkServer.Client.Services.Proxies;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.ClockWorkServer;
using TechnoPro.ClockWorkServer.Contracts.DTO.ClockWorkServerConnection;
using TechnoPro.Common.ClientManager.Core.Adapters;
using TechnoPro.Common.ClientManager.ICore;
using TechnoPro.Common.ClientManager.ICore.ClockWorkServerConnection;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Adapters;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.ClockWorkServerConnection;
using TechnoPro.Common.Unity.IoC;
using TechnoPro.Common.Win32;

namespace TechnoPro.Common.ClientManager.Core.ClockWorkServerConnection
{
	// Token: 0x02000076 RID: 118
	public class ClockWorkServerConnectionsClientManager : IClockWorkServerConnectionsClientManager, IWebService
	{
		// Token: 0x06000459 RID: 1113 RVA: 0x00013E9C File Offset: 0x0001209C
		public ClockWorkServerPreferredConnectionInfoDTO GetClockWorkServerConnectionInfo(Uri uri)
		{
			ClockWorkServerPreferredConnectionInfoDTO clockWorkServerPreferredConnectionInfoDTO;
			try
			{
				eBindingType bindingType = uri.GetBindingType();
				Binding binding = BindingAdapter<IClockWorkServerDiscovery>.GetBinding(bindingType);
				EndpointAddress endpointAddress = new EndpointAddress(uri, Array.Empty<AddressHeader>());
				IClockWorkServerDiscovery reusableInstance = WCFClientProxy<IClockWorkServerDiscovery>.GetReusableInstance(binding, endpointAddress, false);
				ClockWorkServerPreferredConnectionInfoDTO serverConnectionInfo = reusableInstance.GetClockWorkServerConnectionInfo(ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<GetClockWorkServerConnectionInfoReq>()).ServerConnectionInfo;
				bool flag = serverConnectionInfo.BindingType == eBindingType.Unspecified;
				if (flag)
				{
					serverConnectionInfo.BindingType = bindingType;
				}
				clockWorkServerPreferredConnectionInfoDTO = serverConnectionInfo;
			}
			catch (Exception ex)
			{
				CWLogger.Logger.ErrorException(string.Format("ClockWorkServerConnectionsClientManager::GetClockWorkServerConnectionInfo: {0}", ex.ToString()), ex);
				clockWorkServerPreferredConnectionInfoDTO = null;
			}
			return clockWorkServerPreferredConnectionInfoDTO;
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00013F3C File Offset: 0x0001213C
		public ClockWorkServerInfoDTO GetClockWorkServerInfo(Uri uri)
		{
			eBindingType bindingType = uri.GetBindingType();
			Binding binding = BindingAdapter<IClockWorkServerDiscovery>.GetBinding(bindingType);
			EndpointAddress endpointAddress = new EndpointAddress(uri, Array.Empty<AddressHeader>());
			IClockWorkServerDiscovery reusableInstance = WCFClientProxy<IClockWorkServerDiscovery>.GetReusableInstance(binding, endpointAddress, false);
			ClockWorkServerInfoDTO serverInfo = reusableInstance.GetClockWorkServerInfo(ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<GetClockWorkServerInfoReq>()).ServerInfo;
			serverInfo.DiscoveryEnpointAddress = ((serverInfo.PreferredBindingType != eBindingType.Unspecified && serverInfo.PreferredBindingType != bindingType) ? uri.ChangeDiscoveryEndpoint(serverInfo.PreferredBindingType) : uri);
			return serverInfo;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00013FB8 File Offset: 0x000121B8
		public async Task<ClockWorkServerInfoDTO> GetClockWorkServerInfoAsync(Uri uri)
		{
			eBindingType uriBindingType = uri.GetBindingType();
			Binding binding = BindingAdapter<IClockWorkServerDiscovery>.GetBinding(uriBindingType);
			EndpointAddress endpoint = new EndpointAddress(uri, Array.Empty<AddressHeader>());
			IClockWorkServerDiscovery proxy = WCFClientProxy<IClockWorkServerDiscovery>.GetReusableInstance(binding, endpoint, false);
			GetClockWorkServerInfoResp getClockWorkServerInfoResp = await proxy.GetClockWorkServerInfoAsync(ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<GetClockWorkServerInfoReq>()).ConfigureAwait(false);
			GetClockWorkServerInfoResp resp = getClockWorkServerInfoResp;
			getClockWorkServerInfoResp = null;
			ClockWorkServerInfoDTO obj = resp.ServerInfo;
			obj.DiscoveryEnpointAddress = ((obj.PreferredBindingType != eBindingType.Unspecified && obj.PreferredBindingType != uriBindingType) ? uri.ChangeDiscoveryEndpoint(obj.PreferredBindingType) : uri);
			return obj;
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00014004 File Offset: 0x00012204
		public ClockWorkServerPreferredConnectionInfoDTO GetClockWorkPreferedConnection(string appStartupPath)
		{
			ClockWorkServerPreferredConnectionInfoDTO clockWorkServerPreferredConnectionInfoDTO;
			try
			{
				RegistryHelper registryHelper = new RegistryHelper();
				string text = registryHelper.ReadCurrentUserRegistry<string>(new string[]
				{
					"ClockWork",
					"ClockWorkServer",
					"DiscoveryServiceEndpoints",
					appStartupPath + "\\PreferedEndpointConnection"
				});
				bool flag = string.IsNullOrEmpty(text);
				if (flag)
				{
					ApplicationContext applicationContext = ObjectFactory.Resolve<ApplicationContext>();
					bool flag2 = string.IsNullOrEmpty((applicationContext != null) ? applicationContext.ExecutingPath : null);
					if (flag2)
					{
						clockWorkServerPreferredConnectionInfoDTO = null;
					}
					else
					{
						string executingPath = applicationContext.ExecutingPath;
						string text2 = Path.Combine(executingPath, "ClockWork2.ini");
						bool flag3 = File.Exists(text2);
						if (flag3)
						{
							ClockWorkServerPreferredConnectionInfo clockWorkServerConnectionInfoFromFile = this.GetClockWorkServerConnectionInfoFromFile(text2);
							bool flag4 = clockWorkServerConnectionInfoFromFile != null;
							if (flag4)
							{
								ClockWorkServerPreferredConnectionInfoDTO clockWorkServerConnectionInfo = this.GetClockWorkServerConnectionInfo(new Uri(string.Format("{0}://{1}:{2}/{3}/ClockWorkServerDiscovery.svc/{4}", new object[]
								{
									clockWorkServerConnectionInfoFromFile.BindingType.GetUriScheme(),
									clockWorkServerConnectionInfoFromFile.Hostname,
									this.GetPort(clockWorkServerConnectionInfoFromFile.BindingType, clockWorkServerConnectionInfoFromFile.Port, clockWorkServerConnectionInfoFromFile.ExternalPort),
									clockWorkServerConnectionInfoFromFile.VirtualDirectory,
									(clockWorkServerConnectionInfoFromFile.BindingType == eBindingType.NetTcpBinding) ? "netTcp" : "basicHttp"
								})));
								text = string.Format("{0}://{1}:{2}/{3}/ClockWorkServerDiscovery.svc/{4}", new object[]
								{
									clockWorkServerConnectionInfo.BindingType.GetUriScheme(),
									clockWorkServerConnectionInfo.Hostname,
									this.GetPort(clockWorkServerConnectionInfo.BindingType, clockWorkServerConnectionInfo.Port, clockWorkServerConnectionInfo.ExternalPort),
									clockWorkServerConnectionInfo.VirtualDirectory,
									(clockWorkServerConnectionInfo.BindingType == eBindingType.NetTcpBinding) ? "netTcp" : "basicHttp"
								});
								registryHelper.WriteCurrentUserRegistry<string>(text, new string[]
								{
									"ClockWork",
									"ClockWorkServer",
									"DiscoveryServiceEndpoints",
									appStartupPath + "\\PreferedEndpointConnection"
								});
								registryHelper.WriteCurrentUserRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, (clockWorkServerConnectionInfo.BindingType == eBindingType.HttpBinding) ? "http://clockworks.ca" : "net.tcp://clockworks.ca", new string[] { "ClockWorkCommon", "DiscoveryScopeUri" });
								return clockWorkServerConnectionInfo;
							}
						}
						clockWorkServerPreferredConnectionInfoDTO = null;
					}
				}
				else
				{
					ClockWorkServerPreferredConnectionInfoDTO clockWorkServerConnectionInfo2 = this.GetClockWorkServerConnectionInfo(new Uri(text));
					text = string.Format("{0}://{1}:{2}/{3}/ClockWorkServerDiscovery.svc/{4}", new object[]
					{
						clockWorkServerConnectionInfo2.BindingType.GetUriScheme(),
						clockWorkServerConnectionInfo2.Hostname,
						this.GetPort(clockWorkServerConnectionInfo2.BindingType, clockWorkServerConnectionInfo2.Port, clockWorkServerConnectionInfo2.ExternalPort),
						clockWorkServerConnectionInfo2.VirtualDirectory,
						(clockWorkServerConnectionInfo2.BindingType == eBindingType.NetTcpBinding) ? "netTcp" : "basicHttp"
					});
					registryHelper.WriteCurrentUserRegistry<string>(text, new string[]
					{
						"ClockWork",
						"ClockWorkServer",
						"DiscoveryServiceEndpoints",
						appStartupPath + "\\PreferedEndpointConnection"
					});
					registryHelper.WriteCurrentUserRegistry<string>(eRegWow64Options.KEY_WOW64_32KEY, (clockWorkServerConnectionInfo2.BindingType == eBindingType.HttpBinding) ? "http://clockworks.ca" : "net.tcp://clockworks.ca", new string[] { "ClockWorkCommon", "DiscoveryScopeUri" });
					clockWorkServerPreferredConnectionInfoDTO = clockWorkServerConnectionInfo2;
				}
			}
			catch (Exception ex)
			{
				CWLogger.Logger.ErrorException(string.Format("ClockWorkServerConnectionsClientManager::GetClockWorkPreferedConnection: {0}", ex.ToString()), ex);
				clockWorkServerPreferredConnectionInfoDTO = null;
			}
			return clockWorkServerPreferredConnectionInfoDTO;
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00014358 File Offset: 0x00012558
		private int GetPort(eBindingType bindingType, int netTcpPort, int httpPort)
		{
			bool flag = bindingType == eBindingType.NetTcpBinding;
			int num;
			if (flag)
			{
				num = ((netTcpPort > 0) ? netTcpPort : eBindingType.NetTcpBinding.GetUriScheme().GetDefaultPort());
			}
			else
			{
				bool flag2 = bindingType == eBindingType.HttpBinding;
				if (flag2)
				{
					num = ((httpPort > 0) ? httpPort : eBindingType.HttpBinding.GetUriScheme().GetDefaultPort());
				}
				else
				{
					num = 0;
				}
			}
			return num;
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x000143A8 File Offset: 0x000125A8
		private ClockWorkServerPreferredConnectionInfo GetClockWorkServerConnectionInfoFromFile(string fn)
		{
			IClockWorkClientConnectionInfoClientManager clockWorkClientConnectionInfoClientManager = new ClockWorkClientConnectionInfoClientManager();
			string text = File.ReadAllText(fn);
			return clockWorkClientConnectionInfoClientManager.GetConnectionInfoFromStorageString(text).ServerPreferredConnection;
		}
	}
}
