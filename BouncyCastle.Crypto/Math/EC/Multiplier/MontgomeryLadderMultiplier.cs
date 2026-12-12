using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x0200053F RID: 1343
	public class MontgomeryLadderMultiplier : AbstractECMultiplier
	{
		// Token: 0x06002883 RID: 10371 RVA: 0x000CD6C0 File Offset: 0x000CC6C0
		protected override ECPoint MultiplyPositive(ECPoint p, BigInteger k)
		{
			ECPoint[] array = new ECPoint[]
			{
				p.Curve.Infinity,
				p
			};
			int bitLength = k.BitLength;
			int num = bitLength;
			while (--num >= 0)
			{
				int num2 = (k.TestBit(num) ? 1 : 0);
				int num3 = 1 - num2;
				array[num3] = array[num3].Add(array[num2]);
				array[num2] = array[num2].Twice();
			}
			return array[0];
		}
	}
}
