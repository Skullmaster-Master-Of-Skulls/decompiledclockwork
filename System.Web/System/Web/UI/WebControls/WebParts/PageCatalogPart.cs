using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Provides a catalog that keeps references to all <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls (and other server controls contained in <see cref="T:System.Web.UI.WebControls.WebParts.WebPartZoneBase" /> zones) that a user has closed on a single Web Parts page, which enables users to add the closed controls back to the page. This class cannot be inherited.</summary>
	// Token: 0x0200054E RID: 1358
	[Designer("System.Web.UI.Design.WebControls.WebParts.PageCatalogPartDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public sealed class PageCatalogPart : CatalogPart
	{
		/// <summary>Gets or sets the title that appears in the control's title bar.</summary>
		/// <returns>A string that is used as the title of the control. The default value is a calculated control name supplied by the Web Parts control set.</returns>
		// Token: 0x17001455 RID: 5205
		// (get) Token: 0x060044FF RID: 17663 RVA: 0x000E4418 File Offset: 0x000E2618
		// (set) Token: 0x06004500 RID: 17664 RVA: 0x000D9B5E File Offset: 0x000D7D5E
		[WebSysDefaultValue("PageCatalogPart_PartTitle")]
		public override string Title
		{
			get
			{
				string text = (string)this.ViewState["Title"];
				if (text == null)
				{
					return SR.GetString("PageCatalogPart_PartTitle");
				}
				return text;
			}
			set
			{
				this.ViewState["Title"] = value;
			}
		}

		/// <summary>Returns a collection of descriptions of the available <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in a catalog.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescriptionCollection" /> that contains a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> for each closed <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control in a page catalog.</returns>
		// Token: 0x06004501 RID: 17665 RVA: 0x000E444C File Offset: 0x000E264C
		public override WebPartDescriptionCollection GetAvailableWebPartDescriptions()
		{
			if (base.DesignMode)
			{
				return PageCatalogPart.DesignModeAvailableWebParts;
			}
			if (this._availableWebPartDescriptions == null)
			{
				WebPartCollection webPartCollection;
				if (base.WebPartManager != null)
				{
					WebPartCollection closedWebParts = this.GetClosedWebParts();
					if (closedWebParts != null)
					{
						webPartCollection = closedWebParts;
					}
					else
					{
						webPartCollection = new WebPartCollection();
					}
				}
				else
				{
					webPartCollection = new WebPartCollection();
				}
				ArrayList arrayList = new ArrayList();
				foreach (object obj in webPartCollection)
				{
					WebPart webPart = (WebPart)obj;
					if (!(webPart is UnauthorizedWebPart))
					{
						WebPartDescription webPartDescription = new WebPartDescription(webPart);
						arrayList.Add(webPartDescription);
					}
				}
				this._availableWebPartDescriptions = new WebPartDescriptionCollection(arrayList);
			}
			return this._availableWebPartDescriptions;
		}

		// Token: 0x06004502 RID: 17666 RVA: 0x000E4510 File Offset: 0x000E2710
		private WebPartCollection GetClosedWebParts()
		{
			ArrayList arrayList = new ArrayList();
			WebPartCollection webParts = base.WebPartManager.WebParts;
			if (webParts != null)
			{
				foreach (object obj in webParts)
				{
					WebPart webPart = (WebPart)obj;
					if (webPart.IsClosed)
					{
						arrayList.Add(webPart);
					}
				}
			}
			return new WebPartCollection(arrayList);
		}

		/// <summary>Returns a reference to a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control based on the value of the description passed into the method.</summary>
		/// <param name="description">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> that contains details about the control. </param>
		/// <returns>A reference to the actual instance of a closed <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control whose description matches <paramref name="description" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="description" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="description" /> is not an available <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> value.</exception>
		// Token: 0x06004503 RID: 17667 RVA: 0x000E458C File Offset: 0x000E278C
		public override WebPart GetWebPart(WebPartDescription description)
		{
			if (description == null)
			{
				throw new ArgumentNullException("description");
			}
			WebPartDescriptionCollection availableWebPartDescriptions = this.GetAvailableWebPartDescriptions();
			if (!availableWebPartDescriptions.Contains(description))
			{
				throw new ArgumentException(SR.GetString("CatalogPart_UnknownDescription"), "description");
			}
			return description.WebPart;
		}

		// Token: 0x06004504 RID: 17668 RVA: 0x000E45D4 File Offset: 0x000E27D4
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (base.WebPartManager != null)
			{
				base.WebPartManager.WebPartAdded += this.OnWebPartsChanged;
				base.WebPartManager.WebPartClosed += this.OnWebPartsChanged;
				base.WebPartManager.WebPartDeleted += this.OnWebPartsChanged;
			}
		}

		// Token: 0x06004505 RID: 17669 RVA: 0x000E4635 File Offset: 0x000E2835
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this._availableWebPartDescriptions = null;
		}

		// Token: 0x06004506 RID: 17670 RVA: 0x000E4645 File Offset: 0x000E2845
		private void OnWebPartsChanged(object sender, WebPartEventArgs e)
		{
			this._availableWebPartDescriptions = null;
		}

		// Token: 0x06004507 RID: 17671 RVA: 0x00006164 File Offset: 0x00004364
		protected internal override void Render(HtmlTextWriter writer)
		{
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A string that represents a keyboard key used for quick keyboard navigation to a control.</returns>
		// Token: 0x17001456 RID: 5206
		// (get) Token: 0x06004508 RID: 17672 RVA: 0x000E1A14 File Offset: 0x000DFC14
		// (set) Token: 0x06004509 RID: 17673 RVA: 0x000E1A1C File Offset: 0x000DFC1C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override string AccessKey
		{
			get
			{
				return base.AccessKey;
			}
			set
			{
				base.AccessKey = value;
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> that is used for the background color of the control.</returns>
		// Token: 0x17001457 RID: 5207
		// (get) Token: 0x0600450A RID: 17674 RVA: 0x000E1A25 File Offset: 0x000DFC25
		// (set) Token: 0x0600450B RID: 17675 RVA: 0x000E1A2D File Offset: 0x000DFC2D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A string that contains the URL to an image used as the background for a control.</returns>
		// Token: 0x17001458 RID: 5208
		// (get) Token: 0x0600450C RID: 17676 RVA: 0x000E1A36 File Offset: 0x000DFC36
		// (set) Token: 0x0600450D RID: 17677 RVA: 0x000E1A3E File Offset: 0x000DFC3E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override string BackImageUrl
		{
			get
			{
				return base.BackImageUrl;
			}
			set
			{
				base.BackImageUrl = value;
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> that is used as the color of the border around a control.</returns>
		// Token: 0x17001459 RID: 5209
		// (get) Token: 0x0600450E RID: 17678 RVA: 0x0009E49C File Offset: 0x0009C69C
		// (set) Token: 0x0600450F RID: 17679 RVA: 0x0009E4A4 File Offset: 0x0009C6A4
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override Color BorderColor
		{
			get
			{
				return base.BorderColor;
			}
			set
			{
				base.BorderColor = value;
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.BorderStyle" /> that determines the type of border and title display for a control.</returns>
		// Token: 0x1700145A RID: 5210
		// (get) Token: 0x06004510 RID: 17680 RVA: 0x0009E4AD File Offset: 0x0009C6AD
		// (set) Token: 0x06004511 RID: 17681 RVA: 0x0009E4B5 File Offset: 0x0009C6B5
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override BorderStyle BorderStyle
		{
			get
			{
				return base.BorderStyle;
			}
			set
			{
				base.BorderStyle = value;
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> that determines the width of the border around a control.</returns>
		// Token: 0x1700145B RID: 5211
		// (get) Token: 0x06004512 RID: 17682 RVA: 0x0009E4BE File Offset: 0x0009C6BE
		// (set) Token: 0x06004513 RID: 17683 RVA: 0x0009E4C6 File Offset: 0x0009C6C6
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override Unit BorderWidth
		{
			get
			{
				return base.BorderWidth;
			}
			set
			{
				base.BorderWidth = value;
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A string that contains the name of a cascading style sheet (CSS) class used to assign style characteristics to a control.</returns>
		// Token: 0x1700145C RID: 5212
		// (get) Token: 0x06004514 RID: 17684 RVA: 0x000E1A47 File Offset: 0x000DFC47
		// (set) Token: 0x06004515 RID: 17685 RVA: 0x000E1A4F File Offset: 0x000DFC4F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		[CssClassProperty]
		public override string CssClass
		{
			get
			{
				return base.CssClass;
			}
			set
			{
				base.CssClass = value;
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A string that contains the ID of a <see cref="T:System.Web.UI.WebControls.Button" /> control that serves as the default button on a control.</returns>
		// Token: 0x1700145D RID: 5213
		// (get) Token: 0x06004516 RID: 17686 RVA: 0x000D9AE6 File Offset: 0x000D7CE6
		// (set) Token: 0x06004517 RID: 17687 RVA: 0x000D9AEE File Offset: 0x000D7CEE
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override string DefaultButton
		{
			get
			{
				return base.DefaultButton;
			}
			set
			{
				base.DefaultButton = value;
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ContentDirection" /> that indicates the direction in which the content flows in a control.</returns>
		// Token: 0x1700145E RID: 5214
		// (get) Token: 0x06004518 RID: 17688 RVA: 0x000E1A58 File Offset: 0x000DFC58
		// (set) Token: 0x06004519 RID: 17689 RVA: 0x000E1A60 File Offset: 0x000DFC60
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override ContentDirection Direction
		{
			get
			{
				return base.Direction;
			}
			set
			{
				base.Direction = value;
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A Boolean value that indicates whether a control is currently enabled or disabled.</returns>
		// Token: 0x1700145F RID: 5215
		// (get) Token: 0x0600451A RID: 17690 RVA: 0x00085C11 File Offset: 0x00083E11
		// (set) Token: 0x0600451B RID: 17691 RVA: 0x000AABE8 File Offset: 0x000A8DE8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override bool Enabled
		{
			get
			{
				return base.Enabled;
			}
			set
			{
				base.Enabled = value;
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A Boolean value that indicates whether themes can be used on a control.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt was made to set the property.</exception>
		// Token: 0x17001460 RID: 5216
		// (get) Token: 0x0600451C RID: 17692 RVA: 0x00007722 File Offset: 0x00005922
		// (set) Token: 0x0600451D RID: 17693 RVA: 0x00060DC7 File Offset: 0x0005EFC7
		[Browsable(false)]
		[DefaultValue(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override bool EnableTheming
		{
			get
			{
				return false;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("NoThemingSupport", new object[] { base.GetType().Name }));
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.FontInfo" /> that indicates the font used for a control's content.</returns>
		// Token: 0x17001461 RID: 5217
		// (get) Token: 0x0600451E RID: 17694 RVA: 0x00083119 File Offset: 0x00081319
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override FontInfo Font
		{
			get
			{
				return base.Font;
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> that determines the foreground color for a control.</returns>
		// Token: 0x17001462 RID: 5218
		// (get) Token: 0x0600451F RID: 17695 RVA: 0x00085B38 File Offset: 0x00083D38
		// (set) Token: 0x06004520 RID: 17696 RVA: 0x000E1A69 File Offset: 0x000DFC69
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A string that contains the text at the head of a section of grouped child controls within the control.</returns>
		// Token: 0x17001463 RID: 5219
		// (get) Token: 0x06004521 RID: 17697 RVA: 0x000E1A72 File Offset: 0x000DFC72
		// (set) Token: 0x06004522 RID: 17698 RVA: 0x000E1A7A File Offset: 0x000DFC7A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override string GroupingText
		{
			get
			{
				return base.GroupingText;
			}
			set
			{
				base.GroupingText = value;
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> value that indicates the height of the control.</returns>
		// Token: 0x17001464 RID: 5220
		// (get) Token: 0x06004523 RID: 17699 RVA: 0x000E1A83 File Offset: 0x000DFC83
		// (set) Token: 0x06004524 RID: 17700 RVA: 0x000E1A8B File Offset: 0x000DFC8B
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override Unit Height
		{
			get
			{
				return base.Height;
			}
			set
			{
				base.Height = value;
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.HorizontalAlign" /> that indicates the type of horizontal alignment used in rendering the control.</returns>
		// Token: 0x17001465 RID: 5221
		// (get) Token: 0x06004525 RID: 17701 RVA: 0x000E1A94 File Offset: 0x000DFC94
		// (set) Token: 0x06004526 RID: 17702 RVA: 0x000E1A9C File Offset: 0x000DFC9C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override HorizontalAlign HorizontalAlign
		{
			get
			{
				return base.HorizontalAlign;
			}
			set
			{
				base.HorizontalAlign = value;
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ScrollBars" /> that is used if needed within the control.</returns>
		// Token: 0x17001466 RID: 5222
		// (get) Token: 0x06004527 RID: 17703 RVA: 0x000E1AA5 File Offset: 0x000DFCA5
		// (set) Token: 0x06004528 RID: 17704 RVA: 0x000E1AAD File Offset: 0x000DFCAD
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override ScrollBars ScrollBars
		{
			get
			{
				return base.ScrollBars;
			}
			set
			{
				base.ScrollBars = value;
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A string that contains the ID of a skin for the control.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt was made to set the property.</exception>
		// Token: 0x17001467 RID: 5223
		// (get) Token: 0x06004529 RID: 17705 RVA: 0x0002871A File Offset: 0x0002691A
		// (set) Token: 0x0600452A RID: 17706 RVA: 0x00060DC7 File Offset: 0x0005EFC7
		[Browsable(false)]
		[DefaultValue("")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override string SkinID
		{
			get
			{
				return string.Empty;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("NoThemingSupport", new object[] { base.GetType().Name }));
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A short number that serves as the index of this control in the tab order.</returns>
		// Token: 0x17001468 RID: 5224
		// (get) Token: 0x0600452B RID: 17707 RVA: 0x000E1AB6 File Offset: 0x000DFCB6
		// (set) Token: 0x0600452C RID: 17708 RVA: 0x000E1ABE File Offset: 0x000DFCBE
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override short TabIndex
		{
			get
			{
				return base.TabIndex;
			}
			set
			{
				base.TabIndex = value;
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A string that contains the content of a ToolTip.</returns>
		// Token: 0x17001469 RID: 5225
		// (get) Token: 0x0600452D RID: 17709 RVA: 0x000E1AC7 File Offset: 0x000DFCC7
		// (set) Token: 0x0600452E RID: 17710 RVA: 0x000E1ACF File Offset: 0x000DFCCF
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override string ToolTip
		{
			get
			{
				return base.ToolTip;
			}
			set
			{
				base.ToolTip = value;
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A Boolean value that indicates whether the control is visible.</returns>
		// Token: 0x1700146A RID: 5226
		// (get) Token: 0x0600452F RID: 17711 RVA: 0x000695B5 File Offset: 0x000677B5
		// (set) Token: 0x06004530 RID: 17712 RVA: 0x000695BD File Offset: 0x000677BD
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override bool Visible
		{
			get
			{
				return base.Visible;
			}
			set
			{
				base.Visible = value;
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> that indicates the width of the control.</returns>
		// Token: 0x1700146B RID: 5227
		// (get) Token: 0x06004531 RID: 17713 RVA: 0x000E1AD8 File Offset: 0x000DFCD8
		// (set) Token: 0x06004532 RID: 17714 RVA: 0x000E1AE0 File Offset: 0x000DFCE0
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override Unit Width
		{
			get
			{
				return base.Width;
			}
			set
			{
				base.Width = value;
			}
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.PageCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A Boolean value that indicates whether long lines in the control can wrap.</returns>
		// Token: 0x1700146C RID: 5228
		// (get) Token: 0x06004533 RID: 17715 RVA: 0x000E1AE9 File Offset: 0x000DFCE9
		// (set) Token: 0x06004534 RID: 17716 RVA: 0x000E1AF1 File Offset: 0x000DFCF1
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override bool Wrap
		{
			get
			{
				return base.Wrap;
			}
			set
			{
				base.Wrap = value;
			}
		}

		// Token: 0x0400264C RID: 9804
		private WebPartDescriptionCollection _availableWebPartDescriptions;

		// Token: 0x0400264D RID: 9805
		private static readonly WebPartDescriptionCollection DesignModeAvailableWebParts = new WebPartDescriptionCollection(new WebPartDescription[]
		{
			new WebPartDescription("webpart1", string.Format(CultureInfo.CurrentCulture, SR.GetString("CatalogPart_SampleWebPartTitle"), new object[] { "1" }), null, null),
			new WebPartDescription("webpart2", string.Format(CultureInfo.CurrentCulture, SR.GetString("CatalogPart_SampleWebPartTitle"), new object[] { "2" }), null, null),
			new WebPartDescription("webpart3", string.Format(CultureInfo.CurrentCulture, SR.GetString("CatalogPart_SampleWebPartTitle"), new object[] { "3" }), null, null)
		});
	}
}
