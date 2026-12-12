using System;

namespace Org.BouncyCastle.Math.EC.Abc
{
	/// Class holding methods for point multiplication based on the window
	/// τ-adic nonadjacent form (WTNAF). The algorithms are based on the
	/// paper "Improved Algorithms for Arithmetic on Anomalous Binary Curves"
	/// by Jerome A. Solinas. The paper first appeared in the Proceedings of
	/// Crypto 1997.
	// Token: 0x0200000D RID: 13
	internal class Tnaf
	{
		/// Computes the norm of an element <code>λ</code> of
		/// <code><b>Z</b>[τ]</code>.
		/// @param mu The parameter <code>μ</code> of the elliptic curve.
		/// @param lambda The element <code>λ</code> of
		/// <code><b>Z</b>[τ]</code>.
		/// @return The norm of <code>λ</code>.
		// Token: 0x06000051 RID: 81 RVA: 0x00004488 File Offset: 0x00003488
		public static BigInteger Norm(sbyte mu, ZTauElement lambda)
		{
			BigInteger bigInteger = lambda.u.Multiply(lambda.u);
			BigInteger bigInteger2 = lambda.u.Multiply(lambda.v);
			BigInteger bigInteger3 = lambda.v.Multiply(lambda.v).ShiftLeft(1);
			BigInteger bigInteger4;
			if (mu == 1)
			{
				bigInteger4 = bigInteger.Add(bigInteger2).Add(bigInteger3);
			}
			else
			{
				if (mu != -1)
				{
					throw new ArgumentException("mu must be 1 or -1");
				}
				bigInteger4 = bigInteger.Subtract(bigInteger2).Add(bigInteger3);
			}
			return bigInteger4;
		}

		/// Computes the norm of an element <code>λ</code> of
		/// <code><b>R</b>[τ]</code>, where <code>λ = u + vτ</code>
		/// and <code>u</code> and <code>u</code> are real numbers (elements of
		/// <code><b>R</b></code>). 
		/// @param mu The parameter <code>μ</code> of the elliptic curve.
		/// @param u The real part of the element <code>λ</code> of
		/// <code><b>R</b>[τ]</code>.
		/// @param v The <code>τ</code>-adic part of the element
		/// <code>λ</code> of <code><b>R</b>[τ]</code>.
		/// @return The norm of <code>λ</code>.
		// Token: 0x06000052 RID: 82 RVA: 0x00004508 File Offset: 0x00003508
		public static SimpleBigDecimal Norm(sbyte mu, SimpleBigDecimal u, SimpleBigDecimal v)
		{
			SimpleBigDecimal simpleBigDecimal = u.Multiply(u);
			SimpleBigDecimal simpleBigDecimal2 = u.Multiply(v);
			SimpleBigDecimal simpleBigDecimal3 = v.Multiply(v).ShiftLeft(1);
			SimpleBigDecimal simpleBigDecimal4;
			if (mu == 1)
			{
				simpleBigDecimal4 = simpleBigDecimal.Add(simpleBigDecimal2).Add(simpleBigDecimal3);
			}
			else
			{
				if (mu != -1)
				{
					throw new ArgumentException("mu must be 1 or -1");
				}
				simpleBigDecimal4 = simpleBigDecimal.Subtract(simpleBigDecimal2).Add(simpleBigDecimal3);
			}
			return simpleBigDecimal4;
		}

