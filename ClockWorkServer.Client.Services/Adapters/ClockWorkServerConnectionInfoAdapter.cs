using System;
using System.Messaging;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Channels;
using ClockWorkLogger;
using TechnoPro.Common.ClientManager.ClientCaching;
using TechnoPro.Common.Public.Adapters;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.ClockWorkServerConnection;
using TechnoPro.Common.Unity.IoC;
using TechnoPro.Common.WCF;
using TechnoPro.Common.WCF.Attributes;
using TechnoPro.Common.Win32;

namespace TechnoPro.ClockWorkServer.Client.Services.Adapters
{
	// Token: 0x02000177 RID: 375
	public static class ClockWorkServerConnectionInfoAdapter
	{
		// Token: 0x06000E7F RID: 3711 RVA: 0x00025ABC File Offset: 0x00023CBC
		public static Binding GetBinding(this ClockWorkServerPreferredConnectionInfo serverConnectionInfo, Type contractType)
		{
			bool flag = serverConnectionInfo.IISVersion < InternetInformationServicesVersion.IIS7;
			Binding binding;
			if (flag)
			{
				binding = contractType.GetHttpBinding();
			}
			else
			{
				bool flag2 = contractType.Name.Equals("IMessaging");
				if (flag2)
				{
					binding = contractType.GetNetTcpBinding(SecurityMode.Message);
				}
				else
				{
					eBindingType bindingType = serverConnectionInfo.BindingType;
					eBindingType eBindingType = bindingType;
					if (eBindingType != eBindingType.NetTcpBinding)
					{
						if (eBindingType != eBindingType.HttpBinding)
						{
						}
						binding = contractType.GetHttpBinding();
					}
					else
					{
						binding = contractType.GetNetTcpBinding(SecurityMode.Message);
					}
				}
			}
			return binding;
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x00025B2C File Offset: 0x00023D2C
		public static EndpointAddress GetEndpointAddress(this ClockWorkServerPreferredConnectionInfo serverConnectionInfo, Type contractType)
		{
			string hostname = ClockWorkServerConnectionInfoAdapter.GetHostname(serverConnectionInfo);
			bool flag = string.IsNullOrEmpty(hostname);
			EndpointAddress endpointAddress;
			if (flag)
			{
				endpointAddress = null;
			}
			else
			{
				string text = contractType.Name.Substring(1);
				string text2 = (text.EndsWith("Async") ? text.Substring(0, text.Length - 5) : text);
				string wcfBindingProtocol = serverConnectionInfo.GetWcfBindingProtocol(contractType);
				string bindingAddress = wcfBindingProtocol.GetBindingAddress(contractType);
				int port = serverConnectionInfo.GetPort(contractType);
				string text3 = string.Format("{0}://{1}:{2}/{3}/{4}.svc/{5}", new object[] { wcfBindingProtocol, hostname, port, serverConnectionInfo.VirtualDirectory, text2, bindingAddress });
				EndpointIdentity endpointIdentity = ((contractType.GetCustomAttribute<NoSslCertificateAttribute>() != null) ? null : serverConnectionInfo.GetCertificateEndpointIdentity());
				endpointAddress = ((endpointIdentity != null) ? new EndpointAddress(new Uri(text3), endpointIdentity, Array.Empty<AddressHeader>()) : new EndpointAddress(new Uri(text3), Array.Empty<AddressHeader>()));
			}
			return endpointAddress;
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x00025C18 File Offset: 0x00023E18
		public static EndpointAddress GetMsmqEndpointAddress<TInterface>(this ClockWorkServerPreferredConnectionInfo serverConnectionInfo) where TInterface : class
		{
			string text = typeof(TInterface).Name.Substring(1);
			string text2 = string.Concat(new string[]
			{
				"net.msmq://",
				serverConnectionInfo.Hostname ?? "localhost",
				"/private/",
				serverConnectionInfo.VirtualDirectory,
				"/",
				text,
				".svc"
			});
			EndpointAddress endpointAddress = new EndpointAddress(new Uri(text2), serverConnectionInfo.GetCertificateEndpointIdentity(), Array.Empty<AddressHeader>());
			try
			{
				endpointAddress.VerifyQueue(false);
			}
			catch (MessageQueueException ex)
			{
				CWLogger.Logger.ErrorException("EndpointAddressAdapter::GetMsmqEndpointAddress: " + ex.ToString(), ex);
				return null;
			}
			return endpointAddress;
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x00025CE4 File Offset: 0x00023EE4
		public static void Clear()
		{
			ClockWorkServerConnectionInfoAdapter.eIdentity = null;
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x00025CF0 File Offset: 0x00023EF0
		private static string GetWcfBindingProtocol(this ClockWorkServerPreferredConnectionInfo connectionInfo, Type contractType)
		{
			bool flag = connectionInfo.IISVersion < InternetInformationServicesVersion.IIS7;
			string text;
			if (flag)
			{
				text = "http";
			}
			else
			{
				bool flag2 = contractType.Name.Equals("IMessaging");
				if (flag2)
				{
					text = "net.tcp";
				}
				else
				{
					string uriScheme = connectionInfo.BindingType.GetUriScheme();
					text = (string.IsNullOrEmpty(uriScheme) ? "http" : uriScheme);
				}
			}
			return text;
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x00025D50 File Offset: 0x00023F50
		private static string GetBindingAddress(this string bindingProtocol, Type contractType)
		{
			bool flag = bindingProtocol == "net.tcp" || contractType.Name.Equals("IMessaging");
			string text;
			if (flag)
			{
				text = "netTcp";
			}
			else
			{
				bool flag2 = contractType.GetCustomAttribute<NoSslCertificateAttribute>() != null;
				if (flag2)
				{
					text = "basicHttp";
				}
				else
				{
					text = "wsHttp";
				}
			}
			return text;
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x00025DA8 File Offset: 0x00023FA8
		private static EndpointIdentity GetDNSEndpointIdentity(this ClockWorkServerPreferredConnectionInfo serverConnectionInfo)
		{
			string text = (string.IsNullOrEmpty(serverConnectionInfo.IdentityDNS) ? serverConnectionInfo.Certificate.IdentityDNS : serverConnectionInfo.IdentityDNS);
			EndpointIdentity endpointIdentity;
			if ((endpointIdentity = ClockWorkServerConnectionInfoAdapter.eIdentity) == null)
			{
				endpointIdentity = (ClockWorkServerConnectionInfoAdapter.eIdentity = EndpointIdentity.CreateDnsIdentity(text));
			}
			return endpointIdentity;
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x00025DF0 File Offset: 0x00023FF0
		private static EndpointIdentity GetCertificateEndpointIdentity(this ClockWorkServerPreferredConnectionInfo serverConnectionInfo)
		{
			bool flag = ClockWorkServerConnectionInfoAdapter.eIdentity != null;
			EndpointIdentity endpointIdentity;
			if (flag)
			{
				endpointIdentity = ClockWorkServerConnectionInfoAdapter.eIdentity;
			}
			else
			{
				X509Certificate2 serverCertificate = serverConnectionInfo.GetServerCertificate();
				endpointIdentity = (ClockWorkServerConnectionInfoAdapter.eIdentity = ((serverCertificate != null) ? EndpointIdentity.CreateX509CertificateIdentity(serverCertificate) : serverConnectionInfo.GetDNSEndpointIdentity()));
			}
			return endpointIdentity;
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x00025E34 File Offset: 0x00024034
		public static X509Certificate2 GetServerCertificate(this ClockWorkServerPreferredConnectionInfo serverConnectionInfo)
		{
			X509Certificate2 x509Certificate = null;
			CertificateInfo certificate = serverConnectionInfo.Certificate;
			string text = ((certificate != null) ? certificate.Thumbprint : null);
			bool flag = string.IsNullOrEmpty(text);
			if (flag)
			{
				ClientCache clientCache = ObjectFactory.Resolve<ClientCache>();
				CertificateInfo serverCertificateInfo = clientCache.ServerCertificateInfo;
				bool flag2 = !string.IsNullOrEmpty((serverCertificateInfo != null) ? serverCertificateInfo.Thumbprint : null);
				if (flag2)
				{
					text = serverCertificateInfo.Thumbprint;
				}
			}
			bool flag3 = string.IsNullOrEmpty(text);
			if (flag3)
			{
				ClientCache clientCache2 = ObjectFactory.Resolve<ClientCache>();
				string text2 = clientCache2.ServerCertificateString;
				bool flag4 = string.IsNullOrEmpty(text2) && serverConnectionInfo.Certificate != null;
				if (flag4)
				{
					text2 = serverConnectionInfo.Certificate.CertificatePublicKey;
				}
				bool flag5 = !string.IsNullOrEmpty(text2);
				if (flag5)
				{
					X509Certificate2 x509Certificate2 = new X509Certificate2(Convert.FromBase64String(text2));
					text = x509Certificate2.Thumbprint;
				}
			}
			bool flag6 = !string.IsNullOrEmpty(text);
			if (flag6)
			{
				X509Store x509Store = new X509Store(StoreName.TrustedPeople, StoreLocation.LocalMachine);
				x509Store.Open(OpenFlags.ReadOnly);
				x509Certificate = x509Store.GetCertificateByThumbprint(text, false);
				x509Store.Close();
			}
			return x509Certificate;
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x00025F44 File Offset: 0x00024144
		private static string GetHostname(ClockWorkServerPreferredConnectionInfo clockWorkClientConnectionInfo)
		{
			eBindingType bindingType = clockWorkClientConnectionInfo.BindingType;
			eBindingType eBindingType = bindingType;
			string text;
			if (eBindingType > eBindingType.NetTcpBinding)
			{
				if (eBindingType != eBindingType.HttpBinding)
				{
					text = clockWorkClientConnectionInfo.Hostname ?? string.Empty;
				}
				else
				{
					text = clockWorkClientConnectionInfo.ExternalHostname ?? string.Empty;
				}
			}
			else
			{
				text = clockWorkClientConnectionInfo.Hostname ?? string.Empty;
			}
			return text;
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x00025FA0 File Offset: 0x000241A0
		private static int GetPort(this ClockWorkServerPreferredConnectionInfo connectionInfo, Type contractType)
		{
			string wcfBindingProtocol = connectionInfo.GetWcfBindingProtocol(contractType);
			string text = wcfBindingProtocol;
			string text2 = text;
			int num;
			if (!(text2 == "net.tcp"))
			{
				if (!(text2 == "http"))
				{
					num = wcfBindingProtocol.GetDefaultPort();
				}
				else
				{
					num = ((connectionInfo.ExternalPort > 0) ? connectionInfo.ExternalPort : wcfBindingProtocol.GetDefaultPort());
				}
			}
			else
			{
				num = ((connectionInfo.Port > 0) ? connectionInfo.Port : wcfBindingProtocol.GetDefaultPort());
			}
			return num;
		}

		// Token: 0x0400002E RID: 46
		private static EndpointIdentity eIdentity;
	}
}
