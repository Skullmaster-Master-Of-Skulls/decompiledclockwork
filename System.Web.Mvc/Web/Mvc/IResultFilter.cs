using System;

namespace System.Web.Mvc
{
	/// <summary>Defines the methods that are required for a result filter.</summary>
	// Token: 0x020000F2 RID: 242
	public interface IResultFilter
	{
		/// <summary>Called before an action result executes.</summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x06000642 RID: 1602
		void OnResultExecuting(ResultExecutingContext filterContext);

		/// <summary>Called after an action result executes.</summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x06000643 RID: 1603
		void OnResultExecuted(ResultExecutedContext filterContext);
	}
}
