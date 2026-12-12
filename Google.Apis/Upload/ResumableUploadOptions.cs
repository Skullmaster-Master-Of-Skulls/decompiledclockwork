using System;
using System.Net.Http;
using Google.Apis.Http;

namespace Google.Apis.Upload
{
	/// <summary>
	/// Options for <see cref="T:Google.Apis.Upload.ResumableUpload" /> operations.
	/// </summary>
	// Token: 0x02000009 RID: 9
	public sealed class ResumableUploadOptions
	{
		/// <summary>
		/// Gets or sets the HTTP client to use when starting the upload sessions and uploading data.
		/// </summary>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002B83 File Offset: 0x00000D83
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00002B8B File Offset: 0x00000D8B
		public HttpClient HttpClient { get; set; }

		/// <summary>
		/// Gets or sets the callback for modifying the session initiation request.
		/// See https://cloud.google.com/storage/docs/json_api/v1/how-tos/resumable-upload#start-resumable for more information.
		/// </summary>
		/// <remarks>
		/// Note: If these options are used with a <see cref="T:Google.Apis.Upload.ResumableUpload" /> created using <see cref="M:Google.Apis.Upload.ResumableUpload.CreateFromUploadUri(System.Uri,System.IO.Stream,Google.Apis.Upload.ResumableUploadOptions)" />,
		/// this property will be ignored as the session has already been initiated.
		/// </remarks>
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002B94 File Offset: 0x00000D94
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00002B9C File Offset: 0x00000D9C
		public Action<HttpRequestMessage> ModifySessionInitiationRequest { get; set; }

		/// <summary>
		/// Gets or sets the serializer to use when parsing error responses.
		/// </summary>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002BA5 File Offset: 0x00000DA5
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00002BAD File Offset: 0x00000DAD
		public ISerializer Serializer { get; set; }

		/// <summary>
		/// Gets or sets the name of the service performing the upload.
		/// </summary>
		/// <remarks>
		/// This will be used to set the <see cref="P:Google.GoogleApiException.ServiceName" /> in the event of an error.
		/// </remarks>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00002BB6 File Offset: 0x00000DB6
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00002BBE File Offset: 0x00000DBE
		public string ServiceName { get; set; }

		/// <summary>
		/// Gets the <see cref="P:Google.Apis.Upload.ResumableUploadOptions.HttpClient" /> as a <see cref="T:Google.Apis.Http.ConfigurableHttpClient" /> if it is an instance of one.
		/// </summary>
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00002BC7 File Offset: 0x00000DC7
		internal ConfigurableHttpClient ConfigurableHttpClient
		{
			get
			{
				return this.HttpClient as ConfigurableHttpClient;
			}
		}
	}
}
