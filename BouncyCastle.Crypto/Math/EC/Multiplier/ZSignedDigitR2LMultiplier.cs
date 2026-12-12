using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x02000549 RID: 1353
	public class ZSignedDigitR2LMultiplier : AbstractECMultiplier
	{
		// Token: 0x060028B0 RID: 10416 RVA: 0x000CE64C File Offset: 0x000CD64C
		protected override ECPoint MultiplyPositive(ECPoint p, BigInteger k)
		{
			ECPoint ecpoint = p.Curve.Infinity;
			int bitLength = k.BitLength;
			int lowestSetBit = k.GetLowestSetBit();
			ECPoint ecpoint2 = p.TimesPow2(lowestSetBit);
			int num = lowestSetBit;
			while (++num < bitLength)
			{
				ecpoint = ecpoint.Add(k.TestBit(num) ? ecpoint2 : ecpoint2.Negate());
				ecpoint2 = ecpoint2.Twice();
			}
			return ecpoint.Add(ecpoint2);
		}
	}
}
