using System;
using System.IO;
using System.Net;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an implementation of the IEwsHttpWebResponse interface using HttpWebResponse.
	/// </summary>
	// Token: 0x020000CC RID: 204
	internal class EwsHttpWebResponse : IEwsHttpWebResponse, IDisposable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.EwsHttpWebResponse" /> class.
		/// </summary>
		/// <param name="response">The response.</param>
		// Token: 0x06000921 RID: 2337 RVA: 0x0001DD56 File Offset: 0x0001CD56
		internal EwsHttpWebResponse(HttpWebResponse response)
		{
			this.response = response;
		}

		/// <summary>
		/// Closes the response stream.
		/// </summary>
		// Token: 0x06000922 RID: 2338 RVA: 0x0001DD65 File Offset: 0x0001CD65
		void IEwsHttpWebResponse.Close()
		{
			this.response.Close();
		}

		/// <summary>
		/// Gets the stream that is used to read the body of the response from the server.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.IO.Stream" /> containing the body of the response.
		/// </returns>
		// Token: 0x06000923 RID: 2339 RVA: 0x0001DD72 File Offset: 0x0001CD72
		Stream IEwsHttpWebResponse.GetResponseStream()
		{
			return this.response.GetResponseStream();
		}

		/// <summary>
		/// Gets the method that is used to encode the body of the response.
		/// </summary>
		/// <returns>A string that describes the method that is used to encode the body of the response.</returns>
		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x0001DD7F File Offset: 0x0001CD7F
		string IEwsHttpWebResponse.ContentEncoding
		{
			get
			{
				return this.response.ContentEncoding;
			}
		}

		/// <summary>
		/// Gets the content type of the response.
		/// </summary>
		/// <returns>A string that contains the content type of the response.</returns>
		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x0001DD8C File Offset: 0x0001CD8C
		string IEwsHttpWebResponse.ContentType
		{
			get
			{
				return this.response.ContentType;
			}
		}

		/// <summary>
		/// Gets the headers that are associated with this response from the server.
		/// </summary>
		/// <returns>A <see cref="T:System.Net.WebHeaderCollection" /> that contains the header information returned with the response.</returns>
		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x0001DD99 File Offset: 0x0001CD99
		WebHeaderCollection IEwsHttpWebResponse.Headers
		{
			get
			{
				return this.response.Headers;
			}
		}

		/// <summary>
		/// Gets the URI of the Internet resource that responded to the request.
		/// </summary>
		/// <returns>A <see cref="T:System.Uri" /> that contains the URI of the Internet resource that responded to the request.</returns>
		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x0001DDA6 File Offset: 0x0001CDA6
		Uri IEwsHttpWebResponse.ResponseUri
		{
			get
			{
				return this.response.ResponseUri;
			}
		}

		/// <summary>
		/// Gets the status of the response.
		/// </summary>
		/// <returns>One of the System.Net.HttpStatusCode values.</returns>
		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x0001DDB3 File Offset: 0x0001CDB3
		HttpStatusCode IEwsHttpWebResponse.StatusCode
		{
			get
			{
				return this.response.StatusCode;
			}
		}

		/// <summary>
		/// Gets the status description returned with the response.
		/// </summary>
		/// <returns>A string that describes the status of the response.</returns>
		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000929 RID: 2345 RVA: 0x0001DDC0 File Offset: 0x0001CDC0
		string IEwsHttpWebResponse.StatusDescription
		{
			get
			{
				return this.response.StatusDescription;
			}
		}

		/// <summary>
		/// Gets the version of the HTTP protocol that is used in the response.
		/// </summary>
		/// <value></value>
		/// <returns>System.Version that contains the HTTP protocol version of the response.</returns>
		// Token: 0x1700024F RID: 591
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x0001DDCD File Offset: 0x0001CDCD
		Version IEwsHttpWebResponse.ProtocolVersion
		{
			get
			{
				return this.response.ProtocolVersion;
			}
		}

		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
		/// </summary>
		// Token: 0x0600092B RID: 2347 RVA: 0x0001DDDA File Offset: 0x0001CDDA
		void IDisposable.Dispose()
		{
			this.response.Close();
		}

		/// <summary>
		/// Underlying HttpWebRequest.
		/// </summary>
		// Token: 0x040002C4 RID: 708
		private HttpWebResponse response;
	}
}
