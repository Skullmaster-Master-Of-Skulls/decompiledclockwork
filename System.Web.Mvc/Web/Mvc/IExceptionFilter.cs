using System;

namespace System.Web.Mvc
{
	/// <summary>Defines the methods that are required for an exception filter.</summary>
	// Token: 0x02000100 RID: 256
	public interface IExceptionFilter
	{
		/// <summary>Called when an exception occurs.</summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x0600068D RID: 1677
		void OnException(ExceptionContext filterContext);
	}
}
