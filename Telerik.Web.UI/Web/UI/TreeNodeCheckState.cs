using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the checked state of <see cref="T:Telerik.Web.UI.RadTreeNode" />.
	/// </summary>
	// Token: 0x02001B5D RID: 7005
	public enum TreeNodeCheckState
	{
		/// <summary>
		/// The <see cref="T:Telerik.Web.UI.RadTreeNode" /> is not checked
		/// </summary>
		// Token: 0x04004BE5 RID: 19429
		Unchecked,
		/// <summary>
		/// The <see cref="T:Telerik.Web.UI.RadTreeNode" /> is checked
		/// </summary>
		// Token: 0x04004BE6 RID: 19430
		Checked,
		/// <summary>
		/// The <see cref="T:Telerik.Web.UI.RadTreeNode" /> is in Indeterminate mode (some of its child nodes is not checked)
		/// </summary>
		// Token: 0x04004BE7 RID: 19431
		Indeterminate
	}
}