		/// Rounds an element <code>λ</code> of <code><b>R</b>[τ]</code>
		/// to an element of <code><b>Z</b>[τ]</code>, such that their difference
		/// has minimal norm. <code>λ</code> is given as
		/// <code>λ = λ<sub>0</sub> + λ<sub>1</sub>τ</code>.
		/// @param lambda0 The component <code>λ<sub>0</sub></code>.
		/// @param lambda1 The component <code>λ<sub>1</sub></code>.
		/// @param mu The parameter <code>μ</code> of the elliptic curve. Must
		/// equal 1 or -1.
		/// @return The rounded element of <code><b>Z</b>[τ]</code>.
		/// @throws ArgumentException if <code>lambda0</code> and
		/// <code>lambda1</code> do not have same scale.
		// Token: 0x06000053 RID: 83 RVA: 0x00004568 File Offset: 0x00003568
		public static ZTauElement Round(SimpleBigDecimal lambda0, SimpleBigDecimal lambda1, sbyte mu)
		{
			int scale = lambda0.Scale;
			if (lambda1.Scale != scale)
			{
				throw new ArgumentException("lambda0 and lambda1 do not have same scale");
			}
			if (mu != 1 && mu != -1)
			{
				throw new ArgumentException("mu must be 1 or -1");
			}
			BigInteger bigInteger = lambda0.Round();
			BigInteger bigInteger2 = lambda1.Round();
			SimpleBigDecimal simpleBigDecimal = lambda0.Subtract(bigInteger);
			SimpleBigDecimal simpleBigDecimal2 = lambda1.Subtract(bigInteger2);
			SimpleBigDecimal simpleBigDecimal3 = simpleBigDecimal.Add(simpleBigDecimal);
			if (mu == 1)
			{
				simpleBigDecimal3 = simpleBigDecimal3.Add(simpleBigDecimal2);
			}
			else
			{
				simpleBigDecimal3 = simpleBigDecimal3.Subtract(simpleBigDecimal2);
			}
			SimpleBigDecimal simpleBigDecimal4 = simpleBigDecimal2.Add(simpleBigDecimal2).Add(simpleBigDecimal2);
			SimpleBigDecimal simpleBigDecimal5 = simpleBigDecimal4.Add(simpleBigDecimal2);
			SimpleBigDecimal simpleBigDecimal6;
			SimpleBigDecimal simpleBigDecimal7;
			if (mu == 1)
			{
				simpleBigDecimal6 = simpleBigDecimal.Subtract(simpleBigDecimal4);
				simpleBigDecimal7 = simpleBigDecimal.Add(simpleBigDecimal5);
			}
			else
			{
				simpleBigDecimal6 = simpleBigDecimal.Add(simpleBigDecimal4);
				simpleBigDecimal7 = simpleBigDecimal.Subtract(simpleBigDecimal5);
			}
			sbyte b = 0;
			sbyte b2 = 0;
			if (simpleBigDecimal3.CompareTo(BigInteger.One) >= 0)
			{
				if (simpleBigDecimal6.CompareTo(Tnaf.MinusOne) < 0)
				{
					b2 = mu;
				}
				else
				{
					b = 1;
				}
			}
			else if (simpleBigDecimal7.CompareTo(BigInteger.Two) >= 0)
			{
				b2 = mu;
			}
			if (simpleBigDecimal3.CompareTo(Tnaf.MinusOne) < 0)
			{
				if (simpleBigDecimal6.CompareTo(BigInteger.One) >= 0)
				{
					b2 = -mu;
				}
				else
				{
					b = -1;
				}
			}
			else if (simpleBigDecimal7.CompareTo(Tnaf.MinusTwo) < 0)
			{
				b2 = -mu;
			}
			BigInteger bigInteger3 = bigInteger.Add(BigInteger.ValueOf((long)b));
			BigInteger bigInteger4 = bigInteger2.Add(BigInteger.ValueOf((long)b2));
			return new ZTauElement(bigInteger3, bigInteger4);
		}

