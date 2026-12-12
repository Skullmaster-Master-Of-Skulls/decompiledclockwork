using System;

namespace System.Web.Instrumentation
{
	/// <summary>Provides methods that are called before and after a view engine renders output.</summary>
	// Token: 0x020001B3 RID: 435
	public abstract class PageExecutionListener
	{
		/// <summary>Called by a view engine before it renders the output for the specified context.</summary>
		/// <param name="context">The page execution context.</param>
		// Token: 0x06001678 RID: 5752
		public abstract void BeginContext(PageExecutionContext context);

		/// <summary>Called by a view engine after it renders the output for the specified context.</summary>
		/// <param name="context">The page execution context.</param>
		// Token: 0x06001679 RID: 5753
		public abstract void EndContext(PageExecutionContext context);
	}
}
