using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Extends design-time behavior for controls that implement the methods of the <see cref="T:System.Web.UI.WebControls.CompositeControl" /> abstract class.</summary>
	// Token: 0x020000AB RID: 171
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class CompositeControlDesigner : ControlDesigner
	{
		/// <summary>Creates the child controls of this <see cref="T:System.Web.UI.WebControls.CompositeControl" /> control.</summary>
		// Token: 0x0600052E RID: 1326 RVA: 0x00018FE4 File Offset: 0x000171E4
		protected virtual void CreateChildControls()
		{
			ICompositeControlDesignerAccessor compositeControlDesignerAccessor = (ICompositeControlDesignerAccessor)base.ViewControl;
			compositeControlDesignerAccessor.RecreateChildControls();
		}

		/// <summary>Gets the HTML that is used to represent the control at design time.</summary>
		/// <returns>The HTML that is used to represent the control at design time.</returns>
		// Token: 0x0600052F RID: 1327 RVA: 0x00019003 File Offset: 0x00017203
		public override string GetDesignTimeHtml()
		{
			this.CreateChildControls();
			return base.GetDesignTimeHtml();
		}

		/// <summary>Initializes the designer with the specified <see cref="T:System.ComponentModel.IComponent" /> object.</summary>
		/// <param name="component">The <see cref="T:System.ComponentModel.IComponent" />, which is the control associated with this designer.</param>
		// Token: 0x06000530 RID: 1328 RVA: 0x00019011 File Offset: 0x00017211
		public override void Initialize(IComponent component)
		{
			ControlDesigner.VerifyInitializeArgument(component, typeof(INamingContainer));
			base.Initialize(component);
		}
	}
}
