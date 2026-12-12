using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Http;
using Google.Apis.Logging;
using Google.Apis.Media;
using Google.Apis.Requests;
using Google.Apis.Testing;
using Google.Apis.Util;

namespace Google.Apis.Upload
{
	/// <summary>
	/// Media upload which uses Google's resumable media upload protocol to upload data.
	/// </summary>
	/// <remarks>
	/// See: https://developers.google.com/drive/manage-uploads#resumable for more information on the protocol.
	/// </remarks>
	// Token: 0x02000006 RID: 6
	public abstract class ResumableUpload
	{
		/// <summary>
		/// Creates a <see cref="T:Google.Apis.Upload.ResumableUpload" /> instance.
		/// </summary>
		/// <param name="contentStream">The data to be uploaded. Must not be null.</param>
		/// <param name="options">The options for the upload operation. May be null.</param>
		// Token: 0x06000005 RID: 5 RVA: 0x00002050 File Offset: 0x00000250
		protected ResumableUpload(Stream contentStream, ResumableUploadOptions options)
		{
			contentStream.ThrowIfNull("contentStream");
			this.ContentStream = contentStream;
			this.StreamLength = (this.ContentStream.CanSeek ? this.ContentStream.Length : (-1L));
			ConfigurableHttpClient configurableHttpClient;
			if ((configurableHttpClient = ((options != null) ? options.ConfigurableHttpClient : null)) == null)
			{
				configurableHttpClient = new HttpClientFactory().CreateHttpClient(new CreateHttpClientArgs
				{
					ApplicationName = "ResumableUpload",
					GZipEnabled = true
				});
			}
			this.HttpClient = configurableHttpClient;
			this.Options = options;
		}

		/// <summary>
		/// Creates a <see cref="T:Google.Apis.Upload.ResumableUpload" /> instance for a resumable upload session which has already been initiated.
		/// </summary>
		/// <remarks>
		/// See https://cloud.google.com/storage/docs/json_api/v1/how-tos/resumable-upload#start-resumable for more information about initiating
		/// resumable upload sessions and saving the session URI, or upload URI.
		/// </remarks>
		/// <param name="uploadUri">The session URI of the resumable upload session. Must not be null.</param>
		/// <param name="contentStream">The data to be uploaded. Must not be null.</param>
		/// <param name="options">The options for the upload operation. May be null.</param>
		/// <returns>The instance which can be used to upload the specified content.</returns>
		// Token: 0x06000006 RID: 6 RVA: 0x000020EC File Offset: 0x000002EC
		public static ResumableUpload CreateFromUploadUri(Uri uploadUri, Stream contentStream, ResumableUploadOptions options = null)
		{
			uploadUri.ThrowIfNull("uploadUri");
			return new ResumableUpload.InitiatedResumableUpload(uploadUri, contentStream, options);
		}

		/// <summary>
		/// Gets the options used to control the resumable upload.
		/// </summary>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002102 File Offset: 0x00000302
		protected ResumableUploadOptions Options { get; }

		/// <summary>
		/// Gets the HTTP client to use to make requests.
		/// </summary>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000008 RID: 8 RVA: 0x0000210A File Offset: 0x0000030A
		internal ConfigurableHttpClient HttpClient { get; }

		/// <summary>Gets or sets the stream to upload.</summary>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002112 File Offset: 0x00000312
		public Stream ContentStream { get; }

		/// <summary>
		/// Gets or sets the length of the steam. Will be <see cref="F:Google.Apis.Upload.ResumableUpload.UnknownSize" /> if the media content length is 
		/// unknown. 
		/// </summary>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600000A RID: 10 RVA: 0x0000211A File Offset: 0x0000031A
		// (set) Token: 0x0600000B RID: 11 RVA: 0x00002122 File Offset: 0x00000322
		internal long StreamLength { get; set; }

		/// <summary>
		/// Gets or sets the content of the last buffer request to the server or <c>null</c>. It is used when the media
		/// content length is unknown, for resending it in case of server error.
		/// Only used with a non-seekable stream.
		/// </summary>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600000C RID: 12 RVA: 0x0000212B File Offset: 0x0000032B
		// (set) Token: 0x0600000D RID: 13 RVA: 0x00002133 File Offset: 0x00000333
		private byte[] LastMediaRequest { get; set; }

		/// <summary>
		/// Gets or sets the last request length.
		/// Only used with a non-seekable stream.
		/// </summary>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600000E RID: 14 RVA: 0x0000213C File Offset: 0x0000033C
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002144 File Offset: 0x00000344
		private int LastMediaLength { get; set; }

		/// <summary>
		/// Gets or sets the resumable session URI. 
		/// See https://developers.google.com/drive/manage-uploads#save-session-uri" for more details.
		/// </summary>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000010 RID: 16 RVA: 0x0000214D File Offset: 0x0000034D
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002155 File Offset: 0x00000355
		private Uri UploadUri { get; set; }

