using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200049F RID: 1183
	public class TlsRsaKeyExchange : AbstractTlsKeyExchange
	{
		// Token: 0x06001FB9 RID: 8121 RVA: 0x000A60BC File Offset: 0x000A50BC
		public TlsRsaKeyExchange(IList supportedSignatureAlgorithms)
			: base(1, supportedSignatureAlgorithms)
		{
		}

		// Token: 0x06001FBA RID: 8122 RVA: 0x000A60E8 File Offset: 0x000A50E8
		public override void SkipServerCredentials()
		{
			throw new TlsFatalAlert(10);
		}

		// Token: 0x06001FBB RID: 8123 RVA: 0x000A60FC File Offset: 0x000A50FC
		public override void ProcessServerCredentials(TlsCredentials serverCredentials)
		{
			if (!(serverCredentials is TlsEncryptionCredentials))
			{
				throw new TlsFatalAlert(80);
			}
			this.ProcessServerCertificate(serverCredentials.Certificate);
			this.mServerCredentials = (TlsEncryptionCredentials)serverCredentials;
		}

		// Token: 0x06001FBC RID: 8124 RVA: 0x000A6134 File Offset: 0x000A5134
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
			if (this.mServerPublicKey.IsPrivate)
			{
				throw new TlsFatalAlert(80);
			}
			this.mRsaServerPublicKey = this.ValidateRsaPublicKey((RsaKeyParameters)this.mServerPublicKey);
			TlsUtilities.ValidateKeyUsage(certificateAt, 32);
			base.ProcessServerCertificate(serverCertificate);
		}

		// Token: 0x06001FBD RID: 8125 RVA: 0x000A61D0 File Offset: 0x000A51D0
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
					if (b != 64)
					{
						throw new TlsFatalAlert(47);
					}
					break;
				}
			}
		}

		// Token: 0x06001FBE RID: 8126 RVA: 0x000A6214 File Offset: 0x000A5214
		public override void ProcessClientCredentials(TlsCredentials clientCredentials)
		{
			if (!(clientCredentials is TlsSignerCredentials))
			{
				throw new TlsFatalAlert(80);
			}
		}

		// Token: 0x06001FBF RID: 8127 RVA: 0x000A6234 File Offset: 0x000A5234
		public override void GenerateClientKeyExchange(Stream output)
		{
			this.mPremasterSecret = TlsRsaUtilities.GenerateEncryptedPreMasterSecret(this.mContext, this.mRsaServerPublicKey, output);
		}

		// Token: 0x06001FC0 RID: 8128 RVA: 0x000A625C File Offset: 0x000A525C
		public override void ProcessClientKeyExchange(Stream input)
		{
			byte[] array;
			if (TlsUtilities.IsSsl(this.mContext))
			{
				array = Streams.ReadAll(input);
			}
			else
			{
				array = TlsUtilities.ReadOpaque16(input);
			}
			this.mPremasterSecret = this.mServerCredentials.DecryptPreMasterSecret(array);
		}

		// Token: 0x06001FC1 RID: 8129 RVA: 0x000A6298 File Offset: 0x000A5298
		public override byte[] GeneratePremasterSecret()
		{
			if (this.mPremasterSecret == null)
			{
				throw new TlsFatalAlert(80);
			}
			byte[] array = this.mPremasterSecret;
			this.mPremasterSecret = null;
			return array;
		}

		// Token: 0x06001FC2 RID: 8130 RVA: 0x000A62C4 File Offset: 0x000A52C4
		protected virtual RsaKeyParameters ValidateRsaPublicKey(RsaKeyParameters key)
		{
			if (!key.Exponent.IsProbablePrime(2))
			{
				throw new TlsFatalAlert(47);
			}
			return key;
		}

		// Token: 0x0400145F RID: 5215
		protected AsymmetricKeyParameter mServerPublicKey = null;

		// Token: 0x04001460 RID: 5216
		protected RsaKeyParameters mRsaServerPublicKey = null;

		// Token: 0x04001461 RID: 5217
		protected TlsEncryptionCredentials mServerCredentials = null;

		// Token: 0x04001462 RID: 5218
		protected byte[] mPremasterSecret;
	}
}
