using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000418 RID: 1048
	public interface TlsSigner
	{
		// Token: 0x06001C39 RID: 7225
		void Init(TlsContext context);

		// Token: 0x06001C3A RID: 7226
		byte[] GenerateRawSignature(AsymmetricKeyParameter privateKey, byte[] md5AndSha1);

		// Token: 0x06001C3B RID: 7227
		byte[] GenerateRawSignature(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey, byte[] hash);

		// Token: 0x06001C3C RID: 7228
		bool VerifyRawSignature(byte[] sigBytes, AsymmetricKeyParameter publicKey, byte[] md5AndSha1);

		// Token: 0x06001C3D RID: 7229
		bool VerifyRawSignature(SignatureAndHashAlgorithm algorithm, byte[] sigBytes, AsymmetricKeyParameter publicKey, byte[] hash);

		// Token: 0x06001C3E RID: 7230
		ISigner CreateSigner(AsymmetricKeyParameter privateKey);

		// Token: 0x06001C3F RID: 7231
		ISigner CreateSigner(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey);

		// Token: 0x06001C40 RID: 7232
		ISigner CreateVerifyer(AsymmetricKeyParameter publicKey);

		// Token: 0x06001C41 RID: 7233
		ISigner CreateVerifyer(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter publicKey);

		// Token: 0x06001C42 RID: 7234
		bool IsValidPublicKey(AsymmetricKeyParameter publicKey);
	}
}