		/// <summary>Gets or sets the amount of bytes the server had received so far.</summary>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000012 RID: 18 RVA: 0x0000215E File Offset: 0x0000035E
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002166 File Offset: 0x00000366
		private long BytesServerReceived { get; set; }

		/// <summary>Gets or sets the amount of bytes the client had sent so far.</summary>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000014 RID: 20 RVA: 0x0000216F File Offset: 0x0000036F
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002177 File Offset: 0x00000377
		private long BytesClientSent { get; set; }

		/// <summary>
		/// Gets or sets the size of each chunk sent to the server.
		/// Chunks (except the last chunk) must be a multiple of <see cref="F:Google.Apis.Upload.ResumableUpload.MinimumChunkSize" /> to be compatible with 
		/// Google upload servers.
		/// </summary>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002180 File Offset: 0x00000380
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002188 File Offset: 0x00000388
		public int ChunkSize
		{
			get
			{
				return this.chunkSize;
			}
			set
			{
				if (value < 262144)
				{
					throw new ArgumentOutOfRangeException("ChunkSize");
				}
				this.chunkSize = value;
			}
		}

		/// <summary>Event called whenever the progress of the upload changes.</summary>
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000018 RID: 24 RVA: 0x000021A4 File Offset: 0x000003A4
		// (remove) Token: 0x06000019 RID: 25 RVA: 0x000021DC File Offset: 0x000003DC
		public event Action<IUploadProgress> ProgressChanged;

		/// <summary>
		/// Current state of progress of the upload.
		/// </summary>
		/// <seealso cref="E:Google.Apis.Upload.ResumableUpload.ProgressChanged" />
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002211 File Offset: 0x00000411
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002219 File Offset: 0x00000419
		private ResumableUpload.ResumableUploadProgress Progress { get; set; }

		/// <summary>
		/// Updates the current progress and call the <see cref="E:Google.Apis.Upload.ResumableUpload.ProgressChanged" /> event to notify listeners.
		/// </summary>
		// Token: 0x0600001C RID: 28 RVA: 0x00002222 File Offset: 0x00000422
		private void UpdateProgress(ResumableUpload.ResumableUploadProgress progress)
		{
			this.Progress = progress;
			Action<IUploadProgress> progressChanged = this.ProgressChanged;
			if (progressChanged == null)
			{
				return;
			}
			progressChanged(progress);
		}

		/// <summary>
		/// Get the current progress state.
		/// </summary>
		/// <returns>An IUploadProgress describing the current progress of the upload.</returns>
		/// <seealso cref="E:Google.Apis.Upload.ResumableUpload.ProgressChanged" />
		// Token: 0x0600001D RID: 29 RVA: 0x0000223C File Offset: 0x0000043C
		public IUploadProgress GetProgress()
		{
			return this.Progress;
		}

		/// <summary>
		/// Event called when an UploadUri is created. 
		/// Not needed if the application program will not support resuming after a program restart.
		/// </summary>
		/// <remarks>
		/// Within the event, persist the UploadUri to storage.
		/// It is strongly recommended that the full path filename (or other media identifier) is also stored so that it can be compared to the current open filename (media) upon restart.
		/// </remarks>
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600001E RID: 30 RVA: 0x00002244 File Offset: 0x00000444
		// (remove) Token: 0x0600001F RID: 31 RVA: 0x0000227C File Offset: 0x0000047C
		public event Action<IUploadSessionData> UploadSessionData;

		/// <summary>
		/// Send data (UploadUri) to application so it can store it to persistent storage.
		/// </summary>
		// Token: 0x06000020 RID: 32 RVA: 0x000022B1 File Offset: 0x000004B1
		private void SendUploadSessionData(ResumableUpload.ResumeableUploadSessionData sessionData)
		{
			Action<IUploadSessionData> uploadSessionData = this.UploadSessionData;
			if (uploadSessionData == null)
			{
				return;
			}
			uploadSessionData(sessionData);
		}

		/// <summary>
		/// Uploads the content to the server. This method is synchronous and will block until the upload is completed.
		/// </summary>
		/// <remarks>
		/// In case the upload fails the <see cref="P:Google.Apis.Upload.IUploadProgress.Exception" /> will contain the exception that
		/// cause the failure.
		/// </remarks>
		// Token: 0x06000021 RID: 33 RVA: 0x000022C4 File Offset: 0x000004C4
		public IUploadProgress Upload()
		{
			return this.UploadAsync(CancellationToken.None).Result;
		}

		/// <summary>Uploads the content asynchronously to the server.</summary>
		// Token: 0x06000022 RID: 34 RVA: 0x000022D6 File Offset: 0x000004D6
		public Task<IUploadProgress> UploadAsync()
		{
			return this.UploadAsync(CancellationToken.None);
		}

