using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020004A9 RID: 1193
	public abstract class TlsSrpUtilities
	{
		// Token: 0x06002004 RID: 8196 RVA: 0x000A7C98 File Offset: 0x000A6C98
		public static void AddSrpExtension(IDictionary extensions, byte[] identity)
		{
			extensions[12] = TlsSrpUtilities.CreateSrpExtension(identity);
		}

		// Token: 0x06002005 RID: 8197 RVA: 0x000A7CB8 File Offset: 0x000A6CB8
		public static byte[] GetSrpExtension(IDictionary extensions)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 12);
			if (extensionData != null)
			{
				return TlsSrpUtilities.ReadSrpExtension(extensionData);
			}
			return null;
		}

		// Token: 0x06002006 RID: 8198 RVA: 0x000A7CDC File Offset: 0x000A6CDC
		public static byte[] CreateSrpExtension(byte[] identity)
		{
			if (identity == null)
			{
				throw new TlsFatalAlert(80);
			}
			return TlsUtilities.EncodeOpaque8(identity);
		}

		// Token: 0x06002007 RID: 8199 RVA: 0x000A7CFC File Offset: 0x000A6CFC
		public static byte[] ReadSrpExtension(byte[] extensionData)
		{
			if (extensionData == null)
			{
				throw new ArgumentNullException("extensionData");
			}
			MemoryStream memoryStream = new MemoryStream(extensionData, false);
			byte[] array = TlsUtilities.ReadOpaque8(memoryStream);
			TlsProtocol.AssertEmpty(memoryStream);
			return array;
		}

		// Token: 0x06002008 RID: 8200 RVA: 0x000A7D30 File Offset: 0x000A6D30
		public static BigInteger ReadSrpParameter(Stream input)
		{
			return new BigInteger(1, TlsUtilities.ReadOpaque16(input));
		}

		// Token: 0x06002009 RID: 8201 RVA: 0x000A7D4C File Offset: 0x000A6D4C
		public static void WriteSrpParameter(BigInteger x, Stream output)
		{
			TlsUtilities.WriteOpaque16(BigIntegers.AsUnsignedByteArray(x), output);
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x000A7D68 File Offset: 0x000A6D68
		public static bool IsSrpCipherSuite(int cipherSuite)
		{
			switch (cipherSuite)
			{
			case 49178:
			case 49179:
			case 49180:
			case 49181:
			case 49182:
			case 49183:
			case 49184:
			case 49185:
			case 49186:
				return true;
			default:
				return false;
			}
		}
	}
}
