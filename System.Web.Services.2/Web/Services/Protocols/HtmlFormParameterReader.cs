using System;

namespace System.Web.Services.Protocols
{
	/// <summary>Reads incoming request parameters for Web services implemented using HTTP, with name-value pairs encoded like an HTML form rather than as a SOAP message.</summary>
	// Token: 0x020000D2 RID: 210
	public class HtmlFormParameterReader : ValueCollectionParameterReader
	{
		/// <summary>Reads name-value pairs into Web method parameter values.</summary>
		/// <param name="request">An <see cref="T:System.Web.HttpRequest" /> object containing HTML name-value pairs encoded in the body of an HTTP request.</param>
		/// <returns>An array of objects contain the name-value pairs.</returns>
		// Token: 0x0600075D RID: 1885 RVA: 0x0003872B File Offset: 0x0003692B
		public override object[] Read(HttpRequest request)
		{
			if (!ContentType.MatchesBase(request.ContentType, "application/x-www-form-urlencoded"))
			{
				return null;
			}
			return base.Read(request.Form);
		}

		// Token: 0x040004EB RID: 1259
		internal const string MimeType = "application/x-www-form-urlencoded";
	}
}
