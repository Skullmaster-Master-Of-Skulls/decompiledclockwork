using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x02000537 RID: 1335
	public abstract class AbstractECMultiplier : ECMultiplier
	{
		// Token: 0x0600286B RID: 10347 RVA: 0x000CD104 File Offset: 0x000CC104
		public virtual ECPoint Multiply(ECPoint p, BigInteger k)
		{
			int signValue = k.SignValue;
			if (signValue == 0 || p.IsInfinity)
			{
				return p.Curve.Infinity;
			}
			ECPoint ecpoint = this.MultiplyPositive(p, k.Abs());
			ECPoint ecpoint2 = ((signValue > 0) ? ecpoint : ecpoint.Negate());
			return ECAlgorithms.ValidatePoint(ecpoint2);
		}

		// Token: 0x0600286C RID: 10348
		protected abstract ECPoint MultiplyPositive(ECPoint p, BigInteger k);
	}
}
