using System;
using System.Security.Permissions;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides design-time support in a visual designer for the <see cref="T:System.Web.UI.WebControls.Substitution" /> control.</summary>
	// Token: 0x02000123 RID: 291
	[SupportsPreviewControl(true)]
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class SubstitutionDesigner : ControlDesigner
	{
		/// <summary>Gets the HTML markup that is used to represent the control at design time.</summary>
		/// <returns>The HTML markup used to represent the control at design time.</returns>
		// Token: 0x06000A99 RID: 2713 RVA: 0x00043368 File Offset: 0x00041568
		public override string GetDesignTimeHtml()
		{
			return this.GetEmptyDesignTimeHtml();
		}
	}
}
