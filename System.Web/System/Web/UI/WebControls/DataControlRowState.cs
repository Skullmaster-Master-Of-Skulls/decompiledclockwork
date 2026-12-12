using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Specifies the state of a row in a data control, such as <see cref="T:System.Web.UI.WebControls.DetailsView" /> or <see cref="T:System.Web.UI.WebControls.GridView" />.</summary>
	// Token: 0x020003B9 RID: 953
	[Flags]
	public enum DataControlRowState
	{
		/// <summary>Indicates that the data control row is in a normal state. The <see cref="F:System.Web.UI.WebControls.DataControlRowState.Normal" /> state is mutually exclusive with other states except the <see cref="F:System.Web.UI.WebControls.DataControlRowState.Alternate" /> state.</summary>
		// Token: 0x04001FB7 RID: 8119
		Normal = 0,
		/// <summary>Indicates that the data control row is an alternate row. </summary>
		// Token: 0x04001FB8 RID: 8120
		Alternate = 1,
		/// <summary>Indicates that the row has been selected by the user.</summary>
		// Token: 0x04001FB9 RID: 8121
		Selected = 2,
		/// <summary>Indicates that the row is in an edit state, often the result of clicking an edit button for the row. Typically, the <see cref="F:System.Web.UI.WebControls.DataControlRowState.Edit" /> and <see cref="F:System.Web.UI.WebControls.DataControlRowState.Insert" /> states are mutually exclusive.</summary>
		// Token: 0x04001FBA RID: 8122
		Edit = 4,
		/// <summary>Indicates that the row is a new row, often the result of clicking an insert button to add a new row. Typically, the <see cref="F:System.Web.UI.WebControls.DataControlRowState.Insert" /> and <see cref="F:System.Web.UI.WebControls.DataControlRowState.Edit" /> states are mutually exclusive.</summary>
		// Token: 0x04001FBB RID: 8123
		Insert = 8
	}
}
