using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x02000536 RID: 1334
	public interface ECMultiplier
	{
		// Token: 0x0600286A RID: 10346
		ECPoint Multiply(ECPoint p, BigInteger k);
	}
}
