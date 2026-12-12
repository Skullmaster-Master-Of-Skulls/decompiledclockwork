using System;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000057 RID: 87
	internal class TypedCompletedAsyncResult<T> : TypedAsyncResult<T>
	{
		// Token: 0x0600031A RID: 794 RVA: 0x0000C25E File Offset: 0x0000B25E
		public TypedCompletedAsyncResult(T data, AsyncCallback callback, object state)
			: base(callback, state)
		{
			base.Complete(data, true);
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0000C270 File Offset: 0x0000B270
		public new static T End(IAsyncResult result)
		{
			TypedCompletedAsyncResult<T> typedCompletedAsyncResult = result as TypedCompletedAsyncResult<T>;
			if (typedCompletedAsyncResult == null)
			{
				throw new ArgumentException(SR.GetString("WSE848", new object[] { "TypedCompletedAsyncResult" }), "result");
			}
			return TypedAsyncResult<T>.End(typedCompletedAsyncResult);
		}
	}
}
