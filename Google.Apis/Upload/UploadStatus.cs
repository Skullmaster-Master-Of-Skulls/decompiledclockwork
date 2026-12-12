using System;

namespace Google.Apis.Upload
{
	/// <summary>
	/// Enum to communicate the status of an upload for progress reporting.
	/// </summary>
	// Token: 0x02000004 RID: 4
	public enum UploadStatus
	{
		/// <summary>
		/// The upload has not started.
		/// </summary>
		// Token: 0x04000007 RID: 7
		NotStarted,
		/// <summary>
		/// The upload is initializing.
		/// </summary>
		// Token: 0x04000008 RID: 8
		Starting,
		/// <summary>
		/// Data is being uploaded.
		/// </summary>
		// Token: 0x04000009 RID: 9
		Uploading,
		/// <summary>
		/// The upload completed successfully.
		/// </summary>
		// Token: 0x0400000A RID: 10
		Completed,
		/// <summary>
		/// The upload failed.
		/// </summary>
		// Token: 0x0400000B RID: 11
		Failed
	}
}
