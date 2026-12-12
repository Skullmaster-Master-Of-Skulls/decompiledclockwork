using System;

namespace System.Net
{
	// Token: 0x02000220 RID: 544
	internal class BufferAsyncResult : LazyAsyncResult
	{
		// Token: 0x060013FD RID: 5117 RVA: 0x0006A547 File Offset: 0x00068747
		public BufferAsyncResult(object asyncObject, BufferOffsetSize[] buffers, object asyncState, AsyncCallback asyncCallback)
			: base(asyncObject, asyncState, asyncCallback)
		{
			this.Buffers = buffers;
			this.IsWrite = true;
		}

		// Token: 0x060013FE RID: 5118 RVA: 0x0006A561 File Offset: 0x00068761
		public BufferAsyncResult(object asyncObject, byte[] buffer, int offset, int count, object asyncState, AsyncCallback asyncCallback)
			: this(asyncObject, buffer, offset, count, false, asyncState, asyncCallback)
		{
		}

		// Token: 0x060013FF RID: 5119 RVA: 0x0006A573 File Offset: 0x00068773
		public BufferAsyncResult(object asyncObject, byte[] buffer, int offset, int count, bool isWrite, object asyncState, AsyncCallback asyncCallback)
			: base(asyncObject, asyncState, asyncCallback)
		{
			this.Buffer = buffer;
			this.Offset = offset;
			this.Count = count;
			this.IsWrite = isWrite;
		}

		// Token: 0x040015F3 RID: 5619
		public byte[] Buffer;

		// Token: 0x040015F4 RID: 5620
		public BufferOffsetSize[] Buffers;

		// Token: 0x040015F5 RID: 5621
		public int Offset;

		// Token: 0x040015F6 RID: 5622
		public int Count;

		// Token: 0x040015F7 RID: 5623
		public bool IsWrite;
	}
}
