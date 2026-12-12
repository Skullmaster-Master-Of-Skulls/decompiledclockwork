using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The frame attribute for a table specifies which sides of the frame surrounding
	/// the table will be visible.
	/// </summary>
	// Token: 0x0200117E RID: 4478
	public enum GridTableFrame
	{
		/// <summary>No sides.</summary>
		// Token: 0x0400301D RID: 12317
		Void,
		/// <summary>The top side only.</summary>
		// Token: 0x0400301E RID: 12318
		Above,
		/// <summary>The bottom side only.</summary>
		// Token: 0x0400301F RID: 12319
		Below,
		/// <summary>The top and bottom sides only.</summary>
		// Token: 0x04003020 RID: 12320
		HSides,
		/// <summary>The left-hand side only.</summary>
		// Token: 0x04003021 RID: 12321
		LHS,
		/// <summary>The right-hand side only.</summary>
		// Token: 0x04003022 RID: 12322
		RHS,
		/// <summary>The right and left sides only.</summary>
		// Token: 0x04003023 RID: 12323
		VSides,
		/// <summary>All four sides.</summary>
		// Token: 0x04003024 RID: 12324
		Box,
		/// <summary>All four sides</summary>
		// Token: 0x04003025 RID: 12325
		Border
	}
}
