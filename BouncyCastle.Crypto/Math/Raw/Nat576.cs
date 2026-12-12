using System;
using Org.BouncyCastle.Crypto.Utilities;

namespace Org.BouncyCastle.Math.Raw
{
	// Token: 0x02000569 RID: 1385
	internal abstract class Nat576
	{
		// Token: 0x06002B02 RID: 11010 RVA: 0x000E0988 File Offset: 0x000DF988
		public static void Copy64(ulong[] x, ulong[] z)
		{
			z[0] = x[0];
			z[1] = x[1];
			z[2] = x[2];
			z[3] = x[3];
			z[4] = x[4];
			z[5] = x[5];
			z[6] = x[6];
			z[7] = x[7];
			z[8] = x[8];
		}

		// Token: 0x06002B03 RID: 11011 RVA: 0x000E09CC File Offset: 0x000DF9CC
		public static ulong[] Create64()
		{
			return new ulong[9];
		}

		// Token: 0x06002B04 RID: 11012 RVA: 0x000E09E0 File Offset: 0x000DF9E0
		public static ulong[] CreateExt64()
		{
			return new ulong[18];
		}

		// Token: 0x06002B05 RID: 11013 RVA: 0x000E09F4 File Offset: 0x000DF9F4
		public static bool Eq64(ulong[] x, ulong[] y)
		{
			for (int i = 8; i >= 0; i--)
			{
				if (x[i] != y[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002B06 RID: 11014 RVA: 0x000E0A18 File Offset: 0x000DFA18
		public static ulong[] FromBigInteger64(BigInteger x)
		{
			if (x.SignValue < 0 || x.BitLength > 576)
			{
				throw new ArgumentException();
			}
			ulong[] array = Nat576.Create64();
			int num = 0;
			while (x.SignValue != 0)
			{
				array[num++] = (ulong)x.LongValue;
				x = x.ShiftRight(64);
			}
			return array;
		}

		// Token: 0x06002B07 RID: 11015 RVA: 0x000E0A6C File Offset: 0x000DFA6C
		public static bool IsOne64(ulong[] x)
		{
			if (x[0] != 1UL)
			{
				return false;
			}
			for (int i = 1; i < 9; i++)
			{
				if (x[i] != 0UL)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002B08 RID: 11016 RVA: 0x000E0A9C File Offset: 0x000DFA9C
		public static bool IsZero64(ulong[] x)
		{
			for (int i = 0; i < 9; i++)
			{
				if (x[i] != 0UL)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002B09 RID: 11017 RVA: 0x000E0AC0 File Offset: 0x000DFAC0
		public static BigInteger ToBigInteger64(ulong[] x)
		{
			byte[] array = new byte[72];
			for (int i = 0; i < 9; i++)
			{
				ulong num = x[i];
				if (num != 0UL)
				{
					Pack.UInt64_To_BE(num, array, 8 - i << 3);
				}
			}
			return new BigInteger(1, array);
		}
	}
}
