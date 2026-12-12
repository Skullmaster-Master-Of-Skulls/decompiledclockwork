using System;
using System.Text;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Utilities
{
	// Token: 0x0200064A RID: 1610
	public abstract class Arrays
	{
		// Token: 0x060032C0 RID: 12992 RVA: 0x00116DFC File Offset: 0x00115DFC
		public static bool AreEqual(bool[] a, bool[] b)
		{
			return a == b || (a != null && b != null && Arrays.HaveSameContents(a, b));
		}

		// Token: 0x060032C1 RID: 12993 RVA: 0x00116E20 File Offset: 0x00115E20
		public static bool AreEqual(char[] a, char[] b)
		{
			return a == b || (a != null && b != null && Arrays.HaveSameContents(a, b));
		}

		// Token: 0x060032C2 RID: 12994 RVA: 0x00116E44 File Offset: 0x00115E44
		public static bool AreEqual(byte[] a, byte[] b)
		{
			return a == b || (a != null && b != null && Arrays.HaveSameContents(a, b));
		}

		// Token: 0x060032C3 RID: 12995 RVA: 0x00116E68 File Offset: 0x00115E68
		[Obsolete("Use 'AreEqual' method instead")]
		public static bool AreSame(byte[] a, byte[] b)
		{
			return Arrays.AreEqual(a, b);
		}

		// Token: 0x060032C4 RID: 12996 RVA: 0x00116E7C File Offset: 0x00115E7C
		public static bool ConstantTimeAreEqual(byte[] a, byte[] b)
		{
			int num = a.Length;
			if (num != b.Length)
			{
				return false;
			}
			int num2 = 0;
			while (num != 0)
			{
				num--;
				num2 |= (int)(a[num] ^ b[num]);
			}
			return num2 == 0;
		}

		// Token: 0x060032C5 RID: 12997 RVA: 0x00116EB0 File Offset: 0x00115EB0
		public static bool AreEqual(int[] a, int[] b)
		{
			return a == b || (a != null && b != null && Arrays.HaveSameContents(a, b));
		}

		// Token: 0x060032C6 RID: 12998 RVA: 0x00116ED4 File Offset: 0x00115ED4
		[CLSCompliant(false)]
		public static bool AreEqual(uint[] a, uint[] b)
		{
			return a == b || (a != null && b != null && Arrays.HaveSameContents(a, b));
		}

		// Token: 0x060032C7 RID: 12999 RVA: 0x00116EF8 File Offset: 0x00115EF8
		private static bool HaveSameContents(bool[] a, bool[] b)
		{
			int num = a.Length;
			if (num != b.Length)
			{
				return false;
			}
			while (num != 0)
			{
				num--;
				if (a[num] != b[num])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060032C8 RID: 13000 RVA: 0x00116F24 File Offset: 0x00115F24
		private static bool HaveSameContents(char[] a, char[] b)
		{
			int num = a.Length;
			if (num != b.Length)
			{
				return false;
			}
			while (num != 0)
			{
				num--;
				if (a[num] != b[num])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060032C9 RID: 13001 RVA: 0x00116F50 File Offset: 0x00115F50
		private static bool HaveSameContents(byte[] a, byte[] b)
		{
			int num = a.Length;
			if (num != b.Length)
			{
				return false;
			}
			while (num != 0)
			{
				num--;
				if (a[num] != b[num])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060032CA RID: 13002 RVA: 0x00116F7C File Offset: 0x00115F7C
		private static bool HaveSameContents(int[] a, int[] b)
		{
			int num = a.Length;
			if (num != b.Length)
			{
				return false;
			}
			while (num != 0)
			{
				num--;
				if (a[num] != b[num])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060032CB RID: 13003 RVA: 0x00116FA8 File Offset: 0x00115FA8
		private static bool HaveSameContents(uint[] a, uint[] b)
		{
			int num = a.Length;
			if (num != b.Length)
			{
				return false;
			}
			while (num != 0)
			{
				num--;
				if (a[num] != b[num])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060032CC RID: 13004 RVA: 0x00116FD4 File Offset: 0x00115FD4
		public static string ToString(object[] a)
		{
			StringBuilder stringBuilder = new StringBuilder(91);
			if (a.Length > 0)
			{
				stringBuilder.Append(a[0]);
				for (int i = 1; i < a.Length; i++)
				{
					stringBuilder.Append(", ").Append(a[i]);
				}
			}
			stringBuilder.Append(']');
			return stringBuilder.ToString();
		}

		// Token: 0x060032CD RID: 13005 RVA: 0x0011702C File Offset: 0x0011602C
		public static int GetHashCode(byte[] data)
		{
			if (data == null)
			{
				return 0;
			}
			int num = data.Length;
			int num2 = num + 1;
			while (--num >= 0)
			{
				num2 *= 257;
				num2 ^= (int)data[num];
			}
			return num2;
		}

		// Token: 0x060032CE RID: 13006 RVA: 0x00117060 File Offset: 0x00116060
		public static int GetHashCode(byte[] data, int off, int len)
		{
			if (data == null)
			{
				return 0;
			}
			int num = len;
			int num2 = num + 1;
			while (--num >= 0)
			{
				num2 *= 257;
				num2 ^= (int)data[off + num];
			}
			return num2;
		}

		// Token: 0x060032CF RID: 13007 RVA: 0x00117094 File Offset: 0x00116094
		public static int GetHashCode(int[] data)
		{
			if (data == null)
			{
				return 0;
			}
			int num = data.Length;
			int num2 = num + 1;
			while (--num >= 0)
			{
				num2 *= 257;
				num2 ^= data[num];
			}
			return num2;
		}

		// Token: 0x060032D0 RID: 13008 RVA: 0x001170C8 File Offset: 0x001160C8
		public static int GetHashCode(int[] data, int off, int len)
		{
			if (data == null)
			{
				return 0;
			}
			int num = len;
			int num2 = num + 1;
			while (--num >= 0)
			{
				num2 *= 257;
				num2 ^= data[off + num];
			}
			return num2;
		}

		// Token: 0x060032D1 RID: 13009 RVA: 0x001170FC File Offset: 0x001160FC
		[CLSCompliant(false)]
		public static int GetHashCode(uint[] data)
		{
			if (data == null)
			{
				return 0;
			}
			int num = data.Length;
			int num2 = num + 1;
			while (--num >= 0)
			{
				num2 *= 257;
				num2 ^= (int)data[num];
			}
			return num2;
		}

		// Token: 0x060032D2 RID: 13010 RVA: 0x00117130 File Offset: 0x00116130
		[CLSCompliant(false)]
		public static int GetHashCode(uint[] data, int off, int len)
		{
			if (data == null)
			{
				return 0;
			}
			int num = len;
			int num2 = num + 1;
			while (--num >= 0)
			{
				num2 *= 257;
				num2 ^= (int)data[off + num];
			}
			return num2;
		}

		// Token: 0x060032D3 RID: 13011 RVA: 0x00117164 File Offset: 0x00116164
		[CLSCompliant(false)]
		public static int GetHashCode(ulong[] data)
		{
			if (data == null)
			{
				return 0;
			}
			int num = data.Length;
			int num2 = num + 1;
			while (--num >= 0)
			{
				ulong num3 = data[num];
				num2 *= 257;
				num2 ^= (int)num3;
				num2 *= 257;
				num2 ^= (int)(num3 >> 32);
			}
			return num2;
		}

		// Token: 0x060032D4 RID: 13012 RVA: 0x001171AC File Offset: 0x001161AC
		[CLSCompliant(false)]
		public static int GetHashCode(ulong[] data, int off, int len)
		{
			if (data == null)
			{
				return 0;
			}
			int num = len;
			int num2 = num + 1;
			while (--num >= 0)
			{
				ulong num3 = data[off + num];
				num2 *= 257;
				num2 ^= (int)num3;
				num2 *= 257;
				num2 ^= (int)(num3 >> 32);
			}
			return num2;
		}

		// Token: 0x060032D5 RID: 13013 RVA: 0x001171F4 File Offset: 0x001161F4
		public static byte[] Clone(byte[] data)
		{
			if (data != null)
			{
				return (byte[])data.Clone();
			}
			return null;
		}

		// Token: 0x060032D6 RID: 13014 RVA: 0x00117214 File Offset: 0x00116214
		public static byte[] Clone(byte[] data, byte[] existing)
		{
			if (data == null)
			{
				return null;
			}
			if (existing == null || existing.Length != data.Length)
			{
				return Arrays.Clone(data);
			}
			Array.Copy(data, 0, existing, 0, existing.Length);
			return existing;
		}

		// Token: 0x060032D7 RID: 13015 RVA: 0x00117248 File Offset: 0x00116248
		public static int[] Clone(int[] data)
		{
			if (data != null)
			{
				return (int[])data.Clone();
			}
			return null;
		}

		// Token: 0x060032D8 RID: 13016 RVA: 0x00117268 File Offset: 0x00116268
		internal static uint[] Clone(uint[] data)
		{
			if (data != null)
			{
				return (uint[])data.Clone();
			}
			return null;
		}

		// Token: 0x060032D9 RID: 13017 RVA: 0x00117288 File Offset: 0x00116288
		public static long[] Clone(long[] data)
		{
			if (data != null)
			{
				return (long[])data.Clone();
			}
			return null;
		}

		// Token: 0x060032DA RID: 13018 RVA: 0x001172A8 File Offset: 0x001162A8
		[CLSCompliant(false)]
		public static ulong[] Clone(ulong[] data)
		{
			if (data != null)
			{
				return (ulong[])data.Clone();
			}
			return null;
		}

		// Token: 0x060032DB RID: 13019 RVA: 0x001172C8 File Offset: 0x001162C8
		[CLSCompliant(false)]
		public static ulong[] Clone(ulong[] data, ulong[] existing)
		{
			if (data == null)
			{
				return null;
			}
			if (existing == null || existing.Length != data.Length)
			{
				return Arrays.Clone(data);
			}
			Array.Copy(data, 0, existing, 0, existing.Length);
			return existing;
		}

		// Token: 0x060032DC RID: 13020 RVA: 0x001172FC File Offset: 0x001162FC
		public static bool Contains(byte[] a, byte n)
		{
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i] == n)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060032DD RID: 13021 RVA: 0x00117320 File Offset: 0x00116320
		public static bool Contains(short[] a, short n)
		{
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i] == n)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060032DE RID: 13022 RVA: 0x00117344 File Offset: 0x00116344
		public static bool Contains(int[] a, int n)
		{
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i] == n)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060032DF RID: 13023 RVA: 0x00117368 File Offset: 0x00116368
		public static void Fill(byte[] buf, byte b)
		{
			int i = buf.Length;
			while (i > 0)
			{
				buf[--i] = b;
			}
		}

		// Token: 0x060032E0 RID: 13024 RVA: 0x00117388 File Offset: 0x00116388
		public static byte[] CopyOf(byte[] data, int newLength)
		{
			byte[] array = new byte[newLength];
			Array.Copy(data, 0, array, 0, Math.Min(newLength, data.Length));
			return array;
		}

		// Token: 0x060032E1 RID: 13025 RVA: 0x001173B0 File Offset: 0x001163B0
		public static char[] CopyOf(char[] data, int newLength)
		{
			char[] array = new char[newLength];
			Array.Copy(data, 0, array, 0, Math.Min(newLength, data.Length));
			return array;
		}

		// Token: 0x060032E2 RID: 13026 RVA: 0x001173D8 File Offset: 0x001163D8
		public static int[] CopyOf(int[] data, int newLength)
		{
			int[] array = new int[newLength];
			Array.Copy(data, 0, array, 0, Math.Min(newLength, data.Length));
			return array;
		}

		// Token: 0x060032E3 RID: 13027 RVA: 0x00117400 File Offset: 0x00116400
		public static long[] CopyOf(long[] data, int newLength)
		{
			long[] array = new long[newLength];
			Array.Copy(data, 0, array, 0, Math.Min(newLength, data.Length));
			return array;
		}

		// Token: 0x060032E4 RID: 13028 RVA: 0x00117428 File Offset: 0x00116428
		public static BigInteger[] CopyOf(BigInteger[] data, int newLength)
		{
			BigInteger[] array = new BigInteger[newLength];
			Array.Copy(data, 0, array, 0, Math.Min(newLength, data.Length));
			return array;
		}

		// Token: 0x060032E5 RID: 13029 RVA: 0x00117450 File Offset: 0x00116450
		public static byte[] CopyOfRange(byte[] data, int from, int to)
		{
			int length = Arrays.GetLength(from, to);
			byte[] array = new byte[length];
			Array.Copy(data, from, array, 0, Math.Min(length, data.Length - from));
			return array;
		}

		// Token: 0x060032E6 RID: 13030 RVA: 0x00117484 File Offset: 0x00116484
		public static int[] CopyOfRange(int[] data, int from, int to)
		{
			int length = Arrays.GetLength(from, to);
			int[] array = new int[length];
			Array.Copy(data, from, array, 0, Math.Min(length, data.Length - from));
			return array;
		}

		// Token: 0x060032E7 RID: 13031 RVA: 0x001174B8 File Offset: 0x001164B8
		public static long[] CopyOfRange(long[] data, int from, int to)
		{
			int length = Arrays.GetLength(from, to);
			long[] array = new long[length];
			Array.Copy(data, from, array, 0, Math.Min(length, data.Length - from));
			return array;
		}

		// Token: 0x060032E8 RID: 13032 RVA: 0x001174EC File Offset: 0x001164EC
		public static BigInteger[] CopyOfRange(BigInteger[] data, int from, int to)
		{
			int length = Arrays.GetLength(from, to);
			BigInteger[] array = new BigInteger[length];
			Array.Copy(data, from, array, 0, Math.Min(length, data.Length - from));
			return array;
		}

		// Token: 0x060032E9 RID: 13033 RVA: 0x00117520 File Offset: 0x00116520
		private static int GetLength(int from, int to)
		{
			int num = to - from;
			if (num < 0)
			{
				throw new ArgumentException(from + " > " + to);
			}
			return num;
		}

		// Token: 0x060032EA RID: 13034 RVA: 0x00117554 File Offset: 0x00116554
		public static byte[] Append(byte[] a, byte b)
		{
			if (a == null)
			{
				return new byte[] { b };
			}
			int num = a.Length;
			byte[] array = new byte[num + 1];
			Array.Copy(a, 0, array, 0, num);
			array[num] = b;
			return array;
		}

		// Token: 0x060032EB RID: 13035 RVA: 0x00117590 File Offset: 0x00116590
		public static short[] Append(short[] a, short b)
		{
			if (a == null)
			{
				return new short[] { b };
			}
			int num = a.Length;
			short[] array = new short[num + 1];
			Array.Copy(a, 0, array, 0, num);
			array[num] = b;
			return array;
		}

		// Token: 0x060032EC RID: 13036 RVA: 0x001175CC File Offset: 0x001165CC
		public static int[] Append(int[] a, int b)
		{
			if (a == null)
			{
				return new int[] { b };
			}
			int num = a.Length;
			int[] array = new int[num + 1];
			Array.Copy(a, 0, array, 0, num);
			array[num] = b;
			return array;
		}

		// Token: 0x060032ED RID: 13037 RVA: 0x00117608 File Offset: 0x00116608
		public static byte[] Concatenate(byte[] a, byte[] b)
		{
			if (a == null)
			{
				return Arrays.Clone(b);
			}
			if (b == null)
			{
				return Arrays.Clone(a);
			}
			byte[] array = new byte[a.Length + b.Length];
			Array.Copy(a, 0, array, 0, a.Length);
			Array.Copy(b, 0, array, a.Length, b.Length);
			return array;
		}

		// Token: 0x060032EE RID: 13038 RVA: 0x00117654 File Offset: 0x00116654
		public static byte[] ConcatenateAll(params byte[][] vs)
		{
			byte[][] array = new byte[vs.Length][];
			int num = 0;
			int num2 = 0;
			foreach (byte[] array2 in vs)
			{
				if (array2 != null)
				{
					array[num++] = array2;
					num2 += array2.Length;
				}
			}
			byte[] array3 = new byte[num2];
			int num3 = 0;
			for (int j = 0; j < num; j++)
			{
				byte[] array4 = array[j];
				Array.Copy(array4, 0, array3, num3, array4.Length);
				num3 += array4.Length;
			}
			return array3;
		}

		// Token: 0x060032EF RID: 13039 RVA: 0x001176D4 File Offset: 0x001166D4
		public static int[] Concatenate(int[] a, int[] b)
		{
			if (a == null)
			{
				return Arrays.Clone(b);
			}
			if (b == null)
			{
				return Arrays.Clone(a);
			}
			int[] array = new int[a.Length + b.Length];
			Array.Copy(a, 0, array, 0, a.Length);
			Array.Copy(b, 0, array, a.Length, b.Length);
			return array;
		}

		// Token: 0x060032F0 RID: 13040 RVA: 0x00117720 File Offset: 0x00116720
		public static byte[] Prepend(byte[] a, byte b)
		{
			if (a == null)
			{
				return new byte[] { b };
			}
			int num = a.Length;
			byte[] array = new byte[num + 1];
			Array.Copy(a, 0, array, 1, num);
			array[0] = b;
			return array;
		}

		// Token: 0x060032F1 RID: 13041 RVA: 0x0011775C File Offset: 0x0011675C
		public static short[] Prepend(short[] a, short b)
		{
			if (a == null)
			{
				return new short[] { b };
			}
			int num = a.Length;
			short[] array = new short[num + 1];
			Array.Copy(a, 0, array, 1, num);
			array[0] = b;
			return array;
		}

		// Token: 0x060032F2 RID: 13042 RVA: 0x00117798 File Offset: 0x00116798
		public static int[] Prepend(int[] a, int b)
		{
			if (a == null)
			{
				return new int[] { b };
			}
			int num = a.Length;
			int[] array = new int[num + 1];
			Array.Copy(a, 0, array, 1, num);
			array[0] = b;
			return array;
		}

		// Token: 0x060032F3 RID: 13043 RVA: 0x001177D4 File Offset: 0x001167D4
		public static byte[] Reverse(byte[] a)
		{
			if (a == null)
			{
				return null;
			}
			int num = 0;
			int num2 = a.Length;
			byte[] array = new byte[num2];
			while (--num2 >= 0)
			{
				array[num2] = a[num++];
			}
			return array;
		}

		// Token: 0x060032F4 RID: 13044 RVA: 0x00117808 File Offset: 0x00116808
		public static int[] Reverse(int[] a)
		{
			if (a == null)
			{
				return null;
			}
			int num = 0;
			int num2 = a.Length;
			int[] array = new int[num2];
			while (--num2 >= 0)
			{
				array[num2] = a[num++];
			}
			return array;
		}
	}
}
