using System;
using System.IO;
using System.Net.Http;
using Google.Apis.Services;

namespace Google.Apis.Upload
{
	/// <summary>
	/// Media upload which uses Google's resumable media upload protocol to upload data.
	/// The version with two types contains both a request object and a response object.
	/// </summary>
	/// <remarks>
	/// See: https://developers.google.com/gdata/docs/resumable_upload for
	/// information on the protocol.
	/// </remarks>
	/// <typeparam name="TRequest">
	/// The type of the body of this request. Generally this should be the metadata related 
	/// to the content to be uploaded. Must be serializable to/from JSON.
	/// </typeparam>
	/// <typeparam name="TResponse">
	/// The type of the response body.
	/// </typeparam>
	// Token: 0x02000008 RID: 8
	public class ResumableUpload<TRequest, TResponse> : ResumableUpload<TRequest>
	{
		/// <summary>
		/// Create a resumable upload instance with the required parameters.
		/// </summary>
		/// <param name="service">The client service.</param>
		/// <param name="path">The path for this media upload method.</param>
		/// <param name="httpMethod">The HTTP method to start this upload.</param>
		/// <param name="contentStream">The stream containing the content to upload.</param>
		/// <param name="contentType">Content type of the content to be uploaded.</param>
		/// <remarks>
		/// The stream <paramref name="contentStream" /> must support the "Length" property.
		/// Caller is responsible for maintaining the <paramref name="contentStream" /> open until the 
		/// upload is completed.
		/// Caller is responsible for closing the <paramref name="contentStream" />.
		/// </remarks>
		// Token: 0x06000044 RID: 68 RVA: 0x00002AC0 File Offset: 0x00000CC0
		protected ResumableUpload(IClientService service, string path, string httpMethod, Stream contentStream, string contentType)
			: base(service, path, httpMethod, contentStream, contentType)
		{
		}

		/// <summary>
		/// The response body.
		/// </summary>
		/// <remarks>
		/// This property will be set during upload. The <see cref="E:Google.Apis.Upload.ResumableUpload`2.ResponseReceived" /> event
		/// is triggered when this has been set.
		/// </remarks>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002ACF File Offset: 0x00000CCF
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00002AD7 File Offset: 0x00000CD7
		public TResponse ResponseBody { get; private set; }

		/// <summary>Event which is called when the response metadata is processed.</summary>
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000047 RID: 71 RVA: 0x00002AE0 File Offset: 0x00000CE0
		// (remove) Token: 0x06000048 RID: 72 RVA: 0x00002B18 File Offset: 0x00000D18
		public event Action<TResponse> ResponseReceived;

		/// <summary>Process the response body </summary>
		// Token: 0x06000049 RID: 73 RVA: 0x00002B4D File Offset: 0x00000D4D
		protected override void ProcessResponse(HttpResponseMessage response)
		{
			base.ProcessResponse(response);
			this.ResponseBody = base.Service.DeserializeResponse<TResponse>(response).Result;
			Action<TResponse> responseReceived = this.ResponseReceived;
			if (responseReceived == null)
			{
				return;
			}
			responseReceived(this.ResponseBody);
		}
	}
}
