using System;
using Org.BouncyCastle.Crypto.Prng.Drbg;

namespace Org.BouncyCastle.Crypto.Prng
{
	// Token: 0x020003E4 RID: 996
	internal interface IDrbgProvider
	{
		// Token: 0x06001A90 RID: 6800
		ISP80090Drbg Get(IEntropySource entropySource);
	}
}
