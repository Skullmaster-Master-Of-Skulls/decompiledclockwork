using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x02000548 RID: 1352
	public class ZSignedDigitL2RMultiplier : AbstractECMultiplier
	{
		// Token: 0x060028AE RID: 10414 RVA: 0x000CE5DC File Offset: 0x000CD5DC
		protected override ECPoint MultiplyPositive(ECPoint p, BigInteger k)
		{
			ECPoint ecpoint = p.Normalize();
			ECPoint ecpoint2 = ecpoint.Negate();
			ECPoint ecpoint3 = ecpoint;
			int bitLength = k.BitLength;
			int lowestSetBit = k.GetLowestSetBit();
			int num = bitLength;
			while (--num > lowestSetBit)
			{
				ecpoint3 = ecpoint3.TwicePlus(k.TestBit(num) ? ecpoint : ecpoint2);
			}
			return ecpoint3.TimesPow2(lowestSetBit);
		}
	}
}
