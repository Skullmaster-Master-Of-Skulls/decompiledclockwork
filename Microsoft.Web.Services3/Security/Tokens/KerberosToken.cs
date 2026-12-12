using System;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Xml;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Security.Cryptography;
using Microsoft.Web.Services3.Security.Tokens.Kerberos;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x02000233 RID: 563
	public sealed class KerberosToken : BinarySecurityToken, IDerivableToken, IIssuedToken, IDisposable
	{
		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06001077 RID: 4215 RVA: 0x00047C84 File Offset: 0x00046C84
		public override IIdentity Identity
		{
			get
			{
				return this.Principal.Identity;
			}
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x00047C91 File Offset: 0x00046C91
		public KerberosToken(string serviceMachineName, string domain)
			: this("host/" + serviceMachineName + "@" + domain)
		{
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x00047CAA File Offset: 0x00046CAA
		public KerberosToken(string targetPrincipal)
			: this(targetPrincipal, ImpersonationLevel.Identification)
		{
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x00047CB4 File Offset: 0x00046CB4
		public KerberosToken(string serviceMachineName, string domain, ImpersonationLevel level)
			: this("host/" + serviceMachineName + "@" + domain, level)
		{
		}

		// Token: 0x0600107B RID: 4219 RVA: 0x00047CD0 File Offset: 0x00046CD0
		public KerberosToken(string targetPrincipal, ImpersonationLevel level)
		{
			this._creationTime = DateTime.Now;
			base..ctor("http://docs.oasis-open.org/wss/oasis-wss-kerberos-token-profile-1.1#GSS_Kerberosv5_AP_REQ", "http://docs.oasis-open.org/wss/oasis-wss-kerberos-token-profile-1.1#GSS_Kerberosv5_AP_REQ");
			if (level == ImpersonationLevel.Delegation)
			{
				throw new ArgumentOutOfRangeException("level", SR.GetString("WSE2410"));
			}
			this._context = new KerberosClientContext(targetPrincipal, false, level);
			base.RawData = ((KerberosClientContext)this._context).InitializeContext();
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x00047D35 File Offset: 0x00046D35
		public KerberosToken(XmlElement element)
		{
			this._creationTime = DateTime.Now;
			base..ctor(element, "http://docs.oasis-open.org/wss/oasis-wss-kerberos-token-profile-1.1#GSS_Kerberosv5_AP_REQ");
		}

		// Token: 0x0600107D RID: 4221 RVA: 0x00047D50 File Offset: 0x00046D50
		~KerberosToken()
		{
			this.Dispose(false);
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x0600107E RID: 4222 RVA: 0x00047D80 File Offset: 0x00046D80
		// (set) Token: 0x0600107F RID: 4223 RVA: 0x00047D88 File Offset: 0x00046D88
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

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06001080 RID: 4224 RVA: 0x00047D91 File Offset: 0x00046D91
		// (set) Token: 0x06001081 RID: 4225 RVA: 0x00047D99 File Offset: 0x00046D99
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

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06001082 RID: 4226 RVA: 0x00047DA2 File Offset: 0x00046DA2
		// (set) Token: 0x06001083 RID: 4227 RVA: 0x00047DB8 File Offset: 0x00046DB8
		public LifeTime LifeTime
		{
			get
			{
				if (this._proofToken == null)
				{
					this.InitializeLifeTime();
				}
				return this._lifeTime;
			}
			set
			{
				this._lifeTime = value;
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06001084 RID: 4228 RVA: 0x00047DC1 File Offset: 0x00046DC1
		// (set) Token: 0x06001085 RID: 4229 RVA: 0x00047DCC File Offset: 0x00046DCC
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
				if (this._key != null && !Utility.CompareArray(this._key.KeyBytes, value.KeyBytes))
				{
					throw new ArgumentException(SR.GetString("WSE2412"), "ProofToken");
				}
				this._proofToken = value;
				if (this._proofToken.KeyBytes != null)
				{
					this._key = SecurityTokenManager.CreateTokenKeyAlgorithm("http://docs.oasis-open.org/wss/oasis-wss-kerberos-token-profile-1.1#GSS_Kerberosv5_AP_REQ", typeof(SymmetricKeyAlgorithm)) as SymmetricKeyAlgorithm;
					this._key.KeyBytes = this._proofToken.KeyBytes;
				}
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06001086 RID: 4230 RVA: 0x00047E68 File Offset: 0x00046E68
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
					KerberosTokenManager kerberosTokenManager = SecurityTokenManager.GetSecurityTokenManagerByTokenType(this.TokenType) as KerberosTokenManager;
					if (DateTime.Now > this._lifeTime.Expires - kerberosTokenManager.RenewalWindow)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06001087 RID: 4231 RVA: 0x00047EBD File Offset: 0x00046EBD
		public SecurityTokenCollection SupportingTokens
		{
			get
			{
				return this._supportTokens;
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06001088 RID: 4232 RVA: 0x00047EC5 File Offset: 0x00046EC5
		// (set) Token: 0x06001089 RID: 4233 RVA: 0x00047ECD File Offset: 0x00046ECD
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

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x0600108A RID: 4234 RVA: 0x00047ED6 File Offset: 0x00046ED6
		public ImpersonationLevel ImpersonationLevel
		{
			get
			{
				if (this._context != null)
				{
					return this._context.ImpersonationLevel;
				}
				if (this._proofToken == null)
				{
					this.InitializeServerContext();
					return this._context.ImpersonationLevel;
				}
				return ImpersonationLevel.Identification;
			}
		}

		// Token: 0x0600108B RID: 4235 RVA: 0x00047F07 File Offset: 0x00046F07
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600108C RID: 4236 RVA: 0x00047F16 File Offset: 0x00046F16
		private void Dispose(bool isDisposing)
		{
			if (isDisposing && this._context != null)
			{
				this._context.Dispose();
			}
		}

		// Token: 0x0600108D RID: 4237 RVA: 0x00047F30 File Offset: 0x00046F30
		public override bool Equals(SecurityToken token)
		{
			if (token == null)
			{
				return false;
			}
			if (token.GetType() == base.GetType())
			{
				KerberosToken kerberosToken = (KerberosToken)token;
				return Utility.CompareArray(this.RawData, kerberosToken.RawData);
			}
			return false;
		}

		// Token: 0x0600108E RID: 4238 RVA: 0x00047F6A File Offset: 0x00046F6A
		public override int GetHashCode()
		{
			return Utility.GetHashCode(this.RawData);
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x00047F77 File Offset: 0x00046F77
		private void InitializeServerContext()
		{
			if (this._context == null)
			{
				this._context = new KerberosServerContext();
				((KerberosServerContext)this._context).AcceptContext(this.RawData);
			}
		}

		// Token: 0x06001090 RID: 4240 RVA: 0x00047FA3 File Offset: 0x00046FA3
		private void InitializeLifeTime()
		{
			if (this._lifeTime == null)
			{
				this.InitializeServerContext();
				this._lifeTime = new LifeTime(this._creationTime, this._context.ExpirationTime);
			}
		}

		// Token: 0x06001091 RID: 4241 RVA: 0x00047FD0 File Offset: 0x00046FD0
		private void InitializeKey()
		{
			if (this._key == null)
			{
				this.InitializeServerContext();
				this._key = SecurityTokenManager.CreateTokenKeyAlgorithm("http://docs.oasis-open.org/wss/oasis-wss-kerberos-token-profile-1.1#GSS_Kerberosv5_AP_REQ", typeof(SymmetricKeyAlgorithm)) as SymmetricKeyAlgorithm;
				this._key.KeyBytes = this._context.SessionKey;
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06001092 RID: 4242 RVA: 0x00048020 File Offset: 0x00047020
		public override bool IsCurrent
		{
			get
			{
				if (this._lifeTime != null)
				{
					return this._lifeTime.IsCurrent;
				}
				if (this._proofToken == null)
				{
					this.InitializeLifeTime();
					return this._lifeTime.IsCurrent;
				}
				return true;
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06001093 RID: 4243 RVA: 0x00048054 File Offset: 0x00047054
		public override bool IsExpired
		{
			get
			{
				if (this._lifeTime != null)
				{
					return this._lifeTime.IsExpired;
				}
				if (this._proofToken != null)
				{
					return false;
				}
				this.InitializeServerContext();
				if (this._context.ExpirationTime != DateTime.MaxValue && DateTime.Now.CompareTo(this._context.ExpirationTime) > 0)
				{
					return true;
				}
				this._lifeTime = new LifeTime(this._creationTime, this._context.ExpirationTime);
				return false;
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06001094 RID: 4244 RVA: 0x000480D6 File Offset: 0x000470D6
		public override KeyAlgorithm Key
		{
			get
			{
				this.InitializeKey();
				return this._key;
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06001095 RID: 4245 RVA: 0x000480E4 File Offset: 0x000470E4
		public byte[] KeyBytes
		{
			get
			{
				if (this._key == null)
				{
					this.InitializeKey();
				}
				return this._key.KeyBytes;
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06001096 RID: 4246 RVA: 0x00048100 File Offset: 0x00047100
		public override KeyIdentifier KeyIdentifier
		{
			get
			{
				if (this._keyIdentifier == null)
				{
					SHA1 sha = SHA1.Create();
					byte[] array = sha.ComputeHash(this.RawData);
					this._keyIdentifier = new KeyIdentifier(array, "http://docs.oasis-open.org/wss/oasis-wss-kerberos-token-profile-1.1#Kerberosv5APREQSHA1");
				}
				return this._keyIdentifier;
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06001097 RID: 4247 RVA: 0x0004813F File Offset: 0x0004713F
		// (set) Token: 0x06001098 RID: 4248 RVA: 0x00048179 File Offset: 0x00047179
		public override IPrincipal Principal
		{
			get
			{
				if (this._context != null)
				{
					return this._context.WindowsPrincipal;
				}
				if (this._proofToken == null)
				{
					this.InitializeServerContext();
					return this._context.WindowsPrincipal;
				}
				return new WindowsPrincipal(WindowsIdentity.GetCurrent());
			}
			set
			{
				throw new InvalidOperationException(SR.GetString("WSE2411"));
			}
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06001099 RID: 4249 RVA: 0x0004818A File Offset: 0x0004718A
		// (set) Token: 0x0600109A RID: 4250 RVA: 0x00048192 File Offset: 0x00047192
		public override byte[] RawData
		{
			get
			{
				return base.RawData;
			}
			set
			{
				if (value == null || value.Length == 0)
				{
					throw new ArgumentNullException("RawData");
				}
				base.RawData = value;
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x0600109B RID: 4251 RVA: 0x000481AE File Offset: 0x000471AE
		public override bool SupportsDataEncryption
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x0600109C RID: 4252 RVA: 0x000481B1 File Offset: 0x000471B1
		public override bool SupportsDigitalSignature
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x0600109D RID: 4253 RVA: 0x000481B4 File Offset: 0x000471B4
		public string TargetPrincipal
		{
			get
			{
				if (this._context != null)
				{
					return this._context.TargetPrincipalName;
				}
				if (this._proofToken == null)
				{
					this.InitializeServerContext();
					return this._context.TargetPrincipalName;
				}
				return string.Empty;
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x0600109E RID: 4254 RVA: 0x000481E9 File Offset: 0x000471E9
		public string ClientPrincipal
		{
			get
			{
				if (this._context != null)
				{
					return this._context.ClientPrincipalName;
				}
				if (this._proofToken == null)
				{
					this.InitializeServerContext();
					return this._context.ClientPrincipalName;
				}
				return string.Empty;
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x0600109F RID: 4255 RVA: 0x0004821E File Offset: 0x0004721E
		// (set) Token: 0x060010A0 RID: 4256 RVA: 0x00048228 File Offset: 0x00047228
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
				if (value != "http://docs.oasis-open.org/wss/oasis-wss-kerberos-token-profile-1.1#GSS_Kerberosv5_AP_REQ")
				{
					throw new SecurityFormatException(SR.GetString("WSE569", new object[] { "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd" }));
				}
				base.ValueType = value;
			}
		}

		// Token: 0x0400097B RID: 2427
		private KerberosContext _context;

		// Token: 0x0400097C RID: 2428
		private SymmetricKeyAlgorithm _key;

		// Token: 0x0400097D RID: 2429
		private KeyIdentifier _keyIdentifier;

		// Token: 0x0400097E RID: 2430
		private DateTime _creationTime;

		// Token: 0x0400097F RID: 2431
		private SecurityToken _baseToken;

		// Token: 0x04000980 RID: 2432
		private RequestedProofToken _proofToken;

		// Token: 0x04000981 RID: 2433
		private SecurityTokenCollection _supportTokens;

		// Token: 0x04000982 RID: 2434
		private EndpointReference _tokenIssuer;

		// Token: 0x04000983 RID: 2435
		private LifeTime _lifeTime;

		// Token: 0x04000984 RID: 2436
		private AppliesTo _appliesTo;
	}
}
