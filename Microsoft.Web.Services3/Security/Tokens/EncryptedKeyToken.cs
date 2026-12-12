using System;
using System.Security.Cryptography;
using System.Xml;
using Microsoft.Web.Services3.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x02000228 RID: 552
	public class EncryptedKeyToken : SecurityToken, IDerivableToken
	{
		// Token: 0x06001001 RID: 4097 RVA: 0x00046480 File Offset: 0x00045480
		public EncryptedKeyToken(SecurityToken encryptingToken)
			: base("http://docs.oasis-open.org/wss/oasis-wss-soap-message-security-1.1#EncryptedKey")
		{
			if (encryptingToken == null)
			{
				throw new ArgumentNullException("encryptingToken");
			}
			this._key = SecurityTokenManager.CreateTokenKeyAlgorithm("http://docs.oasis-open.org/wss/oasis-wss-soap-message-security-1.1#EncryptedKey", typeof(SymmetricKeyAlgorithm)) as SymmetricKeyAlgorithm;
			this._key.GenerateKey();
			this._encryptedKey = new EncryptedKey(encryptingToken, this._key.KeyBytes);
			this._encryptedKey.Id = this.Id;
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x000464F8 File Offset: 0x000454F8
		public EncryptedKeyToken(SecurityToken encryptingToken, byte[] keyData)
			: base("http://docs.oasis-open.org/wss/oasis-wss-soap-message-security-1.1#EncryptedKey")
		{
			if (encryptingToken == null)
			{
				throw new ArgumentNullException("encryptingToken");
			}
			if (keyData == null || keyData.Length == 0)
			{
				throw new ArgumentNullException("keyData");
			}
			this._encryptedKey = new EncryptedKey(encryptingToken, keyData);
			this._encryptedKey.Id = this.Id;
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x0004654F File Offset: 0x0004554F
		public EncryptedKeyToken(XmlElement element)
			: base("http://docs.oasis-open.org/wss/oasis-wss-soap-message-security-1.1#EncryptedKey")
		{
			this.LoadXml(element);
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06001004 RID: 4100 RVA: 0x00046563 File Offset: 0x00045563
		public EncryptedKey EncryptedKey
		{
			get
			{
				return this._encryptedKey;
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06001005 RID: 4101 RVA: 0x0004656B File Offset: 0x0004556B
		public byte[] KeyBytes
		{
			get
			{
				return this._encryptedKey.KeyBytes;
			}
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x00046578 File Offset: 0x00045578
		public override bool Equals(SecurityToken token)
		{
			if (token == null || token.GetType() != base.GetType())
			{
				return false;
			}
			EncryptedKeyToken encryptedKeyToken = (EncryptedKeyToken)token;
			return Utility.CompareArray(encryptedKeyToken.EncryptedKey.KeyCipher, this.EncryptedKey.KeyCipher);
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x000465BA File Offset: 0x000455BA
		public override int GetHashCode()
		{
			return Utility.GetHashCode(this.EncryptedKey.KeyCipher);
		}

		// Token: 0x06001008 RID: 4104 RVA: 0x000465CC File Offset: 0x000455CC
		public override XmlElement GetXml(XmlDocument document)
		{
			return this.EncryptedKey.GetXml(document);
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06001009 RID: 4105 RVA: 0x000465DC File Offset: 0x000455DC
		public override KeyAlgorithm Key
		{
			get
			{
				if (this._key == null)
				{
					this._key = SecurityTokenManager.CreateTokenKeyAlgorithm("http://docs.oasis-open.org/wss/oasis-wss-soap-message-security-1.1#EncryptedKey", typeof(SymmetricKeyAlgorithm)) as SymmetricKeyAlgorithm;
					this._key.KeyBytes = this.EncryptedKey.KeyBytes;
				}
				return this._key;
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x0600100A RID: 4106 RVA: 0x0004662C File Offset: 0x0004562C
		public override KeyIdentifier KeyIdentifier
		{
			get
			{
				if (this._keyIdentifier == null)
				{
					SHA1 sha = SHA1.Create();
					byte[] array = sha.ComputeHash(this.EncryptedKey.KeyCipher);
					this._keyIdentifier = new KeyIdentifier(array, "http://docs.oasis-open.org/wss/oasis-wss-soap-message-security-1.1#EncryptedKeySHA1");
				}
				return this._keyIdentifier;
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x0600100B RID: 4107 RVA: 0x00046670 File Offset: 0x00045670
		public override bool IsCurrent
		{
			get
			{
				return this._encryptedKey == null || this._encryptedKey.SecurityToken == null || this._encryptedKey.SecurityToken.IsCurrent;
			}
		}

		// Token: 0x0600100C RID: 4108 RVA: 0x00046699 File Offset: 0x00045699
		public override void LoadXml(XmlElement element)
		{
			this._encryptedKey = new EncryptedKey(element);
			if (this._encryptedKey.Id != null && this._encryptedKey.Id.Length > 0)
			{
				this.Id = this._encryptedKey.Id;
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x0600100D RID: 4109 RVA: 0x000466D8 File Offset: 0x000456D8
		public override bool SupportsDataEncryption
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x0600100E RID: 4110 RVA: 0x000466DB File Offset: 0x000456DB
		public override bool SupportsDigitalSignature
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600100F RID: 4111 RVA: 0x000466E0 File Offset: 0x000456E0
		internal bool IsEncryptedFor(X509SecurityToken x509)
		{
			if (x509 == null)
			{
				throw new ArgumentNullException("x509");
			}
			X509SecurityToken x509SecurityToken = this.EncryptedKey.SecurityToken as X509SecurityToken;
			return x509SecurityToken != null && x509SecurityToken.Certificate.Equals(x509.Certificate);
		}

		// Token: 0x0400095B RID: 2395
		private SymmetricKeyAlgorithm _key;

		// Token: 0x0400095C RID: 2396
		private KeyIdentifier _keyIdentifier;

		// Token: 0x0400095D RID: 2397
		private EncryptedKey _encryptedKey;
	}
}
