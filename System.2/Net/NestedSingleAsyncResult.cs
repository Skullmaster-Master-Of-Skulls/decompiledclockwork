using System;

namespace System.Net
{
	// Token: 0x020001CA RID: 458
	internal class NestedSingleAsyncResult : LazyAsyncResult
	{
		// Token: 0x0600121C RID: 4636 RVA: 0x00060BCA File Offset: 0x0005EDCA
		internal NestedSingleAsyncResult(object asyncObject, object asyncState, AsyncCallback asyncCallback, object result)
			: base(asyncObject, asyncState, asyncCallback, result)
		{
		}

		// Token: 0x0600121D RID: 4637 RVA: 0x00060BD7 File Offset: 0x0005EDD7
		internal NestedSingleAsyncResult(object asyncObject, object asyncState, AsyncCallback asyncCallback, byte[] buffer, int offset, int size)
			: base(asyncObject, asyncState, asyncCallback)
		{
			this.Buffer = buffer;
			this.Offset = offset;
			this.Size = size;
		}

		// Token: 0x04001470 RID: 5232
		internal byte[] Buffer;

		// Token: 0x04001471 RID: 5233
		internal int Offset;

		// Token: 0x04001472 RID: 5234
		internal int Size;
	}
}
