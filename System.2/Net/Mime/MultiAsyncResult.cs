using System;
using System.Threading;

namespace System.Net.Mime
{
	// Token: 0x0200024E RID: 590
	internal class MultiAsyncResult : LazyAsyncResult
	{
		// Token: 0x06001654 RID: 5716 RVA: 0x00073C58 File Offset: 0x00071E58
		internal MultiAsyncResult(object context, AsyncCallback callback, object state)
			: base(context, state, callback)
		{
			this.context = context;
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06001655 RID: 5717 RVA: 0x00073C6A File Offset: 0x00071E6A
		internal object Context
		{
			get
			{
				return this.context;
			}
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x00073C72 File Offset: 0x00071E72
		internal void Enter()
		{
			this.Increment();
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x00073C7A File Offset: 0x00071E7A
		internal void Leave()
		{
			this.Decrement();
		}

		// Token: 0x06001658 RID: 5720 RVA: 0x00073C82 File Offset: 0x00071E82
		internal void Leave(object result)
		{
			base.Result = result;
			this.Decrement();
		}

		// Token: 0x06001659 RID: 5721 RVA: 0x00073C91 File Offset: 0x00071E91
		private void Decrement()
		{
			if (Interlocked.Decrement(ref this.outstanding) == -1)
			{
				base.InvokeCallback(base.Result);
			}
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x00073CAD File Offset: 0x00071EAD
		private void Increment()
		{
			Interlocked.Increment(ref this.outstanding);
		}

		// Token: 0x0600165B RID: 5723 RVA: 0x00073CBB File Offset: 0x00071EBB
		internal void CompleteSequence()
		{
			this.Decrement();
		}

		// Token: 0x0600165C RID: 5724 RVA: 0x00073CC4 File Offset: 0x00071EC4
		internal static object End(IAsyncResult result)
		{
			MultiAsyncResult multiAsyncResult = (MultiAsyncResult)result;
			multiAsyncResult.InternalWaitForCompletion();
			return multiAsyncResult.Result;
		}

		// Token: 0x04001725 RID: 5925
		private int outstanding;

		// Token: 0x04001726 RID: 5926
		private object context;
	}
}
