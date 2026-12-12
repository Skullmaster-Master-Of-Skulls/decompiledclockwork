using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Wraps server controls that are not <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls so that they can appear and behave as true <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls at run time.</summary>
	// Token: 0x0200053E RID: 1342
	[ToolboxItem(false)]
	public class GenericWebPart : WebPart
	{
		/// <summary>Initializes a new instance of a <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> control by passing in a reference to a control that becomes the child control.</summary>
		/// <param name="control">A server control that becomes the child control of the <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> control instance. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="control" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="control" /> is of type <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" />.- or -
		///         <paramref name="control" /> has a <see langword="null" /> or empty <see cref="P:System.Web.UI.Control.ID" /> property.- or -
		///         <paramref name="control" /> has been output-cached.</exception>
		// Token: 0x06004485 RID: 17541 RVA: 0x000E2D90 File Offset: 0x000E0F90
		protected internal GenericWebPart(Control control)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			if (control is WebPart)
			{
				throw new ArgumentException(SR.GetString("GenericWebPart_CannotWrapWebPart"), "control");
			}
			if (control is BasePartialCachingControl)
			{
				throw new ArgumentException(SR.GetString("GenericWebPart_CannotWrapOutputCachedControl"), "control");
			}
			if (string.IsNullOrEmpty(control.ID))
			{
				throw new ArgumentException(SR.GetString("GenericWebPart_NoID", new object[] { control.GetType().FullName }));
			}
			this.ID = "gwp" + control.ID;
			this._childControl = control;
			this._childIWebPart = this._childControl as IWebPart;
			this.CopyChildAttributes();
		}

		/// <summary>Gets or sets the URL to an image that represents a <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> control in a catalog of controls.</summary>
		/// <returns>A string that represents the URL to an image used to represent the control in a catalog. The default value is an empty string ("").</returns>
		// Token: 0x1700141F RID: 5151
		// (get) Token: 0x06004486 RID: 17542 RVA: 0x000E2E50 File Offset: 0x000E1050
		// (set) Token: 0x06004487 RID: 17543 RVA: 0x000E2E6C File Offset: 0x000E106C
		public override string CatalogIconImageUrl
		{
			get
			{
				if (this._childIWebPart != null)
				{
					return this._childIWebPart.CatalogIconImageUrl;
				}
				return base.CatalogIconImageUrl;
			}
			set
			{
				if (this._childIWebPart != null)
				{
					this._childIWebPart.CatalogIconImageUrl = value;
					return;
				}
				base.CatalogIconImageUrl = value;
			}
		}

		/// <summary>Gets a reference to the child control that is wrapped by a <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> control at run time.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Control" /> that refers to the wrapped child control.</returns>
		// Token: 0x17001420 RID: 5152
		// (get) Token: 0x06004488 RID: 17544 RVA: 0x000E2E8A File Offset: 0x000E108A
		public Control ChildControl
		{
			get
			{
				return this._childControl;
			}
		}

		/// <summary>Gets or sets a brief phrase that summarizes what a control does, for use in ToolTips and catalogs of server controls.</summary>
		/// <returns>A string that briefly summarizes the control's functionality. The default value is an empty string ("").</returns>
		// Token: 0x17001421 RID: 5153
		// (get) Token: 0x06004489 RID: 17545 RVA: 0x000E2E92 File Offset: 0x000E1092
		// (set) Token: 0x0600448A RID: 17546 RVA: 0x000E2EAE File Offset: 0x000E10AE
		public override string Description
		{
			get
			{
				if (this._childIWebPart != null)
				{
					return this._childIWebPart.Description;
				}
				return base.Description;
			}
			set
			{
				if (this._childIWebPart != null)
				{
					this._childIWebPart.Description = value;
					return;
				}
				base.Description = value;
			}
		}

		/// <summary>Gets or sets the height (in pixels) of a control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> that indicates the height of the control.</returns>
		// Token: 0x17001422 RID: 5154
		// (get) Token: 0x0600448B RID: 17547 RVA: 0x000E2ECC File Offset: 0x000E10CC
		// (set) Token: 0x0600448C RID: 17548 RVA: 0x000E2EF8 File Offset: 0x000E10F8
		public override Unit Height
		{
			get
			{
				WebControl webControl = this.ChildControl as WebControl;
				if (webControl != null)
				{
					return webControl.Height;
				}
				return base.Height;
			}
			set
			{
				WebControl webControl = this.ChildControl as WebControl;
				if (webControl != null)
				{
					webControl.Height = value;
					return;
				}
				base.Height = value;
			}
		}

		/// <summary>Gets or sets the ID of a control. This value is not inheritable.</summary>
		/// <returns>A string that contains the ID of the control. </returns>
		// Token: 0x17001423 RID: 5155
		// (get) Token: 0x0600448D RID: 17549 RVA: 0x00069564 File Offset: 0x00067764
		// (set) Token: 0x0600448E RID: 17550 RVA: 0x0006956C File Offset: 0x0006776C
		public sealed override string ID
		{
			get
			{
				return base.ID;
			}
			set
			{
				base.ID = value;
			}
		}

		/// <summary>Gets a string that is concatenated with the <see cref="P:System.Web.UI.WebControls.WebParts.GenericWebPart.Title" /> property value to form a complete title for a control. </summary>
		/// <returns>A string that serves as a subtitle for the control. The default value is an empty string ("").</returns>
		// Token: 0x17001424 RID: 5156
		// (get) Token: 0x0600448F RID: 17551 RVA: 0x000E2F23 File Offset: 0x000E1123
		public override string Subtitle
		{
			get
			{
				if (this._childIWebPart != null)
				{
					return this._childIWebPart.Subtitle;
				}
				if (this._subtitle == null)
				{
					return string.Empty;
				}
				return this._subtitle;
			}
		}

		/// <summary>Gets or sets the title of a <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> control.</summary>
		/// <returns>A string that represents the title of the part control. The default value is an empty string ("").</returns>
		// Token: 0x17001425 RID: 5157
		// (get) Token: 0x06004490 RID: 17552 RVA: 0x000E2F4D File Offset: 0x000E114D
		// (set) Token: 0x06004491 RID: 17553 RVA: 0x000E2F69 File Offset: 0x000E1169
		public override string Title
		{
			get
			{
				if (this._childIWebPart != null)
				{
					return this._childIWebPart.Title;
				}
				return base.Title;
			}
			set
			{
				if (this._childIWebPart != null)
				{
					this._childIWebPart.Title = value;
					return;
				}
				base.Title = value;
			}
		}

		/// <summary>Gets or sets the URL to an image used to represent a <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> control in the control's own title bar.</summary>
		/// <returns>A string that represents the URL to an image. The default value is an empty string ("").</returns>
		// Token: 0x17001426 RID: 5158
		// (get) Token: 0x06004492 RID: 17554 RVA: 0x000E2F87 File Offset: 0x000E1187
		// (set) Token: 0x06004493 RID: 17555 RVA: 0x000E2FA3 File Offset: 0x000E11A3
		public override string TitleIconImageUrl
		{
			get
			{
				if (this._childIWebPart != null)
				{
					return this._childIWebPart.TitleIconImageUrl;
				}
				return base.TitleIconImageUrl;
			}
			set
			{
				if (this._childIWebPart != null)
				{
					this._childIWebPart.TitleIconImageUrl = value;
					return;
				}
				base.TitleIconImageUrl = value;
			}
		}

		/// <summary>Gets or sets a URL to supplemental information about a <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> control.</summary>
		/// <returns>A string that represents a URL to more information about a <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> control. The default value is an empty string ("").</returns>
		// Token: 0x17001427 RID: 5159
		// (get) Token: 0x06004494 RID: 17556 RVA: 0x000E2FC1 File Offset: 0x000E11C1
		// (set) Token: 0x06004495 RID: 17557 RVA: 0x000E2FDD File Offset: 0x000E11DD
		public override string TitleUrl
		{
			get
			{
				if (this._childIWebPart != null)
				{
					return this._childIWebPart.TitleUrl;
				}
				return base.TitleUrl;
			}
			set
			{
				if (this._childIWebPart != null)
				{
					this._childIWebPart.TitleUrl = value;
					return;
				}
				base.TitleUrl = value;
			}
		}

		/// <summary>Gets a collection of custom verbs associated with a <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerbCollection" /> that contains custom <see cref="T:System.Web.UI.WebControls.WebParts.WebPartVerb" /> objects associated with a <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> control. The default value is <see cref="F:System.Web.UI.WebControls.WebParts.WebPartVerbCollection.Empty" />.</returns>
		// Token: 0x17001428 RID: 5160
		// (get) Token: 0x06004496 RID: 17558 RVA: 0x000E2FFC File Offset: 0x000E11FC
		public override WebPartVerbCollection Verbs
		{
			get
			{
				if (this.ChildControl != null)
				{
					IWebActionable webActionable = this.ChildControl as IWebActionable;
					if (webActionable != null)
					{
						return new WebPartVerbCollection(base.Verbs, webActionable.Verbs);
					}
				}
				return base.Verbs;
			}
		}

		/// <summary>Gets a reference to the child control, to enable the control to be edited by custom <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls.</summary>
		/// <returns>An <see cref="T:System.Object" /> that consists of the child control of a <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> control. </returns>
		// Token: 0x17001429 RID: 5161
		// (get) Token: 0x06004497 RID: 17559 RVA: 0x000E3038 File Offset: 0x000E1238
		public override object WebBrowsableObject
		{
			get
			{
				IWebEditable webEditable = this.ChildControl as IWebEditable;
				if (webEditable != null)
				{
					return webEditable.WebBrowsableObject;
				}
				return this.ChildControl;
			}
		}

		/// <summary>Gets or sets the width (in pixels) of the control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> that indicates the width of the control.</returns>
		// Token: 0x1700142A RID: 5162
		// (get) Token: 0x06004498 RID: 17560 RVA: 0x000E3064 File Offset: 0x000E1264
		// (set) Token: 0x06004499 RID: 17561 RVA: 0x000E3090 File Offset: 0x000E1290
		public override Unit Width
		{
			get
			{
				WebControl webControl = this.ChildControl as WebControl;
				if (webControl != null)
				{
					return webControl.Width;
				}
				return base.Width;
			}
			set
			{
				WebControl webControl = this.ChildControl as WebControl;
				if (webControl != null)
				{
					webControl.Width = value;
					return;
				}
				base.Width = value;
			}
		}

		// Token: 0x0600449A RID: 17562 RVA: 0x000E30BC File Offset: 0x000E12BC
		private void CopyChildAttributes()
		{
			IAttributeAccessor attributeAccessor = this.ChildControl as IAttributeAccessor;
			if (attributeAccessor != null)
			{
				base.AuthorizationFilter = attributeAccessor.GetAttribute("AuthorizationFilter");
				base.CatalogIconImageUrl = attributeAccessor.GetAttribute("CatalogIconImageUrl");
				base.Description = attributeAccessor.GetAttribute("Description");
				string attribute = attributeAccessor.GetAttribute("ExportMode");
				if (attribute != null)
				{
					base.ExportMode = (WebPartExportMode)Util.GetEnumAttribute("ExportMode", attribute, typeof(WebPartExportMode));
				}
				this._subtitle = attributeAccessor.GetAttribute("Subtitle");
				base.Title = attributeAccessor.GetAttribute("Title");
				base.TitleIconImageUrl = attributeAccessor.GetAttribute("TitleIconImageUrl");
				base.TitleUrl = attributeAccessor.GetAttribute("TitleUrl");
			}
			WebControl webControl = this.ChildControl as WebControl;
			if (webControl != null)
			{
				webControl.Attributes.Remove("AuthorizationFilter");
				webControl.Attributes.Remove("CatalogIconImageUrl");
				webControl.Attributes.Remove("Description");
				webControl.Attributes.Remove("ExportMode");
				webControl.Attributes.Remove("Subtitle");
				webControl.Attributes.Remove("Title");
				webControl.Attributes.Remove("TitleIconImageUrl");
				webControl.Attributes.Remove("TitleUrl");
				return;
			}
			if (attributeAccessor != null)
			{
				attributeAccessor.SetAttribute("AuthorizationFilter", null);
				attributeAccessor.SetAttribute("CatalogIconImageUrl", null);
				attributeAccessor.SetAttribute("Description", null);
				attributeAccessor.SetAttribute("ExportMode", null);
				attributeAccessor.SetAttribute("Subtitle", null);
				attributeAccessor.SetAttribute("Title", null);
				attributeAccessor.SetAttribute("TitleIconImageUrl", null);
				attributeAccessor.SetAttribute("TitleUrl", null);
			}
		}

		/// <summary>Called by the ASP.NET page framework to notify server controls that use composition-based implementation to create any child controls they contain in preparation for posting back or rendering.</summary>
		// Token: 0x0600449B RID: 17563 RVA: 0x000E3277 File Offset: 0x000E1477
		protected internal override void CreateChildControls()
		{
			((GenericWebPart.GenericWebPartControlCollection)this.Controls).AddGenericControl(this.ChildControl);
		}

		/// <summary>Overrides the base method to create a read-only collection that consists of the child control wrapped by a <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ControlCollection" /> that contains the child control.</returns>
		// Token: 0x0600449C RID: 17564 RVA: 0x000E328F File Offset: 0x000E148F
		protected override ControlCollection CreateControlCollection()
		{
			return new GenericWebPart.GenericWebPartControlCollection(this);
		}

		/// <summary>Returns a collection of custom <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls that can be used to edit the child control of a <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> control when it is in edit mode.</summary>
		/// <returns>An <see cref="T:System.Web.UI.WebControls.WebParts.EditorPartCollection" /> that contains custom <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls associated with a server control.</returns>
		// Token: 0x0600449D RID: 17565 RVA: 0x000E3298 File Offset: 0x000E1498
		public override EditorPartCollection CreateEditorParts()
		{
			IWebEditable webEditable = this.ChildControl as IWebEditable;
			if (webEditable != null)
			{
				return new EditorPartCollection(base.CreateEditorParts(), webEditable.CreateEditorParts());
			}
			return base.CreateEditorParts();
		}

		/// <summary>Delegates rendering the contents of the control to the child control.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client. </param>
		// Token: 0x0600449E RID: 17566 RVA: 0x000E32CC File Offset: 0x000E14CC
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (base.DesignMode)
			{
				this.EnsureChildControls();
			}
			this.RenderContents(writer);
		}

		// Token: 0x04002633 RID: 9779
		internal const string IDPrefix = "gwp";

		// Token: 0x04002634 RID: 9780
		private Control _childControl;

		// Token: 0x04002635 RID: 9781
		private IWebPart _childIWebPart;

		// Token: 0x04002636 RID: 9782
		private string _subtitle;

		// Token: 0x020009EA RID: 2538
		private sealed class GenericWebPartControlCollection : ControlCollection
		{
			// Token: 0x06006D08 RID: 27912 RVA: 0x001862A2 File Offset: 0x001844A2
			public GenericWebPartControlCollection(GenericWebPart owner)
				: base(owner)
			{
				base.SetCollectionReadOnly("GenericWebPart_CannotModify");
			}

			// Token: 0x06006D09 RID: 27913 RVA: 0x001862B8 File Offset: 0x001844B8
			public void AddGenericControl(Control control)
			{
				string text = base.SetCollectionReadOnly(null);
				try
				{
					try
					{
						this.Clear();
						this.Add(control);
					}
					finally
					{
						base.SetCollectionReadOnly(text);
					}
				}
				catch
				{
					throw;
				}
			}
		}
	}
}