		/// <summary>Uploads the content to the server using the given cancellation token.</summary>
		/// <remarks>
		/// In case the upload fails <see cref="P:Google.Apis.Upload.IUploadProgress.Exception" /> will contain the exception that
		/// cause the failure. The only exception which will be thrown is 
		/// <see cref="T:System.Threading.Tasks.TaskCanceledException" /> which indicates that the task was canceled.
		/// </remarks>
		/// <param name="cancellationToken">A cancellation token to cancel operation.</param>
		// Token: 0x06000023 RID: 35 RVA: 0x000022E4 File Offset: 0x000004E4
		public async Task<IUploadProgress> UploadAsync(CancellationToken cancellationToken)
		{
			this.BytesServerReceived = 0L;
			this.UpdateProgress(new ResumableUpload.ResumableUploadProgress(UploadStatus.Starting, 0L));
			try
			{
				Uri uri = await this.InitiateSessionAsync(cancellationToken).ConfigureAwait(false);
				this.UploadUri = uri;
				if (this.ContentStream.CanSeek)
				{
					this.SendUploadSessionData(new ResumableUpload.ResumeableUploadSessionData(this.UploadUri));
				}
				ResumableUpload.Logger.Debug("MediaUpload[{0}] - Start uploading...", new object[] { this.UploadUri });
			}
			catch (Exception ex)
			{
				ResumableUpload.Logger.Error(ex, "MediaUpload - Exception occurred while initializing the upload", new object[0]);
				this.UpdateProgress(new ResumableUpload.ResumableUploadProgress(ex, this.BytesServerReceived));
				return this.Progress;
			}
			return await this.UploadCoreAsync(cancellationToken).ConfigureAwait(false);
		}

		/// <summary>
		/// Resumes the upload from the last point it was interrupted. 
		/// Use when resuming and the program was not restarted.
		/// </summary>
		// Token: 0x06000024 RID: 36 RVA: 0x00002331 File Offset: 0x00000531
		public IUploadProgress Resume()
		{
			return this.ResumeAsync(null, CancellationToken.None).Result;
		}

		/// <summary>
		/// Resumes the upload from the last point it was interrupted. 
		/// Use when the program was restarted and you wish to resume the upload that was in progress when the program was halted. 
		/// Implemented only for ContentStreams where .CanSeek is True.
		/// </summary>
		/// <remarks>
		/// In your application's UploadSessionData Event Handler, store UploadUri.AbsoluteUri property value (resumable session URI string value)
		/// to persistent storage for use with Resume() or ResumeAsync() upon a program restart.
		/// It is strongly recommended that the FullPathFilename of the media file that is being uploaded is saved also so that a subsequent execution of the
		/// program can compare the saved FullPathFilename value to the FullPathFilename of the media file that it has opened for uploading.
		/// You do not need to seek to restart point in the ContentStream file.
		/// </remarks>
		/// <param name="uploadUri">VideosResource.InsertMediaUpload UploadUri property value that was saved to persistent storage during a prior execution.</param>
		// Token: 0x06000025 RID: 37 RVA: 0x00002344 File Offset: 0x00000544
		public IUploadProgress Resume(Uri uploadUri)
		{
			return this.ResumeAsync(uploadUri, CancellationToken.None).Result;
		}

		/// <summary>
		/// Asynchronously resumes the upload from the last point it was interrupted.
		/// </summary>
		/// <remarks>
		/// You do not need to seek to restart point in the ContentStream file.
		/// </remarks>
		// Token: 0x06000026 RID: 38 RVA: 0x00002357 File Offset: 0x00000557
		public Task<IUploadProgress> ResumeAsync()
		{
			return this.ResumeAsync(null, CancellationToken.None);
		}

		/// <summary>
		/// Asynchronously resumes the upload from the last point it was interrupted. 
		/// Use when resuming and the program was not restarted.
		/// </summary>
		/// <remarks>
		/// You do not need to seek to restart point in the ContentStream file.
		/// </remarks>
		/// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
		// Token: 0x06000027 RID: 39 RVA: 0x00002365 File Offset: 0x00000565
		public Task<IUploadProgress> ResumeAsync(CancellationToken cancellationToken)
		{
			return this.ResumeAsync(null, cancellationToken);
		}

