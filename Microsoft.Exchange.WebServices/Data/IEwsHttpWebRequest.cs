using System;
using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// HttpWebRequest proxy interface.
	/// </summary>
	// Token: 0x020000C7 RID: 199
	internal interface IEwsHttpWebRequest
	{
		/// <summary>
		/// Cancels request to an Internet resource.
		/// </summary>
		// Token: 0x060008C6 RID: 2246
		void Abort();

		/// <summary>
		/// Begins an asynchronous request for a <see cref="T:System.IO.Stream" /> object to use to write data.
		/// </summary>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate.</param>
		/// <param name="state">The state object for this request.</param>
		/// <returns>
		/// An <see cref="T:System.IAsyncResult" /> that references the asynchronous request.
		/// </returns>
		// Token: 0x060008C7 RID: 2247
		IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state);

		/// <summary>
		/// Begins an asynchronous request to an Internet resource.
		/// </summary>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate</param>
		/// <param name="state">The state object for this request.</param>
		/// <returns>
		/// An <see cref="T:System.IAsyncResult" /> that references the asynchronous request for a response.
		/// </returns>
		// Token: 0x060008C8 RID: 2248
		IAsyncResult BeginGetResponse(AsyncCallback callback, object state);

		/// <summary>
		/// Ends an asynchronous request for a <see cref="T:System.IO.Stream" /> object to use to write data.
		/// </summary>
		/// <param name="asyncResult">The pending request for a stream.</param>
		/// <returns>
		/// A <see cref="T:System.IO.Stream" /> to use to write request data.
		/// </returns>
		// Token: 0x060008C9 RID: 2249
		Stream EndGetRequestStream(IAsyncResult asyncResult);

		/// <summary>
		/// Ends an asynchronous request to an Internet resource.
		/// </summary>
		/// <param name="asyncResult">The pending request for a response.</param>
		/// <returns>
		/// A <see cref="T:System.Net.WebResponse" /> that contains the response from the Internet resource.
		/// </returns>
		// Token: 0x060008CA RID: 2250
		IEwsHttpWebResponse EndGetResponse(IAsyncResult asyncResult);

		/// <summary>
		/// Gets a <see cref="T:System.IO.Stream" /> object to use to write request data.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.IO.Stream" /> to use to write request data.
		/// </returns>
		// Token: 0x060008CB RID: 2251
		Stream GetRequestStream();

		/// <summary>
		/// Returns a response from an Internet resource.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Net.HttpWebResponse" /> that contains the response from the Internet resource.
		/// </returns>
		// Token: 0x060008CC RID: 2252
		IEwsHttpWebResponse GetResponse();

		/// <summary>
		/// Gets or sets the value of the Accept HTTP header.
		/// </summary>
		/// <returns>The value of the Accept HTTP header. The default value is null.</returns>
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x060008CD RID: 2253
		// (set) Token: 0x060008CE RID: 2254
		string Accept { get; set; }

		/// <summary>
		/// Gets or sets a value that indicates whether the request should follow redirection responses.
		/// </summary>
		// Token: 0x17000223 RID: 547
		// (get) Token: 0x060008CF RID: 2255
		// (set) Token: 0x060008D0 RID: 2256
		bool AllowAutoRedirect { get; set; }

		/// <summary>
		/// Gets or sets the client certificates.
		/// </summary>
		/// <returns>The collection of X509 client certificates.</returns>
		// Token: 0x17000224 RID: 548
		// (get) Token: 0x060008D1 RID: 2257
		// (set) Token: 0x060008D2 RID: 2258
		X509CertificateCollection ClientCertificates { get; set; }

		/// <summary>
		/// Gets or sets the value of the Content-type HTTP header.
		/// </summary>
		/// <returns>The value of the Content-type HTTP header. The default value is null.</returns>
		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060008D3 RID: 2259
		// (set) Token: 0x060008D4 RID: 2260
		string ContentType { get; set; }

		/// <summary>
		/// Gets or sets the cookie container.
		/// </summary>
		/// <value>The cookie container.</value>
		// Token: 0x17000226 RID: 550
		// (get) Token: 0x060008D5 RID: 2261
		// (set) Token: 0x060008D6 RID: 2262
		CookieContainer CookieContainer { get; set; }

		/// <summary>
		/// Gets or sets authentication information for the request.
		/// </summary>
		/// <returns>An <see cref="T:System.Net.ICredentials" /> that contains the authentication credentials associated with the request. The default is null.</returns>
		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060008D7 RID: 2263
		// (set) Token: 0x060008D8 RID: 2264
		ICredentials Credentials { get; set; }

		/// <summary>
		/// Specifies a collection of the name/value pairs that make up the HTTP headers.
		/// </summary>
		/// <returns>A <see cref="T:System.Net.WebHeaderCollection" /> that contains the name/value pairs that make up the headers for the HTTP request.</returns>
		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060008D9 RID: 2265
		// (set) Token: 0x060008DA RID: 2266
		WebHeaderCollection Headers { get; set; }

		/// <summary>
		/// Gets or sets the method for the request.
		/// </summary>
		/// <returns>The request method to use to contact the Internet resource. The default value is GET.</returns>
		/// <exception cref="T:System.ArgumentException">No method is supplied.-or- The method string contains invalid characters. </exception>
		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060008DB RID: 2267
		// (set) Token: 0x060008DC RID: 2268
		string Method { get; set; }

		/// <summary>
		/// Gets or sets a value that indicates whether to send an authenticate header with the request.
		/// </summary>
		/// <returns>true to send a WWW-authenticate HTTP header with requests after authentication has taken place; otherwise, false. The default is false.</returns>
		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060008DD RID: 2269
		// (set) Token: 0x060008DE RID: 2270
		bool PreAuthenticate { get; set; }

		/// <summary>
		/// Gets or sets proxy information for the request.
		/// </summary>
		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060008DF RID: 2271
		// (set) Token: 0x060008E0 RID: 2272
		IWebProxy Proxy { get; set; }

		/// <summary>
		/// Gets the original Uniform Resource Identifier (URI) of the request.
		/// </summary>
		/// <returns>A <see cref="T:System.Uri" /> that contains the URI of the Internet resource passed to the <see cref="M:System.Net.WebRequest.Create(System.String)" /> method.</returns>
		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060008E1 RID: 2273
		Uri RequestUri { get; }

		/// <summary>
		/// Gets or sets the time-out value in milliseconds for the <see cref="M:System.Net.HttpWebRequest.GetResponse" /> and <see cref="M:System.Net.HttpWebRequest.GetRequestStream" /> methods.
		/// </summary>
		/// <returns>The number of milliseconds to wait before the request times out. The default is 100,000 milliseconds (100 seconds).</returns>
		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060008E2 RID: 2274
		// (set) Token: 0x060008E3 RID: 2275
		int Timeout { get; set; }

		/// <summary>
		/// Gets or sets a <see cref="T:System.Boolean" /> value that controls whether default credentials are sent with requests.
		/// </summary>
		/// <returns>true if the default credentials are used; otherwise false. The default value is false.</returns>
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060008E4 RID: 2276
		// (set) Token: 0x060008E5 RID: 2277
		bool UseDefaultCredentials { get; set; }

		/// <summary>
		/// Gets or sets the value of the User-agent HTTP header.
		/// </summary>
		/// <returns>The value of the User-agent HTTP header. The default value is null.The value for this property is stored in <see cref="T:System.Net.WebHeaderCollection" />. If WebHeaderCollection is set, the property value is lost.</returns>
		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060008E6 RID: 2278
		// (set) Token: 0x060008E7 RID: 2279
		string UserAgent { get; set; }

		/// <summary>
		/// Gets or sets if the request to the internet resource should contain a Connection HTTP header with the value Keep-alive
		/// </summary>
		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060008E8 RID: 2280
		// (set) Token: 0x060008E9 RID: 2281
		bool KeepAlive { get; set; }

		/// <summary>
		/// Gets or sets the name of the connection group for the request. 
		/// </summary>
		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060008EA RID: 2282
		// (set) Token: 0x060008EB RID: 2283
		string ConnectionGroupName { get; set; }
	}
}
