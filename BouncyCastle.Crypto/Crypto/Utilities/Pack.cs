using System;

namespace Org.BouncyCastle.Crypto.Utilities
{
	// Token: 0x020004B1 RID: 1201
	internal sealed class Pack
	{
		// Token: 0x060020AE RID: 8366 RVA: 0x000AB4F8 File Offset: 0x000AA4F8
		private Pack()
		{
		}

		// Token: 0x060020AF RID: 8367 RVA: 0x000AB50C File Offset: 0x000AA50C
		internal static void UInt16_To_BE(ushort n, byte[] bs)
		{
			bs[0] = (byte)(n >> 8);
			bs[1] = (byte)n;
		}

		// Token: 0x060020B0 RID: 8368 RVA: 0x000AB528 File Offset: 0x000AA528
		internal static void UInt16_To_BE(ushort n, byte[] bs, int off)
		{
			bs[off] = (byte)(n >> 8);
			bs[off + 1] = (byte)n;
		}

		// Token: 0x060020B1 RID: 8369 RVA: 0x000AB544 File Offset: 0x000AA544
		internal static ushort BE_To_UInt16(byte[] bs)
		{
			uint num = (uint)(((int)bs[0] << 8) | (int)bs[1]);
			return (ushort)num;
		}

		// Token: 0x060020B2 RID: 8370 RVA: 0x000AB560 File Offset: 0x000AA560
		internal static ushort BE_To_UInt16(byte[] bs, int off)
		{
			uint num = (uint)(((int)bs[off] << 8) | (int)bs[off + 1]);
			return (ushort)num;
		}

		// Token: 0x060020B3 RID: 8371 RVA: 0x000AB57C File Offset: 0x000AA57C
		internal static byte[] UInt32_To_BE(uint n)
		{
			byte[] array = new byte[4];
			Pack.UInt32_To_BE(n, array, 0);
			return array;
		}

		// Token: 0x060020B4 RID: 8372 RVA: 0x000AB59C File Offset: 0x000AA59C
		internal static void UInt32_To_BE(uint n, byte[] bs)
		{
			bs[0] = (byte)(n >> 24);
			bs[1] = (byte)(n >> 16);
			bs[2] = (byte)(n >> 8);
			bs[3] = (byte)n;
		}

		// Token: 0x060020B5 RID: 8373 RVA: 0x000AB5C8 File Offset: 0x000AA5C8
		internal static void UInt32_To_BE(uint n, byte[] bs, int off)
		{
			bs[off] = (byte)(n >> 24);
			bs[off + 1] = (byte)(n >> 16);
			bs[off + 2] = (byte)(n >> 8);
			bs[off + 3] = (byte)n;
		}

		// Token: 0x060020B6 RID: 8374 RVA: 0x000AB5F8 File Offset: 0x000AA5F8
		internal static byte[] UInt32_To_BE(uint[] ns)
		{
			byte[] array = new byte[4 * ns.Length];
			Pack.UInt32_To_BE(ns, array, 0);
			return array;
		}

		// Token: 0x060020B7 RID: 8375 RVA: 0x000AB61C File Offset: 0x000AA61C
		internal static void UInt32_To_BE(uint[] ns, byte[] bs, int off)
		{
			for (int i = 0; i < ns.Length; i++)
			{
				Pack.UInt32_To_BE(ns[i], bs, off);
				off += 4;
			}
		}

		// Token: 0x060020B8 RID: 8376 RVA: 0x000AB648 File Offset: 0x000AA648
		internal static uint BE_To_UInt32(byte[] bs)
		{
			return (uint)(((int)bs[0] << 24) | ((int)bs[1] << 16) | ((int)bs[2] << 8) | (int)bs[3]);
		}

		// Token: 0x060020B9 RID: 8377 RVA: 0x000AB66C File Offset: 0x000AA66C
		internal static uint BE_To_UInt32(byte[] bs, int off)
		{
			return (uint)(((int)bs[off] << 24) | ((int)bs[off + 1] << 16) | ((int)bs[off + 2] << 8) | (int)bs[off + 3]);
		}

		// Token: 0x060020BA RID: 8378 RVA: 0x000AB698 File Offset: 0x000AA698
		internal static void BE_To_UInt32(byte[] bs, int off, uint[] ns)
		{
			for (int i = 0; i < ns.Length; i++)
			{
				ns[i] = Pack.BE_To_UInt32(bs, off);
				off += 4;
			}
		}

