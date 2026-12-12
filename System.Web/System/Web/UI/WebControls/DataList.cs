using System;
using System.Collections;
using System.ComponentModel;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>A data bound list control that displays items using templates.</summary>
	// Token: 0x020003CB RID: 971
	[ControlValueProperty("SelectedValue")]
	[Editor("System.Web.UI.Design.WebControls.DataListComponentEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(ComponentEditor))]
	[Designer("System.Web.UI.Design.WebControls.DataListDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class DataList : BaseDataList, INamingContainer, IRepeatInfoUser, IWizardSideBarListControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DataList" /> class.</summary>
		// Token: 0x06002EB3 RID: 11955 RVA: 0x00098A6D File Offset: 0x00096C6D
		public DataList()
		{
			this.offset = 0;
			this.visibleItemCount = -1;
		}

		/// <summary>Gets the style properties for alternating items in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that represents the style properties for alternating items in the <see cref="T:System.Web.UI.WebControls.DataList" /> control. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object.</returns>
		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x06002EB4 RID: 11956 RVA: 0x00098A8A File Offset: 0x00096C8A
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("DataList_AlternatingItemStyle")]
		public virtual TableItemStyle AlternatingItemStyle
		{
			get
			{
				if (this.alternatingItemStyle == null)
				{
					this.alternatingItemStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.alternatingItemStyle).TrackViewState();
					}
				}
				return this.alternatingItemStyle;
			}
		}

		/// <summary>Gets or sets the template for alternating items in the <see cref="T:System.Web.UI.WebControls.DataList" />.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" /> object that contains the template for alternating items in the <see cref="T:System.Web.UI.WebControls.DataList" /> control. The default value is <see langword="null" />.</returns>
		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x06002EB5 RID: 11957 RVA: 0x00098AB8 File Offset: 0x00096CB8
		// (set) Token: 0x06002EB6 RID: 11958 RVA: 0x00098AC0 File Offset: 0x00096CC0
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DataListItem))]
		[WebSysDescription("DataList_AlternatingItemTemplate")]
		public virtual ITemplate AlternatingItemTemplate
		{
			get
			{
				return this.alternatingItemTemplate;
			}
			set
			{
				this.alternatingItemTemplate = value;
			}
		}

		/// <summary>Gets or sets the index number of the selected item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control to edit.</summary>
		/// <returns>The index number of the selected item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control to edit.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The selected value is less than <see langword="0" />.</exception>
		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x06002EB7 RID: 11959 RVA: 0x00098ACC File Offset: 0x00096CCC
		// (set) Token: 0x06002EB8 RID: 11960 RVA: 0x00096199 File Offset: 0x00094399
		[WebCategory("Default")]
		[DefaultValue(-1)]
		[WebSysDescription("DataList_EditItemIndex")]
		public virtual int EditItemIndex
		{
			get
			{
				object obj = this.ViewState["EditItemIndex"];
				if (obj != null)
				{
					return (int)obj;
				}
				return -1;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["EditItemIndex"] = value;
			}
		}

		/// <summary>Gets the style properties for the item selected for editing in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that contains the style properties for the item selected for editing in the <see cref="T:System.Web.UI.WebControls.DataList" /> control. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object.</returns>
		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x06002EB9 RID: 11961 RVA: 0x00098AF5 File Offset: 0x00096CF5
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("DataList_EditItemStyle")]
		public virtual TableItemStyle EditItemStyle
		{
			get
			{
				if (this.editItemStyle == null)
				{
					this.editItemStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.editItemStyle).TrackViewState();
					}
				}
				return this.editItemStyle;
			}
		}

		/// <summary>Gets or sets the template for the item selected for editing in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" /> object that contains the template for the item selected for editing in the <see cref="T:System.Web.UI.WebControls.DataList" /> control. The default value is <see langword="null" />.</returns>
		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x06002EBA RID: 11962 RVA: 0x00098B23 File Offset: 0x00096D23
		// (set) Token: 0x06002EBB RID: 11963 RVA: 0x00098B2B File Offset: 0x00096D2B
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DataListItem))]
		[WebSysDescription("DataList_EditItemTemplate")]
		public virtual ITemplate EditItemTemplate
		{
			get
			{
				return this.editItemTemplate;
			}
			set
			{
				this.editItemTemplate = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the rows of a <see cref="T:System.Web.UI.WebControls.Table" /> control, defined in each template of a <see cref="T:System.Web.UI.WebControls.DataList" /> control, are extracted and displayed.</summary>
		/// <returns>
		///     <see langword="true" /> if the rows of a <see cref="T:System.Web.UI.WebControls.Table" /> control, defined in each template of a <see cref="T:System.Web.UI.WebControls.DataList" /> control, are extracted and displayed; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x06002EBC RID: 11964 RVA: 0x00098B34 File Offset: 0x00096D34
		// (set) Token: 0x06002EBD RID: 11965 RVA: 0x00098B5D File Offset: 0x00096D5D
		[WebCategory("Layout")]
		[DefaultValue(false)]
		[WebSysDescription("DataList_ExtractTemplateRows")]
		public virtual bool ExtractTemplateRows
		{
			get
			{
				object obj = this.ViewState["ExtractTemplateRows"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["ExtractTemplateRows"] = value;
			}
		}

		/// <summary>Gets the style properties for the footer section of the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that contains the style properties for the footer section of the <see cref="T:System.Web.UI.WebControls.DataList" /> control. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object.</returns>
		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x06002EBE RID: 11966 RVA: 0x00098B75 File Offset: 0x00096D75
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("DataControls_FooterStyle")]
		public virtual TableItemStyle FooterStyle
		{
			get
			{
				if (this.footerStyle == null)
				{
					this.footerStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.footerStyle).TrackViewState();
					}
				}
				return this.footerStyle;
			}
		}

		/// <summary>Gets or sets the template for the footer section of the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" /> object that contains the template for the footer section of the <see cref="T:System.Web.UI.WebControls.DataList" /> control. The default value is <see langword="null" />.</returns>
		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x06002EBF RID: 11967 RVA: 0x00098BA3 File Offset: 0x00096DA3
		// (set) Token: 0x06002EC0 RID: 11968 RVA: 0x00098BAB File Offset: 0x00096DAB
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DataListItem))]
		[WebSysDescription("DataList_FooterTemplate")]
		public virtual ITemplate FooterTemplate
		{
			get
			{
				return this.footerTemplate;
			}
			set
			{
				this.footerTemplate = value;
			}
		}

		/// <summary>Gets or sets the grid line style for the <see cref="T:System.Web.UI.WebControls.DataList" /> control when the <see cref="P:System.Web.UI.WebControls.DataList.RepeatLayout" /> property is set to <see langword="RepeatLayout.Table" />.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.GridLines" /> enumeration values. The default value is <see langword="None" />.</returns>
		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x06002EC1 RID: 11969 RVA: 0x00098BB4 File Offset: 0x00096DB4
		// (set) Token: 0x06002EC2 RID: 11970 RVA: 0x00098BD0 File Offset: 0x00096DD0
		[DefaultValue(GridLines.None)]
		public override GridLines GridLines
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
				base.GridLines = value;
			}
		}

		/// <summary>Gets the style properties for the heading section of the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that contains the style properties for the heading section of the <see cref="T:System.Web.UI.WebControls.DataList" /> control. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object.</returns>
		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x06002EC3 RID: 11971 RVA: 0x00098BD9 File Offset: 0x00096DD9
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("DataControls_HeaderStyle")]
		public virtual TableItemStyle HeaderStyle
		{
			get
			{
				if (this.headerStyle == null)
				{
					this.headerStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.headerStyle).TrackViewState();
					}
				}
				return this.headerStyle;
			}
		}

		/// <summary>Gets or sets the template for the heading section of the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" /> that contains the template for the heading section of the <see cref="T:System.Web.UI.WebControls.DataList" /> control. The default value is <see langword="null" />.</returns>
		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x06002EC4 RID: 11972 RVA: 0x00098C07 File Offset: 0x00096E07
		// (set) Token: 0x06002EC5 RID: 11973 RVA: 0x00098C0F File Offset: 0x00096E0F
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DataListItem))]
		[WebSysDescription("DataList_HeaderTemplate")]
		public virtual ITemplate HeaderTemplate
		{
			get
			{
				return this.headerTemplate;
			}
			set
			{
				this.headerTemplate = value;
			}
		}

		/// <summary>Gets a collection of <see cref="T:System.Web.UI.WebControls.DataListItem" /> objects representing the individual items within the control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DataListItemCollection" /> that contains a collection of <see cref="T:System.Web.UI.WebControls.DataListItem" /> objects representing the individual items within the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</returns>
		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x06002EC6 RID: 11974 RVA: 0x00098C18 File Offset: 0x00096E18
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("DataList_Items")]
		public virtual DataListItemCollection Items
		{
			get
			{
				if (this.itemsCollection == null)
				{
					if (this.itemsArray == null)
					{
						this.EnsureChildControls();
					}
					if (this.itemsArray == null)
					{
						this.itemsArray = new ArrayList();
					}
					this.itemsCollection = new DataListItemCollection(this.itemsArray);
				}
				return this.itemsCollection;
			}
		}

		/// <summary>Gets the style properties for the items in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that contains the style properties for the items in the <see cref="T:System.Web.UI.WebControls.DataList" /> control. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object.</returns>
		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x06002EC7 RID: 11975 RVA: 0x00098C65 File Offset: 0x00096E65
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("DataList_ItemStyle")]
		public virtual TableItemStyle ItemStyle
		{
			get
			{
				if (this.itemStyle == null)
				{
					this.itemStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.itemStyle).TrackViewState();
					}
				}
				return this.itemStyle;
			}
		}

		/// <summary>Gets or sets the template for the items in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" /> that contains the template for the items in the <see cref="T:System.Web.UI.WebControls.DataList" /> control. The default value is <see langword="null" />.</returns>
		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x06002EC8 RID: 11976 RVA: 0x00098C93 File Offset: 0x00096E93
		// (set) Token: 0x06002EC9 RID: 11977 RVA: 0x00098C9B File Offset: 0x00096E9B
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DataListItem))]
		[WebSysDescription("DataList_ItemTemplate")]
		public virtual ITemplate ItemTemplate
		{
			get
			{
				return this.itemTemplate;
			}
			set
			{
				this.itemTemplate = value;
			}
		}

		/// <summary>Gets or sets the number of columns to display in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>The number of columns to display in the <see cref="T:System.Web.UI.WebControls.DataList" /> control. The default value is <see langword="0" />, which indicates that the items in the <see cref="T:System.Web.UI.WebControls.DataList" /> control are displayed in a single row or column, based on the value of the <see cref="P:System.Web.UI.WebControls.DataList.RepeatDirection" /> property.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified number of columns is a negative value. </exception>
		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x06002ECA RID: 11978 RVA: 0x00098CA4 File Offset: 0x00096EA4
		// (set) Token: 0x06002ECB RID: 11979 RVA: 0x0008E3E1 File Offset: 0x0008C5E1
		[WebCategory("Layout")]
		[DefaultValue(0)]
		[WebSysDescription("DataList_RepeatColumns")]
		public virtual int RepeatColumns
		{
			get
			{
				object obj = this.ViewState["RepeatColumns"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["RepeatColumns"] = value;
			}
		}

		/// <summary>Gets or sets whether the <see cref="T:System.Web.UI.WebControls.DataList" /> control displays vertically or horizontally.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.RepeatDirection" /> values. The default is <see langword="Vertical" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified value is not one of the <see cref="T:System.Web.UI.WebControls.RepeatDirection" /> values. </exception>
		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x06002ECC RID: 11980 RVA: 0x00098CD0 File Offset: 0x00096ED0
		// (set) Token: 0x06002ECD RID: 11981 RVA: 0x0008E431 File Offset: 0x0008C631
		[WebCategory("Layout")]
		[DefaultValue(RepeatDirection.Vertical)]
		[WebSysDescription("Item_RepeatDirection")]
		public virtual RepeatDirection RepeatDirection
		{
			get
			{
				object obj = this.ViewState["RepeatDirection"];
				if (obj != null)
				{
					return (RepeatDirection)obj;
				}
				return RepeatDirection.Vertical;
			}
			set
			{
				if (value < RepeatDirection.Horizontal || value > RepeatDirection.Vertical)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["RepeatDirection"] = value;
			}
		}

		/// <summary>Gets or sets whether the control is displayed in a table or flow layout.</summary>
		/// <returns>A value that specifies whether the control is displayed in a table or in flow layout.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified value is not one of the supported <see cref="T:System.Web.UI.WebControls.RepeatLayout" /> values.</exception>
		// Token: 0x17000D6E RID: 3438
		// (get) Token: 0x06002ECE RID: 11982 RVA: 0x00098CFC File Offset: 0x00096EFC
		// (set) Token: 0x06002ECF RID: 11983 RVA: 0x00098D28 File Offset: 0x00096F28
		[WebCategory("Layout")]
		[DefaultValue(RepeatLayout.Table)]
		[WebSysDescription("WebControl_RepeatLayout")]
		public virtual RepeatLayout RepeatLayout
		{
			get
			{
				object obj = this.ViewState["RepeatLayout"];
				if (obj != null)
				{
					return (RepeatLayout)obj;
				}
				return RepeatLayout.Table;
			}
			set
			{
				if (value == RepeatLayout.UnorderedList || value == RepeatLayout.OrderedList)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("DataList_LayoutNotSupported", new object[] { value }));
				}
				EnumerationRangeValidationUtil.ValidateRepeatLayout(value);
				this.ViewState["RepeatLayout"] = value;
			}
		}

		/// <summary>Gets or sets the index of the selected item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>The index of the selected item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified value is less than <see langword="-1" />.</exception>
		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x06002ED0 RID: 11984 RVA: 0x00098D80 File Offset: 0x00096F80
		// (set) Token: 0x06002ED1 RID: 11985 RVA: 0x00098DAC File Offset: 0x00096FAC
		[Bindable(true)]
		[DefaultValue(-1)]
		[WebSysDescription("WebControl_SelectedIndex")]
		public virtual int SelectedIndex
		{
			get
			{
				object obj = this.ViewState["SelectedIndex"];
				if (obj != null)
				{
					return (int)obj;
				}
				return -1;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				int selectedIndex = this.SelectedIndex;
				this.ViewState["SelectedIndex"] = value;
				if (this.itemsArray != null)
				{
					if (selectedIndex != -1 && this.itemsArray.Count > selectedIndex)
					{
						DataListItem dataListItem = (DataListItem)this.itemsArray[selectedIndex];
						if (dataListItem.ItemType != ListItemType.EditItem)
						{
							ListItemType listItemType = ListItemType.Item;
							if (selectedIndex % 2 != 0)
							{
								listItemType = ListItemType.AlternatingItem;
							}
							dataListItem.SetItemType(listItemType);
						}
					}
					if (value != -1 && this.itemsArray.Count > value)
					{
						DataListItem dataListItem = (DataListItem)this.itemsArray[value];
						if (dataListItem.ItemType != ListItemType.EditItem)
						{
							dataListItem.SetItemType(ListItemType.SelectedItem);
						}
					}
				}
			}
		}

		/// <summary>Gets the selected item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DataListItem" /> that represents the item selected in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</returns>
		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x06002ED2 RID: 11986 RVA: 0x00098E60 File Offset: 0x00097060
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("DataList_SelectedItem")]
		public virtual DataListItem SelectedItem
		{
			get
			{
				int selectedIndex = this.SelectedIndex;
				DataListItem dataListItem = null;
				if (selectedIndex != -1)
				{
					dataListItem = this.Items[selectedIndex];
				}
				return dataListItem;
			}
		}

		/// <summary>Gets the style properties for the selected item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that contains the style properties for the selected item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object.</returns>
		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x06002ED3 RID: 11987 RVA: 0x00098E88 File Offset: 0x00097088
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("DataList_SelectedItemStyle")]
		public virtual TableItemStyle SelectedItemStyle
		{
			get
			{
				if (this.selectedItemStyle == null)
				{
					this.selectedItemStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.selectedItemStyle).TrackViewState();
					}
				}
				return this.selectedItemStyle;
			}
		}

		/// <summary>Gets or sets the template for the selected item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" /> that contains the template for the selected item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control. The default value is <see langword="null" />.</returns>
		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x06002ED4 RID: 11988 RVA: 0x00098EB6 File Offset: 0x000970B6
		// (set) Token: 0x06002ED5 RID: 11989 RVA: 0x00098EBE File Offset: 0x000970BE
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DataListItem))]
		[WebSysDescription("DataList_SelectedItemTemplate")]
		public virtual ITemplate SelectedItemTemplate
		{
			get
			{
				return this.selectedItemTemplate;
			}
			set
			{
				this.selectedItemTemplate = value;
			}
		}

		/// <summary>Gets the value of the key field for the selected data list item.</summary>
		/// <returns>The key field value for the selected data list item. The default is <see langword="null" />, which indicates that no data list item is currently selected.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.UI.WebControls.BaseDataList.DataKeyField" /> property has not been set.</exception>
		// Token: 0x17000D73 RID: 3443
		// (get) Token: 0x06002ED6 RID: 11990 RVA: 0x00098EC8 File Offset: 0x000970C8
		[Browsable(false)]
		public object SelectedValue
		{
			get
			{
				if (this.DataKeyField.Length == 0)
				{
					throw new InvalidOperationException(SR.GetString("DataList_DataKeyFieldMustBeSpecified", new object[] { this.ID }));
				}
				DataKeyCollection dataKeys = base.DataKeys;
				int selectedIndex = this.SelectedIndex;
				if (dataKeys != null && selectedIndex < dataKeys.Count && selectedIndex > -1)
				{
					return dataKeys[selectedIndex];
				}
				return null;
			}
		}

		/// <summary>Gets the style properties of the separator between each item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that contains the style properties of the separator between each item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object.</returns>
		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x06002ED7 RID: 11991 RVA: 0x00098F28 File Offset: 0x00097128
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("DataList_SeparatorStyle")]
		public virtual TableItemStyle SeparatorStyle
		{
			get
			{
				if (this.separatorStyle == null)
				{
					this.separatorStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.separatorStyle).TrackViewState();
					}
				}
				return this.separatorStyle;
			}
		}

		/// <summary>Gets or sets the template for the separator between the items of the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" /> that contains the template for the separator between items in the <see cref="T:System.Web.UI.WebControls.DataList" /> control. The default value is <see langword="null" />.</returns>
		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x06002ED8 RID: 11992 RVA: 0x00098F56 File Offset: 0x00097156
		// (set) Token: 0x06002ED9 RID: 11993 RVA: 0x00098F5E File Offset: 0x0009715E
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DataListItem))]
		[WebSysDescription("DataList_SeparatorTemplate")]
		public virtual ITemplate SeparatorTemplate
		{
			get
			{
				return this.separatorTemplate;
			}
			set
			{
				this.separatorTemplate = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the footer section is displayed in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> if the footer section is displayed; otherwise, <see langword="false" />. The default value is <see langword="true" />, however this property is only examined when the <see cref="P:System.Web.UI.WebControls.DataList.FooterTemplate" /> property is not <see langword="null" />.</returns>
		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x06002EDA RID: 11994 RVA: 0x00098F68 File Offset: 0x00097168
		// (set) Token: 0x06002EDB RID: 11995 RVA: 0x000964E9 File Offset: 0x000946E9
		[WebCategory("Appearance")]
		[DefaultValue(true)]
		[WebSysDescription("DataControls_ShowFooter")]
		public virtual bool ShowFooter
		{
			get
			{
				object obj = this.ViewState["ShowFooter"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["ShowFooter"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the header section is displayed in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> if the header is displayed; otherwise, <see langword="false" />. The default value is <see langword="true" />, however this property is only examined when the <see cref="P:System.Web.UI.WebControls.DataList.HeaderTemplate" /> property is not <see langword="null" />.</returns>
		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x06002EDC RID: 11996 RVA: 0x00098F94 File Offset: 0x00097194
		// (set) Token: 0x06002EDD RID: 11997 RVA: 0x0009652D File Offset: 0x0009472D
		[WebCategory("Appearance")]
		[DefaultValue(true)]
		[WebSysDescription("DataControls_ShowHeader")]
		public virtual bool ShowHeader
		{
			get
			{
				object obj = this.ViewState["ShowHeader"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["ShowHeader"] = value;
			}
		}

		/// <summary>Gets the HTML tag that is used to render the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>Returns the <see cref="F:System.Web.UI.HtmlTextWriterTag.Table" /> tag if the <see cref="P:System.Web.UI.WebControls.DataList.RepeatLayout" /> is set to <see cref="F:System.Web.UI.WebControls.RepeatLayout.Table" />; otherwise, returns the <see cref="F:System.Web.UI.HtmlTextWriterTag.Span" /> tag. The default is <see cref="F:System.Web.UI.WebControls.RepeatLayout.Table" />.</returns>
		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x06002EDE RID: 11998 RVA: 0x00098FBD File Offset: 0x000971BD
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				if (this.RepeatLayout != RepeatLayout.Table)
				{
					return HtmlTextWriterTag.Span;
				}
				return HtmlTextWriterTag.Table;
			}
		}

		/// <summary>Occurs when the <see langword="Cancel" /> button is clicked for an item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		// Token: 0x14000075 RID: 117
		// (add) Token: 0x06002EDF RID: 11999 RVA: 0x00098FCC File Offset: 0x000971CC
		// (remove) Token: 0x06002EE0 RID: 12000 RVA: 0x00098FDF File Offset: 0x000971DF
		[WebCategory("Action")]
		[WebSysDescription("DataList_OnCancelCommand")]
		public event DataListCommandEventHandler CancelCommand
		{
			add
			{
				base.Events.AddHandler(DataList.EventCancelCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataList.EventCancelCommand, value);
			}
		}

		/// <summary>Occurs when the <see langword="Delete" /> button is clicked for an item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		// Token: 0x14000076 RID: 118
		// (add) Token: 0x06002EE1 RID: 12001 RVA: 0x00098FF2 File Offset: 0x000971F2
		// (remove) Token: 0x06002EE2 RID: 12002 RVA: 0x00099005 File Offset: 0x00097205
		[WebCategory("Action")]
		[WebSysDescription("DataList_OnDeleteCommand")]
		public event DataListCommandEventHandler DeleteCommand
		{
			add
			{
				base.Events.AddHandler(DataList.EventDeleteCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataList.EventDeleteCommand, value);
			}
		}

		/// <summary>Occurs when the <see langword="Edit" /> button is clicked for an item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		// Token: 0x14000077 RID: 119
		// (add) Token: 0x06002EE3 RID: 12003 RVA: 0x00099018 File Offset: 0x00097218
		// (remove) Token: 0x06002EE4 RID: 12004 RVA: 0x0009902B File Offset: 0x0009722B
		[WebCategory("Action")]
		[WebSysDescription("DataList_OnEditCommand")]
		public event DataListCommandEventHandler EditCommand
		{
			add
			{
				base.Events.AddHandler(DataList.EventEditCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataList.EventEditCommand, value);
			}
		}

		/// <summary>Occurs when any button is clicked in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		// Token: 0x14000078 RID: 120
		// (add) Token: 0x06002EE5 RID: 12005 RVA: 0x0009903E File Offset: 0x0009723E
		// (remove) Token: 0x06002EE6 RID: 12006 RVA: 0x00099051 File Offset: 0x00097251
		[WebCategory("Action")]
		[WebSysDescription("DataList_OnItemCommand")]
		public event DataListCommandEventHandler ItemCommand
		{
			add
			{
				base.Events.AddHandler(DataList.EventItemCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataList.EventItemCommand, value);
			}
		}

		/// <summary>Occurs on the server when an item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control is created.</summary>
		// Token: 0x14000079 RID: 121
		// (add) Token: 0x06002EE7 RID: 12007 RVA: 0x00099064 File Offset: 0x00097264
		// (remove) Token: 0x06002EE8 RID: 12008 RVA: 0x00099077 File Offset: 0x00097277
		[WebCategory("Behavior")]
		[WebSysDescription("DataControls_OnItemCreated")]
		public event DataListItemEventHandler ItemCreated
		{
			add
			{
				base.Events.AddHandler(DataList.EventItemCreated, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataList.EventItemCreated, value);
			}
		}

		/// <summary>Occurs when an item is data bound to the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		// Token: 0x1400007A RID: 122
		// (add) Token: 0x06002EE9 RID: 12009 RVA: 0x0009908A File Offset: 0x0009728A
		// (remove) Token: 0x06002EEA RID: 12010 RVA: 0x0009909D File Offset: 0x0009729D
		[WebCategory("Behavior")]
		[WebSysDescription("DataControls_OnItemDataBound")]
		public event DataListItemEventHandler ItemDataBound
		{
			add
			{
				base.Events.AddHandler(DataList.EventItemDataBound, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataList.EventItemDataBound, value);
			}
		}

		/// <summary>Occurs when the <see langword="Update" /> button is clicked for an item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		// Token: 0x1400007B RID: 123
		// (add) Token: 0x06002EEB RID: 12011 RVA: 0x000990B0 File Offset: 0x000972B0
		// (remove) Token: 0x06002EEC RID: 12012 RVA: 0x000990C3 File Offset: 0x000972C3
		[WebCategory("Action")]
		[WebSysDescription("DataList_OnUpdateCommand")]
		public event DataListCommandEventHandler UpdateCommand
		{
			add
			{
				base.Events.AddHandler(DataList.EventUpdateCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataList.EventUpdateCommand, value);
			}
		}

		/// <summary>Creates the control hierarchy that is used to render the data list control, with or without the specified data source.</summary>
		/// <param name="useDataSource">
		///       <see langword="true" /> to use the control's data source; <see langword="false" /> to indicate that the control is being recreated from view state and should not be data-bound.</param>
		// Token: 0x06002EED RID: 12013 RVA: 0x000990D8 File Offset: 0x000972D8
		protected override void CreateControlHierarchy(bool useDataSource)
		{
			IEnumerable enumerable = null;
			int num = -1;
			ArrayList dataKeysArray = base.DataKeysArray;
			this.extractTemplateRows = this.ExtractTemplateRows;
			if (this.itemsArray != null)
			{
				this.itemsArray.Clear();
			}
			else
			{
				this.itemsArray = new ArrayList();
			}
			if (!useDataSource)
			{
				num = (int)this.ViewState["_!ItemCount"];
				if (num != -1)
				{
					enumerable = new DummyDataSource(num);
					this.itemsArray.Capacity = num;
				}
			}
			else
			{
				dataKeysArray.Clear();
				enumerable = this.GetData();
				ICollection collection = enumerable as ICollection;
				if (collection != null)
				{
					dataKeysArray.Capacity = collection.Count;
					this.itemsArray.Capacity = collection.Count;
				}
			}
			if (enumerable != null)
			{
				ControlCollection controls = this.Controls;
				int num2 = 0;
				bool flag = this.separatorTemplate != null;
				int editItemIndex = this.EditItemIndex;
				int selectedIndex = this.SelectedIndex;
				string dataKeyField = this.DataKeyField;
				bool flag2 = useDataSource && dataKeyField.Length != 0;
				num = 0;
				if (this.headerTemplate != null)
				{
					this.CreateItem(-1, ListItemType.Header, useDataSource, null);
				}
				foreach (object obj in enumerable)
				{
					if (flag2)
					{
						object propertyValue = DataBinder.GetPropertyValue(obj, dataKeyField);
						dataKeysArray.Add(propertyValue);
					}
					ListItemType listItemType = ListItemType.Item;
					if (num2 == editItemIndex)
					{
						listItemType = ListItemType.EditItem;
					}
					else if (num2 == selectedIndex)
					{
						listItemType = ListItemType.SelectedItem;
					}
					else if (num2 % 2 != 0)
					{
						listItemType = ListItemType.AlternatingItem;
					}
					DataListItem dataListItem = this.CreateItem(num2, listItemType, useDataSource, obj);
					this.itemsArray.Add(dataListItem);
					if (flag)
					{
						this.CreateItem(num2, ListItemType.Separator, useDataSource, null);
					}
					num++;
					num2++;
				}
				if (this.footerTemplate != null)
				{
					this.CreateItem(-1, ListItemType.Footer, useDataSource, null);
				}
			}
			if (useDataSource)
			{
				this.ViewState["_!ItemCount"] = ((enumerable != null) ? num : (-1));
			}
		}

		/// <summary>Creates the default style object that is used internally by the <see cref="T:System.Web.UI.WebControls.DataList" /> control to implement all style related properties.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableStyle" /> that contains the default style properties for the control.</returns>
		// Token: 0x06002EEE RID: 12014 RVA: 0x000992C8 File Offset: 0x000974C8
		protected override Style CreateControlStyle()
		{
			return new TableStyle
			{
				CellSpacing = 0
			};
		}

		// Token: 0x06002EEF RID: 12015 RVA: 0x000992E4 File Offset: 0x000974E4
		private DataListItem CreateItem(int itemIndex, ListItemType itemType, bool dataBind, object dataItem)
		{
			DataListItem dataListItem = this.CreateItem(itemIndex, itemType);
			DataListItemEventArgs e = new DataListItemEventArgs(dataListItem);
			this.InitializeItem(dataListItem);
			if (dataBind)
			{
				dataListItem.DataItem = dataItem;
			}
			this.OnItemCreated(e);
			this.Controls.Add(dataListItem);
			if (dataBind)
			{
				dataListItem.DataBind();
				this.OnItemDataBound(e);
				dataListItem.DataItem = null;
			}
			return dataListItem;
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.WebControls.DataListItem" /> object.</summary>
		/// <param name="itemIndex">The specified location within the <see cref="T:System.Web.UI.WebControls.DataList" /> to place the created item.</param>
		/// <param name="itemType">A <see cref="T:System.Web.UI.WebControls.ListItemType" /> that represents the specified type of the item to create.</param>
		/// <returns>A new <see cref="T:System.Web.UI.WebControls.DataListItem" /> created with the specified list-item type.</returns>
		// Token: 0x06002EF0 RID: 12016 RVA: 0x0009933E File Offset: 0x0009753E
		protected virtual DataListItem CreateItem(int itemIndex, ListItemType itemType)
		{
			return new DataListItem(itemIndex, itemType);
		}

		// Token: 0x06002EF1 RID: 12017 RVA: 0x00099348 File Offset: 0x00097548
		private DataListItem GetItem(ListItemType itemType, int repeatIndex)
		{
			DataListItem dataListItem = null;
			switch (itemType)
			{
			case ListItemType.Header:
				dataListItem = (DataListItem)this.Controls[0];
				break;
			case ListItemType.Footer:
				dataListItem = (DataListItem)this.Controls[this.Controls.Count - 1];
				break;
			case ListItemType.Item:
			case ListItemType.AlternatingItem:
			case ListItemType.SelectedItem:
			case ListItemType.EditItem:
				dataListItem = (DataListItem)this.itemsArray[repeatIndex];
				break;
			case ListItemType.Separator:
			{
				int num = repeatIndex * 2 + 1;
				if (this.headerTemplate != null)
				{
					num++;
				}
				dataListItem = (DataListItem)this.Controls[num];
				break;
			}
			}
			return dataListItem;
		}

		/// <summary>Initializes a <see cref="T:System.Web.UI.WebControls.DataListItem" /> object based on the specified templates and styles for the list-item type.</summary>
		/// <param name="item">The <see cref="T:System.Web.UI.WebControls.DataListItem" /> to initialize.</param>
		// Token: 0x06002EF2 RID: 12018 RVA: 0x000993E8 File Offset: 0x000975E8
		protected virtual void InitializeItem(DataListItem item)
		{
			ITemplate template = this.itemTemplate;
			switch (item.ItemType)
			{
			case ListItemType.Header:
				template = this.headerTemplate;
				goto IL_00A4;
			case ListItemType.Footer:
				template = this.footerTemplate;
				goto IL_00A4;
			case ListItemType.Item:
				goto IL_00A4;
			case ListItemType.AlternatingItem:
				break;
			case ListItemType.SelectedItem:
				goto IL_0055;
			case ListItemType.EditItem:
				if (this.editItemTemplate != null)
				{
					template = this.editItemTemplate;
					goto IL_00A4;
				}
				if (item.ItemIndex == this.SelectedIndex)
				{
					goto IL_0055;
				}
				if (item.ItemIndex % 2 == 0)
				{
					goto IL_00A4;
				}
				break;
			case ListItemType.Separator:
				template = this.separatorTemplate;
				goto IL_00A4;
			default:
				goto IL_00A4;
			}
			IL_0044:
			if (this.alternatingItemTemplate != null)
			{
				template = this.alternatingItemTemplate;
				goto IL_00A4;
			}
			goto IL_00A4;
			IL_0055:
			if (this.selectedItemTemplate != null)
			{
				template = this.selectedItemTemplate;
			}
			else if (item.ItemIndex % 2 != 0)
			{
				goto IL_0044;
			}
			IL_00A4:
			if (template != null)
			{
				template.InstantiateIn(item);
			}
		}

		/// <summary>Loads the previously saved view state of the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <param name="savedState">An object that represents the state of the <see cref="T:System.Web.UI.WebControls.DataList" />.</param>
		// Token: 0x06002EF3 RID: 12019 RVA: 0x000994A4 File Offset: 0x000976A4
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				object[] array = (object[])savedState;
				if (array[0] != null)
				{
					base.LoadViewState(array[0]);
				}
				if (array[1] != null)
				{
					((IStateManager)this.ItemStyle).LoadViewState(array[1]);
				}
				if (array[2] != null)
				{
					((IStateManager)this.SelectedItemStyle).LoadViewState(array[2]);
				}
				if (array[3] != null)
				{
					((IStateManager)this.AlternatingItemStyle).LoadViewState(array[3]);
				}
				if (array[4] != null)
				{
					((IStateManager)this.EditItemStyle).LoadViewState(array[4]);
				}
				if (array[5] != null)
				{
					((IStateManager)this.SeparatorStyle).LoadViewState(array[5]);
				}
				if (array[6] != null)
				{
					((IStateManager)this.HeaderStyle).LoadViewState(array[6]);
				}
				if (array[7] != null)
				{
					((IStateManager)this.FooterStyle).LoadViewState(array[7]);
				}
				if (array[8] != null)
				{
					((IStateManager)base.ControlStyle).LoadViewState(array[8]);
				}
			}
		}

		/// <summary>Determines whether the event for the server control is passed up the page's UI server control hierarchy.</summary>
		/// <param name="source">The source of the event.</param>
		/// <param name="e">The event data. </param>
		/// <returns>
		///     <see langword="true" /> if the event has been canceled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x06002EF4 RID: 12020 RVA: 0x00099564 File Offset: 0x00097764
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			bool flag = false;
			if (e is DataListCommandEventArgs)
			{
				DataListCommandEventArgs e2 = (DataListCommandEventArgs)e;
				this.OnItemCommand(e2);
				flag = true;
				string commandName = e2.CommandName;
				if (StringUtil.EqualsIgnoreCase(commandName, "Select"))
				{
					this.SelectedIndex = e2.Item.ItemIndex;
					this.OnSelectedIndexChanged(EventArgs.Empty);
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "Edit"))
				{
					this.OnEditCommand(e2);
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "Delete"))
				{
					this.OnDeleteCommand(e2);
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "Update"))
				{
					this.OnUpdateCommand(e2);
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "Cancel"))
				{
					this.OnCancelCommand(e2);
				}
			}
			return flag;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DataList.CancelCommand" /> event. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DataListCommandEventArgs" /> that contains event data. </param>
		// Token: 0x06002EF5 RID: 12021 RVA: 0x00099618 File Offset: 0x00097818
		protected virtual void OnCancelCommand(DataListCommandEventArgs e)
		{
			DataListCommandEventHandler dataListCommandEventHandler = (DataListCommandEventHandler)base.Events[DataList.EventCancelCommand];
			if (dataListCommandEventHandler != null)
			{
				dataListCommandEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DataList.DeleteCommand" /> event. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DataListCommandEventArgs" /> that contains event data. </param>
		// Token: 0x06002EF6 RID: 12022 RVA: 0x00099648 File Offset: 0x00097848
		protected virtual void OnDeleteCommand(DataListCommandEventArgs e)
		{
			DataListCommandEventHandler dataListCommandEventHandler = (DataListCommandEventHandler)base.Events[DataList.EventDeleteCommand];
			if (dataListCommandEventHandler != null)
			{
				dataListCommandEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DataList.EditCommand" /> event. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DataListCommandEventArgs" /> that contains event data. </param>
		// Token: 0x06002EF7 RID: 12023 RVA: 0x00099678 File Offset: 0x00097878
		protected virtual void OnEditCommand(DataListCommandEventArgs e)
		{
			DataListCommandEventHandler dataListCommandEventHandler = (DataListCommandEventHandler)base.Events[DataList.EventEditCommand];
			if (dataListCommandEventHandler != null)
			{
				dataListCommandEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Init" /> event for the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06002EF8 RID: 12024 RVA: 0x000996A6 File Offset: 0x000978A6
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Page != null && this.DataKeyField.Length > 0)
			{
				this.Page.RegisterRequiresViewStateEncryption();
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DataList.ItemCommand" /> event. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DataListCommandEventArgs" /> that contains event data. </param>
		// Token: 0x06002EF9 RID: 12025 RVA: 0x000996D0 File Offset: 0x000978D0
		protected virtual void OnItemCommand(DataListCommandEventArgs e)
		{
			DataListCommandEventHandler dataListCommandEventHandler = (DataListCommandEventHandler)base.Events[DataList.EventItemCommand];
			if (dataListCommandEventHandler != null)
			{
				dataListCommandEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DataList.ItemCreated" /> event. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DataListItemEventArgs" /> that contains event data. </param>
		// Token: 0x06002EFA RID: 12026 RVA: 0x00099700 File Offset: 0x00097900
		protected virtual void OnItemCreated(DataListItemEventArgs e)
		{
			DataListItemEventHandler dataListItemEventHandler = (DataListItemEventHandler)base.Events[DataList.EventItemCreated];
			if (dataListItemEventHandler != null)
			{
				dataListItemEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DataList.ItemDataBound" /> event. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DataListItemEventArgs" /> that contains event data. </param>
		// Token: 0x06002EFB RID: 12027 RVA: 0x00099730 File Offset: 0x00097930
		protected virtual void OnItemDataBound(DataListItemEventArgs e)
		{
			DataListItemEventHandler dataListItemEventHandler = (DataListItemEventHandler)base.Events[DataList.EventItemDataBound];
			if (dataListItemEventHandler != null)
			{
				dataListItemEventHandler(this, e);
			}
			EventHandler<WizardSideBarListControlItemEventArgs> eventHandler = (EventHandler<WizardSideBarListControlItemEventArgs>)base.Events[DataList.EventWizardListItemDataBound];
			if (eventHandler != null)
			{
				DataListItem item = e.Item;
				WizardSideBarListControlItemEventArgs e2 = new WizardSideBarListControlItemEventArgs(new WizardSideBarListControlItem(item.DataItem, item.ItemType, item.ItemIndex, item));
				eventHandler(this, e2);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DataList.UpdateCommand" /> event. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DataListItemEventArgs" /> that contains event data. </param>
		// Token: 0x06002EFC RID: 12028 RVA: 0x000997A4 File Offset: 0x000979A4
		protected virtual void OnUpdateCommand(DataListCommandEventArgs e)
		{
			DataListCommandEventHandler dataListCommandEventHandler = (DataListCommandEventHandler)base.Events[DataList.EventUpdateCommand];
			if (dataListCommandEventHandler != null)
			{
				dataListCommandEventHandler(this, e);
			}
		}

		/// <summary>Prepares the control hierarchy for rendering in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		// Token: 0x06002EFD RID: 12029 RVA: 0x000997D4 File Offset: 0x000979D4
		protected internal override void PrepareControlHierarchy()
		{
			ControlCollection controls = this.Controls;
			int count = controls.Count;
			if (count == 0)
			{
				return;
			}
			Style style;
			if (this.alternatingItemStyle != null)
			{
				style = new TableItemStyle();
				style.CopyFrom(this.itemStyle);
				style.CopyFrom(this.alternatingItemStyle);
			}
			else
			{
				style = this.itemStyle;
			}
			for (int i = 0; i < count; i++)
			{
				DataListItem dataListItem = (DataListItem)controls[i];
				Style style2 = null;
				switch (dataListItem.ItemType)
				{
				case ListItemType.Header:
					if (this.ShowHeader)
					{
						style2 = this.headerStyle;
					}
					break;
				case ListItemType.Footer:
					if (this.ShowFooter)
					{
						style2 = this.footerStyle;
					}
					break;
				case ListItemType.Item:
					style2 = this.itemStyle;
					break;
				case ListItemType.AlternatingItem:
					style2 = style;
					break;
				case ListItemType.SelectedItem:
					style2 = new TableItemStyle();
					if (dataListItem.ItemIndex % 2 != 0)
					{
						style2.CopyFrom(style);
					}
					else
					{
						style2.CopyFrom(this.itemStyle);
					}
					style2.CopyFrom(this.selectedItemStyle);
					break;
				case ListItemType.EditItem:
					style2 = new TableItemStyle();
					if (dataListItem.ItemIndex % 2 != 0)
					{
						style2.CopyFrom(style);
					}
					else
					{
						style2.CopyFrom(this.itemStyle);
					}
					if (dataListItem.ItemIndex == this.SelectedIndex)
					{
						style2.CopyFrom(this.selectedItemStyle);
					}
					style2.CopyFrom(this.editItemStyle);
					break;
				case ListItemType.Separator:
					style2 = this.separatorStyle;
					break;
				}
				if (style2 != null)
				{
					if (!this.extractTemplateRows)
					{
						dataListItem.MergeStyle(style2);
					}
					else
					{
						foreach (object obj in dataListItem.Controls)
						{
							Control control = (Control)obj;
							if (control is Table)
							{
								foreach (object obj2 in ((Table)control).Rows)
								{
									((TableRow)obj2).MergeStyle(style2);
								}
								break;
							}
						}
					}
				}
			}
		}

		/// <summary>Renders the list items in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x06002EFE RID: 12030 RVA: 0x000999C4 File Offset: 0x00097BC4
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			if (this.Controls.Count == 0)
			{
				return;
			}
			RepeatInfo repeatInfo = new RepeatInfo();
			Table table = null;
			Style controlStyle = base.ControlStyle;
			if (this.extractTemplateRows)
			{
				repeatInfo.RepeatDirection = RepeatDirection.Vertical;
				repeatInfo.RepeatLayout = RepeatLayout.Flow;
				repeatInfo.RepeatColumns = 1;
				repeatInfo.OuterTableImplied = true;
				table = new Table();
				table.ID = this.ClientID;
				table.CopyBaseAttributes(this);
				table.Caption = this.Caption;
				table.CaptionAlign = this.CaptionAlign;
				table.ApplyStyle(controlStyle);
				table.RenderBeginTag(writer);
			}
			else
			{
				repeatInfo.RepeatDirection = this.RepeatDirection;
				repeatInfo.RepeatLayout = this.RepeatLayout;
				repeatInfo.RepeatColumns = this.RepeatColumns;
				if (repeatInfo.RepeatLayout == RepeatLayout.Table)
				{
					repeatInfo.Caption = this.Caption;
					repeatInfo.CaptionAlign = this.CaptionAlign;
					repeatInfo.UseAccessibleHeader = this.UseAccessibleHeader;
				}
				else
				{
					repeatInfo.EnableLegacyRendering = base.EnableLegacyRendering;
				}
			}
			repeatInfo.RenderRepeater(writer, this, controlStyle, this);
			if (table != null)
			{
				table.RenderEndTag(writer);
			}
		}

		/// <summary>Saves the changes to the control view state since the time the page was posted back to the server.</summary>
		/// <returns>The object that contains the changes to the <see cref="T:System.Web.UI.WebControls.DataList" /> view state. </returns>
		// Token: 0x06002EFF RID: 12031 RVA: 0x00099AC8 File Offset: 0x00097CC8
		protected override object SaveViewState()
		{
			object obj = base.SaveViewState();
			object obj2 = ((this.itemStyle != null) ? ((IStateManager)this.itemStyle).SaveViewState() : null);
			object obj3 = ((this.selectedItemStyle != null) ? ((IStateManager)this.selectedItemStyle).SaveViewState() : null);
			object obj4 = ((this.alternatingItemStyle != null) ? ((IStateManager)this.alternatingItemStyle).SaveViewState() : null);
			object obj5 = ((this.editItemStyle != null) ? ((IStateManager)this.editItemStyle).SaveViewState() : null);
			object obj6 = ((this.separatorStyle != null) ? ((IStateManager)this.separatorStyle).SaveViewState() : null);
			object obj7 = ((this.headerStyle != null) ? ((IStateManager)this.headerStyle).SaveViewState() : null);
			object obj8 = ((this.footerStyle != null) ? ((IStateManager)this.footerStyle).SaveViewState() : null);
			object obj9 = (base.ControlStyleCreated ? ((IStateManager)base.ControlStyle).SaveViewState() : null);
			return new object[] { obj, obj2, obj3, obj4, obj5, obj6, obj7, obj8, obj9 };
		}

		/// <summary>Tracks view-state changes to the <see cref="T:System.Web.UI.WebControls.DataList" /> control so they can be stored in the control's <see cref="P:System.Web.UI.Control.ViewState" /> property.</summary>
		// Token: 0x06002F00 RID: 12032 RVA: 0x00099BD8 File Offset: 0x00097DD8
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this.itemStyle != null)
			{
				((IStateManager)this.itemStyle).TrackViewState();
			}
			if (this.selectedItemStyle != null)
			{
				((IStateManager)this.selectedItemStyle).TrackViewState();
			}
			if (this.alternatingItemStyle != null)
			{
				((IStateManager)this.alternatingItemStyle).TrackViewState();
			}
			if (this.editItemStyle != null)
			{
				((IStateManager)this.editItemStyle).TrackViewState();
			}
			if (this.separatorStyle != null)
			{
				((IStateManager)this.separatorStyle).TrackViewState();
			}
			if (this.headerStyle != null)
			{
				((IStateManager)this.headerStyle).TrackViewState();
			}
			if (this.footerStyle != null)
			{
				((IStateManager)this.footerStyle).TrackViewState();
			}
			if (base.ControlStyleCreated)
			{
				((IStateManager)base.ControlStyle).TrackViewState();
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.WebControls.IRepeatInfoUser.HasFooter" />.</summary>
		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x06002F01 RID: 12033 RVA: 0x00099C83 File Offset: 0x00097E83
		bool IRepeatInfoUser.HasFooter
		{
			get
			{
				return this.ShowFooter && this.footerTemplate != null;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.WebControls.IRepeatInfoUser.HasHeader" />.</summary>
		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x06002F02 RID: 12034 RVA: 0x00099C98 File Offset: 0x00097E98
		bool IRepeatInfoUser.HasHeader
		{
			get
			{
				return this.ShowHeader && this.headerTemplate != null;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.WebControls.IRepeatInfoUser.HasSeparators" />.</summary>
		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x06002F03 RID: 12035 RVA: 0x00099CAD File Offset: 0x00097EAD
		bool IRepeatInfoUser.HasSeparators
		{
			get
			{
				return this.separatorTemplate != null;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.WebControls.IRepeatInfoUser.RepeatedItemCount" />.</summary>
		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x06002F04 RID: 12036 RVA: 0x00099CB8 File Offset: 0x00097EB8
		int IRepeatInfoUser.RepeatedItemCount
		{
			get
			{
				if (this.visibleItemCount != -1)
				{
					return this.visibleItemCount;
				}
				if (this.itemsArray == null)
				{
					return 0;
				}
				return this.itemsArray.Count;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.WebControls.IRepeatInfoUser.GetItemStyle(System.Web.UI.WebControls.ListItemType,System.Int32)" />.</summary>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> enumeration values.</param>
		/// <param name="repeatIndex">The index of the item in the list control.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that represents the style of the specified item type at the specified index in the list control.</returns>
		// Token: 0x06002F05 RID: 12037 RVA: 0x00099CE0 File Offset: 0x00097EE0
		Style IRepeatInfoUser.GetItemStyle(ListItemType itemType, int repeatIndex)
		{
			DataListItem item = this.GetItem(itemType, repeatIndex);
			if (item != null && item.ControlStyleCreated)
			{
				return item.ControlStyle;
			}
			return null;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.WebControls.IRepeatInfoUser.RenderItem(System.Web.UI.WebControls.ListItemType,System.Int32,System.Web.UI.WebControls.RepeatInfo,System.Web.UI.HtmlTextWriter)" />.</summary>
		/// <param name="itemType">The type of the item.</param>
		/// <param name="repeatIndex">The index of the item.</param>
		/// <param name="repeatInfo">Information that is used to render the item.</param>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> object to use to render the item.</param>
		// Token: 0x06002F06 RID: 12038 RVA: 0x00099D0C File Offset: 0x00097F0C
		void IRepeatInfoUser.RenderItem(ListItemType itemType, int repeatIndex, RepeatInfo repeatInfo, HtmlTextWriter writer)
		{
			DataListItem item = this.GetItem(itemType, repeatIndex + this.offset);
			if (item != null)
			{
				item.RenderItem(writer, this.extractTemplateRows, repeatInfo.RepeatLayout == RepeatLayout.Table);
			}
		}

		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x06002F07 RID: 12039 RVA: 0x00099D43 File Offset: 0x00097F43
		IEnumerable IWizardSideBarListControl.Items
		{
			get
			{
				return this.Items;
			}
		}

		// Token: 0x1400007C RID: 124
		// (add) Token: 0x06002F08 RID: 12040 RVA: 0x00099D4B File Offset: 0x00097F4B
		// (remove) Token: 0x06002F09 RID: 12041 RVA: 0x00099D5F File Offset: 0x00097F5F
		event CommandEventHandler IWizardSideBarListControl.ItemCommand
		{
			add
			{
				this.ItemCommand += new DataListCommandEventHandler(value.Invoke);
			}
			remove
			{
				this.ItemCommand -= new DataListCommandEventHandler(value.Invoke);
			}
		}

		// Token: 0x1400007D RID: 125
		// (add) Token: 0x06002F0A RID: 12042 RVA: 0x00099D73 File Offset: 0x00097F73
		// (remove) Token: 0x06002F0B RID: 12043 RVA: 0x00099D86 File Offset: 0x00097F86
		event EventHandler<WizardSideBarListControlItemEventArgs> IWizardSideBarListControl.ItemDataBound
		{
			add
			{
				base.Events.AddHandler(DataList.EventWizardListItemDataBound, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataList.EventWizardListItemDataBound, value);
			}
		}

		// Token: 0x04001FFF RID: 8191
		private static readonly object EventItemCreated = new object();

		// Token: 0x04002000 RID: 8192
		private static readonly object EventItemDataBound = new object();

		// Token: 0x04002001 RID: 8193
		private static readonly object EventItemCommand = new object();

		// Token: 0x04002002 RID: 8194
		private static readonly object EventEditCommand = new object();

		// Token: 0x04002003 RID: 8195
		private static readonly object EventUpdateCommand = new object();

		// Token: 0x04002004 RID: 8196
		private static readonly object EventCancelCommand = new object();

		// Token: 0x04002005 RID: 8197
		private static readonly object EventDeleteCommand = new object();

		// Token: 0x04002006 RID: 8198
		private static readonly object EventWizardListItemDataBound = new object();

		/// <summary>Represents the <see langword="Select" /> command name. This field is read-only.</summary>
		// Token: 0x04002007 RID: 8199
		public const string SelectCommandName = "Select";

		/// <summary>Represents the <see langword="Edit" /> command name. This field is read-only.</summary>
		// Token: 0x04002008 RID: 8200
		public const string EditCommandName = "Edit";

		/// <summary>Represents the <see langword="Update" /> command name. This field is read-only.</summary>
		// Token: 0x04002009 RID: 8201
		public const string UpdateCommandName = "Update";

		/// <summary>Represents the <see langword="Cancel" /> command name. This field is read-only.</summary>
		// Token: 0x0400200A RID: 8202
		public const string CancelCommandName = "Cancel";

		/// <summary>Represents the <see langword="Delete" /> command name. This field is read-only.</summary>
		// Token: 0x0400200B RID: 8203
		public const string DeleteCommandName = "Delete";

		// Token: 0x0400200C RID: 8204
		private TableItemStyle itemStyle;

		// Token: 0x0400200D RID: 8205
		private TableItemStyle alternatingItemStyle;

		// Token: 0x0400200E RID: 8206
		private TableItemStyle selectedItemStyle;

		// Token: 0x0400200F RID: 8207
		private TableItemStyle editItemStyle;

		// Token: 0x04002010 RID: 8208
		private TableItemStyle separatorStyle;

		// Token: 0x04002011 RID: 8209
		private TableItemStyle headerStyle;

		// Token: 0x04002012 RID: 8210
		private TableItemStyle footerStyle;

		// Token: 0x04002013 RID: 8211
		private ITemplate itemTemplate;

		// Token: 0x04002014 RID: 8212
		private ITemplate alternatingItemTemplate;

		// Token: 0x04002015 RID: 8213
		private ITemplate selectedItemTemplate;

		// Token: 0x04002016 RID: 8214
		private ITemplate editItemTemplate;

		// Token: 0x04002017 RID: 8215
		private ITemplate separatorTemplate;

		// Token: 0x04002018 RID: 8216
		private ITemplate headerTemplate;

		// Token: 0x04002019 RID: 8217
		private ITemplate footerTemplate;

		// Token: 0x0400201A RID: 8218
		private bool extractTemplateRows;

		// Token: 0x0400201B RID: 8219
		private ArrayList itemsArray;

		// Token: 0x0400201C RID: 8220
		private DataListItemCollection itemsCollection;

		// Token: 0x0400201D RID: 8221
		private int offset;

		// Token: 0x0400201E RID: 8222
		private int visibleItemCount = -1;
	}
}
