using System;

namespace System.Web.Util
{
	/// <summary>Specifies what kind of HTTP request data to validate.</summary>
	// Token: 0x02000218 RID: 536
	public enum RequestValidationSource
	{
		/// <summary>The query string.</summary>
		// Token: 0x040017F7 RID: 6135
		QueryString,
		/// <summary>The form values.</summary>
		// Token: 0x040017F8 RID: 6136
		Form,
		/// <summary>The request cookies.</summary>
		// Token: 0x040017F9 RID: 6137
		Cookies,
		/// <summary>The uploaded file.</summary>
		// Token: 0x040017FA RID: 6138
		Files,
		/// <summary>The raw URL. (The part of a URL after the domain.)</summary>
		// Token: 0x040017FB RID: 6139
		RawUrl,
		/// <summary>The virtual path.</summary>
		// Token: 0x040017FC RID: 6140
		Path,
		/// <summary>An HTTP <see cref="P:System.Web.HttpRequest.PathInfo" /> string, which is an extension to a URL path. </summary>
		// Token: 0x040017FD RID: 6141
		PathInfo,
		/// <summary>The request headers.</summary>
		// Token: 0x040017FE RID: 6142
		Headers
	}
}
