using System;

namespace System.Web.Helpers
{
	/// <summary>Excludes fields of the Request object from being checked for potentially unsafe HTML markup and client script.</summary>
	// Token: 0x02000065 RID: 101
	[Obsolete("Use System.Web.HttpRequest.Unvalidated instead.")]
	public static class Validation
	{
		/// <summary>Returns all values from the Request object (including form fields, cookies, and the query string) without checking them first for HTML markup and client script.</summary>
		/// <returns>An object that contains unvalidated versions of the form, cookie, and query-string values.</returns>
		/// <param name="request">The <see cref="T:System.Web.HttpRequest" /> object that contains values to exclude from validation.</param>
		// Token: 0x06000278 RID: 632 RVA: 0x00009BA6 File Offset: 0x00007DA6
		public static UnvalidatedRequestValues Unvalidated(this HttpRequestBase request)
		{
			return Validation.Unvalidated((HttpRequest)null);
		}

		/// <summary>Returns a version of form values, cookies, and query-string variables without checking them first for HTML markup and client script.</summary>
		/// <returns>An object that contains unvalidated versions of the form and query-string values.</returns>
		/// <param name="request">The <see cref="T:System.Web.HttpRequest" /> object that contains values to exclude from request validation.</param>
		// Token: 0x06000279 RID: 633 RVA: 0x00009BB0 File Offset: 0x00007DB0
		public static UnvalidatedRequestValues Unvalidated(this HttpRequest request)
		{
			HttpContext httpContext = HttpContext.Current;
			return new UnvalidatedRequestValues(new HttpRequestWrapper(httpContext.Request));
		}

		/// <summary>Returns the specified value from the Request object without checking it first for HTML markup and client script.</summary>
		/// <returns>A string that contains unvalidated text from the specified field, cookie, or query-string value.</returns>
		/// <param name="request">The <see cref="T:System.Web.HttpRequestBase" /> object that contains values to exclude from validation.</param>
		/// <param name="key">The name of the field to exclude from validation. <paramref name="key" /> can refer to a form field, to a cookie, or to the query-string variable.</param>
		// Token: 0x0600027A RID: 634 RVA: 0x00009BD3 File Offset: 0x00007DD3
		public static string Unvalidated(this HttpRequestBase request, string key)
		{
			return request.Unvalidated()[key];
		}

		/// <summary>Returns a value from the specified form field, cookie, or query-string variable without checking it first for HTML markup and client script.</summary>
		/// <returns>A string that contains unvalidated text from the specified field, cookie, or query-string value.</returns>
		/// <param name="request">The <see cref="T:System.Web.HttpRequest" /> object that contains values to exclude from validation.</param>
		/// <param name="key">The name of the field to exclude from validation. <paramref name="key" /> can refer to a form field, to a cookie, or to the query-string variable.</param>
		// Token: 0x0600027B RID: 635 RVA: 0x00009BE1 File Offset: 0x00007DE1
		public static string Unvalidated(this HttpRequest request, string key)
		{
			return request.Unvalidated()[key];
		}
	}
}
