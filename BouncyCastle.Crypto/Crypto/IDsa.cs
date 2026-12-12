using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020003F4 RID: 1012
	public interface IDsa
	{
		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06001AF0 RID: 6896
		string AlgorithmName { get; }

		// Token: 0x06001AF1 RID: 6897
		void Init(bool forSigning, ICipherParameters parameters);

		// Token: 0x06001AF2 RID: 6898
		BigInteger[] GenerateSignature(byte[] message);

		// Token: 0x06001AF3 RID: 6899
		bool VerifySignature(byte[] message, BigInteger r, BigInteger s);
	}
}