		/// <summary>
		/// Asynchronously resumes the upload from the last point it was interrupted. 
		/// Use when resuming and the program was restarted.
		/// Implemented only for ContentStreams where .CanSeek is True.
		/// </summary>
		/// <remarks>
		/// In your application's UploadSessionData Event Handler, store UploadUri.AbsoluteUri property value (resumable session URI string value)
		/// to persistent storage for use with Resume() or ResumeAsync() upon a program restart.
		/// It is strongly recommended that the FullPathFilename of the media file that is being uploaded is saved also so that a subsequent execution of the
		/// program can compare the saved FullPathFilename value to the FullPathFilename of the media file that it has opened for uploading.
		/// You do not need to seek to restart point in the ContentStream file.
		/// </remarks>
		/// <param name="uploadUri">VideosResource.InsertMediaUpload UploadUri property value that was saved to persistent storage during a prior execution.</param>
		// Token: 0x06000028 RID: 40 RVA: 0x0000236F File Offset: 0x0000056F
		public Task<IUploadProgress> ResumeAsync(Uri uploadUri)
		{
			return this.ResumeAsync(uploadUri, CancellationToken.None);
		}

		/// <summary>
		/// Asynchronously resumes the upload from the last point it was interrupted. 
		/// Use when the program was restarted and you wish to resume the upload that was in progress when the program was halted.
		/// Implemented only for ContentStreams where .CanSeek is True.
		/// </summary>
		/// <remarks>
		/// In your application's UploadSessionData Event Handler, store UploadUri.AbsoluteUri property value (resumable session URI string value)
		/// to persistent storage for use with Resume() or ResumeAsync() upon a program restart.
		/// It is strongly recommended that the FullPathFilename of the media file that is being uploaded is saved also so that a subsequent execution of the
		/// program can compare the saved FullPathFilename value to the FullPathFilename of the media file that it has opened for uploading.
		/// You do not need to seek to restart point in the ContentStream file.
		/// </remarks>
		/// <param name="uploadUri">VideosResource.InsertMediaUpload UploadUri property value that was saved to persistent storage during a prior execution.</param>
		/// <param name="cancellationToken">A cancellation token to cancel the asynchronous operation.</param>
		// Token: 0x06000029 RID: 41 RVA: 0x00002380 File Offset: 0x00000580
		public async Task<IUploadProgress> ResumeAsync(Uri uploadUri, CancellationToken cancellationToken)
		{
			if (uploadUri != null)
			{
				if (!this.ContentStream.CanSeek)
				{
					throw new NotImplementedException("Resume after program restart not allowed when ContentStream.CanSeek is false");
				}
				ResumableUpload.Logger.Info("Resuming after program restart: UploadUri={0}", new object[] { uploadUri });
				this.UploadUri = uploadUri;
			}
			IUploadProgress uploadProgress;
			if (this.UploadUri == null)
			{
				ResumableUpload.Logger.Info("There isn't any upload in progress, so starting to upload again", new object[0]);
				uploadProgress = await this.UploadAsync(cancellationToken).ConfigureAwait(false);
			}
			else
			{
				string text = string.Format("bytes */{0}", (this.StreamLength < 0L) ? "*" : this.StreamLength.ToString());
				HttpRequestMessage httpRequestMessage = new RequestBuilder
				{
					BaseUri = this.UploadUri,
					Method = "PUT"
				}.CreateRequest();
				httpRequestMessage.SetEmptyContent().Headers.Add("Content-Range", text);
				try
				{
					HttpResponseMessage httpResponseMessage;
					using (new ResumableUpload.ServerErrorCallback(this))
					{
						httpResponseMessage = await this.HttpClient.SendAsync(httpRequestMessage, cancellationToken).ConfigureAwait(false);
					}
					ResumableUpload.ServerErrorCallback callback = null;
					if (await this.HandleResponse(httpResponseMessage).ConfigureAwait(false))
					{
						this.UpdateProgress(new ResumableUpload.ResumableUploadProgress(UploadStatus.Completed, this.BytesServerReceived));
						return this.Progress;
					}
				}
				catch (TaskCanceledException ex)
				{
					ResumableUpload.Logger.Error(ex, "MediaUpload[{0}] - Task was canceled", new object[] { this.UploadUri });
					this.UpdateProgress(new ResumableUpload.ResumableUploadProgress(ex, this.BytesServerReceived));
					throw ex;
				}
				catch (Exception ex2)
				{
					ResumableUpload.Logger.Error(ex2, "MediaUpload[{0}] - Exception occurred while resuming uploading media", new object[] { this.UploadUri });
					this.UpdateProgress(new ResumableUpload.ResumableUploadProgress(ex2, this.BytesServerReceived));
					return this.Progress;
				}
				uploadProgress = await this.UploadCoreAsync(cancellationToken).ConfigureAwait(false);
			}
			return uploadProgress;
		}

