using System;

namespace Org.BouncyCastle.Math.EC.Abc
{
	// Token: 0x020004BF RID: 1215
	internal class Tnaf
	{
		// Token: 0x0600213C RID: 8508 RVA: 0x000ACA90 File Offset: 0x000ABA90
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

		// Token: 0x0600213D RID: 8509 RVA: 0x000ACB10 File Offset: 0x000ABB10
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

		// Token: 0x0600213E RID: 8510 RVA: 0x000ACB70 File Offset: 0x000ABB70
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

		// Token: 0x0600213F RID: 8511 RVA: 0x000ACCE4 File Offset: 0x000ABCE4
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

		// Token: 0x06002140 RID: 8512 RVA: 0x000ACD64 File Offset: 0x000ABD64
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

		// Token: 0x06002141 RID: 8513 RVA: 0x000ACEA4 File Offset: 0x000ABEA4
		public static AbstractF2mPoint Tau(AbstractF2mPoint p)
		{
			return p.Tau();
		}

		// Token: 0x06002142 RID: 8514 RVA: 0x000ACEB8 File Offset: 0x000ABEB8
		public static sbyte GetMu(AbstractF2mCurve curve)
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

		// Token: 0x06002143 RID: 8515 RVA: 0x000ACEFC File Offset: 0x000ABEFC
		public static sbyte GetMu(ECFieldElement curveA)
		{
			return curveA.IsZero ? -1 : 1;
		}

		// Token: 0x06002144 RID: 8516 RVA: 0x000ACF18 File Offset: 0x000ABF18
		public static sbyte GetMu(int curveA)
		{
			return (curveA == 0) ? -1 : 1;
		}

		// Token: 0x06002145 RID: 8517 RVA: 0x000ACF30 File Offset: 0x000ABF30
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

		// Token: 0x06002146 RID: 8518 RVA: 0x000ACFBC File Offset: 0x000ABFBC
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

		// Token: 0x06002147 RID: 8519 RVA: 0x000AD01C File Offset: 0x000AC01C
		public static BigInteger[] GetSi(AbstractF2mCurve curve)
		{
			if (!curve.IsKoblitz)
			{
				throw new ArgumentException("si is defined for Koblitz curves only");
			}
			int fieldSize = curve.FieldSize;
			int intValue = curve.A.ToBigInteger().IntValue;
			sbyte mu = Tnaf.GetMu(intValue);
			int shiftsForCofactor = Tnaf.GetShiftsForCofactor(curve.Cofactor);
			int num = fieldSize + 3 - intValue;
			BigInteger[] lucas = Tnaf.GetLucas(mu, num, false);
			if (mu == 1)
			{
				lucas[0] = lucas[0].Negate();
				lucas[1] = lucas[1].Negate();
			}
			BigInteger bigInteger = BigInteger.One.Add(lucas[1]).ShiftRight(shiftsForCofactor);
			BigInteger bigInteger2 = BigInteger.One.Add(lucas[0]).ShiftRight(shiftsForCofactor).Negate();
			return new BigInteger[] { bigInteger, bigInteger2 };
		}

		// Token: 0x06002148 RID: 8520 RVA: 0x000AD0E0 File Offset: 0x000AC0E0
		public static BigInteger[] GetSi(int fieldSize, int curveA, BigInteger cofactor)
		{
			sbyte mu = Tnaf.GetMu(curveA);
			int shiftsForCofactor = Tnaf.GetShiftsForCofactor(cofactor);
			int num = fieldSize + 3 - curveA;
			BigInteger[] lucas = Tnaf.GetLucas(mu, num, false);
			if (mu == 1)
			{
				lucas[0] = lucas[0].Negate();
				lucas[1] = lucas[1].Negate();
			}
			BigInteger bigInteger = BigInteger.One.Add(lucas[1]).ShiftRight(shiftsForCofactor);
			BigInteger bigInteger2 = BigInteger.One.Add(lucas[0]).ShiftRight(shiftsForCofactor).Negate();
			return new BigInteger[] { bigInteger, bigInteger2 };
		}

		// Token: 0x06002149 RID: 8521 RVA: 0x000AD16C File Offset: 0x000AC16C
		protected static int GetShiftsForCofactor(BigInteger h)
		{
			if (h != null && h.BitLength < 4)
			{
				int intValue = h.IntValue;
				if (intValue == 2)
				{
					return 1;
				}
				if (intValue == 4)
				{
					return 2;
				}
			}
			throw new ArgumentException("h (Cofactor) must be 2 or 4");
		}

		// Token: 0x0600214A RID: 8522 RVA: 0x000AD1A4 File Offset: 0x000AC1A4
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

