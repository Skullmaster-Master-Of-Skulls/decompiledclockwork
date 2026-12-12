using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x02000301 RID: 769
	public interface IBlockCipher
	{
		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06001397 RID: 5015
		string AlgorithmName { get; }

		// Token: 0x06001398 RID: 5016
		void Init(bool forEncryption, ICipherParameters parameters);

		// Token: 0x06001399 RID: 5017
		int GetBlockSize();

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x0600139A RID: 5018
		bool IsPartialBlockOkay { get; }

		// Token: 0x0600139B RID: 5019
		int ProcessBlock(byte[] inBuf, int inOff, byte[] outBuf, int outOff);

		// Token: 0x0600139C RID: 5020
		void Reset();
	}
}