		/// <summary>The core logic for uploading a stream. It is used by the upload and resume methods.</summary>
		// Token: 0x0600002A RID: 42 RVA: 0x000023D8 File Offset: 0x000005D8
		private async Task<IUploadProgress> UploadCoreAsync(CancellationToken cancellationToken)
		{
			try
			{
				using (new ResumableUpload.ServerErrorCallback(this))
				{
					while (!(await this.SendNextChunkAsync(this.ContentStream, cancellationToken).ConfigureAwait(false)))
					{
						this.UpdateProgress(new ResumableUpload.ResumableUploadProgress(UploadStatus.Uploading, this.BytesServerReceived));
					}
					this.UpdateProgress(new ResumableUpload.ResumableUploadProgress(UploadStatus.Completed, this.BytesServerReceived));
				}
				ResumableUpload.ServerErrorCallback callback = null;
			}
			catch (TaskCanceledException ex)
			{
				ResumableUpload.Logger.Error(ex, "MediaUpload[{0}] - Task was canceled", new object[] { this.UploadUri });
				this.UpdateProgress(new ResumableUpload.ResumableUploadProgress(ex, this.BytesServerReceived));
				throw ex;
			}
			catch (Exception ex2)
			{
				ResumableUpload.Logger.Error(ex2, "MediaUpload[{0}] - Exception occurred while uploading media", new object[] { this.UploadUri });
				this.UpdateProgress(new ResumableUpload.ResumableUploadProgress(ex2, this.BytesServerReceived));
			}
			return this.Progress;
		}

		/// <summary>
		/// Initiates the resumable upload session and returns the session URI, or upload URI.
		/// See https://developers.google.com/drive/manage-uploads#start-resumable and
		/// https://cloud.google.com/storage/docs/json_api/v1/how-tos/resumable-upload#start-resumable for more information.
		/// </summary>
		/// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
		/// <returns>
		/// The task containing the session URI to use for the resumable upload.
		/// </returns>
		// Token: 0x0600002B RID: 43
		public abstract Task<Uri> InitiateSessionAsync(CancellationToken cancellationToken = default(CancellationToken));

		/// <summary>
		/// Process a response from the final upload chunk call.
		/// </summary>
		/// <param name="httpResponse">The response body from the final uploaded chunk.</param>
		// Token: 0x0600002C RID: 44 RVA: 0x00002425 File Offset: 0x00000625
		protected virtual void ProcessResponse(HttpResponseMessage httpResponse)
		{
		}

		/// <summary>Uploads the next chunk of data to the server.</summary>
		/// <returns><c>True</c> if the entire media has been completely uploaded.</returns>
		// Token: 0x0600002D RID: 45 RVA: 0x00002428 File Offset: 0x00000628
		protected async Task<bool> SendNextChunkAsync(Stream stream, CancellationToken cancellationToken)
		{
			cancellationToken.ThrowIfCancellationRequested();
			HttpRequestMessage httpRequestMessage = new RequestBuilder
			{
				BaseUri = this.UploadUri,
				Method = "PUT"
			}.CreateRequest();
			int num = (this.ContentStream.CanSeek ? this.PrepareNextChunkKnownSize(httpRequestMessage, stream, cancellationToken) : this.PrepareNextChunkUnknownSize(httpRequestMessage, stream, cancellationToken));
			this.BytesClientSent = this.BytesServerReceived + (long)num;
			ResumableUpload.Logger.Debug("MediaUpload[{0}] - Sending bytes={1}-{2}", new object[]
			{
				this.UploadUri,
				this.BytesServerReceived,
				this.BytesClientSent - 1L
			});
			HttpResponseMessage httpResponseMessage = await this.HttpClient.SendAsync(httpRequestMessage, cancellationToken).ConfigureAwait(false);
			return await this.HandleResponse(httpResponseMessage).ConfigureAwait(false);
		}

		/// <summary>Handles a media upload HTTP response.</summary>
		/// <returns><c>True</c> if the entire media has been completely uploaded.</returns>
		// Token: 0x0600002E RID: 46 RVA: 0x00002480 File Offset: 0x00000680
		private async Task<bool> HandleResponse(HttpResponseMessage response)
		{
			bool flag;
			if (response.IsSuccessStatusCode)
			{
				this.MediaCompleted(response);
				flag = true;
			}
			else
			{
				if (response.StatusCode != (HttpStatusCode)308)
				{
					throw await this.ExceptionForResponseAsync(response).ConfigureAwait(false);
				}
				IEnumerable<string> value = response.Headers.FirstOrDefault<KeyValuePair<string, IEnumerable<string>>>((KeyValuePair<string, IEnumerable<string>> x) => x.Key == "Range").Value;
				string text = ((value != null) ? value.First<string>() : null);
				this.BytesServerReceived = this.GetNextByte(text);
				ResumableUpload.Logger.Debug("MediaUpload[{0}] - {1} Bytes were sent successfully", new object[] { this.UploadUri, this.BytesServerReceived });
				flag = false;
			}
			return flag;
		}

