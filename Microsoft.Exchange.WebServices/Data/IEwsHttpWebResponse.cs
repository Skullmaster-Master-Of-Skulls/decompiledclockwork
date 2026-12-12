using System;
using System.IO;
using System.Net;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Interface representing HTTP web response.
	/// </summary>
	// Token: 0x020000CB RID: 203
	internal interface IEwsHttpWebResponse : IDisposable
	{
		/// <summary>
		/// Closes the response stream.
		/// </summary>
		// Token: 0x06000918 RID: 2328
		void Close();

		/// <summary>
		/// Gets the stream that is used to read the body of the response from the server.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.IO.Stream" /> containing the body of the response.
		/// </returns>
		// Token: 0x06000919 RID: 2329
		Stream GetResponseStream();

		/// <summary>
		/// Gets the method that is used to encode the body of the response.
		/// </summary>
		/// <returns>A string that describes the method that is used to encode the body of the response.</returns>
		// Token: 0x17000242 RID: 578
		// (get) Token: 0x0600091A RID: 2330
		string ContentEncoding { get; }

		/// <summary>
		/// Gets the content type of the response.
		/// </summary>
		/// <returns>A string that contains the content type of the response.</returns>
		// Token: 0x17000243 RID: 579
		// (get) Token: 0x0600091B RID: 2331
		string ContentType { get; }

		/// <summary>
		/// Gets the headers that are associated with this response from the server.
		/// </summary>
		/// <returns>A <see cref="T:System.Net.WebHeaderCollection" /> that contains the header information returned with the response.</returns>
		// Token: 0x17000244 RID: 580
		// (get) Token: 0x0600091C RID: 2332
		WebHeaderCollection Headers { get; }

		/// <summary>
		/// Gets the URI of the Internet resource that responded to the request.
		/// </summary>
		/// <returns>A <see cref="T:System.Uri" /> that contains the URI of the Internet resource that responded to the request.</returns>
		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600091D RID: 2333
		Uri ResponseUri { get; }

		/// <summary>
		/// Gets the status of the response.
		/// </summary>
		/// <returns>One of the System.Net.HttpStatusCode values.</returns>
		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600091E RID: 2334
		HttpStatusCode StatusCode { get; }

		/// <summary>
		/// Gets the status description returned with the response.
		/// </summary>
		/// <returns>A string that describes the status of the response.</returns>
		// Token: 0x17000247 RID: 583
		// (get) Token: 0x0600091F RID: 2335
		string StatusDescription { get; }

		/// <summary>
		/// Gets the version of the HTTP protocol that is used in the response.
		/// </summary>
		/// <returns>System.Version that contains the HTTP protocol version of the response.</returns>
		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000920 RID: 2336
		Version ProtocolVersion { get; }
	}
}
