using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Specifies the available types of user interfaces (UIs) for displaying Help content for a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
	// Token: 0x020005A1 RID: 1441
	public enum WebPartHelpMode
	{
		/// <summary>Opens a separate browser window, if the browser has this capability. A user must close the window before returning to the Web Parts page. </summary>
		// Token: 0x04002728 RID: 10024
		Modal,
		/// <summary>Opens a separate browser window, if the browser has this capability. A user does not have to close the window before returning to the Web page. </summary>
		// Token: 0x04002729 RID: 10025
		Modeless,
		/// <summary>Replaces the Web Parts page in the browser window.</summary>
		// Token: 0x0400272A RID: 10026
		Navigate
	}
}
