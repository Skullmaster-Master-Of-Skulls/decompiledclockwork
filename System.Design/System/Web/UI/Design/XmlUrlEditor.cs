using System;
using System.Design;
using System.Security.Permissions;

namespace System.Web.UI.Design
{
	/// <summary>Provides a user interface for selecting a URL that indicates the location of an XML file.</summary>
	// Token: 0x0200008F RID: 143
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class XmlUrlEditor : UrlEditor
	{
		/// <summary>Gets the caption to display on the selection dialog window.</summary>
		/// <returns>The caption to display on the selection dialog window.</returns>
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x00013FE9 File Offset: 0x000121E9
		protected override string Caption
		{
			get
			{
				return SR.GetString("UrlPicker_XmlCaption");
			}
		}

		/// <summary>Gets the file name filter string for the editor. This is used to determine the items that appear in the file list of the dialog box.</summary>
		/// <returns>A string that contains information about the file filtering options available in the dialog box.</returns>
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x00013FF5 File Offset: 0x000121F5
		protected override string Filter
		{
			get
			{
				return SR.GetString("UrlPicker_XmlFilter");
			}
		}

		/// <summary>Gets the options for the URL builder to use.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Design.UrlBuilderOptions" /> that indicates the options for the URL builder to use.</returns>
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x00003B0F File Offset: 0x00001D0F
		protected override UrlBuilderOptions Options
		{
			get
			{
				return UrlBuilderOptions.NoAbsolute;
			}
		}
	}
}
