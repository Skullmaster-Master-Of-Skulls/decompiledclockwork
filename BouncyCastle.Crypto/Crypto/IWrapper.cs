using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x02000305 RID: 773
	public interface IWrapper
	{
		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x060013D4 RID: 5076
		string AlgorithmName { get; }

		// Token: 0x060013D5 RID: 5077
		void Init(bool forWrapping, ICipherParameters parameters);

		// Token: 0x060013D6 RID: 5078
		byte[] Wrap(byte[] input, int inOff, int length);

		// Token: 0x060013D7 RID: 5079
		byte[] Unwrap(byte[] input, int inOff, int length);
	}
}