		// Token: 0x060020BB RID: 8379 RVA: 0x000AB6C4 File Offset: 0x000AA6C4
		internal static byte[] UInt64_To_BE(ulong n)
		{
			byte[] array = new byte[8];
			Pack.UInt64_To_BE(n, array, 0);
			return array;
		}

		// Token: 0x060020BC RID: 8380 RVA: 0x000AB6E4 File Offset: 0x000AA6E4
		internal static void UInt64_To_BE(ulong n, byte[] bs)
		{
			Pack.UInt32_To_BE((uint)(n >> 32), bs);
			Pack.UInt32_To_BE((uint)n, bs, 4);
		}

		// Token: 0x060020BD RID: 8381 RVA: 0x000AB708 File Offset: 0x000AA708
		internal static void UInt64_To_BE(ulong n, byte[] bs, int off)
		{
			Pack.UInt32_To_BE((uint)(n >> 32), bs, off);
			Pack.UInt32_To_BE((uint)n, bs, off + 4);
		}

		// Token: 0x060020BE RID: 8382 RVA: 0x000AB72C File Offset: 0x000AA72C
		internal static byte[] UInt64_To_BE(ulong[] ns)
		{
			byte[] array = new byte[8 * ns.Length];
			Pack.UInt64_To_BE(ns, array, 0);
			return array;
		}

		// Token: 0x060020BF RID: 8383 RVA: 0x000AB750 File Offset: 0x000AA750
		internal static void UInt64_To_BE(ulong[] ns, byte[] bs, int off)
		{
			for (int i = 0; i < ns.Length; i++)
			{
				Pack.UInt64_To_BE(ns[i], bs, off);
				off += 8;
			}
		}

		// Token: 0x060020C0 RID: 8384 RVA: 0x000AB77C File Offset: 0x000AA77C
		internal static ulong BE_To_UInt64(byte[] bs)
		{
			uint num = Pack.BE_To_UInt32(bs);
			uint num2 = Pack.BE_To_UInt32(bs, 4);
			return ((ulong)num << 32) | (ulong)num2;
		}

		// Token: 0x060020C1 RID: 8385 RVA: 0x000AB7A0 File Offset: 0x000AA7A0
		internal static ulong BE_To_UInt64(byte[] bs, int off)
		{
			uint num = Pack.BE_To_UInt32(bs, off);
			uint num2 = Pack.BE_To_UInt32(bs, off + 4);
			return ((ulong)num << 32) | (ulong)num2;
		}

		// Token: 0x060020C2 RID: 8386 RVA: 0x000AB7C8 File Offset: 0x000AA7C8
		internal static void BE_To_UInt64(byte[] bs, int off, ulong[] ns)
		{
			for (int i = 0; i < ns.Length; i++)
			{
				ns[i] = Pack.BE_To_UInt64(bs, off);
				off += 8;
			}
		}

		// Token: 0x060020C3 RID: 8387 RVA: 0x000AB7F4 File Offset: 0x000AA7F4
		internal static void UInt16_To_LE(ushort n, byte[] bs)
		{
			bs[0] = (byte)n;
			bs[1] = (byte)(n >> 8);
		}

		// Token: 0x060020C4 RID: 8388 RVA: 0x000AB810 File Offset: 0x000AA810
		internal static void UInt16_To_LE(ushort n, byte[] bs, int off)
		{
			bs[off] = (byte)n;
			bs[off + 1] = (byte)(n >> 8);
		}

		// Token: 0x060020C5 RID: 8389 RVA: 0x000AB82C File Offset: 0x000AA82C
		internal static ushort LE_To_UInt16(byte[] bs)
		{
			uint num = (uint)((int)bs[0] | ((int)bs[1] << 8));
			return (ushort)num;
		}

		// Token: 0x060020C6 RID: 8390 RVA: 0x000AB848 File Offset: 0x000AA848
		internal static ushort LE_To_UInt16(byte[] bs, int off)
		{
			uint num = (uint)((int)bs[off] | ((int)bs[off + 1] << 8));
			return (ushort)num;
		}

		// Token: 0x060020C7 RID: 8391 RVA: 0x000AB864 File Offset: 0x000AA864
		internal static byte[] UInt32_To_LE(uint n)
		{
			byte[] array = new byte[4];
			Pack.UInt32_To_LE(n, array, 0);
			return array;
		}

		// Token: 0x060020C8 RID: 8392 RVA: 0x000AB884 File Offset: 0x000AA884
		internal static void UInt32_To_LE(uint n, byte[] bs)
		{
			bs[0] = (byte)n;
			bs[1] = (byte)(n >> 8);
			bs[2] = (byte)(n >> 16);
			bs[3] = (byte)(n >> 24);
		}

