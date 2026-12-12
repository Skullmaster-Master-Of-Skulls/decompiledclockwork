using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	/// Class implementing the WNAF (Window Non-Adjacent Form) multiplication
	/// algorithm.
	// Token: 0x02000082 RID: 130
	internal class WNafMultiplier : ECMultiplier
	{
		/// Computes the Window NAF (non-adjacent Form) of an integer.
		/// @param width The width <code>w</code> of the Window NAF. The width is
		/// defined as the minimal number <code>w</code>, such that for any
		/// <code>w</code> consecutive digits in the resulting representation, at
		/// most one is non-zero.
		/// @param k The integer of which the Window NAF is computed.
		/// @return The Window NAF of the given width, such that the following holds:
		/// <code>k = −<sub>i=0</sub><sup>l-1</sup> k<sub>i</sub>2<sup>i</sup>
		/// </code>, where the <code>k<sub>i</sub></code> denote the elements of the
		/// returned <code>sbyte[]</code>.
		// Token: 0x0600041B RID: 1051 RVA: 0x000160C8 File Offset: 0x000150C8
		public sbyte[] WindowNaf(sbyte width, BigInteger k)
		{
			sbyte[] array = new sbyte[k.BitLength + 1];
			short num = (short)(1 << (int)width);
			BigInteger bigInteger = BigInteger.ValueOf((long)num);
			int num2 = 0;
			int num3 = 0;
			while (k.SignValue > 0)
			{
				if (k.TestBit(0))
				{
					BigInteger bigInteger2 = k.Mod(bigInteger);
					if (bigInteger2.TestBit((int)(width - 1)))
					{
						array[num2] = (sbyte)(bigInteger2.IntValue - (int)num);
					}
					else
					{
						array[num2] = (sbyte)bigInteger2.IntValue;
					}
					k = k.Subtract(BigInteger.ValueOf((long)array[num2]));
					num3 = num2;
				}
				else
				{
					array[num2] = 0;
				}
				k = k.ShiftRight(1);
				num2++;
			}
			num3++;
			sbyte[] array2 = new sbyte[num3];
			Array.Copy(array, 0, array2, 0, num3);
			return array2;
		}

		/// Multiplies <code>this</code> by an integer <code>k</code> using the
		/// Window NAF method.
		/// @param k The integer by which <code>this</code> is multiplied.
		/// @return A new <code>ECPoint</code> which equals <code>this</code>
		/// multiplied by <code>k</code>.
		// Token: 0x0600041C RID: 1052 RVA: 0x00016180 File Offset: 0x00015180
		public ECPoint Multiply(ECPoint p, BigInteger k, PreCompInfo preCompInfo)
		{
			WNafPreCompInfo wnafPreCompInfo;
			if (preCompInfo != null && preCompInfo is WNafPreCompInfo)
			{
				wnafPreCompInfo = (WNafPreCompInfo)preCompInfo;
			}
			else
			{
				wnafPreCompInfo = new WNafPreCompInfo();
			}
			int bitLength = k.BitLength;
			sbyte b;
			int num;
			if (bitLength < 13)
			{
				b = 2;
				num = 1;
			}
			else if (bitLength < 41)
			{
				b = 3;
				num = 2;
			}
			else if (bitLength < 121)
			{
				b = 4;
				num = 4;
			}
			else if (bitLength < 337)
			{
				b = 5;
				num = 8;
			}
			else if (bitLength < 897)
			{
				b = 6;
				num = 16;
			}
			else if (bitLength < 2305)
			{
				b = 7;
				num = 32;
			}
			else
			{
				b = 8;
				num = 127;
			}
			int num2 = 1;
			ECPoint[] array = wnafPreCompInfo.GetPreComp();
			ECPoint ecpoint = wnafPreCompInfo.GetTwiceP();
			if (array == null)
			{
				array = new ECPoint[] { p };
			}
			else
			{
				num2 = array.Length;
			}
			if (ecpoint == null)
			{
				ecpoint = p.Twice();
			}
			if (num2 < num)
			{
				ECPoint[] array2 = array;
				array = new ECPoint[num];
				Array.Copy(array2, 0, array, 0, num2);
				for (int i = num2; i < num; i++)
				{
					array[i] = ecpoint.Add(array[i - 1]);
				}
			}
			sbyte[] array3 = this.WindowNaf(b, k);
			int num3 = array3.Length;
			ECPoint ecpoint2 = p.Curve.Infinity;
			for (int j = num3 - 1; j >= 0; j--)
			{
				ecpoint2 = ecpoint2.Twice();
				if (array3[j] != 0)
				{
					if (array3[j] > 0)
					{
						ecpoint2 = ecpoint2.Add(array[(int)((array3[j] - 1) / 2)]);
					}
					else
					{
						ecpoint2 = ecpoint2.Subtract(array[(int)((-array3[j] - 1) / 2)]);
					}
				}
			}
			wnafPreCompInfo.SetPreComp(array);
			wnafPreCompInfo.SetTwiceP(ecpoint);
			p.SetPreCompInfo(wnafPreCompInfo);
			return ecpoint2;
		}
	}
}
