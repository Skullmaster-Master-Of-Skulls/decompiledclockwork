using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using Microsoft.Data.OData;

namespace System.Data.Services.Client
{
	/// <summary>
	/// This class represents the contract WCF Data Services client with the request message.
	/// </summary>
	// Token: 0x0200004B RID: 75
	public abstract class DataServiceClientRequestMessage : IODataRequestMessage
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Services.Client.DataServiceClientRequestMessage" /> class.
		/// </summary>
		/// <param name="actualMethod">The actual method.</param>
		// Token: 0x06000264 RID: 612 RVA: 0x0000C95B File Offset: 0x0000AB5B
		public DataServiceClientRequestMessage(string actualMethod)
		{
			this.actualHttpMethod = actualMethod;
		}

		/// <summary>
		/// Returns the collection of request headers.
		/// </summary>
		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000265 RID: 613
		public abstract IEnumerable<KeyValuePair<string, string>> Headers { get; }

		/// <summary>
		/// Gets or sets the request url.
		/// </summary>
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000266 RID: 614
		// (set) Token: 0x06000267 RID: 615
		public abstract Uri Url { get; set; }

		/// <summary>
		/// Gets or sets the method for this request.
		/// </summary>
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000268 RID: 616
		// (set) Token: 0x06000269 RID: 617
		public abstract string Method { get; set; }

		/// <summary>
		/// Gets or set the credentials for this request.
		/// </summary>
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600026A RID: 618
		// (set) Token: 0x0600026B RID: 619
		public abstract ICredentials Credentials { get; set; }

		/// <summary>
		/// Gets or sets the timeout (in seconds) for this request.
		/// </summary>
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600026C RID: 620
		// (set) Token: 0x0600026D RID: 621
		public abstract int Timeout { get; set; }

		/// <summary>
		/// Gets or sets a value that indicates whether to send data in segments to the
		///  Internet resource. 
		/// </summary>
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600026E RID: 622
		// (set) Token: 0x0600026F RID: 623
		public abstract bool SendChunked { get; set; }

		/// <summary>
		/// Gets or the actual method. In post tunneling situations method will be POST instead of the specified verb method.
		/// </summary>
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000C96A File Offset: 0x0000AB6A
		protected virtual string ActualMethod
		{
			get
			{
				return this.actualHttpMethod;
			}
		}

		/// <summary>
		/// Returns the value of the header with the given name.
		/// </summary>
		/// <param name="headerName">Name of the header.</param>
		/// <returns>Returns the value of the header with the given name.</returns>
		// Token: 0x06000271 RID: 625
		public abstract string GetHeader(string headerName);

		/// <summary>
		/// Sets the value of the header with the given name.
		/// </summary>
		/// <param name="headerName">Name of the header.</param>
		/// <param name="headerValue">Value of the header.</param>
		// Token: 0x06000272 RID: 626
		public abstract void SetHeader(string headerName, string headerValue);

		/// <summary>
		/// Gets the stream to be used to write the request payload.
		/// </summary>
		/// <returns>Stream to which the request payload needs to be written.</returns>
		// Token: 0x06000273 RID: 627
		public abstract Stream GetStream();

		/// <summary>
		/// Abort the current request.
		/// </summary>
		// Token: 0x06000274 RID: 628
		public abstract void Abort();

		/// <summary>
		/// Begins an asynchronous request for a System.IO.Stream object to use to write data.
		/// </summary>
		/// <param name="callback">The System.AsyncCallback delegate.</param>
		/// <param name="state">The state object for this request.</param>
		/// <returns>An System.IAsyncResult that references the asynchronous request.</returns>
		// Token: 0x06000275 RID: 629
		public abstract IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state);

		/// <summary>
		/// Ends an asynchronous request for a System.IO.Stream object to use to write data.
		/// </summary>
		/// <param name="asyncResult">The pending request for a stream.</param>
		/// <returns>A System.IO.Stream to use to write request data.</returns>
		// Token: 0x06000276 RID: 630
		public abstract Stream EndGetRequestStream(IAsyncResult asyncResult);

		/// <summary>
		///  Begins an asynchronous request to an Internet resource.
		/// </summary>
		/// <param name="callback">The System.AsyncCallback delegate.</param>
		/// <param name="state">The state object for this request.</param>
		/// <returns>An System.IAsyncResult that references the asynchronous request for a response.</returns>
		// Token: 0x06000277 RID: 631
		public abstract IAsyncResult BeginGetResponse(AsyncCallback callback, object state);

		/// <summary>
		/// Ends an asynchronous request to an Internet resource.
		/// </summary>
		/// <param name="asyncResult">The pending request for a response.</param>
		/// <returns>A System.Net.WebResponse that contains the response from the Internet resource.</returns>
		// Token: 0x06000278 RID: 632
		public abstract IODataResponseMessage EndGetResponse(IAsyncResult asyncResult);

		/// <summary>
		/// Returns a response from an Internet resource.
		/// </summary>
		/// <returns>A System.Net.WebResponse that contains the response from the Internet resource.</returns>
		// Token: 0x06000279 RID: 633
		public abstract IODataResponseMessage GetResponse();

		/// <summary>Http method.</summary>
		// Token: 0x04000241 RID: 577
		private readonly string actualHttpMethod;
	}
}