		/// Approximate division by <code>n</code>. For an integer
		/// <code>k</code>, the value <code>λ = s k / n</code> is
		/// computed to <code>c</code> bits of accuracy.
		/// @param k The parameter <code>k</code>.
		/// @param s The curve parameter <code>s<sub>0</sub></code> or
		/// <code>s<sub>1</sub></code>.
		/// @param vm The Lucas Sequence element <code>V<sub>m</sub></code>.
		/// @param a The parameter <code>a</code> of the elliptic curve.
		/// @param m The bit length of the finite field
		/// <code><b>F</b><sub>m</sub></code>.
		/// @param c The number of bits of accuracy, i.e. the scale of the returned
		/// <code>SimpleBigDecimal</code>.
		/// @return The value <code>λ = s k / n</code> computed to
		/// <code>c</code> bits of accuracy.
		// Token: 0x06000054 RID: 84 RVA: 0x000046DC File Offset: 0x000036DC
		public static SimpleBigDecimal ApproximateDivisionByN(BigInteger k, BigInteger s, BigInteger vm, sbyte a, int m, int c)
		{
			int num = (m + 5) / 2 + c;
			BigInteger bigInteger = k.ShiftRight(m - num - 2 + (int)a);
			BigInteger bigInteger2 = s.Multiply(bigInteger);
			BigInteger bigInteger3 = bigInteger2.ShiftRight(m);
			BigInteger bigInteger4 = vm.Multiply(bigInteger3);
			BigInteger bigInteger5 = bigInteger2.Add(bigInteger4);
			BigInteger bigInteger6 = bigInteger5.ShiftRight(num - c);
			if (bigInteger5.TestBit(num - c - 1))
			{
				bigInteger6 = bigInteger6.Add(BigInteger.One);
			}
			return new SimpleBigDecimal(bigInteger6, c);
		}

		/// Computes the <code>τ</code>-adic NAF (non-adjacent form) of an
		/// element <code>λ</code> of <code><b>Z</b>[τ]</code>.
		/// @param mu The parameter <code>μ</code> of the elliptic curve.
		/// @param lambda The element <code>λ</code> of
		/// <code><b>Z</b>[τ]</code>.
		/// @return The <code>τ</code>-adic NAF of <code>λ</code>.
		// Token: 0x06000055 RID: 85 RVA: 0x0000475C File Offset: 0x0000375C
		public static sbyte[] TauAdicNaf(sbyte mu, ZTauElement lambda)
		{
			if (mu != 1 && mu != -1)
			{
				throw new ArgumentException("mu must be 1 or -1");
			}
			BigInteger bigInteger = Tnaf.Norm(mu, lambda);
			int bitLength = bigInteger.BitLength;
			int num = ((bitLength > 30) ? (bitLength + 4) : 34);
			sbyte[] array = new sbyte[num];
			int num2 = 0;
			int num3 = 0;
			BigInteger bigInteger2 = lambda.u;
			BigInteger bigInteger3 = lambda.v;
			while (!bigInteger2.Equals(BigInteger.Zero) || !bigInteger3.Equals(BigInteger.Zero))
			{
				if (bigInteger2.TestBit(0))
				{
					array[num2] = (sbyte)BigInteger.Two.Subtract(bigInteger2.Subtract(bigInteger3.ShiftLeft(1)).Mod(Tnaf.Four)).IntValue;
					if (array[num2] == 1)
					{
						bigInteger2 = bigInteger2.ClearBit(0);
					}
					else
					{
						bigInteger2 = bigInteger2.Add(BigInteger.One);
					}
					num3 = num2;
				}
				else
				{
					array[num2] = 0;
				}
				BigInteger bigInteger4 = bigInteger2;
				BigInteger bigInteger5 = bigInteger2.ShiftRight(1);
				if (mu == 1)
				{
					bigInteger2 = bigInteger3.Add(bigInteger5);
				}
				else
				{
					bigInteger2 = bigInteger3.Subtract(bigInteger5);
				}
				bigInteger3 = bigInteger4.ShiftRight(1).Negate();
				num2++;
			}
			num3++;
			sbyte[] array2 = new sbyte[num3];
			Array.Copy(array, 0, array2, 0, num3);
			return array2;
		}

		/// Applies the operation <code>τ()</code> to an
		/// <code>F2mPoint</code>. 
		/// @param p The F2mPoint to which <code>τ()</code> is applied.
		/// @return <code>τ(p)</code>
		// Token: 0x06000056 RID: 86 RVA: 0x0000489C File Offset: 0x0000389C
		public static F2mPoint Tau(F2mPoint p)
		{
			if (p.IsInfinity)
			{
				return p;
			}
			ECFieldElement x = p.X;
			ECFieldElement y = p.Y;
			return new F2mPoint(p.Curve, x.Square(), y.Square(), p.IsCompressed);
		}

