using System;
using System.IO;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x0200021B RID: 539
	public sealed class RSASHA1SignatureFormatter : AsymmetricSignatureFormatter
	{
		// Token: 0x06000F56 RID: 3926 RVA: 0x000434FB File Offset: 0x000424FB
		public RSASHA1SignatureFormatter()
		{
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x00043503 File Offset: 0x00042503
		public RSASHA1SignatureFormatter(RSA key)
		{
			this.Key = key;
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000F58 RID: 3928 RVA: 0x00043512 File Offset: 0x00042512
		public override string AlgorithmURI
		{
			get
			{
				return "http://www.w3.org/2000/09/xmldsig#rsa-sha1";
			}
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x0004351C File Offset: 0x0004251C
		public override bool Verify(byte[] signature, byte[] data)
		{
			SHA1 sha = SHA1.Create();
			return this.VerifyHash(signature, sha.ComputeHash(data));
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x00043540 File Offset: 0x00042540
		public override bool Verify(byte[] signature, Stream data)
		{
			SHA1 sha = SHA1.Create();
			return this.VerifyHash(signature, sha.ComputeHash(data));
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x00043564 File Offset: 0x00042564
		private bool VerifyHash(byte[] signature, byte[] rgbHash)
		{
			string text = CryptoConfig.MapNameToOID("SHA1");
			bool flag;
			if (this._key is RSACryptoServiceProvider)
			{
				flag = ((RSACryptoServiceProvider)this._key).VerifyHash(rgbHash, text, signature);
			}
			else if (this._key is RSACryptoServiceProvider)
			{
				flag = ((RSACryptoServiceProvider)this._key).VerifyHash(rgbHash, text, signature);
			}
			else
			{
				int num = this._key.KeySize / 8;
				byte[] array = new byte[num];
				byte[] array2 = CryptoConfig.EncodeOID(text);
				int num2 = array2.Length;
				byte[] array3 = new byte[num2 + 8 + rgbHash.Length];
				array3[0] = 48;
				int num3 = array3.Length - 2;
				array3[1] = (byte)num3;
				array3[2] = 48;
				num3 = array2.Length + 2;
				array3[3] = (byte)num3;
				Buffer.BlockCopy(array2, 0, array3, 4, num2);
				array3[4 + num2] = 5;
				array3[4 + num2 + 1] = 0;
				array3[4 + num2 + 2] = 4;
				array3[4 + num2 + 3] = (byte)rgbHash.Length;
				Buffer.BlockCopy(rgbHash, 0, array3, num2 + 8, rgbHash.Length);
				int num4 = num - rgbHash.Length - array3.Length;
				if (num4 <= 2)
				{
					throw new CryptographicUnexpectedOperationException(SR.GetString("WSE2390"));
				}
				array[0] = 0;
				array[1] = 1;
				for (int i = 2; i < num4 - 1; i++)
				{
					array[i] = byte.MaxValue;
				}
				array[num4 - 1] = 0;
				Buffer.BlockCopy(array3, 0, array, num4, array3.Length);
				Buffer.BlockCopy(rgbHash, 0, array, num4 + array3.Length, rgbHash.Length);
				byte[] array4 = this._key.EncryptValue(signature);
				flag = array4.Equals(array);
			}
			return flag;
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x000436F4 File Offset: 0x000426F4
		public override byte[] Sign(byte[] data)
		{
			SHA1 sha = SHA1.Create();
			return this.SignHash(sha.ComputeHash(data));
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x00043714 File Offset: 0x00042714
		public override byte[] Sign(Stream data)
		{
			SHA1 sha = SHA1.Create();
			return this.SignHash(sha.ComputeHash(data));
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x00043734 File Offset: 0x00042734
		private byte[] SignHash(byte[] rgbHash)
		{
			string text = CryptoConfig.MapNameToOID("SHA1");
			byte[] array;
			if (this._key is RSACryptoServiceProvider)
			{
				array = ((RSACryptoServiceProvider)this._key).SignHash(rgbHash, text);
			}
			else if (this._key is RSACryptoServiceProvider)
			{
				array = ((RSACryptoServiceProvider)this._key).SignHash(rgbHash, text);
			}
			else
			{
				int num = this._key.KeySize / 8;
				byte[] array2 = new byte[num];
				byte[] array3 = CryptoConfig.EncodeOID(text);
				int num2 = array3.Length;
				byte[] array4 = new byte[num2 + 8 + rgbHash.Length];
				array4[0] = 48;
				int num3 = array4.Length - 2;
				array4[1] = (byte)num3;
				array4[2] = 48;
				num3 = array3.Length + 2;
				array4[3] = (byte)num3;
				Buffer.BlockCopy(array3, 0, array4, 4, num2);
				array4[4 + num2] = 5;
				array4[4 + num2 + 1] = 0;
				array4[4 + num2 + 2] = 4;
				array4[4 + num2 + 3] = (byte)rgbHash.Length;
				Buffer.BlockCopy(rgbHash, 0, array4, num2 + 8, rgbHash.Length);
				int num4 = num - rgbHash.Length - array4.Length;
				if (num4 <= 2)
				{
					throw new CryptographicUnexpectedOperationException(SR.GetString("WSE2389"));
				}
				array2[0] = 0;
				array2[1] = 1;
				for (int i = 2; i < num4 - 1; i++)
				{
					array2[i] = byte.MaxValue;
				}
				array2[num4 - 1] = 0;
				Buffer.BlockCopy(array4, 0, array2, num4, array4.Length);
				Buffer.BlockCopy(rgbHash, 0, array2, num4 + array4.Length, rgbHash.Length);
				array = this._key.DecryptValue(array2);
			}
			return array;
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000F5F RID: 3935 RVA: 0x000438B7 File Offset: 0x000428B7
		// (set) Token: 0x06000F60 RID: 3936 RVA: 0x000438BF File Offset: 0x000428BF
		public override AsymmetricAlgorithm Key
		{
			get
			{
				return this._key;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Key");
				}
				if (!(value is RSA))
				{
					throw new ArgumentException(SR.GetString("WSE2388"));
				}
				this._key = (RSA)value;
			}
		}

		// Token: 0x04000937 RID: 2359
		private RSA _key;
	}
}
