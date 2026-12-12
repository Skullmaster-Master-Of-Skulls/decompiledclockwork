using System;
using System.Security.Cryptography.Xml;
using System.Security.Principal;
using System.Xml;
using Microsoft.Web.Services3.Security.Cryptography;
using Microsoft.Web.Services3.Security.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x0200021F RID: 543
	public abstract class SecurityToken : IXmlElement
	{
		// Token: 0x06000F7E RID: 3966 RVA: 0x00043F88 File Offset: 0x00042F88
		protected SecurityToken(string tokenType)
		{
			this._tokenType = tokenType;
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x00043FC5 File Offset: 0x00042FC5
		protected SecurityToken(XmlElement element, string tokenType)
			: this(tokenType)
		{
			this.LoadXml(element);
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x00043FD5 File Offset: 0x00042FD5
		public override bool Equals(object obj)
		{
			return obj != null && obj.GetType() == base.GetType() && this.Equals(obj as SecurityToken);
		}

		// Token: 0x06000F81 RID: 3969
		public abstract bool Equals(SecurityToken token);

		// Token: 0x06000F82 RID: 3970
		public abstract override int GetHashCode();

		// Token: 0x06000F83 RID: 3971
		public abstract XmlElement GetXml(XmlDocument document);

		// Token: 0x06000F84 RID: 3972 RVA: 0x00043FF8 File Offset: 0x00042FF8
		public virtual XmlElement GetSignedTokenXml(SecurityToken signingToken)
		{
			if (signingToken == null)
			{
				throw new ArgumentNullException("signingToken");
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.AppendChild(this.GetXml(xmlDocument));
			MessageSignature messageSignature = new MessageSignature(xmlDocument);
			SignatureReference signatureReference = new SignatureReference();
			if (this.Id.StartsWith("#", StringComparison.Ordinal))
			{
				signatureReference.Uri = this.Id;
			}
			else
			{
				signatureReference.Uri = "#" + this.Id;
			}
			signatureReference.AddTransform(new Microsoft.Web.Services3.Security.Xml.XmlDsigEnvelopedSignatureTransform());
			signatureReference.AddTransform(new Microsoft.Web.Services3.Security.Xml.XmlDsigExcC14NTransform());
			messageSignature.AddReference(signatureReference);
			messageSignature.KeyInfo = signingToken.UnattachedReference;
			messageSignature.ComputeSignature(signingToken.Key);
			XmlElement xml = messageSignature.GetXml(xmlDocument);
			xmlDocument.DocumentElement.AppendChild(xmlDocument.ImportNode(xml, true));
			return xmlDocument.DocumentElement;
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000F85 RID: 3973 RVA: 0x000440C2 File Offset: 0x000430C2
		// (set) Token: 0x06000F86 RID: 3974 RVA: 0x000440CA File Offset: 0x000430CA
		public virtual string Id
		{
			get
			{
				return this._id;
			}
			set
			{
				if (value == null || value.Length == 0)
				{
					throw new ArgumentNullException("Id");
				}
				this._id = value;
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000F87 RID: 3975
		public abstract bool IsCurrent { get; }

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000F88 RID: 3976 RVA: 0x000440E9 File Offset: 0x000430E9
		public virtual bool IsExpired
		{
			get
			{
				return !this.IsCurrent;
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000F89 RID: 3977 RVA: 0x000440F4 File Offset: 0x000430F4
		public virtual bool RequiresRenewal
		{
			get
			{
				return this.IsExpired;
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000F8A RID: 3978
		public abstract KeyAlgorithm Key { get; }

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000F8B RID: 3979 RVA: 0x000440FC File Offset: 0x000430FC
		public virtual KeyIdentifier KeyIdentifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000F8C RID: 3980 RVA: 0x00044100 File Offset: 0x00043100
		// (set) Token: 0x06000F8D RID: 3981 RVA: 0x00044143 File Offset: 0x00043143
		public virtual KeyInfo AttachedReference
		{
			get
			{
				if (this._attachedReference == null || this._attachedReference.Count == 0)
				{
					KeyInfo keyInfo = new KeyInfo();
					SecurityTokenReference securityTokenReference = new SecurityTokenReference(this);
					keyInfo.AddClause(securityTokenReference);
					this._attachedReference = keyInfo;
				}
				return this._attachedReference;
			}
			set
			{
				this._attachedReference = value;
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000F8E RID: 3982 RVA: 0x0004414C File Offset: 0x0004314C
		// (set) Token: 0x06000F8F RID: 3983 RVA: 0x00044198 File Offset: 0x00043198
		public virtual KeyInfo UnattachedReference
		{
			get
			{
				if ((this._unattachedReference == null || this._unattachedReference.Count == 0) && this.KeyIdentifier != null)
				{
					KeyInfo keyInfo = new KeyInfo();
					SecurityTokenReference securityTokenReference = new SecurityTokenReference(this, SecurityTokenReference.SerializationOptions.KeyIdentifier);
					keyInfo.AddClause(securityTokenReference);
					this._unattachedReference = keyInfo;
				}
				return this._unattachedReference;
			}
			set
			{
				this._unattachedReference = value;
			}
		}

		// Token: 0x06000F90 RID: 3984
		public abstract void LoadXml(XmlElement element);

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000F91 RID: 3985 RVA: 0x000441A1 File Offset: 0x000431A1
		public virtual IIdentity Identity
		{
			get
			{
				if (this.Principal != null)
				{
					return this.Principal.Identity;
				}
				return null;
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000F92 RID: 3986 RVA: 0x000441B8 File Offset: 0x000431B8
		// (set) Token: 0x06000F93 RID: 3987 RVA: 0x000441C0 File Offset: 0x000431C0
		public virtual IPrincipal Principal
		{
			get
			{
				return this._principal;
			}
			set
			{
				this._principal = value;
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000F94 RID: 3988
		public abstract bool SupportsDataEncryption { get; }

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000F95 RID: 3989
		public abstract bool SupportsDigitalSignature { get; }

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000F96 RID: 3990 RVA: 0x000441C9 File Offset: 0x000431C9
		public virtual string TokenType
		{
			get
			{
				return this._tokenType;
			}
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x000441D1 File Offset: 0x000431D1
		internal void SetTokenType(string tokenType)
		{
			if (tokenType == null || tokenType.Length == 0)
			{
				throw new ArgumentNullException("tokenType");
			}
			this._tokenType = tokenType;
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x000441F0 File Offset: 0x000431F0
		public virtual void VerifySignedTokenXml(XmlElement element, bool throwIfNoSignature)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			MessageSignature messageSignature = null;
			for (int i = 0; i < element.ChildNodes.Count; i++)
			{
				XmlNode xmlNode = element.ChildNodes[i];
				if (xmlNode is XmlElement)
				{
					XmlElement xmlElement = xmlNode as XmlElement;
					if (xmlElement.NamespaceURI == "http://www.w3.org/2000/09/xmldsig#" && xmlElement.LocalName == "Signature")
					{
						XmlDocument xmlDocument = new XmlDocument();
						XmlNode xmlNode2 = xmlDocument.ImportNode(element, true);
						xmlDocument.AppendChild(xmlNode2);
						messageSignature = new MessageSignature(xmlDocument);
						messageSignature.LoadXml(xmlNode2.ChildNodes[i] as XmlElement);
						SecurityToken tokenFromKeyInfo = SecurityTokenManager.GetTokenFromKeyInfo(messageSignature.KeyInfo);
						bool flag = tokenFromKeyInfo != null;
						if (flag)
						{
							flag = messageSignature.CheckSignature(tokenFromKeyInfo.Key);
						}
						if (!flag)
						{
							throw new SecurityFault("The signature or decryption was invalid", SecurityFault.FailedCheckCode);
						}
						break;
					}
				}
			}
			if (messageSignature == null && throwIfNoSignature)
			{
				throw new SecurityFault("The signature or decryption was invalid", SecurityFault.FailedCheckCode, new Exception(SR.GetString("WSE509")));
			}
		}

		// Token: 0x0400093A RID: 2362
		private string _id = "SecurityToken-" + Guid.NewGuid().ToString();

		// Token: 0x0400093B RID: 2363
		private string _tokenType;

		// Token: 0x0400093C RID: 2364
		private IPrincipal _principal;

		// Token: 0x0400093D RID: 2365
		private KeyInfo _attachedReference;

		// Token: 0x0400093E RID: 2366
		private KeyInfo _unattachedReference;
	}
}
