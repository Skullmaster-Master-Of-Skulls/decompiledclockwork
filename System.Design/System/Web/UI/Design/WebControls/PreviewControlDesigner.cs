using System;
using System.Security.Permissions;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides design-time support in a visual designer for a control where the design surface must use a preview of the associated control.</summary>
	// Token: 0x020000FA RID: 250
	[SupportsPreviewControl(true)]
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class PreviewControlDesigner : ControlDesigner
	{
		/// <summary>Gets a value indicating whether the control designer uses a temporary preview control to generate the design-time HTML markup.</summary>
		/// <returns>
		///   <see langword="true" />.</returns>
		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060008CA RID: 2250 RVA: 0x00003B0F File Offset: 0x00001D0F
		protected override bool UsePreviewControl
		{
			get
			{
				return true;
			}
		}
	}
}
