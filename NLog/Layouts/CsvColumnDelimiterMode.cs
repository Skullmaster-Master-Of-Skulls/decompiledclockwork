using System;

namespace NLog.Layouts
{
	/// <summary>
	/// Specifies allowed column delimiters.
	/// </summary>
	// Token: 0x0200010F RID: 271
	public enum CsvColumnDelimiterMode
	{
		/// <summary>
		/// Automatically detect from regional settings.
		/// </summary>
		// Token: 0x04000230 RID: 560
		Auto,
		/// <summary>
		/// Comma (ASCII 44).
		/// </summary>
		// Token: 0x04000231 RID: 561
		Comma,
		/// <summary>
		/// Semicolon (ASCII 59).
		/// </summary>
		// Token: 0x04000232 RID: 562
		Semicolon,
		/// <summary>
		/// Tab character (ASCII 9).
		/// </summary>
		// Token: 0x04000233 RID: 563
		Tab,
		/// <summary>
		/// Pipe character (ASCII 124).
		/// </summary>
		// Token: 0x04000234 RID: 564
		Pipe,
		/// <summary>
		/// Space character (ASCII 32).
		/// </summary>
		// Token: 0x04000235 RID: 565
		Space,
		/// <summary>
		/// Custom string, specified by the CustomDelimiter.
		/// </summary>
		// Token: 0x04000236 RID: 566
		Custom
	}
}
