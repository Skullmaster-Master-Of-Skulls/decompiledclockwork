using System;
using Org.BouncyCastle.Crypto.Utilities;

namespace Org.BouncyCastle.Math.Raw
{
	// Token: 0x02000567 RID: 1383
	internal abstract class Nat448
	{
		// Token: 0x06002AF6 RID: 10998 RVA: 0x000E06C8 File Offset: 0x000DF6C8
		public static void Copy64(ulong[] x, ulong[] z)
		{
			z[0] = x[0];
			z[1] = x[1];
			z[2] = x[2];
			z[3] = x[3];
			z[4] = x[4];
			z[5] = x[5];
			z[6] = x[6];
		}

		// Token: 0x06002AF7 RID: 10999 RVA: 0x000E0700 File Offset: 0x000DF700
		public static ulong[] Create64()
		{
			return new ulong[7];
		}

		// Token: 0x06002AF8 RID: 11000 RVA: 0x000E0714 File Offset: 0x000DF714
		public static ulong[] CreateExt64()
		{
			return new ulong[14];
		}

		// Token: 0x06002AF9 RID: 11001 RVA: 0x000E0728 File Offset: 0x000DF728
		public static bool Eq64(ulong[] x, ulong[] y)
		{
			for (int i = 6; i >= 0; i--)
			{
				if (x[i] != y[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002AFA RID: 11002 RVA: 0x000E074C File Offset: 0x000DF74C
		public static ulong[] FromBigInteger64(BigInteger x)
		{
			if (x.SignValue < 0 || x.BitLength > 448)
			{
				throw new ArgumentException();
			}
			ulong[] array = Nat448.Create64();
			int num = 0;
			while (x.SignValue != 0)
			{
				array[num++] = (ulong)x.LongValue;
				x = x.ShiftRight(64);
			}
			return array;
		}

		// Token: 0x06002AFB RID: 11003 RVA: 0x000E07A0 File Offset: 0x000DF7A0
		public static bool IsOne64(ulong[] x)
		{
			if (x[0] != 1UL)
			{
				return false;
			}
			for (int i = 1; i < 7; i++)
			{
				if (x[i] != 0UL)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002AFC RID: 11004 RVA: 0x000E07CC File Offset: 0x000DF7CC
		public static bool IsZero64(ulong[] x)
		{
			for (int i = 0; i < 7; i++)
			{
				if (x[i] != 0UL)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002AFD RID: 11005 RVA: 0x000E07F0 File Offset: 0x000DF7F0
		public static BigInteger ToBigInteger64(ulong[] x)
		{
			byte[] array = new byte[56];
			for (int i = 0; i < 7; i++)
			{
				ulong num = x[i];
				if (num != 0UL)
				{
					Pack.UInt64_To_BE(num, array, 6 - i << 3);
				}
			}
			return new BigInteger(1, array);
		}
	}
}
