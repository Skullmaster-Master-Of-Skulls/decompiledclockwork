using System;

namespace System.Web.Mvc
{
	/// <summary>Defines the methods that are used in an action filter.</summary>
	// Token: 0x020000F1 RID: 241
	public interface IActionFilter
	{
		/// <summary>Called before an action method executes.</summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x06000640 RID: 1600
		void OnActionExecuting(ActionExecutingContext filterContext);

		/// <summary>Called after the action method executes.</summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x06000641 RID: 1601
		void OnActionExecuted(ActionExecutedContext filterContext);
	}
}