		/// Returns the parameter <code>μ</code> of the elliptic curve.
		/// @param curve The elliptic curve from which to obtain <code>μ</code>.
		/// The curve must be a Koblitz curve, i.e. <code>a</code> Equals
		/// <code>0</code> or <code>1</code> and <code>b</code> Equals
		/// <code>1</code>. 
		/// @return <code>μ</code> of the elliptic curve.
		/// @throws ArgumentException if the given ECCurve is not a Koblitz
		/// curve.
		// Token: 0x06000057 RID: 87 RVA: 0x000048E0 File Offset: 0x000038E0
		public static sbyte GetMu(F2mCurve curve)
		{
			BigInteger bigInteger = curve.A.ToBigInteger();
			sbyte b;
			if (bigInteger.SignValue == 0)
			{
				b = -1;
			}
			else
			{
				if (!bigInteger.Equals(BigInteger.One))
				{
					throw new ArgumentException("No Koblitz curve (ABC), TNAF multiplication not possible");
				}
				b = 1;
			}
			return b;
		}

		/// Calculates the Lucas Sequence elements <code>U<sub>k-1</sub></code> and
		/// <code>U<sub>k</sub></code> or <code>V<sub>k-1</sub></code> and
		/// <code>V<sub>k</sub></code>.
		/// @param mu The parameter <code>μ</code> of the elliptic curve.
		/// @param k The index of the second element of the Lucas Sequence to be
		/// returned.
		/// @param doV If set to true, computes <code>V<sub>k-1</sub></code> and
		/// <code>V<sub>k</sub></code>, otherwise <code>U<sub>k-1</sub></code> and
		/// <code>U<sub>k</sub></code>.
		/// @return An array with 2 elements, containing <code>U<sub>k-1</sub></code>
		/// and <code>U<sub>k</sub></code> or <code>V<sub>k-1</sub></code>
		/// and <code>V<sub>k</sub></code>.
		// Token: 0x06000058 RID: 88 RVA: 0x00004924 File Offset: 0x00003924
		public static BigInteger[] GetLucas(sbyte mu, int k, bool doV)
		{
			if (mu != 1 && mu != -1)
			{
				throw new ArgumentException("mu must be 1 or -1");
			}
			BigInteger bigInteger;
			BigInteger bigInteger2;
			if (doV)
			{
				bigInteger = BigInteger.Two;
				bigInteger2 = BigInteger.ValueOf((long)mu);
			}
			else
			{
				bigInteger = BigInteger.Zero;
				bigInteger2 = BigInteger.One;
			}
			for (int i = 1; i < k; i++)
			{
				BigInteger bigInteger3;
				if (mu == 1)
				{
					bigInteger3 = bigInteger2;
				}
				else
				{
					bigInteger3 = bigInteger2.Negate();
				}
				BigInteger bigInteger4 = bigInteger3.Subtract(bigInteger.ShiftLeft(1));
				bigInteger = bigInteger2;
				bigInteger2 = bigInteger4;
			}
			return new BigInteger[] { bigInteger, bigInteger2 };
		}

		/// Computes the auxiliary value <code>t<sub>w</sub></code>. If the width is
		/// 4, then for <code>mu = 1</code>, <code>t<sub>w</sub> = 6</code> and for
		/// <code>mu = -1</code>, <code>t<sub>w</sub> = 10</code> 
		/// @param mu The parameter <code>μ</code> of the elliptic curve.
		/// @param w The window width of the WTNAF.
		/// @return the auxiliary value <code>t<sub>w</sub></code>
		// Token: 0x06000059 RID: 89 RVA: 0x000049B0 File Offset: 0x000039B0
		public static BigInteger GetTw(sbyte mu, int w)
		{
			if (w != 4)
			{
				BigInteger[] lucas = Tnaf.GetLucas(mu, w, false);
				BigInteger bigInteger = BigInteger.Zero.SetBit(w);
				BigInteger bigInteger2 = lucas[1].ModInverse(bigInteger);
				return BigInteger.Two.Multiply(lucas[0]).Multiply(bigInteger2).Mod(bigInteger);
			}
			if (mu == 1)
			{
				return BigInteger.ValueOf(6L);
			}
			return BigInteger.ValueOf(10L);
		}

