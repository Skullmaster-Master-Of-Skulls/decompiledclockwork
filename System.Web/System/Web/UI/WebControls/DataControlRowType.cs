using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Specifies the function of a row in a data control, such as a <see cref="T:System.Web.UI.WebControls.DetailsView" /> or <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
	// Token: 0x020003BA RID: 954
	public enum DataControlRowType
	{
		/// <summary>A header row of a data control. Header rows cannot be data-bound.</summary>
		// Token: 0x04001FBD RID: 8125
		Header,
		/// <summary>A footer row of a data control. Footer rows cannot be data-bound.</summary>
		// Token: 0x04001FBE RID: 8126
		Footer,
		/// <summary>A data row of a data control. Only <see cref="F:System.Web.UI.WebControls.DataControlRowType.DataRow" /> rows can be data-bound.</summary>
		// Token: 0x04001FBF RID: 8127
		DataRow,
		/// <summary>A row separator. Row separators cannot be data-bound.</summary>
		// Token: 0x04001FC0 RID: 8128
		Separator,
		/// <summary>A row that displays pager buttons or a pager control. Pager rows cannot be data-bound.</summary>
		// Token: 0x04001FC1 RID: 8129
		Pager,
		/// <summary>The empty row of a data-bound control. The empty row is displayed when the data-bound control has no records to display and the <see langword="EmptyDataTemplate" /> template is not <see langword="null" />.</summary>
		// Token: 0x04001FC2 RID: 8130
		EmptyDataRow
	}
}
