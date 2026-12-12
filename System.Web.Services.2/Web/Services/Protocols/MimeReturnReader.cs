using System;
using System.IO;
using System.Net;

namespace System.Web.Services.Protocols
{
	/// <summary>Provides a common base implementation for readers of incoming response return values for Web service clients implemented using HTTP but without SOAP.</summary>
	// Token: 0x020000E8 RID: 232
	public abstract class MimeReturnReader : MimeFormatter
	{
		/// <summary>When overridden in a derived class, deserializes an HTTP response into a Web method return value.</summary>
		/// <param name="response">A <see cref="T:System.Net.WebResponse" /> object containing the output message for an operation.</param>
		/// <param name="responseStream">A <see cref="T:System.IO.Stream" /> whose content is the body of the HTTP response represented by the <see cref="T:System.Net.WebResponse" /> parameter.</param>
		/// <returns>An HTTP response deserialized into a Web method return value.</returns>
		// Token: 0x060007D7 RID: 2007
		public abstract object Read(WebResponse response, Stream responseStream);
	}
}
