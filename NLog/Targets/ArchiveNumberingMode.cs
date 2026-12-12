using System;

namespace NLog.Targets
{
	/// <summary>
	/// Specifies the way archive numbering is performed.
	/// </summary>
	// Token: 0x02000144 RID: 324
	public enum ArchiveNumberingMode
	{
		/// <summary>
		/// Sequence style numbering. The most recent archive has the highest number.
		/// </summary>
		// Token: 0x040002C4 RID: 708
		Sequence,
		/// <summary>
		/// Rolling style numbering (the most recent is always #0 then #1, ..., #N.
		/// </summary>
		// Token: 0x040002C5 RID: 709
		Rolling,
		/// <summary>
		/// Date style numbering.  Archives will be stamped with the prior period 
		/// (Year, Month, Day, Hour, Minute) datetime.
		/// </summary>
		// Token: 0x040002C6 RID: 710
		Date,
		/// <summary>
		/// Date and sequence style numbering.
		/// Archives will be stamped with the prior period (Year, Month, Day) datetime.
		/// The most recent archive has the highest number (in combination with the date).
		/// </summary>
		// Token: 0x040002C7 RID: 711
		DateAndSequence
	}
}
