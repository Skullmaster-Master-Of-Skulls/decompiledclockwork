using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x02000545 RID: 1349
	public abstract class WNafUtilities
	{
		// Token: 0x06002895 RID: 10389 RVA: 0x000CDA9C File Offset: 0x000CCA9C
		public static int[] GenerateCompactNaf(BigInteger k)
		{
			if (k.BitLength >> 16 != 0)
			{
				throw new ArgumentException("must have bitlength < 2^16", "k");
			}
			if (k.SignValue == 0)
			{
				return WNafUtilities.EMPTY_INTS;
			}
			BigInteger bigInteger = k.ShiftLeft(1).Add(k);
			int bitLength = bigInteger.BitLength;
			int[] array = new int[bitLength >> 1];
			BigInteger bigInteger2 = bigInteger.Xor(k);
			int num = bitLength - 1;
			int num2 = 0;
			int num3 = 0;
			for (int i = 1; i < num; i++)
			{
				if (!bigInteger2.TestBit(i))
				{
					num3++;
				}
				else
				{
					int num4 = (k.TestBit(i) ? (-1) : 1);
					array[num2++] = (num4 << 16) | num3;
					num3 = 1;
					i++;
				}
			}
			array[num2++] = 65536 | num3;
			if (array.Length > num2)
			{
				array = WNafUtilities.Trim(array, num2);
			}
			return array;
		}

		// Token: 0x06002896 RID: 10390 RVA: 0x000CDB74 File Offset: 0x000CCB74
		public static int[] GenerateCompactWindowNaf(int width, BigInteger k)
		{
			if (width == 2)
			{
				return WNafUtilities.GenerateCompactNaf(k);
			}
			if (width < 2 || width > 16)
			{
				throw new ArgumentException("must be in the range [2, 16]", "width");
			}
			if (k.BitLength >> 16 != 0)
			{
				throw new ArgumentException("must have bitlength < 2^16", "k");
			}
			if (k.SignValue == 0)
			{
				return WNafUtilities.EMPTY_INTS;
			}
			int[] array = new int[k.BitLength / width + 1];
			int num = 1 << width;
			int num2 = num - 1;
			int num3 = num >> 1;
			bool flag = false;
			int num4 = 0;
			int i = 0;
			while (i <= k.BitLength)
			{
				if (k.TestBit(i) == flag)
				{
					i++;
				}
				else
				{
					k = k.ShiftRight(i);
					int num5 = k.IntValue & num2;
					if (flag)
					{
						num5++;
					}
					flag = (num5 & num3) != 0;
					if (flag)
					{
						num5 -= num;
					}
					int num6 = ((num4 > 0) ? (i - 1) : i);
					array[num4++] = (num5 << 16) | num6;
					i = width;
				}
			}
			if (array.Length > num4)
			{
				array = WNafUtilities.Trim(array, num4);
			}
			return array;
		}

		// Token: 0x06002897 RID: 10391 RVA: 0x000CDC80 File Offset: 0x000CCC80
		public static byte[] GenerateJsf(BigInteger g, BigInteger h)
		{
			int num = Math.Max(g.BitLength, h.BitLength) + 1;
			byte[] array = new byte[num];
			BigInteger bigInteger = g;
			BigInteger bigInteger2 = h;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			while ((num3 | num4) != 0 || bigInteger.BitLength > num5 || bigInteger2.BitLength > num5)
			{
				int num6 = (int)((((uint)bigInteger.IntValue >> num5) + (uint)num3) & 7U);
				int num7 = (int)((((uint)bigInteger2.IntValue >> num5) + (uint)num4) & 7U);
				int num8 = num6 & 1;
				if (num8 != 0)
				{
					num8 -= num6 & 2;
					if (num6 + num8 == 4 && (num7 & 3) == 2)
					{
						num8 = -num8;
					}
				}
				int num9 = num7 & 1;
				if (num9 != 0)
				{
					num9 -= num7 & 2;
					if (num7 + num9 == 4 && (num6 & 3) == 2)
					{
						num9 = -num9;
					}
				}
				if (num3 << 1 == 1 + num8)
				{
					num3 ^= 1;
				}
				if (num4 << 1 == 1 + num9)
				{
					num4 ^= 1;
				}
				if (++num5 == 30)
				{
					num5 = 0;
					bigInteger = bigInteger.ShiftRight(30);
					bigInteger2 = bigInteger2.ShiftRight(30);
				}
				array[num2++] = (byte)((num8 << 4) | (num9 & 15));
			}
			if (array.Length > num2)
			{
				array = WNafUtilities.Trim(array, num2);
			}
			return array;
		}

		// Token: 0x06002898 RID: 10392 RVA: 0x000CDDBC File Offset: 0x000CCDBC
		public static byte[] GenerateNaf(BigInteger k)
		{
			if (k.SignValue == 0)
			{
				return WNafUtilities.EMPTY_BYTES;
			}
			BigInteger bigInteger = k.ShiftLeft(1).Add(k);
			int num = bigInteger.BitLength - 1;
			byte[] array = new byte[num];
			BigInteger bigInteger2 = bigInteger.Xor(k);
			for (int i = 1; i < num; i++)
			{
				if (bigInteger2.TestBit(i))
				{
					array[i - 1] = (byte)(k.TestBit(i) ? (-1) : 1);
					i++;
				}
			}
			array[num - 1] = 1;
			return array;
		}

		// Token: 0x06002899 RID: 10393 RVA: 0x000CDE3C File Offset: 0x000CCE3C
		public static byte[] GenerateWindowNaf(int width, BigInteger k)
		{
			if (width == 2)
			{
				return WNafUtilities.GenerateNaf(k);
			}
			if (width < 2 || width > 8)
			{
				throw new ArgumentException("must be in the range [2, 8]", "width");
			}
			if (k.SignValue == 0)
			{
				return WNafUtilities.EMPTY_BYTES;
			}
			byte[] array = new byte[k.BitLength + 1];
			int num = 1 << width;
			int num2 = num - 1;
			int num3 = num >> 1;
			bool flag = false;
			int num4 = 0;
			int i = 0;
			while (i <= k.BitLength)
			{
				if (k.TestBit(i) == flag)
				{
					i++;
				}
				else
				{
					k = k.ShiftRight(i);
					int num5 = k.IntValue & num2;
					if (flag)
					{
						num5++;
					}
					flag = (num5 & num3) != 0;
					if (flag)
					{
						num5 -= num;
					}
					num4 += ((num4 > 0) ? (i - 1) : i);
					array[num4++] = (byte)num5;
					i = width;
				}
			}
			if (array.Length > num4)
			{
				array = WNafUtilities.Trim(array, num4);
			}
			return array;
		}

		// Token: 0x0600289A RID: 10394 RVA: 0x000CDF28 File Offset: 0x000CCF28
		public static int GetNafWeight(BigInteger k)
		{
			if (k.SignValue == 0)
			{
				return 0;
			}
			BigInteger bigInteger = k.ShiftLeft(1).Add(k);
			BigInteger bigInteger2 = bigInteger.Xor(k);
			return bigInteger2.BitCount;
		}

		// Token: 0x0600289B RID: 10395 RVA: 0x000CDF5C File Offset: 0x000CCF5C
		public static WNafPreCompInfo GetWNafPreCompInfo(ECPoint p)
		{
			return WNafUtilities.GetWNafPreCompInfo(p.Curve.GetPreCompInfo(p, WNafUtilities.PRECOMP_NAME));
		}

		// Token: 0x0600289C RID: 10396 RVA: 0x000CDF80 File Offset: 0x000CCF80
		public static WNafPreCompInfo GetWNafPreCompInfo(PreCompInfo preCompInfo)
		{
			if (preCompInfo != null && preCompInfo is WNafPreCompInfo)
			{
				return (WNafPreCompInfo)preCompInfo;
			}
			return new WNafPreCompInfo();
		}

		// Token: 0x0600289D RID: 10397 RVA: 0x000CDFA4 File Offset: 0x000CCFA4
		public static int GetWindowSize(int bits)
		{
			return WNafUtilities.GetWindowSize(bits, WNafUtilities.DEFAULT_WINDOW_SIZE_CUTOFFS);
		}

		// Token: 0x0600289E RID: 10398 RVA: 0x000CDFBC File Offset: 0x000CCFBC
		public static int GetWindowSize(int bits, int[] windowSizeCutoffs)
		{
			int num = 0;
			while (num < windowSizeCutoffs.Length && bits >= windowSizeCutoffs[num])
			{
				num++;
			}
			return num + 2;
		}

		// Token: 0x0600289F RID: 10399 RVA: 0x000CDFE0 File Offset: 0x000CCFE0
		public static ECPoint MapPointWithPrecomp(ECPoint p, int width, bool includeNegated, ECPointMap pointMap)
		{
			ECCurve curve = p.Curve;
			WNafPreCompInfo wnafPreCompInfo = WNafUtilities.Precompute(p, width, includeNegated);
			ECPoint ecpoint = pointMap.Map(p);
			WNafPreCompInfo wnafPreCompInfo2 = WNafUtilities.GetWNafPreCompInfo(curve.GetPreCompInfo(ecpoint, WNafUtilities.PRECOMP_NAME));
			ECPoint twice = wnafPreCompInfo.Twice;
			if (twice != null)
			{
				ECPoint ecpoint2 = pointMap.Map(twice);
				wnafPreCompInfo2.Twice = ecpoint2;
			}
			ECPoint[] preComp = wnafPreCompInfo.PreComp;
			ECPoint[] array = new ECPoint[preComp.Length];
			for (int i = 0; i < preComp.Length; i++)
			{
				array[i] = pointMap.Map(preComp[i]);
			}
			wnafPreCompInfo2.PreComp = array;
			if (includeNegated)
			{
				ECPoint[] array2 = new ECPoint[array.Length];
				for (int j = 0; j < array2.Length; j++)
				{
					array2[j] = array[j].Negate();
				}
				wnafPreCompInfo2.PreCompNeg = array2;
			}
			curve.SetPreCompInfo(ecpoint, WNafUtilities.PRECOMP_NAME, wnafPreCompInfo2);
			return ecpoint;
		}

		// Token: 0x060028A0 RID: 10400 RVA: 0x000CE0BC File Offset: 0x000CD0BC
		public static WNafPreCompInfo Precompute(ECPoint p, int width, bool includeNegated)
		{
			ECCurve curve = p.Curve;
			WNafPreCompInfo wnafPreCompInfo = WNafUtilities.GetWNafPreCompInfo(curve.GetPreCompInfo(p, WNafUtilities.PRECOMP_NAME));
			int num = 0;
			int num2 = 1 << Math.Max(0, width - 2);
			ECPoint[] array = wnafPreCompInfo.PreComp;
			if (array == null)
			{
				array = WNafUtilities.EMPTY_POINTS;
			}
			else
			{
				num = array.Length;
			}
			if (num < num2)
			{
				array = WNafUtilities.ResizeTable(array, num2);
				if (num2 == 1)
				{
					array[0] = p.Normalize();
				}
				else
				{
					int i = num;
					if (i == 0)
					{
						array[0] = p;
						i = 1;
					}
					ECFieldElement ecfieldElement = null;
					if (num2 == 2)
					{
						array[1] = p.ThreeTimes();
					}
					else
					{
						ECPoint ecpoint = wnafPreCompInfo.Twice;
						ECPoint ecpoint2 = array[i - 1];
						if (ecpoint == null)
						{
							ecpoint = array[0].Twice();
							wnafPreCompInfo.Twice = ecpoint;
							if (ECAlgorithms.IsFpCurve(curve) && curve.FieldSize >= 64)
							{
								switch (curve.CoordinateSystem)
								{
								case 2:
								case 3:
								case 4:
								{
									ecfieldElement = ecpoint.GetZCoord(0);
									ecpoint = curve.CreatePoint(ecpoint.XCoord.ToBigInteger(), ecpoint.YCoord.ToBigInteger());
									ECFieldElement ecfieldElement2 = ecfieldElement.Square();
									ECFieldElement ecfieldElement3 = ecfieldElement2.Multiply(ecfieldElement);
									ecpoint2 = ecpoint2.ScaleX(ecfieldElement2).ScaleY(ecfieldElement3);
									if (num == 0)
									{
										array[0] = ecpoint2;
									}
									break;
								}
								}
							}
						}
						while (i < num2)
						{
							ecpoint2 = (array[i++] = ecpoint2.Add(ecpoint));
						}
					}
					curve.NormalizeAll(array, num, num2 - num, ecfieldElement);
				}
			}
			wnafPreCompInfo.PreComp = array;
			if (includeNegated)
			{
				ECPoint[] array2 = wnafPreCompInfo.PreCompNeg;
				int j;
				if (array2 == null)
				{
					j = 0;
					array2 = new ECPoint[num2];
				}
				else
				{
					j = array2.Length;
					if (j < num2)
					{
						array2 = WNafUtilities.ResizeTable(array2, num2);
					}
				}
				while (j < num2)
				{
					array2[j] = array[j].Negate();
					j++;
				}
				wnafPreCompInfo.PreCompNeg = array2;
			}
			curve.SetPreCompInfo(p, WNafUtilities.PRECOMP_NAME, wnafPreCompInfo);
			return wnafPreCompInfo;
		}

		// Token: 0x060028A1 RID: 10401 RVA: 0x000CE2A8 File Offset: 0x000CD2A8
		private static byte[] Trim(byte[] a, int length)
		{
			byte[] array = new byte[length];
			Array.Copy(a, 0, array, 0, array.Length);
			return array;
		}

		// Token: 0x060028A2 RID: 10402 RVA: 0x000CE2CC File Offset: 0x000CD2CC
		private static int[] Trim(int[] a, int length)
		{
			int[] array = new int[length];
			Array.Copy(a, 0, array, 0, array.Length);
			return array;
		}

		// Token: 0x060028A3 RID: 10403 RVA: 0x000CE2F0 File Offset: 0x000CD2F0
		private static ECPoint[] ResizeTable(ECPoint[] a, int length)
		{
			ECPoint[] array = new ECPoint[length];
			Array.Copy(a, 0, array, 0, a.Length);
			return array;
		}

		// Token: 0x0400159A RID: 5530
		public static readonly string PRECOMP_NAME = "bc_wnaf";

		// Token: 0x0400159B RID: 5531
		private static readonly int[] DEFAULT_WINDOW_SIZE_CUTOFFS = new int[] { 13, 41, 121, 337, 897, 2305 };

		// Token: 0x0400159C RID: 5532
		private static readonly byte[] EMPTY_BYTES = new byte[0];

		// Token: 0x0400159D RID: 5533
		private static readonly int[] EMPTY_INTS = new int[0];

		// Token: 0x0400159E RID: 5534
		private static readonly ECPoint[] EMPTY_POINTS = new ECPoint[0];
	}
}
