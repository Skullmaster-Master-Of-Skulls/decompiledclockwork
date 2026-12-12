using System;

namespace Telerik.Web.UI.ImageEditor
{
	/// <summary>
	/// Specifies the control (panel) used for loading the ImageEditor tool dialogs. It can use UpdatePanel(AjaxPanel), XmlHttpPanel and RadAjaxPanel.
	/// The default value is AjaxPanel, which means asp:UpdatePanel will be used.
	/// </summary>
	// Token: 0x02000E43 RID: 3651
	public enum ToolsLoadPanelTypes
	{
		/// <summary>
		/// (Default Value) ASP.NET UpdatePanel is used to load the tools dialogs.
		/// </summary>
		// Token: 0x040026CB RID: 9931
		AjaxPanel,
		/// <summary>
		/// Telerik RadXmlHttpPanel is used to load the tools dialogs.
		/// </summary>
		// Token: 0x040026CC RID: 9932
		XmlHttpPanel,
		/// <summary>
		/// Telerik RadAjaxPanel is used to load the tools dialogs.
		/// </summary>
		// Token: 0x040026CD RID: 9933
		RadAjaxPanel
	}
}
