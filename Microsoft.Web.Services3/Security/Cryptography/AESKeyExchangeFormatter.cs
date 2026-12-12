using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x02000206 RID: 518
	public abstract class AESKeyExchangeFormatter : SymmetricKeyExchangeFormatter
	{
		// Token: 0x06000EEA RID: 3818 RVA: 0x00042344 File Offset: 0x00041344
		protected AESKeyExchangeFormatter()
		{
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x0004234C File Offset: 0x0004134C
		protected AESKeyExchangeFormatter(Rijndael key)
			: base(key)
		{
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x00042358 File Offset: 0x00041358
		public override byte[] DecryptKey(byte[] cipherKey)
		{
			if (cipherKey == null)
			{
				throw new ArgumentNullException("cipherKey");
			}
			int num = (cipherKey.Length >> 3) - 1;
			if (cipherKey.Length % 8 != 0 || num <= 0)
			{
				throw new CryptographicException(SR.GetString("WSE2373"));
			}
			byte[] array = new byte[num << 3];
			Rijndael rijndael = (Rijndael)this.Key;
			rijndael.Mode = CipherMode.ECB;
			rijndael.Padding = PaddingMode.None;
			ICryptoTransform cryptoTransform = rijndael.CreateDecryptor();
			if (num == 1)
			{
				byte[] array2 = cryptoTransform.TransformFinalBlock(cipherKey, 0, cipherKey.Length);
				for (int i = 0; i < 8; i++)
				{
					if (array2[i] != AESKeyExchangeFormatter.AES_KW_IV[i])
					{
						throw new CryptographicException(SR.GetString("WSE2371"));
					}
				}
				Buffer.BlockCopy(array2, 8, array, 0, 8);
				return array;
			}
			Buffer.BlockCopy(cipherKey, 8, array, 0, array.Length);
			byte[] array3 = new byte[8];
			byte[] array4 = new byte[16];
			Buffer.BlockCopy(cipherKey, 0, array3, 0, 8);
			for (int j = 5; j >= 0; j--)
			{
				for (int k = num; k >= 1; k--)
				{
					long num2 = (long)(k + j * num);
					for (int l = 0; l < 8; l++)
					{
						byte b = (byte)((num2 >> 8 * (7 - l)) & 255L);
						byte[] array5 = array3;
						int num3 = l;
						array5[num3] ^= b;
					}
					Buffer.BlockCopy(array3, 0, array4, 0, 8);
					Buffer.BlockCopy(array, 8 * (k - 1), array4, 8, 8);
					byte[] array6 = cryptoTransform.TransformFinalBlock(array4, 0, 16);
					Buffer.BlockCopy(array6, 8, array, 8 * (k - 1), 8);
					Buffer.BlockCopy(array6, 0, array3, 0, 8);
				}
			}
			for (int m = 0; m < 8; m++)
			{
				if (array3[m] != AESKeyExchangeFormatter.AES_KW_IV[m])
				{
					throw new CryptographicException(SR.GetString("WSE2371"));
				}
			}
			return array;
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x00042524 File Offset: 0x00041524
		public override byte[] EncryptKey(byte[] plainKey)
		{
			if (plainKey == null)
			{
				throw new ArgumentNullException("plainKey");
			}
			int num = plainKey.Length >> 3;
			if (plainKey.Length % 8 != 0 || num <= 0)
			{
				throw new CryptographicException(SR.GetString("WSE2373"));
			}
			Rijndael rijndael = (Rijndael)this.Key;
			rijndael.Mode = CipherMode.ECB;
			rijndael.Padding = PaddingMode.None;
			ICryptoTransform cryptoTransform = rijndael.CreateEncryptor();
			if (num == 1)
			{
				byte[] array = new byte[AESKeyExchangeFormatter.AES_KW_IV.Length + plainKey.Length];
				Buffer.BlockCopy(AESKeyExchangeFormatter.AES_KW_IV, 0, array, 0, AESKeyExchangeFormatter.AES_KW_IV.Length);
				Buffer.BlockCopy(plainKey, 0, array, AESKeyExchangeFormatter.AES_KW_IV.Length, plainKey.Length);
				return cryptoTransform.TransformFinalBlock(array, 0, array.Length);
			}
			byte[] array2 = new byte[num + 1 << 3];
			Buffer.BlockCopy(plainKey, 0, array2, 8, plainKey.Length);
			byte[] array3 = new byte[8];
			byte[] array4 = new byte[16];
			Buffer.BlockCopy(AESKeyExchangeFormatter.AES_KW_IV, 0, array3, 0, 8);
			for (int i = 0; i <= 5; i++)
			{
				for (int j = 1; j <= num; j++)
				{
					long num2 = (long)(j + i * num);
					Buffer.BlockCopy(array3, 0, array4, 0, 8);
					Buffer.BlockCopy(array2, 8 * j, array4, 8, 8);
					byte[] array5 = cryptoTransform.TransformFinalBlock(array4, 0, 16);
					for (int k = 0; k < 8; k++)
					{
						byte b = (byte)((num2 >> 8 * (7 - k)) & 255L);
						array3[k] = b ^ array5[k];
					}
					Buffer.BlockCopy(array5, 8, array2, 8 * j, 8);
				}
			}
			Buffer.BlockCopy(array3, 0, array2, 0, 8);
			return array2;
		}

		// Token: 0x04000924 RID: 2340
		private static readonly byte[] AES_KW_IV = new byte[] { 166, 166, 166, 166, 166, 166, 166, 166 };
	}
}
