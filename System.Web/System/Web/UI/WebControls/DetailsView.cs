using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Security.Cryptography;
using System.Web.UI.WebControls.Adapters;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Displays the values of a single record from a data source in a table, where each data row represents a field of the record. The <see cref="T:System.Web.UI.WebControls.DetailsView" /> control allows you to edit, delete, and insert records.</summary>
	// Token: 0x020003D5 RID: 981
	[Designer("System.Web.UI.Design.WebControls.DetailsViewDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ControlValueProperty("SelectedValue")]
	[DefaultEvent("PageIndexChanging")]
	[ToolboxData("<{0}:DetailsView runat=\"server\" Width=\"125px\" Height=\"50px\"></{0}:DetailsView>")]
	[SupportsEventValidation]
	[DataKeyProperty("DataKey")]
	public class DetailsView : CompositeDataBoundControl, IDataItemContainer, INamingContainer, ICallbackContainer, ICallbackEventHandler, IPostBackEventHandler, IPostBackContainer, IDataBoundItemControl, IDataBoundControl, IFieldControl
	{
		/// <summary>Gets or sets the name of the method on the page that is called when the control performs an update operation.</summary>
		/// <returns>The name of the method on the page that is called when the control performs an update operation.</returns>
		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x06002F39 RID: 12089 RVA: 0x0009A0A3 File Offset: 0x000982A3
		// (set) Token: 0x06002F3A RID: 12090 RVA: 0x0009A0AB File Offset: 0x000982AB
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Data")]
		[WebSysDescription("DataBoundControl_UpdateMethod")]
		public new virtual string UpdateMethod
		{
			get
			{
				return base.UpdateMethod;
			}
			set
			{
				base.UpdateMethod = value;
			}
		}

		/// <summary>Gets or sets the name of the method on the page that is called when the control performs a delete operation.</summary>
		/// <returns>The name of the method on the page that is called when the control performs a delete operation.</returns>
		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x06002F3B RID: 12091 RVA: 0x0009A0B4 File Offset: 0x000982B4
		// (set) Token: 0x06002F3C RID: 12092 RVA: 0x0009A0BC File Offset: 0x000982BC
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Data")]
		[WebSysDescription("DataBoundControl_DeleteMethod")]
		public new virtual string DeleteMethod
		{
			get
			{
				return base.DeleteMethod;
			}
			set
			{
				base.DeleteMethod = value;
			}
		}

		/// <summary>Gets or sets the name of the method on the page that is called when the control performs an insert operation.</summary>
		/// <returns>The name of the method on the page that is called when the control performs an insert operation.</returns>
		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x06002F3D RID: 12093 RVA: 0x0009A0C5 File Offset: 0x000982C5
		// (set) Token: 0x06002F3E RID: 12094 RVA: 0x0009A0CD File Offset: 0x000982CD
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Data")]
		[WebSysDescription("DataBoundControl_InsertMethod")]
		public new virtual string InsertMethod
		{
			get
			{
				return base.InsertMethod;
			}
			set
			{
				base.InsertMethod = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the paging feature is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> to enable the paging feature; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x06002F3F RID: 12095 RVA: 0x0009A0D8 File Offset: 0x000982D8
		// (set) Token: 0x06002F40 RID: 12096 RVA: 0x0009A104 File Offset: 0x00098304
		[WebCategory("Paging")]
		[DefaultValue(false)]
		[WebSysDescription("DetailsView_AllowPaging")]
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

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that allows you to set the appearance of the alternating data rows in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that represents the style of alternating data rows in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x06002F41 RID: 12097 RVA: 0x0009A141 File Offset: 0x00098341
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("DetailsView_AlternatingRowStyle")]
		public TableItemStyle AlternatingRowStyle
		{
			get
			{
				if (this._alternatingRowStyle == null)
				{
					this._alternatingRowStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._alternatingRowStyle).TrackViewState();
					}
				}
				return this._alternatingRowStyle;
			}
		}

		/// <summary>Gets or sets a value indicating whether the built-in control to delete the current record is displayed in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> to display the built-in control to delete the current record; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x06002F42 RID: 12098 RVA: 0x0009A170 File Offset: 0x00098370
		// (set) Token: 0x06002F43 RID: 12099 RVA: 0x0009A19C File Offset: 0x0009839C
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("DetailsView_AutoGenerateDeleteButton")]
		public virtual bool AutoGenerateDeleteButton
		{
			get
			{
				object obj = this.ViewState["AutoGenerateDeleteButton"];
				return obj != null && (bool)obj;
			}
			set
			{
				bool autoGenerateDeleteButton = this.AutoGenerateDeleteButton;
				if (value != autoGenerateDeleteButton)
				{
					this.ViewState["AutoGenerateDeleteButton"] = value;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether the built-in controls to edit the current record are displayed in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> to display the built-in controls to edit the current record; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x06002F44 RID: 12100 RVA: 0x0009A1DC File Offset: 0x000983DC
		// (set) Token: 0x06002F45 RID: 12101 RVA: 0x0009A208 File Offset: 0x00098408
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("DetailsView_AutoGenerateEditButton")]
		public virtual bool AutoGenerateEditButton
		{
			get
			{
				object obj = this.ViewState["AutoGenerateEditButton"];
				return obj != null && (bool)obj;
			}
			set
			{
				bool autoGenerateEditButton = this.AutoGenerateEditButton;
				if (value != autoGenerateEditButton)
				{
					this.ViewState["AutoGenerateEditButton"] = value;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether the built-in controls to insert a new record are displayed in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> to display the built-in controls to insert a new record; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x06002F46 RID: 12102 RVA: 0x0009A248 File Offset: 0x00098448
		// (set) Token: 0x06002F47 RID: 12103 RVA: 0x0009A274 File Offset: 0x00098474
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("DetailsView_AutoGenerateInsertButton")]
		public virtual bool AutoGenerateInsertButton
		{
			get
			{
				object obj = this.ViewState["AutoGenerateInsertButton"];
				return obj != null && (bool)obj;
			}
			set
			{
				bool autoGenerateInsertButton = this.AutoGenerateInsertButton;
				if (value != autoGenerateInsertButton)
				{
					this.ViewState["AutoGenerateInsertButton"] = value;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether row fields for each field in the data source are automatically generated and displayed in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> to display automatically generated bound row fields for each field in the data source; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x06002F48 RID: 12104 RVA: 0x0009A2B4 File Offset: 0x000984B4
		// (set) Token: 0x06002F49 RID: 12105 RVA: 0x0009A2E0 File Offset: 0x000984E0
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[WebSysDescription("DetailsView_AutoGenerateRows")]
		public virtual bool AutoGenerateRows
		{
			get
			{
				object obj = this.ViewState["AutoGenerateRows"];
				return obj == null || (bool)obj;
			}
			set
			{
				bool autoGenerateRows = this.AutoGenerateRows;
				if (value != autoGenerateRows)
				{
					this.ViewState["AutoGenerateRows"] = value;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		/// <summary>Gets or sets the URL to an image to display in the background of a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>The URL to an image to display in the background of the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x06002F4A RID: 12106 RVA: 0x000960AD File Offset: 0x000942AD
		// (set) Token: 0x06002F4B RID: 12107 RVA: 0x000960CD File Offset: 0x000942CD
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		[WebSysDescription("WebControl_BackImageUrl")]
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

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> object that represents the bottom pager row in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> that represents the bottom pager row in the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x06002F4C RID: 12108 RVA: 0x0009A31D File Offset: 0x0009851D
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual DetailsViewRow BottomPagerRow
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

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x06002F4D RID: 12109 RVA: 0x0009A334 File Offset: 0x00098534
		private IOrderedDictionary BoundFieldValues
		{
			get
			{
				if (this._boundFieldValues == null)
				{
					int num = this.Fields.Count;
					if (this.AutoGenerateRows)
					{
						num += 10;
					}
					this._boundFieldValues = new OrderedDictionary(num);
				}
				return this._boundFieldValues;
			}
		}

		/// <summary>Gets or sets the text to render in an HTML caption element in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control. This property is provided to make the control more accessible to users of assistive technology devices.</summary>
		/// <returns>A string that represents the text to render in an HTML caption element in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control. The default value is an empty string ("").</returns>
		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x06002F4E RID: 12110 RVA: 0x0009A374 File Offset: 0x00098574
		// (set) Token: 0x06002F4F RID: 12111 RVA: 0x000852C9 File Offset: 0x000834C9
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

		/// <summary>Gets or sets the horizontal or vertical position of the HTML caption element in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control. This property is provided to make the control more accessible to users of assistive technology devices.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.TableCaptionAlign" /> values. The default is <see langword="TableCaptionAlign.NotSet" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified value is not one of the <see cref="T:System.Web.UI.WebControls.TableCaptionAlign" /> enumeration values.</exception>
		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x06002F50 RID: 12112 RVA: 0x0009A3A4 File Offset: 0x000985A4
		// (set) Token: 0x06002F51 RID: 12113 RVA: 0x00085305 File Offset: 0x00083505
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

		/// <summary>Gets or sets the amount of space between the contents of a cell and the cell's border.</summary>
		/// <returns>The amount of space, in pixels, between the contents of a cell and the cell's border. The default value is -1, which indicates that this property is not set.</returns>
		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x06002F52 RID: 12114 RVA: 0x00085330 File Offset: 0x00083530
		// (set) Token: 0x06002F53 RID: 12115 RVA: 0x0008534C File Offset: 0x0008354C
		[WebCategory("Layout")]
		[DefaultValue(-1)]
		[WebSysDescription("DetailsView_CellPadding")]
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

		/// <summary>Gets or sets the amount of space between cells.</summary>
		/// <returns>The amount of space, in pixels, between cells. The default value is 0.</returns>
		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x06002F54 RID: 12116 RVA: 0x0008535F File Offset: 0x0008355F
		// (set) Token: 0x06002F55 RID: 12117 RVA: 0x0008537B File Offset: 0x0008357B
		[WebCategory("Layout")]
		[DefaultValue(0)]
		[WebSysDescription("DetailsView_CellSpacing")]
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

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that allows you to set the appearance of a command row in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that represents the style of a command row in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x06002F56 RID: 12118 RVA: 0x0009A3CD File Offset: 0x000985CD
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("DetailsView_CommandRowStyle")]
		public TableItemStyle CommandRowStyle
		{
			get
			{
				if (this._commandRowStyle == null)
				{
					this._commandRowStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._commandRowStyle).TrackViewState();
					}
				}
				return this._commandRowStyle;
			}
		}

		/// <summary>Gets the current data-entry mode of the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.DetailsViewMode" /> values.</returns>
		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x06002F57 RID: 12119 RVA: 0x0009A3FB File Offset: 0x000985FB
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public DetailsViewMode CurrentMode
		{
			get
			{
				return this.Mode;
			}
		}

		/// <summary>Gets the data item bound to the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>An <see cref="T:System.Object" /> that represents the data item bound to the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06002F58 RID: 12120 RVA: 0x0009A403 File Offset: 0x00098603
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual object DataItem
		{
			get
			{
				if (this.CurrentMode == DetailsViewMode.Insert)
				{
					return null;
				}
				return this._dataItem;
			}
		}

		/// <summary>Gets the number of items in the underlying data source.</summary>
		/// <returns>The number of items in the underlying data source.</returns>
		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x06002F59 RID: 12121 RVA: 0x0009A416 File Offset: 0x00098616
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int DataItemCount
		{
			get
			{
				return this.PageCount;
			}
		}

		/// <summary>Gets the index of the item being displayed in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control from the underlying data source.</summary>
		/// <returns>The zero-based index of the data item being displayed in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control from the underlying data source.</returns>
		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06002F5A RID: 12122 RVA: 0x0009A41E File Offset: 0x0009861E
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual int DataItemIndex
		{
			get
			{
				if (this.CurrentMode == DetailsViewMode.Insert)
				{
					return -1;
				}
				return this._dataItemIndex;
			}
		}

		/// <summary>Gets or sets an array that contains the names of the key fields for the data source.</summary>
		/// <returns>An array that contains the names of the key fields of the data source.</returns>
		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06002F5B RID: 12123 RVA: 0x0009A434 File Offset: 0x00098634
		// (set) Token: 0x06002F5C RID: 12124 RVA: 0x0009A464 File Offset: 0x00098664
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.DataFieldEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[TypeConverter(typeof(StringArrayConverter))]
		[WebCategory("Data")]
		[WebSysDescription("DataControls_DataKeyNames")]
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

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x06002F5D RID: 12125 RVA: 0x0009A4B4 File Offset: 0x000986B4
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

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.DataKey" /> object that represents the primary key of the displayed record.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DataKey" /> that represents the primary key of the displayed record.</returns>
		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x06002F5E RID: 12126 RVA: 0x0009A4D8 File Offset: 0x000986D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("DetailsView_DataKey")]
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

		/// <summary>Get or sets the default data-entry mode of the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.DetailsViewMode" /> values. The default is <see langword="DetailsViewMode.ReadOnly" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified value is not one of the <see cref="T:System.Web.UI.WebControls.DetailsViewMode" /> enumeration values.</exception>
		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x06002F5F RID: 12127 RVA: 0x0009A4F9 File Offset: 0x000986F9
		// (set) Token: 0x06002F60 RID: 12128 RVA: 0x0009A501 File Offset: 0x00098701
		[WebCategory("Behavior")]
		[DefaultValue(DetailsViewMode.ReadOnly)]
		[WebSysDescription("View_DefaultMode")]
		public virtual DetailsViewMode DefaultMode
		{
			get
			{
				return this._defaultMode;
			}
			set
			{
				if (value < DetailsViewMode.ReadOnly || value > DetailsViewMode.Insert)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._defaultMode = value;
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that allows you to set the appearance of the data rows when a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control is in edit mode.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that represents the style of the data rows when a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control is in edit mode.</returns>
		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x06002F61 RID: 12129 RVA: 0x0009A51D File Offset: 0x0009871D
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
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

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that allows you to set the appearance of the empty data row displayed when the data source bound to a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control does not contain any records.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that allows you to set the appearance of the empty data row.</returns>
		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06002F62 RID: 12130 RVA: 0x0009A54B File Offset: 0x0009874B
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("View_EmptyDataRowStyle")]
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

		/// <summary>Gets or sets the user-defined content for the empty data row rendered when a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control is bound to a data source that does not contain any records.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" /> that contains the custom content for the empty data row. The default value is <see langword="null" />, which indicates that this property is not set.</returns>
		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06002F63 RID: 12131 RVA: 0x0009A579 File Offset: 0x00098779
		// (set) Token: 0x06002F64 RID: 12132 RVA: 0x0009A581 File Offset: 0x00098781
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DetailsView))]
		[WebSysDescription("View_EmptyDataTemplate")]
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

		/// <summary>Gets or sets the text to display in the empty data row rendered when a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control is bound to a data source that does not contain any records.</summary>
		/// <returns>The text to display in the empty data row. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x06002F65 RID: 12133 RVA: 0x0009A58C File Offset: 0x0009878C
		// (set) Token: 0x06002F66 RID: 12134 RVA: 0x0009A5B9 File Offset: 0x000987B9
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("View_EmptyDataText")]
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

		/// <summary>Gets or sets a value that indicates whether data-model validation is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if data model validation is enabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x06002F67 RID: 12135 RVA: 0x0009A5CC File Offset: 0x000987CC
		// (set) Token: 0x06002F68 RID: 12136 RVA: 0x0009A5F5 File Offset: 0x000987F5
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[WebSysDescription("DataBoundControl_EnableModelValidation")]
		public virtual bool EnableModelValidation
		{
			get
			{
				object obj = this.ViewState["EnableModelValidation"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["EnableModelValidation"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether client-side callback functions are used for paging operations in the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> to use client-side callback functions for paging operations; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x06002F69 RID: 12137 RVA: 0x0009A610 File Offset: 0x00098810
		// (set) Token: 0x06002F6A RID: 12138 RVA: 0x0009A639 File Offset: 0x00098839
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("DetailsView_EnablePagingCallbacks")]
		public virtual bool EnablePagingCallbacks
		{
			get
			{
				object obj = this.ViewState["EnablePagingCallbacks"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["EnablePagingCallbacks"] = value;
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that allows you to set the appearance of the header column in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that represents the style of the header column in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06002F6B RID: 12139 RVA: 0x0009A651 File Offset: 0x00098851
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("DetailsView_FieldHeaderStyle")]
		public TableItemStyle FieldHeaderStyle
		{
			get
			{
				if (this._fieldHeaderStyle == null)
				{
					this._fieldHeaderStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._fieldHeaderStyle).TrackViewState();
					}
				}
				return this._fieldHeaderStyle;
			}
		}

		/// <summary>Gets a collection of <see cref="T:System.Web.UI.WebControls.DataControlField" /> objects that represent the explicitly declared row fields in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control. </summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DataControlFieldCollection" /> that contains all explicitly declared row fields in the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control. </returns>
		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x06002F6C RID: 12140 RVA: 0x0009A680 File Offset: 0x00098880
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.DataControlFieldTypeEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Default")]
		[WebSysDescription("DetailsView_Fields")]
		public virtual DataControlFieldCollection Fields
		{
			get
			{
				if (this._fieldCollection == null)
				{
					this._fieldCollection = new DataControlFieldCollection();
					this._fieldCollection.FieldsChanged += this.OnFieldsChanged;
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._fieldCollection).TrackViewState();
					}
				}
				return this._fieldCollection;
			}
		}

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x06002F6D RID: 12141 RVA: 0x0009A6D0 File Offset: 0x000988D0
		// (set) Token: 0x06002F6E RID: 12142 RVA: 0x0009A6F9 File Offset: 0x000988F9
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

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> object that represents the footer row in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> that represents the footer row in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06002F6F RID: 12143 RVA: 0x0009A711 File Offset: 0x00098911
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual DetailsViewRow FooterRow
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

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that allows you to set the appearance of the footer row in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that represents the style of the footer row in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06002F70 RID: 12144 RVA: 0x0009A727 File Offset: 0x00098927
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("DetailsView_FooterStyle")]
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

		/// <summary>Gets or sets the user-defined content for the footer row in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" /> that contains the custom content for the footer row. The default value is <see langword="null" />, which indicates that this property is not set.</returns>
		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06002F71 RID: 12145 RVA: 0x0009A755 File Offset: 0x00098955
		// (set) Token: 0x06002F72 RID: 12146 RVA: 0x0009A75D File Offset: 0x0009895D
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DetailsView))]
		[WebSysDescription("DetailsView_FooterTemplate")]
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

		/// <summary>Gets or sets the text to display in the footer row of a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>The text to display in the footer row. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06002F73 RID: 12147 RVA: 0x0009A768 File Offset: 0x00098968
		// (set) Token: 0x06002F74 RID: 12148 RVA: 0x0009A795 File Offset: 0x00098995
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("View_FooterText")]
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

		/// <summary>Gets or sets the gridline style for a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.GridLines" /> values. The default is <see langword="GridLines.Both" />.</returns>
		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06002F75 RID: 12149 RVA: 0x00085522 File Offset: 0x00083722
		// (set) Token: 0x06002F76 RID: 12150 RVA: 0x0008553E File Offset: 0x0008373E
		[WebCategory("Appearance")]
		[DefaultValue(GridLines.Both)]
		[WebSysDescription("DataControls_GridLines")]
		public virtual GridLines GridLines
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return GridLines.Both;
				}
				return ((TableStyle)base.ControlStyle).GridLines;
			}
			set
			{
				((TableStyle)base.ControlStyle).GridLines = value;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> object that represents the header row in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> that represents the header row in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06002F77 RID: 12151 RVA: 0x0009A7A8 File Offset: 0x000989A8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual DetailsViewRow HeaderRow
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

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that allows you to set the appearance of the header row in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that represents the style of the header row in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06002F78 RID: 12152 RVA: 0x0009A7BE File Offset: 0x000989BE
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("WebControl_HeaderStyle")]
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

		/// <summary>Gets or sets the user-defined content for the header row in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" /> that contains the custom content for the header row. The default value is <see langword="null" />, which indicates that this property is not set.</returns>
		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06002F79 RID: 12153 RVA: 0x0009A7EC File Offset: 0x000989EC
		// (set) Token: 0x06002F7A RID: 12154 RVA: 0x0009A7F4 File Offset: 0x000989F4
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DetailsView))]
		[WebSysDescription("WebControl_HeaderTemplate")]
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

		/// <summary>Gets or sets the text to display in the header row of a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>The text to display in the header row. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06002F7B RID: 12155 RVA: 0x0009A800 File Offset: 0x00098A00
		// (set) Token: 0x06002F7C RID: 12156 RVA: 0x0009A82D File Offset: 0x00098A2D
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("View_HeaderText")]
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

		/// <summary>Gets or sets the horizontal alignment of a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control on the page.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.HorizontalAlign" /> values. The default is <see langword="HorizontalAlign.NotSet" />.</returns>
		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x06002F7D RID: 12157 RVA: 0x00085551 File Offset: 0x00083751
		// (set) Token: 0x06002F7E RID: 12158 RVA: 0x0008556D File Offset: 0x0008376D
		[Category("Layout")]
		[DefaultValue(HorizontalAlign.NotSet)]
		[WebSysDescription("WebControl_HorizontalAlign")]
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

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that allows you to set the appearance of the data rows in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control when the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control is in insert mode.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that represents the style of the data rows in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control when the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control is in insert mode.</returns>
		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x06002F7F RID: 12159 RVA: 0x0009A840 File Offset: 0x00098A40
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("View_InsertRowStyle")]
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

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x06002F80 RID: 12160 RVA: 0x0009A86E File Offset: 0x00098A6E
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

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x06002F81 RID: 12161 RVA: 0x0009A891 File Offset: 0x00098A91
		// (set) Token: 0x06002F82 RID: 12162 RVA: 0x0009A8BC File Offset: 0x00098ABC
		private DetailsViewMode Mode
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
				if (value < DetailsViewMode.ReadOnly || value > DetailsViewMode.Insert)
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

		/// <summary>Gets the number of records in the data source.</summary>
		/// <returns>The number of records in the data source.</returns>
		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x06002F83 RID: 12163 RVA: 0x0009A8F7 File Offset: 0x00098AF7
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual int PageCount
		{
			get
			{
				return this._pageCount;
			}
		}

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x06002F84 RID: 12164 RVA: 0x0009A8FF File Offset: 0x00098AFF
		// (set) Token: 0x06002F85 RID: 12165 RVA: 0x0009A908 File Offset: 0x00098B08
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

		/// <summary>Gets or sets the index of the displayed record.</summary>
		/// <returns>The zero-based index of the data item being displayed in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control from the underlying data source.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is less than <see langword="-1" />.</exception>
		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x06002F86 RID: 12166 RVA: 0x0009A936 File Offset: 0x00098B36
		// (set) Token: 0x06002F87 RID: 12167 RVA: 0x0009A951 File Offset: 0x00098B51
		[Bindable(true)]
		[DefaultValue(0)]
		[WebCategory("Data")]
		[WebSysDescription("DetailsView_PageIndex")]
		public virtual int PageIndex
		{
			get
			{
				if (this.Mode == DetailsViewMode.Insert && !base.DesignMode)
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

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.PagerSettings" /> object that allows you to set the properties of the pager buttons in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.PagerSettings" /> that allows you to set the properties of the pager buttons in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x06002F88 RID: 12168 RVA: 0x0009A970 File Offset: 0x00098B70
		[WebCategory("Paging")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("DetailsView_PagerSettings")]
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

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that allows you to set the appearance of the pager row in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that represents the style of the pager row in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x06002F89 RID: 12169 RVA: 0x0009A9C0 File Offset: 0x00098BC0
		[WebCategory("Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("WebControl_PagerStyle")]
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

		/// <summary>Gets or sets the custom content for the pager row in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" /> that contains the custom content for the pager row. The default value is null, which indicates that this property is not set.</returns>
		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x06002F8A RID: 12170 RVA: 0x0009A9EE File Offset: 0x00098BEE
		// (set) Token: 0x06002F8B RID: 12171 RVA: 0x0009A9F6 File Offset: 0x00098BF6
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DetailsView))]
		[WebSysDescription("View_PagerTemplate")]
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

		/// <summary>Gets a collection of <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> objects that represent the data rows in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control. </summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DetailsViewRowCollection" /> that contains all the data rows in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x06002F8C RID: 12172 RVA: 0x0009AA00 File Offset: 0x00098C00
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("DetailsView_Rows")]
		public virtual DetailsViewRowCollection Rows
		{
			get
			{
				if (this._rowsCollection == null)
				{
					if (this._rowsArray == null)
					{
						this.EnsureChildControls();
					}
					if (this._rowsArray == null)
					{
						this._rowsArray = new ArrayList();
					}
					this._rowsCollection = new DetailsViewRowCollection(this._rowsArray);
				}
				return this._rowsCollection;
			}
		}

		/// <summary>Gets or sets an object that implements the <see cref="T:System.Web.UI.IAutoFieldGenerator" /> interface in order to automatically populate rows in the view.</summary>
		/// <returns>An object that implement the <see cref="T:System.Web.UI.IAutoFieldGenerator" /> interface.</returns>
		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x06002F8D RID: 12173 RVA: 0x0009AA4D File Offset: 0x00098C4D
		// (set) Token: 0x06002F8E RID: 12174 RVA: 0x0009AA55 File Offset: 0x00098C55
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IAutoFieldGenerator RowsGenerator
		{
			get
			{
				return this._rowsGenerator;
			}
			set
			{
				this._rowsGenerator = value;
			}
		}

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x06002F8F RID: 12175 RVA: 0x0009AA5E File Offset: 0x00098C5E
		private IAutoFieldGenerator RowsGeneratorInternal
		{
			get
			{
				return this.RowsGenerator ?? this._defaultRowsGenerator;
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that allows you to set the appearance of the data rows in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that represents the style of the data rows in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x06002F90 RID: 12176 RVA: 0x0009AA70 File Offset: 0x00098C70
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("View_RowStyle")]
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

		/// <summary>Gets the data key value of the current record in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>The data key value of the current record in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x06002F91 RID: 12177 RVA: 0x0009AA9E File Offset: 0x00098C9E
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public object SelectedValue
		{
			get
			{
				return this.DataKey.Value;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.HtmlTextWriterTag" /> value for the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control. </summary>
		/// <returns>If <see cref="P:System.Web.UI.WebControls.DetailsView.EnablePagingCallbacks" /> is <see langword="true" />, this property returns <see cref="F:System.Web.UI.HtmlTextWriterTag.Div" />. Otherwise, it returns <see cref="F:System.Web.UI.HtmlTextWriterTag.Table" />. </returns>
		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x06002F92 RID: 12178 RVA: 0x0009AAAB File Offset: 0x00098CAB
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				if (!this.EnablePagingCallbacks)
				{
					return HtmlTextWriterTag.Table;
				}
				return HtmlTextWriterTag.Div;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> object that represents the top pager row in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> that represents the top pager row in the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x06002F93 RID: 12179 RVA: 0x0009AABA File Offset: 0x00098CBA
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual DetailsViewRow TopPagerRow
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

		/// <summary>Occurs when a button within a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control is clicked.</summary>
		// Token: 0x1400007E RID: 126
		// (add) Token: 0x06002F94 RID: 12180 RVA: 0x0009AAD0 File Offset: 0x00098CD0
		// (remove) Token: 0x06002F95 RID: 12181 RVA: 0x0009AAE3 File Offset: 0x00098CE3
		[WebCategory("Action")]
		[WebSysDescription("DetailsView_OnItemCommand")]
		public event DetailsViewCommandEventHandler ItemCommand
		{
			add
			{
				base.Events.AddHandler(DetailsView.EventItemCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(DetailsView.EventItemCommand, value);
			}
		}

		/// <summary>Occurs when a record is created in a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		// Token: 0x1400007F RID: 127
		// (add) Token: 0x06002F96 RID: 12182 RVA: 0x0009AAF6 File Offset: 0x00098CF6
		// (remove) Token: 0x06002F97 RID: 12183 RVA: 0x0009AB09 File Offset: 0x00098D09
		[WebCategory("Behavior")]
		[WebSysDescription("DetailsView_OnItemCreated")]
		public event EventHandler ItemCreated
		{
			add
			{
				base.Events.AddHandler(DetailsView.EventItemCreated, value);
			}
			remove
			{
				base.Events.RemoveHandler(DetailsView.EventItemCreated, value);
			}
		}

		/// <summary>Occurs when a Delete button within a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control is clicked, but after the delete operation.</summary>
		// Token: 0x14000080 RID: 128
		// (add) Token: 0x06002F98 RID: 12184 RVA: 0x0009AB1C File Offset: 0x00098D1C
		// (remove) Token: 0x06002F99 RID: 12185 RVA: 0x0009AB2F File Offset: 0x00098D2F
		[WebCategory("Action")]
		[WebSysDescription("DataControls_OnItemDeleted")]
		public event DetailsViewDeletedEventHandler ItemDeleted
		{
			add
			{
				base.Events.AddHandler(DetailsView.EventItemDeleted, value);
			}
			remove
			{
				base.Events.RemoveHandler(DetailsView.EventItemDeleted, value);
			}
		}

		/// <summary>Occurs when a Delete button within a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control is clicked, but before the delete operation.</summary>
		// Token: 0x14000081 RID: 129
		// (add) Token: 0x06002F9A RID: 12186 RVA: 0x0009AB42 File Offset: 0x00098D42
		// (remove) Token: 0x06002F9B RID: 12187 RVA: 0x0009AB55 File Offset: 0x00098D55
		[WebCategory("Action")]
		[WebSysDescription("DataControls_OnItemDeleting")]
		public event DetailsViewDeleteEventHandler ItemDeleting
		{
			add
			{
				base.Events.AddHandler(DetailsView.EventItemDeleting, value);
			}
			remove
			{
				base.Events.RemoveHandler(DetailsView.EventItemDeleting, value);
			}
		}

		/// <summary>Occurs when an Insert button within a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control is clicked, but after the insert operation.</summary>
		// Token: 0x14000082 RID: 130
		// (add) Token: 0x06002F9C RID: 12188 RVA: 0x0009AB68 File Offset: 0x00098D68
		// (remove) Token: 0x06002F9D RID: 12189 RVA: 0x0009AB7B File Offset: 0x00098D7B
		[WebCategory("Action")]
		[WebSysDescription("DataControls_OnItemInserted")]
		public event DetailsViewInsertedEventHandler ItemInserted
		{
			add
			{
				base.Events.AddHandler(DetailsView.EventItemInserted, value);
			}
			remove
			{
				base.Events.RemoveHandler(DetailsView.EventItemInserted, value);
			}
		}

		/// <summary>Occurs when an Insert button within a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control is clicked, but before the insert operation.</summary>
		// Token: 0x14000083 RID: 131
		// (add) Token: 0x06002F9E RID: 12190 RVA: 0x0009AB8E File Offset: 0x00098D8E
		// (remove) Token: 0x06002F9F RID: 12191 RVA: 0x0009ABA1 File Offset: 0x00098DA1
		[WebCategory("Action")]
		[WebSysDescription("DataControls_OnItemInserting")]
		public event DetailsViewInsertEventHandler ItemInserting
		{
			add
			{
				base.Events.AddHandler(DetailsView.EventItemInserting, value);
			}
			remove
			{
				base.Events.RemoveHandler(DetailsView.EventItemInserting, value);
			}
		}

		/// <summary>Occurs when an Update button within a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control is clicked, but after the update operation.</summary>
		// Token: 0x14000084 RID: 132
		// (add) Token: 0x06002FA0 RID: 12192 RVA: 0x0009ABB4 File Offset: 0x00098DB4
		// (remove) Token: 0x06002FA1 RID: 12193 RVA: 0x0009ABC7 File Offset: 0x00098DC7
		[WebCategory("Action")]
		[WebSysDescription("DataControls_OnItemUpdated")]
		public event DetailsViewUpdatedEventHandler ItemUpdated
		{
			add
			{
				base.Events.AddHandler(DetailsView.EventItemUpdated, value);
			}
			remove
			{
				base.Events.RemoveHandler(DetailsView.EventItemUpdated, value);
			}
		}

		/// <summary>Occurs when an Update button within a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control is clicked, but before the update operation.</summary>
		// Token: 0x14000085 RID: 133
		// (add) Token: 0x06002FA2 RID: 12194 RVA: 0x0009ABDA File Offset: 0x00098DDA
		// (remove) Token: 0x06002FA3 RID: 12195 RVA: 0x0009ABED File Offset: 0x00098DED
		[WebCategory("Action")]
		[WebSysDescription("DataControls_OnItemUpdating")]
		public event DetailsViewUpdateEventHandler ItemUpdating
		{
			add
			{
				base.Events.AddHandler(DetailsView.EventItemUpdating, value);
			}
			remove
			{
				base.Events.RemoveHandler(DetailsView.EventItemUpdating, value);
			}
		}

		/// <summary>Occurs when a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control attempts to change between edit, insert, and read-only mode, but after the <see cref="P:System.Web.UI.WebControls.DetailsView.CurrentMode" /> property is updated.</summary>
		// Token: 0x14000086 RID: 134
		// (add) Token: 0x06002FA4 RID: 12196 RVA: 0x0009AC00 File Offset: 0x00098E00
		// (remove) Token: 0x06002FA5 RID: 12197 RVA: 0x0009AC13 File Offset: 0x00098E13
		[WebCategory("Action")]
		[WebSysDescription("DetailsView_OnModeChanged")]
		public event EventHandler ModeChanged
		{
			add
			{
				base.Events.AddHandler(DetailsView.EventModeChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(DetailsView.EventModeChanged, value);
			}
		}

		/// <summary>Occurs when a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control attempts to change between edit, insert, and read-only mode, but before the <see cref="P:System.Web.UI.WebControls.DetailsView.CurrentMode" /> property is updated.</summary>
		// Token: 0x14000087 RID: 135
		// (add) Token: 0x06002FA6 RID: 12198 RVA: 0x0009AC26 File Offset: 0x00098E26
		// (remove) Token: 0x06002FA7 RID: 12199 RVA: 0x0009AC39 File Offset: 0x00098E39
		[WebCategory("Action")]
		[WebSysDescription("DetailsView_OnModeChanging")]
		public event DetailsViewModeEventHandler ModeChanging
		{
			add
			{
				base.Events.AddHandler(DetailsView.EventModeChanging, value);
			}
			remove
			{
				base.Events.RemoveHandler(DetailsView.EventModeChanging, value);
			}
		}

		/// <summary>Occurs when the value of the <see cref="P:System.Web.UI.WebControls.DetailsView.PageIndex" /> property changes after a paging operation.</summary>
		// Token: 0x14000088 RID: 136
		// (add) Token: 0x06002FA8 RID: 12200 RVA: 0x0009AC4C File Offset: 0x00098E4C
		// (remove) Token: 0x06002FA9 RID: 12201 RVA: 0x0009AC5F File Offset: 0x00098E5F
		[WebCategory("Action")]
		[WebSysDescription("DetailsView_OnPageIndexChanged")]
		public event EventHandler PageIndexChanged
		{
			add
			{
				base.Events.AddHandler(DetailsView.EventPageIndexChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(DetailsView.EventPageIndexChanged, value);
			}
		}

		/// <summary>Occurs when the value of the <see cref="P:System.Web.UI.WebControls.DetailsView.PageIndex" /> property changes before a paging operation.</summary>
		// Token: 0x14000089 RID: 137
		// (add) Token: 0x06002FAA RID: 12202 RVA: 0x0009AC72 File Offset: 0x00098E72
		// (remove) Token: 0x06002FAB RID: 12203 RVA: 0x0009AC85 File Offset: 0x00098E85
		[WebCategory("Action")]
		[WebSysDescription("DetailsView_OnPageIndexChanging")]
		public event DetailsViewPageEventHandler PageIndexChanging
		{
			add
			{
				base.Events.AddHandler(DetailsView.EventPageIndexChanging, value);
			}
			remove
			{
				base.Events.RemoveHandler(DetailsView.EventPageIndexChanging, value);
			}
		}

		// Token: 0x06002FAC RID: 12204 RVA: 0x0009AC98 File Offset: 0x00098E98
		private string BuildCallbackArgument(int pageIndex)
		{
			return "\"" + Convert.ToString(pageIndex, CultureInfo.InvariantCulture) + "|\"";
		}

		/// <summary>Switches the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control to the specified mode. </summary>
		/// <param name="newMode">One of the <see cref="T:System.Web.UI.WebControls.DetailsViewMode" /> values.</param>
		// Token: 0x06002FAD RID: 12205 RVA: 0x0009ACB4 File Offset: 0x00098EB4
		public void ChangeMode(DetailsViewMode newMode)
		{
			this.Mode = newMode;
		}

		/// <summary>Creates an <see cref="T:System.Web.UI.WebControls.AutoGeneratedField" /> object that represents an automatically generated row field using the specified field properties.</summary>
		/// <param name="fieldProperties">An <see cref="T:System.Web.UI.WebControls.AutoGeneratedFieldProperties" /> that contains the properties for the <see cref="T:System.Web.UI.WebControls.AutoGeneratedField" />.</param>
		/// <returns>An <see cref="T:System.Web.UI.WebControls.AutoGeneratedField" /> that contains the field properties specified by the <paramref name="fieldProperties" /> parameter.</returns>
		// Token: 0x06002FAE RID: 12206 RVA: 0x0009ACC0 File Offset: 0x00098EC0
		protected virtual AutoGeneratedField CreateAutoGeneratedRow(AutoGeneratedFieldProperties fieldProperties)
		{
			AutoGeneratedField autoGeneratedField = new AutoGeneratedField(fieldProperties.DataField);
			string name = fieldProperties.Name;
			((IStateManager)autoGeneratedField).TrackViewState();
			autoGeneratedField.HeaderText = name;
			autoGeneratedField.SortExpression = name;
			autoGeneratedField.ReadOnly = fieldProperties.IsReadOnly;
			autoGeneratedField.DataType = fieldProperties.Type;
			return autoGeneratedField;
		}

		/// <summary>Creates a set of automatically generated row fields for the specified data item.</summary>
		/// <param name="dataItem">The data item for which to create the automatically generated row fields.</param>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> that contains the automatically generated row fields for the specified data item.</returns>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Web.UI.WebControls.DetailsView" /> control does not have any properties or attributes from which to generate fields.</exception>
		// Token: 0x06002FAF RID: 12207 RVA: 0x0009AD0D File Offset: 0x00098F0D
		protected virtual ICollection CreateAutoGeneratedRows(object dataItem)
		{
			return this._defaultRowsGenerator.CreateAutoGeneratedFields(dataItem, this);
		}

		/// <summary>Creates the control hierarchy used to render the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <param name="dataSource">An <see cref="T:System.Collections.IEnumerable" /> that represents the data source for the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</param>
		/// <param name="dataBinding">
		///       <see langword="true" /> to indicate that this method is being called during data binding; otherwise, <see langword="false" />.</param>
		/// <returns>The number of items in the data source.</returns>
		/// <exception cref="T:System.Web.HttpException">
		///         <paramref name="dataSource" /> returns a null <see cref="T:System.Web.UI.DataSourceView" />. - or -d<paramref name="ataSource" /> is not an <see cref="T:System.Collections.ICollection" /> and cannot return a total row count.- or -
		///         <paramref name="dataBinding" /> is <see langword="false" /> and <paramref name="dataSource" /> does not implement the <see cref="T:System.Collections.ICollection" /> interface.- or -
		///         <paramref name="dataSource" /> does not implement the <see cref="T:System.Collections.ICollection" /> interface and <see cref="P:System.Web.UI.WebControls.DetailsView.AllowPaging" /> is set to <see langword="true" />.</exception>
		// Token: 0x06002FB0 RID: 12208 RVA: 0x0009AD1C File Offset: 0x00098F1C
		protected override int CreateChildControls(IEnumerable dataSource, bool dataBinding)
		{
			PagedDataSource pagedDataSource = null;
			int num = this.PageIndex;
			bool allowPaging = this.AllowPaging;
			int num2 = 0;
			DetailsViewMode mode = this.Mode;
			if (base.DesignMode && mode == DetailsViewMode.Insert)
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
				if (mode != DetailsViewMode.Insert)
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
			if (mode != DetailsViewMode.Insert)
			{
				pagedDataSource.DataSource = dataSource;
			}
			IEnumerator enumerator = null;
			OrderedDictionary keyTable = this.KeyTable;
			this._rowsArray = new ArrayList();
			this._rowsCollection = null;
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
					if (mode != DetailsViewMode.Insert)
					{
						ICollection collection3 = dataSource as ICollection;
						if (collection3 == null && pagedDataSource.IsPagingEnabled && !pagedDataSource.IsServerPagingEnabled)
						{
							throw new HttpException(SR.GetString("DetailsView_DataSourceMustBeCollection", new object[] { this.ID }));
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
			if (!flag && mode != DetailsViewMode.Insert)
			{
				if (num >= 0 || this.AutoGenerateRows)
				{
					if (this.EmptyDataText.Length > 0 || this._emptyDataTemplate != null)
					{
						this._rowsArray.Add(this.CreateRow(0, DataControlRowType.EmptyDataRow, DataControlRowState.Normal, null, rows, null));
					}
					num2 = 0;
				}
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
				if (allowPaging && this.PagerSettings.Visible && this._pagerSettings.IsPagerOnTop && !flag2 && mode != DetailsViewMode.Insert)
				{
					this._topPagerRow = this.CreateRow(-1, DataControlRowType.Pager, DataControlRowState.Normal, null, rows, pagedDataSource);
				}
				this._headerRow = this.CreateRow(-1, DataControlRowType.Header, DataControlRowState.Normal, null, rows, null);
				if (this._headerTemplate == null && this.HeaderText.Length == 0)
				{
					this._headerRow.Visible = false;
				}
				this._rowsArray.AddRange(this.CreateDataRows(dataBinding, rows, this._dataItem));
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
				this._footerRow = this.CreateRow(-1, DataControlRowType.Footer, DataControlRowState.Normal, null, rows, null);
				if (this._footerTemplate == null && this.FooterText.Length == 0)
				{
					this._footerRow.Visible = false;
				}
				if (allowPaging && this.PagerSettings.Visible && this._pagerSettings.IsPagerOnBottom && !flag2 && mode != DetailsViewMode.Insert)
				{
					this._bottomPagerRow = this.CreateRow(-1, DataControlRowType.Pager, DataControlRowState.Normal, null, rows, pagedDataSource);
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

		/// <summary>Creates a default table style object for the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains the default table style for the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x06002FB1 RID: 12209 RVA: 0x0009B1A4 File Offset: 0x000993A4
		protected override Style CreateControlStyle()
		{
			return new TableStyle
			{
				GridLines = GridLines.Both,
				CellSpacing = 0
			};
		}

		// Token: 0x06002FB2 RID: 12210 RVA: 0x0009B1C8 File Offset: 0x000993C8
		private ICollection CreateDataRows(bool dataBinding, TableRowCollection rows, object dataItem)
		{
			ArrayList arrayList = new ArrayList();
			arrayList.AddRange(this.CreateDataRowsFromFields(dataItem, dataBinding, rows));
			return arrayList;
		}

		// Token: 0x06002FB3 RID: 12211 RVA: 0x0009B1EC File Offset: 0x000993EC
		private ICollection CreateDataRowsFromFields(object dataItem, bool dataBinding, TableRowCollection rows)
		{
			int num = 0;
			ICollection collection = this.CreateFieldSet(dataItem, dataBinding);
			ArrayList arrayList = new ArrayList();
			if (collection != null)
			{
				num = collection.Count;
			}
			if (num > 0)
			{
				DataControlRowType dataControlRowType = DataControlRowType.DataRow;
				DataControlRowState dataControlRowState = DataControlRowState.Normal;
				int num2 = 0;
				DetailsViewMode mode = this.Mode;
				if (mode == DetailsViewMode.Edit)
				{
					dataControlRowState |= DataControlRowState.Edit;
				}
				else if (mode == DetailsViewMode.Insert)
				{
					dataControlRowState |= DataControlRowState.Insert;
				}
				bool flag = false;
				foreach (object obj in collection)
				{
					DataControlField dataControlField = (DataControlField)obj;
					if (dataControlField.Initialize(false, this))
					{
						flag = true;
					}
					if (this.DetermineRenderClientScript())
					{
						dataControlField.ValidateSupportsCallback();
					}
					DataControlRowState dataControlRowState2 = dataControlRowState;
					if (num2 % 2 != 0)
					{
						dataControlRowState2 |= DataControlRowState.Alternate;
					}
					arrayList.Add(this.CreateRow(num2, dataControlRowType, dataControlRowState2, dataControlField, rows, null));
					num2++;
				}
				if (flag)
				{
					base.RequiresDataBinding = true;
				}
			}
			return arrayList;
		}

		/// <summary>Creates the <see cref="T:System.Web.UI.DataSourceSelectArguments" /> object that gets passed to the Select command.</summary>
		/// <returns>The <see cref="T:System.Web.UI.DataSourceSelectArguments" /> that gets passed to the Select command</returns>
		// Token: 0x06002FB4 RID: 12212 RVA: 0x0009B2E4 File Offset: 0x000994E4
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

		/// <summary>Creates the complete set of automatically generated and user-defined row fields used to generate the control hierarchy.</summary>
		/// <param name="dataItem">The data item for which to create the row fields.</param>
		/// <param name="useDataSource">
		///       <see langword="true" /> to use the data item to create the automatically generated row fields; otherwise, <see langword="false" />.</param>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> that contains both the automatically generated and the user-defined row fields for the specified data item.</returns>
		// Token: 0x06002FB5 RID: 12213 RVA: 0x0009B34C File Offset: 0x0009954C
		protected virtual ICollection CreateFieldSet(object dataItem, bool useDataSource)
		{
			ArrayList arrayList = new ArrayList();
			if (this.AutoGenerateRows)
			{
				if (this.RowsGeneratorInternal is DetailsViewRowsGenerator)
				{
					((DetailsViewRowsGenerator)this.RowsGeneratorInternal).DataItem = dataItem;
					((DetailsViewRowsGenerator)this.RowsGeneratorInternal).InDataBinding = useDataSource;
				}
				arrayList.AddRange(this.RowsGeneratorInternal.GenerateFields(this));
			}
			foreach (object obj in this.Fields)
			{
				DataControlField dataControlField = (DataControlField)obj;
				arrayList.Add(dataControlField);
			}
			if (this.AutoGenerateInsertButton || this.AutoGenerateDeleteButton || this.AutoGenerateEditButton)
			{
				CommandField commandField = new CommandField();
				commandField.ButtonType = ButtonType.Link;
				if (this.AutoGenerateInsertButton)
				{
					commandField.ShowInsertButton = true;
				}
				if (this.AutoGenerateDeleteButton)
				{
					commandField.ShowDeleteButton = true;
				}
				if (this.AutoGenerateEditButton)
				{
					commandField.ShowEditButton = true;
				}
				arrayList.Add(commandField);
			}
			return arrayList;
		}

		// Token: 0x06002FB6 RID: 12214 RVA: 0x0009B458 File Offset: 0x00099658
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
					((DataControlImageButton)buttonControl).ImageUrl = firstPageImageUrl;
					((DataControlImageButton)buttonControl).AlternateText = HttpUtility.HtmlDecode(pagerSettings.FirstPageText);
					((DataControlImageButton)buttonControl).EnableCallback(this.BuildCallbackArgument(0));
				}
				else
				{
					buttonControl = new DataControlPagerLinkButton(this);
					((DataControlPagerLinkButton)buttonControl).Text = pagerSettings.FirstPageText;
					((DataControlPagerLinkButton)buttonControl).EnableCallback(this.BuildCallbackArgument(0));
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
					((DataControlImageButton)buttonControl2).ImageUrl = previousPageImageUrl;
					((DataControlImageButton)buttonControl2).AlternateText = HttpUtility.HtmlDecode(pagerSettings.PreviousPageText);
					((DataControlImageButton)buttonControl2).EnableCallback(this.BuildCallbackArgument(this.PageIndex - 1));
				}
				else
				{
					buttonControl2 = new DataControlPagerLinkButton(this);
					((DataControlPagerLinkButton)buttonControl2).Text = pagerSettings.PreviousPageText;
					((DataControlPagerLinkButton)buttonControl2).EnableCallback(this.BuildCallbackArgument(this.PageIndex - 1));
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
					((DataControlImageButton)buttonControl3).ImageUrl = nextPageImageUrl;
					((DataControlImageButton)buttonControl3).AlternateText = HttpUtility.HtmlDecode(pagerSettings.NextPageText);
					((DataControlImageButton)buttonControl3).EnableCallback(this.BuildCallbackArgument(this.PageIndex + 1));
				}
				else
				{
					buttonControl3 = new DataControlPagerLinkButton(this);
					((DataControlPagerLinkButton)buttonControl3).Text = pagerSettings.NextPageText;
					((DataControlPagerLinkButton)buttonControl3).EnableCallback(this.BuildCallbackArgument(this.PageIndex + 1));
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
					((DataControlImageButton)buttonControl4).ImageUrl = lastPageImageUrl;
					((DataControlImageButton)buttonControl4).AlternateText = HttpUtility.HtmlDecode(pagerSettings.LastPageText);
					((DataControlImageButton)buttonControl4).EnableCallback(this.BuildCallbackArgument(pagedDataSource.PageCount - 1));
				}
				else
				{
					buttonControl4 = new DataControlPagerLinkButton(this);
					((DataControlPagerLinkButton)buttonControl4).Text = pagerSettings.LastPageText;
					((DataControlPagerLinkButton)buttonControl4).EnableCallback(this.BuildCallbackArgument(pagedDataSource.PageCount - 1));
				}
				buttonControl4.CommandName = "Page";
				buttonControl4.CommandArgument = "Last";
				tableCell4.Controls.Add((Control)buttonControl4);
			}
		}

		// Token: 0x06002FB7 RID: 12215 RVA: 0x0009B7CC File Offset: 0x000999CC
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
					((DataControlImageButton)buttonControl).ImageUrl = firstPageImageUrl;
					((DataControlImageButton)buttonControl).AlternateText = HttpUtility.HtmlDecode(pagerSettings.FirstPageText);
					((DataControlImageButton)buttonControl).EnableCallback(this.BuildCallbackArgument(0));
				}
				else
				{
					buttonControl = new DataControlPagerLinkButton(this);
					((DataControlPagerLinkButton)buttonControl).Text = pagerSettings.FirstPageText;
					((DataControlPagerLinkButton)buttonControl).EnableCallback(this.BuildCallbackArgument(0));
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
				((DataControlPagerLinkButton)linkButton).EnableCallback(this.BuildCallbackArgument(num4 - 2));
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
					((DataControlPagerLinkButton)linkButton).EnableCallback(this.BuildCallbackArgument(i - 1));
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
				((DataControlPagerLinkButton)linkButton).EnableCallback(this.BuildCallbackArgument(num5));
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
					((DataControlImageButton)buttonControl2).ImageUrl = lastPageImageUrl;
					((DataControlImageButton)buttonControl2).AlternateText = HttpUtility.HtmlDecode(pagerSettings.LastPageText);
					((DataControlImageButton)buttonControl2).EnableCallback(this.BuildCallbackArgument(pagedDataSource.PageCount - 1));
				}
				else
				{
					buttonControl2 = new DataControlPagerLinkButton(this);
					((DataControlPagerLinkButton)buttonControl2).Text = pagerSettings.LastPageText;
					((DataControlPagerLinkButton)buttonControl2).EnableCallback(this.BuildCallbackArgument(pagedDataSource.PageCount - 1));
				}
				buttonControl2.CommandName = "Page";
				buttonControl2.CommandArgument = "Last";
				tableCell5.Controls.Add((Control)buttonControl2);
			}
		}

		// Token: 0x06002FB8 RID: 12216 RVA: 0x0009BBD4 File Offset: 0x00099DD4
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

		// Token: 0x06002FB9 RID: 12217 RVA: 0x0009BC1C File Offset: 0x00099E1C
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

		// Token: 0x06002FBA RID: 12218 RVA: 0x0009BC64 File Offset: 0x00099E64
		private DetailsViewRow CreateRow(int rowIndex, DataControlRowType rowType, DataControlRowState rowState, DataControlField field, TableRowCollection rows, PagedDataSource pagedDataSource)
		{
			DetailsViewRow detailsViewRow = this.CreateRow(rowIndex, rowType, rowState);
			rows.Add(detailsViewRow);
			if (rowType != DataControlRowType.Pager)
			{
				this.InitializeRow(detailsViewRow, field);
			}
			else
			{
				this.InitializePager(detailsViewRow, pagedDataSource);
			}
			return detailsViewRow;
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> object using the specified item index, row type, and row state.</summary>
		/// <param name="rowIndex">The zero-based index of the data item to display.</param>
		/// <param name="rowType">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowType" /> values.</param>
		/// <param name="rowState">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> values.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> with the specified item index, row type, and row state.</returns>
		// Token: 0x06002FBB RID: 12219 RVA: 0x0009BC9D File Offset: 0x00099E9D
		protected virtual DetailsViewRow CreateRow(int rowIndex, DataControlRowType rowType, DataControlRowState rowState)
		{
			if (rowType == DataControlRowType.Pager)
			{
				return new DetailsViewPagerRow(rowIndex, rowType, rowState);
			}
			return new DetailsViewRow(rowIndex, rowType, rowState);
		}

		/// <summary>Creates the containing table for the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control. </summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Table" /> that represents the containing table for the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control. </returns>
		// Token: 0x06002FBC RID: 12220 RVA: 0x0009BCB4 File Offset: 0x00099EB4
		protected virtual Table CreateTable()
		{
			return new ChildTable(string.IsNullOrEmpty(this.ID) ? null : this.ClientID);
		}

		/// <summary>Calls the <see cref="M:System.Web.UI.WebControls.BaseDataBoundControl.DataBind" /> method of the base class. </summary>
		// Token: 0x06002FBD RID: 12221 RVA: 0x0009BCD1 File Offset: 0x00099ED1
		public sealed override void DataBind()
		{
			base.DataBind();
		}

		/// <summary>Deletes the current record from the data source.</summary>
		// Token: 0x06002FBE RID: 12222 RVA: 0x0009BCD9 File Offset: 0x00099ED9
		public virtual void DeleteItem()
		{
			this.ResetModelValidationGroup(this.EnableModelValidation, string.Empty);
			this.HandleDelete(string.Empty);
		}

		// Token: 0x06002FBF RID: 12223 RVA: 0x0009BCF8 File Offset: 0x00099EF8
		private bool DetermineRenderClientScript()
		{
			if (!this._renderClientScriptValid)
			{
				this._renderClientScript = false;
				if (this.EnablePagingCallbacks && this.Context != null && this.Page != null && this.Page.RequestInternal != null && this.Page.Request.Browser.SupportsCallback && !base.IsParentedToUpdatePanel)
				{
					HttpBrowserCapabilities browser = this.Page.Request.Browser;
					bool flag = browser.EcmaScriptVersion.Major > 0;
					bool flag2 = browser.W3CDomVersion.Major > 0;
					bool flag3 = !StringUtil.EqualsIgnoreCase(browser["tagwriter"], typeof(Html32TextWriter).FullName);
					this._renderClientScript = flag && flag2 && flag3;
				}
				this._renderClientScriptValid = true;
			}
			return this._renderClientScript;
		}

		/// <summary>Calls the <see cref="M:System.Web.UI.WebControls.BaseDataBoundControl.DataBind" /> method after verifying that the data listing control requires data binding and that a valid data source control is specified. </summary>
		// Token: 0x06002FC0 RID: 12224 RVA: 0x0009BDD0 File Offset: 0x00099FD0
		protected override void EnsureDataBound()
		{
			if (base.RequiresDataBinding && this.Mode == DetailsViewMode.Insert && (!this.AutoGenerateRows || (this.AutoGenerateRows && this.RowsGenerator != null)))
			{
				this.OnDataBinding(EventArgs.Empty);
				base.RequiresDataBinding = false;
				base.MarkAsDataBound();
				if (base.AdapterInternal != null)
				{
					DataBoundControlAdapter dataBoundControlAdapter = base.AdapterInternal as DataBoundControlAdapter;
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

		// Token: 0x06002FC1 RID: 12225 RVA: 0x0009BE60 File Offset: 0x0009A060
		internal static void ExtractRowValues(object[] fields, DetailsViewRowCollection rows, string[] dataKeyNames, IOrderedDictionary fieldValues, bool includeReadOnlyFields, bool includeKeys)
		{
			int num = 0;
			while (num < fields.Length && num < rows.Count)
			{
				if (rows[num].RowType == DataControlRowType.DataRow)
				{
					int num2 = 0;
					if (((DataControlField)fields[num]).ShowHeader)
					{
						num2 = 1;
					}
					if (((DataControlField)fields[num]).Visible)
					{
						OrderedDictionary orderedDictionary = new OrderedDictionary();
						((DataControlField)fields[num]).ExtractValuesFromCell(orderedDictionary, rows[num].Cells[num2] as DataControlFieldCell, rows[num].RowState, includeReadOnlyFields);
						foreach (object obj in orderedDictionary)
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
							if (includeKeys || Array.IndexOf<object>(dataKeyNames, dictionaryEntry.Key) == -1)
							{
								fieldValues[dictionaryEntry.Key] = dictionaryEntry.Value;
							}
						}
					}
				}
				num++;
			}
		}

		/// <summary>Retrieves the values of each field displayed and stores them in the specified <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> object.</summary>
		/// <param name="fieldValues">An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> used to store the field values.</param>
		/// <param name="includeReadOnlyFields">
		///       <see langword="true" /> to include read-only fields; otherwise, <see langword="false" />.</param>
		/// <param name="includeKeys">
		///       <see langword="true" /> to include the primary key field or fields; otherwise, <see langword="false" />.</param>
		// Token: 0x06002FC2 RID: 12226 RVA: 0x0009BF6C File Offset: 0x0009A16C
		protected virtual void ExtractRowValues(IOrderedDictionary fieldValues, bool includeReadOnlyFields, bool includeKeys)
		{
			if (fieldValues == null)
			{
				return;
			}
			ICollection collection = this.CreateFieldSet(null, false);
			object[] array = new object[collection.Count];
			collection.CopyTo(array, 0);
			DetailsViewRowCollection rows = this.Rows;
			string[] dataKeyNamesInternal = this.DataKeyNamesInternal;
			DetailsView.ExtractRowValues(array, rows, this.DataKeyNamesInternal, fieldValues, includeReadOnlyFields, includeKeys);
		}

		/// <summary>Returns the result of a callback event that targets a control.</summary>
		/// <returns>The results of the callback.</returns>
		// Token: 0x06002FC3 RID: 12227 RVA: 0x0009BFB8 File Offset: 0x0009A1B8
		protected virtual string GetCallbackResult()
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			IStateFormatter2 stateFormatter = this.Page.CreateStateFormatter();
			this.RenderTableContents(htmlTextWriter);
			htmlTextWriter.Flush();
			htmlTextWriter.Close();
			object obj = OrderedDictionaryStateHelper.SaveViewState(this.KeyTable);
			string text = stateFormatter.Serialize(obj, Purpose.WebForms_DetailsView_KeyTable);
			return string.Concat(new string[]
			{
				Convert.ToString(this.PageIndex, CultureInfo.InvariantCulture),
				"|",
				text,
				"|",
				stringWriter.ToString()
			});
		}

		/// <summary>Returns the callback string created using the specified argument.</summary>
		/// <param name="buttonControl">The control that initiated the callback.</param>
		/// <param name="argument">The callback code.</param>
		/// <returns>The complete callback string to be sent to the client.</returns>
		// Token: 0x06002FC4 RID: 12228 RVA: 0x0009C04C File Offset: 0x0009A24C
		protected virtual string GetCallbackScript(IButtonControl buttonControl, string argument)
		{
			if (this.DetermineRenderClientScript() && !string.IsNullOrEmpty(argument))
			{
				if (this.Page != null)
				{
					this.Page.ClientScript.RegisterForEventValidation(this.UniqueID, argument);
				}
				string text = "javascript:__dv" + this.ClientID + ".callback";
				return text + "(" + argument + "); return false;";
			}
			return null;
		}

		// Token: 0x06002FC5 RID: 12229 RVA: 0x0009C0B4 File Offset: 0x0009A2B4
		private void HandleCancel()
		{
			bool isDataBindingAutomatic = base.IsDataBindingAutomatic;
			DetailsViewModeEventArgs e = new DetailsViewModeEventArgs(this.DefaultMode, true);
			this.OnModeChanging(e);
			if (e.Cancel)
			{
				return;
			}
			if (isDataBindingAutomatic)
			{
				this.Mode = e.NewMode;
				this.OnModeChanged(EventArgs.Empty);
			}
			base.RequiresDataBinding = true;
		}

		// Token: 0x06002FC6 RID: 12230 RVA: 0x0009C108 File Offset: 0x0009A308
		private void HandleDelete(string commandArg)
		{
			int pageIndex = this.PageIndex;
			if (pageIndex < 0)
			{
				return;
			}
			DataSourceView dataSourceView = null;
			bool isDataBindingAutomatic = base.IsDataBindingAutomatic;
			if (isDataBindingAutomatic)
			{
				dataSourceView = this.GetData();
				if (dataSourceView == null)
				{
					throw new HttpException(SR.GetString("View_DataSourceReturnedNullView", new object[] { this.ID }));
				}
			}
			DetailsViewDeleteEventArgs e = new DetailsViewDeleteEventArgs(pageIndex);
			this.ExtractRowValues(e.Values, true, false);
			foreach (object obj in this.DataKey.Values)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				e.Keys.Add(dictionaryEntry.Key, dictionaryEntry.Value);
				if (e.Values.Contains(dictionaryEntry.Key))
				{
					e.Values.Remove(dictionaryEntry.Key);
				}
			}
			this.OnItemDeleting(e);
			if (e.Cancel)
			{
				return;
			}
			if (isDataBindingAutomatic)
			{
				this._deleteKeys = e.Keys;
				this._deleteValues = e.Values;
				dataSourceView.Delete(e.Keys, e.Values, new DataSourceViewOperationCallback(this.HandleDeleteCallback));
			}
		}

		// Token: 0x06002FC7 RID: 12231 RVA: 0x0009C248 File Offset: 0x0009A448
		private bool HandleDeleteCallback(int affectedRows, Exception ex)
		{
			int pageIndex = this.PageIndex;
			DetailsViewDeletedEventArgs e = new DetailsViewDeletedEventArgs(affectedRows, ex);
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

		// Token: 0x06002FC8 RID: 12232 RVA: 0x0009C2C4 File Offset: 0x0009A4C4
		private void HandleEdit()
		{
			if (this.PageIndex < 0)
			{
				return;
			}
			DetailsViewModeEventArgs e = new DetailsViewModeEventArgs(DetailsViewMode.Edit, false);
			this.OnModeChanging(e);
			if (e.Cancel)
			{
				return;
			}
			if (base.IsDataBindingAutomatic)
			{
				this.Mode = e.NewMode;
				this.OnModeChanged(EventArgs.Empty);
			}
			base.RequiresDataBinding = true;
		}

		// Token: 0x06002FC9 RID: 12233 RVA: 0x0009C31C File Offset: 0x0009A51C
		private bool HandleEvent(EventArgs e, bool causesValidation, string validationGroup)
		{
			bool flag = false;
			this.ResetModelValidationGroup(causesValidation, validationGroup);
			DetailsViewCommandEventArgs e2 = e as DetailsViewCommandEventArgs;
			if (e2 != null)
			{
				this.OnItemCommand(e2);
				if (e2.Handled)
				{
					return true;
				}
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
					flag = this.HandleCommand(commandName);
				}
			}
			return flag;
		}

		// Token: 0x06002FCA RID: 12234 RVA: 0x0009C498 File Offset: 0x0009A698
		private bool HandleCommand(string commandName)
		{
			DataSourceView dataSourceView = null;
			if (!base.IsDataBindingAutomatic)
			{
				return false;
			}
			dataSourceView = this.GetData();
			if (dataSourceView == null)
			{
				throw new HttpException(SR.GetString("View_DataSourceReturnedNullView", new object[] { this.ID }));
			}
			if (!dataSourceView.CanExecute(commandName))
			{
				return false;
			}
			OrderedDictionary orderedDictionary = new OrderedDictionary();
			OrderedDictionary orderedDictionary2 = new OrderedDictionary();
			this.ExtractRowValues(orderedDictionary, true, false);
			foreach (object obj in this.DataKey.Values)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				orderedDictionary2.Add(dictionaryEntry.Key, dictionaryEntry.Value);
				if (orderedDictionary.Contains(dictionaryEntry.Key))
				{
					orderedDictionary.Remove(dictionaryEntry.Key);
				}
			}
			dataSourceView.ExecuteCommand(commandName, orderedDictionary2, orderedDictionary, new DataSourceViewOperationCallback(this.HandleCommandCallback));
			return true;
		}

		// Token: 0x06002FCB RID: 12235 RVA: 0x0009C590 File Offset: 0x0009A790
		private bool HandleCommandCallback(int affectedRows, Exception ex)
		{
			if (ex != null && this.PageIsValidAfterModelException())
			{
				return false;
			}
			base.RequiresDataBinding = true;
			return true;
		}

		// Token: 0x06002FCC RID: 12236 RVA: 0x0009C5A8 File Offset: 0x0009A7A8
		private void HandleInsert(string commandArg, bool causesValidation)
		{
			if (causesValidation && this.Page != null && !this.Page.IsValid)
			{
				return;
			}
			if (this.Mode != DetailsViewMode.Insert)
			{
				throw new HttpException(SR.GetString("DetailsViewFormView_ControlMustBeInInsertMode", new object[] { "DetailsView", this.ID }));
			}
			DataSourceView dataSourceView = null;
			bool isDataBindingAutomatic = base.IsDataBindingAutomatic;
			if (isDataBindingAutomatic)
			{
				dataSourceView = this.GetData();
				if (dataSourceView == null)
				{
					throw new HttpException(SR.GetString("View_DataSourceReturnedNullView", new object[] { this.ID }));
				}
			}
			DetailsViewInsertEventArgs e = new DetailsViewInsertEventArgs(commandArg);
			this.ExtractRowValues(e.Values, false, true);
			this.OnItemInserting(e);
			if (e.Cancel)
			{
				return;
			}
			if (isDataBindingAutomatic)
			{
				this._insertValues = e.Values;
				dataSourceView.Insert(e.Values, new DataSourceViewOperationCallback(this.HandleInsertCallback));
			}
		}

		// Token: 0x06002FCD RID: 12237 RVA: 0x0009C680 File Offset: 0x0009A880
		private bool HandleInsertCallback(int affectedRows, Exception ex)
		{
			DetailsViewInsertedEventArgs e = new DetailsViewInsertedEventArgs(affectedRows, ex);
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
			if (this.IsUsingModelBinders && !this.Page.ModelState.IsValid)
			{
				e.KeepInInsertMode = true;
			}
			if (!e.KeepInInsertMode)
			{
				DetailsViewModeEventArgs e2 = new DetailsViewModeEventArgs(this.DefaultMode, false);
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

		// Token: 0x06002FCE RID: 12238 RVA: 0x0009C730 File Offset: 0x0009A930
		private void HandleNew()
		{
			DetailsViewModeEventArgs e = new DetailsViewModeEventArgs(DetailsViewMode.Insert, false);
			this.OnModeChanging(e);
			if (e.Cancel)
			{
				return;
			}
			if (base.IsDataBindingAutomatic)
			{
				this.Mode = e.NewMode;
				this.OnModeChanged(EventArgs.Empty);
			}
			base.RequiresDataBinding = true;
		}

		// Token: 0x06002FCF RID: 12239 RVA: 0x0009C77C File Offset: 0x0009A97C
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
			DetailsViewPageEventArgs e = new DetailsViewPageEventArgs(newPage);
			this.OnPageIndexChanging(e);
			if (e.Cancel)
			{
				return;
			}
			if (base.IsDataBindingAutomatic)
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

		// Token: 0x06002FD0 RID: 12240 RVA: 0x0009C80C File Offset: 0x0009AA0C
		private void HandleUpdate(string commandArg, bool causesValidation)
		{
			if (causesValidation && this.Page != null && !this.Page.IsValid)
			{
				return;
			}
			if (this.Mode != DetailsViewMode.Edit)
			{
				throw new HttpException(SR.GetString("DetailsViewFormView_ControlMustBeInEditMode", new object[] { "DetailsView", this.ID }));
			}
			if (this.PageIndex < 0)
			{
				return;
			}
			DataSourceView dataSourceView = null;
			bool isDataBindingAutomatic = base.IsDataBindingAutomatic;
			if (isDataBindingAutomatic)
			{
				dataSourceView = this.GetData();
				if (dataSourceView == null)
				{
					throw new HttpException(SR.GetString("View_DataSourceReturnedNullView", new object[] { this.ID }));
				}
			}
			DetailsViewUpdateEventArgs e = new DetailsViewUpdateEventArgs(commandArg);
			foreach (object obj in this.BoundFieldValues)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				e.OldValues.Add(dictionaryEntry.Key, dictionaryEntry.Value);
			}
			this.ExtractRowValues(e.NewValues, false, true);
			foreach (object obj2 in this.DataKey.Values)
			{
				DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
				e.Keys.Add(dictionaryEntry2.Key, dictionaryEntry2.Value);
			}
			this.OnItemUpdating(e);
			if (e.Cancel)
			{
				return;
			}
			if (isDataBindingAutomatic)
			{
				this._updateKeys = e.Keys;
				this._updateNewValues = e.NewValues;
				this._updateOldValues = e.OldValues;
				dataSourceView.Update(e.Keys, e.NewValues, e.OldValues, new DataSourceViewOperationCallback(this.HandleUpdateCallback));
			}
		}

		// Token: 0x06002FD1 RID: 12241 RVA: 0x0009C9DC File Offset: 0x0009ABDC
		private bool HandleUpdateCallback(int affectedRows, Exception ex)
		{
			DetailsViewUpdatedEventArgs e = new DetailsViewUpdatedEventArgs(affectedRows, ex);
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
			if (this.IsUsingModelBinders && !this.Page.ModelState.IsValid)
			{
				e.KeepInEditMode = true;
			}
			if (!e.KeepInEditMode)
			{
				DetailsViewModeEventArgs e2 = new DetailsViewModeEventArgs(this.DefaultMode, false);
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

		/// <summary>Creates the pager row for the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <param name="row">The <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> that contains the pager row.</param>
		/// <param name="pagedDataSource">A <see cref="T:System.Web.UI.WebControls.PagedDataSource" /> that contains the data for the current page.</param>
		// Token: 0x06002FD2 RID: 12242 RVA: 0x0009CAB4 File Offset: 0x0009ACB4
		protected virtual void InitializePager(DetailsViewRow row, PagedDataSource pagedDataSource)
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

		/// <summary>Initializes the specified <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> object.</summary>
		/// <param name="row">The <see cref="T:System.Web.UI.WebControls.DetailsViewRow" /> to initialize.</param>
		/// <param name="field">The <see cref="T:System.Web.UI.WebControls.DataControlField" /> that corresponds to the row.</param>
		// Token: 0x06002FD3 RID: 12243 RVA: 0x0009CB68 File Offset: 0x0009AD68
		protected virtual void InitializeRow(DetailsViewRow row, DataControlField field)
		{
			TableCellCollection cells = row.Cells;
			DataControlFieldCell dataControlFieldCell = new DataControlFieldCell(field);
			ITemplate template = null;
			int dataItemIndex = this.DataItemIndex;
			DataControlRowState rowState = row.RowState;
			switch (row.RowType)
			{
			case DataControlRowType.Header:
			{
				template = this._headerTemplate;
				dataControlFieldCell.ColumnSpan = 2;
				string headerText = this.HeaderText;
				if (this._headerTemplate == null && headerText.Length > 0)
				{
					dataControlFieldCell.Text = headerText;
				}
				break;
			}
			case DataControlRowType.Footer:
			{
				template = this._footerTemplate;
				dataControlFieldCell.ColumnSpan = 2;
				string footerText = this.FooterText;
				if (this._footerTemplate == null && footerText.Length > 0)
				{
					dataControlFieldCell.Text = footerText;
				}
				break;
			}
			case DataControlRowType.DataRow:
				if (field.ShowHeader)
				{
					DataControlFieldCell dataControlFieldCell2 = new DataControlFieldCell(field);
					field.InitializeCell(dataControlFieldCell2, DataControlCellType.Header, rowState, dataItemIndex);
					cells.Add(dataControlFieldCell2);
				}
				else
				{
					dataControlFieldCell.ColumnSpan = 2;
				}
				field.InitializeCell(dataControlFieldCell, DataControlCellType.DataCell, rowState, dataItemIndex);
				break;
			case DataControlRowType.EmptyDataRow:
			{
				template = this._emptyDataTemplate;
				string emptyDataText = this.EmptyDataText;
				if (this._emptyDataTemplate == null && emptyDataText.Length > 0)
				{
					dataControlFieldCell.Text = emptyDataText;
				}
				break;
			}
			}
			if (template != null)
			{
				template.InstantiateIn(dataControlFieldCell);
			}
			cells.Add(dataControlFieldCell);
		}

		/// <summary>Inserts the current record in the data source.</summary>
		/// <param name="causesValidation">
		///       <see langword="true" /> to perform page validation when the method is called; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.Web.HttpException">This method is called when the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control is not in insert mode.- or -The <see cref="T:System.Web.UI.DataSourceView" /> associated with the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control is <see langword="null" />.</exception>
		// Token: 0x06002FD4 RID: 12244 RVA: 0x0009CC9D File Offset: 0x0009AE9D
		public virtual void InsertItem(bool causesValidation)
		{
			this.ResetModelValidationGroup(causesValidation, string.Empty);
			this.HandleInsert(string.Empty, causesValidation);
		}

		/// <summary>Determines whether the specified data type can be bound to a field in the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> that represents the data type to check.</param>
		/// <returns>
		///     <see langword="true" /> if the specified data type can be bound to a field in the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002FD5 RID: 12245 RVA: 0x0009CCB7 File Offset: 0x0009AEB7
		public virtual bool IsBindableType(Type type)
		{
			return DataBoundControlHelper.IsBindableType(type, this.RenderingCompatibility >= VersionUtil.Framework45);
		}

		/// <summary>Loads the state of the properties in the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control that need to be persisted, even when the <see cref="P:System.Web.UI.Control.EnableViewState" /> property is set to <see langword="false" />.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that represents the state of the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</param>
		// Token: 0x06002FD6 RID: 12246 RVA: 0x0009CCD0 File Offset: 0x0009AED0
		protected internal override void LoadControlState(object savedState)
		{
			this._pageIndex = 0;
			this._defaultMode = DetailsViewMode.ReadOnly;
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
					this._defaultMode = (DetailsViewMode)array[2];
				}
				if (array[3] != null)
				{
					this.Mode = (DetailsViewMode)array[3];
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

		// Token: 0x06002FD7 RID: 12247 RVA: 0x0009CDA0 File Offset: 0x0009AFA0
		private bool LoadHiddenFieldState(string pageIndex, string dataKey)
		{
			bool flag = false;
			int num = int.Parse(pageIndex, CultureInfo.InvariantCulture);
			if (this.PageIndex != num)
			{
				flag = true;
				this._pageIndex = num;
				if (!string.IsNullOrEmpty(dataKey))
				{
					IStateFormatter2 stateFormatter = this.Page.CreateStateFormatter();
					ArrayList arrayList = stateFormatter.Deserialize(dataKey, Purpose.WebForms_DetailsView_KeyTable) as ArrayList;
					if (this._keyTable != null)
					{
						this._keyTable.Clear();
					}
					OrderedDictionaryStateHelper.LoadViewState(this.KeyTable, arrayList);
				}
			}
			return flag;
		}

		/// <summary>Loads the previously saved view state of the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that represents the state of the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</param>
		// Token: 0x06002FD8 RID: 12248 RVA: 0x0009CE18 File Offset: 0x0009B018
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
					((IStateManager)this.AlternatingRowStyle).LoadViewState(array[5]);
				}
				if (array[6] != null)
				{
					((IStateManager)this.CommandRowStyle).LoadViewState(array[6]);
				}
				if (array[7] != null)
				{
					((IStateManager)this.EditRowStyle).LoadViewState(array[7]);
				}
				if (array[8] != null)
				{
					((IStateManager)this.InsertRowStyle).LoadViewState(array[8]);
				}
				if (array[9] != null)
				{
					((IStateManager)this.FieldHeaderStyle).LoadViewState(array[9]);
				}
				if (array[10] != null)
				{
					((IStateManager)this.Fields).LoadViewState(array[10]);
				}
				if (array[11] != null)
				{
					OrderedDictionaryStateHelper.LoadViewState((OrderedDictionary)this.BoundFieldValues, (ArrayList)array[11]);
				}
				if (array[12] != null)
				{
					((IStateManager)this.PagerSettings).LoadViewState(array[12]);
				}
				if (array[13] != null)
				{
					((IStateManager)base.ControlStyle).LoadViewState(array[13]);
				}
				if (array[14] != null)
				{
					((IStateManager)this.RowsGeneratorInternal).LoadViewState(array[14]);
					return;
				}
			}
			else
			{
				base.LoadViewState(null);
			}
		}

		/// <summary>Determines whether the event for the Web server control is passed up the page's user interface (UI) server control hierarchy.</summary>
		/// <param name="source">The source of the event.</param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		/// <returns>
		///     <see langword="true" /> if the event has been canceled; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002FD9 RID: 12249 RVA: 0x0009CF68 File Offset: 0x0009B168
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			bool flag = false;
			string text = string.Empty;
			DetailsViewCommandEventArgs e2 = e as DetailsViewCommandEventArgs;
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

		/// <summary>Raises the <see cref="E:System.Web.UI.DataSourceView.DataSourceViewChanged" /> event.</summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06002FDA RID: 12250 RVA: 0x0009CFAD File Offset: 0x0009B1AD
		protected override void OnDataSourceViewChanged(object sender, EventArgs e)
		{
			this._keyTable = null;
			base.OnDataSourceViewChanged(sender, e);
		}

		// Token: 0x06002FDB RID: 12251 RVA: 0x0009CFBE File Offset: 0x0009B1BE
		private void OnFieldsChanged(object sender, EventArgs e)
		{
			if (base.Initialized)
			{
				base.RequiresDataBinding = true;
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Init" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06002FDC RID: 12252 RVA: 0x0009CFD0 File Offset: 0x0009B1D0
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Page != null)
			{
				if (this.DataKeyNames.Length != 0 && !this.AutoGenerateRows)
				{
					this.Page.RegisterRequiresViewStateEncryption();
				}
				this.Page.RegisterRequiresControlState(this);
			}
			if (!base.DesignMode && !string.IsNullOrEmpty(this.ItemType))
			{
				DataBoundControlHelper.EnableDynamicData(this, this.ItemType);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DetailsView.ItemCommand" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DetailsViewCommandEventArgs" /> that contains the event data.</param>
		// Token: 0x06002FDD RID: 12253 RVA: 0x0009D038 File Offset: 0x0009B238
		protected virtual void OnItemCommand(DetailsViewCommandEventArgs e)
		{
			DetailsViewCommandEventHandler detailsViewCommandEventHandler = (DetailsViewCommandEventHandler)base.Events[DetailsView.EventItemCommand];
			if (detailsViewCommandEventHandler != null)
			{
				detailsViewCommandEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DetailsView.ItemCreated" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06002FDE RID: 12254 RVA: 0x0009D068 File Offset: 0x0009B268
		protected virtual void OnItemCreated(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[DetailsView.EventItemCreated];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DetailsView.ItemDeleted" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DetailsViewDeletedEventArgs" /> that contains the event data.</param>
		// Token: 0x06002FDF RID: 12255 RVA: 0x0009D098 File Offset: 0x0009B298
		protected virtual void OnItemDeleted(DetailsViewDeletedEventArgs e)
		{
			DetailsViewDeletedEventHandler detailsViewDeletedEventHandler = (DetailsViewDeletedEventHandler)base.Events[DetailsView.EventItemDeleted];
			if (detailsViewDeletedEventHandler != null)
			{
				detailsViewDeletedEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DetailsView.ItemDeleting" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DetailsViewDeleteEventArgs" /> that contains the event data.</param>
		/// <exception cref="T:System.Web.HttpException">There is no handler for the <see cref="E:System.Web.UI.WebControls.DetailsView.ItemDeleting" /> event.</exception>
		// Token: 0x06002FE0 RID: 12256 RVA: 0x0009D0C8 File Offset: 0x0009B2C8
		protected virtual void OnItemDeleting(DetailsViewDeleteEventArgs e)
		{
			bool isDataBindingAutomatic = base.IsDataBindingAutomatic;
			DetailsViewDeleteEventHandler detailsViewDeleteEventHandler = (DetailsViewDeleteEventHandler)base.Events[DetailsView.EventItemDeleting];
			if (detailsViewDeleteEventHandler != null)
			{
				detailsViewDeleteEventHandler(this, e);
				return;
			}
			if (!isDataBindingAutomatic && !e.Cancel)
			{
				throw new HttpException(SR.GetString("DetailsView_UnhandledEvent", new object[] { this.ID, "ItemDeleting" }));
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DetailsView.ItemInserted" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DetailsViewInsertedEventArgs" /> that contains the event data.</param>
		// Token: 0x06002FE1 RID: 12257 RVA: 0x0009D130 File Offset: 0x0009B330
		protected virtual void OnItemInserted(DetailsViewInsertedEventArgs e)
		{
			DetailsViewInsertedEventHandler detailsViewInsertedEventHandler = (DetailsViewInsertedEventHandler)base.Events[DetailsView.EventItemInserted];
			if (detailsViewInsertedEventHandler != null)
			{
				detailsViewInsertedEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DetailsView.ItemInserting" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DetailsViewInsertEventArgs" /> that contains the event data.</param>
		/// <exception cref="T:System.Web.HttpException">There is no handler for the <see cref="E:System.Web.UI.WebControls.DetailsView.ItemInserting" /> event.</exception>
		// Token: 0x06002FE2 RID: 12258 RVA: 0x0009D160 File Offset: 0x0009B360
		protected virtual void OnItemInserting(DetailsViewInsertEventArgs e)
		{
			bool isDataBindingAutomatic = base.IsDataBindingAutomatic;
			DetailsViewInsertEventHandler detailsViewInsertEventHandler = (DetailsViewInsertEventHandler)base.Events[DetailsView.EventItemInserting];
			if (detailsViewInsertEventHandler != null)
			{
				detailsViewInsertEventHandler(this, e);
				return;
			}
			if (!isDataBindingAutomatic && !e.Cancel)
			{
				throw new HttpException(SR.GetString("DetailsView_UnhandledEvent", new object[] { this.ID, "ItemInserting" }));
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DetailsView.ItemUpdated" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DetailsViewUpdatedEventArgs" /> that contains the event data.</param>
		// Token: 0x06002FE3 RID: 12259 RVA: 0x0009D1C8 File Offset: 0x0009B3C8
		protected virtual void OnItemUpdated(DetailsViewUpdatedEventArgs e)
		{
			DetailsViewUpdatedEventHandler detailsViewUpdatedEventHandler = (DetailsViewUpdatedEventHandler)base.Events[DetailsView.EventItemUpdated];
			if (detailsViewUpdatedEventHandler != null)
			{
				detailsViewUpdatedEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DetailsView.ItemUpdating" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DetailsViewUpdateEventArgs" /> that contains the event data.</param>
		/// <exception cref="T:System.Web.HttpException">There is no handler for the <see cref="E:System.Web.UI.WebControls.DetailsView.ItemUpdating" /> event.</exception>
		// Token: 0x06002FE4 RID: 12260 RVA: 0x0009D1F8 File Offset: 0x0009B3F8
		protected virtual void OnItemUpdating(DetailsViewUpdateEventArgs e)
		{
			bool isDataBindingAutomatic = base.IsDataBindingAutomatic;
			DetailsViewUpdateEventHandler detailsViewUpdateEventHandler = (DetailsViewUpdateEventHandler)base.Events[DetailsView.EventItemUpdating];
			if (detailsViewUpdateEventHandler != null)
			{
				detailsViewUpdateEventHandler(this, e);
				return;
			}
			if (!isDataBindingAutomatic && !e.Cancel)
			{
				throw new HttpException(SR.GetString("DetailsView_UnhandledEvent", new object[] { this.ID, "ItemUpdating" }));
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DetailsView.ModeChanged" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06002FE5 RID: 12261 RVA: 0x0009D260 File Offset: 0x0009B460
		protected virtual void OnModeChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[DetailsView.EventModeChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DetailsView.ModeChanging" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DetailsViewModeEventArgs" /> that contains the event data. </param>
		/// <exception cref="T:System.Web.HttpException">There is no handler for the <see cref="E:System.Web.UI.WebControls.DetailsView.ModeChanging" /> event.</exception>
		// Token: 0x06002FE6 RID: 12262 RVA: 0x0009D290 File Offset: 0x0009B490
		protected virtual void OnModeChanging(DetailsViewModeEventArgs e)
		{
			bool isDataBindingAutomatic = base.IsDataBindingAutomatic;
			DetailsViewModeEventHandler detailsViewModeEventHandler = (DetailsViewModeEventHandler)base.Events[DetailsView.EventModeChanging];
			if (detailsViewModeEventHandler != null)
			{
				detailsViewModeEventHandler(this, e);
				return;
			}
			if (!isDataBindingAutomatic && !e.Cancel)
			{
				throw new HttpException(SR.GetString("DetailsView_UnhandledEvent", new object[] { this.ID, "ModeChanging" }));
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DetailsView.PageIndexChanged" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06002FE7 RID: 12263 RVA: 0x0009D2F8 File Offset: 0x0009B4F8
		protected virtual void OnPageIndexChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[DetailsView.EventPageIndexChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DetailsView.PageIndexChanging" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DetailsViewPageEventArgs" /> that contains the event data.</param>
		/// <exception cref="T:System.Web.HttpException">This method is called when the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control is not bound to a data source control, the paging operation was not canceled, and an event handler is not registered for the event.</exception>
		// Token: 0x06002FE8 RID: 12264 RVA: 0x0009D328 File Offset: 0x0009B528
		protected virtual void OnPageIndexChanging(DetailsViewPageEventArgs e)
		{
			bool isDataBindingAutomatic = base.IsDataBindingAutomatic;
			DetailsViewPageEventHandler detailsViewPageEventHandler = (DetailsViewPageEventHandler)base.Events[DetailsView.EventPageIndexChanging];
			if (detailsViewPageEventHandler != null)
			{
				detailsViewPageEventHandler(this, e);
				return;
			}
			if (!isDataBindingAutomatic && !e.Cancel)
			{
				throw new HttpException(SR.GetString("DetailsView_UnhandledEvent", new object[] { this.ID, "PageIndexChanging" }));
			}
		}

		/// <summary>Sets the initialized state of the data-bound control before the control is loaded.</summary>
		/// <param name="sender">The <see cref="T:System.Web.UI.Page" /> that raised the event.</param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06002FE9 RID: 12265 RVA: 0x0009D390 File Offset: 0x0009B590
		protected override void OnPagePreLoad(object sender, EventArgs e)
		{
			if (this.Page != null && !this.Page.IsCallback && this.Page.RequestValueCollection != null)
			{
				string text = "__dv" + this.ClientID + "__hidden";
				string text2 = this.Page.RequestValueCollection[text];
				if (!string.IsNullOrEmpty(text2) && this.ParseHiddenFieldState(text2))
				{
					base.RequiresDataBinding = true;
				}
			}
			base.OnPagePreLoad(sender, e);
		}

		// Token: 0x06002FEA RID: 12266 RVA: 0x0009CFBE File Offset: 0x0009B1BE
		private void OnPagerPropertyChanged(object sender, EventArgs e)
		{
			if (base.Initialized)
			{
				base.RequiresDataBinding = true;
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06002FEB RID: 12267 RVA: 0x0009D408 File Offset: 0x0009B608
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.DetermineRenderClientScript() && this.Page != null)
			{
				string text = "__dv" + this.ClientID;
				ClientScriptManager clientScript = this.Page.ClientScript;
				clientScript.RegisterClientScriptResource(typeof(DetailsView), "DetailsView.js");
				string callbackEventReference = clientScript.GetCallbackEventReference(this, text + ".getHiddenFieldContents(arg)", "DetailsView_OnCallback", text);
				string text2 = text + "__hidden";
				clientScript.RegisterHiddenField(text2, string.Empty);
				string text3 = string.Format(CultureInfo.InvariantCulture, "\r\nvar {0} = new DetailsView();\r\n{0}.stateField = document.getElementById('{1}');\r\n{0}.panelElement = document.getElementById('{0}__div');\r\n{0}.pageIndex = {3};\r\n{0}.setStateField();\r\n{0}.callback = function(arg) {{\r\n    {2};\r\n}};", new object[] { text, text2, callbackEventReference, this.PageIndex });
				clientScript.RegisterStartupScript(typeof(DetailsView), text, text3, true);
			}
		}

		// Token: 0x06002FEC RID: 12268 RVA: 0x0009D4DA File Offset: 0x0009B6DA
		private bool PageIsValidAfterModelException()
		{
			if (this._modelValidationGroup == null)
			{
				return true;
			}
			this.Page.Validate(this._modelValidationGroup);
			return this.Page.IsValid;
		}

		// Token: 0x06002FED RID: 12269 RVA: 0x0009D504 File Offset: 0x0009B704
		private bool ParseHiddenFieldState(string state)
		{
			string[] array = state.Split(new char[] { '|' });
			return array.Length == 2 && this.LoadHiddenFieldState(array[0], array[1]);
		}

		/// <summary>Binds the specified data source to the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <param name="data">An <see cref="T:System.Collections.IEnumerable" /> that represents the data source.</param>
		// Token: 0x06002FEE RID: 12270 RVA: 0x0009D537 File Offset: 0x0009B737
		protected internal override void PerformDataBinding(IEnumerable data)
		{
			base.PerformDataBinding(data);
			if (base.IsDataBindingAutomatic && this.Mode == DetailsViewMode.Edit && base.IsViewStateEnabled)
			{
				this.BoundFieldValues.Clear();
				this.ExtractRowValues(this.BoundFieldValues, true, false);
			}
		}

		/// <summary>Sets up the control hierarchy of the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		// Token: 0x06002FEF RID: 12271 RVA: 0x0009D574 File Offset: 0x0009B774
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
				table.GridLines = GridLines.Both;
				table.CellSpacing = 0;
			}
			table.Caption = this.Caption;
			table.CaptionAlign = this.CaptionAlign;
			Style style = new TableItemStyle();
			style.CopyFrom(this._rowStyle);
			if (this._alternatingRowStyle != null)
			{
				style = new TableItemStyle();
				style.CopyFrom(this._alternatingRowStyle);
			}
			TableRowCollection rows = table.Rows;
			foreach (object obj in rows)
			{
				DetailsViewRow detailsViewRow = (DetailsViewRow)obj;
				Style style2 = new TableItemStyle();
				DataControlRowState rowState = detailsViewRow.RowState;
				DataControlRowType rowType = detailsViewRow.RowType;
				DataControlFieldCell dataControlFieldCell = detailsViewRow.Cells[0] as DataControlFieldCell;
				DataControlField dataControlField = null;
				if (dataControlFieldCell != null)
				{
					dataControlField = dataControlFieldCell.ContainingField;
				}
				switch (rowType)
				{
				case DataControlRowType.Header:
					style2 = this._headerStyle;
					break;
				case DataControlRowType.Footer:
					style2 = this._footerStyle;
					break;
				case DataControlRowType.DataRow:
					style2.CopyFrom(this._rowStyle);
					if ((rowState & DataControlRowState.Alternate) != DataControlRowState.Normal)
					{
						style2.CopyFrom(style);
					}
					if (dataControlField is ButtonFieldBase)
					{
						style2.CopyFrom(this._commandRowStyle);
					}
					else
					{
						if ((rowState & DataControlRowState.Edit) != DataControlRowState.Normal)
						{
							style2.CopyFrom(this._editRowStyle);
						}
						if ((rowState & DataControlRowState.Insert) != DataControlRowState.Normal)
						{
							if (this._insertRowStyle != null)
							{
								style2.CopyFrom(this._insertRowStyle);
							}
							else
							{
								style2.CopyFrom(this._editRowStyle);
							}
						}
					}
					break;
				case DataControlRowType.Pager:
					style2 = this._pagerStyle;
					break;
				case DataControlRowType.EmptyDataRow:
					style2 = this._emptyDataRowStyle;
					break;
				}
				if (style2 != null && detailsViewRow.Visible)
				{
					detailsViewRow.MergeStyle(style2);
				}
				if (rowType == DataControlRowType.DataRow && dataControlField != null)
				{
					if (!dataControlField.Visible || (this.Mode == DetailsViewMode.Insert && !dataControlField.InsertVisible))
					{
						detailsViewRow.Visible = false;
					}
					else
					{
						int num = 0;
						if (dataControlFieldCell != null && dataControlFieldCell.ContainingField.ShowHeader)
						{
							dataControlFieldCell.MergeStyle(dataControlField.HeaderStyleInternal);
							dataControlFieldCell.MergeStyle(this._fieldHeaderStyle);
							num = 1;
						}
						DataControlFieldCell dataControlFieldCell2 = detailsViewRow.Cells[num] as DataControlFieldCell;
						if (dataControlFieldCell2 != null)
						{
							dataControlFieldCell2.MergeStyle(dataControlField.ItemStyleInternal);
						}
						foreach (object obj2 in dataControlFieldCell2.Controls)
						{
							Control control = (Control)obj2;
							WebControl webControl = control as WebControl;
							Style controlStyleInternal = dataControlField.ControlStyleInternal;
							if (webControl != null && controlStyleInternal != null && !controlStyleInternal.IsEmpty)
							{
								webControl.ControlStyle.CopyFrom(controlStyleInternal);
							}
						}
					}
				}
			}
		}

		/// <summary>Creates the arguments for the callback handler in the <see cref="Overload:System.Web.UI.ClientScriptManager.GetCallbackEventReference" /> method.</summary>
		/// <param name="eventArgument">The argument to pass to the event handler.</param>
		// Token: 0x06002FF0 RID: 12272 RVA: 0x0009D8A0 File Offset: 0x0009BAA0
		protected virtual void RaiseCallbackEvent(string eventArgument)
		{
			string[] array = eventArgument.Split(new char[] { '|' });
			base.ValidateEvent(this.UniqueID, string.Concat(new string[]
			{
				"\"",
				array[0],
				"|",
				array[1],
				"\""
			}));
			this.LoadHiddenFieldState(array[2], array[3]);
			int num = int.Parse(array[0], CultureInfo.InvariantCulture);
			this._pageIndex = num;
			this.DataBind();
		}

		/// <summary>Raises the appropriate events for the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control when it posts back to the server.</summary>
		/// <param name="eventArgument">The event argument from which to create a <see cref="T:System.Web.UI.WebControls.CommandEventArgs" /> for the event or events that are raised.</param>
		// Token: 0x06002FF1 RID: 12273 RVA: 0x0009D924 File Offset: 0x0009BB24
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			base.ValidateEvent(this.UniqueID, eventArgument);
			int num = eventArgument.IndexOf('$');
			if (num < 0)
			{
				return;
			}
			CommandEventArgs e = new CommandEventArgs(eventArgument.Substring(0, num), eventArgument.Substring(num + 1));
			DetailsViewCommandEventArgs e2 = new DetailsViewCommandEventArgs(this, e);
			this.HandleEvent(e2, false, string.Empty);
		}

		/// <summary>Displays the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control on the client using the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the output stream to render on the client.</param>
		// Token: 0x06002FF2 RID: 12274 RVA: 0x0009D979 File Offset: 0x0009BB79
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.Render(writer, !base.DesignMode);
		}

		// Token: 0x06002FF3 RID: 12275 RVA: 0x0009D98C File Offset: 0x0009BB8C
		private void Render(HtmlTextWriter writer, bool renderPanel)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			this.PrepareControlHierarchy();
			if (renderPanel)
			{
				if (this.DetermineRenderClientScript())
				{
					string clientID = this.ClientID;
					if (clientID == null)
					{
						throw new HttpException(SR.GetString("DetailsView_MustBeParented"));
					}
					StringBuilder stringBuilder = new StringBuilder("__dv", 9 + clientID.Length);
					stringBuilder.Append(clientID);
					stringBuilder.Append("__div");
					writer.AddAttribute(HtmlTextWriterAttribute.Id, stringBuilder.ToString(), true);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
			}
			this.RenderContents(writer);
			if (renderPanel)
			{
				writer.RenderEndTag();
			}
		}

		// Token: 0x06002FF4 RID: 12276 RVA: 0x0009DA27 File Offset: 0x0009BC27
		private void RenderTableContents(HtmlTextWriter writer)
		{
			this.Render(writer, false);
		}

		// Token: 0x06002FF5 RID: 12277 RVA: 0x0009DA31 File Offset: 0x0009BC31
		private void ResetModelValidationGroup(bool causesValidation, string validationGroup)
		{
			this._modelValidationGroup = null;
			if (causesValidation && this.Page != null)
			{
				this.Page.Validate(validationGroup);
				if (this.EnableModelValidation)
				{
					this._modelValidationGroup = validationGroup;
				}
			}
		}

		/// <summary>Saves the state of the properties in the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control that need to be persisted, even when the <see cref="P:System.Web.UI.Control.EnableViewState" /> property is set to <see langword="false" />.</summary>
		/// <returns>Returns the server control's current view state. If there is no view state associated with the control, this method returns <see langword="null" />.</returns>
		// Token: 0x06002FF6 RID: 12278 RVA: 0x0009DA60 File Offset: 0x0009BC60
		protected internal override object SaveControlState()
		{
			object obj = base.SaveControlState();
			if (obj != null || this._pageIndex != 0 || this._mode != this._defaultMode || this._defaultMode != DetailsViewMode.ReadOnly || (this._dataKeyNames != null && this._dataKeyNames.Length != 0) || (this._keyTable != null && this._keyTable.Count > 0) || this._pageCount != 0)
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
				if (this._defaultMode != DetailsViewMode.ReadOnly)
				{
					obj4 = (int)this._defaultMode;
				}
				if (this._mode != this._defaultMode && this._modeSet)
				{
					obj3 = (int)this._mode;
				}
				if (this._dataKeyNames != null && this._dataKeyNames.Length != 0)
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

		/// <summary>Saves the current view state of the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <returns>An <see cref="T:System.Object" /> that contains the saved state of the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x06002FF7 RID: 12279 RVA: 0x0009DB94 File Offset: 0x0009BD94
		protected override object SaveViewState()
		{
			object obj = base.SaveViewState();
			object obj2 = ((this._pagerStyle != null) ? ((IStateManager)this._pagerStyle).SaveViewState() : null);
			object obj3 = ((this._headerStyle != null) ? ((IStateManager)this._headerStyle).SaveViewState() : null);
			object obj4 = ((this._footerStyle != null) ? ((IStateManager)this._footerStyle).SaveViewState() : null);
			object obj5 = ((this._rowStyle != null) ? ((IStateManager)this._rowStyle).SaveViewState() : null);
			object obj6 = ((this._alternatingRowStyle != null) ? ((IStateManager)this._alternatingRowStyle).SaveViewState() : null);
			object obj7 = ((this._commandRowStyle != null) ? ((IStateManager)this._commandRowStyle).SaveViewState() : null);
			object obj8 = ((this._editRowStyle != null) ? ((IStateManager)this._editRowStyle).SaveViewState() : null);
			object obj9 = ((this._insertRowStyle != null) ? ((IStateManager)this._insertRowStyle).SaveViewState() : null);
			object obj10 = ((this._fieldHeaderStyle != null) ? ((IStateManager)this._fieldHeaderStyle).SaveViewState() : null);
			object obj11 = ((this._fieldCollection != null) ? ((IStateManager)this._fieldCollection).SaveViewState() : null);
			object obj12 = ((this._boundFieldValues != null) ? OrderedDictionaryStateHelper.SaveViewState(this._boundFieldValues) : null);
			object obj13 = ((this._pagerSettings != null) ? ((IStateManager)this._pagerSettings).SaveViewState() : null);
			object obj14 = (base.ControlStyleCreated ? ((IStateManager)base.ControlStyle).SaveViewState() : null);
			return new object[]
			{
				obj,
				obj2,
				obj3,
				obj4,
				obj5,
				obj6,
				obj7,
				obj8,
				obj9,
				obj10,
				obj11,
				obj12,
				obj13,
				obj14,
				(this.RowsGeneratorInternal is IStateManager) ? ((IStateManager)this.RowsGeneratorInternal).SaveViewState() : null
			};
		}

		/// <summary>Sets the index of the currently displayed page in the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <param name="index">The index value to set.</param>
		// Token: 0x06002FF8 RID: 12280 RVA: 0x0009DD62 File Offset: 0x0009BF62
		public void SetPageIndex(int index)
		{
			this.HandlePage(index);
		}

		// Token: 0x06002FF9 RID: 12281 RVA: 0x0009DD6B File Offset: 0x0009BF6B
		private void SelectCallback(IEnumerable data)
		{
			throw new HttpException(SR.GetString("DataBoundControl_DataSourceDoesntSupportPaging"));
		}

		/// <summary>Marks the starting point to begin tracking and saving view-state changes to the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		// Token: 0x06002FFA RID: 12282 RVA: 0x0009DD7C File Offset: 0x0009BF7C
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this._fieldCollection != null)
			{
				((IStateManager)this._fieldCollection).TrackViewState();
			}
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
			if (this._alternatingRowStyle != null)
			{
				((IStateManager)this._alternatingRowStyle).TrackViewState();
			}
			if (this._commandRowStyle != null)
			{
				((IStateManager)this._commandRowStyle).TrackViewState();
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

		/// <summary>Updates the current record in the data source.</summary>
		/// <param name="causesValidation">
		///       <see langword="true" /> to perform page validation when the method is called; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.Web.HttpException">This method is called when the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control is not in edit mode.- or -The <see cref="T:System.Web.UI.DataSourceView" /> associated with the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control is <see langword="null" />.</exception>
		// Token: 0x06002FFB RID: 12283 RVA: 0x0009DE60 File Offset: 0x0009C060
		public virtual void UpdateItem(bool causesValidation)
		{
			this.ResetModelValidationGroup(causesValidation, string.Empty);
			this.HandleUpdate(string.Empty, causesValidation);
		}

		// Token: 0x06002FFC RID: 12284 RVA: 0x0009DE7C File Offset: 0x0009C07C
		internal override void UpdateModelDataSourceProperties(ModelDataSource modelDataSource)
		{
			string text = ((this.DataKeyNamesInternal.Length != 0) ? this.DataKeyNamesInternal[0] : "");
			modelDataSource.UpdateProperties(this.ItemType, this.SelectMethod, this.UpdateMethod, this.InsertMethod, this.DeleteMethod, text);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IPostBackEventHandler.RaisePostBackEvent(System.String)" />.</summary>
		/// <param name="eventArgument">A string that represents an optional event argument to pass to the event handler. </param>
		// Token: 0x06002FFD RID: 12285 RVA: 0x0009DEC7 File Offset: 0x0009C0C7
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.WebControls.IPostBackContainer.GetPostBackOptions(System.Web.UI.WebControls.IButtonControl)" />.</summary>
		/// <param name="buttonControl">The control generating the client-side postback event.</param>
		/// <returns>A <see cref="T:System.Web.UI.PostBackOptions" /> with the information required for <see cref="Overload:System.Web.UI.Page.GetPostBackEventReference" /> to construct a valid script that, when executed on the client, initiates a client postback. </returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="buttonControl" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///         <paramref name="buttonControl" /> causes validation in the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control and attempts to use the same <see cref="T:System.Web.UI.WebControls.DetailsView" /> control as a postback target.</exception>
		// Token: 0x06002FFE RID: 12286 RVA: 0x0009DED0 File Offset: 0x0009C0D0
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

		/// <summary>Creates the callback script for the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</summary>
		/// <param name="buttonControl">The button control that posted the page back to the server.</param>
		/// <param name="argument">The argument for the callback event.</param>
		/// <returns>The callback script for the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x06002FFF RID: 12287 RVA: 0x0009DF45 File Offset: 0x0009C145
		string ICallbackContainer.GetCallbackScript(IButtonControl buttonControl, string argument)
		{
			return this.GetCallbackScript(buttonControl, argument);
		}

		/// <summary>Raises the callback event using the specified arguments.</summary>
		/// <param name="eventArgument">The event arguments.</param>
		// Token: 0x06003000 RID: 12288 RVA: 0x0009DF4F File Offset: 0x0009C14F
		void ICallbackEventHandler.RaiseCallbackEvent(string eventArgument)
		{
			this.RaiseCallbackEvent(eventArgument);
		}

		/// <summary>See the method <see cref="M:System.Web.UI.WebControls.DetailsView.GetCallbackResult" />.</summary>
		/// <returns>The results of the callback.</returns>
		// Token: 0x06003001 RID: 12289 RVA: 0x0009DF58 File Offset: 0x0009C158
		string ICallbackEventHandler.GetCallbackResult()
		{
			return this.GetCallbackResult();
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.WebControls.DetailsView.DataItemIndex" />.</summary>
		/// <returns>Returns the <see cref="P:System.Web.UI.WebControls.DetailsView.DataItemIndex" /> value.</returns>
		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x06003002 RID: 12290 RVA: 0x0009DF60 File Offset: 0x0009C160
		int IDataItemContainer.DataItemIndex
		{
			get
			{
				return this.DataItemIndex;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.IDataItemContainer.DisplayIndex" />.</summary>
		/// <returns>Returns <see langword="0" />.</returns>
		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x06003003 RID: 12291 RVA: 0x00007722 File Offset: 0x00005922
		int IDataItemContainer.DisplayIndex
		{
			get
			{
				return 0;
			}
		}

		/// <summary>For a description of this property, see <see cref="P:System.Web.UI.WebControls.IDataBoundItemControl.DataKey" />.</summary>
		/// <returns>An object that represents the data-key value of the row in the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x06003004 RID: 12292 RVA: 0x0009DF68 File Offset: 0x0009C168
		DataKey IDataBoundItemControl.DataKey
		{
			get
			{
				return this.DataKey;
			}
		}

		/// <summary>For a description of this property, see <see cref="P:System.Web.UI.WebControls.IDataBoundItemControl.Mode" />.</summary>
		/// <returns>The current mode of the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control.</returns>
		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x06003005 RID: 12293 RVA: 0x0009DF70 File Offset: 0x0009C170
		DataBoundControlMode IDataBoundItemControl.Mode
		{
			get
			{
				switch (this.Mode)
				{
				case DetailsViewMode.ReadOnly:
					return DataBoundControlMode.ReadOnly;
				case DetailsViewMode.Edit:
					return DataBoundControlMode.Edit;
				case DetailsViewMode.Insert:
					return DataBoundControlMode.Insert;
				default:
					return DataBoundControlMode.ReadOnly;
				}
			}
		}

		/// <summary>For a description of this property, see <see cref="P:System.Web.UI.WebControls.IDataBoundControl.DataSourceID" />.</summary>
		/// <returns>The ID of the data source control that contains the list of data items that the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control retrieves. </returns>
		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x06003006 RID: 12294 RVA: 0x0009DF9F File Offset: 0x0009C19F
		// (set) Token: 0x06003007 RID: 12295 RVA: 0x0009DFA7 File Offset: 0x0009C1A7
		string IDataBoundControl.DataSourceID
		{
			get
			{
				return this.DataSourceID;
			}
			set
			{
				this.DataSourceID = value;
			}
		}

		/// <summary>For a description of this property, see <see cref="P:System.Web.UI.WebControls.IDataBoundControl.DataSourceObject" />.</summary>
		/// <returns>An object that contains the list of data items that the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control retrieves.</returns>
		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x06003008 RID: 12296 RVA: 0x0009DFB0 File Offset: 0x0009C1B0
		IDataSource IDataBoundControl.DataSourceObject
		{
			get
			{
				return base.DataSourceObject;
			}
		}

		/// <summary>For a description of this property, see <see cref="P:System.Web.UI.WebControls.IDataBoundControl.DataSource" />.</summary>
		/// <returns>An object that represents the data source from which the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control retrieves its data. The default is <see langword="null" />.</returns>
		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x06003009 RID: 12297 RVA: 0x0009DFB8 File Offset: 0x0009C1B8
		// (set) Token: 0x0600300A RID: 12298 RVA: 0x0009DFC0 File Offset: 0x0009C1C0
		object IDataBoundControl.DataSource
		{
			get
			{
				return this.DataSource;
			}
			set
			{
				this.DataSource = value;
			}
		}

		/// <summary>For a description of this property, see <see cref="P:System.Web.UI.WebControls.IDataBoundControl.DataKeyNames" />.</summary>
		/// <returns>An array that contains the names of the primary-key fields of the items that are displayed in a data-bound control.</returns>
		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x0600300B RID: 12299 RVA: 0x0009DFC9 File Offset: 0x0009C1C9
		// (set) Token: 0x0600300C RID: 12300 RVA: 0x0009DFD1 File Offset: 0x0009C1D1
		string[] IDataBoundControl.DataKeyNames
		{
			get
			{
				return this.DataKeyNames;
			}
			set
			{
				this.DataKeyNames = value;
			}
		}

		/// <summary>For a description of this property, see <see cref="P:System.Web.UI.WebControls.IDataBoundControl.DataMember" />.</summary>
		/// <returns>The name of the list of data that the <see cref="T:System.Web.UI.WebControls.DetailsView" /> control binds to. </returns>
		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x0600300D RID: 12301 RVA: 0x0009DFDA File Offset: 0x0009C1DA
		// (set) Token: 0x0600300E RID: 12302 RVA: 0x0009DFE2 File Offset: 0x0009C1E2
		string IDataBoundControl.DataMember
		{
			get
			{
				return this.DataMember;
			}
			set
			{
				this.DataMember = value;
			}
		}

		/// <summary>For a description of this property, see <see cref="P:System.Web.UI.WebControls.IFieldControl.FieldsGenerator" />. </summary>
		/// <returns>The control that automatically generates the columns for a <see cref="T:System.Web.UI.WebControls.DetailsView" /> control. </returns>
		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x0600300F RID: 12303 RVA: 0x0009DFEB File Offset: 0x0009C1EB
		// (set) Token: 0x06003010 RID: 12304 RVA: 0x0009DFF3 File Offset: 0x0009C1F3
		IAutoFieldGenerator IFieldControl.FieldsGenerator
		{
			get
			{
				return this.RowsGenerator;
			}
			set
			{
				this.RowsGenerator = value;
			}
		}

		// Token: 0x0400202F RID: 8239
		private static readonly object EventItemCommand = new object();

		// Token: 0x04002030 RID: 8240
		private static readonly object EventItemCreated = new object();

		// Token: 0x04002031 RID: 8241
		private static readonly object EventItemDeleted = new object();

		// Token: 0x04002032 RID: 8242
		private static readonly object EventItemDeleting = new object();

		// Token: 0x04002033 RID: 8243
		private static readonly object EventItemInserting = new object();

		// Token: 0x04002034 RID: 8244
		private static readonly object EventItemInserted = new object();

		// Token: 0x04002035 RID: 8245
		private static readonly object EventItemUpdating = new object();

		// Token: 0x04002036 RID: 8246
		private static readonly object EventItemUpdated = new object();

		// Token: 0x04002037 RID: 8247
		private static readonly object EventModeChanged = new object();

		// Token: 0x04002038 RID: 8248
		private static readonly object EventModeChanging = new object();

		// Token: 0x04002039 RID: 8249
		private static readonly object EventPageIndexChanged = new object();

		// Token: 0x0400203A RID: 8250
		private static readonly object EventPageIndexChanging = new object();

		// Token: 0x0400203B RID: 8251
		private ITemplate _headerTemplate;

		// Token: 0x0400203C RID: 8252
		private ITemplate _footerTemplate;

		// Token: 0x0400203D RID: 8253
		private ITemplate _pagerTemplate;

		// Token: 0x0400203E RID: 8254
		private ITemplate _emptyDataTemplate;

		// Token: 0x0400203F RID: 8255
		private TableItemStyle _rowStyle;

		// Token: 0x04002040 RID: 8256
		private TableItemStyle _headerStyle;

		// Token: 0x04002041 RID: 8257
		private TableItemStyle _footerStyle;

		// Token: 0x04002042 RID: 8258
		private TableItemStyle _editRowStyle;

		// Token: 0x04002043 RID: 8259
		private TableItemStyle _alternatingRowStyle;

		// Token: 0x04002044 RID: 8260
		private TableItemStyle _commandRowStyle;

		// Token: 0x04002045 RID: 8261
		private TableItemStyle _insertRowStyle;

		// Token: 0x04002046 RID: 8262
		private TableItemStyle _emptyDataRowStyle;

		// Token: 0x04002047 RID: 8263
		private TableItemStyle _fieldHeaderStyle;

		// Token: 0x04002048 RID: 8264
		private DetailsViewRow _bottomPagerRow;

		// Token: 0x04002049 RID: 8265
		private DetailsViewRow _footerRow;

		// Token: 0x0400204A RID: 8266
		private DetailsViewRow _headerRow;

		// Token: 0x0400204B RID: 8267
		private DetailsViewRow _topPagerRow;

		// Token: 0x0400204C RID: 8268
		private TableItemStyle _pagerStyle;

		// Token: 0x0400204D RID: 8269
		private PagerSettings _pagerSettings;

		// Token: 0x0400204E RID: 8270
		private ArrayList _rowsArray;

		// Token: 0x0400204F RID: 8271
		private DataControlFieldCollection _fieldCollection;

		// Token: 0x04002050 RID: 8272
		private DetailsViewRowCollection _rowsCollection;

		// Token: 0x04002051 RID: 8273
		private int _pageCount;

		// Token: 0x04002052 RID: 8274
		private object _dataItem;

		// Token: 0x04002053 RID: 8275
		private int _dataItemIndex;

		// Token: 0x04002054 RID: 8276
		private OrderedDictionary _boundFieldValues;

		// Token: 0x04002055 RID: 8277
		private DataKey _dataKey;

		// Token: 0x04002056 RID: 8278
		private OrderedDictionary _keyTable;

		// Token: 0x04002057 RID: 8279
		private string[] _dataKeyNames;

		// Token: 0x04002058 RID: 8280
		private int _pageIndex;

		// Token: 0x04002059 RID: 8281
		private DetailsViewMode _defaultMode;

		// Token: 0x0400205A RID: 8282
		private DetailsViewMode _mode;

		// Token: 0x0400205B RID: 8283
		private bool _modeSet;

		// Token: 0x0400205C RID: 8284
		private bool _useServerPaging;

		// Token: 0x0400205D RID: 8285
		private string _modelValidationGroup;

		// Token: 0x0400205E RID: 8286
		private bool _renderClientScript;

		// Token: 0x0400205F RID: 8287
		private bool _renderClientScriptValid;

		// Token: 0x04002060 RID: 8288
		private IAutoFieldGenerator _rowsGenerator;

		// Token: 0x04002061 RID: 8289
		private DetailsViewRowsGenerator _defaultRowsGenerator = new DetailsViewRowsGenerator();

		// Token: 0x04002062 RID: 8290
		private IOrderedDictionary _deleteKeys;

		// Token: 0x04002063 RID: 8291
		private IOrderedDictionary _deleteValues;

		// Token: 0x04002064 RID: 8292
		private IOrderedDictionary _insertValues;

		// Token: 0x04002065 RID: 8293
		private IOrderedDictionary _updateKeys;

		// Token: 0x04002066 RID: 8294
		private IOrderedDictionary _updateOldValues;

		// Token: 0x04002067 RID: 8295
		private IOrderedDictionary _updateNewValues;

		// Token: 0x04002068 RID: 8296
		private const string startupScriptFormat = "\r\nvar {0} = new DetailsView();\r\n{0}.stateField = document.getElementById('{1}');\r\n{0}.panelElement = document.getElementById('{0}__div');\r\n{0}.pageIndex = {3};\r\n{0}.setStateField();\r\n{0}.callback = function(arg) {{\r\n    {2};\r\n}};";
	}
}
