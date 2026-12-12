using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;

namespace System.Web.UI.Design.WebControls.WebParts
{
	/// <summary>Provides design-time support in a visual designer for a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control.</summary>
	// Token: 0x0200014D RID: 333
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class PageCatalogPartDesigner : CatalogPartDesigner
	{
		/// <summary>Retrieves the HTML that is used to represent the control at design time.</summary>
		/// <returns>The HTML markup used to represent the control at design time.</returns>
		// Token: 0x06000BCA RID: 3018 RVA: 0x0004B349 File Offset: 0x00049549
		public override string GetDesignTimeHtml()
		{
			if (!(this._catalogPart.Parent is CatalogZoneBase))
			{
				return base.CreateInvalidParentDesignTimeHtml(typeof(CatalogPart), typeof(CatalogZoneBase));
			}
			return string.Empty;
		}

		/// <summary>Prepares the designer to view, edit, and design the <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control.</summary>
		/// <param name="component">The <see cref="T:System.ComponentModel.IComponent" /> to initialize.</param>
		// Token: 0x06000BCB RID: 3019 RVA: 0x0004B37D File Offset: 0x0004957D
		public override void Initialize(IComponent component)
		{
			ControlDesigner.VerifyInitializeArgument(component, typeof(PageCatalogPart));
			this._catalogPart = (PageCatalogPart)component;
			base.Initialize(component);
		}

		// Token: 0x04000714 RID: 1812
		private PageCatalogPart _catalogPart;
	}
}
