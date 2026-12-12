using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Enables developers to add a catalog of <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> or other server controls to a Web page in the declarative, page persistence format. This class cannot be inherited.</summary>
	// Token: 0x02000536 RID: 1334
	[Designer("System.Web.UI.Design.WebControls.WebParts.DeclarativeCatalogPartDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public sealed class DeclarativeCatalogPart : CatalogPart
	{
		/// <summary>Gets or sets the title that appears in the control's title bar.</summary>
		/// <returns>A string that is used as the title of the control. The default value is a calculated control name supplied by the Web Parts control set.</returns>
		// Token: 0x170013F0 RID: 5104
		// (get) Token: 0x060043F4 RID: 17396 RVA: 0x000E17E0 File Offset: 0x000DF9E0
		// (set) Token: 0x060043F5 RID: 17397 RVA: 0x000D9B5E File Offset: 0x000D7D5E
		[WebSysDefaultValue("DeclarativeCatalogPart_PartTitle")]
		public override string Title
		{
			get
			{
				string text = (string)this.ViewState["Title"];
				if (text == null)
				{
					return SR.GetString("DeclarativeCatalogPart_PartTitle");
				}
				return text;
			}
			set
			{
				this.ViewState["Title"] = value;
			}
		}

		/// <summary>Gets or sets the path to a user control that contains a list of <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> or other server controls for the catalog.</summary>
		/// <returns>A string with the path to a user control that contains a set of <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> or server controls.</returns>
		// Token: 0x170013F1 RID: 5105
		// (get) Token: 0x060043F6 RID: 17398 RVA: 0x000E1812 File Offset: 0x000DFA12
		// (set) Token: 0x060043F7 RID: 17399 RVA: 0x000E1828 File Offset: 0x000DFA28
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.UserControlFileEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Themeable(false)]
		[UrlProperty]
		[WebCategory("Behavior")]
		[WebSysDescription("DeclarativeCatlaogPart_WebPartsListUserControlPath")]
		public string WebPartsListUserControlPath
		{
			get
			{
				if (this._webPartsListUserControlPath == null)
				{
					return string.Empty;
				}
				return this._webPartsListUserControlPath;
			}
			set
			{
				this._webPartsListUserControlPath = value;
				this._descriptions = null;
			}
		}

		/// <summary>Gets or sets a reference to a template that contains the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls declared in a catalog.</summary>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> that contains controls declared in a catalog. </returns>
		// Token: 0x170013F2 RID: 5106
		// (get) Token: 0x060043F8 RID: 17400 RVA: 0x000E1838 File Offset: 0x000DFA38
		// (set) Token: 0x060043F9 RID: 17401 RVA: 0x000E1840 File Offset: 0x000DFA40
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DeclarativeCatalogPart))]
		public ITemplate WebPartsTemplate
		{
			get
			{
				return this._webPartsTemplate;
			}
			set
			{
				this._webPartsTemplate = value;
				this._descriptions = null;
			}
		}

		// Token: 0x060043FA RID: 17402 RVA: 0x000E1850 File Offset: 0x000DFA50
		private void AddControlToDescriptions(Control control, ArrayList descriptions)
		{
			WebPart webPart = control as WebPart;
			if (webPart == null && !(control is LiteralControl))
			{
				if (base.WebPartManager != null)
				{
					webPart = base.WebPartManager.CreateWebPart(control);
				}
				else
				{
					webPart = WebPartManager.CreateWebPartStatic(control);
				}
			}
			if (webPart != null && (base.WebPartManager == null || base.WebPartManager.IsAuthorized(webPart)))
			{
				WebPartDescription webPartDescription = new WebPartDescription(webPart);
				descriptions.Add(webPartDescription);
			}
		}

		/// <summary>Returns a collection of descriptions of the available <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls in a catalog.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescriptionCollection" /> that contains a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> for each control in a catalog.</returns>
		// Token: 0x060043FB RID: 17403 RVA: 0x000E18B5 File Offset: 0x000DFAB5
		public override WebPartDescriptionCollection GetAvailableWebPartDescriptions()
		{
			if (this._descriptions == null)
			{
				this.LoadAvailableWebParts();
			}
			return this._descriptions;
		}

		/// <summary>Returns a reference to a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control based on the value of the description passed into the method.</summary>
		/// <param name="description">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> that contains details about the control. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control whose description matches the values in <paramref name="description" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="Description" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="Description" /> is not an available <see cref="T:System.Web.UI.WebControls.WebParts.WebPartDescription" /> instance.</exception>
		// Token: 0x060043FC RID: 17404 RVA: 0x000E18CC File Offset: 0x000DFACC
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

		// Token: 0x060043FD RID: 17405 RVA: 0x000E1914 File Offset: 0x000DFB14
		private void LoadAvailableWebParts()
		{
			ArrayList arrayList = new ArrayList();
			if (this.WebPartsTemplate != null)
			{
				Control control = new NonParentingControl();
				this.WebPartsTemplate.InstantiateIn(control);
				if (control.HasControls())
				{
					Control[] array = new Control[control.Controls.Count];
					control.Controls.CopyTo(array, 0);
					foreach (Control control2 in array)
					{
						this.AddControlToDescriptions(control2, arrayList);
					}
				}
			}
			string webPartsListUserControlPath = this.WebPartsListUserControlPath;
			if (!string.IsNullOrEmpty(webPartsListUserControlPath) && !base.DesignMode)
			{
				Control control3 = this.Page.LoadControl(webPartsListUserControlPath);
				if (control3 != null && control3.HasControls())
				{
					Control[] array3 = new Control[control3.Controls.Count];
					control3.Controls.CopyTo(array3, 0);
					foreach (Control control4 in array3)
					{
						this.AddControlToDescriptions(control4, arrayList);
					}
				}
			}
			this._descriptions = new WebPartDescriptionCollection(arrayList);
		}

		// Token: 0x060043FE RID: 17406 RVA: 0x00006164 File Offset: 0x00004364
		protected internal override void Render(HtmlTextWriter writer)
		{
		}

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A string that represents a keyboard key used for quick keyboard navigation to a control.</returns>
		// Token: 0x170013F3 RID: 5107
		// (get) Token: 0x060043FF RID: 17407 RVA: 0x000E1A14 File Offset: 0x000DFC14
		// (set) Token: 0x06004400 RID: 17408 RVA: 0x000E1A1C File Offset: 0x000DFC1C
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> that is used for the background color of the control.</returns>
		// Token: 0x170013F4 RID: 5108
		// (get) Token: 0x06004401 RID: 17409 RVA: 0x000E1A25 File Offset: 0x000DFC25
		// (set) Token: 0x06004402 RID: 17410 RVA: 0x000E1A2D File Offset: 0x000DFC2D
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

		/// <summary>This inherited property is not used by the Web Parts control set when rendering a <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A string that contains the URL to an image used as the background for a control.</returns>
		// Token: 0x170013F5 RID: 5109
		// (get) Token: 0x06004403 RID: 17411 RVA: 0x000E1A36 File Offset: 0x000DFC36
		// (set) Token: 0x06004404 RID: 17412 RVA: 0x000E1A3E File Offset: 0x000DFC3E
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> that is used as the color of the border around a control.</returns>
		// Token: 0x170013F6 RID: 5110
		// (get) Token: 0x06004405 RID: 17413 RVA: 0x0009E49C File Offset: 0x0009C69C
		// (set) Token: 0x06004406 RID: 17414 RVA: 0x0009E4A4 File Offset: 0x0009C6A4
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.BorderStyle" /> that determines the type of border and title display for a control.</returns>
		// Token: 0x170013F7 RID: 5111
		// (get) Token: 0x06004407 RID: 17415 RVA: 0x0009E4AD File Offset: 0x0009C6AD
		// (set) Token: 0x06004408 RID: 17416 RVA: 0x0009E4B5 File Offset: 0x0009C6B5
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> that determines the width of the border around a control.</returns>
		// Token: 0x170013F8 RID: 5112
		// (get) Token: 0x06004409 RID: 17417 RVA: 0x0009E4BE File Offset: 0x0009C6BE
		// (set) Token: 0x0600440A RID: 17418 RVA: 0x0009E4C6 File Offset: 0x0009C6C6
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A string that contains the name of a cascading style sheet (CSS) class used to assign style characteristics to a control.</returns>
		// Token: 0x170013F9 RID: 5113
		// (get) Token: 0x0600440B RID: 17419 RVA: 0x000E1A47 File Offset: 0x000DFC47
		// (set) Token: 0x0600440C RID: 17420 RVA: 0x000E1A4F File Offset: 0x000DFC4F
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A string that contains the ID of a <see cref="T:System.Web.UI.WebControls.Button" /> control that serves as the default button on a control.</returns>
		// Token: 0x170013FA RID: 5114
		// (get) Token: 0x0600440D RID: 17421 RVA: 0x000D9AE6 File Offset: 0x000D7CE6
		// (set) Token: 0x0600440E RID: 17422 RVA: 0x000D9AEE File Offset: 0x000D7CEE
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ContentDirection" /> that indicates the direction in which the content flows in a control.</returns>
		// Token: 0x170013FB RID: 5115
		// (get) Token: 0x0600440F RID: 17423 RVA: 0x000E1A58 File Offset: 0x000DFC58
		// (set) Token: 0x06004410 RID: 17424 RVA: 0x000E1A60 File Offset: 0x000DFC60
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A Boolean value that indicates whether a control is currently enabled or disabled.</returns>
		// Token: 0x170013FC RID: 5116
		// (get) Token: 0x06004411 RID: 17425 RVA: 0x00085C11 File Offset: 0x00083E11
		// (set) Token: 0x06004412 RID: 17426 RVA: 0x000AABE8 File Offset: 0x000A8DE8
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A Boolean value that indicates whether themes can be used on a control.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt was made to set the property.</exception>
		// Token: 0x170013FD RID: 5117
		// (get) Token: 0x06004413 RID: 17427 RVA: 0x00007722 File Offset: 0x00005922
		// (set) Token: 0x06004414 RID: 17428 RVA: 0x00060DC7 File Offset: 0x0005EFC7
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.FontInfo" /> that indicates the font used for a control's content.</returns>
		// Token: 0x170013FE RID: 5118
		// (get) Token: 0x06004415 RID: 17429 RVA: 0x00083119 File Offset: 0x00081319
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> that determines the foreground color for a control.</returns>
		// Token: 0x170013FF RID: 5119
		// (get) Token: 0x06004416 RID: 17430 RVA: 0x00085B38 File Offset: 0x00083D38
		// (set) Token: 0x06004417 RID: 17431 RVA: 0x000E1A69 File Offset: 0x000DFC69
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools. </summary>
		/// <returns>A string that contains the text at the head of a section of grouped child controls within the control.</returns>
		// Token: 0x17001400 RID: 5120
		// (get) Token: 0x06004418 RID: 17432 RVA: 0x000E1A72 File Offset: 0x000DFC72
		// (set) Token: 0x06004419 RID: 17433 RVA: 0x000E1A7A File Offset: 0x000DFC7A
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools. </summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> value that indicates the height of the control.</returns>
		// Token: 0x17001401 RID: 5121
		// (get) Token: 0x0600441A RID: 17434 RVA: 0x000E1A83 File Offset: 0x000DFC83
		// (set) Token: 0x0600441B RID: 17435 RVA: 0x000E1A8B File Offset: 0x000DFC8B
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools. </summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.HorizontalAlign" /> that indicates the type of horizontal alignment used in rendering the control.</returns>
		// Token: 0x17001402 RID: 5122
		// (get) Token: 0x0600441C RID: 17436 RVA: 0x000E1A94 File Offset: 0x000DFC94
		// (set) Token: 0x0600441D RID: 17437 RVA: 0x000E1A9C File Offset: 0x000DFC9C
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools. </summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ScrollBars" /> that is used if needed within the control.</returns>
		// Token: 0x17001403 RID: 5123
		// (get) Token: 0x0600441E RID: 17438 RVA: 0x000E1AA5 File Offset: 0x000DFCA5
		// (set) Token: 0x0600441F RID: 17439 RVA: 0x000E1AAD File Offset: 0x000DFCAD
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools. </summary>
		/// <returns>A string that contains the ID of a skin for the control.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt was made to set the property.</exception>
		// Token: 0x17001404 RID: 5124
		// (get) Token: 0x06004420 RID: 17440 RVA: 0x0002871A File Offset: 0x0002691A
		// (set) Token: 0x06004421 RID: 17441 RVA: 0x00060DC7 File Offset: 0x0005EFC7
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools. </summary>
		/// <returns>A short number that serves as the index of this control in the tab order.</returns>
		// Token: 0x17001405 RID: 5125
		// (get) Token: 0x06004422 RID: 17442 RVA: 0x000E1AB6 File Offset: 0x000DFCB6
		// (set) Token: 0x06004423 RID: 17443 RVA: 0x000E1ABE File Offset: 0x000DFCBE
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools. </summary>
		/// <returns>A string that contains the content of a ToolTip.</returns>
		// Token: 0x17001406 RID: 5126
		// (get) Token: 0x06004424 RID: 17444 RVA: 0x000E1AC7 File Offset: 0x000DFCC7
		// (set) Token: 0x06004425 RID: 17445 RVA: 0x000E1ACF File Offset: 0x000DFCCF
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools. </summary>
		/// <returns>A Boolean value that indicates whether the control is visible.</returns>
		// Token: 0x17001407 RID: 5127
		// (get) Token: 0x06004426 RID: 17446 RVA: 0x000695B5 File Offset: 0x000677B5
		// (set) Token: 0x06004427 RID: 17447 RVA: 0x000695BD File Offset: 0x000677BD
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools. </summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> that indicates the width of the control.</returns>
		// Token: 0x17001408 RID: 5128
		// (get) Token: 0x06004428 RID: 17448 RVA: 0x000E1AD8 File Offset: 0x000DFCD8
		// (set) Token: 0x06004429 RID: 17449 RVA: 0x000E1AE0 File Offset: 0x000DFCE0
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

		/// <summary>This inherited property is not used by the <see cref="T:System.Web.UI.WebControls.WebParts.DeclarativeCatalogPart" /> control. The property is overridden only for the purpose of preventing it from appearing in Microsoft Visual Studio 2005 designer tools. </summary>
		/// <returns>A Boolean value that indicates whether long lines in the control can wrap.</returns>
		// Token: 0x17001409 RID: 5129
		// (get) Token: 0x0600442A RID: 17450 RVA: 0x000E1AE9 File Offset: 0x000DFCE9
		// (set) Token: 0x0600442B RID: 17451 RVA: 0x000E1AF1 File Offset: 0x000DFCF1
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

		// Token: 0x04002619 RID: 9753
		private ITemplate _webPartsTemplate;

		// Token: 0x0400261A RID: 9754
		private WebPartDescriptionCollection _descriptions;

		// Token: 0x0400261B RID: 9755
		private string _webPartsListUserControlPath;
	}
}
