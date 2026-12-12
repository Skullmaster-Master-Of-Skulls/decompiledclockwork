using System;

namespace Google.Apis.Download
{
	/// <summary>Enum which represents the status of the current download.</summary>
	// Token: 0x0200000B RID: 11
	public enum DownloadStatus
	{
		/// <summary>The download has not started.</summary>
		// Token: 0x04000031 RID: 49
		NotStarted,
		/// <summary>Data is being downloaded.</summary>
		// Token: 0x04000032 RID: 50
		Downloading,
		/// <summary>The download was completed successfully.</summary>
		// Token: 0x04000033 RID: 51
		Completed,
		/// <summary>The download failed.</summary>
		// Token: 0x04000034 RID: 52
		Failed
	}
}
