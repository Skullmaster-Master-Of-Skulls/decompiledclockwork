using System;

namespace System.Web.Services.Protocols
{
	/// <summary>Reads incoming request parameters for Web services implemented using HTTP with name-value pairs encoded in the URL's query string rather than as a SOAP message.</summary>
	// Token: 0x02000121 RID: 289
	public class UrlParameterReader : ValueCollectionParameterReader
	{
		/// <summary>Reads name/value pairs encoded in the query string of an HTTP request into Web method parameter values.</summary>
		/// <param name="request">A <see cref="T:System.Net.WebResponse" /> objectcontaining HTML URL-encoded name/value pairs.</param>
		/// <returns>An array of name/value pairs.</returns>
		// Token: 0x060009D8 RID: 2520 RVA: 0x00044354 File Offset: 0x00042554
		public override object[] Read(HttpRequest request)
		{
			return base.Read(request.QueryString);
		}
	}
}
