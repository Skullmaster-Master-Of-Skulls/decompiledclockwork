using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x0200021A RID: 538
	public sealed class RSAOAEPKeyExchangeFormatter : AsymmetricKeyExchangeFormatter
	{
		// Token: 0x06000F4E RID: 3918 RVA: 0x0004337A File Offset: 0x0004237A
		public RSAOAEPKeyExchangeFormatter()
		{
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x0004338D File Offset: 0x0004238D
		public RSAOAEPKeyExchangeFormatter(AsymmetricAlgorithm key)
			: base(key)
		{
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000F50 RID: 3920 RVA: 0x000433A1 File Offset: 0x000423A1
		public override string AlgorithmURI
		{
			get
			{
				return "http://www.w3.org/2001/04/xmlenc#rsa-oaep-mgf1p";
			}
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x000433A8 File Offset: 0x000423A8
		public override byte[] DecryptKey(byte[] cipherKey)
		{
			if (this._key is RSACryptoServiceProvider)
			{
				byte[] array = null;
				try
				{
					array = ((RSACryptoServiceProvider)this._key).Decrypt(cipherKey, true);
				}
				catch (CryptographicException ex)
				{
					throw new CryptographicException(SR.GetString("WSE593"), ex);
				}
				return array;
			}
			if (this._key is RSACryptoServiceProvider)
			{
				return ((RSACryptoServiceProvider)this._key).Decrypt(cipherKey, true);
			}
			RSAOAEPKeyExchangeDeformatter rsaoaepkeyExchangeDeformatter = new RSAOAEPKeyExchangeDeformatter();
			rsaoaepkeyExchangeDeformatter.SetKey(this._key);
			rsaoaepkeyExchangeDeformatter.Parameters = this._parameters;
			return rsaoaepkeyExchangeDeformatter.DecryptKeyExchange(cipherKey);
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x00043444 File Offset: 0x00042444
		public override byte[] EncryptKey(byte[] plainKey)
		{
			if (this._key is RSACryptoServiceProvider)
			{
				return ((RSACryptoServiceProvider)this._key).Encrypt(plainKey, true);
			}
			if (this._key is RSACryptoServiceProvider)
			{
				return ((RSACryptoServiceProvider)this._key).Encrypt(plainKey, true);
			}
			RSAOAEPKeyExchangeFormatter rsaoaepkeyExchangeFormatter = new RSAOAEPKeyExchangeFormatter();
			rsaoaepkeyExchangeFormatter.SetKey(this._key);
			this._parameters = rsaoaepkeyExchangeFormatter.Parameters;
			return rsaoaepkeyExchangeFormatter.CreateKeyExchange(plainKey);
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000F53 RID: 3923 RVA: 0x000434B6 File Offset: 0x000424B6
		// (set) Token: 0x06000F54 RID: 3924 RVA: 0x000434BE File Offset: 0x000424BE
		public override string Parameters
		{
			get
			{
				return this._parameters;
			}
			set
			{
				this._parameters = value;
			}
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x000434C7 File Offset: 0x000424C7
		public override void SetKey(AsymmetricAlgorithm key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (!(key is RSA))
			{
				throw new ArgumentException(SR.GetString("WSE2103"));
			}
			this._key = (RSA)key;
		}

		// Token: 0x04000935 RID: 2357
		private RSA _key;

		// Token: 0x04000936 RID: 2358
		private string _parameters = "<ds:DigestMethod xmlns:ds=\"http://www.w3.org/2000/09/xmldsig#\" Algorithm=\"http://www.w3.org/2000/09/xmldsig#sha1\" />";
	}
}
