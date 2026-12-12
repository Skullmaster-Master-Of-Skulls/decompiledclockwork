using System;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides design-time support in a visual designer for the <see cref="T:System.Web.UI.WebControls.MultiView" /> Web server control.</summary>
	// Token: 0x020000EB RID: 235
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class MultiViewDesigner : ContainerControlDesigner
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.WebControls.MultiViewDesigner" /> class.</summary>
		// Token: 0x0600080E RID: 2062 RVA: 0x0002CBD0 File Offset: 0x0002ADD0
		public MultiViewDesigner()
		{
			base.FrameStyleInternal.Width = Unit.Percentage(100.0);
		}

		/// <summary>Gets a value that indicates that the <see langword="nowrap" /> HTML attribute should not be used.</summary>
		/// <returns>
		///   <see langword="true" /> in all cases.</returns>
		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x0000445B File Offset: 0x0000265B
		protected override bool NoWrap
		{
			get
			{
				return false;
			}
		}
	}
}
