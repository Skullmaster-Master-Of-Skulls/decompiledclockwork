using System;
using System.Design;
using System.Security.Permissions;

namespace System.Web.UI.Design
{
	/// <summary>Provides a user interface for selecting and editing a mail file name for a property at design time.</summary>
	// Token: 0x02000060 RID: 96
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class MailFileEditor : UrlEditor
	{
		/// <summary>Gets the caption for the editor dialog.</summary>
		/// <returns>The caption for the design-time dialog box.</returns>
		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x0000F8AE File Offset: 0x0000DAAE
		protected override string Caption
		{
			get
			{
				return SR.GetString("MailFilePicker_Caption");
			}
		}

		/// <summary>Gets the file filter string for the dialog (such as "*.txt").</summary>
		/// <returns>The filter for selecting files in the design-time dialog box.</returns>
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060002EA RID: 746 RVA: 0x0000F8BA File Offset: 0x0000DABA
		protected override string Filter
		{
			get
			{
				return SR.GetString("MailFilePicker_Filter");
			}
		}
	}
}
