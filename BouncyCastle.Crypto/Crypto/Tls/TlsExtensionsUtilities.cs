using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000497 RID: 1175
	public abstract class TlsExtensionsUtilities
	{
		// Token: 0x06001F75 RID: 8053 RVA: 0x000A5190 File Offset: 0x000A4190
		public static IDictionary EnsureExtensionsInitialised(IDictionary extensions)
		{
			if (extensions != null)
			{
				return extensions;
			}
			return Platform.CreateHashtable();
		}

		// Token: 0x06001F76 RID: 8054 RVA: 0x000A51A8 File Offset: 0x000A41A8
		public static void AddEncryptThenMacExtension(IDictionary extensions)
		{
			extensions[22] = TlsExtensionsUtilities.CreateEncryptThenMacExtension();
		}

		// Token: 0x06001F77 RID: 8055 RVA: 0x000A51C8 File Offset: 0x000A41C8
		public static void AddExtendedMasterSecretExtension(IDictionary extensions)
		{
			extensions[23] = TlsExtensionsUtilities.CreateExtendedMasterSecretExtension();
		}

		// Token: 0x06001F78 RID: 8056 RVA: 0x000A51E8 File Offset: 0x000A41E8
		public static void AddHeartbeatExtension(IDictionary extensions, HeartbeatExtension heartbeatExtension)
		{
			extensions[15] = TlsExtensionsUtilities.CreateHeartbeatExtension(heartbeatExtension);
		}

		// Token: 0x06001F79 RID: 8057 RVA: 0x000A5208 File Offset: 0x000A4208
		public static void AddMaxFragmentLengthExtension(IDictionary extensions, byte maxFragmentLength)
		{
			extensions[1] = TlsExtensionsUtilities.CreateMaxFragmentLengthExtension(maxFragmentLength);
		}

		// Token: 0x06001F7A RID: 8058 RVA: 0x000A5228 File Offset: 0x000A4228
		public static void AddServerNameExtension(IDictionary extensions, ServerNameList serverNameList)
		{
			extensions[0] = TlsExtensionsUtilities.CreateServerNameExtension(serverNameList);
		}

		// Token: 0x06001F7B RID: 8059 RVA: 0x000A5248 File Offset: 0x000A4248
		public static void AddStatusRequestExtension(IDictionary extensions, CertificateStatusRequest statusRequest)
		{
			extensions[5] = TlsExtensionsUtilities.CreateStatusRequestExtension(statusRequest);
		}

		// Token: 0x06001F7C RID: 8060 RVA: 0x000A5268 File Offset: 0x000A4268
		public static void AddTruncatedHMacExtension(IDictionary extensions)
		{
			extensions[4] = TlsExtensionsUtilities.CreateTruncatedHMacExtension();
		}

		// Token: 0x06001F7D RID: 8061 RVA: 0x000A5288 File Offset: 0x000A4288
		public static HeartbeatExtension GetHeartbeatExtension(IDictionary extensions)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 15);
			if (extensionData != null)
			{
				return TlsExtensionsUtilities.ReadHeartbeatExtension(extensionData);
			}
			return null;
		}

		// Token: 0x06001F7E RID: 8062 RVA: 0x000A52AC File Offset: 0x000A42AC
		public static short GetMaxFragmentLengthExtension(IDictionary extensions)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 1);
			if (extensionData != null)
			{
				return TlsExtensionsUtilities.ReadMaxFragmentLengthExtension(extensionData);
			}
			return -1;
		}

		// Token: 0x06001F7F RID: 8063 RVA: 0x000A52CC File Offset: 0x000A42CC
		public static ServerNameList GetServerNameExtension(IDictionary extensions)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 0);
			if (extensionData != null)
			{
				return TlsExtensionsUtilities.ReadServerNameExtension(extensionData);
			}
			return null;
		}

		// Token: 0x06001F80 RID: 8064 RVA: 0x000A52EC File Offset: 0x000A42EC
		public static CertificateStatusRequest GetStatusRequestExtension(IDictionary extensions)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 5);
			if (extensionData != null)
			{
				return TlsExtensionsUtilities.ReadStatusRequestExtension(extensionData);
			}
			return null;
		}

		// Token: 0x06001F81 RID: 8065 RVA: 0x000A530C File Offset: 0x000A430C
		public static bool HasEncryptThenMacExtension(IDictionary extensions)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 22);
			return extensionData != null && TlsExtensionsUtilities.ReadEncryptThenMacExtension(extensionData);
		}

		// Token: 0x06001F82 RID: 8066 RVA: 0x000A5330 File Offset: 0x000A4330
		public static bool HasExtendedMasterSecretExtension(IDictionary extensions)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 23);
			return extensionData != null && TlsExtensionsUtilities.ReadExtendedMasterSecretExtension(extensionData);
		}

		// Token: 0x06001F83 RID: 8067 RVA: 0x000A5354 File Offset: 0x000A4354
		public static bool HasTruncatedHMacExtension(IDictionary extensions)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 4);
			return extensionData != null && TlsExtensionsUtilities.ReadTruncatedHMacExtension(extensionData);
		}

		// Token: 0x06001F84 RID: 8068 RVA: 0x000A5374 File Offset: 0x000A4374
		public static byte[] CreateEmptyExtensionData()
		{
			return TlsUtilities.EmptyBytes;
		}

		// Token: 0x06001F85 RID: 8069 RVA: 0x000A5388 File Offset: 0x000A4388
		public static byte[] CreateEncryptThenMacExtension()
		{
			return TlsExtensionsUtilities.CreateEmptyExtensionData();
		}

		// Token: 0x06001F86 RID: 8070 RVA: 0x000A539C File Offset: 0x000A439C
		public static byte[] CreateExtendedMasterSecretExtension()
		{
			return TlsExtensionsUtilities.CreateEmptyExtensionData();
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x000A53B0 File Offset: 0x000A43B0
		public static byte[] CreateHeartbeatExtension(HeartbeatExtension heartbeatExtension)
		{
			if (heartbeatExtension == null)
			{
				throw new TlsFatalAlert(80);
			}
			MemoryStream memoryStream = new MemoryStream();
			heartbeatExtension.Encode(memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x06001F88 RID: 8072 RVA: 0x000A53DC File Offset: 0x000A43DC
		public static byte[] CreateMaxFragmentLengthExtension(byte maxFragmentLength)
		{
			return new byte[] { maxFragmentLength };
		}

		// Token: 0x06001F89 RID: 8073 RVA: 0x000A53F8 File Offset: 0x000A43F8
		public static byte[] CreateServerNameExtension(ServerNameList serverNameList)
		{
			if (serverNameList == null)
			{
				throw new TlsFatalAlert(80);
			}
			MemoryStream memoryStream = new MemoryStream();
			serverNameList.Encode(memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x06001F8A RID: 8074 RVA: 0x000A5424 File Offset: 0x000A4424
		public static byte[] CreateStatusRequestExtension(CertificateStatusRequest statusRequest)
		{
			if (statusRequest == null)
			{
				throw new TlsFatalAlert(80);
			}
			MemoryStream memoryStream = new MemoryStream();
			statusRequest.Encode(memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x06001F8B RID: 8075 RVA: 0x000A5450 File Offset: 0x000A4450
		public static byte[] CreateTruncatedHMacExtension()
		{
			return TlsExtensionsUtilities.CreateEmptyExtensionData();
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x000A5464 File Offset: 0x000A4464
		private static bool ReadEmptyExtensionData(byte[] extensionData)
		{
			if (extensionData == null)
			{
				throw new ArgumentNullException("extensionData");
			}
			if (extensionData.Length != 0)
			{
				throw new TlsFatalAlert(47);
			}
			return true;
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x000A5490 File Offset: 0x000A4490
		public static bool ReadEncryptThenMacExtension(byte[] extensionData)
		{
			return TlsExtensionsUtilities.ReadEmptyExtensionData(extensionData);
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x000A54A4 File Offset: 0x000A44A4
		public static bool ReadExtendedMasterSecretExtension(byte[] extensionData)
		{
			return TlsExtensionsUtilities.ReadEmptyExtensionData(extensionData);
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x000A54B8 File Offset: 0x000A44B8
		public static HeartbeatExtension ReadHeartbeatExtension(byte[] extensionData)
		{
			if (extensionData == null)
			{
				throw new ArgumentNullException("extensionData");
			}
			MemoryStream memoryStream = new MemoryStream(extensionData, false);
			HeartbeatExtension heartbeatExtension = HeartbeatExtension.Parse(memoryStream);
			TlsProtocol.AssertEmpty(memoryStream);
			return heartbeatExtension;
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x000A54EC File Offset: 0x000A44EC
		public static short ReadMaxFragmentLengthExtension(byte[] extensionData)
		{
			if (extensionData == null)
			{
				throw new ArgumentNullException("extensionData");
			}
			if (extensionData.Length != 1)
			{
				throw new TlsFatalAlert(50);
			}
			return (short)extensionData[0];
		}

		// Token: 0x06001F91 RID: 8081 RVA: 0x000A5518 File Offset: 0x000A4518
		public static ServerNameList ReadServerNameExtension(byte[] extensionData)
		{
			if (extensionData == null)
			{
				throw new ArgumentNullException("extensionData");
			}
			MemoryStream memoryStream = new MemoryStream(extensionData, false);
			ServerNameList serverNameList = ServerNameList.Parse(memoryStream);
			TlsProtocol.AssertEmpty(memoryStream);
			return serverNameList;
		}

		// Token: 0x06001F92 RID: 8082 RVA: 0x000A554C File Offset: 0x000A454C
		public static CertificateStatusRequest ReadStatusRequestExtension(byte[] extensionData)
		{
			if (extensionData == null)
			{
				throw new ArgumentNullException("extensionData");
			}
			MemoryStream memoryStream = new MemoryStream(extensionData, false);
			CertificateStatusRequest certificateStatusRequest = CertificateStatusRequest.Parse(memoryStream);
			TlsProtocol.AssertEmpty(memoryStream);
			return certificateStatusRequest;
		}

		// Token: 0x06001F93 RID: 8083 RVA: 0x000A5580 File Offset: 0x000A4580
		public static bool ReadTruncatedHMacExtension(byte[] extensionData)
		{
			return TlsExtensionsUtilities.ReadEmptyExtensionData(extensionData);
		}
	}
}
