using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides design-time support in a visual designer for the <see cref="T:System.Web.UI.WebControls.View" /> control.</summary>
	// Token: 0x02000131 RID: 305
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class ViewDesigner : ContainerControlDesigner
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.WebControls.ViewDesigner" /> class.</summary>
		// Token: 0x06000B09 RID: 2825 RVA: 0x0002CBD0 File Offset: 0x0002ADD0
		public ViewDesigner()
		{
			base.FrameStyleInternal.Width = Unit.Percentage(100.0);
		}

		/// <summary>Prepares the designer to view, edit, and design the associated control.</summary>
		/// <param name="component">An <see cref="T:System.ComponentModel.IComponent" /> object.</param>
		// Token: 0x06000B0A RID: 2826 RVA: 0x000477D0 File Offset: 0x000459D0
		public override void Initialize(IComponent component)
		{
			ControlDesigner.VerifyInitializeArgument(component, typeof(View));
			base.Initialize(component);
		}

		/// <summary>Gets a value that indicates that the <see langword="nowrap" /> HTML attribute should not be used.</summary>
		/// <returns>
		///   <see langword="true" /> in all cases.</returns>
		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000B0B RID: 2827 RVA: 0x0000445B File Offset: 0x0000265B
		protected override bool NoWrap
		{
			get
			{
				return false;
			}
		}

		/// <summary>Retrieves the HTML markup to display the control and populates the collection with the current control designer regions.</summary>
		/// <param name="regions">A collection of designer regions.</param>
		/// <returns>An HTML markup string that represents the control.</returns>
		// Token: 0x06000B0C RID: 2828 RVA: 0x000477E9 File Offset: 0x000459E9
		public override string GetDesignTimeHtml(DesignerRegionCollection regions)
		{
			return this.GetDesignTimeHtmlHelper(true, regions);
		}

		/// <summary>Retrieves the HTML markup that is used to represent the control at design time.</summary>
		/// <returns>The HTML markup used to represent the control at design time.</returns>
		// Token: 0x06000B0D RID: 2829 RVA: 0x000477F3 File Offset: 0x000459F3
		public override string GetDesignTimeHtml()
		{
			return this.GetDesignTimeHtmlHelper(false, null);
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x00047800 File Offset: 0x00045A00
		private string GetDesignTimeHtmlHelper(bool useRegions, DesignerRegionCollection regions)
		{
			View view = (View)base.Component;
			if (!(view.Parent is MultiView))
			{
				return base.CreateInvalidParentDesignTimeHtml(typeof(View), typeof(MultiView));
			}
			if (useRegions)
			{
				return base.GetDesignTimeHtml(regions);
			}
			return base.GetDesignTimeHtml();
		}
	}
}
