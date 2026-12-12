using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents the different data-entry modes of a <see cref="T:System.Web.UI.WebControls.FormView" /> control.</summary>
	// Token: 0x02000408 RID: 1032
	public enum FormViewMode
	{
		/// <summary>A display mode that prevents the user from modifying the values of a record.</summary>
		// Token: 0x040020FD RID: 8445
		ReadOnly,
		/// <summary>An editing mode that allows the user to update the values of an existing record.</summary>
		// Token: 0x040020FE RID: 8446
		Edit,
		/// <summary>An inserting mode that allows the user to enter the values for a new record.</summary>
		// Token: 0x040020FF RID: 8447
		Insert
	}
}
