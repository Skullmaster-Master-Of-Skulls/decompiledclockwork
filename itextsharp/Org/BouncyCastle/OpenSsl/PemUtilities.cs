using System;
using System.Collections.Generic;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.OpenSsl
{
	// Token: 0x02000109 RID: 265
	internal sealed class PemUtilities
	{
		// Token: 0x06000A54 RID: 2644 RVA: 0x00036BDC File Offset: 0x00035BDC
		internal static bool ParseDekAlgName(string dekAlgName, out string baseAlg, out string mode)
		{
			baseAlg = dekAlgName;
			mode = "ECB";
			if (dekAlgName == "DES-EDE" || dekAlgName == "DES-EDE3")
			{
				return true;
			}
			int num = dekAlgName.LastIndexOf('-');
			if (num < 0)
			{
				return false;
			}
			baseAlg = dekAlgName.Substring(0, num);
			mode = dekAlgName.Substring(num + 1);
			return true;
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x00036C34 File Offset: 0x00035C34
		internal static byte[] Crypt(bool encrypt, byte[] bytes, char[] password, string dekAlgName, byte[] iv)
		{
			string text;
			string text2;
			if (!PemUtilities.ParseDekAlgName(dekAlgName, out text, out text2))
			{
				throw new EncryptionException("Unknown DEK algorithm: " + dekAlgName);
			}
			string text3;
			if ((text3 = text2) != null)
			{
				string text4;
				if (!(text3 == "CBC") && !(text3 == "ECB"))
				{
					if (!(text3 == "CFB") && !(text3 == "OFB"))
					{
						goto IL_006D;
					}
					text4 = "NoPadding";
				}
				else
				{
					text4 = "PKCS5Padding";
				}
				byte[] array = iv;
				string text5;
				if ((text5 = text) != null)
				{
					if (<PrivateImplementationDetails>{BF4AB405-4DF6-41D5-BBC1-86C0068818F1}.$$method0x6000a34-1 == null)
					{
						<PrivateImplementationDetails>{BF4AB405-4DF6-41D5-BBC1-86C0068818F1}.$$method0x6000a34-1 = new Dictionary<string, int>(10)
						{
							{ "AES-128", 0 },
							{ "AES-192", 1 },
							{ "AES-256", 2 },
							{ "BF", 3 },
							{ "DES", 4 },
							{ "DES-EDE", 5 },
							{ "DES-EDE3", 6 },
							{ "RC2", 7 },
							{ "RC2-40", 8 },
							{ "RC2-64", 9 }
						};
					}
					int num;
					if (<PrivateImplementationDetails>{BF4AB405-4DF6-41D5-BBC1-86C0068818F1}.$$method0x6000a34-1.TryGetValue(text5, out num))
					{
						string text6;
						switch (num)
						{
						case 0:
						case 1:
						case 2:
							text6 = "AES";
							if (array.Length > 8)
							{
								array = new byte[8];
								Array.Copy(iv, 0, array, 0, array.Length);
							}
							break;
						case 3:
							text6 = "BLOWFISH";
							break;
						case 4:
							text6 = "DES";
							break;
						case 5:
						case 6:
							text6 = "DESede";
							break;
						case 7:
						case 8:
						case 9:
							text6 = "RC2";
							break;
						default:
							goto IL_01A7;
						}
						string text7 = string.Concat(new string[] { text6, "/", text2, "/", text4 });
						IBufferedCipher cipher = CipherUtilities.GetCipher(text7);
						ICipherParameters cipherParameters = PemUtilities.GetCipherParameters(password, text, array);
						if (text2 != "ECB")
						{
							cipherParameters = new ParametersWithIV(cipherParameters, iv);
						}
						cipher.Init(encrypt, cipherParameters);
						return cipher.DoFinal(bytes);
					}
				}
				IL_01A7:
				throw new EncryptionException("Unknown DEK algorithm: " + dekAlgName);
			}
			IL_006D:
			throw new EncryptionException("Unknown DEK algorithm: " + dekAlgName);
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x00036E6C File Offset: 0x00035E6C
		private static ICipherParameters GetCipherParameters(char[] password, string baseAlg, byte[] salt)
		{
			if (baseAlg != null)
			{
				if (<PrivateImplementationDetails>{BF4AB405-4DF6-41D5-BBC1-86C0068818F1}.$$method0x6000a35-1 == null)
				{
					<PrivateImplementationDetails>{BF4AB405-4DF6-41D5-BBC1-86C0068818F1}.$$method0x6000a35-1 = new Dictionary<string, int>(10)
					{
						{ "AES-128", 0 },
						{ "AES-192", 1 },
						{ "AES-256", 2 },
						{ "BF", 3 },
						{ "DES", 4 },
						{ "DES-EDE", 5 },
						{ "DES-EDE3", 6 },
						{ "RC2", 7 },
						{ "RC2-40", 8 },
						{ "RC2-64", 9 }
					};
				}
				int num;
				if (<PrivateImplementationDetails>{BF4AB405-4DF6-41D5-BBC1-86C0068818F1}.$$method0x6000a35-1.TryGetValue(baseAlg, out num))
				{
					int num2;
					string text;
					switch (num)
					{
					case 0:
						num2 = 128;
						text = "AES128";
						break;
					case 1:
						num2 = 192;
						text = "AES192";
						break;
					case 2:
						num2 = 256;
						text = "AES256";
						break;
					case 3:
						num2 = 128;
						text = "BLOWFISH";
						break;
					case 4:
						num2 = 64;
						text = "DES";
						break;
					case 5:
						num2 = 128;
						text = "DESEDE";
						break;
					case 6:
						num2 = 192;
						text = "DESEDE3";
						break;
					case 7:
						num2 = 128;
						text = "RC2";
						break;
					case 8:
						num2 = 40;
						text = "RC2";
						break;
					case 9:
						num2 = 64;
						text = "RC2";
						break;
					default:
						goto IL_0166;
					}
					OpenSslPbeParametersGenerator openSslPbeParametersGenerator = new OpenSslPbeParametersGenerator();
					openSslPbeParametersGenerator.Init(PbeParametersGenerator.Pkcs5PasswordToBytes(password), salt);
					return openSslPbeParametersGenerator.GenerateDerivedParameters(text, num2);
				}
			}
			IL_0166:
			return null;
		}
	}
}
