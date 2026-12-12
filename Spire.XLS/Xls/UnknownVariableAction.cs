using System;

namespace Spire.Xls
{
	/// <summary>
	/// Defines action that must be taken when meeting unknown variable during template markers processing.
	/// </summary>
	// Token: 0x020000F3 RID: 243
	public enum UnknownVariableAction
	{
		/// <summary>
		/// Throws exception if no variable is defined.
		/// </summary>
		// Token: 0x040009B5 RID: 2485
		Exception,
		/// <summary>
		/// Skips processing variable and leaves it in the document.
		/// </summary>
		// Token: 0x040009B6 RID: 2486
		Skip,
		/// <summary>
		/// Replaces variable with empty string.
		/// </summary>
		// Token: 0x040009B7 RID: 2487
		ReplaceBlank
	}
}