		/// Computes the auxiliary values <code>s<sub>0</sub></code> and
		/// <code>s<sub>1</sub></code> used for partial modular reduction. 
		/// @param curve The elliptic curve for which to compute
		/// <code>s<sub>0</sub></code> and <code>s<sub>1</sub></code>.
		/// @throws ArgumentException if <code>curve</code> is not a
		/// Koblitz curve (Anomalous Binary Curve, ABC).
		// Token: 0x0600005A RID: 90 RVA: 0x00004A10 File Offset: 0x00003A10
		public static BigInteger[] GetSi(F2mCurve curve)
		{
			if (!curve.IsKoblitz)
			{
				throw new ArgumentException("si is defined for Koblitz curves only");
			}
			int m = curve.M;
			int intValue = curve.A.ToBigInteger().IntValue;
			sbyte mu = curve.GetMu();
			int intValue2 = curve.H.IntValue;
			int num = m + 3 - intValue;
			BigInteger[] lucas = Tnaf.GetLucas(mu, num, false);
			BigInteger bigInteger;
			BigInteger bigInteger2;
			if (mu == 1)
			{
				bigInteger = BigInteger.One.Subtract(lucas[1]);
				bigInteger2 = BigInteger.One.Subtract(lucas[0]);
			}
			else
			{
				if (mu != -1)
				{
					throw new ArgumentException("mu must be 1 or -1");
				}
				bigInteger = BigInteger.One.Add(lucas[1]);
				bigInteger2 = BigInteger.One.Add(lucas[0]);
			}
			BigInteger[] array = new BigInteger[2];
			if (intValue2 == 2)
			{
				array[0] = bigInteger.ShiftRight(1);
				array[1] = bigInteger2.ShiftRight(1).Negate();
			}
			else
			{
				if (intValue2 != 4)
				{
					throw new ArgumentException("h (Cofactor) must be 2 or 4");
				}
				array[0] = bigInteger.ShiftRight(2);
				array[1] = bigInteger2.ShiftRight(2).Negate();
			}
			return array;
		}

		/// Partial modular reduction modulo
		/// <code>(τ<sup>m</sup> - 1)/(τ - 1)</code>.
		/// @param k The integer to be reduced.
		/// @param m The bitlength of the underlying finite field.
		/// @param a The parameter <code>a</code> of the elliptic curve.
		/// @param s The auxiliary values <code>s<sub>0</sub></code> and
		/// <code>s<sub>1</sub></code>.
		/// @param mu The parameter μ of the elliptic curve.
		/// @param c The precision (number of bits of accuracy) of the partial
		/// modular reduction.
		/// @return <code>ρ := k partmod (τ<sup>m</sup> - 1)/(τ - 1)</code>
		// Token: 0x0600005B RID: 91 RVA: 0x00004B20 File Offset: 0x00003B20
		public static ZTauElement PartModReduction(BigInteger k, int m, sbyte a, BigInteger[] s, sbyte mu, sbyte c)
		{
			BigInteger bigInteger;
			if (mu == 1)
			{
				bigInteger = s[0].Add(s[1]);
			}
			else
			{
				bigInteger = s[0].Subtract(s[1]);
			}
			BigInteger[] lucas = Tnaf.GetLucas(mu, m, true);
			BigInteger bigInteger2 = lucas[1];
			SimpleBigDecimal simpleBigDecimal = Tnaf.ApproximateDivisionByN(k, s[0], bigInteger2, a, m, (int)c);
			SimpleBigDecimal simpleBigDecimal2 = Tnaf.ApproximateDivisionByN(k, s[1], bigInteger2, a, m, (int)c);
			ZTauElement ztauElement = Tnaf.Round(simpleBigDecimal, simpleBigDecimal2, mu);
			BigInteger bigInteger3 = k.Subtract(bigInteger.Multiply(ztauElement.u)).Subtract(BigInteger.ValueOf(2L).Multiply(s[1]).Multiply(ztauElement.v));
			BigInteger bigInteger4 = s[1].Multiply(ztauElement.u).Subtract(s[0].Multiply(ztauElement.v));
			return new ZTauElement(bigInteger3, bigInteger4);
		}

