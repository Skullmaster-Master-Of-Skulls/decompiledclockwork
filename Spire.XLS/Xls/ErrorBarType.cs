using System;

namespace Spire.Xls
{
	/// <summary>
	/// Error-bar type.
	/// </summary>
	// Token: 0x020000CD RID: 205
	public enum ErrorBarType
	{
		/// <summary>
		/// Represents the Percentage error-bar source type.
		/// </summary>
		// Token: 0x0400084F RID: 2127
		Percentage = 1,
		/// <summary>
		/// Represents the FixedValue error-bar source type.
		/// </summary>
		// Token: 0x04000850 RID: 2128
		Fixed,
		/// <summary>
		/// Represents the StandardDeviation error-bar source type.
		/// </summary>
		// Token: 0x04000851 RID: 2129
		StandardDeviation,
		/// <summary>
		/// Represents the Custom error-bar source type.
		/// </summary>
		// Token: 0x04000852 RID: 2130
		Custom,
		/// <summary>
		/// Represents the StandardError error-bar source type.
		/// </summary>
		// Token: 0x04000853 RID: 2131
		StandardError
	}
}
