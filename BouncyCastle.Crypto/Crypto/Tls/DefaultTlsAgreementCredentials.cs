using System;
using Org.BouncyCastle.Crypto.Agreement;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000438 RID: 1080
	public class DefaultTlsAgreementCredentials : AbstractTlsAgreementCredentials
	{
		// Token: 0x06001CD8 RID: 7384 RVA: 0x00098DE4 File Offset: 0x00097DE4
		public DefaultTlsAgreementCredentials(Certificate certificate, AsymmetricKeyParameter privateKey)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			if (certificate.IsEmpty)
			{
				throw new ArgumentException("cannot be empty", "certificate");
			}
			if (privateKey == null)
			{
				throw new ArgumentNullException("privateKey");
			}
			if (!privateKey.IsPrivate)
			{
				throw new ArgumentException("must be private", "privateKey");
			}
			if (privateKey is DHPrivateKeyParameters)
			{
				this.mBasicAgreement = new DHBasicAgreement();
				this.mTruncateAgreement = true;
			}
			else
			{
				if (!(privateKey is ECPrivateKeyParameters))
				{
					throw new ArgumentException("type not supported: " + Platform.GetTypeName(privateKey), "privateKey");
				}
				this.mBasicAgreement = new ECDHBasicAgreement();
				this.mTruncateAgreement = false;
			}
			this.mCertificate = certificate;
			this.mPrivateKey = privateKey;
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06001CD9 RID: 7385 RVA: 0x00098EA4 File Offset: 0x00097EA4
		public override Certificate Certificate
		{
			get
			{
				return this.mCertificate;
			}
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x00098EB8 File Offset: 0x00097EB8
		public override byte[] GenerateAgreement(AsymmetricKeyParameter peerPublicKey)
		{
			this.mBasicAgreement.Init(this.mPrivateKey);
			BigInteger bigInteger = this.mBasicAgreement.CalculateAgreement(peerPublicKey);
			if (this.mTruncateAgreement)
			{
				return BigIntegers.AsUnsignedByteArray(bigInteger);
			}
			return BigIntegers.AsUnsignedByteArray(this.mBasicAgreement.GetFieldSize(), bigInteger);
		}

		// Token: 0x0400125D RID: 4701
		protected readonly Certificate mCertificate;

		// Token: 0x0400125E RID: 4702
		protected readonly AsymmetricKeyParameter mPrivateKey;

		// Token: 0x0400125F RID: 4703
		protected readonly IBasicAgreement mBasicAgreement;

		// Token: 0x04001260 RID: 4704
		protected readonly bool mTruncateAgreement;
	}
}
