using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020002FD RID: 765
	public interface IAsymmetricBlockCipher
	{
		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06001368 RID: 4968
		string AlgorithmName { get; }

		// Token: 0x06001369 RID: 4969
		void Init(bool forEncryption, ICipherParameters parameters);

		// Token: 0x0600136A RID: 4970
		int GetInputBlockSize();

		// Token: 0x0600136B RID: 4971
		int GetOutputBlockSize();

		// Token: 0x0600136C RID: 4972
		byte[] ProcessBlock(byte[] inBuf, int inOff, int inLen);
	}
}
