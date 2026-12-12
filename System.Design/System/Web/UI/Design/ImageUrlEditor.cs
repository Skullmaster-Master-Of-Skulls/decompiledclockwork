using System;
using System.Design;
using System.Security.Permissions;

namespace System.Web.UI.Design
{
	/// <summary>Provides a user interface for selecting a URL that references an image.</summary>
	// Token: 0x02000056 RID: 86
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class ImageUrlEditor : UrlEditor
	{
		/// <summary>Gets the caption to display on the selection dialog window.</summary>
		/// <returns>The caption to display on the selection dialog window.</returns>
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0000F88E File Offset: 0x0000DA8E
		protected override string Caption
		{
			get
			{
				return SR.GetString("UrlPicker_ImageCaption");
			}
		}

		/// <summary>Gets the file name filter string for the editor. This string is used to determine the items that appear in the file list of the dialog box.</summary>
		/// <returns>The filter string that can be used to filter the file list of the dialog box.</returns>
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0000F89A File Offset: 0x0000DA9A
		protected override string Filter
		{
			get
			{
				return SR.GetString("UrlPicker_ImageFilter");
			}
		}
	}
}
