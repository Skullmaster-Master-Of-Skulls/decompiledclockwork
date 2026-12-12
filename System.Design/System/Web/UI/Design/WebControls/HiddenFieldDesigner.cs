using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides design-time support in a visual designer for the <see cref="T:System.Web.UI.WebControls.HiddenField" /> control.</summary>
	// Token: 0x020000CE RID: 206
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class HiddenFieldDesigner : ControlDesigner
	{
		/// <summary>Gets the markup that is used to render the associated control at design time.</summary>
		/// <returns>A string containing the markup used to render the <see cref="T:System.Web.UI.WebControls.HiddenField" /> at design time.</returns>
		// Token: 0x06000713 RID: 1811 RVA: 0x0000C5B3 File Offset: 0x0000A7B3
		public override string GetDesignTimeHtml()
		{
			return base.CreatePlaceHolderDesignTimeHtml();
		}

		/// <summary>Prepares the designer to view, edit, and design the associated control.</summary>
		/// <param name="component">A <see cref="T:System.Web.UI.WebControls.HiddenField" />, which implements an <see cref="T:System.ComponentModel.IComponent" />.</param>
		// Token: 0x06000714 RID: 1812 RVA: 0x00027448 File Offset: 0x00025648
		public override void Initialize(IComponent component)
		{
			ControlDesigner.VerifyInitializeArgument(component, typeof(HiddenField));
			base.Initialize(component);
		}
	}
}
