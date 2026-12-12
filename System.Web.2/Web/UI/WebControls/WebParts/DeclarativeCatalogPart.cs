using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Security.Permissions;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020006BA RID: 1722
	[Designer("System.Web.UI.Design.WebControls.WebParts.DeclarativeCatalogPartDesigner, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class DeclarativeCatalogPart : CatalogPart
	{
		// Token: 0x17001593 RID: 5523
		// (get) Token: 0x06005470 RID: 21616 RVA: 0x00158158 File Offset: 0x00157158
		// (set) Token: 0x06005471 RID: 21617 RVA: 0x0015818A File Offset: 0x0015718A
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

		// Token: 0x17001594 RID: 5524
		// (get) Token: 0x06005472 RID: 21618 RVA: 0x0015819D File Offset: 0x0015719D
		// (set) Token: 0x06005473 RID: 21619 RVA: 0x001581B3 File Offset: 0x001571B3
		[Editor("System.Web.UI.Design.UserControlFileEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebCategory("Behavior")]
		[WebSysDescription("DeclarativeCatlaogPart_WebPartsListUserControlPath")]
		[DefaultValue("")]
		[Themeable(false)]
		[UrlProperty]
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

		// Token: 0x17001595 RID: 5525
		// (get) Token: 0x06005474 RID: 21620 RVA: 0x001581C3 File Offset: 0x001571C3
		// (set) Token: 0x06005475 RID: 21621 RVA: 0x001581CB File Offset: 0x001571CB
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DeclarativeCatalogPart))]
		[Browsable(false)]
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

		// Token: 0x06005476 RID: 21622 RVA: 0x001581DC File Offset: 0x001571DC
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

		// Token: 0x06005477 RID: 21623 RVA: 0x00158241 File Offset: 0x00157241
		public override WebPartDescriptionCollection GetAvailableWebPartDescriptions()
		{
			if (this._descriptions == null)
			{
				this.LoadAvailableWebParts();
			}
			return this._descriptions;
		}

		// Token: 0x06005478 RID: 21624 RVA: 0x00158258 File Offset: 0x00157258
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

		// Token: 0x06005479 RID: 21625 RVA: 0x001582A0 File Offset: 0x001572A0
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

		// Token: 0x0600547A RID: 21626 RVA: 0x001583A1 File Offset: 0x001573A1
		protected internal override void Render(HtmlTextWriter writer)
		{
		}

		// Token: 0x17001596 RID: 5526
		// (get) Token: 0x0600547B RID: 21627 RVA: 0x001583A3 File Offset: 0x001573A3
		// (set) Token: 0x0600547C RID: 21628 RVA: 0x001583AB File Offset: 0x001573AB
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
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

		// Token: 0x17001597 RID: 5527
		// (get) Token: 0x0600547D RID: 21629 RVA: 0x001583B4 File Offset: 0x001573B4
		// (set) Token: 0x0600547E RID: 21630 RVA: 0x001583BC File Offset: 0x001573BC
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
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

		// Token: 0x17001598 RID: 5528
		// (get) Token: 0x0600547F RID: 21631 RVA: 0x001583C5 File Offset: 0x001573C5
		// (set) Token: 0x06005480 RID: 21632 RVA: 0x001583CD File Offset: 0x001573CD
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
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

		// Token: 0x17001599 RID: 5529
		// (get) Token: 0x06005481 RID: 21633 RVA: 0x001583D6 File Offset: 0x001573D6
		// (set) Token: 0x06005482 RID: 21634 RVA: 0x001583DE File Offset: 0x001573DE
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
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

		// Token: 0x1700159A RID: 5530
		// (get) Token: 0x06005483 RID: 21635 RVA: 0x001583E7 File Offset: 0x001573E7
		// (set) Token: 0x06005484 RID: 21636 RVA: 0x001583EF File Offset: 0x001573EF
		[Themeable(false)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x1700159B RID: 5531
		// (get) Token: 0x06005485 RID: 21637 RVA: 0x001583F8 File Offset: 0x001573F8
		// (set) Token: 0x06005486 RID: 21638 RVA: 0x00158400 File Offset: 0x00157400
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		[Browsable(false)]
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

		// Token: 0x1700159C RID: 5532
		// (get) Token: 0x06005487 RID: 21639 RVA: 0x00158409 File Offset: 0x00157409
		// (set) Token: 0x06005488 RID: 21640 RVA: 0x00158411 File Offset: 0x00157411
		[Themeable(false)]
		[CssClassProperty]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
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

		// Token: 0x1700159D RID: 5533
		// (get) Token: 0x06005489 RID: 21641 RVA: 0x0015841A File Offset: 0x0015741A
		// (set) Token: 0x0600548A RID: 21642 RVA: 0x00158422 File Offset: 0x00157422
		[Browsable(false)]
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x1700159E RID: 5534
		// (get) Token: 0x0600548B RID: 21643 RVA: 0x0015842B File Offset: 0x0015742B
		// (set) Token: 0x0600548C RID: 21644 RVA: 0x00158433 File Offset: 0x00157433
		[Browsable(false)]
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x1700159F RID: 5535
		// (get) Token: 0x0600548D RID: 21645 RVA: 0x0015843C File Offset: 0x0015743C
		// (set) Token: 0x0600548E RID: 21646 RVA: 0x00158444 File Offset: 0x00157444
		[Browsable(false)]
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x170015A0 RID: 5536
		// (get) Token: 0x0600548F RID: 21647 RVA: 0x0015844D File Offset: 0x0015744D
		// (set) Token: 0x06005490 RID: 21648 RVA: 0x00158450 File Offset: 0x00157450
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DefaultValue(false)]
		[Browsable(false)]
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

		// Token: 0x170015A1 RID: 5537
		// (get) Token: 0x06005491 RID: 21649 RVA: 0x00158482 File Offset: 0x00157482
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public override FontInfo Font
		{
			get
			{
				return base.Font;
			}
		}

		// Token: 0x170015A2 RID: 5538
		// (get) Token: 0x06005492 RID: 21650 RVA: 0x0015848A File Offset: 0x0015748A
		// (set) Token: 0x06005493 RID: 21651 RVA: 0x00158492 File Offset: 0x00157492
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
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

		// Token: 0x170015A3 RID: 5539
		// (get) Token: 0x06005494 RID: 21652 RVA: 0x0015849B File Offset: 0x0015749B
		// (set) Token: 0x06005495 RID: 21653 RVA: 0x001584A3 File Offset: 0x001574A3
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		[Browsable(false)]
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

		// Token: 0x170015A4 RID: 5540
		// (get) Token: 0x06005496 RID: 21654 RVA: 0x001584AC File Offset: 0x001574AC
		// (set) Token: 0x06005497 RID: 21655 RVA: 0x001584B4 File Offset: 0x001574B4
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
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

		// Token: 0x170015A5 RID: 5541
		// (get) Token: 0x06005498 RID: 21656 RVA: 0x001584BD File Offset: 0x001574BD
		// (set) Token: 0x06005499 RID: 21657 RVA: 0x001584C5 File Offset: 0x001574C5
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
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

		// Token: 0x170015A6 RID: 5542
		// (get) Token: 0x0600549A RID: 21658 RVA: 0x001584CE File Offset: 0x001574CE
		// (set) Token: 0x0600549B RID: 21659 RVA: 0x001584D6 File Offset: 0x001574D6
		[Themeable(false)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x170015A7 RID: 5543
		// (get) Token: 0x0600549C RID: 21660 RVA: 0x001584DF File Offset: 0x001574DF
		// (set) Token: 0x0600549D RID: 21661 RVA: 0x001584E8 File Offset: 0x001574E8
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

		// Token: 0x170015A8 RID: 5544
		// (get) Token: 0x0600549E RID: 21662 RVA: 0x0015851A File Offset: 0x0015751A
		// (set) Token: 0x0600549F RID: 21663 RVA: 0x00158522 File Offset: 0x00157522
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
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

		// Token: 0x170015A9 RID: 5545
		// (get) Token: 0x060054A0 RID: 21664 RVA: 0x0015852B File Offset: 0x0015752B
		// (set) Token: 0x060054A1 RID: 21665 RVA: 0x00158533 File Offset: 0x00157533
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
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

		// Token: 0x170015AA RID: 5546
		// (get) Token: 0x060054A2 RID: 21666 RVA: 0x0015853C File Offset: 0x0015753C
		// (set) Token: 0x060054A3 RID: 21667 RVA: 0x00158544 File Offset: 0x00157544
		[Themeable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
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

		// Token: 0x170015AB RID: 5547
		// (get) Token: 0x060054A4 RID: 21668 RVA: 0x0015854D File Offset: 0x0015754D
		// (set) Token: 0x060054A5 RID: 21669 RVA: 0x00158555 File Offset: 0x00157555
		[Themeable(false)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x170015AC RID: 5548
		// (get) Token: 0x060054A6 RID: 21670 RVA: 0x0015855E File Offset: 0x0015755E
		// (set) Token: 0x060054A7 RID: 21671 RVA: 0x00158566 File Offset: 0x00157566
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		[Browsable(false)]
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

		// Token: 0x04002EE2 RID: 12002
		private ITemplate _webPartsTemplate;

		// Token: 0x04002EE3 RID: 12003
		private WebPartDescriptionCollection _descriptions;

		// Token: 0x04002EE4 RID: 12004
		private string _webPartsListUserControlPath;
	}
}
