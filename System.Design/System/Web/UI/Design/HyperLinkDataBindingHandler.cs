using System;
using System.ComponentModel.Design;
using System.Design;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design
{
	/// <summary>Provides a data-binding handler for a hyperlink property.</summary>
	// Token: 0x02000094 RID: 148
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class HyperLinkDataBindingHandler : DataBindingHandler
	{
		/// <summary>Resolves design-time data-binding for the specified control.</summary>
		/// <param name="designerHost">The <see cref="T:System.ComponentModel.Design.IDesignerHost" /> for the document that contains the control.</param>
		/// <param name="control">The <see cref="T:System.Web.UI.Control" /> to data bind.</param>
		// Token: 0x0600046D RID: 1133 RVA: 0x00014080 File Offset: 0x00012280
		public override void DataBindControl(IDesignerHost designerHost, Control control)
		{
			DataBindingCollection dataBindings = ((IDataBindingsAccessor)control).DataBindings;
			DataBinding dataBinding = dataBindings["Text"];
			DataBinding dataBinding2 = dataBindings["NavigateUrl"];
			if (dataBinding != null || dataBinding2 != null)
			{
				HyperLink hyperLink = (HyperLink)control;
				if (dataBinding != null)
				{
					hyperLink.Text = SR.GetString("Sample_Databound_Text");
				}
				if (dataBinding2 != null)
				{
					hyperLink.NavigateUrl = "url";
				}
			}
		}
	}
}
