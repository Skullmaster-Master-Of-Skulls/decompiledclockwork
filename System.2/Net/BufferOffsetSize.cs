using System;

namespace System.Net
{
	// Token: 0x02000196 RID: 406
	internal class BufferOffsetSize
	{
		// Token: 0x06000FAC RID: 4012 RVA: 0x000520A4 File Offset: 0x000502A4
		internal BufferOffsetSize(byte[] buffer, int offset, int size, bool copyBuffer)
		{
			if (copyBuffer)
			{
				byte[] array = new byte[size];
				global::System.Buffer.BlockCopy(buffer, offset, array, 0, size);
				offset = 0;
				buffer = array;
			}
			this.Buffer = buffer;
			this.Offset = offset;
			this.Size = size;
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x000520E7 File Offset: 0x000502E7
		internal BufferOffsetSize(byte[] buffer, bool copyBuffer)
			: this(buffer, 0, buffer.Length, copyBuffer)
		{
		}

		// Token: 0x040012CB RID: 4811
		internal byte[] Buffer;

		// Token: 0x040012CC RID: 4812
		internal int Offset;

		// Token: 0x040012CD RID: 4813
		internal int Size;
	}
}
