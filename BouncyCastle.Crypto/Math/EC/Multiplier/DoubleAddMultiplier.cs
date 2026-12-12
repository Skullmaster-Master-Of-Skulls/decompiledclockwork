using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x02000538 RID: 1336
	public class DoubleAddMultiplier : AbstractECMultiplier
	{
		// Token: 0x0600286E RID: 10350 RVA: 0x000CD168 File Offset: 0x000CC168
		protected override ECPoint MultiplyPositive(ECPoint p, BigInteger k)
		{
			ECPoint[] array = new ECPoint[]
			{
				p.Curve.Infinity,
				p
			};
			int bitLength = k.BitLength;
			for (int i = 0; i < bitLength; i++)
			{
				int num = (k.TestBit(i) ? 1 : 0);
				int num2 = 1 - num;
				array[num2] = array[num2].TwicePlus(array[num]);
			}
			return array[0];
		}
	}
}
