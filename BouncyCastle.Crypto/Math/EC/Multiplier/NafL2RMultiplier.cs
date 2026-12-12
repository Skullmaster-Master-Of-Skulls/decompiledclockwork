using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x02000540 RID: 1344
	public class NafL2RMultiplier : AbstractECMultiplier
	{
		// Token: 0x06002885 RID: 10373 RVA: 0x000CD744 File Offset: 0x000CC744
		protected override ECPoint MultiplyPositive(ECPoint p, BigInteger k)
		{
			int[] array = WNafUtilities.GenerateCompactNaf(k);
			ECPoint ecpoint = p.Normalize();
			ECPoint ecpoint2 = ecpoint.Negate();
			ECPoint ecpoint3 = p.Curve.Infinity;
			int num = array.Length;
			while (--num >= 0)
			{
				int num2 = array[num];
				int num3 = num2 >> 16;
				int num4 = num2 & 65535;
				ecpoint3 = ecpoint3.TwicePlus((num3 < 0) ? ecpoint2 : ecpoint);
				ecpoint3 = ecpoint3.TimesPow2(num4);
			}
			return ecpoint3;
		}
	}
}
