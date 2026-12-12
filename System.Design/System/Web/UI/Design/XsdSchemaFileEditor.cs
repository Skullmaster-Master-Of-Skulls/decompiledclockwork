using System;
using System.Design;
using System.Security.Permissions;

namespace System.Web.UI.Design
{
	/// <summary>Provides a design-time user interface for selecting an XML schema definition file.</summary>
	// Token: 0x02000090 RID: 144
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class XsdSchemaFileEditor : UrlEditor
	{
		/// <summary>Gets the caption to display on the selection dialog box.</summary>
		/// <returns>The caption text to display on the selection dialog box.</returns>
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x00014001 File Offset: 0x00012201
		protected override string Caption
		{
			get
			{
				return SR.GetString("XsdSchemaFileEditor_Caption");
			}
		}

		/// <summary>Gets the URL filter options for the editor, which are used to filter the items that appear in the URL selection dialog box.</summary>
		/// <returns>A string that represents one or more URL filter options for the dialog box.</returns>
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x0001400D File Offset: 0x0001220D
		protected override string Filter
		{
			get
			{
				return SR.GetString("XsdSchemaFileEditor_Filter");
			}
		}
	}
}
