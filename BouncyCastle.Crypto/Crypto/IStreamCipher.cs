using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x0200030E RID: 782
	public interface IStreamCipher
	{
		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06001435 RID: 5173
		string AlgorithmName { get; }

		// Token: 0x06001436 RID: 5174
		void Init(bool forEncryption, ICipherParameters parameters);

		// Token: 0x06001437 RID: 5175
		byte ReturnByte(byte input);

		// Token: 0x06001438 RID: 5176
		void ProcessBytes(byte[] input, int inOff, int length, byte[] output, int outOff);

		// Token: 0x06001439 RID: 5177
		void Reset();
	}
}