		/// <summary>
		/// Creates a <see cref="T:Google.GoogleApiException" /> instance using the error response from the server.
		/// </summary>
		/// <param name="response">The error response.</param>
		/// <returns>An exception which can be thrown by the caller.</returns>
		// Token: 0x0600002F RID: 47 RVA: 0x000024CD File Offset: 0x000006CD
		protected Task<GoogleApiException> ExceptionForResponseAsync(HttpResponseMessage response)
		{
			ResumableUploadOptions options = this.Options;
			ISerializer serializer = ((options != null) ? options.Serializer : null);
			ResumableUploadOptions options2 = this.Options;
			return MediaApiErrorHandling.ExceptionForResponseAsync(serializer, (options2 != null) ? options2.ServiceName : null, response);
		}

		/// <summary>A callback when the media was uploaded successfully.</summary>
		// Token: 0x06000030 RID: 48 RVA: 0x000024F9 File Offset: 0x000006F9
		private void MediaCompleted(HttpResponseMessage response)
		{
			ResumableUpload.Logger.Debug("MediaUpload[{0}] - media was uploaded successfully", new object[] { this.UploadUri });
			this.ProcessResponse(response);
			this.BytesServerReceived = this.StreamLength;
			this.LastMediaRequest = null;
		}

		/// <summary>Prepares the given request with the next chunk in case the steam length is unknown.</summary>
		// Token: 0x06000031 RID: 49 RVA: 0x00002534 File Offset: 0x00000734
		private int PrepareNextChunkUnknownSize(HttpRequestMessage request, Stream stream, CancellationToken cancellationToken)
		{
			if (this.LastMediaRequest == null)
			{
				this.LastMediaRequest = new byte[this.ChunkSize + 1];
				this.LastMediaLength = 0;
			}
			int num = (int)(this.BytesClientSent - this.BytesServerReceived) + Math.Max(0, this.LastMediaLength - this.ChunkSize);
			if (this.LastMediaLength != num)
			{
				Buffer.BlockCopy(this.LastMediaRequest, this.LastMediaLength - num, this.LastMediaRequest, 0, num);
				this.LastMediaLength = num;
			}
			while (this.LastMediaLength < this.ChunkSize + 1 && this.StreamLength == -1L)
			{
				cancellationToken.ThrowIfCancellationRequested();
				int num2 = Math.Min(this.BufferSize, this.ChunkSize + 1 - this.LastMediaLength);
				int num3 = stream.Read(this.LastMediaRequest, this.LastMediaLength, num2);
				this.LastMediaLength += num3;
				if (num3 == 0)
				{
					this.StreamLength = this.BytesServerReceived + (long)this.LastMediaLength;
				}
			}
			int num4 = Math.Min(this.ChunkSize, this.LastMediaLength);
			request.Content = new ByteArrayContent(this.LastMediaRequest, 0, num4)
			{
				Headers = { 
				{
					"Content-Range",
					this.GetContentRangeHeader(this.BytesServerReceived, (long)num4)
				} }
			};
			return num4;
		}

		/// <summary>Prepares the given request with the next chunk in case the steam length is known.</summary>
		// Token: 0x06000032 RID: 50 RVA: 0x00002674 File Offset: 0x00000874
		private int PrepareNextChunkKnownSize(HttpRequestMessage request, Stream stream, CancellationToken cancellationToken)
		{
			int num = (int)Math.Min(this.StreamLength - this.BytesServerReceived, (long)this.ChunkSize);
			byte[] array = new byte[Math.Min(num, this.BufferSize)];
			if (stream.Position != this.BytesServerReceived)
			{
				stream.Position = this.BytesServerReceived;
			}
			MemoryStream memoryStream = new MemoryStream(num);
			int num2 = 0;
			for (;;)
			{
				cancellationToken.ThrowIfCancellationRequested();
				int num3 = stream.Read(array, 0, Math.Min(array.Length, num - num2));
				if (num3 == 0)
				{
					break;
				}
				memoryStream.Write(array, 0, num3);
				num2 += num3;
			}
			memoryStream.Position = 0L;
			request.Content = new StreamContent(memoryStream);
			request.Content.Headers.Add("Content-Range", this.GetContentRangeHeader(this.BytesServerReceived, (long)num));
			return num;
		}

		/// <summary>Returns the next byte index need to be sent.</summary>
		// Token: 0x06000033 RID: 51 RVA: 0x0000273A File Offset: 0x0000093A
		private long GetNextByte(string range)
		{
			if (range != null)
			{
				return long.Parse(range.Substring(range.IndexOf('-') + 1)) + 1L;
			}
			return 0L;
		}

