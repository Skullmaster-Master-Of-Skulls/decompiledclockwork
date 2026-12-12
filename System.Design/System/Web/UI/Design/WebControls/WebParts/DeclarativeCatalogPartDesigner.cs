using System;
using System.ComponentModel;
using System.Design;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;

namespace System.Web.UI.Design.WebControls.WebParts
{
	/// <summary>Provides design-time support for <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> controls.</summary>
	// Token: 0x02000145 RID: 325
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class DeclarativeCatalogPartDesigner : CatalogPartDesigner
	{
		/// <summary>Gets a collection of template groups, each containing one or more template definitions.</summary>
		/// <returns>The appended <see cref="T:System.Web.UI.Design.TemplateGroupCollection" /> associated with this class.</returns>
		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x0004ABF4 File Offset: 0x00048DF4
		public override TemplateGroupCollection TemplateGroups
		{
			get
			{
				TemplateGroupCollection templateGroups = base.TemplateGroups;
				if (this._templateGroup == null)
				{
					this._templateGroup = new TemplateGroup("WebPartsTemplate", this._catalogPart.ControlStyle);
					this._templateGroup.AddTemplateDefinition(new TemplateDefinition(this, "WebPartsTemplate", this._catalogPart, "WebPartsTemplate", this._catalogPart.ControlStyle));
				}
				templateGroups.Add(this._templateGroup);
				return templateGroups;
			}
		}

		/// <summary>Overrides the parent method to prevent rendering of the control.</summary>
		/// <returns>Either an empty string ("") or the value of <see cref="M:System.Web.UI.Design.WebControls.WebParts.DeclarativeCatalogPartDesigner.GetEmptyDesignTimeHtml" />.</returns>
		// Token: 0x06000BAC RID: 2988 RVA: 0x0004AC68 File Offset: 0x00048E68
		public override string GetDesignTimeHtml()
		{
			if (!(this._catalogPart.Parent is CatalogZoneBase))
			{
				return base.CreateInvalidParentDesignTimeHtml(typeof(CatalogPart), typeof(CatalogZoneBase));
			}
			string text = string.Empty;
			try
			{
				if (((DeclarativeCatalogPart)base.ViewControl).WebPartsTemplate == null)
				{
					text = this.GetEmptyDesignTimeHtml();
				}
				else
				{
					text = string.Empty;
				}
			}
			catch (Exception ex)
			{
				text = this.GetErrorDesignTimeHtml(ex);
			}
			return text;
		}

		/// <summary>Gets the markup to represent an empty control on the design surface.</summary>
		/// <returns>An empty markup string.</returns>
		// Token: 0x06000BAD RID: 2989 RVA: 0x0004ACE8 File Offset: 0x00048EE8
		protected override string GetEmptyDesignTimeHtml()
		{
			return base.CreatePlaceHolderDesignTimeHtml(SR.GetString("DeclarativeCatalogPartDesigner_Empty"));
		}

		/// <summary>Binds the designer to the associated <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control and sets the <see cref="F:System.Web.UI.Design.ViewFlags.TemplateEditing" /> view flag to <see langword="true" />.</summary>
		/// <param name="component">The <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control associated with the designer.</param>
		// Token: 0x06000BAE RID: 2990 RVA: 0x0004ACFA File Offset: 0x00048EFA
		public override void Initialize(IComponent component)
		{
			ControlDesigner.VerifyInitializeArgument(component, typeof(DeclarativeCatalogPart));
			base.Initialize(component);
			this._catalogPart = (DeclarativeCatalogPart)component;
			if (base.View != null)
			{
				base.View.SetFlags(ViewFlags.TemplateEditing, true);
			}
		}

		// Token: 0x04000709 RID: 1801
		private const string templateName = "WebPartsTemplate";

		// Token: 0x0400070A RID: 1802
		private DeclarativeCatalogPart _catalogPart;

		// Token: 0x0400070B RID: 1803
		private TemplateGroup _templateGroup;
	}
}
