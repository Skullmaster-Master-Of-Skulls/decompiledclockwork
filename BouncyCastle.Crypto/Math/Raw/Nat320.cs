using System;
using Org.BouncyCastle.Crypto.Utilities;

namespace Org.BouncyCastle.Math.Raw
{
	// Token: 0x02000565 RID: 1381
	internal abstract class Nat320
	{
		// Token: 0x06002AEA RID: 10986 RVA: 0x000E0414 File Offset: 0x000DF414
		public static void Copy64(ulong[] x, ulong[] z)
		{
			z[0] = x[0];
			z[1] = x[1];
			z[2] = x[2];
			z[3] = x[3];
			z[4] = x[4];
		}

		// Token: 0x06002AEB RID: 10987 RVA: 0x000E0440 File Offset: 0x000DF440
		public static ulong[] Create64()
		{
			return new ulong[5];
		}

		// Token: 0x06002AEC RID: 10988 RVA: 0x000E0454 File Offset: 0x000DF454
		public static ulong[] CreateExt64()
		{
			return new ulong[10];
		}

		// Token: 0x06002AED RID: 10989 RVA: 0x000E0468 File Offset: 0x000DF468
		public static bool Eq64(ulong[] x, ulong[] y)
		{
			for (int i = 4; i >= 0; i--)
			{
				if (x[i] != y[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002AEE RID: 10990 RVA: 0x000E048C File Offset: 0x000DF48C
		public static ulong[] FromBigInteger64(BigInteger x)
		{
			if (x.SignValue < 0 || x.BitLength > 320)
			{
				throw new ArgumentException();
			}
			ulong[] array = Nat320.Create64();
			int num = 0;
			while (x.SignValue != 0)
			{
				array[num++] = (ulong)x.LongValue;
				x = x.ShiftRight(64);
			}
			return array;
		}

		// Token: 0x06002AEF RID: 10991 RVA: 0x000E04E0 File Offset: 0x000DF4E0
		public static bool IsOne64(ulong[] x)
		{
			if (x[0] != 1UL)
			{
				return false;
			}
			for (int i = 1; i < 5; i++)
			{
				if (x[i] != 0UL)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002AF0 RID: 10992 RVA: 0x000E050C File Offset: 0x000DF50C
		public static bool IsZero64(ulong[] x)
		{
			for (int i = 0; i < 5; i++)
			{
				if (x[i] != 0UL)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002AF1 RID: 10993 RVA: 0x000E0530 File Offset: 0x000DF530
		public static BigInteger ToBigInteger64(ulong[] x)
		{
			byte[] array = new byte[40];
			for (int i = 0; i < 5; i++)
			{
				ulong num = x[i];
				if (num != 0UL)
				{
					Pack.UInt64_To_BE(num, array, 4 - i << 3);
				}
			}
			return new BigInteger(1, array);
		}
	}
}
