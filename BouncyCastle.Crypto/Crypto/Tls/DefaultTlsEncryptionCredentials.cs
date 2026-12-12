using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200043B RID: 1083
	public class DefaultTlsEncryptionCredentials : AbstractTlsEncryptionCredentials
	{
		// Token: 0x06001CFD RID: 7421 RVA: 0x0009954C File Offset: 0x0009854C
		public DefaultTlsEncryptionCredentials(TlsContext context, Certificate certificate, AsymmetricKeyParameter privateKey)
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
				throw new ArgumentNullException("'privateKey' cannot be null");
			}
			if (!privateKey.IsPrivate)
			{
				throw new ArgumentException("must be private", "privateKey");
			}
			if (!(privateKey is RsaKeyParameters))
			{
				throw new ArgumentException("type not supported: " + Platform.GetTypeName(privateKey), "privateKey");
			}
			this.mContext = context;
			this.mCertificate = certificate;
			this.mPrivateKey = privateKey;
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06001CFE RID: 7422 RVA: 0x000995E4 File Offset: 0x000985E4
		public override Certificate Certificate
		{
			get
			{
				return this.mCertificate;
			}
		}

		// Token: 0x06001CFF RID: 7423 RVA: 0x000995F8 File Offset: 0x000985F8
		public override byte[] DecryptPreMasterSecret(byte[] encryptedPreMasterSecret)
		{
			return TlsRsaUtilities.SafeDecryptPreMasterSecret(this.mContext, (RsaKeyParameters)this.mPrivateKey, encryptedPreMasterSecret);
		}

		// Token: 0x04001261 RID: 4705
		protected readonly TlsContext mContext;

		// Token: 0x04001262 RID: 4706
		protected readonly Certificate mCertificate;

		// Token: 0x04001263 RID: 4707
		protected readonly AsymmetricKeyParameter mPrivateKey;
	}
}
