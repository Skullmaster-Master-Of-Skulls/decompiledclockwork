using System;

namespace NLog.Targets
{
	/// <summary>
	/// Modes of archiving files based on time.
	/// </summary>
	// Token: 0x0200015A RID: 346
	public enum FileArchivePeriod
	{
		/// <summary>
		/// Don't archive based on time.
		/// </summary>
		// Token: 0x0400033C RID: 828
		None,
		/// <summary>
		/// AddToArchive every year.
		/// </summary>
		// Token: 0x0400033D RID: 829
		Year,
		/// <summary>
		/// AddToArchive every month.
		/// </summary>
		// Token: 0x0400033E RID: 830
		Month,
		/// <summary>
		/// AddToArchive daily.
		/// </summary>
		// Token: 0x0400033F RID: 831
		Day,
		/// <summary>
		/// AddToArchive every hour.
		/// </summary>
		// Token: 0x04000340 RID: 832
		Hour,
		/// <summary>
		/// AddToArchive every minute.
		/// </summary>
		// Token: 0x04000341 RID: 833
		Minute
	}
}
