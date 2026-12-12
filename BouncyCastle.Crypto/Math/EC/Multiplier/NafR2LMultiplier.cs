using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x02000541 RID: 1345
	public class NafR2LMultiplier : AbstractECMultiplier
	{
		// Token: 0x06002887 RID: 10375 RVA: 0x000CD7C8 File Offset: 0x000CC7C8
		protected override ECPoint MultiplyPositive(ECPoint p, BigInteger k)
		{
			int[] array = WNafUtilities.GenerateCompactNaf(k);
			ECPoint ecpoint = p.Curve.Infinity;
			ECPoint ecpoint2 = p;
			int num = 0;
			foreach (int num2 in array)
			{
				int num3 = num2 >> 16;
				num += num2 & 65535;
				ecpoint2 = ecpoint2.TimesPow2(num);
				ecpoint = ecpoint.Add((num3 < 0) ? ecpoint2.Negate() : ecpoint2);
				num = 1;
			}
			return ecpoint;
		}
	}
}