		// Token: 0x0600214B RID: 8523 RVA: 0x000AD26C File Offset: 0x000AC26C
		public static AbstractF2mPoint MultiplyRTnaf(AbstractF2mPoint p, BigInteger k)
		{
			AbstractF2mCurve abstractF2mCurve = (AbstractF2mCurve)p.Curve;
			int fieldSize = abstractF2mCurve.FieldSize;
			int intValue = abstractF2mCurve.A.ToBigInteger().IntValue;
			sbyte mu = Tnaf.GetMu(intValue);
			BigInteger[] si = abstractF2mCurve.GetSi();
			ZTauElement ztauElement = Tnaf.PartModReduction(k, fieldSize, (sbyte)intValue, si, mu, 10);
			return Tnaf.MultiplyTnaf(p, ztauElement);
		}

		// Token: 0x0600214C RID: 8524 RVA: 0x000AD2C4 File Offset: 0x000AC2C4
		public static AbstractF2mPoint MultiplyTnaf(AbstractF2mPoint p, ZTauElement lambda)
		{
			AbstractF2mCurve abstractF2mCurve = (AbstractF2mCurve)p.Curve;
			sbyte mu = Tnaf.GetMu(abstractF2mCurve.A);
			sbyte[] array = Tnaf.TauAdicNaf(mu, lambda);
			return Tnaf.MultiplyFromTnaf(p, array);
		}

		// Token: 0x0600214D RID: 8525 RVA: 0x000AD2FC File Offset: 0x000AC2FC
		public static AbstractF2mPoint MultiplyFromTnaf(AbstractF2mPoint p, sbyte[] u)
		{
			ECCurve curve = p.Curve;
			AbstractF2mPoint abstractF2mPoint = (AbstractF2mPoint)curve.Infinity;
			AbstractF2mPoint abstractF2mPoint2 = (AbstractF2mPoint)p.Negate();
			int num = 0;
			for (int i = u.Length - 1; i >= 0; i--)
			{
				num++;
				sbyte b = u[i];
				if (b != 0)
				{
					abstractF2mPoint = abstractF2mPoint.TauPow(num);
					num = 0;
					ECPoint ecpoint = ((b > 0) ? p : abstractF2mPoint2);
					abstractF2mPoint = (AbstractF2mPoint)abstractF2mPoint.Add(ecpoint);
				}
			}
			if (num > 0)
			{
				abstractF2mPoint = abstractF2mPoint.TauPow(num);
			}
			return abstractF2mPoint;
		}

		// Token: 0x0600214E RID: 8526 RVA: 0x000AD37C File Offset: 0x000AC37C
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

		// Token: 0x0600214F RID: 8527 RVA: 0x000AD508 File Offset: 0x000AC508
		public static AbstractF2mPoint[] GetPreComp(AbstractF2mPoint p, sbyte a)
		{
			sbyte[][] array = ((a == 0) ? Tnaf.Alpha0Tnaf : Tnaf.Alpha1Tnaf);
			AbstractF2mPoint[] array2 = new AbstractF2mPoint[(uint)(array.Length + 1) >> 1];
			array2[0] = p;
			uint num = (uint)array.Length;
			for (uint num2 = 3U; num2 < num; num2 += 2U)
			{
				array2[(int)((UIntPtr)(num2 >> 1))] = Tnaf.MultiplyFromTnaf(p, array[(int)((UIntPtr)num2)]);
			}
			p.Curve.NormalizeAll(array2);
			return array2;
		}

		// Token: 0x06002150 RID: 8528 RVA: 0x000AD564 File Offset: 0x000AC564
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
			array = new ZTauElement[9];
			array[1] = new ZTauElement(BigInteger.One, BigInteger.Zero);
			array[3] = new ZTauElement(Tnaf.MinusThree, BigInteger.One);
			array[5] = new ZTauElement(Tnaf.MinusOne, BigInteger.One);
			array[7] = new ZTauElement(BigInteger.One, BigInteger.One);
			Tnaf.Alpha1 = array;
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

		// Token: 0x0400149C RID: 5276
		public const sbyte Width = 4;

		// Token: 0x0400149D RID: 5277
		public const sbyte Pow2Width = 16;

		// Token: 0x0400149E RID: 5278
		private static readonly BigInteger MinusOne = BigInteger.One.Negate();

		// Token: 0x0400149F RID: 5279
		private static readonly BigInteger MinusTwo = BigInteger.Two.Negate();

		// Token: 0x040014A0 RID: 5280
		private static readonly BigInteger MinusThree = BigInteger.Three.Negate();

		// Token: 0x040014A1 RID: 5281
		private static readonly BigInteger Four = BigInteger.ValueOf(4L);

		// Token: 0x040014A2 RID: 5282
		public static readonly ZTauElement[] Alpha0;

		// Token: 0x040014A3 RID: 5283
		public static readonly sbyte[][] Alpha0Tnaf;

		// Token: 0x040014A4 RID: 5284
		public static readonly ZTauElement[] Alpha1;

		// Token: 0x040014A5 RID: 5285
		public static readonly sbyte[][] Alpha1Tnaf;
	}
}
