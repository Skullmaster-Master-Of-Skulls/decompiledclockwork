using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x02000218 RID: 536
	public sealed class RSA15EncryptionFormatter : AsymmetricEncryptionFormatter
	{
		// Token: 0x06000F42 RID: 3906 RVA: 0x00043145 File Offset: 0x00042145
		public RSA15EncryptionFormatter()
		{
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x0004314D File Offset: 0x0004214D
		public RSA15EncryptionFormatter(RSA key)
		{
			this.SetKey(key);
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000F44 RID: 3908 RVA: 0x0004315C File Offset: 0x0004215C
		public override string AlgorithmURI
		{
			get
			{
				return "http://www.w3.org/2001/04/xmlenc#rsa-1_5";
			}
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x00043164 File Offset: 0x00042164
		public override byte[] Decrypt(byte[] data)
		{
			if (this._key is RSACryptoServiceProvider)
			{
				return ((RSACryptoServiceProvider)this._key).Decrypt(data, false);
			}
			if (this._key is RSACryptoServiceProvider)
			{
				return ((RSACryptoServiceProvider)this._key).Decrypt(data, false);
			}
			return this._key.DecryptValue(data);
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x000431C0 File Offset: 0x000421C0
		public override byte[] Encrypt(byte[] data)
		{
			if (this._key is RSACryptoServiceProvider)
			{
				return ((RSACryptoServiceProvider)this._key).Encrypt(data, false);
			}
			if (this._key is RSACryptoServiceProvider)
			{
				return ((RSACryptoServiceProvider)this._key).Encrypt(data, false);
			}
			return this._key.EncryptValue(data);
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x00043219 File Offset: 0x00042219
		public override void SetKey(AsymmetricAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException();
			}
			if (!(key is RSA))
			{
				throw new ArgumentException(SR.GetString("WSE2384"));
			}
			this._key = (RSA)key;
		}

		// Token: 0x04000932 RID: 2354
		private RSA _key;
	}
}
