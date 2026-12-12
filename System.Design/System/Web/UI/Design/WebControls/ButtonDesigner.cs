using System;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Used to provide design-time support in a visual designer for the <see cref="T:System.Web.UI.WebControls.Button" /> Web server control.</summary>
	// Token: 0x020000A2 RID: 162
	[SupportsPreviewControl(true)]
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class ButtonDesigner : ControlDesigner
	{
		/// <summary>Gets the markup that is used to render the associated control at design time.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the markup used to render the <see cref="T:System.Web.UI.WebControls.Button" /> at design time.</returns>
		// Token: 0x060004F4 RID: 1268 RVA: 0x00016D84 File Offset: 0x00014F84
		public override string GetDesignTimeHtml()
		{
			Button button = (Button)base.ViewControl;
			string text = button.Text;
			bool flag = text.Trim().Length == 0;
			if (flag)
			{
				button.Text = "[" + button.ID + "]";
			}
			string designTimeHtml = base.GetDesignTimeHtml();
			if (flag)
			{
				button.Text = text;
			}
			return designTimeHtml;
		}
	}
}