		// Token: 0x060020C9 RID: 8393 RVA: 0x000AB8B0 File Offset: 0x000AA8B0
		internal static void UInt32_To_LE(uint n, byte[] bs, int off)
		{
			bs[off] = (byte)n;
			bs[off + 1] = (byte)(n >> 8);
			bs[off + 2] = (byte)(n >> 16);
			bs[off + 3] = (byte)(n >> 24);
		}

		// Token: 0x060020CA RID: 8394 RVA: 0x000AB8E0 File Offset: 0x000AA8E0
		internal static byte[] UInt32_To_LE(uint[] ns)
		{
			byte[] array = new byte[4 * ns.Length];
			Pack.UInt32_To_LE(ns, array, 0);
			return array;
		}

		// Token: 0x060020CB RID: 8395 RVA: 0x000AB904 File Offset: 0x000AA904
		internal static void UInt32_To_LE(uint[] ns, byte[] bs, int off)
		{
			for (int i = 0; i < ns.Length; i++)
			{
				Pack.UInt32_To_LE(ns[i], bs, off);
				off += 4;
			}
		}

		// Token: 0x060020CC RID: 8396 RVA: 0x000AB930 File Offset: 0x000AA930
		internal static uint LE_To_UInt32(byte[] bs)
		{
			return (uint)((int)bs[0] | ((int)bs[1] << 8) | ((int)bs[2] << 16) | ((int)bs[3] << 24));
		}

		// Token: 0x060020CD RID: 8397 RVA: 0x000AB954 File Offset: 0x000AA954
		internal static uint LE_To_UInt32(byte[] bs, int off)
		{
			return (uint)((int)bs[off] | ((int)bs[off + 1] << 8) | ((int)bs[off + 2] << 16) | ((int)bs[off + 3] << 24));
		}

		// Token: 0x060020CE RID: 8398 RVA: 0x000AB980 File Offset: 0x000AA980
		internal static void LE_To_UInt32(byte[] bs, int off, uint[] ns)
		{
			for (int i = 0; i < ns.Length; i++)
			{
				ns[i] = Pack.LE_To_UInt32(bs, off);
				off += 4;
			}
		}

		// Token: 0x060020CF RID: 8399 RVA: 0x000AB9AC File Offset: 0x000AA9AC
		internal static void LE_To_UInt32(byte[] bs, int bOff, uint[] ns, int nOff, int count)
		{
			for (int i = 0; i < count; i++)
			{
				ns[nOff + i] = Pack.LE_To_UInt32(bs, bOff);
				bOff += 4;
			}
		}

		// Token: 0x060020D0 RID: 8400 RVA: 0x000AB9D8 File Offset: 0x000AA9D8
		internal static byte[] UInt64_To_LE(ulong n)
		{
			byte[] array = new byte[8];
			Pack.UInt64_To_LE(n, array, 0);
			return array;
		}

		// Token: 0x060020D1 RID: 8401 RVA: 0x000AB9F8 File Offset: 0x000AA9F8
		internal static void UInt64_To_LE(ulong n, byte[] bs)
		{
			Pack.UInt32_To_LE((uint)n, bs);
			Pack.UInt32_To_LE((uint)(n >> 32), bs, 4);
		}

		// Token: 0x060020D2 RID: 8402 RVA: 0x000ABA1C File Offset: 0x000AAA1C
		internal static void UInt64_To_LE(ulong n, byte[] bs, int off)
		{
			Pack.UInt32_To_LE((uint)n, bs, off);
			Pack.UInt32_To_LE((uint)(n >> 32), bs, off + 4);
		}

		// Token: 0x060020D3 RID: 8403 RVA: 0x000ABA40 File Offset: 0x000AAA40
		internal static ulong LE_To_UInt64(byte[] bs)
		{
			uint num = Pack.LE_To_UInt32(bs);
			uint num2 = Pack.LE_To_UInt32(bs, 4);
			return ((ulong)num2 << 32) | (ulong)num;
		}

		// Token: 0x060020D4 RID: 8404 RVA: 0x000ABA64 File Offset: 0x000AAA64
		internal static ulong LE_To_UInt64(byte[] bs, int off)
		{
			uint num = Pack.LE_To_UInt32(bs, off);
			uint num2 = Pack.LE_To_UInt32(bs, off + 4);
			return ((ulong)num2 << 32) | (ulong)num;
		}
	}
}
