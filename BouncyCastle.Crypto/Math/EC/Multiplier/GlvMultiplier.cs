using System;
using Org.BouncyCastle.Math.EC.Endo;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x0200053D RID: 1341
	public class GlvMultiplier : AbstractECMultiplier
	{
		// Token: 0x0600287D RID: 10365 RVA: 0x000CD4C0 File Offset: 0x000CC4C0
		public GlvMultiplier(ECCurve curve, GlvEndomorphism glvEndomorphism)
		{
			if (curve == null || curve.Order == null)
			{
				throw new ArgumentException("Need curve with known group order", "curve");
			}
			this.curve = curve;
			this.glvEndomorphism = glvEndomorphism;
		}

		// Token: 0x0600287E RID: 10366 RVA: 0x000CD4FC File Offset: 0x000CC4FC
		protected override ECPoint MultiplyPositive(ECPoint p, BigInteger k)
		{
			if (!this.curve.Equals(p.Curve))
			{
				throw new InvalidOperationException();
			}
			BigInteger order = p.Curve.Order;
			BigInteger[] array = this.glvEndomorphism.DecomposeScalar(k.Mod(order));
			BigInteger bigInteger = array[0];
			BigInteger bigInteger2 = array[1];
			ECPointMap pointMap = this.glvEndomorphism.PointMap;
			if (this.glvEndomorphism.HasEfficientPointMap)
			{
				return ECAlgorithms.ImplShamirsTrickWNaf(p, bigInteger, pointMap, bigInteger2);
			}
			return ECAlgorithms.ImplShamirsTrickWNaf(p, bigInteger, pointMap.Map(p), bigInteger2);
		}

		// Token: 0x04001593 RID: 5523
		protected readonly ECCurve curve;

		// Token: 0x04001594 RID: 5524
		protected readonly GlvEndomorphism glvEndomorphism;
	}
}
