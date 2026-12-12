using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x0200053C RID: 1340
	public class FixedPointUtilities
	{
		// Token: 0x06002878 RID: 10360 RVA: 0x000CD340 File Offset: 0x000CC340
		public static int GetCombSize(ECCurve c)
		{
			BigInteger order = c.Order;
			if (order != null)
			{
				return order.BitLength;
			}
			return c.FieldSize + 1;
		}

		// Token: 0x06002879 RID: 10361 RVA: 0x000CD368 File Offset: 0x000CC368
		public static FixedPointPreCompInfo GetFixedPointPreCompInfo(PreCompInfo preCompInfo)
		{
			if (preCompInfo != null && preCompInfo is FixedPointPreCompInfo)
			{
				return (FixedPointPreCompInfo)preCompInfo;
			}
			return new FixedPointPreCompInfo();
		}

		// Token: 0x0600287A RID: 10362 RVA: 0x000CD38C File Offset: 0x000CC38C
		public static FixedPointPreCompInfo Precompute(ECPoint p, int minWidth)
		{
			ECCurve curve = p.Curve;
			int num = 1 << minWidth;
			FixedPointPreCompInfo fixedPointPreCompInfo = FixedPointUtilities.GetFixedPointPreCompInfo(curve.GetPreCompInfo(p, FixedPointUtilities.PRECOMP_NAME));
			ECPoint[] array = fixedPointPreCompInfo.PreComp;
			if (array == null || array.Length < num)
			{
				int combSize = FixedPointUtilities.GetCombSize(curve);
				int num2 = (combSize + minWidth - 1) / minWidth;
				ECPoint[] array2 = new ECPoint[minWidth];
				array2[0] = p;
				for (int i = 1; i < minWidth; i++)
				{
					array2[i] = array2[i - 1].TimesPow2(num2);
				}
				curve.NormalizeAll(array2);
				array = new ECPoint[num];
				array[0] = curve.Infinity;
				for (int j = minWidth - 1; j >= 0; j--)
				{
					ECPoint ecpoint = array2[j];
					int num3 = 1 << j;
					for (int k = num3; k < num; k += num3 << 1)
					{
						array[k] = array[k - num3].Add(ecpoint);
					}
				}
				curve.NormalizeAll(array);
				fixedPointPreCompInfo.PreComp = array;
				fixedPointPreCompInfo.Width = minWidth;
				curve.SetPreCompInfo(p, FixedPointUtilities.PRECOMP_NAME, fixedPointPreCompInfo);
			}
			return fixedPointPreCompInfo;
		}

		// Token: 0x04001592 RID: 5522
		public static readonly string PRECOMP_NAME = "bc_fixed_point";
	}
}
