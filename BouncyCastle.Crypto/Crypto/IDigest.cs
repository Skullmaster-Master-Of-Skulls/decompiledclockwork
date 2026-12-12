using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020002BB RID: 699
	public interface IDigest
	{
		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06001114 RID: 4372
		string AlgorithmName { get; }

		// Token: 0x06001115 RID: 4373
		int GetDigestSize();

		// Token: 0x06001116 RID: 4374
		int GetByteLength();

		// Token: 0x06001117 RID: 4375
		void Update(byte input);

		// Token: 0x06001118 RID: 4376
		void BlockUpdate(byte[] input, int inOff, int length);

		// Token: 0x06001119 RID: 4377
		int DoFinal(byte[] output, int outOff);

		// Token: 0x0600111A RID: 4378
		void Reset();
	}
}
