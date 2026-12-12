using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200043D RID: 1085
	public class DefaultTlsSignerCredentials : AbstractTlsSignerCredentials
	{
		// Token: 0x06001D0F RID: 7439 RVA: 0x000998D0 File Offset: 0x000988D0
		public DefaultTlsSignerCredentials(TlsContext context, Certificate certificate, AsymmetricKeyParameter privateKey)
			: this(context, certificate, privateKey, null)
		{
		}

		// Token: 0x06001D10 RID: 7440 RVA: 0x000998E8 File Offset: 0x000988E8
		public DefaultTlsSignerCredentials(TlsContext context, Certificate certificate, AsymmetricKeyParameter privateKey, SignatureAndHashAlgorithm signatureAndHashAlgorithm)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			if (certificate.IsEmpty)
			{
				throw new ArgumentException("cannot be empty", "clientCertificate");
			}
			if (privateKey == null)
			{
				throw new ArgumentNullException("privateKey");
			}
			if (!privateKey.IsPrivate)
			{
				throw new ArgumentException("must be private", "privateKey");
			}
			if (TlsUtilities.IsTlsV12(context) && signatureAndHashAlgorithm == null)
			{
				throw new ArgumentException("cannot be null for (D)TLS 1.2+", "signatureAndHashAlgorithm");
			}
			if (privateKey is RsaKeyParameters)
			{
				this.mSigner = new TlsRsaSigner();
			}
			else if (privateKey is DsaPrivateKeyParameters)
			{
				this.mSigner = new TlsDssSigner();
			}
			else
			{
				if (!(privateKey is ECPrivateKeyParameters))
				{
					throw new ArgumentException("type not supported: " + Platform.GetTypeName(privateKey), "privateKey");
				}
				this.mSigner = new TlsECDsaSigner();
			}
			this.mSigner.Init(context);
			this.mContext = context;
			this.mCertificate = certificate;
			this.mPrivateKey = privateKey;
			this.mSignatureAndHashAlgorithm = signatureAndHashAlgorithm;
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06001D11 RID: 7441 RVA: 0x000999E8 File Offset: 0x000989E8
		public override Certificate Certificate
		{
			get
			{
				return this.mCertificate;
			}
		}

		// Token: 0x06001D12 RID: 7442 RVA: 0x000999FC File Offset: 0x000989FC
		public override byte[] GenerateCertificateSignature(byte[] hash)
		{
			byte[] array;
			try
			{
				if (TlsUtilities.IsTlsV12(this.mContext))
				{
					array = this.mSigner.GenerateRawSignature(this.mSignatureAndHashAlgorithm, this.mPrivateKey, hash);
				}
				else
				{
					array = this.mSigner.GenerateRawSignature(this.mPrivateKey, hash);
				}
			}
			catch (CryptoException ex)
			{
				throw new TlsFatalAlert(80, ex);
			}
			return array;
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06001D13 RID: 7443 RVA: 0x00099A70 File Offset: 0x00098A70
		public override SignatureAndHashAlgorithm SignatureAndHashAlgorithm
		{
			get
			{
				return this.mSignatureAndHashAlgorithm;
			}
		}

		// Token: 0x04001264 RID: 4708
		protected readonly TlsContext mContext;

		// Token: 0x04001265 RID: 4709
		protected readonly Certificate mCertificate;

		// Token: 0x04001266 RID: 4710
		protected readonly AsymmetricKeyParameter mPrivateKey;

		// Token: 0x04001267 RID: 4711
		protected readonly SignatureAndHashAlgorithm mSignatureAndHashAlgorithm;

		// Token: 0x04001268 RID: 4712
		protected readonly TlsSigner mSigner;
	}
}
