using System;
using System.ComponentModel;

namespace System.Data
{
	/// <summary>Describes the version of data in a <see cref="T:System.Data.DataRow" />.</summary>
	// Token: 0x020000DC RID: 220
	[Editor("Microsoft.VSDesigner.Data.Design.DataViewRowStateEditor, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[Flags]
	public enum DataViewRowState
	{
		/// <summary>None.</summary>
		// Token: 0x04000445 RID: 1093
		None = 0,
		/// <summary>An unchanged row.</summary>
		// Token: 0x04000446 RID: 1094
		Unchanged = 2,
		/// <summary>A new row.</summary>
		// Token: 0x04000447 RID: 1095
		Added = 4,
		/// <summary>A deleted row.</summary>
		// Token: 0x04000448 RID: 1096
		Deleted = 8,
		/// <summary>A current version of original data that has been modified (see <see langword="ModifiedOriginal" />).</summary>
		// Token: 0x04000449 RID: 1097
		ModifiedCurrent = 16,
		/// <summary>The original version of the data that was modified. (Although the data has since been modified, it is available as <see langword="ModifiedCurrent" />).</summary>
		// Token: 0x0400044A RID: 1098
		ModifiedOriginal = 32,
		/// <summary>Original rows including unchanged and deleted rows.</summary>
		// Token: 0x0400044B RID: 1099
		OriginalRows = 42,
		/// <summary>Current rows including unchanged, new, and modified rows. By default, <see cref="T:System.Data.DataViewRowState" /> is set to CurrentRows.</summary>
		// Token: 0x0400044C RID: 1100
		CurrentRows = 22
	}
}
