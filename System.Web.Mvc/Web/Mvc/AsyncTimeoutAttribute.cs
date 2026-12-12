using System;
using System.Web.Mvc.Async;

namespace System.Web.Mvc
{
	/// <summary>Represents an attribute that is used to set the timeout value, in milliseconds, for an asynchronous method.</summary>
	// Token: 0x020000F4 RID: 244
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
	public class AsyncTimeoutAttribute : ActionFilterAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.AsyncTimeoutAttribute" /> class.</summary>
		/// <param name="duration">The timeout value, in milliseconds.</param>
		// Token: 0x06000649 RID: 1609 RVA: 0x00011E05 File Offset: 0x00010005
		public AsyncTimeoutAttribute(int duration)
		{
			if (duration < -1)
			{
				throw Error.AsyncCommon_InvalidTimeout("duration");
			}
			this.Duration = duration;
		}

		/// <summary>Gets the timeout duration, in milliseconds.</summary>
		/// <returns>The timeout duration, in milliseconds.</returns>
		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x00011E23 File Offset: 0x00010023
		// (set) Token: 0x0600064B RID: 1611 RVA: 0x00011E2B File Offset: 0x0001002B
		public int Duration { get; private set; }

		/// <summary>Called by ASP.NET before the asynchronous action method executes.</summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x0600064C RID: 1612 RVA: 0x00011E34 File Offset: 0x00010034
		public override void OnActionExecuting(ActionExecutingContext filterContext)
		{
			if (filterContext == null)
			{
				throw new ArgumentNullException("filterContext");
			}
			IAsyncManagerContainer asyncManagerContainer = filterContext.Controller as IAsyncManagerContainer;
			if (asyncManagerContainer == null)
			{
				throw Error.AsyncCommon_ControllerMustImplementIAsyncManagerContainer(filterContext.Controller.GetType());
			}
			asyncManagerContainer.AsyncManager.Timeout = this.Duration;
			base.OnActionExecuting(filterContext);
		}
	}
}
