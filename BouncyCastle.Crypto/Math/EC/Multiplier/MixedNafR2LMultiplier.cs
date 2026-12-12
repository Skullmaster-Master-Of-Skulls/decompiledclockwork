using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x0200053E RID: 1342
	public class MixedNafR2LMultiplier : AbstractECMultiplier
	{
		// Token: 0x0600287F RID: 10367 RVA: 0x000CD580 File Offset: 0x000CC580
		public MixedNafR2LMultiplier()
			: this(2, 4)
		{
		}

		// Token: 0x06002880 RID: 10368 RVA: 0x000CD598 File Offset: 0x000CC598
		public MixedNafR2LMultiplier(int additionCoord, int doublingCoord)
		{
			this.additionCoord = additionCoord;
			this.doublingCoord = doublingCoord;
		}

		// Token: 0x06002881 RID: 10369 RVA: 0x000CD5BC File Offset: 0x000CC5BC
		protected override ECPoint MultiplyPositive(ECPoint p, BigInteger k)
		{
			ECCurve curve = p.Curve;
			ECCurve eccurve = this.ConfigureCurve(curve, this.additionCoord);
			ECCurve eccurve2 = this.ConfigureCurve(curve, this.doublingCoord);
			int[] array = WNafUtilities.GenerateCompactNaf(k);
			ECPoint ecpoint = eccurve.Infinity;
			ECPoint ecpoint2 = eccurve2.ImportPoint(p);
			int num = 0;
			foreach (int num2 in array)
			{
				int num3 = num2 >> 16;
				num += num2 & 65535;
				ecpoint2 = ecpoint2.TimesPow2(num);
				ECPoint ecpoint3 = eccurve.ImportPoint(ecpoint2);
				if (num3 < 0)
				{
					ecpoint3 = ecpoint3.Negate();
				}
				ecpoint = ecpoint.Add(ecpoint3);
				num = 1;
			}
			return curve.ImportPoint(ecpoint);
		}

		// Token: 0x06002882 RID: 10370 RVA: 0x000CD66C File Offset: 0x000CC66C
		protected virtual ECCurve ConfigureCurve(ECCurve c, int coord)
		{
			if (c.CoordinateSystem == coord)
			{
				return c;
			}
			if (!c.SupportsCoordinateSystem(coord))
			{
				throw new ArgumentException("Coordinate system " + coord + " not supported by this curve", "coord");
			}
			return c.Configure().SetCoordinateSystem(coord).Create();
		}

		// Token: 0x04001595 RID: 5525
		protected readonly int additionCoord;

		// Token: 0x04001596 RID: 5526
		protected readonly int doublingCoord;
	}
}
