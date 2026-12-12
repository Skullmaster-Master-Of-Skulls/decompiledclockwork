using System;
using Org.BouncyCastle.Math.EC.Endo;
using Org.BouncyCastle.Math.EC.Multiplier;
using Org.BouncyCastle.Math.Field;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x0200054A RID: 1354
	public class ECAlgorithms
	{
		// Token: 0x060028B2 RID: 10418 RVA: 0x000CE6CC File Offset: 0x000CD6CC
		public static bool IsF2mCurve(ECCurve c)
		{
			return ECAlgorithms.IsF2mField(c.Field);
		}

		// Token: 0x060028B3 RID: 10419 RVA: 0x000CE6E4 File Offset: 0x000CD6E4
		public static bool IsF2mField(IFiniteField field)
		{
			return field.Dimension > 1 && field.Characteristic.Equals(BigInteger.Two) && field is IPolynomialExtensionField;
		}

		// Token: 0x060028B4 RID: 10420 RVA: 0x000CE718 File Offset: 0x000CD718
		public static bool IsFpCurve(ECCurve c)
		{
			return ECAlgorithms.IsFpField(c.Field);
		}

		// Token: 0x060028B5 RID: 10421 RVA: 0x000CE730 File Offset: 0x000CD730
		public static bool IsFpField(IFiniteField field)
		{
			return field.Dimension == 1;
		}

		// Token: 0x060028B6 RID: 10422 RVA: 0x000CE748 File Offset: 0x000CD748
		public static ECPoint SumOfMultiplies(ECPoint[] ps, BigInteger[] ks)
		{
			if (ps == null || ks == null || ps.Length != ks.Length || ps.Length < 1)
			{
				throw new ArgumentException("point and scalar arrays should be non-null, and of equal, non-zero, length");
			}
			int num = ps.Length;
			switch (num)
			{
			case 1:
				return ps[0].Multiply(ks[0]);
			case 2:
				return ECAlgorithms.SumOfTwoMultiplies(ps[0], ks[0], ps[1], ks[1]);
			default:
			{
				ECPoint ecpoint = ps[0];
				ECCurve curve = ecpoint.Curve;
				ECPoint[] array = new ECPoint[num];
				array[0] = ecpoint;
				for (int i = 1; i < num; i++)
				{
					array[i] = ECAlgorithms.ImportPoint(curve, ps[i]);
				}
				GlvEndomorphism glvEndomorphism = curve.GetEndomorphism() as GlvEndomorphism;
				if (glvEndomorphism != null)
				{
					return ECAlgorithms.ValidatePoint(ECAlgorithms.ImplSumOfMultipliesGlv(array, ks, glvEndomorphism));
				}
				return ECAlgorithms.ValidatePoint(ECAlgorithms.ImplSumOfMultiplies(array, ks));
			}
			}
		}

		// Token: 0x060028B7 RID: 10423 RVA: 0x000CE80C File Offset: 0x000CD80C
		public static ECPoint SumOfTwoMultiplies(ECPoint P, BigInteger a, ECPoint Q, BigInteger b)
		{
			ECCurve curve = P.Curve;
			Q = ECAlgorithms.ImportPoint(curve, Q);
			AbstractF2mCurve abstractF2mCurve = curve as AbstractF2mCurve;
			if (abstractF2mCurve != null && abstractF2mCurve.IsKoblitz)
			{
				return ECAlgorithms.ValidatePoint(P.Multiply(a).Add(Q.Multiply(b)));
			}
			GlvEndomorphism glvEndomorphism = curve.GetEndomorphism() as GlvEndomorphism;
			if (glvEndomorphism != null)
			{
				return ECAlgorithms.ValidatePoint(ECAlgorithms.ImplSumOfMultipliesGlv(new ECPoint[] { P, Q }, new BigInteger[] { a, b }, glvEndomorphism));
			}
			return ECAlgorithms.ValidatePoint(ECAlgorithms.ImplShamirsTrickWNaf(P, a, Q, b));
		}

		// Token: 0x060028B8 RID: 10424 RVA: 0x000CE8A4 File Offset: 0x000CD8A4
		public static ECPoint ShamirsTrick(ECPoint P, BigInteger k, ECPoint Q, BigInteger l)
		{
			ECCurve curve = P.Curve;
			Q = ECAlgorithms.ImportPoint(curve, Q);
			return ECAlgorithms.ValidatePoint(ECAlgorithms.ImplShamirsTrickJsf(P, k, Q, l));
		}

		// Token: 0x060028B9 RID: 10425 RVA: 0x000CE8D0 File Offset: 0x000CD8D0
		public static ECPoint ImportPoint(ECCurve c, ECPoint p)
		{
			ECCurve curve = p.Curve;
			if (!c.Equals(curve))
			{
				throw new ArgumentException("Point must be on the same curve");
			}
			return c.ImportPoint(p);
		}

		// Token: 0x060028BA RID: 10426 RVA: 0x000CE900 File Offset: 0x000CD900
		public static void MontgomeryTrick(ECFieldElement[] zs, int off, int len)
		{
			ECAlgorithms.MontgomeryTrick(zs, off, len, null);
		}

		// Token: 0x060028BB RID: 10427 RVA: 0x000CE918 File Offset: 0x000CD918
		public static void MontgomeryTrick(ECFieldElement[] zs, int off, int len, ECFieldElement scale)
		{
			ECFieldElement[] array = new ECFieldElement[len];
			array[0] = zs[off];
			int i = 0;
			while (++i < len)
			{
				array[i] = array[i - 1].Multiply(zs[off + i]);
			}
			i--;
			if (scale != null)
			{
				array[i] = array[i].Multiply(scale);
			}
			ECFieldElement ecfieldElement = array[i].Invert();
			while (i > 0)
			{
				int num = off + i--;
				ECFieldElement ecfieldElement2 = zs[num];
				zs[num] = array[i].Multiply(ecfieldElement);
				ecfieldElement = ecfieldElement.Multiply(ecfieldElement2);
			}
			zs[off] = ecfieldElement;
		}

		// Token: 0x060028BC RID: 10428 RVA: 0x000CE998 File Offset: 0x000CD998
		public static ECPoint ReferenceMultiply(ECPoint p, BigInteger k)
		{
			BigInteger bigInteger = k.Abs();
			ECPoint ecpoint = p.Curve.Infinity;
			int bitLength = bigInteger.BitLength;
			if (bitLength > 0)
			{
				if (bigInteger.TestBit(0))
				{
					ecpoint = p;
				}
				for (int i = 1; i < bitLength; i++)
				{
					p = p.Twice();
					if (bigInteger.TestBit(i))
					{
						ecpoint = ecpoint.Add(p);
					}
				}
			}
			if (k.SignValue >= 0)
			{
				return ecpoint;
			}
			return ecpoint.Negate();
		}

		// Token: 0x060028BD RID: 10429 RVA: 0x000CEA04 File Offset: 0x000CDA04
		public static ECPoint ValidatePoint(ECPoint p)
		{
			if (!p.IsValid())
			{
				throw new ArgumentException("Invalid point", "p");
			}
			return p;
		}

		// Token: 0x060028BE RID: 10430 RVA: 0x000CEA2C File Offset: 0x000CDA2C
		internal static ECPoint ImplShamirsTrickJsf(ECPoint P, BigInteger k, ECPoint Q, BigInteger l)
		{
			ECCurve curve = P.Curve;
			ECPoint infinity = curve.Infinity;
			ECPoint ecpoint = P.Add(Q);
			ECPoint ecpoint2 = P.Subtract(Q);
			ECPoint[] array = new ECPoint[] { Q, ecpoint2, P, ecpoint };
			curve.NormalizeAll(array);
			ECPoint[] array2 = new ECPoint[]
			{
				array[3].Negate(),
				array[2].Negate(),
				array[1].Negate(),
				array[0].Negate(),
				infinity,
				array[0],
				array[1],
				array[2],
				array[3]
			};
			byte[] array3 = WNafUtilities.GenerateJsf(k, l);
			ECPoint ecpoint3 = infinity;
			int num = array3.Length;
			while (--num >= 0)
			{
				int num2 = (int)array3[num];
				int num3 = num2 << 24 >> 28;
				int num4 = num2 << 28 >> 28;
				int num5 = 4 + num3 * 3 + num4;
				ecpoint3 = ecpoint3.TwicePlus(array2[num5]);
			}
			return ecpoint3;
		}

		// Token: 0x060028BF RID: 10431 RVA: 0x000CEB3C File Offset: 0x000CDB3C
		internal static ECPoint ImplShamirsTrickWNaf(ECPoint P, BigInteger k, ECPoint Q, BigInteger l)
		{
			bool flag = k.SignValue < 0;
			bool flag2 = l.SignValue < 0;
			k = k.Abs();
			l = l.Abs();
			int num = Math.Max(2, Math.Min(16, WNafUtilities.GetWindowSize(k.BitLength)));
			int num2 = Math.Max(2, Math.Min(16, WNafUtilities.GetWindowSize(l.BitLength)));
			WNafPreCompInfo wnafPreCompInfo = WNafUtilities.Precompute(P, num, true);
			WNafPreCompInfo wnafPreCompInfo2 = WNafUtilities.Precompute(Q, num2, true);
			ECPoint[] array = (flag ? wnafPreCompInfo.PreCompNeg : wnafPreCompInfo.PreComp);
			ECPoint[] array2 = (flag2 ? wnafPreCompInfo2.PreCompNeg : wnafPreCompInfo2.PreComp);
			ECPoint[] array3 = (flag ? wnafPreCompInfo.PreComp : wnafPreCompInfo.PreCompNeg);
			ECPoint[] array4 = (flag2 ? wnafPreCompInfo2.PreComp : wnafPreCompInfo2.PreCompNeg);
			byte[] array5 = WNafUtilities.GenerateWindowNaf(num, k);
			byte[] array6 = WNafUtilities.GenerateWindowNaf(num2, l);
			return ECAlgorithms.ImplShamirsTrickWNaf(array, array3, array5, array2, array4, array6);
		}

		// Token: 0x060028C0 RID: 10432 RVA: 0x000CEC2C File Offset: 0x000CDC2C
		internal static ECPoint ImplShamirsTrickWNaf(ECPoint P, BigInteger k, ECPointMap pointMapQ, BigInteger l)
		{
			bool flag = k.SignValue < 0;
			bool flag2 = l.SignValue < 0;
			k = k.Abs();
			l = l.Abs();
			int num = Math.Max(2, Math.Min(16, WNafUtilities.GetWindowSize(Math.Max(k.BitLength, l.BitLength))));
			ECPoint ecpoint = WNafUtilities.MapPointWithPrecomp(P, num, true, pointMapQ);
			WNafPreCompInfo wnafPreCompInfo = WNafUtilities.GetWNafPreCompInfo(P);
			WNafPreCompInfo wnafPreCompInfo2 = WNafUtilities.GetWNafPreCompInfo(ecpoint);
			ECPoint[] array = (flag ? wnafPreCompInfo.PreCompNeg : wnafPreCompInfo.PreComp);
			ECPoint[] array2 = (flag2 ? wnafPreCompInfo2.PreCompNeg : wnafPreCompInfo2.PreComp);
			ECPoint[] array3 = (flag ? wnafPreCompInfo.PreComp : wnafPreCompInfo.PreCompNeg);
			ECPoint[] array4 = (flag2 ? wnafPreCompInfo2.PreComp : wnafPreCompInfo2.PreCompNeg);
			byte[] array5 = WNafUtilities.GenerateWindowNaf(num, k);
			byte[] array6 = WNafUtilities.GenerateWindowNaf(num, l);
			return ECAlgorithms.ImplShamirsTrickWNaf(array, array3, array5, array2, array4, array6);
		}

		// Token: 0x060028C1 RID: 10433 RVA: 0x000CED14 File Offset: 0x000CDD14
		private static ECPoint ImplShamirsTrickWNaf(ECPoint[] preCompP, ECPoint[] preCompNegP, byte[] wnafP, ECPoint[] preCompQ, ECPoint[] preCompNegQ, byte[] wnafQ)
		{
			int num = Math.Max(wnafP.Length, wnafQ.Length);
			ECCurve curve = preCompP[0].Curve;
			ECPoint infinity = curve.Infinity;
			ECPoint ecpoint = infinity;
			int num2 = 0;
			for (int i = num - 1; i >= 0; i--)
			{
				int num3 = (int)((i < wnafP.Length) ? ((sbyte)wnafP[i]) : 0);
				int num4 = (int)((i < wnafQ.Length) ? ((sbyte)wnafQ[i]) : 0);
				if ((num3 | num4) == 0)
				{
					num2++;
				}
				else
				{
					ECPoint ecpoint2 = infinity;
					if (num3 != 0)
					{
						int num5 = Math.Abs(num3);
						ECPoint[] array = ((num3 < 0) ? preCompNegP : preCompP);
						ecpoint2 = ecpoint2.Add(array[num5 >> 1]);
					}
					if (num4 != 0)
					{
						int num6 = Math.Abs(num4);
						ECPoint[] array2 = ((num4 < 0) ? preCompNegQ : preCompQ);
						ecpoint2 = ecpoint2.Add(array2[num6 >> 1]);
					}
					if (num2 > 0)
					{
						ecpoint = ecpoint.TimesPow2(num2);
						num2 = 0;
					}
					ecpoint = ecpoint.TwicePlus(ecpoint2);
				}
			}
			if (num2 > 0)
			{
				ecpoint = ecpoint.TimesPow2(num2);
			}
			return ecpoint;
		}

		// Token: 0x060028C2 RID: 10434 RVA: 0x000CEE0C File Offset: 0x000CDE0C
		internal static ECPoint ImplSumOfMultiplies(ECPoint[] ps, BigInteger[] ks)
		{
			int num = ps.Length;
			bool[] array = new bool[num];
			WNafPreCompInfo[] array2 = new WNafPreCompInfo[num];
			byte[][] array3 = new byte[num][];
			for (int i = 0; i < num; i++)
			{
				BigInteger bigInteger = ks[i];
				array[i] = bigInteger.SignValue < 0;
				bigInteger = bigInteger.Abs();
				int num2 = Math.Max(2, Math.Min(16, WNafUtilities.GetWindowSize(bigInteger.BitLength)));
				array2[i] = WNafUtilities.Precompute(ps[i], num2, true);
				array3[i] = WNafUtilities.GenerateWindowNaf(num2, bigInteger);
			}
			return ECAlgorithms.ImplSumOfMultiplies(array, array2, array3);
		}

		// Token: 0x060028C3 RID: 10435 RVA: 0x000CEEA0 File Offset: 0x000CDEA0
		internal static ECPoint ImplSumOfMultipliesGlv(ECPoint[] ps, BigInteger[] ks, GlvEndomorphism glvEndomorphism)
		{
			BigInteger order = ps[0].Curve.Order;
			int num = ps.Length;
			BigInteger[] array = new BigInteger[num << 1];
			int i = 0;
			int num2 = 0;
			while (i < num)
			{
				BigInteger[] array2 = glvEndomorphism.DecomposeScalar(ks[i].Mod(order));
				array[num2++] = array2[0];
				array[num2++] = array2[1];
				i++;
			}
			ECPointMap pointMap = glvEndomorphism.PointMap;
			if (glvEndomorphism.HasEfficientPointMap)
			{
				return ECAlgorithms.ImplSumOfMultiplies(ps, pointMap, array);
			}
			ECPoint[] array3 = new ECPoint[num << 1];
			int j = 0;
			int num3 = 0;
			while (j < num)
			{
				ECPoint ecpoint = ps[j];
				ECPoint ecpoint2 = pointMap.Map(ecpoint);
				array3[num3++] = ecpoint;
				array3[num3++] = ecpoint2;
				j++;
			}
			return ECAlgorithms.ImplSumOfMultiplies(array3, array);
		}

		// Token: 0x060028C4 RID: 10436 RVA: 0x000CEF6C File Offset: 0x000CDF6C
		internal static ECPoint ImplSumOfMultiplies(ECPoint[] ps, ECPointMap pointMap, BigInteger[] ks)
		{
			int num = ps.Length;
			int num2 = num << 1;
			bool[] array = new bool[num2];
			WNafPreCompInfo[] array2 = new WNafPreCompInfo[num2];
			byte[][] array3 = new byte[num2][];
			for (int i = 0; i < num; i++)
			{
				int num3 = i << 1;
				int num4 = num3 + 1;
				BigInteger bigInteger = ks[num3];
				array[num3] = bigInteger.SignValue < 0;
				bigInteger = bigInteger.Abs();
				BigInteger bigInteger2 = ks[num4];
				array[num4] = bigInteger2.SignValue < 0;
				bigInteger2 = bigInteger2.Abs();
				int num5 = Math.Max(2, Math.Min(16, WNafUtilities.GetWindowSize(Math.Max(bigInteger.BitLength, bigInteger2.BitLength))));
				ECPoint ecpoint = ps[i];
				ECPoint ecpoint2 = WNafUtilities.MapPointWithPrecomp(ecpoint, num5, true, pointMap);
				array2[num3] = WNafUtilities.GetWNafPreCompInfo(ecpoint);
				array2[num4] = WNafUtilities.GetWNafPreCompInfo(ecpoint2);
				array3[num3] = WNafUtilities.GenerateWindowNaf(num5, bigInteger);
				array3[num4] = WNafUtilities.GenerateWindowNaf(num5, bigInteger2);
			}
			return ECAlgorithms.ImplSumOfMultiplies(array, array2, array3);
		}

		// Token: 0x060028C5 RID: 10437 RVA: 0x000CF068 File Offset: 0x000CE068
		private static ECPoint ImplSumOfMultiplies(bool[] negs, WNafPreCompInfo[] infos, byte[][] wnafs)
		{
			int num = 0;
			int num2 = wnafs.Length;
			for (int i = 0; i < num2; i++)
			{
				num = Math.Max(num, wnafs[i].Length);
			}
			ECCurve curve = infos[0].PreComp[0].Curve;
			ECPoint infinity = curve.Infinity;
			ECPoint ecpoint = infinity;
			int num3 = 0;
			for (int j = num - 1; j >= 0; j--)
			{
				ECPoint ecpoint2 = infinity;
				for (int k = 0; k < num2; k++)
				{
					byte[] array = wnafs[k];
					int num4 = (int)((j < array.Length) ? ((sbyte)array[j]) : 0);
					if (num4 != 0)
					{
						int num5 = Math.Abs(num4);
						WNafPreCompInfo wnafPreCompInfo = infos[k];
						ECPoint[] array2 = ((num4 < 0 == negs[k]) ? wnafPreCompInfo.PreComp : wnafPreCompInfo.PreCompNeg);
						ecpoint2 = ecpoint2.Add(array2[num5 >> 1]);
					}
				}
				if (ecpoint2 == infinity)
				{
					num3++;
				}
				else
				{
					if (num3 > 0)
					{
						ecpoint = ecpoint.TimesPow2(num3);
						num3 = 0;
					}
					ecpoint = ecpoint.TwicePlus(ecpoint2);
				}
			}
			if (num3 > 0)
			{
				ecpoint = ecpoint.TimesPow2(num3);
			}
			return ecpoint;
		}
	}
}
