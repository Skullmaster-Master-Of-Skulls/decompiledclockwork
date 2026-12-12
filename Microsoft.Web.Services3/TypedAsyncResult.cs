using System;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000056 RID: 86
	internal abstract class TypedAsyncResult<T> : AsyncResult
	{
		// Token: 0x06000316 RID: 790 RVA: 0x0000C1E6 File Offset: 0x0000B1E6
		public TypedAsyncResult(AsyncCallback callback, object state)
			: base(callback, state)
		{
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000317 RID: 791 RVA: 0x0000C1F0 File Offset: 0x0000B1F0
		public T Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000C1F8 File Offset: 0x0000B1F8
		protected void Complete(T data, bool completedSynchronously)
		{
			this.data = data;
			base.Complete(completedSynchronously);
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000C208 File Offset: 0x0000B208
		public new static T End(IAsyncResult result)
		{
			if (result == null)
			{
				throw new ArgumentNullException("result");
			}
			TypedAsyncResult<T> typedAsyncResult = result as TypedAsyncResult<T>;
			if (typedAsyncResult == null)
			{
				throw new ArgumentException(SR.GetString("WSE848", new object[] { "TypedAsyncResult" }), "result");
			}
			AsyncResult.End(typedAsyncResult);
			return typedAsyncResult.Data;
		}

		// Token: 0x040003DB RID: 987
		private T data;
	}
}