		/// <summary>
		/// Build a content range header of the form: "bytes X-Y/T" where:
		/// <list type="">
		/// <item>X is the first byte being sent.</item>
		/// <item>Y is the last byte in the range being sent (inclusive).</item>
		/// <item>T is the total number of bytes in the range or * for unknown size.</item>
		/// </list>
		/// </summary>
		/// <remarks>
		/// See: RFC2616 HTTP/1.1, Section 14.16 Header Field Definitions, Content-Range
		/// http://www.w3.org/Protocols/rfc2616/rfc2616-sec14.html#sec14.16
		/// </remarks>
		/// <param name="chunkStart">Start of the chunk.</param>
		/// <param name="chunkSize">Size of the chunk being sent.</param>
		/// <returns>The content range header value.</returns>
		// Token: 0x06000034 RID: 52 RVA: 0x0000275C File Offset: 0x0000095C
		private string GetContentRangeHeader(long chunkStart, long chunkSize)
		{
			string text = ((this.StreamLength < 0L) ? "*" : this.StreamLength.ToString());
			if (chunkStart == 0L && chunkSize == 0L && this.StreamLength == 0L)
			{
				return "bytes */0";
			}
			long num = chunkStart + chunkSize - 1L;
			return string.Format("bytes {0}-{1}/{2}", chunkStart, num, text);
		}

		/// <summary>The class logger.</summary>
		// Token: 0x0400000C RID: 12
		private static readonly ILogger Logger = ApplicationContext.Logger.ForType<ResumableUpload>();

		// Token: 0x0400000D RID: 13
		private const int KB = 1024;

		// Token: 0x0400000E RID: 14
		private const int MB = 1048576;

		/// <summary>Minimum chunk size (except the last one). Default value is 256*KB.</summary>
		// Token: 0x0400000F RID: 15
		public const int MinimumChunkSize = 262144;

		/// <summary>Default chunk size. Default value is 10*MB.</summary>
		// Token: 0x04000010 RID: 16
		public const int DefaultChunkSize = 10485760;

		/// <summary>
		/// Defines how many bytes are read from the input stream in each stream read action. 
		/// The read will continue until we read <see cref="F:Google.Apis.Upload.ResumableUpload.MinimumChunkSize" /> or we reached the end of the stream.
		/// </summary>
		// Token: 0x04000011 RID: 17
		internal int BufferSize = 4096;

		/// <summary>Indicates the stream's size is unknown.</summary>
		// Token: 0x04000012 RID: 18
		private const int UnknownSize = -1;

		/// <summary>Content-Range header value for the body upload of zero length files.</summary>
		// Token: 0x04000013 RID: 19
		private const string ZeroByteContentRangeHeader = "bytes */0";

		/// <summary>Change this value ONLY for testing purposes!</summary>
		// Token: 0x0400001D RID: 29
		[VisibleForTestOnly]
		protected int chunkSize = 10485760;

		// Token: 0x02000019 RID: 25
		private sealed class InitiatedResumableUpload : ResumableUpload
		{
			// Token: 0x060000DF RID: 223 RVA: 0x00003E46 File Offset: 0x00002046
			public InitiatedResumableUpload(Uri uploadUri, Stream contentStream, ResumableUploadOptions options)
				: base(contentStream, options)
			{
				this._initiatedUploadUri = uploadUri;
			}

			// Token: 0x060000E0 RID: 224 RVA: 0x00003E57 File Offset: 0x00002057
			public override Task<Uri> InitiateSessionAsync(CancellationToken cancellationToken = default(CancellationToken))
			{
				return Task.FromResult<Uri>(this._initiatedUploadUri);
			}

			// Token: 0x04000054 RID: 84
			private Uri _initiatedUploadUri;
		}

		/// <summary>
		/// Callback class that is invoked on abnormal response or an exception.
		/// This class changes the request to query the current status of the upload in order to find how many bytes  
		/// were successfully uploaded before the error occurred.
		/// See https://developers.google.com/drive/manage-uploads#resume-upload for more details.
		/// </summary>
		// Token: 0x0200001A RID: 26
		private class ServerErrorCallback : IHttpUnsuccessfulResponseHandler, IHttpExceptionHandler, IDisposable
		{
			// Token: 0x17000047 RID: 71
			// (get) Token: 0x060000E1 RID: 225 RVA: 0x00003E64 File Offset: 0x00002064
			// (set) Token: 0x060000E2 RID: 226 RVA: 0x00003E6C File Offset: 0x0000206C
			private ResumableUpload Owner { get; set; }

			/// <summary>
			/// Constructs a new callback and register it as unsuccessful response handler and exception handler on the 
			/// configurable message handler.
			/// </summary>
			// Token: 0x060000E3 RID: 227 RVA: 0x00003E75 File Offset: 0x00002075
			public ServerErrorCallback(ResumableUpload resumable)
			{
				this.Owner = resumable;
				this.Owner.HttpClient.MessageHandler.AddUnsuccessfulResponseHandler(this);
				this.Owner.HttpClient.MessageHandler.AddExceptionHandler(this);
			}

