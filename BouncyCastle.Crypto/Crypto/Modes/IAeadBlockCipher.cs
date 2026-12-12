using System;

namespace Org.BouncyCastle.Crypto.Modes
{
	// Token: 0x02000373 RID: 883
	public interface IAeadBlockCipher
	{
		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x060017BF RID: 6079
		string AlgorithmName { get; }

		// Token: 0x060017C0 RID: 6080
		IBlockCipher GetUnderlyingCipher();

		// Token: 0x060017C1 RID: 6081
		void Init(bool forEncryption, ICipherParameters parameters);

		// Token: 0x060017C2 RID: 6082
		int GetBlockSize();

		// Token: 0x060017C3 RID: 6083
		void ProcessAadByte(byte input);

		// Token: 0x060017C4 RID: 6084
		void ProcessAadBytes(byte[] inBytes, int inOff, int len);

		// Token: 0x060017C5 RID: 6085
		int ProcessByte(byte input, byte[] outBytes, int outOff);

		// Token: 0x060017C6 RID: 6086
		int ProcessBytes(byte[] inBytes, int inOff, int len, byte[] outBytes, int outOff);

		// Token: 0x060017C7 RID: 6087
		int DoFinal(byte[] outBytes, int outOff);

		// Token: 0x060017C8 RID: 6088
		byte[] GetMac();

		// Token: 0x060017C9 RID: 6089
		int GetUpdateOutputSize(int len);

		// Token: 0x060017CA RID: 6090
		int GetOutputSize(int len);

		// Token: 0x060017CB RID: 6091
		void Reset();
	}
}
