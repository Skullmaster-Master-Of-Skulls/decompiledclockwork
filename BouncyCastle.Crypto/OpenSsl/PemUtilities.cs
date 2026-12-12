using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.OpenSsl
{
	// Token: 0x020005C0 RID: 1472
	internal sealed class PemUtilities
	{
		// Token: 0x06002E50 RID: 11856 RVA: 0x000F4368 File Offset: 0x000F3368
		static PemUtilities()
		{
			((PemUtilities.PemBaseAlg)Enums.GetArbitraryValue(typeof(PemUtilities.PemBaseAlg))).ToString();
			((PemUtilities.PemMode)Enums.GetArbitraryValue(typeof(PemUtilities.PemMode))).ToString();
		}

		// Token: 0x06002E51 RID: 11857 RVA: 0x000F43B8 File Offset: 0x000F33B8
		private static void ParseDekAlgName(string dekAlgName, out PemUtilities.PemBaseAlg baseAlg, out PemUtilities.PemMode mode)
		{
			try
			{
				mode = PemUtilities.PemMode.ECB;
				if (dekAlgName == "DES-EDE" || dekAlgName == "DES-EDE3")
				{
					baseAlg = (PemUtilities.PemBaseAlg)Enums.GetEnumValue(typeof(PemUtilities.PemBaseAlg), dekAlgName);
					return;
				}
				int num = dekAlgName.LastIndexOf('-');
				if (num >= 0)
				{
					baseAlg = (PemUtilities.PemBaseAlg)Enums.GetEnumValue(typeof(PemUtilities.PemBaseAlg), dekAlgName.Substring(0, num));
					mode = (PemUtilities.PemMode)Enums.GetEnumValue(typeof(PemUtilities.PemMode), dekAlgName.Substring(num + 1));
					return;
				}
			}
			catch (ArgumentException)
			{
			}
			throw new EncryptionException("Unknown DEK algorithm: " + dekAlgName);
		}

		// Token: 0x06002E52 RID: 11858 RVA: 0x000F447C File Offset: 0x000F347C
		internal static byte[] Crypt(bool encrypt, byte[] bytes, char[] password, string dekAlgName, byte[] iv)
		{
			PemUtilities.PemBaseAlg pemBaseAlg;
			PemUtilities.PemMode pemMode;
			PemUtilities.ParseDekAlgName(dekAlgName, out pemBaseAlg, out pemMode);
			string text;
			switch (pemMode)
			{
			case PemUtilities.PemMode.CBC:
			case PemUtilities.PemMode.ECB:
				text = "PKCS5Padding";
				break;
			case PemUtilities.PemMode.CFB:
			case PemUtilities.PemMode.OFB:
				text = "NoPadding";
				break;
			default:
				throw new EncryptionException("Unknown DEK algorithm: " + dekAlgName);
			}
			byte[] array = iv;
			string text2;
			switch (pemBaseAlg)
			{
			case PemUtilities.PemBaseAlg.AES_128:
			case PemUtilities.PemBaseAlg.AES_192:
			case PemUtilities.PemBaseAlg.AES_256:
				text2 = "AES";
				if (array.Length > 8)
				{
					array = new byte[8];
					Array.Copy(iv, 0, array, 0, array.Length);
				}
				break;
			case PemUtilities.PemBaseAlg.BF:
				text2 = "BLOWFISH";
				break;
			case PemUtilities.PemBaseAlg.DES:
				text2 = "DES";
				break;
			case PemUtilities.PemBaseAlg.DES_EDE:
			case PemUtilities.PemBaseAlg.DES_EDE3:
				text2 = "DESede";
				break;
			case PemUtilities.PemBaseAlg.RC2:
			case PemUtilities.PemBaseAlg.RC2_40:
			case PemUtilities.PemBaseAlg.RC2_64:
				text2 = "RC2";
				break;
			default:
				throw new EncryptionException("Unknown DEK algorithm: " + dekAlgName);
			}
			string text3 = string.Concat(new object[] { text2, "/", pemMode, "/", text });
			IBufferedCipher cipher = CipherUtilities.GetCipher(text3);
			ICipherParameters cipherParameters = PemUtilities.GetCipherParameters(password, pemBaseAlg, array);
			if (pemMode != PemUtilities.PemMode.ECB)
			{
				cipherParameters = new ParametersWithIV(cipherParameters, iv);
			}
			cipher.Init(encrypt, cipherParameters);
			return cipher.DoFinal(bytes);
		}

		// Token: 0x06002E53 RID: 11859 RVA: 0x000F45CC File Offset: 0x000F35CC
		private static ICipherParameters GetCipherParameters(char[] password, PemUtilities.PemBaseAlg baseAlg, byte[] salt)
		{
			int num;
			string text;
			switch (baseAlg)
			{
			case PemUtilities.PemBaseAlg.AES_128:
				num = 128;
				text = "AES128";
				break;
			case PemUtilities.PemBaseAlg.AES_192:
				num = 192;
				text = "AES192";
				break;
			case PemUtilities.PemBaseAlg.AES_256:
				num = 256;
				text = "AES256";
				break;
			case PemUtilities.PemBaseAlg.BF:
				num = 128;
				text = "BLOWFISH";
				break;
			case PemUtilities.PemBaseAlg.DES:
				num = 64;
				text = "DES";
				break;
			case PemUtilities.PemBaseAlg.DES_EDE:
				num = 128;
				text = "DESEDE";
				break;
			case PemUtilities.PemBaseAlg.DES_EDE3:
				num = 192;
				text = "DESEDE3";
				break;
			case PemUtilities.PemBaseAlg.RC2:
				num = 128;
				text = "RC2";
				break;
			case PemUtilities.PemBaseAlg.RC2_40:
				num = 40;
				text = "RC2";
				break;
			case PemUtilities.PemBaseAlg.RC2_64:
				num = 64;
				text = "RC2";
				break;
			default:
				return null;
			}
			OpenSslPbeParametersGenerator openSslPbeParametersGenerator = new OpenSslPbeParametersGenerator();
			openSslPbeParametersGenerator.Init(PbeParametersGenerator.Pkcs5PasswordToBytes(password), salt);
			return openSslPbeParametersGenerator.GenerateDerivedParameters(text, num);
		}

		// Token: 0x020005C1 RID: 1473
		private enum PemBaseAlg
		{
			// Token: 0x040016E4 RID: 5860
			AES_128,
			// Token: 0x040016E5 RID: 5861
			AES_192,
			// Token: 0x040016E6 RID: 5862
			AES_256,
			// Token: 0x040016E7 RID: 5863
			BF,
			// Token: 0x040016E8 RID: 5864
			DES,
			// Token: 0x040016E9 RID: 5865
			DES_EDE,
			// Token: 0x040016EA RID: 5866
			DES_EDE3,
			// Token: 0x040016EB RID: 5867
			RC2,
			// Token: 0x040016EC RID: 5868
			RC2_40,
			// Token: 0x040016ED RID: 5869
			RC2_64
		}

		// Token: 0x020005C2 RID: 1474
		private enum PemMode
		{
			// Token: 0x040016EF RID: 5871
			CBC,
			// Token: 0x040016F0 RID: 5872
			CFB,
			// Token: 0x040016F1 RID: 5873
			ECB,
			// Token: 0x040016F2 RID: 5874
			OFB
		}
	}
}