			// Token: 0x060000E4 RID: 228 RVA: 0x00003EB0 File Offset: 0x000020B0
			public Task<bool> HandleResponseAsync(HandleUnsuccessfulResponseArgs args)
			{
				bool flag = false;
				int statusCode = (int)args.Response.StatusCode;
				if (args.SupportsRetry && args.Request.RequestUri.Equals(this.Owner.UploadUri) && statusCode / 100 == 5)
				{
					flag = this.OnServerError(args.Request);
				}
				TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
				taskCompletionSource.SetResult(flag);
				return taskCompletionSource.Task;
			}

			// Token: 0x060000E5 RID: 229 RVA: 0x00003F18 File Offset: 0x00002118
			public Task<bool> HandleExceptionAsync(HandleExceptionArgs args)
			{
				bool flag = args.SupportsRetry && !args.CancellationToken.IsCancellationRequested && args.Request.RequestUri.Equals(this.Owner.UploadUri) && this.OnServerError(args.Request);
				TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
				taskCompletionSource.SetResult(flag);
				return taskCompletionSource.Task;
			}

			/// <summary>Changes the request in order to resume the interrupted upload.</summary>
			// Token: 0x060000E6 RID: 230 RVA: 0x00003F7C File Offset: 0x0000217C
			private bool OnServerError(HttpRequestMessage request)
			{
				string text = string.Format("bytes */{0}", (this.Owner.StreamLength < 0L) ? "*" : this.Owner.StreamLength.ToString());
				request.Headers.Clear();
				request.Method = HttpMethod.Put;
				request.SetEmptyContent().Headers.Add("Content-Range", text);
				return true;
			}

			// Token: 0x060000E7 RID: 231 RVA: 0x00003FEA File Offset: 0x000021EA
			public void Dispose()
			{
				this.Owner.HttpClient.MessageHandler.RemoveUnsuccessfulResponseHandler(this);
				this.Owner.HttpClient.MessageHandler.RemoveExceptionHandler(this);
			}
		}

		/// <summary>Class that communicates the progress of resumable uploads to a container.</summary>
		// Token: 0x0200001B RID: 27
		private class ResumableUploadProgress : IUploadProgress
		{
			/// <summary>
			/// Create a ResumableUploadProgress instance.
			/// </summary>
			/// <param name="status">The status of the upload.</param>
			/// <param name="bytesSent">The number of bytes sent so far.</param>
			// Token: 0x060000E8 RID: 232 RVA: 0x00004018 File Offset: 0x00002218
			public ResumableUploadProgress(UploadStatus status, long bytesSent)
			{
				this.Status = status;
				this.BytesSent = bytesSent;
			}

			/// <summary>
			/// Create a ResumableUploadProgress instance.
			/// </summary>
			/// <param name="exception">An exception that occurred during the upload.</param>
			/// <param name="bytesSent">The number of bytes sent before this exception occurred.</param>
			// Token: 0x060000E9 RID: 233 RVA: 0x0000402E File Offset: 0x0000222E
			public ResumableUploadProgress(Exception exception, long bytesSent)
			{
				this.Status = UploadStatus.Failed;
				this.BytesSent = bytesSent;
				this.Exception = exception;
			}

			// Token: 0x17000048 RID: 72
			// (get) Token: 0x060000EA RID: 234 RVA: 0x0000404B File Offset: 0x0000224B
			// (set) Token: 0x060000EB RID: 235 RVA: 0x00004053 File Offset: 0x00002253
			public UploadStatus Status { get; private set; }

			// Token: 0x17000049 RID: 73
			// (get) Token: 0x060000EC RID: 236 RVA: 0x0000405C File Offset: 0x0000225C
			// (set) Token: 0x060000ED RID: 237 RVA: 0x00004064 File Offset: 0x00002264
			public long BytesSent { get; private set; }

			// Token: 0x1700004A RID: 74
			// (get) Token: 0x060000EE RID: 238 RVA: 0x0000406D File Offset: 0x0000226D
			// (set) Token: 0x060000EF RID: 239 RVA: 0x00004075 File Offset: 0x00002275
			public Exception Exception { get; private set; }
		}

		/// <summary>
		/// Data to be passed to the application program to allow resuming an upload after a program restart.
		/// </summary>
		// Token: 0x0200001C RID: 28
		private class ResumeableUploadSessionData : IUploadSessionData
		{
			/// <summary>
			/// Create a ResumeableUploadSessionData instance to pass the UploadUri to the client.
			/// </summary>
			/// <param name="uploadUri">The resumable session URI.</param>
			// Token: 0x060000F0 RID: 240 RVA: 0x0000407E File Offset: 0x0000227E
			public ResumeableUploadSessionData(Uri uploadUri)
			{
				this.UploadUri = uploadUri;
			}

			// Token: 0x1700004B RID: 75
			// (get) Token: 0x060000F1 RID: 241 RVA: 0x0000408D File Offset: 0x0000228D
			// (set) Token: 0x060000F2 RID: 242 RVA: 0x00004095 File Offset: 0x00002295
			public Uri UploadUri { get; private set; }
		}
	}
}
