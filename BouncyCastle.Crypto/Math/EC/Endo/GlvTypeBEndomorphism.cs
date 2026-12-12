using System;

namespace Org.BouncyCastle.Math.EC.Endo
{
	// Token: 0x02000534 RID: 1332
	public class GlvTypeBEndomorphism : GlvEndomorphism, ECEndomorphism
	{
		// Token: 0x0600285D RID: 10333 RVA: 0x000CCED4 File Offset: 0x000CBED4
		public GlvTypeBEndomorphism(ECCurve curve, GlvTypeBParameters parameters)
		{
			this.m_curve = curve;
			this.m_parameters = parameters;
			this.m_pointMap = new ScaleXPointMap(curve.FromBigInteger(parameters.Beta));
		}

		// Token: 0x0600285E RID: 10334 RVA: 0x000CCF0C File Offset: 0x000CBF0C
		public virtual BigInteger[] DecomposeScalar(BigInteger k)
		{
			int bits = this.m_parameters.Bits;
			BigInteger bigInteger = this.CalculateB(k, this.m_parameters.G1, bits);
			BigInteger bigInteger2 = this.CalculateB(k, this.m_parameters.G2, bits);
			BigInteger[] v = this.m_parameters.V1;
			BigInteger[] v2 = this.m_parameters.V2;
			BigInteger bigInteger3 = k.Subtract(bigInteger.Multiply(v[0]).Add(bigInteger2.Multiply(v2[0])));
			BigInteger bigInteger4 = bigInteger.Multiply(v[1]).Add(bigInteger2.Multiply(v2[1])).Negate();
			return new BigInteger[] { bigInteger3, bigInteger4 };
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x0600285F RID: 10335 RVA: 0x000CCFBC File Offset: 0x000CBFBC
		public virtual ECPointMap PointMap
		{
			get
			{
				return this.m_pointMap;
			}
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06002860 RID: 10336 RVA: 0x000CCFD0 File Offset: 0x000CBFD0
		public virtual bool HasEfficientPointMap
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002861 RID: 10337 RVA: 0x000CCFE0 File Offset: 0x000CBFE0
		protected virtual BigInteger CalculateB(BigInteger k, BigInteger g, int t)
		{
			bool flag = g.SignValue < 0;
			BigInteger bigInteger = k.Multiply(g.Abs());
			bool flag2 = bigInteger.TestBit(t - 1);
			bigInteger = bigInteger.ShiftRight(t);
			if (flag2)
			{
				bigInteger = bigInteger.Add(BigInteger.One);
			}
			if (!flag)
			{
				return bigInteger;
			}
			return bigInteger.Negate();
		}

		// Token: 0x04001586 RID: 5510
		protected readonly ECCurve m_curve;

		// Token: 0x04001587 RID: 5511
		protected readonly GlvTypeBParameters m_parameters;

		// Token: 0x04001588 RID: 5512
		protected readonly ECPointMap m_pointMap;
	}
}
