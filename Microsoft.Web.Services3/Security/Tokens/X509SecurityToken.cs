using System;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Security.Principal;
using System.Xml;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Security.Configuration;
using Microsoft.Web.Services3.Security.Cryptography;
using Microsoft.Web.Services3.Security.X509;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x02000242 RID: 578
	public sealed class X509SecurityToken : BinarySecurityToken
	{
		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06001136 RID: 4406 RVA: 0x0004BB21 File Offset: 0x0004AB21
		public override IIdentity Identity
		{
			get
			{
				if (this.Principal != null)
				{
					return this.Principal.Identity;
				}
				return new GenericIdentity(this._certificate.SubjectName.Name);
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06001137 RID: 4407 RVA: 0x0004BB4C File Offset: 0x0004AB4C
		// (set) Token: 0x06001138 RID: 4408 RVA: 0x0004BB7A File Offset: 0x0004AB7A
		public override KeyInfo UnattachedReference
		{
			get
			{
				if (!this.wasUnattachedReferenceSet && WebServicesConfiguration.SecurityConfiguration.SkiMode == X509CertificateSkiMode.IssuerSerial)
				{
					this.UnattachedReference = X509Util.CreateIssuerSerialReference(this._certificate);
				}
				return base.UnattachedReference;
			}
			set
			{
				base.UnattachedReference = value;
				this.wasUnattachedReferenceSet = true;
			}
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x0004BB8A File Offset: 0x0004AB8A
		public X509SecurityToken(X509Certificate2 certificate)
			: base("http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509v3", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509v3")
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			this._certificate = certificate;
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x0004BBB1 File Offset: 0x0004ABB1
		public X509SecurityToken(XmlElement element)
			: base(element, "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509v3", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509v3")
		{
			if (this._certificate == null)
			{
				throw new SecurityFault("An invalid security token was provided", SecurityFault.InvalidSecurityTokenCode);
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x0600113B RID: 4411 RVA: 0x0004BBDC File Offset: 0x0004ABDC
		// (set) Token: 0x0600113C RID: 4412 RVA: 0x0004BBE4 File Offset: 0x0004ABE4
		public X509Certificate2 Certificate
		{
			get
			{
				return this._certificate;
			}
			set
			{
				if (this._certificate == null)
				{
					throw new ArgumentNullException("Certificate");
				}
				this._certificate = value;
			}
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x0004BC00 File Offset: 0x0004AC00
		public override bool Equals(SecurityToken token)
		{
			if (token == null || token.GetType() != base.GetType())
			{
				return false;
			}
			X509SecurityToken x509SecurityToken = (X509SecurityToken)token;
			return Utility.CompareArray(X509Util.GetKeyIdentifier(this.Certificate), X509Util.GetKeyIdentifier(x509SecurityToken.Certificate));
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x0004BC42 File Offset: 0x0004AC42
		public override int GetHashCode()
		{
			return this.Certificate.GetHashCode();
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x0600113F RID: 4415 RVA: 0x0004BC50 File Offset: 0x0004AC50
		public override bool IsCurrent
		{
			get
			{
				if (this._certificate == null)
				{
					throw new InvalidOperationException();
				}
				DateTime now = DateTime.Now;
				return now.CompareTo(this._certificate.NotBefore) > 0 && now.CompareTo(this._certificate.NotAfter) < 0;
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06001140 RID: 4416 RVA: 0x0004BCA0 File Offset: 0x0004ACA0
		public override KeyAlgorithm Key
		{
			get
			{
				if (this._key == null)
				{
					Microsoft.Web.Services3.Security.Cryptography.RSA rsa = null;
					X509SecurityTokenManager x509SecurityTokenManager = SecurityTokenManager.GetSecurityTokenManagerByTokenType("http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509v3") as X509SecurityTokenManager;
					if (x509SecurityTokenManager == null)
					{
						throw new InvalidOperationException("Failed to access the X509SecurityTokenManager, check configuration");
					}
					rsa = KeyAlgorithm.Create(x509SecurityTokenManager.DefaultKeyAlgorithm) as Microsoft.Web.Services3.Security.Cryptography.RSA;
					if (rsa == null)
					{
						throw new InvalidOperationException("Failed to create RSA KeyAlgorithm named " + x509SecurityTokenManager.DefaultKeyAlgorithm);
					}
					try
					{
						rsa.Key = X509Util.GetKey(this._certificate);
					}
					catch
					{
						rsa.Key = this._certificate.PublicKey.Key;
					}
					rsa.DefaultSessionKeyAlgorithm = x509SecurityTokenManager.DefaultSessionKeyAlgorithm;
					this._key = rsa;
				}
				return this._key;
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06001141 RID: 4417 RVA: 0x0004BD58 File Offset: 0x0004AD58
		public override KeyIdentifier KeyIdentifier
		{
			get
			{
				if (this._certificate == null)
				{
					throw new InvalidOperationException();
				}
				return X509Util.GetKeyIdentifier(this._certificate, WebServicesConfiguration.SecurityConfiguration.SkiMode);
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06001142 RID: 4418 RVA: 0x0004BD80 File Offset: 0x0004AD80
		public KeyAlgorithm PublicKey
		{
			get
			{
				if (this._publicKey == null)
				{
					Microsoft.Web.Services3.Security.Cryptography.RSA rsa;
					if (this._key == null)
					{
						X509SecurityTokenManager x509SecurityTokenManager = SecurityTokenManager.GetSecurityTokenManagerByTokenType("http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509v3") as X509SecurityTokenManager;
						if (x509SecurityTokenManager == null)
						{
							throw new InvalidOperationException("Failed to access the X509SecurityTokenManager, check configuration");
						}
						rsa = KeyAlgorithm.Create(x509SecurityTokenManager.DefaultKeyAlgorithm) as Microsoft.Web.Services3.Security.Cryptography.RSA;
						if (rsa == null)
						{
							throw new InvalidOperationException("Failed to create RSA KeyAlgorithm named " + x509SecurityTokenManager.DefaultKeyAlgorithm);
						}
						rsa.Key = this._certificate.PublicKey.Key;
						rsa.DefaultSessionKeyAlgorithm = x509SecurityTokenManager.DefaultSessionKeyAlgorithm;
					}
					else
					{
						rsa = this._key;
					}
					this._publicKey = rsa;
				}
				return this._publicKey;
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06001143 RID: 4419 RVA: 0x0004BE22 File Offset: 0x0004AE22
		// (set) Token: 0x06001144 RID: 4420 RVA: 0x0004BE39 File Offset: 0x0004AE39
		public override byte[] RawData
		{
			get
			{
				if (this._certificate != null)
				{
					return this._certificate.GetRawCertData();
				}
				return null;
			}
			set
			{
				if (value == null || value.Length == 0)
				{
					throw new ArgumentNullException("RawData");
				}
				this._certificate = new X509Certificate2(value);
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06001145 RID: 4421 RVA: 0x0004BE5A File Offset: 0x0004AE5A
		// (set) Token: 0x06001146 RID: 4422 RVA: 0x0004BE64 File Offset: 0x0004AE64
		public override string ValueType
		{
			get
			{
				return base.ValueType;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("ValueType");
				}
				if (value != "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509v3")
				{
					throw new SecurityFormatException(SR.GetString("WSE532", new object[] { "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd" }));
				}
				base.ValueType = value;
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06001147 RID: 4423 RVA: 0x0004BEB3 File Offset: 0x0004AEB3
		public override bool SupportsDataEncryption
		{
			get
			{
				if (this._certificate == null)
				{
					throw new InvalidOperationException();
				}
				return X509Util.SupportsKeyEncipherment(this._certificate);
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06001148 RID: 4424 RVA: 0x0004BECE File Offset: 0x0004AECE
		public override bool SupportsDigitalSignature
		{
			get
			{
				if (this._certificate == null)
				{
					throw new InvalidOperationException();
				}
				return X509Util.SupportsDigitalSignature(this._certificate);
			}
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x0004BEE9 File Offset: 0x0004AEE9
		public void Verify()
		{
			if (this._certificate == null || !X509Util.IsCurrent(this._certificate))
			{
				throw new SecurityFault("An invalid security token was provided", SecurityFault.InvalidSecurityTokenCode);
			}
			if (WebServicesConfiguration.SecurityConfiguration.VerifyTrust)
			{
				this.VerifyTrust();
			}
		}

		// Token: 0x0600114A RID: 4426 RVA: 0x0004BF24 File Offset: 0x0004AF24
		private void VerifyTrust()
		{
			X509Certificate2Collection x509Certificate2Collection = null;
			X509Store x509Store = new X509Store(StoreName.Disallowed, WebServicesConfiguration.SecurityConfiguration.StoreLocation);
			x509Store.Open(OpenFlags.ReadOnly);
			try
			{
				x509Certificate2Collection = x509Store.Certificates;
				foreach (X509Certificate2 x509Certificate in x509Certificate2Collection)
				{
					if (x509Certificate.Thumbprint.Equals(this._certificate.Thumbprint))
					{
						throw new SecurityException(SR.GetString("WSE521", new object[] { this._certificate.Subject }));
					}
				}
			}
			finally
			{
				foreach (X509Certificate2 x509Certificate2 in x509Certificate2Collection)
				{
					x509Certificate2.Reset();
				}
				x509Store.Close();
			}
			bool flag = false;
			if (WebServicesConfiguration.SecurityConfiguration.VerificationMode == VerificationMode.TrustedPeopleOnly || WebServicesConfiguration.SecurityConfiguration.VerificationMode == VerificationMode.TrustedPeopleOrChain)
			{
				x509Store = new X509Store(StoreName.TrustedPeople, WebServicesConfiguration.SecurityConfiguration.StoreLocation);
				x509Store.Open(OpenFlags.ReadOnly);
				try
				{
					x509Certificate2Collection = x509Store.Certificates;
					foreach (X509Certificate2 x509Certificate3 in x509Certificate2Collection)
					{
						if (X509Util.IsCurrent(x509Certificate3) && x509Certificate3.Thumbprint.Equals(this._certificate.Thumbprint))
						{
							flag = true;
							break;
						}
					}
				}
				finally
				{
					foreach (X509Certificate2 x509Certificate4 in x509Certificate2Collection)
					{
						x509Certificate4.Reset();
					}
					x509Store.Close();
				}
			}
			if (!flag)
			{
				if (WebServicesConfiguration.SecurityConfiguration.AllowTestRoot || WebServicesConfiguration.SecurityConfiguration.VerificationMode == VerificationMode.TrustedPeopleOrChain || WebServicesConfiguration.SecurityConfiguration.VerificationMode == VerificationMode.ChainOnly)
				{
					X509Chain x509Chain;
					if (WebServicesConfiguration.SecurityConfiguration.StoreLocation == StoreLocation.LocalMachine)
					{
						x509Chain = new X509Chain(true);
					}
					else
					{
						x509Chain = new X509Chain(false);
					}
					try
					{
						this.VerifyChain(x509Chain);
						return;
					}
					finally
					{
						foreach (X509ChainElement x509ChainElement in x509Chain.ChainElements)
						{
							x509ChainElement.Certificate.Reset();
						}
						x509Chain.Reset();
					}
				}
				throw new SecurityException(SR.GetString("WSE3003"));
			}
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x0004C14C File Offset: 0x0004B14C
		private void VerifyChain(X509Chain chain)
		{
			bool flag = false;
			string text = null;
			try
			{
				if (WebServicesConfiguration.SecurityConfiguration.VerificationMode == VerificationMode.TrustedPeopleOrChain || WebServicesConfiguration.SecurityConfiguration.VerificationMode == VerificationMode.ChainOnly)
				{
					chain.ChainPolicy.RevocationMode = WebServicesConfiguration.SecurityConfiguration.RevocationMode;
					flag = chain.Build(this._certificate);
				}
			}
			catch (CryptographicException ex)
			{
				text = ex.Message;
			}
			if (!flag && WebServicesConfiguration.SecurityConfiguration.AllowTestRoot)
			{
				foreach (X509ChainElement x509ChainElement in chain.ChainElements)
				{
					if (!Utility.CompareArray(x509ChainElement.Certificate.GetCertHash(), this._certificate.GetCertHash()) && x509ChainElement.Certificate.Subject.Contains("Root Agency"))
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				return;
			}
			if (text == null || text.Length == 0)
			{
				throw new SecurityException(SR.GetString("WSE3003"));
			}
			throw new SecurityException(SR.GetString("WSE537", new object[] { text }));
		}

		// Token: 0x040009C1 RID: 2497
		private X509Certificate2 _certificate;

		// Token: 0x040009C2 RID: 2498
		private Microsoft.Web.Services3.Security.Cryptography.RSA _key;

		// Token: 0x040009C3 RID: 2499
		private Microsoft.Web.Services3.Security.Cryptography.RSA _publicKey;

		// Token: 0x040009C4 RID: 2500
		private bool wasUnattachedReferenceSet;
	}
}
