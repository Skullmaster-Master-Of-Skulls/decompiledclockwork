using System;

namespace Telerik.Web.UI.Upload
{
	/// <summary>
	/// This enum specifies the ProgressIndicators.
	/// </summary>
	// Token: 0x02001B7D RID: 7037
	[Flags]
	public enum ProgressIndicators
	{
		/// <summary>
		/// ProgressIndicators is set to None.
		///             </summary>
		///             <value> None = 0</value>
		// Token: 0x04004C46 RID: 19526
		None = 0,
		/// <summary>
		/// ProgressIndicators is set to TotalProgressBar.
		///             </summary>
		///             <value> TotalProgressBar = 1</value>
		// Token: 0x04004C47 RID: 19527
		TotalProgressBar = 1,
		/// <summary>
		/// ProgressIndicators is set to TotalProgress.
		///             </summary>
		///             <value>  TotalProgress = 2</value>
		// Token: 0x04004C48 RID: 19528
		TotalProgress = 2,
		/// <summary>
		/// ProgressIndicators is set to TotalProgressPercent.
		///             </summary>
		///             <value> TotalProgressPercent = 4</value>
		// Token: 0x04004C49 RID: 19529
		TotalProgressPercent = 4,
		/// <summary>
		/// ProgressIndicators is set to RequestSize.
		///             </summary>
		///             <value> RequestSize = 8</value>
		// Token: 0x04004C4A RID: 19530
		RequestSize = 8,
		/// <summary>
		/// ProgressIndicators is set to FilesCountBar.
		///             </summary>
		///             <value> FilesCountBar = 16</value>
		// Token: 0x04004C4B RID: 19531
		FilesCountBar = 16,
		/// <summary>
		/// ProgressIndicators is set to FilesCount.
		///             </summary>
		///             <value>  FilesCount = 32</value>
		// Token: 0x04004C4C RID: 19532
		FilesCount = 32,
		/// <summary>
		/// ProgressIndicators is set to FilesCountPercent.
		///             </summary>
		///             <value> FilesCountPercent = 64</value>
		// Token: 0x04004C4D RID: 19533
		FilesCountPercent = 64,
		/// <summary>
		/// ProgressIndicators is set to SelectedFilesCount.
		///             </summary>
		///             <value>  SelectedFilesCount = 128</value>
		// Token: 0x04004C4E RID: 19534
		SelectedFilesCount = 128,
		/// <summary>
		/// ProgressIndicators is set to CurrentFileName.
		///             </summary>
		///             <value> CurrentFileName = 256</value>
		// Token: 0x04004C4F RID: 19535
		CurrentFileName = 256,
		/// <summary>
		/// ProgressIndicators is set to TimeElapsed.
		///             </summary>
		///             <value> TimeElapsed = 512</value>
		// Token: 0x04004C50 RID: 19536
		TimeElapsed = 512,
		/// <summary>
		/// ProgressIndicators is set to TimeEstimated.
		///             </summary>
		///             <value> TimeEstimated = 1024</value>
		// Token: 0x04004C51 RID: 19537
		TimeEstimated = 1024,
		/// <summary>
		/// ProgressIndicators is set to TransferSpeed.
		///             </summary>
		///             <value> TransferSpeed = 2048</value>
		// Token: 0x04004C52 RID: 19538
		TransferSpeed = 2048
	}
}
