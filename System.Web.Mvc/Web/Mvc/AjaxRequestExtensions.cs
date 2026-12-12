using System;

namespace System.Web.Mvc
{
	/// <summary>Represents a class that extends the <see cref="T:System.Web.HttpRequestBase" /> class by adding the ability to determine whether an HTTP request is an AJAX request.</summary>
	// Token: 0x02000182 RID: 386
	public static class AjaxRequestExtensions
	{
		/// <summary>Determines whether the specified HTTP request is an AJAX request.</summary>
		/// <returns>true if the specified HTTP request is an AJAX request; otherwise, false.</returns>
		/// <param name="request">The HTTP request.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="request" /> parameter is null (Nothing in Visual Basic).</exception>
		// Token: 0x06000A8A RID: 2698 RVA: 0x0001CE48 File Offset: 0x0001B048
		public static bool IsAjaxRequest(this HttpRequestBase request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			return request["X-Requested-With"] == "XMLHttpRequest" || (request.Headers != null && request.Headers["X-Requested-With"] == "XMLHttpRequest");
		}
	}
}
