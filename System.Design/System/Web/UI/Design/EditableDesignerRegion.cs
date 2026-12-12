using System;

namespace System.Web.UI.Design
{
	/// <summary>Represents an editable content region within the design-time markup for the associated control.</summary>
	// Token: 0x0200003B RID: 59
	public class EditableDesignerRegion : DesignerRegion
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.EditableDesignerRegion" /> class using the given owner and name.</summary>
		/// <param name="owner">A <see cref="T:System.Web.UI.Design.ControlDesigner" /> object, or a designer that derives from <see cref="T:System.Web.UI.Design.ControlDesigner" />.</param>
		/// <param name="name">The name of the region.</param>
		// Token: 0x0600020C RID: 524 RVA: 0x0000DBE9 File Offset: 0x0000BDE9
		public EditableDesignerRegion(ControlDesigner owner, string name)
			: this(owner, name, false)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Web.UI.Design.EditableDesignerRegion" /> class using the given owner and name and the initial value of the <see cref="P:System.Web.UI.Design.EditableDesignerRegion.ServerControlsOnly" /> property.</summary>
		/// <param name="owner">A <see cref="T:System.Web.UI.Design.ControlDesigner" /> object, or a designer that derives from <see cref="T:System.Web.UI.Design.ControlDesigner" />.</param>
		/// <param name="name">The name of the region.</param>
		/// <param name="serverControlsOnly">
		///   <see langword="true" /> to have the region accept only Web server controls for content; otherwise, <see langword="false" />.</param>
		// Token: 0x0600020D RID: 525 RVA: 0x0000DBF4 File Offset: 0x0000BDF4
		public EditableDesignerRegion(ControlDesigner owner, string name, bool serverControlsOnly)
			: base(owner, name)
		{
			this._serverControlsOnly = serverControlsOnly;
		}

		/// <summary>Gets or sets the HTML markup for the content of the region.</summary>
		/// <returns>HTML markup representing the content of the <see cref="T:System.Web.UI.Design.EditableDesignerRegion" /> object.</returns>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600020E RID: 526 RVA: 0x0000DC05 File Offset: 0x0000BE05
		// (set) Token: 0x0600020F RID: 527 RVA: 0x0000DC13 File Offset: 0x0000BE13
		public virtual string Content
		{
			get
			{
				return base.Designer.GetEditableDesignerRegionContent(this);
			}
			set
			{
				base.Designer.SetEditableDesignerRegionContent(this, value);
			}
		}

		/// <summary>Gets or sets a value indicating whether the region can accept only Web server controls.</summary>
		/// <returns>
		///   <see langword="true" /> if the region can contain only Web server controls; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000210 RID: 528 RVA: 0x0000DC22 File Offset: 0x0000BE22
		// (set) Token: 0x06000211 RID: 529 RVA: 0x0000DC2A File Offset: 0x0000BE2A
		public bool ServerControlsOnly
		{
			get
			{
				return this._serverControlsOnly;
			}
			set
			{
				this._serverControlsOnly = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the region can be bound to a data source.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Web.UI.Design.EditableDesignerRegion" /> content supports binding to a data source; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000212 RID: 530 RVA: 0x0000DC33 File Offset: 0x0000BE33
		// (set) Token: 0x06000213 RID: 531 RVA: 0x0000DC3B File Offset: 0x0000BE3B
		public virtual bool SupportsDataBinding
		{
			get
			{
				return this._supportsDataBinding;
			}
			set
			{
				this._supportsDataBinding = value;
			}
		}

		/// <summary>Returns a <see cref="T:System.Web.UI.Design.ViewRendering" /> object containing the design-time HTML markup for the given control.</summary>
		/// <param name="control">The control for which to get the <see cref="T:System.Web.UI.Design.ViewRendering" /> object for the current region.</param>
		/// <returns>A <see cref="T:System.Web.UI.Design.ViewRendering" /> object.</returns>
		// Token: 0x06000214 RID: 532 RVA: 0x0000DC44 File Offset: 0x0000BE44
		public virtual ViewRendering GetChildViewRendering(Control control)
		{
			return ControlDesigner.GetViewRendering(control);
		}

		// Token: 0x04000139 RID: 313
		private bool _serverControlsOnly;

		// Token: 0x0400013A RID: 314
		private bool _supportsDataBinding;
	}
}
