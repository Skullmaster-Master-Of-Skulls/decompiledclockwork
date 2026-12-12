using System;
using System.Design;
using System.Security.Permissions;

namespace System.Web.UI.Design
{
	/// <summary>Provides a design-time user interface for selecting an XML transform file.</summary>
	// Token: 0x02000091 RID: 145
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class XslTransformFileEditor : UrlEditor
	{
		/// <summary>Gets the caption to display on the selection dialog box.</summary>
		/// <returns>The caption text to display on the selection dialog box.</returns>
		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x00014019 File Offset: 0x00012219
		protected override string Caption
		{
			get
			{
				return SR.GetString("XslTransformFileEditor_Caption");
			}
		}

		/// <summary>Gets the URL filter options for the editor, which is used to filter the items that appear in the URL selection dialog box.</summary>
		/// <returns>A string that represents one or more URL filter options for the dialog box.</returns>
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x00014025 File Offset: 0x00012225
		protected override string Filter
		{
			get
			{
				return SR.GetString("XslTransformFileEditor_Filter");
			}
		}
	}
}
