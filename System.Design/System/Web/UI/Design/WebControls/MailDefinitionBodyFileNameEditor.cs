using System;
using System.Design;
using System.Security.Permissions;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides an editor for selecting message body files in a <see cref="T:System.Web.UI.WebControls.MailDefinition" /> object.</summary>
	// Token: 0x020000E3 RID: 227
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class MailDefinitionBodyFileNameEditor : UrlEditor
	{
		/// <summary>Gets the caption to appear on the <see cref="T:System.Web.UI.Design.WebControls.MailDefinitionBodyFileNameEditor" /> form.</summary>
		/// <returns>A string that is the caption to appear on the editor form.</returns>
		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060007AF RID: 1967 RVA: 0x0002A145 File Offset: 0x00028345
		protected override string Caption
		{
			get
			{
				return SR.GetString("MailDefinitionBodyFileNameEditor_DefaultCaption");
			}
		}

		/// <summary>Gets the list of file types for the <see cref="T:System.Web.UI.Design.WebControls.MailDefinitionBodyFileNameEditor" /> object to accept.</summary>
		/// <returns>A string specifying a user-friendly name for each accepted file type and file specifications for each type.</returns>
		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x0002A151 File Offset: 0x00028351
		protected override string Filter
		{
			get
			{
				return SR.GetString("MailDefinitionBodyFileNameEditor_DefaultFilter");
			}
		}
	}
}
