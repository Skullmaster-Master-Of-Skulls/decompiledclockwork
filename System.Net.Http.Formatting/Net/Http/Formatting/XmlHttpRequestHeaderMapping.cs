using System;
using System.Linq;
using System.Net.Http.Headers;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	/// <summary> A <see cref="T:System.Net.Http.Formatting.RequestHeaderMapping" /> that maps the X-Requested-With http header field set by AJAX XmlHttpRequest (XHR) to the media type application/json if no explicit Accept header fields are present in the request. </summary>
	// Token: 0x0200004F RID: 79
	public class XmlHttpRequestHeaderMapping : RequestHeaderMapping
	{
		/// <summary> Initializes a new instance of <see cref="T:System.Net.Http.Formatting.XmlHttpRequestHeaderMapping" /> class </summary>
		// Token: 0x060002D7 RID: 727 RVA: 0x0000A8C2 File Offset: 0x00008AC2
		public XmlHttpRequestHeaderMapping()
			: base("x-requested-with", "XMLHttpRequest", StringComparison.OrdinalIgnoreCase, true, MediaTypeConstants.ApplicationJsonMediaType)
		{
		}

		/// <summary> Returns a value indicating whether the current <see cref="T:System.Net.Http.Formatting.RequestHeaderMapping" /> instance can return a <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" /> from request. </summary>
		/// <returns> The quality of the match. A value of 0.0 signifies no match. A value of 1.0 signifies a complete match and that the request was made using XmlHttpRequest without an Accept header. </returns>
		/// <param name="request">The <see cref="T:System.Net.Http.HttpRequestMessage" /> to check.</param>
		// Token: 0x060002D8 RID: 728 RVA: 0x0000A8DC File Offset: 0x00008ADC
		public override double TryMatchMediaType(HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (request.Headers.Accept.Count == 0 || (request.Headers.Accept.Count == 1 && request.Headers.Accept.First<MediaTypeWithQualityHeaderValue>().MediaType.Equals("*/*", StringComparison.Ordinal)))
			{
				return base.TryMatchMediaType(request);
			}
			return 0.0;
		}
	}
}
