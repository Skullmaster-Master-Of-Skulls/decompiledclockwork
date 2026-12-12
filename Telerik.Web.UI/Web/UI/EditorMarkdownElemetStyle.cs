using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This enum is used to list the valid modes for the Markdown convertion style of some elemnets (A and IMG).
	/// </summary>
	// Token: 0x02000B4D RID: 2893
	public enum EditorMarkdownElemetStyle
	{
		/// <summary>
		/// Convert corresponding element to Markdown (loosing non-convertible attributes).
		/// </summary>
		// Token: 0x04001D4D RID: 7501
		markdown = 1,
		/// <summary>
		/// Keep HTML syntax if non-convertible attributes are found.
		/// </summary>
		// Token: 0x04001D4E RID: 7502
		html
	}
}
