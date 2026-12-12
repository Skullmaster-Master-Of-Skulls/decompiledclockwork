using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.OData;

namespace System.Data.Services.Client
{
	/// <summary>Represents a response from WCF Data Services that contains binary data as a stream.</summary>
	// Token: 0x02000100 RID: 256
	public sealed class DataServiceStreamResponse : IDisposable
	{
		/// <summary>
		/// Constructor for the response. This method is internal since we don't want users to create instances
		/// of this class.
		/// </summary>
		/// <param name="response">The web response to wrap.</param>
		// Token: 0x06000868 RID: 2152 RVA: 0x00023532 File Offset: 0x00021732
		internal DataServiceStreamResponse(IODataResponseMessage response)
		{
			this.responseMessage = response;
		}

		/// <summary>Gets the content type of the response stream.</summary>
		/// <returns>The content type of the response stream.</returns>
		/// <remarks>If the Content-Type header was not present in the response this property will return null.</remarks>
		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x00023541 File Offset: 0x00021741
		public string ContentType
		{
			get
			{
				this.CheckDisposed();
				return this.responseMessage.GetHeader("Content-Type");
			}
		}

		/// <summary>Gets the Content-Disposition header field for the response stream.</summary>
		/// <returns>The contents of the Content-Disposition header field.</returns>
		/// /// <remarks>If the Content-Disposition header was not present in the response this property will return null.</remarks>
		// Token: 0x170001EB RID: 491
		// (get) Token: 0x0600086A RID: 2154 RVA: 0x00023559 File Offset: 0x00021759
		public string ContentDisposition
		{
			get
			{
				this.CheckDisposed();
				return this.responseMessage.GetHeader("Content-Disposition");
			}
		}

		/// <summary>Gets the collection of headers from the response.</summary>
		/// <returns>The headers collection from the response message as a <see cref="T:System.Collections.Generic.Dictionary`2" /> object.</returns>
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x00023571 File Offset: 0x00021771
		public Dictionary<string, string> Headers
		{
			get
			{
				this.CheckDisposed();
				if (this.headers == null)
				{
					this.headers = (Dictionary<string, string>)new HeaderCollection(this.responseMessage).UnderlyingDictionary;
				}
				return this.headers;
			}
		}

		/// <summary>Gets the binary property data from the data service as a binary stream. </summary>
		/// <returns>The stream that contains the binary property data.</returns>
		/// <exception cref="T:System.ObjectDisposedException">When the <see cref="T:System.Data.Services.Client.DataServiceStreamResponse" /> is already disposed.</exception>
		/// <remarks>
		/// Returns the stream obtained from the data service. When reading from this stream
		/// the operations may throw if a network error occurs. This stream is read-only.
		///
		/// Caller must call Dispose/Close on either the returned stream or on the response
		/// object itself. Otherwise the network connection will be left open and the caller
		/// might run out of available connections.
		/// </remarks>
		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600086C RID: 2156 RVA: 0x000235A2 File Offset: 0x000217A2
		public Stream Stream
		{
			get
			{
				this.CheckDisposed();
				if (this.responseStream == null)
				{
					this.responseStream = this.responseMessage.GetStream();
				}
				return this.responseStream;
			}
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.Data.Services.Client.DataServiceStreamResponse" /> class.</summary>
		// Token: 0x0600086D RID: 2157 RVA: 0x000235C9 File Offset: 0x000217C9
		public void Dispose()
		{
			WebUtil.DisposeMessage(this.responseMessage);
		}

		/// <summary>Checks if the object has already been disposed. If so it throws the ObjectDisposedException.</summary>
		/// <exception cref="T:System.ObjectDisposedException">If the object has already been disposed.</exception>
		// Token: 0x0600086E RID: 2158 RVA: 0x000235D6 File Offset: 0x000217D6
		private void CheckDisposed()
		{
			if (this.responseMessage == null)
			{
				Error.ThrowObjectDisposed(base.GetType());
			}
		}

		/// <summary>IODataResponseMessage containing all the response information.</summary>
		// Token: 0x040004EF RID: 1263
		private IODataResponseMessage responseMessage;

		/// <summary>Lazy initialized cached response headers.</summary>
		// Token: 0x040004F0 RID: 1264
		private Dictionary<string, string> headers;

		/// <summary>
		/// Response stream. Caching the response stream so that IODataResponseStream.GetStream is only called once.
		/// This helps us to assert that no one internally calls the GetStream method more than once.
		/// </summary>
		// Token: 0x040004F1 RID: 1265
		private Stream responseStream;
	}
}
