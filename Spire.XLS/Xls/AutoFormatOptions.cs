using System;

namespace Spire.Xls
{
	/// <summary>
	/// Represents auto format options.
	/// </summary>
	// Token: 0x020000CC RID: 204
	[Flags]
	public enum AutoFormatOptions
	{
		/// <summary>
		/// Represents number auto format option.
		/// </summary>
		// Token: 0x04000846 RID: 2118
		Number = 1,
		/// <summary>
		/// Represents border auto format option.
		/// </summary>
		// Token: 0x04000847 RID: 2119
		Border = 2,
		/// <summary>
		/// Represents font auto format option.
		/// </summary>
		// Token: 0x04000848 RID: 2120
		Font = 4,
		/// <summary>
		/// Represents patterns auto format option.
		/// </summary>
		// Token: 0x04000849 RID: 2121
		Patterns = 8,
		/// <summary>
		/// Represents alignment auto format option.
		/// </summary>
		// Token: 0x0400084A RID: 2122
		Alignment = 16,
		/// <summary>
		/// Represents width\height auto format option.
		/// </summary>
		// Token: 0x0400084B RID: 2123
		Width_Height = 32,
		/// <summary>
		/// Represents none auto format option.
		/// </summary>
		// Token: 0x0400084C RID: 2124
		None = 0,
		/// <summary>
		/// Represents all auto format option.
		/// </summary>
		// Token: 0x0400084D RID: 2125
		All = 63
	}
}
