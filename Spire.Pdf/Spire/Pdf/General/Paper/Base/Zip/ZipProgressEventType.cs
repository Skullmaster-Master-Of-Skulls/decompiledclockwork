using System;

namespace Spire.Pdf.General.Paper.Base.Zip
{
	// Token: 0x02000165 RID: 357
	internal enum ZipProgressEventType
	{
		// Token: 0x04000A91 RID: 2705
		Adding_Started,
		// Token: 0x04000A92 RID: 2706
		Adding_AfterAddEntry,
		// Token: 0x04000A93 RID: 2707
		Adding_Completed,
		// Token: 0x04000A94 RID: 2708
		Reading_Started,
		// Token: 0x04000A95 RID: 2709
		Reading_BeforeReadEntry,
		// Token: 0x04000A96 RID: 2710
		Reading_AfterReadEntry,
		// Token: 0x04000A97 RID: 2711
		Reading_Completed,
		// Token: 0x04000A98 RID: 2712
		Reading_ArchiveBytesRead,
		// Token: 0x04000A99 RID: 2713
		Saving_Started,
		// Token: 0x04000A9A RID: 2714
		Saving_BeforeWriteEntry,
		// Token: 0x04000A9B RID: 2715
		Saving_AfterWriteEntry,
		// Token: 0x04000A9C RID: 2716
		Saving_Completed,
		// Token: 0x04000A9D RID: 2717
		Saving_AfterSaveTempArchive,
		// Token: 0x04000A9E RID: 2718
		Saving_BeforeRenameTempArchive,
		// Token: 0x04000A9F RID: 2719
		Saving_AfterRenameTempArchive,
		// Token: 0x04000AA0 RID: 2720
		Saving_AfterCompileSelfExtractor,
		// Token: 0x04000AA1 RID: 2721
		Saving_EntryBytesRead,
		// Token: 0x04000AA2 RID: 2722
		Extracting_BeforeExtractEntry,
		// Token: 0x04000AA3 RID: 2723
		Extracting_AfterExtractEntry,
		// Token: 0x04000AA4 RID: 2724
		Extracting_ExtractEntryWouldOverwrite,
		// Token: 0x04000AA5 RID: 2725
		Extracting_EntryBytesWritten,
		// Token: 0x04000AA6 RID: 2726
		Extracting_BeforeExtractAll,
		// Token: 0x04000AA7 RID: 2727
		Extracting_AfterExtractAll,
		// Token: 0x04000AA8 RID: 2728
		Error_Saving
	}
}
