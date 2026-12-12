using System;
using System.IO;

namespace Microsoft.Web.Services3
{
	// Token: 0x0200004F RID: 79
	internal class StreamHelper
	{
		// Token: 0x060002F1 RID: 753 RVA: 0x0000BBDD File Offset: 0x0000ABDD
		private StreamHelper()
		{
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000BBE5 File Offset: 0x0000ABE5
		internal static void BinaryCopy(Stream from, Stream to)
		{
			StreamHelper.BinaryCopy(from, to, 512);
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000BBF4 File Offset: 0x0000ABF4
		internal static void BinaryCopy(Stream from, Stream to, int bufferSize)
		{
			byte[] array = new byte[bufferSize];
			int num;
			while ((num = from.Read(array, 0, array.Length)) > 0)
			{
				to.Write(array, 0, num);
			}
		}

		// Token: 0x040003CD RID: 973
		internal const int DefaultBufferSize = 512;
	}
}
