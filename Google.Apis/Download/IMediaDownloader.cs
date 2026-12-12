using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Google.Apis.Download
{
	/// <summary>Media download which uses download file part by part, by <see cref="P:Google.Apis.Download.IMediaDownloader.ChunkSize" />.</summary>
	// Token: 0x0200000D RID: 13
	public interface IMediaDownloader
	{
		/// <summary>An event which notifies when the download status has been changed.</summary>
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000059 RID: 89
		// (remove) Token: 0x0600005A RID: 90
		event Action<IDownloadProgress> ProgressChanged;

		/// <summary>Gets or sets the chunk size to download, it defines the size of each part.</summary>
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600005B RID: 91
		// (set) Token: 0x0600005C RID: 92
		int ChunkSize { get; set; }

		/// <summary>Downloads synchronously the given URL to the given stream.</summary>
		// Token: 0x0600005D RID: 93
		IDownloadProgress Download(string url, Stream stream);

		/// <summary>Downloads asynchronously the given URL to the given stream.</summary>
		// Token: 0x0600005E RID: 94
		Task<IDownloadProgress> DownloadAsync(string url, Stream stream);

		/// <summary>
		/// Downloads asynchronously the given URL to the given stream. This download method supports a cancellation 
		/// token to cancel a request before it was completed.
		/// </summary>
		/// <remarks>
		/// In case the download fails <see cref="P:Google.Apis.Download.IDownloadProgress.Exception" /> will contain the exception that
		/// cause the failure. The only exception which will be thrown is 
		/// <see cref="T:System.Threading.Tasks.TaskCanceledException" /> which indicates that the task was canceled.
		/// </remarks>
		// Token: 0x0600005F RID: 95
		Task<IDownloadProgress> DownloadAsync(string url, Stream stream, CancellationToken cancellationToken);
	}
}
