using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents the HTML <see langword="scope" /> attribute for classes that represent header cells in a table. </summary>
	// Token: 0x020004E9 RID: 1257
	public enum TableHeaderScope
	{
		/// <summary>The <see langword="scope" /> attribute is not rendered for the header cell.</summary>
		// Token: 0x04002411 RID: 9233
		NotSet,
		/// <summary>The object that represents a header cell of a table is rendered with the <see langword="scope" /> attribute set to "Row".</summary>
		// Token: 0x04002412 RID: 9234
		Row,
		/// <summary>The object that represents a header cell of a table is rendered with the <see langword="scope" /> attribute set to "Column".</summary>
		// Token: 0x04002413 RID: 9235
		Column
	}
}
