using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;

namespace System.Web.UI.Design.WebControls.WebParts
{
	/// <summary>Provides design-time visual support for <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls.</summary>
	// Token: 0x02000151 RID: 337
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class WebPartDesigner : PartDesigner
	{
		/// <summary>Binds the designer to a control and validates that the control is a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <param name="component">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control associated with this designer.</param>
		// Token: 0x06000BDB RID: 3035 RVA: 0x0004B4D5 File Offset: 0x000496D5
		public override void Initialize(IComponent component)
		{
			ControlDesigner.VerifyInitializeArgument(component, typeof(WebPart));
			base.Initialize(component);
		}
	}
}
