using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Provides enumerated values to be used to indicate what element will be inserted when the [Enter] key is pressed.
	/// </summary>
	// Token: 0x02000297 RID: 663
	[Flags]
	public enum EditorNewLineModes
	{
		/// <summary>
		/// Insert a BR element.
		/// </summary>
		// Token: 0x0400062B RID: 1579
		Br = 1,
		/// <summary>
		/// Insert a P (paragraph) element.
		/// </summary>
		// Token: 0x0400062C RID: 1580
		P = 2,
		/// <summary>
		/// Insert a DIV element.
		/// </summary>
		// Token: 0x0400062D RID: 1581
		Div = 4
	}
}
