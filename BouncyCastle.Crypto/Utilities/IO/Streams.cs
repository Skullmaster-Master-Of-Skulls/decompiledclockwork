using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.IO
{
	// Token: 0x02000638 RID: 1592
	public sealed class Streams
	{
		// Token: 0x06003208 RID: 12808 RVA: 0x0010D36C File Offset: 0x0010C36C
		private Streams()
		{
		}

		// Token: 0x06003209 RID: 12809 RVA: 0x0010D380 File Offset: 0x0010C380
		public static void Drain(Stream inStr)
		{
			byte[] array = new byte[512];
			while (inStr.Read(array, 0, array.Length) > 0)
			{
			}
		}

		// Token: 0x0600320A RID: 12810 RVA: 0x0010D3A8 File Offset: 0x0010C3A8
		public static byte[] ReadAll(Stream inStr)
		{
			MemoryStream memoryStream = new MemoryStream();
			Streams.PipeAll(inStr, memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x0600320B RID: 12811 RVA: 0x0010D3C8 File Offset: 0x0010C3C8
		public static byte[] ReadAllLimited(Stream inStr, int limit)
		{
			MemoryStream memoryStream = new MemoryStream();
			Streams.PipeAllLimited(inStr, (long)limit, memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x0600320C RID: 12812 RVA: 0x0010D3EC File Offset: 0x0010C3EC
		public static int ReadFully(Stream inStr, byte[] buf)
		{
			return Streams.ReadFully(inStr, buf, 0, buf.Length);
		}

		// Token: 0x0600320D RID: 12813 RVA: 0x0010D404 File Offset: 0x0010C404
		public static int ReadFully(Stream inStr, byte[] buf, int off, int len)
		{
			int i;
			int num;
			for (i = 0; i < len; i += num)
			{
				num = inStr.Read(buf, off + i, len - i);
				if (num < 1)
				{
					break;
				}
			}
			return i;
		}

		// Token: 0x0600320E RID: 12814 RVA: 0x0010D430 File Offset: 0x0010C430
		public static void PipeAll(Stream inStr, Stream outStr)
		{
			byte[] array = new byte[512];
			int num;
			while ((num = inStr.Read(array, 0, array.Length)) > 0)
			{
				outStr.Write(array, 0, num);
			}
		}

		// Token: 0x0600320F RID: 12815 RVA: 0x0010D464 File Offset: 0x0010C464
		public static long PipeAllLimited(Stream inStr, long limit, Stream outStr)
		{
			byte[] array = new byte[512];
			long num = 0L;
			int num2;
			while ((num2 = inStr.Read(array, 0, array.Length)) > 0)
			{
				if (limit - num < (long)num2)
				{
					throw new StreamOverflowException("Data Overflow");
				}
				num += (long)num2;
				outStr.Write(array, 0, num2);
			}
			return num;
		}

		// Token: 0x0400184D RID: 6221
		private const int BufferSize = 512;
	}
}
