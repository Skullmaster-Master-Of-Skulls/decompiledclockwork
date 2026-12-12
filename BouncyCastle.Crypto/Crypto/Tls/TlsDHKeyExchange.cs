using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200048E RID: 1166
	public class TlsDHKeyExchange : AbstractTlsKeyExchange
	{
		// Token: 0x06001EFF RID: 7935 RVA: 0x000A30B8 File Offset: 0x000A20B8
		public TlsDHKeyExchange(int keyExchange, IList supportedSignatureAlgorithms, DHParameters dhParameters)
			: base(keyExchange, supportedSignatureAlgorithms)
		{
			switch (keyExchange)
			{
			case 3:
				this.mTlsSigner = new TlsDssSigner();
				goto IL_005E;
			case 5:
				this.mTlsSigner = new TlsRsaSigner();
				goto IL_005E;
			case 7:
			case 9:
				this.mTlsSigner = null;
				goto IL_005E;
			}
			throw new InvalidOperationException("unsupported key exchange algorithm");
			IL_005E:
			this.mDHParameters = dhParameters;
		}

		// Token: 0x06001F00 RID: 7936 RVA: 0x000A312C File Offset: 0x000A212C
		public override void Init(TlsContext context)
		{
			base.Init(context);
			if (this.mTlsSigner != null)
			{
				this.mTlsSigner.Init(context);
			}
		}

		// Token: 0x06001F01 RID: 7937 RVA: 0x000A3154 File Offset: 0x000A2154
		public override void SkipServerCredentials()
		{
			throw new TlsFatalAlert(10);
		}

		// Token: 0x06001F02 RID: 7938 RVA: 0x000A3168 File Offset: 0x000A2168
		public override void ProcessServerCertificate(Certificate serverCertificate)
		{
			if (serverCertificate.IsEmpty)
			{
				throw new TlsFatalAlert(42);
			}
			X509CertificateStructure certificateAt = serverCertificate.GetCertificateAt(0);
			SubjectPublicKeyInfo subjectPublicKeyInfo = certificateAt.SubjectPublicKeyInfo;
			try
			{
				this.mServerPublicKey = PublicKeyFactory.CreateKey(subjectPublicKeyInfo);
			}
			catch (Exception ex)
			{
				throw new TlsFatalAlert(43, ex);
			}
			if (this.mTlsSigner == null)
			{
				try
				{
					this.mDHAgreePublicKey = TlsDHUtilities.ValidateDHPublicKey((DHPublicKeyParameters)this.mServerPublicKey);
					this.mDHParameters = this.ValidateDHParameters(this.mDHAgreePublicKey.Parameters);
				}
				catch (InvalidCastException ex2)
				{
					throw new TlsFatalAlert(46, ex2);
				}
				TlsUtilities.ValidateKeyUsage(certificateAt, 8);
			}
			else
			{
				if (!this.mTlsSigner.IsValidPublicKey(this.mServerPublicKey))
				{
					throw new TlsFatalAlert(46);
				}
				TlsUtilities.ValidateKeyUsage(certificateAt, 128);
			}
			base.ProcessServerCertificate(serverCertificate);
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06001F03 RID: 7939 RVA: 0x000A3258 File Offset: 0x000A2258
		public override bool RequiresServerKeyExchange
		{
			get
			{
				int mKeyExchange = this.mKeyExchange;
				switch (mKeyExchange)
				{
				case 3:
				case 5:
					break;
				case 4:
					return false;
				default:
					if (mKeyExchange != 11)
					{
						return false;
					}
					break;
				}
				return true;
			}
		}

		// Token: 0x06001F04 RID: 7940 RVA: 0x000A3288 File Offset: 0x000A2288
		public override void ValidateCertificateRequest(CertificateRequest certificateRequest)
		{
			foreach (byte b in certificateRequest.CertificateTypes)
			{
				switch (b)
				{
				case 1:
				case 2:
				case 3:
				case 4:
					break;
				default:
					if (b != 64)
					{
						throw new TlsFatalAlert(47);
					}
					break;
				}
			}
		}

		// Token: 0x06001F05 RID: 7941 RVA: 0x000A32D4 File Offset: 0x000A22D4
		public override void ProcessClientCredentials(TlsCredentials clientCredentials)
		{
			if (clientCredentials is TlsAgreementCredentials)
			{
				this.mAgreementCredentials = (TlsAgreementCredentials)clientCredentials;
				return;
			}
			if (clientCredentials is TlsSignerCredentials)
			{
				return;
			}
			throw new TlsFatalAlert(80);
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x000A3308 File Offset: 0x000A2308
		public override void GenerateClientKeyExchange(Stream output)
		{
			if (this.mAgreementCredentials == null)
			{
				this.mDHAgreePrivateKey = TlsDHUtilities.GenerateEphemeralClientKeyExchange(this.mContext.SecureRandom, this.mDHParameters, output);
			}
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x000A333C File Offset: 0x000A233C
		public override void ProcessClientCertificate(Certificate clientCertificate)
		{
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x000A334C File Offset: 0x000A234C
		public override void ProcessClientKeyExchange(Stream input)
		{
			if (this.mDHAgreePublicKey != null)
			{
				return;
			}
			BigInteger bigInteger = TlsDHUtilities.ReadDHParameter(input);
			this.mDHAgreePublicKey = TlsDHUtilities.ValidateDHPublicKey(new DHPublicKeyParameters(bigInteger, this.mDHParameters));
		}

		// Token: 0x06001F09 RID: 7945 RVA: 0x000A3380 File Offset: 0x000A2380
		public override byte[] GeneratePremasterSecret()
		{
			if (this.mAgreementCredentials != null)
			{
				return this.mAgreementCredentials.GenerateAgreement(this.mDHAgreePublicKey);
			}
			if (this.mDHAgreePrivateKey != null)
			{
				return TlsDHUtilities.CalculateDHBasicAgreement(this.mDHAgreePublicKey, this.mDHAgreePrivateKey);
			}
			throw new TlsFatalAlert(80);
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06001F0A RID: 7946 RVA: 0x000A33C8 File Offset: 0x000A23C8
		protected virtual int MinimumPrimeBits
		{
			get
			{
				return 1024;
			}
		}

		// Token: 0x06001F0B RID: 7947 RVA: 0x000A33DC File Offset: 0x000A23DC
		protected virtual DHParameters ValidateDHParameters(DHParameters parameters)
		{
			if (parameters.P.BitLength < this.MinimumPrimeBits)
			{
				throw new TlsFatalAlert(71);
			}
			return TlsDHUtilities.ValidateDHParameters(parameters);
		}

		// Token: 0x04001429 RID: 5161
		protected TlsSigner mTlsSigner;

		// Token: 0x0400142A RID: 5162
		protected DHParameters mDHParameters;

		// Token: 0x0400142B RID: 5163
		protected AsymmetricKeyParameter mServerPublicKey;

		// Token: 0x0400142C RID: 5164
		protected TlsAgreementCredentials mAgreementCredentials;

		// Token: 0x0400142D RID: 5165
		protected DHPrivateKeyParameters mDHAgreePrivateKey;

		// Token: 0x0400142E RID: 5166
		protected DHPublicKeyParameters mDHAgreePublicKey;
	}
}
