using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Signers
{
	// Token: 0x020003FC RID: 1020
	public interface IDsaKCalculator
	{
		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06001B27 RID: 6951
		bool IsDeterministic { get; }

		// Token: 0x06001B28 RID: 6952
		void Init(BigInteger n, SecureRandom random);

		// Token: 0x06001B29 RID: 6953
		void Init(BigInteger n, BigInteger d, byte[] message);

		// Token: 0x06001B2A RID: 6954
		BigInteger NextK();
	}
}
