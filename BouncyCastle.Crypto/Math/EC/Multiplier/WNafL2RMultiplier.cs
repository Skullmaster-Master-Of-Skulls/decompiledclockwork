using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x02000543 RID: 1347
	public class WNafL2RMultiplier : AbstractECMultiplier
	{
		// Token: 0x0600288B RID: 10379 RVA: 0x000CD874 File Offset: 0x000CC874
		protected override ECPoint MultiplyPositive(ECPoint p, BigInteger k)
		{
			int num = Math.Max(2, Math.Min(16, this.GetWindowSize(k.BitLength)));
			WNafPreCompInfo wnafPreCompInfo = WNafUtilities.Precompute(p, num, true);
			ECPoint[] preComp = wnafPreCompInfo.PreComp;
			ECPoint[] preCompNeg = wnafPreCompInfo.PreCompNeg;
			int[] array = WNafUtilities.GenerateCompactWindowNaf(num, k);
			ECPoint ecpoint = p.Curve.Infinity;
			int i = array.Length;
			if (i > 1)
			{
				int num2 = array[--i];
				int num3 = num2 >> 16;
				int num4 = num2 & 65535;
				int num5 = Math.Abs(num3);
				ECPoint[] array2 = ((num3 < 0) ? preCompNeg : preComp);
				if (num5 << 2 < 1 << num)
				{
					int num6 = (int)LongArray.BitLengths[num5];
					int num7 = num - num6;
					int num8 = num5 ^ (1 << num6 - 1);
					int num9 = (1 << num - 1) - 1;
					int num10 = (num8 << num7) + 1;
					ecpoint = array2[num9 >> 1].Add(array2[num10 >> 1]);
					num4 -= num7;
				}
				else
				{
					ecpoint = array2[num5 >> 1];
				}
				ecpoint = ecpoint.TimesPow2(num4);
			}
			while (i > 0)
			{
				int num11 = array[--i];
				int num12 = num11 >> 16;
				int num13 = num11 & 65535;
				int num14 = Math.Abs(num12);
				ECPoint[] array3 = ((num12 < 0) ? preCompNeg : preComp);
				ECPoint ecpoint2 = array3[num14 >> 1];
				ecpoint = ecpoint.TwicePlus(ecpoint2);
				ecpoint = ecpoint.TimesPow2(num13);
			}
			return ecpoint;
		}

		// Token: 0x0600288C RID: 10380 RVA: 0x000CD9D4 File Offset: 0x000CC9D4
		protected virtual int GetWindowSize(int bits)
		{
			return WNafUtilities.GetWindowSize(bits);
		}
	}
}
