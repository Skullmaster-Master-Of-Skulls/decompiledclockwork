using System;
using System.Security.Principal;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x0200022F RID: 559
	public class IssuedToken : SecurityToken, IDerivableToken, IIssuedToken
	{
		// Token: 0x06001032 RID: 4146 RVA: 0x00046BD1 File Offset: 0x00045BD1
		public IssuedToken(string tokenType)
			: base(tokenType)
		{
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x00046BE1 File Offset: 0x00045BE1
		public IssuedToken(XmlElement element)
			: base("IssuedTokenType")
		{
			this.LoadXml(element);
		}

		// Token: 0x06001034 RID: 4148 RVA: 0x00046BFC File Offset: 0x00045BFC
		public IssuedToken(XmlElement element, string tokenType)
			: base(tokenType)
		{
			this.LoadXml(element);
		}

		// Token: 0x06001035 RID: 4149 RVA: 0x00046C14 File Offset: 0x00045C14
		public virtual void Cancel()
		{
			IssuedTokenManager issuedTokenManager = SecurityTokenManager.GetSecurityTokenManagerByTokenType(this.TokenType) as IssuedTokenManager;
			if (issuedTokenManager != null)
			{
				issuedTokenManager.CancelTokenFromIssuer(this);
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06001036 RID: 4150 RVA: 0x00046C3C File Offset: 0x00045C3C
		// (set) Token: 0x06001037 RID: 4151 RVA: 0x00046C44 File Offset: 0x00045C44
		public AppliesTo AppliesTo
		{
			get
			{
				return this._appliesTo;
			}
			set
			{
				this._appliesTo = value;
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x00046C4D File Offset: 0x00045C4D
		// (set) Token: 0x06001039 RID: 4153 RVA: 0x00046C55 File Offset: 0x00045C55
		public SecurityToken BaseToken
		{
			get
			{
				return this._baseToken;
			}
			set
			{
				this._baseToken = value;
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x0600103A RID: 4154 RVA: 0x00046C5E File Offset: 0x00045C5E
		// (set) Token: 0x0600103B RID: 4155 RVA: 0x00046C66 File Offset: 0x00045C66
		public LifeTime LifeTime
		{
			get
			{
				return this._lifeTime;
			}
			set
			{
				this._lifeTime = value;
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x00046C6F File Offset: 0x00045C6F
		// (set) Token: 0x0600103D RID: 4157 RVA: 0x00046C78 File Offset: 0x00045C78
		public RequestedProofToken ProofToken
		{
			get
			{
				return this._proofToken;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("ProofToken");
				}
				this._proofToken = value;
				if (this._proofToken.KeyBytes != null)
				{
					this._key = SecurityTokenManager.CreateTokenKeyAlgorithm(this.TokenType, typeof(SymmetricKeyAlgorithm)) as SymmetricKeyAlgorithm;
					this._key.KeyBytes = this._proofToken.KeyBytes;
				}
			}
		}

		// Token: 0x0600103E RID: 4158 RVA: 0x00046CDD File Offset: 0x00045CDD
		protected virtual void RecoverKey()
		{
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x0600103F RID: 4159 RVA: 0x00046CE0 File Offset: 0x00045CE0
		public override bool RequiresRenewal
		{
			get
			{
				if (this.IsExpired)
				{
					return true;
				}
				if (this._lifeTime != null)
				{
					IssuedTokenManager issuedTokenManager = SecurityTokenManager.GetSecurityTokenManagerByTokenType(this.TokenType) as IssuedTokenManager;
					if (issuedTokenManager != null && DateTime.Now > this._lifeTime.Expires - issuedTokenManager.RenewalWindow)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06001040 RID: 4160 RVA: 0x00046D38 File Offset: 0x00045D38
		public SecurityTokenCollection SupportingTokens
		{
			get
			{
				if (this._supportTokens == null)
				{
					this._supportTokens = new SecurityTokenCollection();
				}
				return this._supportTokens;
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06001041 RID: 4161 RVA: 0x00046D53 File Offset: 0x00045D53
		// (set) Token: 0x06001042 RID: 4162 RVA: 0x00046D5B File Offset: 0x00045D5B
		public EndpointReference TokenIssuer
		{
			get
			{
				return this._tokenIssuer;
			}
			set
			{
				this._tokenIssuer = value;
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x00046D64 File Offset: 0x00045D64
		// (set) Token: 0x06001044 RID: 4164 RVA: 0x00046D94 File Offset: 0x00045D94
		public byte[] KeyBytes
		{
			get
			{
				if (this.Key != null)
				{
					return this._key.KeyBytes;
				}
				throw new SecurityFault("The requested context elements are insufficient or unsupported", SecureConversationFault.BadContextTokenCode, new Exception("Key material are missing."));
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("KeyBytes");
				}
				if (this._key == null)
				{
					this._key = SecurityTokenManager.CreateTokenKeyAlgorithm(this.TokenType, typeof(SymmetricKeyAlgorithm)) as SymmetricKeyAlgorithm;
				}
				this._key.KeyBytes = value;
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06001045 RID: 4165 RVA: 0x00046DE3 File Offset: 0x00045DE3
		public override KeyAlgorithm Key
		{
			get
			{
				if (this._key == null)
				{
					this.RecoverKey();
				}
				return this._key;
			}
		}

		// Token: 0x06001046 RID: 4166 RVA: 0x00046DF9 File Offset: 0x00045DF9
		public override bool Equals(SecurityToken token)
		{
			if (token == null || token.GetType() != base.GetType())
			{
				return false;
			}
			IssuedToken issuedToken = (IssuedToken)token;
			return this == token;
		}

		// Token: 0x06001047 RID: 4167 RVA: 0x00046E19 File Offset: 0x00045E19
		public override int GetHashCode()
		{
			return this._tokenXml.OuterXml.GetHashCode();
		}

		// Token: 0x06001048 RID: 4168 RVA: 0x00046E2B File Offset: 0x00045E2B
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			return document.ImportNode(this._tokenXml, true) as XmlElement;
		}

		// Token: 0x06001049 RID: 4169 RVA: 0x00046E4D File Offset: 0x00045E4D
		protected void InitializeKey(SymmetricKeyAlgorithm key)
		{
			this._key = key;
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x0600104A RID: 4170 RVA: 0x00046E56 File Offset: 0x00045E56
		public int KeySize
		{
			get
			{
				return this.KeyBytes.Length;
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x0600104B RID: 4171 RVA: 0x00046E60 File Offset: 0x00045E60
		public override bool IsCurrent
		{
			get
			{
				return this._lifeTime == null || this._lifeTime.IsCurrent;
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x0600104C RID: 4172 RVA: 0x00046E77 File Offset: 0x00045E77
		public override bool IsExpired
		{
			get
			{
				return this._lifeTime != null && this._lifeTime.IsExpired;
			}
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x00046E90 File Offset: 0x00045E90
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			string attribute = element.GetAttribute("Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
			if (attribute != null && attribute.Length > 0)
			{
				this.Id = attribute;
			}
			this._tokenXml = new XmlDocument().ImportNode(element, true) as XmlElement;
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x00046EE6 File Offset: 0x00045EE6
		// (set) Token: 0x0600104F RID: 4175 RVA: 0x00046EFD File Offset: 0x00045EFD
		public override IPrincipal Principal
		{
			get
			{
				if (this.BaseToken == null)
				{
					return null;
				}
				return this.BaseToken.Principal;
			}
			set
			{
				throw new InvalidOperationException(SR.GetString("WSE2407"));
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06001050 RID: 4176 RVA: 0x00046F0E File Offset: 0x00045F0E
		public override IIdentity Identity
		{
			get
			{
				if (this.Principal != null)
				{
					return this.Principal.Identity;
				}
				if (this.BaseToken != null)
				{
					return this.BaseToken.Identity;
				}
				return null;
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06001051 RID: 4177 RVA: 0x00046F39 File Offset: 0x00045F39
		// (set) Token: 0x06001052 RID: 4178 RVA: 0x00046F41 File Offset: 0x00045F41
		internal SoapProtocolVersion SoapVersion
		{
			get
			{
				return this._soapVersion;
			}
			set
			{
				this._soapVersion = value;
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06001053 RID: 4179 RVA: 0x00046F4A File Offset: 0x00045F4A
		public override bool SupportsDataEncryption
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06001054 RID: 4180 RVA: 0x00046F4D File Offset: 0x00045F4D
		public override bool SupportsDigitalSignature
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04000966 RID: 2406
		private XmlElement _tokenXml;

		// Token: 0x04000967 RID: 2407
		private SymmetricKeyAlgorithm _key;

		// Token: 0x04000968 RID: 2408
		private SoapProtocolVersion _soapVersion = SoapProtocolVersion.Soap11;

		// Token: 0x04000969 RID: 2409
		private SecurityToken _baseToken;

		// Token: 0x0400096A RID: 2410
		private SecurityTokenCollection _supportTokens;

		// Token: 0x0400096B RID: 2411
		private RequestedProofToken _proofToken;

		// Token: 0x0400096C RID: 2412
		private EndpointReference _tokenIssuer;

		// Token: 0x0400096D RID: 2413
		private LifeTime _lifeTime;

		// Token: 0x0400096E RID: 2414
		private AppliesTo _appliesTo;
	}
}
