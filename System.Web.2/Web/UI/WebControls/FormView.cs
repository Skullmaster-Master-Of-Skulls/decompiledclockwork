using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI.WebControls.Adapters;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000581 RID: 1409
	[ControlValueProperty("SelectedValue")]
	[SupportsEventValidation]
	[DefaultEvent("PageIndexChanging")]
	[Designer("System.Web.UI.Design.WebControls.FormViewDesigner, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class FormView : CompositeDataBoundControl, IDataItemContainer, INamingContainer, IPostBackEventHandler, IPostBackContainer
	{
		// Token: 0x170010E0 RID: 4320
		// (get) Token: 0x0600450F RID: 17679 RVA: 0x0011B8F0 File Offset: 0x0011A8F0
		// (set) Token: 0x06004510 RID: 17680 RVA: 0x0011B91C File Offset: 0x0011A91C
		[WebSysDescription("FormView_AllowPaging")]
		[WebCategory("Paging")]
		[DefaultValue(false)]
		public virtual bool AllowPaging
		{
			get
			{
				object obj = this.ViewState["AllowPaging"];
				return obj != null && (bool)obj;
			}
			set
			{
				bool allowPaging = this.AllowPaging;
				if (value != allowPaging)
				{
					this.ViewState["AllowPaging"] = value;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		// Token: 0x170010E1 RID: 4321
		// (get) Token: 0x06004511 RID: 17681 RVA: 0x0011B959 File Offset: 0x0011A959
		// (set) Token: 0x06004512 RID: 17682 RVA: 0x0011B979 File Offset: 0x0011A979
		[WebSysDescription("WebControl_BackImageUrl")]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		public virtual string BackImageUrl
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return string.Empty;
				}
				return ((TableStyle)base.ControlStyle).BackImageUrl;
			}
			set
			{
				((TableStyle)base.ControlStyle).BackImageUrl = value;
			}
		}

		// Token: 0x170010E2 RID: 4322
		// (get) Token: 0x06004513 RID: 17683 RVA: 0x0011B98C File Offset: 0x0011A98C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual FormViewRow BottomPagerRow
		{
			get
			{
				if (this._bottomPagerRow == null)
				{
					this.EnsureChildControls();
				}
				return this._bottomPagerRow;
			}
		}

		// Token: 0x170010E3 RID: 4323
		// (get) Token: 0x06004514 RID: 17684 RVA: 0x0011B9A4 File Offset: 0x0011A9A4
		private IOrderedDictionary BoundFieldValues
		{
			get
			{
				if (this._boundFieldValues == null)
				{
					int num = 25;
					this._boundFieldValues = new OrderedDictionary(num);
				}
				return this._boundFieldValues;
			}
		}

		// Token: 0x170010E4 RID: 4324
		// (get) Token: 0x06004515 RID: 17685 RVA: 0x0011B9D0 File Offset: 0x0011A9D0
		// (set) Token: 0x06004516 RID: 17686 RVA: 0x0011B9FD File Offset: 0x0011A9FD
		[Localizable(true)]
		[DefaultValue("")]
		[WebCategory("Accessibility")]
		[WebSysDescription("DataControls_Caption")]
		public virtual string Caption
		{
			get
			{
				string text = (string)this.ViewState["Caption"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["Caption"] = value;
			}
		}

		// Token: 0x170010E5 RID: 4325
		// (get) Token: 0x06004517 RID: 17687 RVA: 0x0011BA10 File Offset: 0x0011AA10
		// (set) Token: 0x06004518 RID: 17688 RVA: 0x0011BA39 File Offset: 0x0011AA39
		[DefaultValue(TableCaptionAlign.NotSet)]
		[WebCategory("Accessibility")]
		[WebSysDescription("WebControl_CaptionAlign")]
		public virtual TableCaptionAlign CaptionAlign
		{
			get
			{
				object obj = this.ViewState["CaptionAlign"];
				if (obj == null)
				{
					return TableCaptionAlign.NotSet;
				}
				return (TableCaptionAlign)obj;
			}
			set
			{
				if (value < TableCaptionAlign.NotSet || value > TableCaptionAlign.Right)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["CaptionAlign"] = value;
			}
		}

		// Token: 0x170010E6 RID: 4326
		// (get) Token: 0x06004519 RID: 17689 RVA: 0x0011BA64 File Offset: 0x0011AA64
		// (set) Token: 0x0600451A RID: 17690 RVA: 0x0011BA80 File Offset: 0x0011AA80
		[DefaultValue(-1)]
		[WebCategory("Layout")]
		[WebSysDescription("FormView_CellPadding")]
		public virtual int CellPadding
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return -1;
				}
				return ((TableStyle)base.ControlStyle).CellPadding;
			}
			set
			{
				((TableStyle)base.ControlStyle).CellPadding = value;
			}
		}

		// Token: 0x170010E7 RID: 4327
		// (get) Token: 0x0600451B RID: 17691 RVA: 0x0011BA93 File Offset: 0x0011AA93
		// (set) Token: 0x0600451C RID: 17692 RVA: 0x0011BAAF File Offset: 0x0011AAAF
		[DefaultValue(0)]
		[WebCategory("Layout")]
		[WebSysDescription("FormView_CellSpacing")]
		public virtual int CellSpacing
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return 0;
				}
				return ((TableStyle)base.ControlStyle).CellSpacing;
			}
			set
			{
				((TableStyle)base.ControlStyle).CellSpacing = value;
			}
		}

		// Token: 0x170010E8 RID: 4328
		// (get) Token: 0x0600451D RID: 17693 RVA: 0x0011BAC2 File Offset: 0x0011AAC2
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public FormViewMode CurrentMode
		{
			get
			{
				return this.Mode;
			}
		}

		// Token: 0x170010E9 RID: 4329
		// (get) Token: 0x0600451E RID: 17694 RVA: 0x0011BACA File Offset: 0x0011AACA
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual object DataItem
		{
			get
			{
				if (this.CurrentMode == FormViewMode.Insert)
				{
					return null;
				}
				return this._dataItem;
			}
		}

		// Token: 0x170010EA RID: 4330
		// (get) Token: 0x0600451F RID: 17695 RVA: 0x0011BADD File Offset: 0x0011AADD
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public int DataItemCount
		{
			get
			{
				return this.PageCount;
			}
		}

		// Token: 0x170010EB RID: 4331
		// (get) Token: 0x06004520 RID: 17696 RVA: 0x0011BAE5 File Offset: 0x0011AAE5
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual int DataItemIndex
		{
			get
			{
				if (this.CurrentMode == FormViewMode.Insert)
				{
					return -1;
				}
				return this._dataItemIndex;
			}
		}

		// Token: 0x170010EC RID: 4332
		// (get) Token: 0x06004521 RID: 17697 RVA: 0x0011BAF8 File Offset: 0x0011AAF8
		// (set) Token: 0x06004522 RID: 17698 RVA: 0x0011BB28 File Offset: 0x0011AB28
		[WebSysDescription("DataControls_DataKeyNames")]
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.DataFieldEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[TypeConverter(typeof(StringArrayConverter))]
		[WebCategory("Data")]
		public virtual string[] DataKeyNames
		{
			get
			{
				object dataKeyNames = this._dataKeyNames;
				if (dataKeyNames != null)
				{
					return (string[])((string[])dataKeyNames).Clone();
				}
				return new string[0];
			}
			set
			{
				if (!DataBoundControlHelper.CompareStringArrays(value, this.DataKeyNamesInternal))
				{
					if (value != null)
					{
						this._dataKeyNames = (string[])value.Clone();
					}
					else
					{
						this._dataKeyNames = null;
					}
					this._keyTable = null;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		// Token: 0x170010ED RID: 4333
		// (get) Token: 0x06004523 RID: 17699 RVA: 0x0011BB78 File Offset: 0x0011AB78
		private string[] DataKeyNamesInternal
		{
			get
			{
				object dataKeyNames = this._dataKeyNames;
				if (dataKeyNames != null)
				{
					return (string[])dataKeyNames;
				}
				return new string[0];
			}
		}

		// Token: 0x170010EE RID: 4334
		// (get) Token: 0x06004524 RID: 17700 RVA: 0x0011BB9C File Offset: 0x0011AB9C
		[WebSysDescription("FormView_DataKey")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual DataKey DataKey
		{
			get
			{
				if (this._dataKey == null)
				{
					this._dataKey = new DataKey(this.KeyTable);
				}
				return this._dataKey;
			}
		}

		// Token: 0x170010EF RID: 4335
		// (get) Token: 0x06004525 RID: 17701 RVA: 0x0011BBBD File Offset: 0x0011ABBD
		// (set) Token: 0x06004526 RID: 17702 RVA: 0x0011BBC5 File Offset: 0x0011ABC5
		[DefaultValue(FormViewMode.ReadOnly)]
		[WebCategory("Behavior")]
		[WebSysDescription("View_DefaultMode")]
		public virtual FormViewMode DefaultMode
		{
			get
			{
				return this._defaultMode;
			}
			set
			{
				if (value < FormViewMode.ReadOnly || value > FormViewMode.Insert)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._defaultMode = value;
			}
		}

		// Token: 0x170010F0 RID: 4336
		// (get) Token: 0x06004527 RID: 17703 RVA: 0x0011BBE1 File Offset: 0x0011ABE1
		// (set) Token: 0x06004528 RID: 17704 RVA: 0x0011BBE9 File Offset: 0x0011ABE9
		[Browsable(false)]
		[WebSysDescription("FormView_EditItemTemplate")]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(FormView), BindingDirection.TwoWay)]
		public virtual ITemplate EditItemTemplate
		{
			get
			{
				return this._editItemTemplate;
			}
			set
			{
				this._editItemTemplate = value;
			}
		}

		// Token: 0x170010F1 RID: 4337
		// (get) Token: 0x06004529 RID: 17705 RVA: 0x0011BBF2 File Offset: 0x0011ABF2
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("View_EditRowStyle")]
		public TableItemStyle EditRowStyle
		{
			get
			{
				if (this._editRowStyle == null)
				{
					this._editRowStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._editRowStyle).TrackViewState();
					}
				}
				return this._editRowStyle;
			}
		}

		// Token: 0x170010F2 RID: 4338
		// (get) Token: 0x0600452A RID: 17706 RVA: 0x0011BC20 File Offset: 0x0011AC20
		[DefaultValue(null)]
		[WebCategory("Styles")]
		[WebSysDescription("View_EmptyDataRowStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle EmptyDataRowStyle
		{
			get
			{
				if (this._emptyDataRowStyle == null)
				{
					this._emptyDataRowStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._emptyDataRowStyle).TrackViewState();
					}
				}
				return this._emptyDataRowStyle;
			}
		}

		// Token: 0x170010F3 RID: 4339
		// (get) Token: 0x0600452B RID: 17707 RVA: 0x0011BC4E File Offset: 0x0011AC4E
		// (set) Token: 0x0600452C RID: 17708 RVA: 0x0011BC56 File Offset: 0x0011AC56
		[WebSysDescription("View_EmptyDataTemplate")]
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(FormView))]
		public virtual ITemplate EmptyDataTemplate
		{
			get
			{
				return this._emptyDataTemplate;
			}
			set
			{
				this._emptyDataTemplate = value;
			}
		}

		// Token: 0x170010F4 RID: 4340
		// (get) Token: 0x0600452D RID: 17709 RVA: 0x0011BC60 File Offset: 0x0011AC60
		// (set) Token: 0x0600452E RID: 17710 RVA: 0x0011BC8D File Offset: 0x0011AC8D
		[DefaultValue("")]
		[WebSysDescription("View_EmptyDataText")]
		[Localizable(true)]
		[WebCategory("Appearance")]
		public virtual string EmptyDataText
		{
			get
			{
				object obj = this.ViewState["EmptyDataText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["EmptyDataText"] = value;
			}
		}

		// Token: 0x170010F5 RID: 4341
		// (get) Token: 0x0600452F RID: 17711 RVA: 0x0011BCA0 File Offset: 0x0011ACA0
		// (set) Token: 0x06004530 RID: 17712 RVA: 0x0011BCC9 File Offset: 0x0011ACC9
		[WebSysDescription("DataBoundControl_EnableModelValidation")]
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		public virtual bool EnableModelValidation
		{
			get
			{
				object obj = this.ViewState["EnableModelValidation"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["EnableModelValidation"] = value;
			}
		}

		// Token: 0x170010F6 RID: 4342
		// (get) Token: 0x06004531 RID: 17713 RVA: 0x0011BCE4 File Offset: 0x0011ACE4
		// (set) Token: 0x06004532 RID: 17714 RVA: 0x0011BD0D File Offset: 0x0011AD0D
		private int FirstDisplayedPageIndex
		{
			get
			{
				object obj = this.ViewState["FirstDisplayedPageIndex"];
				if (obj != null)
				{
					return (int)obj;
				}
				return -1;
			}
			set
			{
				this.ViewState["FirstDisplayedPageIndex"] = value;
			}
		}

		// Token: 0x170010F7 RID: 4343
		// (get) Token: 0x06004533 RID: 17715 RVA: 0x0011BD25 File Offset: 0x0011AD25
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual FormViewRow FooterRow
		{
			get
			{
				if (this._footerRow == null)
				{
					this.EnsureChildControls();
				}
				return this._footerRow;
			}
		}

		// Token: 0x170010F8 RID: 4344
		// (get) Token: 0x06004534 RID: 17716 RVA: 0x0011BD3B File Offset: 0x0011AD3B
		[DefaultValue(null)]
		[WebCategory("Styles")]
		[WebSysDescription("FormView_FooterStyle")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle FooterStyle
		{
			get
			{
				if (this._footerStyle == null)
				{
					this._footerStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._footerStyle).TrackViewState();
					}
				}
				return this._footerStyle;
			}
		}

		// Token: 0x170010F9 RID: 4345
		// (get) Token: 0x06004535 RID: 17717 RVA: 0x0011BD69 File Offset: 0x0011AD69
		// (set) Token: 0x06004536 RID: 17718 RVA: 0x0011BD71 File Offset: 0x0011AD71
		[DefaultValue(null)]
		[WebSysDescription("FormView_FooterTemplate")]
		[Browsable(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(FormView))]
		public virtual ITemplate FooterTemplate
		{
			get
			{
				return this._footerTemplate;
			}
			set
			{
				this._footerTemplate = value;
			}
		}

		// Token: 0x170010FA RID: 4346
		// (get) Token: 0x06004537 RID: 17719 RVA: 0x0011BD7C File Offset: 0x0011AD7C
		// (set) Token: 0x06004538 RID: 17720 RVA: 0x0011BDA9 File Offset: 0x0011ADA9
		[WebSysDescription("View_FooterText")]
		[DefaultValue("")]
		[Localizable(true)]
		[WebCategory("Appearance")]
		public virtual string FooterText
		{
			get
			{
				object obj = this.ViewState["FooterText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["FooterText"] = value;
			}
		}

		// Token: 0x170010FB RID: 4347
		// (get) Token: 0x06004539 RID: 17721 RVA: 0x0011BDBC File Offset: 0x0011ADBC
		// (set) Token: 0x0600453A RID: 17722 RVA: 0x0011BDD8 File Offset: 0x0011ADD8
		[WebSysDescription("DataControls_GridLines")]
		[DefaultValue(GridLines.None)]
		[WebCategory("Appearance")]
		public virtual GridLines GridLines
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return GridLines.None;
				}
				return ((TableStyle)base.ControlStyle).GridLines;
			}
			set
			{
				((TableStyle)base.ControlStyle).GridLines = value;
			}
		}

		// Token: 0x170010FC RID: 4348
		// (get) Token: 0x0600453B RID: 17723 RVA: 0x0011BDEB File Offset: 0x0011ADEB
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual FormViewRow HeaderRow
		{
			get
			{
				if (this._headerRow == null)
				{
					this.EnsureChildControls();
				}
				return this._headerRow;
			}
		}

		// Token: 0x170010FD RID: 4349
		// (get) Token: 0x0600453C RID: 17724 RVA: 0x0011BE01 File Offset: 0x0011AE01
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[WebSysDescription("WebControl_HeaderStyle")]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle HeaderStyle
		{
			get
			{
				if (this._headerStyle == null)
				{
					this._headerStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._headerStyle).TrackViewState();
					}
				}
				return this._headerStyle;
			}
		}

		// Token: 0x170010FE RID: 4350
		// (get) Token: 0x0600453D RID: 17725 RVA: 0x0011BE2F File Offset: 0x0011AE2F
		// (set) Token: 0x0600453E RID: 17726 RVA: 0x0011BE37 File Offset: 0x0011AE37
		[Browsable(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(FormView))]
		[WebSysDescription("WebControl_HeaderTemplate")]
		[DefaultValue(null)]
		public virtual ITemplate HeaderTemplate
		{
			get
			{
				return this._headerTemplate;
			}
			set
			{
				this._headerTemplate = value;
			}
		}

		// Token: 0x170010FF RID: 4351
		// (get) Token: 0x0600453F RID: 17727 RVA: 0x0011BE40 File Offset: 0x0011AE40
		// (set) Token: 0x06004540 RID: 17728 RVA: 0x0011BE6D File Offset: 0x0011AE6D
		[Localizable(true)]
		[WebSysDescription("View_HeaderText")]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		public virtual string HeaderText
		{
			get
			{
				object obj = this.ViewState["HeaderText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["HeaderText"] = value;
			}
		}

		// Token: 0x17001100 RID: 4352
		// (get) Token: 0x06004541 RID: 17729 RVA: 0x0011BE80 File Offset: 0x0011AE80
		// (set) Token: 0x06004542 RID: 17730 RVA: 0x0011BE9C File Offset: 0x0011AE9C
		[WebSysDescription("WebControl_HorizontalAlign")]
		[Category("Layout")]
		[DefaultValue(HorizontalAlign.NotSet)]
		public virtual HorizontalAlign HorizontalAlign
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return HorizontalAlign.NotSet;
				}
				return ((TableStyle)base.ControlStyle).HorizontalAlign;
			}
			set
			{
				((TableStyle)base.ControlStyle).HorizontalAlign = value;
			}
		}

		// Token: 0x17001101 RID: 4353
		// (get) Token: 0x06004543 RID: 17731 RVA: 0x0011BEAF File Offset: 0x0011AEAF
		// (set) Token: 0x06004544 RID: 17732 RVA: 0x0011BEB7 File Offset: 0x0011AEB7
		[TemplateContainer(typeof(FormView), BindingDirection.TwoWay)]
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("FormView_InsertItemTemplate")]
		public virtual ITemplate InsertItemTemplate
		{
			get
			{
				return this._insertItemTemplate;
			}
			set
			{
				this._insertItemTemplate = value;
			}
		}

		// Token: 0x17001102 RID: 4354
		// (get) Token: 0x06004545 RID: 17733 RVA: 0x0011BEC0 File Offset: 0x0011AEC0
		[WebCategory("Styles")]
		[WebSysDescription("View_InsertRowStyle")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public TableItemStyle InsertRowStyle
		{
			get
			{
				if (this._insertRowStyle == null)
				{
					this._insertRowStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._insertRowStyle).TrackViewState();
					}
				}
				return this._insertRowStyle;
			}
		}

		// Token: 0x17001103 RID: 4355
		// (get) Token: 0x06004546 RID: 17734 RVA: 0x0011BEEE File Offset: 0x0011AEEE
		// (set) Token: 0x06004547 RID: 17735 RVA: 0x0011BEF6 File Offset: 0x0011AEF6
		[WebSysDescription("View_InsertRowStyle")]
		[TemplateContainer(typeof(FormView), BindingDirection.TwoWay)]
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public virtual ITemplate ItemTemplate
		{
			get
			{
				return this._itemTemplate;
			}
			set
			{
				this._itemTemplate = value;
			}
		}

		// Token: 0x17001104 RID: 4356
		// (get) Token: 0x06004548 RID: 17736 RVA: 0x0011BEFF File Offset: 0x0011AEFF
		private OrderedDictionary KeyTable
		{
			get
			{
				if (this._keyTable == null)
				{
					this._keyTable = new OrderedDictionary(this.DataKeyNamesInternal.Length);
				}
				return this._keyTable;
			}
		}

		// Token: 0x17001105 RID: 4357
		// (get) Token: 0x06004549 RID: 17737 RVA: 0x0011BF22 File Offset: 0x0011AF22
		// (set) Token: 0x0600454A RID: 17738 RVA: 0x0011BF4D File Offset: 0x0011AF4D
		private FormViewMode Mode
		{
			get
			{
				if (!this._modeSet || base.DesignMode)
				{
					this._mode = this.DefaultMode;
					this._modeSet = true;
				}
				return this._mode;
			}
			set
			{
				if (value < FormViewMode.ReadOnly || value > FormViewMode.Insert)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._modeSet = true;
				if (this._mode != value)
				{
					this._mode = value;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		// Token: 0x17001106 RID: 4358
		// (get) Token: 0x0600454B RID: 17739 RVA: 0x0011BF88 File Offset: 0x0011AF88
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual int PageCount
		{
			get
			{
				return this._pageCount;
			}
		}

		// Token: 0x17001107 RID: 4359
		// (get) Token: 0x0600454C RID: 17740 RVA: 0x0011BF90 File Offset: 0x0011AF90
		// (set) Token: 0x0600454D RID: 17741 RVA: 0x0011BF98 File Offset: 0x0011AF98
		private int PageIndexInternal
		{
			get
			{
				return this._pageIndex;
			}
			set
			{
				int pageIndexInternal = this.PageIndexInternal;
				if (value != pageIndexInternal)
				{
					this._pageIndex = value;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		// Token: 0x17001108 RID: 4360
		// (get) Token: 0x0600454E RID: 17742 RVA: 0x0011BFC6 File Offset: 0x0011AFC6
		// (set) Token: 0x0600454F RID: 17743 RVA: 0x0011BFE1 File Offset: 0x0011AFE1
		[WebSysDescription("FormView_PageIndex")]
		[Bindable(true)]
		[DefaultValue(0)]
		[WebCategory("Data")]
		public virtual int PageIndex
		{
			get
			{
				if (this.Mode == FormViewMode.Insert && !base.DesignMode)
				{
					return -1;
				}
				return this.PageIndexInternal;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (value >= 0)
				{
					this.PageIndexInternal = value;
				}
			}
		}

		// Token: 0x17001109 RID: 4361
		// (get) Token: 0x06004550 RID: 17744 RVA: 0x0011C000 File Offset: 0x0011B000
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("GridView_PagerSettings")]
		[WebCategory("Paging")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		public virtual PagerSettings PagerSettings
		{
			get
			{
				if (this._pagerSettings == null)
				{
					this._pagerSettings = new PagerSettings();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._pagerSettings).TrackViewState();
					}
					this._pagerSettings.PropertyChanged += this.OnPagerPropertyChanged;
				}
				return this._pagerSettings;
			}
		}

		// Token: 0x1700110A RID: 4362
		// (get) Token: 0x06004551 RID: 17745 RVA: 0x0011C050 File Offset: 0x0011B050
		[WebSysDescription("WebControl_PagerStyle")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		public TableItemStyle PagerStyle
		{
			get
			{
				if (this._pagerStyle == null)
				{
					this._pagerStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._pagerStyle).TrackViewState();
					}
				}
				return this._pagerStyle;
			}
		}

		// Token: 0x1700110B RID: 4363
		// (get) Token: 0x06004552 RID: 17746 RVA: 0x0011C07E File Offset: 0x0011B07E
		// (set) Token: 0x06004553 RID: 17747 RVA: 0x0011C086 File Offset: 0x0011B086
		[DefaultValue(null)]
		[WebSysDescription("View_PagerTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Browsable(false)]
		[TemplateContainer(typeof(FormView))]
		public virtual ITemplate PagerTemplate
		{
			get
			{
				return this._pagerTemplate;
			}
			set
			{
				this._pagerTemplate = value;
			}
		}

		// Token: 0x1700110C RID: 4364
		// (get) Token: 0x06004554 RID: 17748 RVA: 0x0011C08F File Offset: 0x0011B08F
		[WebSysDescription("FormView_Rows")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual FormViewRow Row
		{
			get
			{
				if (this._row == null)
				{
					this.EnsureChildControls();
				}
				return this._row;
			}
		}

		// Token: 0x1700110D RID: 4365
		// (get) Token: 0x06004555 RID: 17749 RVA: 0x0011C0A5 File Offset: 0x0011B0A5
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Styles")]
		[NotifyParentProperty(true)]
		[WebSysDescription("View_RowStyle")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public TableItemStyle RowStyle
		{
			get
			{
				if (this._rowStyle == null)
				{
					this._rowStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._rowStyle).TrackViewState();
					}
				}
				return this._rowStyle;
			}
		}

		// Token: 0x1700110E RID: 4366
		// (get) Token: 0x06004556 RID: 17750 RVA: 0x0011C0D3 File Offset: 0x0011B0D3
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public object SelectedValue
		{
			get
			{
				return this.DataKey.Value;
			}
		}

		// Token: 0x1700110F RID: 4367
		// (get) Token: 0x06004557 RID: 17751 RVA: 0x0011C0E0 File Offset: 0x0011B0E0
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.Table;
			}
		}

		// Token: 0x17001110 RID: 4368
		// (get) Token: 0x06004558 RID: 17752 RVA: 0x0011C0E4 File Offset: 0x0011B0E4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual FormViewRow TopPagerRow
		{
			get
			{
				if (this._topPagerRow == null)
				{
					this.EnsureChildControls();
				}
				return this._topPagerRow;
			}
		}

		// Token: 0x140000B1 RID: 177
		// (add) Token: 0x06004559 RID: 17753 RVA: 0x0011C0FA File Offset: 0x0011B0FA
		// (remove) Token: 0x0600455A RID: 17754 RVA: 0x0011C10D File Offset: 0x0011B10D
		[WebSysDescription("FormView_OnPageIndexChanged")]
		[WebCategory("Action")]
		public event EventHandler PageIndexChanged
		{
			add
			{
				base.Events.AddHandler(FormView.EventPageIndexChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(FormView.EventPageIndexChanged, value);
			}
		}

		// Token: 0x140000B2 RID: 178
		// (add) Token: 0x0600455B RID: 17755 RVA: 0x0011C120 File Offset: 0x0011B120
		// (remove) Token: 0x0600455C RID: 17756 RVA: 0x0011C133 File Offset: 0x0011B133
		[WebCategory("Action")]
		[WebSysDescription("FormView_OnPageIndexChanging")]
		public event FormViewPageEventHandler PageIndexChanging
		{
			add
			{
				base.Events.AddHandler(FormView.EventPageIndexChanging, value);
			}
			remove
			{
				base.Events.RemoveHandler(FormView.EventPageIndexChanging, value);
			}
		}

		// Token: 0x140000B3 RID: 179
		// (add) Token: 0x0600455D RID: 17757 RVA: 0x0011C146 File Offset: 0x0011B146
		// (remove) Token: 0x0600455E RID: 17758 RVA: 0x0011C159 File Offset: 0x0011B159
		[WebSysDescription("FormView_OnItemCommand")]
		[WebCategory("Action")]
		public event FormViewCommandEventHandler ItemCommand
		{
			add
			{
				base.Events.AddHandler(FormView.EventItemCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(FormView.EventItemCommand, value);
			}
		}

		// Token: 0x140000B4 RID: 180
		// (add) Token: 0x0600455F RID: 17759 RVA: 0x0011C16C File Offset: 0x0011B16C
		// (remove) Token: 0x06004560 RID: 17760 RVA: 0x0011C17F File Offset: 0x0011B17F
		[WebCategory("Behavior")]
		[WebSysDescription("FormView_OnItemCreated")]
		public event EventHandler ItemCreated
		{
			add
			{
				base.Events.AddHandler(FormView.EventItemCreated, value);
			}
			remove
			{
				base.Events.RemoveHandler(FormView.EventItemCreated, value);
			}
		}

		// Token: 0x140000B5 RID: 181
		// (add) Token: 0x06004561 RID: 17761 RVA: 0x0011C192 File Offset: 0x0011B192
		// (remove) Token: 0x06004562 RID: 17762 RVA: 0x0011C1A5 File Offset: 0x0011B1A5
		[WebSysDescription("DataControls_OnItemDeleted")]
		[WebCategory("Action")]
		public event FormViewDeletedEventHandler ItemDeleted
		{
			add
			{
				base.Events.AddHandler(FormView.EventItemDeleted, value);
			}
			remove
			{
				base.Events.RemoveHandler(FormView.EventItemDeleted, value);
			}
		}

		// Token: 0x140000B6 RID: 182
		// (add) Token: 0x06004563 RID: 17763 RVA: 0x0011C1B8 File Offset: 0x0011B1B8
		// (remove) Token: 0x06004564 RID: 17764 RVA: 0x0011C1CB File Offset: 0x0011B1CB
		[WebSysDescription("DataControls_OnItemDeleting")]
		[WebCategory("Action")]
		public event FormViewDeleteEventHandler ItemDeleting
		{
			add
			{
				base.Events.AddHandler(FormView.EventItemDeleting, value);
			}
			remove
			{
				base.Events.RemoveHandler(FormView.EventItemDeleting, value);
			}
		}

		// Token: 0x140000B7 RID: 183
		// (add) Token: 0x06004565 RID: 17765 RVA: 0x0011C1DE File Offset: 0x0011B1DE
		// (remove) Token: 0x06004566 RID: 17766 RVA: 0x0011C1F1 File Offset: 0x0011B1F1
		[WebCategory("Action")]
		[WebSysDescription("DataControls_OnItemInserted")]
		public event FormViewInsertedEventHandler ItemInserted
		{
			add
			{
				base.Events.AddHandler(FormView.EventItemInserted, value);
			}
			remove
			{
				base.Events.RemoveHandler(FormView.EventItemInserted, value);
			}
		}

		// Token: 0x140000B8 RID: 184
		// (add) Token: 0x06004567 RID: 17767 RVA: 0x0011C204 File Offset: 0x0011B204
		// (remove) Token: 0x06004568 RID: 17768 RVA: 0x0011C217 File Offset: 0x0011B217
		[WebSysDescription("DataControls_OnItemInserting")]
		[WebCategory("Action")]
		public event FormViewInsertEventHandler ItemInserting
		{
			add
			{
				base.Events.AddHandler(FormView.EventItemInserting, value);
			}
			remove
			{
				base.Events.RemoveHandler(FormView.EventItemInserting, value);
			}
		}

		// Token: 0x140000B9 RID: 185
		// (add) Token: 0x06004569 RID: 17769 RVA: 0x0011C22A File Offset: 0x0011B22A
		// (remove) Token: 0x0600456A RID: 17770 RVA: 0x0011C23D File Offset: 0x0011B23D
		[WebSysDescription("DataControls_OnItemUpdated")]
		[WebCategory("Action")]
		public event FormViewUpdatedEventHandler ItemUpdated
		{
			add
			{
				base.Events.AddHandler(FormView.EventItemUpdated, value);
			}
			remove
			{
				base.Events.RemoveHandler(FormView.EventItemUpdated, value);
			}
		}

		// Token: 0x140000BA RID: 186
		// (add) Token: 0x0600456B RID: 17771 RVA: 0x0011C250 File Offset: 0x0011B250
		// (remove) Token: 0x0600456C RID: 17772 RVA: 0x0011C263 File Offset: 0x0011B263
		[WebCategory("Action")]
		[WebSysDescription("DataControls_OnItemUpdating")]
		public event FormViewUpdateEventHandler ItemUpdating
		{
			add
			{
				base.Events.AddHandler(FormView.EventItemUpdating, value);
			}
			remove
			{
				base.Events.RemoveHandler(FormView.EventItemUpdating, value);
			}
		}

		// Token: 0x140000BB RID: 187
		// (add) Token: 0x0600456D RID: 17773 RVA: 0x0011C276 File Offset: 0x0011B276
		// (remove) Token: 0x0600456E RID: 17774 RVA: 0x0011C289 File Offset: 0x0011B289
		[WebSysDescription("FormView_OnModeChanged")]
		[WebCategory("Action")]
		public event EventHandler ModeChanged
		{
			add
			{
				base.Events.AddHandler(FormView.EventModeChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(FormView.EventModeChanged, value);
			}
		}

		// Token: 0x140000BC RID: 188
		// (add) Token: 0x0600456F RID: 17775 RVA: 0x0011C29C File Offset: 0x0011B29C
		// (remove) Token: 0x06004570 RID: 17776 RVA: 0x0011C2AF File Offset: 0x0011B2AF
		[WebCategory("Action")]
		[WebSysDescription("FormView_OnModeChanging")]
		public event FormViewModeEventHandler ModeChanging
		{
			add
			{
				base.Events.AddHandler(FormView.EventModeChanging, value);
			}
			remove
			{
				base.Events.RemoveHandler(FormView.EventModeChanging, value);
			}
		}

		// Token: 0x06004571 RID: 17777 RVA: 0x0011C2C2 File Offset: 0x0011B2C2
		public void ChangeMode(FormViewMode newMode)
		{
			this.Mode = newMode;
		}

		// Token: 0x06004572 RID: 17778 RVA: 0x0011C2CC File Offset: 0x0011B2CC
		protected override int CreateChildControls(IEnumerable dataSource, bool dataBinding)
		{
			PagedDataSource pagedDataSource = null;
			int num = this.PageIndex;
			bool allowPaging = this.AllowPaging;
			int num2 = 0;
			FormViewMode mode = this.Mode;
			if (base.DesignMode && mode == FormViewMode.Insert)
			{
				num = -1;
			}
			if (dataBinding)
			{
				DataSourceView data = this.GetData();
				DataSourceSelectArguments selectArguments = base.SelectArguments;
				if (data == null)
				{
					throw new HttpException(SR.GetString("DataBoundControl_NullView", new object[] { this.ID }));
				}
				if (mode != FormViewMode.Insert)
				{
					if (allowPaging && !data.CanPage && dataSource != null && !(dataSource is ICollection))
					{
						selectArguments.StartRowIndex = num;
						selectArguments.MaximumRows = 1;
						data.Select(selectArguments, new DataSourceViewSelectCallback(this.SelectCallback));
					}
					if (this._useServerPaging)
					{
						if (data.CanRetrieveTotalRowCount)
						{
							pagedDataSource = this.CreateServerPagedDataSource(selectArguments.TotalRowCount);
						}
						else
						{
							ICollection collection = dataSource as ICollection;
							if (collection == null)
							{
								throw new HttpException(SR.GetString("DataBoundControl_NeedICollectionOrTotalRowCount", new object[] { base.GetType().Name }));
							}
							pagedDataSource = this.CreateServerPagedDataSource(checked(this.PageIndex + collection.Count));
						}
					}
					else
					{
						pagedDataSource = this.CreatePagedDataSource();
					}
				}
			}
			else
			{
				pagedDataSource = this.CreatePagedDataSource();
			}
			if (mode != FormViewMode.Insert)
			{
				pagedDataSource.DataSource = dataSource;
			}
			IEnumerator enumerator = null;
			OrderedDictionary keyTable = this.KeyTable;
			if (!dataBinding)
			{
				enumerator = dataSource.GetEnumerator();
				ICollection collection2 = dataSource as ICollection;
				if (collection2 == null)
				{
					throw new HttpException(SR.GetString("DataControls_DataSourceMustBeCollectionWhenNotDataBinding"));
				}
				num2 = collection2.Count;
			}
			else
			{
				keyTable.Clear();
				if (dataSource != null)
				{
					if (mode != FormViewMode.Insert)
					{
						ICollection collection3 = dataSource as ICollection;
						if (collection3 == null && pagedDataSource.IsPagingEnabled && !pagedDataSource.IsServerPagingEnabled)
						{
							throw new HttpException(SR.GetString("FormView_DataSourceMustBeCollection", new object[] { this.ID }));
						}
						if (pagedDataSource.IsPagingEnabled)
						{
							num2 = pagedDataSource.DataSourceCount;
						}
						else if (collection3 != null)
						{
							num2 = collection3.Count;
						}
					}
					enumerator = dataSource.GetEnumerator();
				}
			}
			Table table = this.CreateTable();
			TableRowCollection rows = table.Rows;
			bool flag = false;
			object obj = null;
			this.Controls.Add(table);
			if (enumerator != null)
			{
				flag = enumerator.MoveNext();
			}
			if (!flag && mode != FormViewMode.Insert)
			{
				if (this.EmptyDataText.Length > 0 || this._emptyDataTemplate != null)
				{
					this._row = this.CreateRow(0, DataControlRowType.EmptyDataRow, DataControlRowState.Normal, rows, null);
				}
				num2 = 0;
			}
			else
			{
				int i = 0;
				if (!this._useServerPaging)
				{
					while (i < num)
					{
						obj = enumerator.Current;
						flag = enumerator.MoveNext();
						if (!flag)
						{
							this._pageIndex = i;
							pagedDataSource.CurrentPageIndex = i;
							num = i;
							break;
						}
						i++;
					}
				}
				if (flag)
				{
					this._dataItem = enumerator.Current;
				}
				else
				{
					this._dataItem = obj;
				}
				if ((!this._useServerPaging && !(dataSource is ICollection)) || (this._useServerPaging && num2 < 0))
				{
					num2 = i;
					while (flag)
					{
						num2++;
						flag = enumerator.MoveNext();
					}
				}
				this._dataItemIndex = i;
				bool flag2 = num2 <= 1 && !this._useServerPaging;
				if (allowPaging && this.PagerSettings.Visible && this._pagerSettings.IsPagerOnTop && mode != FormViewMode.Insert && !flag2)
				{
					this._topPagerRow = this.CreateRow(num, DataControlRowType.Pager, DataControlRowState.Normal, rows, pagedDataSource);
				}
				this._headerRow = this.CreateRow(num, DataControlRowType.Header, DataControlRowState.Normal, rows, null);
				if (this._headerTemplate == null && this.HeaderText.Length == 0)
				{
					this._headerRow.Visible = false;
				}
				this._row = this.CreateDataRow(dataBinding, rows, this._dataItem);
				if (num >= 0)
				{
					string[] dataKeyNamesInternal = this.DataKeyNamesInternal;
					if (dataBinding && dataKeyNamesInternal.Length != 0)
					{
						foreach (string text in dataKeyNamesInternal)
						{
							object propertyValue = DataBinder.GetPropertyValue(this._dataItem, text);
							keyTable.Add(text, propertyValue);
						}
						this._dataKey = new DataKey(keyTable);
					}
				}
				this._footerRow = this.CreateRow(num, DataControlRowType.Footer, DataControlRowState.Normal, rows, null);
				if (this._footerTemplate == null && this.FooterText.Length == 0)
				{
					this._footerRow.Visible = false;
				}
				if (allowPaging && this.PagerSettings.Visible && this._pagerSettings.IsPagerOnBottom && mode != FormViewMode.Insert && !flag2)
				{
					this._bottomPagerRow = this.CreateRow(num, DataControlRowType.Pager, DataControlRowState.Normal, rows, pagedDataSource);
				}
			}
			this._pageCount = num2;
			this.OnItemCreated(EventArgs.Empty);
			if (dataBinding)
			{
				this.DataBind(false);
			}
			return num2;
		}

		// Token: 0x06004573 RID: 17779 RVA: 0x0011C734 File Offset: 0x0011B734
		protected override Style CreateControlStyle()
		{
			return new TableStyle
			{
				CellSpacing = 0
			};
		}

		// Token: 0x06004574 RID: 17780 RVA: 0x0011C750 File Offset: 0x0011B750
		private FormViewRow CreateDataRow(bool dataBinding, TableRowCollection rows, object dataItem)
		{
			ITemplate template = null;
			switch (this.Mode)
			{
			case FormViewMode.ReadOnly:
				template = this._itemTemplate;
				break;
			case FormViewMode.Edit:
				template = this._editItemTemplate;
				break;
			case FormViewMode.Insert:
				if (this._insertItemTemplate != null)
				{
					template = this._insertItemTemplate;
				}
				else
				{
					template = this._editItemTemplate;
				}
				break;
			}
			if (template != null)
			{
				return this.CreateDataRowFromTemplates(dataBinding, rows);
			}
			return null;
		}

		// Token: 0x06004575 RID: 17781 RVA: 0x0011C7B4 File Offset: 0x0011B7B4
		private FormViewRow CreateDataRowFromTemplates(bool dataBinding, TableRowCollection rows)
		{
			int pageIndex = this.PageIndex;
			FormViewMode mode = this.Mode;
			DataControlRowState dataControlRowState = DataControlRowState.Normal;
			if (mode == FormViewMode.Edit)
			{
				dataControlRowState |= DataControlRowState.Edit;
			}
			else if (mode == FormViewMode.Insert)
			{
				dataControlRowState |= DataControlRowState.Insert;
			}
			return this.CreateRow(this.PageIndex, DataControlRowType.DataRow, dataControlRowState, rows, null);
		}

		// Token: 0x06004576 RID: 17782 RVA: 0x0011C7F8 File Offset: 0x0011B7F8
		protected override DataSourceSelectArguments CreateDataSourceSelectArguments()
		{
			DataSourceSelectArguments dataSourceSelectArguments = new DataSourceSelectArguments();
			DataSourceView data = this.GetData();
			this._useServerPaging = this.AllowPaging && data.CanPage;
			if (this._useServerPaging)
			{
				dataSourceSelectArguments.StartRowIndex = this.PageIndex;
				if (data.CanRetrieveTotalRowCount)
				{
					dataSourceSelectArguments.RetrieveTotalRowCount = true;
					dataSourceSelectArguments.MaximumRows = 1;
				}
				else
				{
					dataSourceSelectArguments.MaximumRows = -1;
				}
			}
			return dataSourceSelectArguments;
		}

		// Token: 0x06004577 RID: 17783 RVA: 0x0011C860 File Offset: 0x0011B860
		private void CreateNextPrevPager(TableRow row, PagedDataSource pagedDataSource, bool addFirstLastPageButtons)
		{
			PagerSettings pagerSettings = this.PagerSettings;
			string previousPageImageUrl = pagerSettings.PreviousPageImageUrl;
			string nextPageImageUrl = pagerSettings.NextPageImageUrl;
			bool isFirstPage = pagedDataSource.IsFirstPage;
			bool isLastPage = pagedDataSource.IsLastPage;
			if (addFirstLastPageButtons && !isFirstPage)
			{
				string firstPageImageUrl = pagerSettings.FirstPageImageUrl;
				TableCell tableCell = new TableCell();
				row.Cells.Add(tableCell);
				IButtonControl buttonControl;
				if (firstPageImageUrl.Length > 0)
				{
					buttonControl = new DataControlImageButton(this);
					((ImageButton)buttonControl).ImageUrl = firstPageImageUrl;
					((ImageButton)buttonControl).AlternateText = HttpUtility.HtmlDecode(pagerSettings.FirstPageText);
				}
				else
				{
					buttonControl = new DataControlPagerLinkButton(this);
					((DataControlPagerLinkButton)buttonControl).Text = pagerSettings.FirstPageText;
				}
				buttonControl.CommandName = "Page";
				buttonControl.CommandArgument = "First";
				tableCell.Controls.Add((Control)buttonControl);
			}
			if (!isFirstPage)
			{
				TableCell tableCell2 = new TableCell();
				row.Cells.Add(tableCell2);
				IButtonControl buttonControl2;
				if (previousPageImageUrl.Length > 0)
				{
					buttonControl2 = new DataControlImageButton(this);
					((ImageButton)buttonControl2).ImageUrl = previousPageImageUrl;
					((ImageButton)buttonControl2).AlternateText = HttpUtility.HtmlDecode(pagerSettings.PreviousPageText);
				}
				else
				{
					buttonControl2 = new DataControlPagerLinkButton(this);
					((DataControlPagerLinkButton)buttonControl2).Text = pagerSettings.PreviousPageText;
				}
				buttonControl2.CommandName = "Page";
				buttonControl2.CommandArgument = "Prev";
				tableCell2.Controls.Add((Control)buttonControl2);
			}
			if (!isLastPage)
			{
				TableCell tableCell3 = new TableCell();
				row.Cells.Add(tableCell3);
				IButtonControl buttonControl3;
				if (nextPageImageUrl.Length > 0)
				{
					buttonControl3 = new DataControlImageButton(this);
					((ImageButton)buttonControl3).ImageUrl = nextPageImageUrl;
					((ImageButton)buttonControl3).AlternateText = HttpUtility.HtmlDecode(pagerSettings.NextPageText);
				}
				else
				{
					buttonControl3 = new DataControlPagerLinkButton(this);
					((DataControlPagerLinkButton)buttonControl3).Text = pagerSettings.NextPageText;
				}
				buttonControl3.CommandName = "Page";
				buttonControl3.CommandArgument = "Next";
				tableCell3.Controls.Add((Control)buttonControl3);
			}
			if (addFirstLastPageButtons && !isLastPage)
			{
				string lastPageImageUrl = pagerSettings.LastPageImageUrl;
				TableCell tableCell4 = new TableCell();
				row.Cells.Add(tableCell4);
				IButtonControl buttonControl4;
				if (lastPageImageUrl.Length > 0)
				{
					buttonControl4 = new DataControlImageButton(this);
					((ImageButton)buttonControl4).ImageUrl = lastPageImageUrl;
					((ImageButton)buttonControl4).AlternateText = HttpUtility.HtmlDecode(pagerSettings.LastPageText);
				}
				else
				{
					buttonControl4 = new DataControlPagerLinkButton(this);
					((DataControlPagerLinkButton)buttonControl4).Text = pagerSettings.LastPageText;
				}
				buttonControl4.CommandName = "Page";
				buttonControl4.CommandArgument = "Last";
				tableCell4.Controls.Add((Control)buttonControl4);
			}
		}

		// Token: 0x06004578 RID: 17784 RVA: 0x0011CB10 File Offset: 0x0011BB10
		private void CreateNumericPager(TableRow row, PagedDataSource pagedDataSource, bool addFirstLastPageButtons)
		{
			PagerSettings pagerSettings = this.PagerSettings;
			int pageCount = pagedDataSource.PageCount;
			int num = pagedDataSource.CurrentPageIndex + 1;
			int pageButtonCount = pagerSettings.PageButtonCount;
			int num2 = pageButtonCount;
			int num3 = this.FirstDisplayedPageIndex + 1;
			if (pageCount < num2)
			{
				num2 = pageCount;
			}
			int num4 = 1;
			int num5 = num2;
			if (num > num5)
			{
				int num6 = (num - 1) / pageButtonCount;
				bool flag = num - num3 >= 0 && num - num3 < pageButtonCount;
				if (num3 > 0 && flag)
				{
					num4 = num3;
				}
				else
				{
					num4 = num6 * pageButtonCount + 1;
				}
				num5 = num4 + pageButtonCount - 1;
				if (num5 > pageCount)
				{
					num5 = pageCount;
				}
				if (num5 - num4 + 1 < pageButtonCount)
				{
					num4 = Math.Max(1, num5 - pageButtonCount + 1);
				}
				this.FirstDisplayedPageIndex = num4 - 1;
			}
			if (addFirstLastPageButtons && num != 1 && num4 != 1)
			{
				string firstPageImageUrl = pagerSettings.FirstPageImageUrl;
				TableCell tableCell = new TableCell();
				row.Cells.Add(tableCell);
				IButtonControl buttonControl;
				if (firstPageImageUrl.Length > 0)
				{
					buttonControl = new DataControlImageButton(this);
					((ImageButton)buttonControl).ImageUrl = firstPageImageUrl;
					((ImageButton)buttonControl).AlternateText = HttpUtility.HtmlDecode(pagerSettings.FirstPageText);
				}
				else
				{
					buttonControl = new DataControlPagerLinkButton(this);
					((DataControlPagerLinkButton)buttonControl).Text = pagerSettings.FirstPageText;
				}
				buttonControl.CommandName = "Page";
				buttonControl.CommandArgument = "First";
				tableCell.Controls.Add((Control)buttonControl);
			}
			if (num4 != 1)
			{
				TableCell tableCell2 = new TableCell();
				row.Cells.Add(tableCell2);
				LinkButton linkButton = new DataControlPagerLinkButton(this);
				linkButton.Text = "...";
				linkButton.CommandName = "Page";
				linkButton.CommandArgument = (num4 - 1).ToString(NumberFormatInfo.InvariantInfo);
				tableCell2.Controls.Add(linkButton);
			}
			for (int i = num4; i <= num5; i++)
			{
				TableCell tableCell3 = new TableCell();
				row.Cells.Add(tableCell3);
				string text = i.ToString(NumberFormatInfo.InvariantInfo);
				if (i == num)
				{
					Label label = new Label();
					label.Text = text;
					tableCell3.Controls.Add(label);
				}
				else
				{
					LinkButton linkButton = new DataControlPagerLinkButton(this);
					linkButton.Text = text;
					linkButton.CommandName = "Page";
					linkButton.CommandArgument = text;
					tableCell3.Controls.Add(linkButton);
				}
			}
			if (pageCount > num5)
			{
				TableCell tableCell4 = new TableCell();
				row.Cells.Add(tableCell4);
				LinkButton linkButton = new DataControlPagerLinkButton(this);
				linkButton.Text = "...";
				linkButton.CommandName = "Page";
				linkButton.CommandArgument = (num5 + 1).ToString(NumberFormatInfo.InvariantInfo);
				tableCell4.Controls.Add(linkButton);
			}
			bool flag2 = num5 == pageCount;
			if (addFirstLastPageButtons && num != pageCount && !flag2)
			{
				string lastPageImageUrl = pagerSettings.LastPageImageUrl;
				TableCell tableCell5 = new TableCell();
				row.Cells.Add(tableCell5);
				IButtonControl buttonControl2;
				if (lastPageImageUrl.Length > 0)
				{
					buttonControl2 = new DataControlImageButton(this);
					((ImageButton)buttonControl2).ImageUrl = lastPageImageUrl;
					((ImageButton)buttonControl2).AlternateText = HttpUtility.HtmlDecode(pagerSettings.LastPageText);
				}
				else
				{
					buttonControl2 = new DataControlPagerLinkButton(this);
					((DataControlPagerLinkButton)buttonControl2).Text = pagerSettings.LastPageText;
				}
				buttonControl2.CommandName = "Page";
				buttonControl2.CommandArgument = "Last";
				tableCell5.Controls.Add((Control)buttonControl2);
			}
		}

		// Token: 0x06004579 RID: 17785 RVA: 0x0011CE7C File Offset: 0x0011BE7C
		private PagedDataSource CreatePagedDataSource()
		{
			return new PagedDataSource
			{
				CurrentPageIndex = this.PageIndex,
				PageSize = 1,
				AllowPaging = this.AllowPaging,
				AllowCustomPaging = false,
				AllowServerPaging = false,
				VirtualCount = 0
			};
		}

		// Token: 0x0600457A RID: 17786 RVA: 0x0011CEC4 File Offset: 0x0011BEC4
		private PagedDataSource CreateServerPagedDataSource(int totalRowCount)
		{
			return new PagedDataSource
			{
				CurrentPageIndex = this.PageIndex,
				PageSize = 1,
				AllowPaging = this.AllowPaging,
				AllowCustomPaging = false,
				AllowServerPaging = true,
				VirtualCount = totalRowCount
			};
		}

		// Token: 0x0600457B RID: 17787 RVA: 0x0011CF0C File Offset: 0x0011BF0C
		private FormViewRow CreateRow(int itemIndex, DataControlRowType rowType, DataControlRowState rowState, TableRowCollection rows, PagedDataSource pagedDataSource)
		{
			FormViewRow formViewRow = this.CreateRow(itemIndex, rowType, rowState);
			rows.Add(formViewRow);
			if (rowType != DataControlRowType.Pager)
			{
				this.InitializeRow(formViewRow);
			}
			else
			{
				this.InitializePager(formViewRow, pagedDataSource);
			}
			return formViewRow;
		}

		// Token: 0x0600457C RID: 17788 RVA: 0x0011CF43 File Offset: 0x0011BF43
		protected virtual FormViewRow CreateRow(int itemIndex, DataControlRowType rowType, DataControlRowState rowState)
		{
			if (rowType == DataControlRowType.Pager)
			{
				return new FormViewPagerRow(itemIndex, rowType, rowState);
			}
			return new FormViewRow(itemIndex, rowType, rowState);
		}

		// Token: 0x0600457D RID: 17789 RVA: 0x0011CF5A File Offset: 0x0011BF5A
		protected virtual Table CreateTable()
		{
			return new ChildTable(string.IsNullOrEmpty(this.ID) ? null : this.ClientID);
		}

		// Token: 0x0600457E RID: 17790 RVA: 0x0011CF77 File Offset: 0x0011BF77
		public sealed override void DataBind()
		{
			base.DataBind();
		}

		// Token: 0x0600457F RID: 17791 RVA: 0x0011CF7F File Offset: 0x0011BF7F
		public virtual void DeleteItem()
		{
			this.HandleDelete(string.Empty);
		}

		// Token: 0x06004580 RID: 17792 RVA: 0x0011CF8C File Offset: 0x0011BF8C
		protected override void EnsureDataBound()
		{
			if (base.RequiresDataBinding && this.Mode == FormViewMode.Insert)
			{
				this.OnDataBinding(EventArgs.Empty);
				base.RequiresDataBinding = false;
				base.MarkAsDataBound();
				if (this._adapter != null)
				{
					DataBoundControlAdapter dataBoundControlAdapter = this._adapter as DataBoundControlAdapter;
					if (dataBoundControlAdapter != null)
					{
						dataBoundControlAdapter.PerformDataBinding(null);
					}
					else
					{
						this.PerformDataBinding(null);
					}
				}
				else
				{
					this.PerformDataBinding(null);
				}
				this.OnDataBound(EventArgs.Empty);
				return;
			}
			base.EnsureDataBound();
		}

		// Token: 0x06004581 RID: 17793 RVA: 0x0011D004 File Offset: 0x0011C004
		protected virtual void ExtractRowValues(IOrderedDictionary fieldValues, bool includeKeys)
		{
			if (fieldValues == null)
			{
				return;
			}
			DataBoundControlHelper.ExtractValuesFromBindableControls(fieldValues, this);
			IBindableTemplate bindableTemplate = null;
			if (this.Mode == FormViewMode.ReadOnly && this.ItemTemplate != null)
			{
				bindableTemplate = this.ItemTemplate as IBindableTemplate;
			}
			else if ((this.Mode == FormViewMode.Edit || (this.Mode == FormViewMode.Insert && this.InsertItemTemplate == null)) && this.EditItemTemplate != null)
			{
				bindableTemplate = this.EditItemTemplate as IBindableTemplate;
			}
			else if (this.Mode == FormViewMode.Insert && this.InsertItemTemplate != null)
			{
				bindableTemplate = this.InsertItemTemplate as IBindableTemplate;
			}
			string[] dataKeyNamesInternal = this.DataKeyNamesInternal;
			if (bindableTemplate != null && this != null && bindableTemplate != null)
			{
				foreach (object obj in bindableTemplate.ExtractValues(this))
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					if (includeKeys || Array.IndexOf(dataKeyNamesInternal, dictionaryEntry.Key) == -1)
					{
						fieldValues[dictionaryEntry.Key] = dictionaryEntry.Value;
					}
				}
			}
		}

		// Token: 0x06004582 RID: 17794 RVA: 0x0011D110 File Offset: 0x0011C110
		private void HandleCancel()
		{
			bool isBoundUsingDataSourceID = base.IsBoundUsingDataSourceID;
			FormViewModeEventArgs e = new FormViewModeEventArgs(this.DefaultMode, true);
			this.OnModeChanging(e);
			if (e.Cancel)
			{
				return;
			}
			if (isBoundUsingDataSourceID)
			{
				this.Mode = e.NewMode;
				this.OnModeChanged(EventArgs.Empty);
			}
			base.RequiresDataBinding = true;
		}

		// Token: 0x06004583 RID: 17795 RVA: 0x0011D164 File Offset: 0x0011C164
		private void HandleDelete(string commandArg)
		{
			int pageIndex = this.PageIndex;
			if (pageIndex < 0)
			{
				return;
			}
			DataSourceView dataSourceView = null;
			int pageIndex2 = this.PageIndex;
			bool isBoundUsingDataSourceID = base.IsBoundUsingDataSourceID;
			if (isBoundUsingDataSourceID)
			{
				dataSourceView = this.GetData();
				if (dataSourceView == null)
				{
					throw new HttpException(SR.GetString("View_DataSourceReturnedNullView", new object[] { this.ID }));
				}
			}
			FormViewDeleteEventArgs e = new FormViewDeleteEventArgs(pageIndex2);
			if (isBoundUsingDataSourceID)
			{
				this.ExtractRowValues(e.Values, false);
				foreach (object obj in this.DataKey.Values)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					e.Keys.Add(dictionaryEntry.Key, dictionaryEntry.Value);
					if (e.Values.Contains(dictionaryEntry.Key))
					{
						e.Values.Remove(dictionaryEntry.Key);
					}
				}
			}
			this.OnItemDeleting(e);
			if (e.Cancel)
			{
				return;
			}
			if (isBoundUsingDataSourceID)
			{
				this._deleteKeys = e.Keys;
				this._deleteValues = e.Values;
				dataSourceView.Delete(e.Keys, e.Values, new DataSourceViewOperationCallback(this.HandleDeleteCallback));
			}
		}

		// Token: 0x06004584 RID: 17796 RVA: 0x0011D2C0 File Offset: 0x0011C2C0
		private bool HandleDeleteCallback(int affectedRows, Exception ex)
		{
			int pageIndex = this.PageIndex;
			FormViewDeletedEventArgs e = new FormViewDeletedEventArgs(affectedRows, ex);
			e.SetKeys(this._deleteKeys);
			e.SetValues(this._deleteValues);
			this.OnItemDeleted(e);
			this._deleteKeys = null;
			this._deleteValues = null;
			if (ex != null && !e.ExceptionHandled && this.PageIsValidAfterModelException())
			{
				return false;
			}
			if (pageIndex == this._pageCount - 1)
			{
				this.HandlePage(pageIndex - 1);
			}
			base.RequiresDataBinding = true;
			return true;
		}

		// Token: 0x06004585 RID: 17797 RVA: 0x0011D33C File Offset: 0x0011C33C
		private void HandleEdit()
		{
			if (this.PageIndex < 0)
			{
				return;
			}
			FormViewModeEventArgs e = new FormViewModeEventArgs(FormViewMode.Edit, false);
			this.OnModeChanging(e);
			if (e.Cancel)
			{
				return;
			}
			if (base.IsBoundUsingDataSourceID)
			{
				this.Mode = e.NewMode;
				this.OnModeChanged(EventArgs.Empty);
			}
			base.RequiresDataBinding = true;
		}

		// Token: 0x06004586 RID: 17798 RVA: 0x0011D394 File Offset: 0x0011C394
		private bool HandleEvent(EventArgs e, bool causesValidation, string validationGroup)
		{
			bool flag = false;
			this._modelValidationGroup = null;
			if (causesValidation && this.Page != null)
			{
				this.Page.Validate(validationGroup);
				if (this.EnableModelValidation)
				{
					this._modelValidationGroup = validationGroup;
				}
			}
			FormViewCommandEventArgs e2 = e as FormViewCommandEventArgs;
			if (e2 != null)
			{
				this.OnItemCommand(e2);
				flag = true;
				string commandName = e2.CommandName;
				int num = this.PageIndex;
				if (StringUtil.EqualsIgnoreCase(commandName, "Page"))
				{
					string text = (string)e2.CommandArgument;
					if (StringUtil.EqualsIgnoreCase(text, "Next"))
					{
						num++;
					}
					else if (StringUtil.EqualsIgnoreCase(text, "Prev"))
					{
						num--;
					}
					else if (StringUtil.EqualsIgnoreCase(text, "First"))
					{
						num = 0;
					}
					else if (StringUtil.EqualsIgnoreCase(text, "Last"))
					{
						num = this.PageCount - 1;
					}
					else
					{
						num = Convert.ToInt32(text, CultureInfo.InvariantCulture) - 1;
					}
					this.HandlePage(num);
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "Edit"))
				{
					this.HandleEdit();
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "Update"))
				{
					this.HandleUpdate((string)e2.CommandArgument, causesValidation);
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "Cancel"))
				{
					this.HandleCancel();
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "Delete"))
				{
					this.HandleDelete((string)e2.CommandArgument);
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "Insert"))
				{
					this.HandleInsert((string)e2.CommandArgument, causesValidation);
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "New"))
				{
					this.HandleNew();
				}
				else
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06004587 RID: 17799 RVA: 0x0011D524 File Offset: 0x0011C524
		private void HandleInsert(string commandArg, bool causesValidation)
		{
			if (causesValidation && this.Page != null && !this.Page.IsValid)
			{
				return;
			}
			if (this.Mode != FormViewMode.Insert)
			{
				throw new HttpException(SR.GetString("DetailsViewFormView_ControlMustBeInInsertMode", new object[] { "FormView", this.ID }));
			}
			DataSourceView dataSourceView = null;
			bool isBoundUsingDataSourceID = base.IsBoundUsingDataSourceID;
			if (isBoundUsingDataSourceID)
			{
				dataSourceView = this.GetData();
				if (dataSourceView == null)
				{
					throw new HttpException(SR.GetString("View_DataSourceReturnedNullView", new object[] { this.ID }));
				}
			}
			FormViewInsertEventArgs e = new FormViewInsertEventArgs(commandArg);
			if (isBoundUsingDataSourceID)
			{
				this.ExtractRowValues(e.Values, true);
			}
			this.OnItemInserting(e);
			if (e.Cancel)
			{
				return;
			}
			if (isBoundUsingDataSourceID)
			{
				this._insertValues = e.Values;
				dataSourceView.Insert(e.Values, new DataSourceViewOperationCallback(this.HandleInsertCallback));
			}
		}

		// Token: 0x06004588 RID: 17800 RVA: 0x0011D604 File Offset: 0x0011C604
		private bool HandleInsertCallback(int affectedRows, Exception ex)
		{
			FormViewInsertedEventArgs e = new FormViewInsertedEventArgs(affectedRows, ex);
			e.SetValues(this._insertValues);
			this.OnItemInserted(e);
			this._insertValues = null;
			if (ex != null && !e.ExceptionHandled)
			{
				if (this.PageIsValidAfterModelException())
				{
					return false;
				}
				e.KeepInInsertMode = true;
			}
			if (!e.KeepInInsertMode)
			{
				FormViewModeEventArgs e2 = new FormViewModeEventArgs(this.DefaultMode, false);
				this.OnModeChanging(e2);
				if (!e2.Cancel)
				{
					this.Mode = e2.NewMode;
					this.OnModeChanged(EventArgs.Empty);
					base.RequiresDataBinding = true;
				}
			}
			return true;
		}

		// Token: 0x06004589 RID: 17801 RVA: 0x0011D694 File Offset: 0x0011C694
		private void HandleNew()
		{
			FormViewModeEventArgs e = new FormViewModeEventArgs(FormViewMode.Insert, false);
			this.OnModeChanging(e);
			if (e.Cancel)
			{
				return;
			}
			if (base.IsBoundUsingDataSourceID)
			{
				this.Mode = e.NewMode;
				this.OnModeChanged(EventArgs.Empty);
			}
			base.RequiresDataBinding = true;
		}

		// Token: 0x0600458A RID: 17802 RVA: 0x0011D6E0 File Offset: 0x0011C6E0
		private void HandlePage(int newPage)
		{
			if (!this.AllowPaging)
			{
				return;
			}
			if (this.PageIndex < 0)
			{
				return;
			}
			bool isBoundUsingDataSourceID = base.IsBoundUsingDataSourceID;
			FormViewPageEventArgs e = new FormViewPageEventArgs(newPage);
			this.OnPageIndexChanging(e);
			if (e.Cancel)
			{
				return;
			}
			if (isBoundUsingDataSourceID)
			{
				if (e.NewPageIndex <= -1)
				{
					return;
				}
				if (e.NewPageIndex >= this.PageCount && this._pageIndex == this.PageCount - 1)
				{
					return;
				}
				this._keyTable = null;
				this._pageIndex = e.NewPageIndex;
			}
			this.OnPageIndexChanged(EventArgs.Empty);
			base.RequiresDataBinding = true;
		}

		// Token: 0x0600458B RID: 17803 RVA: 0x0011D774 File Offset: 0x0011C774
		private void HandleUpdate(string commandArg, bool causesValidation)
		{
			if (causesValidation && this.Page != null && !this.Page.IsValid)
			{
				return;
			}
			if (this.Mode != FormViewMode.Edit)
			{
				throw new HttpException(SR.GetString("DetailsViewFormView_ControlMustBeInEditMode", new object[] { "FormView", this.ID }));
			}
			if (this.PageIndex < 0)
			{
				return;
			}
			DataSourceView dataSourceView = null;
			bool isBoundUsingDataSourceID = base.IsBoundUsingDataSourceID;
			if (isBoundUsingDataSourceID)
			{
				dataSourceView = this.GetData();
				if (dataSourceView == null)
				{
					throw new HttpException(SR.GetString("View_DataSourceReturnedNullView", new object[] { this.ID }));
				}
			}
			FormViewUpdateEventArgs e = new FormViewUpdateEventArgs(commandArg);
			if (isBoundUsingDataSourceID)
			{
				foreach (object obj in this.BoundFieldValues)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					e.OldValues.Add(dictionaryEntry.Key, dictionaryEntry.Value);
				}
				this.ExtractRowValues(e.NewValues, true);
				foreach (object obj2 in this.DataKey.Values)
				{
					DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
					e.Keys.Add(dictionaryEntry2.Key, dictionaryEntry2.Value);
				}
			}
			this.OnItemUpdating(e);
			if (e.Cancel)
			{
				return;
			}
			if (isBoundUsingDataSourceID)
			{
				this._updateKeys = e.Keys;
				this._updateOldValues = e.OldValues;
				this._updateNewValues = e.NewValues;
				dataSourceView.Update(e.Keys, e.NewValues, e.OldValues, new DataSourceViewOperationCallback(this.HandleUpdateCallback));
			}
		}

		// Token: 0x0600458C RID: 17804 RVA: 0x0011D958 File Offset: 0x0011C958
		private bool HandleUpdateCallback(int affectedRows, Exception ex)
		{
			FormViewUpdatedEventArgs e = new FormViewUpdatedEventArgs(affectedRows, ex);
			e.SetOldValues(this._updateOldValues);
			e.SetNewValues(this._updateNewValues);
			e.SetKeys(this._updateKeys);
			this.OnItemUpdated(e);
			this._updateKeys = null;
			this._updateOldValues = null;
			this._updateNewValues = null;
			if (ex != null && !e.ExceptionHandled)
			{
				if (this.PageIsValidAfterModelException())
				{
					return false;
				}
				e.KeepInEditMode = true;
			}
			if (!e.KeepInEditMode)
			{
				FormViewModeEventArgs e2 = new FormViewModeEventArgs(this.DefaultMode, false);
				this.OnModeChanging(e2);
				if (!e2.Cancel)
				{
					this.Mode = e2.NewMode;
					this.OnModeChanged(EventArgs.Empty);
					base.RequiresDataBinding = true;
				}
			}
			return true;
		}

		// Token: 0x0600458D RID: 17805 RVA: 0x0011DA0C File Offset: 0x0011CA0C
		protected virtual void InitializePager(FormViewRow row, PagedDataSource pagedDataSource)
		{
			TableCell tableCell = new TableCell();
			PagerSettings pagerSettings = this.PagerSettings;
			if (this._pagerTemplate != null)
			{
				this._pagerTemplate.InstantiateIn(tableCell);
			}
			else
			{
				PagerTable pagerTable = new PagerTable();
				TableRow tableRow = new TableRow();
				tableCell.Controls.Add(pagerTable);
				pagerTable.Rows.Add(tableRow);
				switch (pagerSettings.Mode)
				{
				case PagerButtons.NextPrevious:
					this.CreateNextPrevPager(tableRow, pagedDataSource, false);
					break;
				case PagerButtons.Numeric:
					this.CreateNumericPager(tableRow, pagedDataSource, false);
					break;
				case PagerButtons.NextPreviousFirstLast:
					this.CreateNextPrevPager(tableRow, pagedDataSource, true);
					break;
				case PagerButtons.NumericFirstLast:
					this.CreateNumericPager(tableRow, pagedDataSource, true);
					break;
				}
			}
			tableCell.ColumnSpan = 2;
			row.Cells.Add(tableCell);
		}

		// Token: 0x0600458E RID: 17806 RVA: 0x0011DAC0 File Offset: 0x0011CAC0
		protected virtual void InitializeRow(FormViewRow row)
		{
			TableCellCollection cells = row.Cells;
			TableCell tableCell = new TableCell();
			ITemplate template = this._itemTemplate;
			int itemIndex = row.ItemIndex;
			DataControlRowState rowState = row.RowState;
			switch (row.RowType)
			{
			case DataControlRowType.Header:
			{
				template = this._headerTemplate;
				tableCell.ColumnSpan = 2;
				string headerText = this.HeaderText;
				if (this._headerTemplate == null && headerText.Length > 0)
				{
					tableCell.Text = headerText;
				}
				break;
			}
			case DataControlRowType.Footer:
			{
				template = this._footerTemplate;
				tableCell.ColumnSpan = 2;
				string footerText = this.FooterText;
				if (this._footerTemplate == null && footerText.Length > 0)
				{
					tableCell.Text = footerText;
				}
				break;
			}
			case DataControlRowType.DataRow:
				tableCell.ColumnSpan = 2;
				if ((rowState & DataControlRowState.Edit) != DataControlRowState.Normal && this._editItemTemplate != null)
				{
					template = this._editItemTemplate;
				}
				if ((rowState & DataControlRowState.Insert) != DataControlRowState.Normal)
				{
					if (this._insertItemTemplate != null)
					{
						template = this._insertItemTemplate;
					}
					else
					{
						template = this._editItemTemplate;
					}
				}
				break;
			case DataControlRowType.EmptyDataRow:
			{
				template = this._emptyDataTemplate;
				string emptyDataText = this.EmptyDataText;
				if (this._emptyDataTemplate == null && emptyDataText.Length > 0)
				{
					tableCell.Text = emptyDataText;
				}
				break;
			}
			}
			if (template != null)
			{
				template.InstantiateIn(tableCell);
			}
			cells.Add(tableCell);
		}

		// Token: 0x0600458F RID: 17807 RVA: 0x0011DBFD File Offset: 0x0011CBFD
		public virtual void InsertItem(bool causesValidation)
		{
			this.HandleInsert(string.Empty, causesValidation);
		}

		// Token: 0x06004590 RID: 17808 RVA: 0x0011DC0B File Offset: 0x0011CC0B
		public virtual bool IsBindableType(Type type)
		{
			return DataBoundControlHelper.IsBindableType(type);
		}

		// Token: 0x06004591 RID: 17809 RVA: 0x0011DC14 File Offset: 0x0011CC14
		protected internal override void LoadControlState(object savedState)
		{
			this._pageIndex = 0;
			this._defaultMode = FormViewMode.ReadOnly;
			this._dataKeyNames = new string[0];
			this._pageCount = 0;
			object[] array = savedState as object[];
			if (array != null)
			{
				base.LoadControlState(array[0]);
				if (array[1] != null)
				{
					this._pageIndex = (int)array[1];
				}
				if (array[2] != null)
				{
					this._defaultMode = (FormViewMode)array[2];
				}
				if (array[3] != null)
				{
					this.Mode = (FormViewMode)array[3];
				}
				if (array[4] != null)
				{
					this._dataKeyNames = (string[])array[4];
				}
				if (array[5] != null)
				{
					this.KeyTable.Clear();
					OrderedDictionaryStateHelper.LoadViewState(this.KeyTable, (ArrayList)array[5]);
				}
				if (array[6] != null)
				{
					this._pageCount = (int)array[6];
					return;
				}
			}
			else
			{
				base.LoadControlState(null);
			}
		}

		// Token: 0x06004592 RID: 17810 RVA: 0x0011DCE4 File Offset: 0x0011CCE4
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				object[] array = (object[])savedState;
				base.LoadViewState(array[0]);
				if (array[1] != null)
				{
					((IStateManager)this.PagerStyle).LoadViewState(array[1]);
				}
				if (array[2] != null)
				{
					((IStateManager)this.HeaderStyle).LoadViewState(array[2]);
				}
				if (array[3] != null)
				{
					((IStateManager)this.FooterStyle).LoadViewState(array[3]);
				}
				if (array[4] != null)
				{
					((IStateManager)this.RowStyle).LoadViewState(array[4]);
				}
				if (array[5] != null)
				{
					((IStateManager)this.EditRowStyle).LoadViewState(array[5]);
				}
				if (array[6] != null)
				{
					((IStateManager)this.InsertRowStyle).LoadViewState(array[6]);
				}
				if (array[7] != null)
				{
					OrderedDictionaryStateHelper.LoadViewState((OrderedDictionary)this.BoundFieldValues, (ArrayList)array[7]);
				}
				if (array[8] != null)
				{
					((IStateManager)this.PagerSettings).LoadViewState(array[8]);
				}
				if (array[9] != null)
				{
					((IStateManager)base.ControlStyle).LoadViewState(array[9]);
					return;
				}
			}
			else
			{
				base.LoadViewState(null);
			}
		}

		// Token: 0x06004593 RID: 17811 RVA: 0x0011DDC8 File Offset: 0x0011CDC8
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			bool flag = false;
			string text = string.Empty;
			FormViewCommandEventArgs e2 = e as FormViewCommandEventArgs;
			if (e2 != null)
			{
				IButtonControl buttonControl = e2.CommandSource as IButtonControl;
				if (buttonControl != null)
				{
					flag = buttonControl.CausesValidation;
					text = buttonControl.ValidationGroup;
				}
			}
			return this.HandleEvent(e, flag, text);
		}

		// Token: 0x06004594 RID: 17812 RVA: 0x0011DE10 File Offset: 0x0011CE10
		protected virtual void OnPageIndexChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[FormView.EventPageIndexChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06004595 RID: 17813 RVA: 0x0011DE40 File Offset: 0x0011CE40
		protected virtual void OnPageIndexChanging(FormViewPageEventArgs e)
		{
			bool isBoundUsingDataSourceID = base.IsBoundUsingDataSourceID;
			FormViewPageEventHandler formViewPageEventHandler = (FormViewPageEventHandler)base.Events[FormView.EventPageIndexChanging];
			if (formViewPageEventHandler != null)
			{
				formViewPageEventHandler(this, e);
				return;
			}
			if (!isBoundUsingDataSourceID && !e.Cancel)
			{
				throw new HttpException(SR.GetString("FormView_UnhandledEvent", new object[] { this.ID, "PageIndexChanging" }));
			}
		}

		// Token: 0x06004596 RID: 17814 RVA: 0x0011DEAA File Offset: 0x0011CEAA
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Page != null)
			{
				if (this.DataKeyNames.Length > 0)
				{
					this.Page.RegisterRequiresViewStateEncryption();
				}
				this.Page.RegisterRequiresControlState(this);
			}
		}

		// Token: 0x06004597 RID: 17815 RVA: 0x0011DEE0 File Offset: 0x0011CEE0
		protected virtual void OnItemCommand(FormViewCommandEventArgs e)
		{
			FormViewCommandEventHandler formViewCommandEventHandler = (FormViewCommandEventHandler)base.Events[FormView.EventItemCommand];
			if (formViewCommandEventHandler != null)
			{
				formViewCommandEventHandler(this, e);
			}
		}

		// Token: 0x06004598 RID: 17816 RVA: 0x0011DF10 File Offset: 0x0011CF10
		protected virtual void OnItemCreated(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[FormView.EventItemCreated];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06004599 RID: 17817 RVA: 0x0011DF40 File Offset: 0x0011CF40
		protected virtual void OnItemDeleted(FormViewDeletedEventArgs e)
		{
			FormViewDeletedEventHandler formViewDeletedEventHandler = (FormViewDeletedEventHandler)base.Events[FormView.EventItemDeleted];
			if (formViewDeletedEventHandler != null)
			{
				formViewDeletedEventHandler(this, e);
			}
		}

		// Token: 0x0600459A RID: 17818 RVA: 0x0011DF70 File Offset: 0x0011CF70
		protected virtual void OnItemDeleting(FormViewDeleteEventArgs e)
		{
			bool isBoundUsingDataSourceID = base.IsBoundUsingDataSourceID;
			FormViewDeleteEventHandler formViewDeleteEventHandler = (FormViewDeleteEventHandler)base.Events[FormView.EventItemDeleting];
			if (formViewDeleteEventHandler != null)
			{
				formViewDeleteEventHandler(this, e);
				return;
			}
			if (!isBoundUsingDataSourceID && !e.Cancel)
			{
				throw new HttpException(SR.GetString("FormView_UnhandledEvent", new object[] { this.ID, "ItemDeleting" }));
			}
		}

		// Token: 0x0600459B RID: 17819 RVA: 0x0011DFDC File Offset: 0x0011CFDC
		protected virtual void OnItemInserted(FormViewInsertedEventArgs e)
		{
			FormViewInsertedEventHandler formViewInsertedEventHandler = (FormViewInsertedEventHandler)base.Events[FormView.EventItemInserted];
			if (formViewInsertedEventHandler != null)
			{
				formViewInsertedEventHandler(this, e);
			}
		}

		// Token: 0x0600459C RID: 17820 RVA: 0x0011E00C File Offset: 0x0011D00C
		protected virtual void OnItemInserting(FormViewInsertEventArgs e)
		{
			bool isBoundUsingDataSourceID = base.IsBoundUsingDataSourceID;
			FormViewInsertEventHandler formViewInsertEventHandler = (FormViewInsertEventHandler)base.Events[FormView.EventItemInserting];
			if (formViewInsertEventHandler != null)
			{
				formViewInsertEventHandler(this, e);
				return;
			}
			if (!isBoundUsingDataSourceID && !e.Cancel)
			{
				throw new HttpException(SR.GetString("FormView_UnhandledEvent", new object[] { this.ID, "ItemInserting" }));
			}
		}

		// Token: 0x0600459D RID: 17821 RVA: 0x0011E078 File Offset: 0x0011D078
		protected virtual void OnItemUpdated(FormViewUpdatedEventArgs e)
		{
			FormViewUpdatedEventHandler formViewUpdatedEventHandler = (FormViewUpdatedEventHandler)base.Events[FormView.EventItemUpdated];
			if (formViewUpdatedEventHandler != null)
			{
				formViewUpdatedEventHandler(this, e);
			}
		}

		// Token: 0x0600459E RID: 17822 RVA: 0x0011E0A8 File Offset: 0x0011D0A8
		protected virtual void OnItemUpdating(FormViewUpdateEventArgs e)
		{
			bool isBoundUsingDataSourceID = base.IsBoundUsingDataSourceID;
			FormViewUpdateEventHandler formViewUpdateEventHandler = (FormViewUpdateEventHandler)base.Events[FormView.EventItemUpdating];
			if (formViewUpdateEventHandler != null)
			{
				formViewUpdateEventHandler(this, e);
				return;
			}
			if (!isBoundUsingDataSourceID && !e.Cancel)
			{
				throw new HttpException(SR.GetString("FormView_UnhandledEvent", new object[] { this.ID, "ItemUpdating" }));
			}
		}

		// Token: 0x0600459F RID: 17823 RVA: 0x0011E114 File Offset: 0x0011D114
		protected virtual void OnModeChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[FormView.EventModeChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060045A0 RID: 17824 RVA: 0x0011E144 File Offset: 0x0011D144
		protected virtual void OnModeChanging(FormViewModeEventArgs e)
		{
			bool isBoundUsingDataSourceID = base.IsBoundUsingDataSourceID;
			FormViewModeEventHandler formViewModeEventHandler = (FormViewModeEventHandler)base.Events[FormView.EventModeChanging];
			if (formViewModeEventHandler != null)
			{
				formViewModeEventHandler(this, e);
				return;
			}
			if (!isBoundUsingDataSourceID && !e.Cancel)
			{
				throw new HttpException(SR.GetString("FormView_UnhandledEvent", new object[] { this.ID, "ModeChanging" }));
			}
		}

		// Token: 0x060045A1 RID: 17825 RVA: 0x0011E1AE File Offset: 0x0011D1AE
		private void OnPagerPropertyChanged(object sender, EventArgs e)
		{
			if (base.Initialized)
			{
				base.RequiresDataBinding = true;
			}
		}

		// Token: 0x060045A2 RID: 17826 RVA: 0x0011E1BF File Offset: 0x0011D1BF
		private bool PageIsValidAfterModelException()
		{
			if (this._modelValidationGroup == null)
			{
				return true;
			}
			this.Page.Validate(this._modelValidationGroup);
			return this.Page.IsValid;
		}

		// Token: 0x060045A3 RID: 17827 RVA: 0x0011E1E7 File Offset: 0x0011D1E7
		protected internal override void PerformDataBinding(IEnumerable data)
		{
			base.PerformDataBinding(data);
			if (base.IsBoundUsingDataSourceID && this.Mode == FormViewMode.Edit && base.IsViewStateEnabled)
			{
				this.ExtractRowValues(this.BoundFieldValues, false);
			}
		}

		// Token: 0x060045A4 RID: 17828 RVA: 0x0011E218 File Offset: 0x0011D218
		protected internal virtual void PrepareControlHierarchy()
		{
			if (this.Controls.Count < 1)
			{
				return;
			}
			Table table = (Table)this.Controls[0];
			table.CopyBaseAttributes(this);
			if (base.ControlStyleCreated && !base.ControlStyle.IsEmpty)
			{
				table.ApplyStyle(base.ControlStyle);
			}
			else
			{
				table.GridLines = GridLines.None;
				table.CellSpacing = 0;
			}
			table.Caption = this.Caption;
			table.CaptionAlign = this.CaptionAlign;
			TableRowCollection rows = table.Rows;
			foreach (object obj in rows)
			{
				FormViewRow formViewRow = (FormViewRow)obj;
				Style style = new TableItemStyle();
				DataControlRowState rowState = formViewRow.RowState;
				switch (formViewRow.RowType)
				{
				case DataControlRowType.Header:
					style = this._headerStyle;
					break;
				case DataControlRowType.Footer:
					style = this._footerStyle;
					break;
				case DataControlRowType.DataRow:
					style.CopyFrom(this._rowStyle);
					if ((rowState & DataControlRowState.Edit) != DataControlRowState.Normal)
					{
						style.CopyFrom(this._editRowStyle);
					}
					if ((rowState & DataControlRowState.Insert) != DataControlRowState.Normal)
					{
						if (this._insertRowStyle != null)
						{
							style.CopyFrom(this._insertRowStyle);
						}
						else
						{
							style.CopyFrom(this._editRowStyle);
						}
					}
					break;
				case DataControlRowType.Pager:
					style = this._pagerStyle;
					break;
				case DataControlRowType.EmptyDataRow:
					style = this._emptyDataRowStyle;
					break;
				}
				if (style != null && formViewRow.Visible)
				{
					formViewRow.MergeStyle(style);
				}
			}
		}

		// Token: 0x060045A5 RID: 17829 RVA: 0x0011E3A4 File Offset: 0x0011D3A4
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			base.ValidateEvent(this.UniqueID, eventArgument);
			int num = eventArgument.IndexOf('$');
			if (num < 0)
			{
				return;
			}
			CommandEventArgs e = new CommandEventArgs(eventArgument.Substring(0, num), eventArgument.Substring(num + 1));
			FormViewCommandEventArgs e2 = new FormViewCommandEventArgs(this, e);
			this.HandleEvent(e2, false, string.Empty);
		}

		// Token: 0x060045A6 RID: 17830 RVA: 0x0011E3F9 File Offset: 0x0011D3F9
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			this.PrepareControlHierarchy();
			this.RenderContents(writer);
		}

		// Token: 0x060045A7 RID: 17831 RVA: 0x0011E41C File Offset: 0x0011D41C
		protected internal override object SaveControlState()
		{
			object obj = base.SaveControlState();
			if (obj != null || this._pageIndex != 0 || this._mode != this._defaultMode || this._defaultMode != FormViewMode.ReadOnly || (this._dataKeyNames != null && this._dataKeyNames.Length > 0) || (this._keyTable != null && this._keyTable.Count > 0) || this._pageCount != 0)
			{
				object[] array = new object[7];
				object obj2 = null;
				object obj3 = null;
				object obj4 = null;
				object obj5 = null;
				object obj6 = null;
				object obj7 = null;
				if (this._pageIndex != 0)
				{
					obj2 = this._pageIndex;
				}
				if (this._defaultMode != FormViewMode.ReadOnly)
				{
					obj4 = (int)this._defaultMode;
				}
				if (this._mode != this._defaultMode && this._modeSet)
				{
					obj3 = (int)this._mode;
				}
				if (this._dataKeyNames != null && this._dataKeyNames.Length > 0)
				{
					obj5 = this._dataKeyNames;
				}
				if (this._keyTable != null)
				{
					obj6 = OrderedDictionaryStateHelper.SaveViewState(this._keyTable);
				}
				if (this._pageCount != 0)
				{
					obj7 = this._pageCount;
				}
				array[0] = obj;
				array[1] = obj2;
				array[2] = obj4;
				array[3] = obj3;
				array[4] = obj5;
				array[5] = obj6;
				array[6] = obj7;
				return array;
			}
			return true;
		}

		// Token: 0x060045A8 RID: 17832 RVA: 0x0011E554 File Offset: 0x0011D554
		protected override object SaveViewState()
		{
			object obj = base.SaveViewState();
			object obj2 = ((this._pagerStyle != null) ? ((IStateManager)this._pagerStyle).SaveViewState() : null);
			object obj3 = ((this._headerStyle != null) ? ((IStateManager)this._headerStyle).SaveViewState() : null);
			object obj4 = ((this._footerStyle != null) ? ((IStateManager)this._footerStyle).SaveViewState() : null);
			object obj5 = ((this._rowStyle != null) ? ((IStateManager)this._rowStyle).SaveViewState() : null);
			object obj6 = ((this._editRowStyle != null) ? ((IStateManager)this._editRowStyle).SaveViewState() : null);
			object obj7 = ((this._insertRowStyle != null) ? ((IStateManager)this._insertRowStyle).SaveViewState() : null);
			object obj8 = ((this._boundFieldValues != null) ? OrderedDictionaryStateHelper.SaveViewState(this._boundFieldValues) : null);
			object obj9 = ((this._pagerSettings != null) ? ((IStateManager)this._pagerSettings).SaveViewState() : null);
			object obj10 = (base.ControlStyleCreated ? ((IStateManager)base.ControlStyle).SaveViewState() : null);
			return new object[] { obj, obj2, obj3, obj4, obj5, obj6, obj7, obj8, obj9, obj10 };
		}

		// Token: 0x060045A9 RID: 17833 RVA: 0x0011E681 File Offset: 0x0011D681
		private void SelectCallback(IEnumerable data)
		{
			throw new HttpException(SR.GetString("DataBoundControl_DataSourceDoesntSupportPaging"));
		}

		// Token: 0x060045AA RID: 17834 RVA: 0x0011E694 File Offset: 0x0011D694
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this._pagerStyle != null)
			{
				((IStateManager)this._pagerStyle).TrackViewState();
			}
			if (this._headerStyle != null)
			{
				((IStateManager)this._headerStyle).TrackViewState();
			}
			if (this._footerStyle != null)
			{
				((IStateManager)this._footerStyle).TrackViewState();
			}
			if (this._rowStyle != null)
			{
				((IStateManager)this._rowStyle).TrackViewState();
			}
			if (this._editRowStyle != null)
			{
				((IStateManager)this._editRowStyle).TrackViewState();
			}
			if (this._insertRowStyle != null)
			{
				((IStateManager)this._insertRowStyle).TrackViewState();
			}
			if (this._pagerSettings != null)
			{
				((IStateManager)this._pagerSettings).TrackViewState();
			}
			if (base.ControlStyleCreated)
			{
				((IStateManager)base.ControlStyle).TrackViewState();
			}
		}

		// Token: 0x060045AB RID: 17835 RVA: 0x0011E73F File Offset: 0x0011D73F
		public virtual void UpdateItem(bool causesValidation)
		{
			this.HandleUpdate(string.Empty, causesValidation);
		}

		// Token: 0x060045AC RID: 17836 RVA: 0x0011E750 File Offset: 0x0011D750
		PostBackOptions IPostBackContainer.GetPostBackOptions(IButtonControl buttonControl)
		{
			if (buttonControl == null)
			{
				throw new ArgumentNullException("buttonControl");
			}
			if (buttonControl.CausesValidation)
			{
				throw new InvalidOperationException(SR.GetString("CannotUseParentPostBackWhenValidating", new object[]
				{
					base.GetType().Name,
					this.ID
				}));
			}
			return new PostBackOptions(this, buttonControl.CommandName + "$" + buttonControl.CommandArgument)
			{
				RequiresJavaScriptProtocol = true
			};
		}

		// Token: 0x060045AD RID: 17837 RVA: 0x0011E7C7 File Offset: 0x0011D7C7
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		// Token: 0x17001111 RID: 4369
		// (get) Token: 0x060045AE RID: 17838 RVA: 0x0011E7D0 File Offset: 0x0011D7D0
		int IDataItemContainer.DataItemIndex
		{
			get
			{
				return this.DataItemIndex;
			}
		}

		// Token: 0x17001112 RID: 4370
		// (get) Token: 0x060045AF RID: 17839 RVA: 0x0011E7D8 File Offset: 0x0011D7D8
		int IDataItemContainer.DisplayIndex
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x040029DA RID: 10714
		private static readonly object EventPageIndexChanged = new object();

		// Token: 0x040029DB RID: 10715
		private static readonly object EventPageIndexChanging = new object();

		// Token: 0x040029DC RID: 10716
		private static readonly object EventItemCommand = new object();

		// Token: 0x040029DD RID: 10717
		private static readonly object EventItemCreated = new object();

		// Token: 0x040029DE RID: 10718
		private static readonly object EventItemDeleted = new object();

		// Token: 0x040029DF RID: 10719
		private static readonly object EventItemDeleting = new object();

		// Token: 0x040029E0 RID: 10720
		private static readonly object EventItemInserting = new object();

		// Token: 0x040029E1 RID: 10721
		private static readonly object EventItemInserted = new object();

		// Token: 0x040029E2 RID: 10722
		private static readonly object EventItemUpdating = new object();

		// Token: 0x040029E3 RID: 10723
		private static readonly object EventItemUpdated = new object();

		// Token: 0x040029E4 RID: 10724
		private static readonly object EventModeChanged = new object();

		// Token: 0x040029E5 RID: 10725
		private static readonly object EventModeChanging = new object();

		// Token: 0x040029E6 RID: 10726
		private ITemplate _itemTemplate;

		// Token: 0x040029E7 RID: 10727
		private ITemplate _editItemTemplate;

		// Token: 0x040029E8 RID: 10728
		private ITemplate _insertItemTemplate;

		// Token: 0x040029E9 RID: 10729
		private ITemplate _headerTemplate;

		// Token: 0x040029EA RID: 10730
		private ITemplate _footerTemplate;

		// Token: 0x040029EB RID: 10731
		private ITemplate _pagerTemplate;

		// Token: 0x040029EC RID: 10732
		private ITemplate _emptyDataTemplate;

		// Token: 0x040029ED RID: 10733
		private TableItemStyle _rowStyle;

		// Token: 0x040029EE RID: 10734
		private TableItemStyle _headerStyle;

		// Token: 0x040029EF RID: 10735
		private TableItemStyle _footerStyle;

		// Token: 0x040029F0 RID: 10736
		private TableItemStyle _editRowStyle;

		// Token: 0x040029F1 RID: 10737
		private TableItemStyle _insertRowStyle;

		// Token: 0x040029F2 RID: 10738
		private TableItemStyle _emptyDataRowStyle;

		// Token: 0x040029F3 RID: 10739
		private FormViewRow _bottomPagerRow;

		// Token: 0x040029F4 RID: 10740
		private FormViewRow _footerRow;

		// Token: 0x040029F5 RID: 10741
		private FormViewRow _headerRow;

		// Token: 0x040029F6 RID: 10742
		private FormViewRow _topPagerRow;

		// Token: 0x040029F7 RID: 10743
		private FormViewRow _row;

		// Token: 0x040029F8 RID: 10744
		private TableItemStyle _pagerStyle;

		// Token: 0x040029F9 RID: 10745
		private PagerSettings _pagerSettings;

		// Token: 0x040029FA RID: 10746
		private int _pageCount;

		// Token: 0x040029FB RID: 10747
		private object _dataItem;

		// Token: 0x040029FC RID: 10748
		private int _dataItemIndex;

		// Token: 0x040029FD RID: 10749
		private OrderedDictionary _boundFieldValues;

		// Token: 0x040029FE RID: 10750
		private DataKey _dataKey;

		// Token: 0x040029FF RID: 10751
		private OrderedDictionary _keyTable;

		// Token: 0x04002A00 RID: 10752
		private string[] _dataKeyNames;

		// Token: 0x04002A01 RID: 10753
		private int _pageIndex;

		// Token: 0x04002A02 RID: 10754
		private FormViewMode _defaultMode;

		// Token: 0x04002A03 RID: 10755
		private FormViewMode _mode;

		// Token: 0x04002A04 RID: 10756
		private bool _modeSet;

		// Token: 0x04002A05 RID: 10757
		private bool _useServerPaging;

		// Token: 0x04002A06 RID: 10758
		private string _modelValidationGroup;

		// Token: 0x04002A07 RID: 10759
		private IOrderedDictionary _deleteKeys;

		// Token: 0x04002A08 RID: 10760
		private IOrderedDictionary _deleteValues;

		// Token: 0x04002A09 RID: 10761
		private IOrderedDictionary _insertValues;

		// Token: 0x04002A0A RID: 10762
		private IOrderedDictionary _updateKeys;

		// Token: 0x04002A0B RID: 10763
		private IOrderedDictionary _updateOldValues;

		// Token: 0x04002A0C RID: 10764
		private IOrderedDictionary _updateNewValues;
	}
}
