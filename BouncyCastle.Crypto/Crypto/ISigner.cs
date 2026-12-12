using System;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020003F2 RID: 1010
	public interface ISigner
	{
		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06001ADF RID: 6879
		string AlgorithmName { get; }

		// Token: 0x06001AE0 RID: 6880
		void Init(bool forSigning, ICipherParameters parameters);

		// Token: 0x06001AE1 RID: 6881
		void Update(byte input);

		// Token: 0x06001AE2 RID: 6882
		void BlockUpdate(byte[] input, int inOff, int length);

		// Token: 0x06001AE3 RID: 6883
		byte[] GenerateSignature();

		// Token: 0x06001AE4 RID: 6884
		bool VerifySignature(byte[] signature);

		// Token: 0x06001AE5 RID: 6885
		void Reset();
	}
}
