using System;
using System.Design;
using System.Security.Permissions;

namespace System.Web.UI.Design
{
	/// <summary>Provides a dialog box for selecting files to edit at design time.</summary>
	// Token: 0x02000080 RID: 128
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class UserControlFileEditor : UrlEditor
	{
		/// <summary>Gets the caption for the dialog box.</summary>
		/// <returns>The caption for the editor window.</returns>
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x000131B9 File Offset: 0x000113B9
		protected override string Caption
		{
			get
			{
				return SR.GetString("UserControlFileEditor_Caption");
			}
		}

		/// <summary>Gets the file name filter string used to determine the items that appear in the file list of the dialog box.</summary>
		/// <returns>A string that filters the list of files available in the dialog box, such as "*.txt".</returns>
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x000131C5 File Offset: 0x000113C5
		protected override string Filter
		{
			get
			{
				return SR.GetString("UserControlFileEditor_Filter");
			}
		}
	}
}
