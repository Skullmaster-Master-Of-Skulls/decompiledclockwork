using System;

namespace System.Web
{
	/// <summary>Represents the method that handles post-cache substitution.</summary>
	/// <param name="context">The <see cref="T:System.Web.HttpContext" /> that contains the HTTP request information for the page with the control that requires post-cache substitution.</param>
	/// <returns>The content inserted into the cached response before being sent to the client. </returns>
	// Token: 0x020000AF RID: 175
	// (Invoke) Token: 0x06000B27 RID: 2855
	public delegate string HttpResponseSubstitutionCallback(HttpContext context);
}
