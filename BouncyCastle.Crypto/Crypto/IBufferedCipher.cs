using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x02000376 RID: 886
	public interface IBufferedCipher
	{
		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x060017EA RID: 6122
		string AlgorithmName { get; }

		// Token: 0x060017EB RID: 6123
		void Init(bool forEncryption, ICipherParameters parameters);

		// Token: 0x060017EC RID: 6124
		int GetBlockSize();

		// Token: 0x060017ED RID: 6125
		int GetOutputSize(int inputLen);

		// Token: 0x060017EE RID: 6126
		int GetUpdateOutputSize(int inputLen);

		// Token: 0x060017EF RID: 6127
		byte[] ProcessByte(byte input);

		// Token: 0x060017F0 RID: 6128
		int ProcessByte(byte input, byte[] output, int outOff);

		// Token: 0x060017F1 RID: 6129
		byte[] ProcessBytes(byte[] input);

		// Token: 0x060017F2 RID: 6130
		byte[] ProcessBytes(byte[] input, int inOff, int length);

		// Token: 0x060017F3 RID: 6131
		int ProcessBytes(byte[] input, byte[] output, int outOff);

		// Token: 0x060017F4 RID: 6132
		int ProcessBytes(byte[] input, int inOff, int length, byte[] output, int outOff);

		// Token: 0x060017F5 RID: 6133
		byte[] DoFinal();

		// Token: 0x060017F6 RID: 6134
		byte[] DoFinal(byte[] input);

		// Token: 0x060017F7 RID: 6135
		byte[] DoFinal(byte[] input, int inOff, int length);

		// Token: 0x060017F8 RID: 6136
		int DoFinal(byte[] output, int outOff);

		// Token: 0x060017F9 RID: 6137
		int DoFinal(byte[] input, byte[] output, int outOff);

		// Token: 0x060017FA RID: 6138
		int DoFinal(byte[] input, int inOff, int length, byte[] output, int outOff);

		// Token: 0x060017FB RID: 6139
		void Reset();
	}
}
