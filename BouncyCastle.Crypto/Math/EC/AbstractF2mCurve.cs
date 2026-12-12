using System;
using Org.BouncyCastle.Math.EC.Abc;
using Org.BouncyCastle.Math.Field;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020004FC RID: 1276
	public abstract class AbstractF2mCurve : ECCurve
	{
		// Token: 0x060024F0 RID: 9456 RVA: 0x000BCC38 File Offset: 0x000BBC38
		public static BigInteger Inverse(int m, int[] ks, BigInteger x)
		{
			return new LongArray(x).ModInverse(m, ks).ToBigInteger();
		}

		// Token: 0x060024F1 RID: 9457 RVA: 0x000BCC58 File Offset: 0x000BBC58
		private static IFiniteField BuildField(int m, int k1, int k2, int k3)
		{
			if (k1 == 0)
			{
				throw new ArgumentException("k1 must be > 0");
			}
			if (k2 == 0)
			{
				if (k3 != 0)
				{
					throw new ArgumentException("k3 must be 0 if k2 == 0");
				}
				return FiniteFields.GetBinaryExtensionField(new int[] { 0, k1, m });
			}
			else
			{
				if (k2 <= k1)
				{
					throw new ArgumentException("k2 must be > k1");
				}
				if (k3 <= k2)
				{
					throw new ArgumentException("k3 must be > k2");
				}
				return FiniteFields.GetBinaryExtensionField(new int[] { 0, k1, k2, k3, m });
			}
		}

		// Token: 0x060024F2 RID: 9458 RVA: 0x000BCCD8 File Offset: 0x000BBCD8
		protected AbstractF2mCurve(int m, int k1, int k2, int k3)
			: base(AbstractF2mCurve.BuildField(m, k1, k2, k3))
		{
		}

		// Token: 0x060024F3 RID: 9459 RVA: 0x000BCCFC File Offset: 0x000BBCFC
		public override bool IsValidFieldElement(BigInteger x)
		{
			return x != null && x.SignValue >= 0 && x.BitLength <= this.FieldSize;
		}

		// Token: 0x060024F4 RID: 9460 RVA: 0x000BCD28 File Offset: 0x000BBD28
		[Obsolete("Per-point compression property will be removed")]
		public override ECPoint CreatePoint(BigInteger x, BigInteger y, bool withCompression)
		{
			ECFieldElement ecfieldElement = this.FromBigInteger(x);
			ECFieldElement ecfieldElement2 = this.FromBigInteger(y);
			switch (this.CoordinateSystem)
			{
			case 5:
			case 6:
				if (ecfieldElement.IsZero)
				{
					if (!ecfieldElement2.Square().Equals(this.B))
					{
						throw new ArgumentException();
					}
				}
				else
				{
					ecfieldElement2 = ecfieldElement2.Divide(ecfieldElement).Add(ecfieldElement);
				}
				break;
			}
			return this.CreateRawPoint(ecfieldElement, ecfieldElement2, withCompression);
		}

		// Token: 0x060024F5 RID: 9461 RVA: 0x000BCD98 File Offset: 0x000BBD98
		protected override ECPoint DecompressPoint(int yTilde, BigInteger X1)
		{
			ECFieldElement ecfieldElement = this.FromBigInteger(X1);
			ECFieldElement ecfieldElement2 = null;
			if (ecfieldElement.IsZero)
			{
				ecfieldElement2 = this.B.Sqrt();
			}
			else
			{
				ECFieldElement ecfieldElement3 = ecfieldElement.Square().Invert().Multiply(this.B)
					.Add(this.A)
					.Add(ecfieldElement);
				ECFieldElement ecfieldElement4 = this.SolveQuadradicEquation(ecfieldElement3);
				if (ecfieldElement4 != null)
				{
					if (ecfieldElement4.TestBitZero() != (yTilde == 1))
					{
						ecfieldElement4 = ecfieldElement4.AddOne();
					}
					switch (this.CoordinateSystem)
					{
					case 5:
					case 6:
						ecfieldElement2 = ecfieldElement4.Add(ecfieldElement);
						break;
					default:
						ecfieldElement2 = ecfieldElement4.Multiply(ecfieldElement);
						break;
					}
				}
			}
			if (ecfieldElement2 == null)
			{
				throw new ArgumentException("Invalid point compression");
			}
			return this.CreateRawPoint(ecfieldElement, ecfieldElement2, true);
		}

		// Token: 0x060024F6 RID: 9462 RVA: 0x000BCE50 File Offset: 0x000BBE50
		private ECFieldElement SolveQuadradicEquation(ECFieldElement beta)
		{
			if (beta.IsZero)
			{
				return beta;
			}
			ECFieldElement ecfieldElement = this.FromBigInteger(BigInteger.Zero);
			int fieldSize = this.FieldSize;
			for (;;)
			{
				ECFieldElement ecfieldElement2 = this.FromBigInteger(BigInteger.Arbitrary(fieldSize));
				ECFieldElement ecfieldElement3 = ecfieldElement;
				ECFieldElement ecfieldElement4 = beta;
				for (int i = 1; i < fieldSize; i++)
				{
					ECFieldElement ecfieldElement5 = ecfieldElement4.Square();
					ecfieldElement3 = ecfieldElement3.Square().Add(ecfieldElement5.Multiply(ecfieldElement2));
					ecfieldElement4 = ecfieldElement5.Add(beta);
				}
				if (!ecfieldElement4.IsZero)
				{
					break;
				}
				ECFieldElement ecfieldElement6 = ecfieldElement3.Square().Add(ecfieldElement3);
				if (!ecfieldElement6.IsZero)
				{
					return ecfieldElement3;
				}
			}
			return null;
		}

		// Token: 0x060024F7 RID: 9463 RVA: 0x000BCEE8 File Offset: 0x000BBEE8
		internal virtual BigInteger[] GetSi()
		{
			if (this.si == null)
			{
				lock (this)
				{
					if (this.si == null)
					{
						this.si = Tnaf.GetSi(this);
					}
				}
			}
			return this.si;
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x060024F8 RID: 9464 RVA: 0x000BCF44 File Offset: 0x000BBF44
		public virtual bool IsKoblitz
		{
			get
			{
				return this.m_order != null && this.m_cofactor != null && this.m_b.IsOne && (this.m_a.IsZero || this.m_a.IsOne);
			}
		}

		// Token: 0x04001543 RID: 5443
		private BigInteger[] si = null;
	}
}
