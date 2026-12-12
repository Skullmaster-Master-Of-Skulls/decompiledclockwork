using System;
using System.Net;

namespace System.Web.Services.Protocols
{
	/// <summary>The base class for XML Web service client proxies that use the HTTP-GET protocol.</summary>
	// Token: 0x020000D7 RID: 215
	public class HttpGetClientProtocol : HttpSimpleClientProtocol
	{
		/// <summary>Creates a <see cref="T:System.Net.WebRequest" /> instance for the specified URI.</summary>
		/// <param name="uri">The <see cref="T:System.Uri" /> to use when creating the <see cref="T:System.Net.WebRequest" />. </param>
		/// <returns>The <see cref="T:System.Net.WebRequest" /> instance.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <paramref name="uri" /> parameter is null or has a length of zero. </exception>
		// Token: 0x06000774 RID: 1908 RVA: 0x00039024 File Offset: 0x00037224
		protected override WebRequest GetWebRequest(Uri uri)
		{
			WebRequest webRequest = base.GetWebRequest(uri);
			webRequest.Method = "GET";
			return webRequest;
		}
	}
}
