using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Web.Services3.Utilities
{
	// Token: 0x02000286 RID: 646
	internal class IOHelper
	{
		// Token: 0x060012C1 RID: 4801 RVA: 0x00052EB4 File Offset: 0x00051EB4
		public static bool CompareBuffers(byte[] buf1, byte[] buf2)
		{
			if (buf1.Length != buf2.Length)
			{
				return false;
			}
			if (buf1 != buf2)
			{
				for (int i = 0; i < buf1.Length; i++)
				{
					if (buf1[i] != buf2[i])
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x00052EE8 File Offset: 0x00051EE8
		public static int BlockRead(Stream stream, byte[] buffer, int offset, int count)
		{
			int num = 0;
			do
			{
				int num2 = stream.Read(buffer, offset + num, count - num);
				if (num2 == 0)
				{
					break;
				}
				num += num2;
			}
			while (num < count);
			return num;
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x00052F14 File Offset: 0x00051F14
		public static MemoryStream ReadIntoMemoryStream(Stream stream)
		{
			List<byte[]> list = new List<byte[]>();
			int num = 0;
			int num2;
			do
			{
				byte[] array = new byte[4096];
				num2 = IOHelper.BlockRead(stream, array, 0, 4096);
				if (num2 == 0)
				{
					break;
				}
				list.Add(array);
				num += num2;
			}
			while (num2 != 0);
			if (num == 0)
			{
				return new MemoryStream();
			}
			if (list.Count == 1)
			{
				return new MemoryStream(list[0], 0, num, true, true);
			}
			byte[] array2 = new byte[num];
			int num3 = 0;
			for (int i = 0; i < list.Count; i++)
			{
				int num4 = Math.Min(list[i].Length, num);
				Buffer.BlockCopy(list[i], 0, array2, num3, num4);
				num3 += num4;
				num -= num4;
			}
			return new MemoryStream(array2, 0, array2.Length, true, true);
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x00052FD8 File Offset: 0x00051FD8
		public static void WriteStreamToStream(Stream inStream, Stream outStream, byte[] buf)
		{
			int num;
			do
			{
				num = inStream.Read(buf, 0, buf.Length);
				if (num > 0)
				{
					outStream.Write(buf, 0, num);
				}
			}
			while (num > 0);
		}

		// Token: 0x04000B34 RID: 2868
		private const int BufferLength = 4096;
	}
}
