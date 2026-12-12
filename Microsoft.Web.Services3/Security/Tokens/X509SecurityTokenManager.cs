using System;
using System.Configuration;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;
using Microsoft.Web.Services3.Security.Cryptography;
using Microsoft.Web.Services3.Security.X509;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x02000243 RID: 579
	public class X509SecurityTokenManager : SecurityTokenManager
	{
		// Token: 0x0600114C RID: 4428 RVA: 0x0004C25C File Offset: 0x0004B25C
		public X509SecurityTokenManager()
		{
			this.SetPlatformDependentDefault();
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x0004C275 File Offset: 0x0004B275
		private void SetPlatformDependentDefault()
		{
			if (Environment.OSVersion.Version.Major == 5 && Environment.OSVersion.Version.Minor == 0)
			{
				this.DefaultKeyAlgorithm = "RSA15";
				return;
			}
			this.DefaultKeyAlgorithm = "RSAOAEP";
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x0004C2B4 File Offset: 0x0004B2B4
		public X509SecurityTokenManager(XmlNodeList configData)
		{
			this.SetPlatformDependentDefault();
			if (configData != null)
			{
				foreach (object obj in configData)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement = xmlNode as XmlElement;
						string localName;
						if ((localName = xmlElement.LocalName) != null)
						{
							if (!(localName == "keyAlgorithm"))
							{
								if (localName == "sessionKeyAlgorithm")
								{
									string text = xmlElement.GetAttribute("name");
									if (text == null || text.Length == 0)
									{
										throw new ConfigurationErrorsException(SR.GetString("WSE022", new object[] { xmlElement.LocalName, "name" }), xmlElement);
									}
									this.DefaultSessionKeyAlgorithm = text;
								}
							}
							else
							{
								string text = xmlElement.GetAttribute("name");
								if (text == null || text.Length == 0)
								{
									throw new ConfigurationErrorsException(SR.GetString("WSE022", new object[] { xmlElement.LocalName, "name" }), xmlElement);
								}
								this.DefaultKeyAlgorithm = text;
							}
						}
					}
				}
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x0600114F RID: 4431 RVA: 0x0004C404 File Offset: 0x0004B404
		// (set) Token: 0x06001150 RID: 4432 RVA: 0x0004C40C File Offset: 0x0004B40C
		public virtual string DefaultSessionKeyAlgorithm
		{
			get
			{
				return this._defaultSessionKeyAlgorithm;
			}
			set
			{
				KeyAlgorithm.VerifyValidAlgorithm(value);
				this._defaultSessionKeyAlgorithm = value;
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06001151 RID: 4433 RVA: 0x0004C41B File Offset: 0x0004B41B
		public override string TokenType
		{
			get
			{
				return "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509v3";
			}
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x0004C422 File Offset: 0x0004B422
		protected virtual void AuthenticateToken(X509SecurityToken token)
		{
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x0004C424 File Offset: 0x0004B424
		private X509SecurityToken GetKeyInfoName(KeyInfoName keyInfoName)
		{
			string value = keyInfoName.Value;
			X509Certificate2Collection x509Certificate2Collection = X509CertificateCache.My.GetCertificateByExactSubjectName(value);
			if (x509Certificate2Collection == null || x509Certificate2Collection.Count != 1)
			{
				x509Certificate2Collection = X509CertificateCache.OtherPeople.GetCertificateByExactSubjectName(value);
			}
			if (x509Certificate2Collection != null && x509Certificate2Collection.Count == 1)
			{
				return new X509SecurityToken(x509Certificate2Collection[0]);
			}
			return null;
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x0004C478 File Offset: 0x0004B478
		private X509SecurityToken GetSecurityTokenReference(SecurityTokenReference str)
		{
			if (str != null)
			{
				if (str.KeyIdentifier != null)
				{
					if (str.KeyIdentifier.ValueType == null || str.KeyIdentifier.ValueType.Equals("http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-x509-token-profile-1.0#X509SubjectKeyIdentifier") || str.KeyIdentifier.ValueType.Equals("http://docs.oasis-open.org/wss/oasis-wss-soap-message-security-1.1#ThumbprintSHA1") || str.KeyIdentifier.ValueType.Equals("http://docs.oasis-open.org/wss/2004/xx/oasis-2004xx-wss-x509-token-profile-1.1#X509ThumbprintSHA1"))
					{
						byte[] value = str.KeyIdentifier.Value;
						X509Certificate2 x509Certificate = X509CertificateCache.My.GetCertificateByKeyId(value);
						if (x509Certificate == null)
						{
							x509Certificate = X509CertificateCache.OtherPeople.GetCertificateByKeyId(value);
						}
						if (x509Certificate != null)
						{
							return new X509SecurityToken(x509Certificate);
						}
					}
				}
				else if (str.AnyElements.Count == 1)
				{
					XmlElement xmlElement = str.AnyElements[0];
					XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlElement.OwnerDocument.NameTable);
					xmlNamespaceManager.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
					XmlNodeList xmlNodeList = xmlElement.SelectNodes("/X509Data/X509IssuerSerial/X509IssuerName", xmlNamespaceManager);
					if (xmlNodeList.Count == 1 && xmlNodeList[0] is XmlElement)
					{
						string value2 = ((XmlElement)xmlNodeList[0]).Value;
						xmlNodeList = xmlElement.SelectNodes("/X509Data/X509IssuerSerial/X509SerialNumber", xmlNamespaceManager);
						if (xmlNodeList.Count == 1 && xmlNodeList[0] is XmlElement)
						{
							string text = ((XmlElement)xmlNodeList[0]).Value;
							text = X509Util.DecimalSignedIntegerToHexUnsignedInteger(text);
							X509Certificate2 x509Certificate2 = X509CertificateCache.My.GetCertificateByIssuerSerial(value2, text);
							if (x509Certificate2 == null)
							{
								x509Certificate2 = X509CertificateCache.OtherPeople.GetCertificateByIssuerSerial(value2, text);
							}
							if (x509Certificate2 != null)
							{
								return new X509SecurityToken(x509Certificate2);
							}
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x0004C61C File Offset: 0x0004B61C
		public override SecurityToken LoadTokenFromKeyInfo(KeyInfo keyInfo)
		{
			if (keyInfo == null)
			{
				throw new ArgumentNullException("keyInfo");
			}
			X509SecurityToken x509SecurityToken = null;
			foreach (object obj in keyInfo)
			{
				KeyInfoClause keyInfoClause = (KeyInfoClause)obj;
				if (keyInfoClause is SecurityTokenReference)
				{
					x509SecurityToken = this.GetSecurityTokenReference(keyInfoClause as SecurityTokenReference);
				}
				else if (keyInfoClause is KeyInfoName)
				{
					x509SecurityToken = this.GetKeyInfoName(keyInfoClause as KeyInfoName);
				}
				if (x509SecurityToken != null)
				{
					break;
				}
			}
			return x509SecurityToken;
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x0004C6AC File Offset: 0x0004B6AC
		public override SecurityToken LoadTokenFromXml(XmlElement element)
		{
			return new X509SecurityToken(element);
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x0004C6B4 File Offset: 0x0004B6B4
		public override void VerifyToken(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			X509SecurityToken x509SecurityToken = token as X509SecurityToken;
			if (x509SecurityToken == null)
			{
				throw new ArgumentException(SR.GetString("WSE2447", new object[] { typeof(X509SecurityToken).FullName }), "token");
			}
			x509SecurityToken.Verify();
			this.AuthenticateToken(x509SecurityToken);
		}

		// Token: 0x040009C5 RID: 2501
		private string _defaultSessionKeyAlgorithm = "AES256";
	}
}
