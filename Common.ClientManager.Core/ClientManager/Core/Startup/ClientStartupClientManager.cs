using System;
using ClockWorkLogger;
using TechnoPro.ClockWorkServer.Client.ServiceFactory;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.Startup;
using TechnoPro.ClockWorkServer.Contracts.DTO.Updates;
using TechnoPro.Common.ClientManager.ClientCaching;
using TechnoPro.Common.ClientManager.ICore;
using TechnoPro.Common.ClientManager.ICore.Startup;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.ClockWorkServerConnection;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.ClientManager.Core.Startup
{
	// Token: 0x02000019 RID: 25
	public class ClientStartupClientManager : IClientStartupClientManager, IWebService
	{
		// Token: 0x060000C4 RID: 196 RVA: 0x00004F9C File Offset: 0x0000319C
		public bool CheckConnectivityToServer()
		{
			bool flag2;
			try
			{
				CWLogger.Logger.Trace("Starting to check connectivity to server (updater.CheckConnectivity())...");
				IClientStartup clientInstance = ClientServiceFactory.GetClientInstance<IClientStartup>(true, true);
				CWLogger.Logger.Trace("Received updater object: " + ((clientInstance == null) ? "NULL" : "Not Null"));
				bool flag = clientInstance != null && clientInstance.CheckConnectivity() > 0;
				CWLogger.Logger.Trace("Finished checking connectivity to server; result=" + flag.ToString());
				flag2 = flag;
			}
			catch
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00005030 File Offset: 0x00003230
		public UpdateRequiredResponse IsUpdateRequired(UpdateRequiredRequest request)
		{
			IClientStartup clientInstance = ClientServiceFactory.GetClientInstance<IClientStartup>(true, true);
			UpdateRequiredResponse updateRequiredResponse;
			if (clientInstance == null)
			{
				(updateRequiredResponse = new UpdateRequiredResponse()).IsUpdateRequired = false;
			}
			else
			{
				updateRequiredResponse = clientInstance.IsUpdateRequired(request);
			}
			return updateRequiredResponse;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00005064 File Offset: 0x00003264
		public CertificateInfo GetClockWorkServerCertificate()
		{
			ClientCache clientCache = ObjectFactory.Resolve<ClientCache>();
			CertificateInfo serverCertificateInfo = clientCache.ServerCertificateInfo;
			bool flag = serverCertificateInfo == null;
			CertificateInfo certificateInfo;
			if (flag)
			{
				IClientStartup clientInstance = ClientServiceFactory.GetClientInstance<IClientStartup>(true, true);
				bool flag2 = clientInstance == null;
				if (flag2)
				{
					certificateInfo = null;
				}
				else
				{
					GetClockWorkServerCertificateReq getClockWorkServerCertificateReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<GetClockWorkServerCertificateReq>();
					GetClockWorkServerCertificateResp clockWorkServerCertificate = clientInstance.GetClockWorkServerCertificate(getClockWorkServerCertificateReq);
					ClientCache clientCache2 = clientCache;
					CertificateInfo certificateInfo2 = new CertificateInfo();
					certificateInfo2.CertificatePublicKey = (clientCache.ServerCertificateString = clockWorkServerCertificate.CertificatePublicKey);
					certificateInfo2.IdentityDNS = clockWorkServerCertificate.IdentityDNS;
					certificateInfo2.Thumbprint = clockWorkServerCertificate.Thumbprint;
					CertificateInfo certificateInfo3 = certificateInfo2;
					clientCache2.ServerCertificateInfo = certificateInfo2;
					certificateInfo = certificateInfo3;
				}
			}
			else
			{
				certificateInfo = serverCertificateInfo;
			}
			return certificateInfo;
		}
	}
}
