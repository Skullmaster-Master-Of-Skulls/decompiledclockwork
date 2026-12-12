using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x0200021E RID: 542
	public sealed class TripleDESKeyExchangeFormatter : SymmetricKeyExchangeFormatter
	{
		// Token: 0x06000F74 RID: 3956 RVA: 0x00043C74 File Offset: 0x00042C74
		public TripleDESKeyExchangeFormatter()
		{
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x00043C7C File Offset: 0x00042C7C
		public TripleDESKeyExchangeFormatter(TripleDES key)
			: base(key)
		{
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000F76 RID: 3958 RVA: 0x00043C85 File Offset: 0x00042C85
		public override string AlgorithmURI
		{
			get
			{
				return "http://www.w3.org/2001/04/xmlenc#kw-tripledes";
			}
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x00043C8C File Offset: 0x00042C8C
		public override byte[] DecryptKey(byte[] cipherKey)
		{
			TripleDES tripleDES = (TripleDES)this.Key;
			if (cipherKey.Length != 32 && cipherKey.Length != 40 && cipherKey.Length != 48)
			{
				throw new CryptographicException(SR.GetString("WSE2401"));
			}
			tripleDES.Mode = CipherMode.CBC;
			tripleDES.Padding = PaddingMode.None;
			ICryptoTransform cryptoTransform = tripleDES.CreateDecryptor(tripleDES.Key, TripleDESKeyExchangeFormatter.s_rgbTripleDES_KW_IV);
			byte[] array = cryptoTransform.TransformFinalBlock(cipherKey, 0, cipherKey.Length);
			Array.Reverse(array);
			byte[] array2 = new byte[8];
			Buffer.BlockCopy(array, 0, array2, 0, 8);
			byte[] array3 = new byte[array.Length - array2.Length];
			Buffer.BlockCopy(array, 8, array3, 0, array3.Length);
			ICryptoTransform cryptoTransform2 = tripleDES.CreateDecryptor(tripleDES.Key, array2);
			byte[] array4 = cryptoTransform2.TransformFinalBlock(array3, 0, array3.Length);
			byte[] array5 = new byte[array4.Length - 8];
			Buffer.BlockCopy(array4, 0, array5, 0, array5.Length);
			SHA1 sha = SHA1.Create();
			byte[] array6 = sha.ComputeHash(array5);
			int i = array5.Length;
			int num = 0;
			while (i < array4.Length)
			{
				if (array4[i] != array6[num])
				{
					throw new CryptographicException(SR.GetString("WSE2400"));
				}
				i++;
				num++;
			}
			return array5;
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x00043DB4 File Offset: 0x00042DB4
		public override byte[] EncryptKey(byte[] plainKey)
		{
			byte[] key = this.Key.Key;
			SHA1 sha = SHA1.Create();
			byte[] array = sha.ComputeHash(plainKey);
			RNGCryptoServiceProvider rngcryptoServiceProvider = new RNGCryptoServiceProvider();
			byte[] array2 = new byte[8];
			rngcryptoServiceProvider.GetBytes(array2);
			byte[] array3 = new byte[plainKey.Length + 8];
			TripleDES tripleDES = TripleDES.Create();
			tripleDES.Padding = PaddingMode.None;
			ICryptoTransform cryptoTransform = tripleDES.CreateEncryptor(key, array2);
			Buffer.BlockCopy(plainKey, 0, array3, 0, plainKey.Length);
			Buffer.BlockCopy(array, 0, array3, plainKey.Length, 8);
			byte[] array4 = cryptoTransform.TransformFinalBlock(array3, 0, array3.Length);
			byte[] array5 = new byte[array2.Length + array4.Length];
			Buffer.BlockCopy(array2, 0, array5, 0, array2.Length);
			Buffer.BlockCopy(array4, 0, array5, array2.Length, array4.Length);
			Array.Reverse(array5);
			ICryptoTransform cryptoTransform2 = tripleDES.CreateEncryptor(key, TripleDESKeyExchangeFormatter.s_rgbTripleDES_KW_IV);
			return cryptoTransform2.TransformFinalBlock(array5, 0, array5.Length);
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000F79 RID: 3961 RVA: 0x00043E97 File Offset: 0x00042E97
		// (set) Token: 0x06000F7A RID: 3962 RVA: 0x00043EA0 File Offset: 0x00042EA0
		public override SymmetricAlgorithm Key
		{
			get
			{
				return base.Key;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Key");
				}
				if (!(value is TripleDES))
				{
					throw new ArgumentNullException("Key");
				}
				if (value.KeySize != 192)
				{
					throw new CryptographicException(SR.GetString("WSE2402"));
				}
				base.Key = value;
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000F7B RID: 3963 RVA: 0x00043EF2 File Offset: 0x00042EF2
		// (set) Token: 0x06000F7C RID: 3964 RVA: 0x00043F0C File Offset: 0x00042F0C
		public override byte[] KeyBytes
		{
			get
			{
				if (this.Key != null)
				{
					return this.Key.Key;
				}
				return null;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("KeyBytes");
				}
				if (value.Length != 24)
				{
					throw new CryptographicException(SR.GetString("WSE2403"));
				}
				TripleDES tripleDES = TripleDES.Create();
				tripleDES.KeySize = 192;
				tripleDES.Key = value;
				tripleDES.Padding = PaddingMode.None;
				base.Key = tripleDES;
			}
		}

		// Token: 0x04000939 RID: 2361
		private static readonly byte[] s_rgbTripleDES_KW_IV = new byte[] { 74, 221, 162, 44, 121, 232, 33, 5 };
	}
}
