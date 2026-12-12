using System;

namespace System.Net
{
	// Token: 0x020001C9 RID: 457
	internal class NestedMultipleAsyncResult : LazyAsyncResult
	{
		// Token: 0x0600121B RID: 4635 RVA: 0x00060B78 File Offset: 0x0005ED78
		internal NestedMultipleAsyncResult(object asyncObject, object asyncState, AsyncCallback asyncCallback, BufferOffsetSize[] buffers)
			: base(asyncObject, asyncState, asyncCallback)
		{
			this.Buffers = buffers;
			this.Size = 0;
			for (int i = 0; i < this.Buffers.Length; i++)
			{
				this.Size += this.Buffers[i].Size;
			}
		}

		// Token: 0x0400146E RID: 5230
		internal BufferOffsetSize[] Buffers;

		// Token: 0x0400146F RID: 5231
		internal int Size;
	}
}
