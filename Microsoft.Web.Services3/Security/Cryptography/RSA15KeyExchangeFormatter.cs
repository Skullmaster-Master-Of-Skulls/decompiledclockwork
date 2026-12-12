using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x02000219 RID: 537
	public sealed class RSA15KeyExchangeFormatter : AsymmetricKeyExchangeFormatter
	{
		// Token: 0x06000F48 RID: 3912 RVA: 0x00043248 File Offset: 0x00042248
		public RSA15KeyExchangeFormatter()
		{
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x0004325B File Offset: 0x0004225B
		public RSA15KeyExchangeFormatter(AsymmetricAlgorithm key)
			: base(key)
		{
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000F4A RID: 3914 RVA: 0x0004326F File Offset: 0x0004226F
		public override string AlgorithmURI
		{
			get
			{
				return "http://www.w3.org/2001/04/xmlenc#rsa-1_5";
			}
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x00043278 File Offset: 0x00042278
		public override byte[] DecryptKey(byte[] cipherKey)
		{
			if (this._key is RSACryptoServiceProvider)
			{
				byte[] array = null;
				try
				{
					array = ((RSACryptoServiceProvider)this._key).Decrypt(cipherKey, false);
				}
				catch (CryptographicException ex)
				{
					throw new CryptographicException(SR.GetString("WSE593"), ex);
				}
				return array;
			}
			RSAPKCS1KeyExchangeDeformatter rsapkcs1KeyExchangeDeformatter = new RSAPKCS1KeyExchangeDeformatter();
			rsapkcs1KeyExchangeDeformatter.SetKey(this._key);
			rsapkcs1KeyExchangeDeformatter.Parameters = this._parameters;
			return rsapkcs1KeyExchangeDeformatter.DecryptKeyExchange(cipherKey);
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x000432F4 File Offset: 0x000422F4
		public override byte[] EncryptKey(byte[] plainKey)
		{
			if (this._key is RSACryptoServiceProvider)
			{
				return ((RSACryptoServiceProvider)this._key).Encrypt(plainKey, false);
			}
			RSAPKCS1KeyExchangeFormatter rsapkcs1KeyExchangeFormatter = new RSAPKCS1KeyExchangeFormatter();
			rsapkcs1KeyExchangeFormatter.SetKey(this._key);
			this._parameters = rsapkcs1KeyExchangeFormatter.Parameters;
			return rsapkcs1KeyExchangeFormatter.CreateKeyExchange(plainKey);
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x00043346 File Offset: 0x00042346
		public override void SetKey(AsymmetricAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (!(key is RSA))
			{
				throw new ArgumentException(SR.GetString("WSE2385"));
			}
			this._key = (RSA)key;
		}

		// Token: 0x04000933 RID: 2355
		private RSA _key;

		// Token: 0x04000934 RID: 2356
		private string _parameters = string.Empty;
	}
}