		/// Multiplies a {@link org.bouncycastle.math.ec.F2mPoint F2mPoint}
		/// by a <code>BigInteger</code> using the reduced <code>τ</code>-adic
		/// NAF (RTNAF) method.
		/// @param p The F2mPoint to Multiply.
		/// @param k The <code>BigInteger</code> by which to Multiply <code>p</code>.
		/// @return <code>k * p</code>
		// Token: 0x0600005C RID: 92 RVA: 0x00004BE8 File Offset: 0x00003BE8
		public static F2mPoint MultiplyRTnaf(F2mPoint p, BigInteger k)
		{
			F2mCurve f2mCurve = (F2mCurve)p.Curve;
			int m = f2mCurve.M;
			sbyte b = (sbyte)f2mCurve.A.ToBigInteger().IntValue;
			sbyte mu = f2mCurve.GetMu();
			BigInteger[] si = f2mCurve.GetSi();
			ZTauElement ztauElement = Tnaf.PartModReduction(k, m, b, si, mu, 10);
			return Tnaf.MultiplyTnaf(p, ztauElement);
		}

		/// Multiplies a {@link org.bouncycastle.math.ec.F2mPoint F2mPoint}
		/// by an element <code>λ</code> of <code><b>Z</b>[τ]</code>
		/// using the <code>τ</code>-adic NAF (TNAF) method.
		/// @param p The F2mPoint to Multiply.
		/// @param lambda The element <code>λ</code> of
		/// <code><b>Z</b>[τ]</code>.
		/// @return <code>λ * p</code>
		// Token: 0x0600005D RID: 93 RVA: 0x00004C40 File Offset: 0x00003C40
		public static F2mPoint MultiplyTnaf(F2mPoint p, ZTauElement lambda)
		{
			F2mCurve f2mCurve = (F2mCurve)p.Curve;
			sbyte mu = f2mCurve.GetMu();
			sbyte[] array = Tnaf.TauAdicNaf(mu, lambda);
			return Tnaf.MultiplyFromTnaf(p, array);
		}

		/// Multiplies a {@link org.bouncycastle.math.ec.F2mPoint F2mPoint}
		/// by an element <code>λ</code> of <code><b>Z</b>[τ]</code>
		/// using the <code>τ</code>-adic NAF (TNAF) method, given the TNAF
		/// of <code>λ</code>.
		/// @param p The F2mPoint to Multiply.
		/// @param u The the TNAF of <code>λ</code>..
		/// @return <code>λ * p</code>
		// Token: 0x0600005E RID: 94 RVA: 0x00004C74 File Offset: 0x00003C74
		public static F2mPoint MultiplyFromTnaf(F2mPoint p, sbyte[] u)
		{
			F2mCurve f2mCurve = (F2mCurve)p.Curve;
			F2mPoint f2mPoint = (F2mPoint)f2mCurve.Infinity;
			for (int i = u.Length - 1; i >= 0; i--)
			{
				f2mPoint = Tnaf.Tau(f2mPoint);
				if (u[i] == 1)
				{
					f2mPoint = f2mPoint.AddSimple(p);
				}
				else if (u[i] == -1)
				{
					f2mPoint = f2mPoint.SubtractSimple(p);
				}
			}
			return f2mPoint;
		}

