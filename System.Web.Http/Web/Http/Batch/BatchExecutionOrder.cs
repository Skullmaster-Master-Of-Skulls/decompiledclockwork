using System;

namespace System.Web.Http.Batch
{
	/// <summary> Defines the order of execution for batch requests. </summary>
	// Token: 0x02000021 RID: 33
	public enum BatchExecutionOrder
	{
		/// <summary> Executes the batch requests sequentially. </summary>
		// Token: 0x0400003A RID: 58
		Sequential,
		/// <summary> Executes the batch requests non-sequentially. </summary>
		// Token: 0x0400003B RID: 59
		NonSequential
	}
}
