using System;
using System.Collections;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020004AA RID: 1194
	public abstract class TlsSRTPUtils
	{
		// Token: 0x0600200C RID: 8204 RVA: 0x000A7DC0 File Offset: 0x000A6DC0
		public static void AddUseSrtpExtension(IDictionary extensions, UseSrtpData useSRTPData)
		{
			extensions[14] = TlsSRTPUtils.CreateUseSrtpExtension(useSRTPData);
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x000A7DE0 File Offset: 0x000A6DE0
		public static UseSrtpData GetUseSrtpExtension(IDictionary extensions)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 14);
			if (extensionData != null)
			{
				return TlsSRTPUtils.ReadUseSrtpExtension(extensionData);
			}
			return null;
		}

		// Token: 0x0600200E RID: 8206 RVA: 0x000A7E04 File Offset: 0x000A6E04
		public static byte[] CreateUseSrtpExtension(UseSrtpData useSrtpData)
		{
			if (useSrtpData == null)
			{
				throw new ArgumentNullException("useSrtpData");
			}
			MemoryStream memoryStream = new MemoryStream();
			TlsUtilities.WriteUint16ArrayWithUint16Length(useSrtpData.ProtectionProfiles, memoryStream);
			TlsUtilities.WriteOpaque8(useSrtpData.Mki, memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x000A7E44 File Offset: 0x000A6E44
		public static UseSrtpData ReadUseSrtpExtension(byte[] extensionData)
		{
			if (extensionData == null)
			{
				throw new ArgumentNullException("extensionData");
			}
			MemoryStream memoryStream = new MemoryStream(extensionData, true);
			int num = TlsUtilities.ReadUint16(memoryStream);
			if (num < 2 || (num & 1) != 0)
			{
				throw new TlsFatalAlert(50);
			}
			int[] array = TlsUtilities.ReadUint16Array(num / 2, memoryStream);
			byte[] array2 = TlsUtilities.ReadOpaque8(memoryStream);
			TlsProtocol.AssertEmpty(memoryStream);
			return new UseSrtpData(array, array2);
		}
	}
}