		/// Computes the <code>[τ]</code>-adic window NAF of an element
		/// <code>λ</code> of <code><b>Z</b>[τ]</code>.
		/// @param mu The parameter μ of the elliptic curve.
		/// @param lambda The element <code>λ</code> of
		/// <code><b>Z</b>[τ]</code> of which to compute the
		/// <code>[τ]</code>-adic NAF.
		/// @param width The window width of the resulting WNAF.
		/// @param pow2w 2<sup>width</sup>.
		/// @param tw The auxiliary value <code>t<sub>w</sub></code>.
		/// @param alpha The <code>α<sub>u</sub></code>'s for the window width.
		/// @return The <code>[τ]</code>-adic window NAF of
		/// <code>λ</code>.
		// Token: 0x0600005F RID: 95 RVA: 0x00004CD0 File Offset: 0x00003CD0
		public static sbyte[] TauAdicWNaf(sbyte mu, ZTauElement lambda, sbyte width, BigInteger pow2w, BigInteger tw, ZTauElement[] alpha)
		{
			if (mu != 1 && mu != -1)
			{
				throw new ArgumentException("mu must be 1 or -1");
			}
			BigInteger bigInteger = Tnaf.Norm(mu, lambda);
			int bitLength = bigInteger.BitLength;
			int num = ((bitLength > 30) ? (bitLength + 4 + (int)width) : ((int)(34 + width)));
			sbyte[] array = new sbyte[num];
			BigInteger bigInteger2 = pow2w.ShiftRight(1);
			BigInteger bigInteger3 = lambda.u;
			BigInteger bigInteger4 = lambda.v;
			int num2 = 0;
			while (!bigInteger3.Equals(BigInteger.Zero) || !bigInteger4.Equals(BigInteger.Zero))
			{
				if (bigInteger3.TestBit(0))
				{
					BigInteger bigInteger5 = bigInteger3.Add(bigInteger4.Multiply(tw)).Mod(pow2w);
					sbyte b;
					if (bigInteger5.CompareTo(bigInteger2) >= 0)
					{
						b = (sbyte)bigInteger5.Subtract(pow2w).IntValue;
					}
					else
					{
						b = (sbyte)bigInteger5.IntValue;
					}
					array[num2] = b;
					bool flag = true;
					if (b < 0)
					{
						flag = false;
						b = -b;
					}
					if (flag)
					{
						bigInteger3 = bigInteger3.Subtract(alpha[(int)b].u);
						bigInteger4 = bigInteger4.Subtract(alpha[(int)b].v);
					}
					else
					{
						bigInteger3 = bigInteger3.Add(alpha[(int)b].u);
						bigInteger4 = bigInteger4.Add(alpha[(int)b].v);
					}
				}
				else
				{
					array[num2] = 0;
				}
				BigInteger bigInteger6 = bigInteger3;
				if (mu == 1)
				{
					bigInteger3 = bigInteger4.Add(bigInteger3.ShiftRight(1));
				}
				else
				{
					bigInteger3 = bigInteger4.Subtract(bigInteger3.ShiftRight(1));
				}
				bigInteger4 = bigInteger6.ShiftRight(1).Negate();
				num2++;
			}
			return array;
		}

