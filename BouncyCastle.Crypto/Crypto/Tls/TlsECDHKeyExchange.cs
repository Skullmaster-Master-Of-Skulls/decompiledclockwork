using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000494 RID: 1172
	public class TlsECDHKeyExchange : AbstractTlsKeyExchange
	{
		// Token: 0x06001F5F RID: 8031 RVA: 0x000A4BB0 File Offset: 0x000A3BB0
		public TlsECDHKeyExchange(int keyExchange, IList supportedSignatureAlgorithms, int[] namedCurves, byte[] clientECPointFormats, byte[] serverECPointFormats)
			: base(keyExchange, supportedSignatureAlgorithms)
		{
			switch (keyExchange)
			{
			case 16:
			case 18:
				this.mTlsSigner = null;
				break;
			case 17:
				this.mTlsSigner = new TlsECDsaSigner();
				break;
			case 19:
				this.mTlsSigner = new TlsRsaSigner();
				break;
			default:
				throw new InvalidOperationException("unsupported key exchange algorithm");
			}
			this.mNamedCurves = namedCurves;
			this.mClientECPointFormats = clientECPointFormats;
			this.mServerECPointFormats = serverECPointFormats;
		}

		// Token: 0x06001F60 RID: 8032 RVA: 0x000A4C28 File Offset: 0x000A3C28
		public override void Init(TlsContext context)
		{
			base.Init(context);
			if (this.mTlsSigner != null)
			{
				this.mTlsSigner.Init(context);
			}
		}

		// Token: 0x06001F61 RID: 8033 RVA: 0x000A4C50 File Offset: 0x000A3C50
		public override void SkipServerCredentials()
		{
			throw new TlsFatalAlert(10);
		}

		// Token: 0x06001F62 RID: 8034 RVA: 0x000A4C64 File Offset: 0x000A3C64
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
					this.mECAgreePublicKey = TlsEccUtilities.ValidateECPublicKey((ECPublicKeyParameters)this.mServerPublicKey);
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

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06001F63 RID: 8035 RVA: 0x000A4D3C File Offset: 0x000A3D3C
		public override bool RequiresServerKeyExchange
		{
			get
			{
				switch (this.mKeyExchange)
				{
				case 17:
				case 19:
				case 20:
					return true;
				}
				return false;
			}
		}

		// Token: 0x06001F64 RID: 8036 RVA: 0x000A4D70 File Offset: 0x000A3D70
		public override void ValidateCertificateRequest(CertificateRequest certificateRequest)
		{
			foreach (byte b in certificateRequest.CertificateTypes)
			{
				switch (b)
				{
				case 1:
				case 2:
					break;
				default:
					switch (b)
					{
					case 64:
					case 65:
					case 66:
						break;
					default:
						throw new TlsFatalAlert(47);
					}
					break;
				}
			}
		}

		// Token: 0x06001F65 RID: 8037 RVA: 0x000A4DC4 File Offset: 0x000A3DC4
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

		// Token: 0x06001F66 RID: 8038 RVA: 0x000A4DF8 File Offset: 0x000A3DF8
		public override void GenerateClientKeyExchange(Stream output)
		{
			if (this.mAgreementCredentials == null)
			{
				this.mECAgreePrivateKey = TlsEccUtilities.GenerateEphemeralClientKeyExchange(this.mContext.SecureRandom, this.mServerECPointFormats, this.mECAgreePublicKey.Parameters, output);
			}
		}

		// Token: 0x06001F67 RID: 8039 RVA: 0x000A4E38 File Offset: 0x000A3E38
		public override void ProcessClientCertificate(Certificate clientCertificate)
		{
		}

		// Token: 0x06001F68 RID: 8040 RVA: 0x000A4E48 File Offset: 0x000A3E48
		public override void ProcessClientKeyExchange(Stream input)
		{
			if (this.mECAgreePublicKey != null)
			{
				return;
			}
			byte[] array = TlsUtilities.ReadOpaque8(input);
			ECDomainParameters parameters = this.mECAgreePrivateKey.Parameters;
			this.mECAgreePublicKey = TlsEccUtilities.ValidateECPublicKey(TlsEccUtilities.DeserializeECPublicKey(this.mServerECPointFormats, parameters, array));
		}

		// Token: 0x06001F69 RID: 8041 RVA: 0x000A4E8C File Offset: 0x000A3E8C
		public override byte[] GeneratePremasterSecret()
		{
			if (this.mAgreementCredentials != null)
			{
				return this.mAgreementCredentials.GenerateAgreement(this.mECAgreePublicKey);
			}
			if (this.mECAgreePrivateKey != null)
			{
				return TlsEccUtilities.CalculateECDHBasicAgreement(this.mECAgreePublicKey, this.mECAgreePrivateKey);
			}
			throw new TlsFatalAlert(80);
		}

		// Token: 0x0400143C RID: 5180
		protected TlsSigner mTlsSigner;

		// Token: 0x0400143D RID: 5181
		protected int[] mNamedCurves;

		// Token: 0x0400143E RID: 5182
		protected byte[] mClientECPointFormats;

		// Token: 0x0400143F RID: 5183
		protected byte[] mServerECPointFormats;

		// Token: 0x04001440 RID: 5184
		protected AsymmetricKeyParameter mServerPublicKey;

		// Token: 0x04001441 RID: 5185
		protected TlsAgreementCredentials mAgreementCredentials;

		// Token: 0x04001442 RID: 5186
		protected ECPrivateKeyParameters mECAgreePrivateKey;

		// Token: 0x04001443 RID: 5187
		protected ECPublicKeyParameters mECAgreePublicKey;
	}
}
