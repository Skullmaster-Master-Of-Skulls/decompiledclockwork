using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000419 RID: 1049
	public abstract class AbstractTlsSigner : TlsSigner
	{
		// Token: 0x06001C43 RID: 7235 RVA: 0x000975E8 File Offset: 0x000965E8
		public virtual void Init(TlsContext context)
		{
			this.mContext = context;
		}

		// Token: 0x06001C44 RID: 7236 RVA: 0x000975FC File Offset: 0x000965FC
		public virtual byte[] GenerateRawSignature(AsymmetricKeyParameter privateKey, byte[] md5AndSha1)
		{
			return this.GenerateRawSignature(null, privateKey, md5AndSha1);
		}

		// Token: 0x06001C45 RID: 7237
		public abstract byte[] GenerateRawSignature(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey, byte[] hash);

		// Token: 0x06001C46 RID: 7238 RVA: 0x00097614 File Offset: 0x00096614
		public virtual bool VerifyRawSignature(byte[] sigBytes, AsymmetricKeyParameter publicKey, byte[] md5AndSha1)
		{
			return this.VerifyRawSignature(null, sigBytes, publicKey, md5AndSha1);
		}

		// Token: 0x06001C47 RID: 7239
		public abstract bool VerifyRawSignature(SignatureAndHashAlgorithm algorithm, byte[] sigBytes, AsymmetricKeyParameter publicKey, byte[] hash);

		// Token: 0x06001C48 RID: 7240 RVA: 0x0009762C File Offset: 0x0009662C
		public virtual ISigner CreateSigner(AsymmetricKeyParameter privateKey)
		{
			return this.CreateSigner(null, privateKey);
		}

		// Token: 0x06001C49 RID: 7241
		public abstract ISigner CreateSigner(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey);

		// Token: 0x06001C4A RID: 7242 RVA: 0x00097644 File Offset: 0x00096644
		public virtual ISigner CreateVerifyer(AsymmetricKeyParameter publicKey)
		{
			return this.CreateVerifyer(null, publicKey);
		}

		// Token: 0x06001C4B RID: 7243
		public abstract ISigner CreateVerifyer(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter publicKey);

		// Token: 0x06001C4C RID: 7244
		public abstract bool IsValidPublicKey(AsymmetricKeyParameter publicKey);

		// Token: 0x040010F0 RID: 4336
		protected TlsContext mContext;
	}
}