		/// Does the precomputation for WTNAF multiplication.
		/// @param p The <code>ECPoint</code> for which to do the precomputation.
		/// @param a The parameter <code>a</code> of the elliptic curve.
		/// @return The precomputation array for <code>p</code>. 
		// Token: 0x06000060 RID: 96 RVA: 0x00004E5C File Offset: 0x00003E5C
		public static F2mPoint[] GetPreComp(F2mPoint p, sbyte a)
		{
			F2mPoint[] array = new F2mPoint[16];
			array[1] = p;
			sbyte[][] array2;
			if (a == 0)
			{
				array2 = Tnaf.Alpha0Tnaf;
			}
			else
			{
				array2 = Tnaf.Alpha1Tnaf;
			}
			int num = array2.Length;
			for (int i = 3; i < num; i += 2)
			{
				array[i] = Tnaf.MultiplyFromTnaf(p, array2[i]);
			}
			return array;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00004EA4 File Offset: 0x00003EA4
		// Note: this type is marked as 'beforefieldinit'.
		static Tnaf()
		{
			ZTauElement[] array = new ZTauElement[9];
			array[1] = new ZTauElement(BigInteger.One, BigInteger.Zero);
			array[3] = new ZTauElement(Tnaf.MinusThree, Tnaf.MinusOne);
			array[5] = new ZTauElement(Tnaf.MinusOne, Tnaf.MinusOne);
			array[7] = new ZTauElement(BigInteger.One, Tnaf.MinusOne);
			Tnaf.Alpha0 = array;
			Tnaf.Alpha0Tnaf = new sbyte[][]
			{
				default(sbyte[]),
				new sbyte[] { 1 },
				default(sbyte[]),
				new sbyte[] { -1, 0, 1 },
				default(sbyte[]),
				new sbyte[] { 1, 0, 1 },
				default(sbyte[]),
				new sbyte[] { -1, 0, 0, 1 }
			};
			ZTauElement[] array2 = new ZTauElement[9];
			array2[1] = new ZTauElement(BigInteger.One, BigInteger.Zero);
			array2[3] = new ZTauElement(Tnaf.MinusThree, BigInteger.One);
			array2[5] = new ZTauElement(Tnaf.MinusOne, BigInteger.One);
			array2[7] = new ZTauElement(BigInteger.One, BigInteger.One);
			Tnaf.Alpha1 = array2;
			Tnaf.Alpha1Tnaf = new sbyte[][]
			{
				default(sbyte[]),
				new sbyte[] { 1 },
				default(sbyte[]),
				new sbyte[] { -1, 0, 1 },
				default(sbyte[]),
				new sbyte[] { 1, 0, 1 },
				default(sbyte[]),
				new sbyte[] { -1, 0, 0, -1 }
			};
		}

		/// The window width of WTNAF. The standard value of 4 is slightly less
		/// than optimal for running time, but keeps space requirements for
		/// precomputation low. For typical curves, a value of 5 or 6 results in
		/// a better running time. When changing this value, the
		/// <code>α<sub>u</sub></code>'s must be computed differently, see
		/// e.g. "Guide to Elliptic Curve Cryptography", Darrel Hankerson,
		/// Alfred Menezes, Scott Vanstone, Springer-Verlag New York Inc., 2004,
		/// p. 121-122
		// Token: 0x04000019 RID: 25
		public const sbyte Width = 4;

		/// 2<sup>4</sup>
		// Token: 0x0400001A RID: 26
		public const sbyte Pow2Width = 16;

		// Token: 0x0400001B RID: 27
		private static readonly BigInteger MinusOne = BigInteger.One.Negate();

		// Token: 0x0400001C RID: 28
		private static readonly BigInteger MinusTwo = BigInteger.Two.Negate();

		// Token: 0x0400001D RID: 29
		private static readonly BigInteger MinusThree = BigInteger.Three.Negate();

		// Token: 0x0400001E RID: 30
		private static readonly BigInteger Four = BigInteger.ValueOf(4L);

		/// The <code>α<sub>u</sub></code>'s for <code>a=0</code> as an array
		/// of <code>ZTauElement</code>s.
		// Token: 0x0400001F RID: 31
		public static readonly ZTauElement[] Alpha0;

		/// The <code>α<sub>u</sub></code>'s for <code>a=0</code> as an array
		/// of TNAFs.
		// Token: 0x04000020 RID: 32
		public static readonly sbyte[][] Alpha0Tnaf;

		/// The <code>α<sub>u</sub></code>'s for <code>a=1</code> as an array
		/// of <code>ZTauElement</code>s.
		// Token: 0x04000021 RID: 33
		public static readonly ZTauElement[] Alpha1;

		/// The <code>α<sub>u</sub></code>'s for <code>a=1</code> as an array
		/// of TNAFs.
		// Token: 0x04000022 RID: 34
		public static readonly sbyte[][] Alpha1Tnaf;
	}
}
