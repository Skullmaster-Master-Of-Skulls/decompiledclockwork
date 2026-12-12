using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace System.Web.Services.Protocols
{
	/// <summary>Writes out-going request parameters for Web services implemented using HTTP with name-value pairs encoded in the URL's query string rather than as a SOAP message.</summary>
	// Token: 0x02000122 RID: 290
	public class UrlParameterWriter : UrlEncodedParameterWriter
	{
		/// <summary>Writes Web method parameter values to the query string of an HTTP request.</summary>
		/// <param name="url">The HTTP request's original URL.</param>
		/// <param name="parameters">The Web method parameter values to be added to the URL, if necessary.</param>
		/// <returns>A <see cref="T:System.String" /> object that contains the query string and the parameter values.</returns>
		// Token: 0x060009DA RID: 2522 RVA: 0x00044364 File Offset: 0x00042564
		public override string GetRequestUrl(string url, object[] parameters)
		{
			if (parameters.Length == 0)
			{
				return url;
			}
			StringBuilder stringBuilder = new StringBuilder(url);
			stringBuilder.Append('?');
			TextWriter textWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
			base.Encode(textWriter, parameters);
			textWriter.Flush();
			return stringBuilder.ToString();
		}
	}
}
