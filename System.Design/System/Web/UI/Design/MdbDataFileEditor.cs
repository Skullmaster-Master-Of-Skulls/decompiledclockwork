using System;
using System.Design;
using System.Security.Permissions;

namespace System.Web.UI.Design
{
	/// <summary>Provides a design-time user interface for selecting a Microsoft Access database file.</summary>
	// Token: 0x02000061 RID: 97
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class MdbDataFileEditor : UrlEditor
	{
		/// <summary>Gets the caption to display on the selection dialog box.</summary>
		/// <returns>The caption text to display on the selection dialog box.</returns>
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060002EC RID: 748 RVA: 0x0000F8C6 File Offset: 0x0000DAC6
		protected override string Caption
		{
			get
			{
				return SR.GetString("MdbDataFileEditor_Caption");
			}
		}

		/// <summary>Gets the URL filter options for the editor, which is used to filter the items that appear in the URL selection dialog box.</summary>
		/// <returns>A string that represents one or more URL filter options for the dialog box.</returns>
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060002ED RID: 749 RVA: 0x0000F8D2 File Offset: 0x0000DAD2
		protected override string Filter
		{
			get
			{
				return SR.GetString("MdbDataFileEditor_Filter");
			}
		}
	}
}
