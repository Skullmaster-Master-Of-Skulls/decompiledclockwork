using System;

namespace Spire.Xls
{
	/// <summary>
	/// Represents flags of excel ignore error indicator.
	/// </summary>
	// Token: 0x020000D7 RID: 215
	[Flags]
	public enum IgnoreErrorType
	{
		/// <summary>
		/// Represents None flag of excel ignore error indicator.
		/// </summary>
		// Token: 0x0400089E RID: 2206
		None = 0,
		/// <summary>
		/// Represents EvaluateToError flag of excel ignore error indicator.
		/// </summary>
		// Token: 0x0400089F RID: 2207
		EvaluateToError = 1,
		/// <summary>
		/// Represents EmptyCellReferences flag of excel ignore error indicator.
		/// </summary>
		// Token: 0x040008A0 RID: 2208
		EmptyCellReferences = 2,
		/// <summary>
		/// Represents NumberAsText flag of excel ignore error indicator.
		/// </summary>
		// Token: 0x040008A1 RID: 2209
		NumberAsText = 4,
		/// <summary>
		/// Represents OmittedCells flag of excel ignore error indicator.
		/// </summary>
		// Token: 0x040008A2 RID: 2210
		OmittedCells = 8,
		/// <summary>
		/// Represents InconsistentFormula flag of excel ignore error indicator.
		/// </summary>
		// Token: 0x040008A3 RID: 2211
		InconsistentFormula = 16,
		/// <summary>
		/// Represents TextDate flag of excel ignore error indicator.
		/// </summary>
		// Token: 0x040008A4 RID: 2212
		TextDate = 32,
		/// <summary>
		/// Represents UnlockedFormulaCells flag of excel ignore error indicator.
		/// </summary>
		// Token: 0x040008A5 RID: 2213
		UnlockedFormulaCells = 64,
		/// <summary>
		/// Represents All flag of excel ignore error indicator.
		/// </summary>
		// Token: 0x040008A6 RID: 2214
		All = 127
	}
}
