using System;

namespace NLog.Layouts
{
	/// <summary>
	/// Specifies CSV quoting modes.
	/// </summary>
	// Token: 0x02000114 RID: 276
	public enum CsvQuotingMode
	{
		/// <summary>
		/// Quote all column.
		/// </summary>
		// Token: 0x04000248 RID: 584
		All,
		/// <summary>
		/// Quote nothing.
		/// </summary>
		// Token: 0x04000249 RID: 585
		Nothing,
		/// <summary>
		/// Quote only whose values contain the quote symbol or
		/// the separator.
		/// </summary>
		// Token: 0x0400024A RID: 586
		Auto
	}
}
