using System;
using System.IO;
using System.Net;
using System.Text;

namespace System.Web.Services.Protocols
{
	/// <summary>Writes outgoing request parameters for Web services implemented using HTTP with name-value pairs encoded like an HTML form rather than as a SOAP message.</summary>
	// Token: 0x020000D3 RID: 211
	public class HtmlFormParameterWriter : UrlEncodedParameterWriter
	{
		/// <summary>Gets a value that indicates whether Web method parameter values are serialized to the outgoing HTTP request body.</summary>
		/// <returns>
		///     <see langword="true" /> to indicate that the Web method parameters are serialized. This property always returns <see langword="true" />.</returns>
		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x0600075F RID: 1887 RVA: 0x0002DE54 File Offset: 0x0002C054
		public override bool UsesWriteRequest
		{
			get
			{
				return true;
			}
		}

		/// <summary>Initializes the outgoing HTTP request. </summary>
		/// <param name="request">The outgoing request.</param>
		/// <param name="values">The Web method parameter values.</param>
		// Token: 0x06000760 RID: 1888 RVA: 0x00038755 File Offset: 0x00036955
		public override void InitializeRequest(WebRequest request, object[] values)
		{
			request.ContentType = ContentType.Compose("application/x-www-form-urlencoded", this.RequestEncoding);
		}

		/// <summary>Serializes Web method parameter values into a stream representing the outgoing HTTP request body.</summary>
		/// <param name="requestStream">An input stream for the outgoing HTTP request's body.</param>
		/// <param name="values">The Web method parameter values.</param>
		// Token: 0x06000761 RID: 1889 RVA: 0x00038770 File Offset: 0x00036970
		public override void WriteRequest(Stream requestStream, object[] values)
		{
			if (values.Length == 0)
			{
				return;
			}
			TextWriter textWriter = new StreamWriter(requestStream, new ASCIIEncoding());
			base.Encode(textWriter, values);
			textWriter.Flush();
		}
	}
}
