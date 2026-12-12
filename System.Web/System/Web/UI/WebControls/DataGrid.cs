using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.Reflection;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>A data bound list control that displays the items from data source in a table. The <see cref="T:System.Web.UI.WebControls.DataGrid" /> control allows you to select, sort, and edit these items.</summary>
	// Token: 0x020003BB RID: 955
	[Editor("System.Web.UI.Design.WebControls.DataGridComponentEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(ComponentEditor))]
	[Designer("System.Web.UI.Design.WebControls.DataGridDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class DataGrid : BaseDataList, INamingContainer
	{
		/// <summary>Gets or sets a value that indicates whether custom paging is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if custom paging is enabled; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x06002DFB RID: 11771 RVA: 0x00095F74 File Offset: 0x00094174
		// (set) Token: 0x06002DFC RID: 11772 RVA: 0x00095F9D File Offset: 0x0009419D
		[WebCategory("Paging")]
		[DefaultValue(false)]
		[WebSysDescription("DataGrid_AllowCustomPaging")]
		public virtual bool AllowCustomPaging
		{
			get
			{
				object obj = this.ViewState["AllowCustomPaging"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["AllowCustomPaging"] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether paging is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if paging is enabled; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x06002DFD RID: 11773 RVA: 0x00095FB8 File Offset: 0x000941B8
		// (set) Token: 0x06002DFE RID: 11774 RVA: 0x00095FE1 File Offset: 0x000941E1
		[WebCategory("Paging")]
		[DefaultValue(false)]
		[WebSysDescription("DataGrid_AllowPaging")]
		public virtual bool AllowPaging
		{
			get
			{
				object obj = this.ViewState["AllowPaging"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["AllowPaging"] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether sorting is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if sorting is enabled; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x06002DFF RID: 11775 RVA: 0x00095FFC File Offset: 0x000941FC
		// (set) Token: 0x06002E00 RID: 11776 RVA: 0x00096025 File Offset: 0x00094225
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("DataGrid_AllowSorting")]
		public virtual bool AllowSorting
		{
			get
			{
				object obj = this.ViewState["AllowSorting"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["AllowSorting"] = value;
			}
		}

		/// <summary>Gets the style properties for alternating items in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that represents the style properties for alternating items in the <see cref="T:System.Web.UI.WebControls.DataGrid" />. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object.</returns>
		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x06002E01 RID: 11777 RVA: 0x0009603D File Offset: 0x0009423D
		[WebCategory("Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("DataGrid_AlternatingItemStyle")]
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

		/// <summary>Gets or sets a value that indicates whether <see cref="T:System.Web.UI.WebControls.BoundColumn" /> objects are automatically created and displayed in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control for each field in the data source.</summary>
		/// <returns>
		///     <see langword="true" /> if <see cref="T:System.Web.UI.WebControls.BoundColumn" /> objects are automatically created and displayed; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x06002E02 RID: 11778 RVA: 0x0009606C File Offset: 0x0009426C
		// (set) Token: 0x06002E03 RID: 11779 RVA: 0x00096095 File Offset: 0x00094295
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[WebSysDescription("DataControls_AutoGenerateColumns")]
		public virtual bool AutoGenerateColumns
		{
			get
			{
				object obj = this.ViewState["AutoGenerateColumns"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["AutoGenerateColumns"] = value;
			}
		}

		/// <summary>Gets or sets the URL of an image to display in the background of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>The URL of an image to display in the background of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x06002E04 RID: 11780 RVA: 0x000960AD File Offset: 0x000942AD
		// (set) Token: 0x06002E05 RID: 11781 RVA: 0x000960CD File Offset: 0x000942CD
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

		/// <summary>Gets or sets the index of the currently displayed page.</summary>
		/// <returns>The zero-based index of the page currently displayed.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified page index is a negative value. </exception>
		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x06002E06 RID: 11782 RVA: 0x000960E0 File Offset: 0x000942E0
		// (set) Token: 0x06002E07 RID: 11783 RVA: 0x00096109 File Offset: 0x00094309
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("DataGrid_CurrentPageIndex")]
		public int CurrentPageIndex
		{
			get
			{
				object obj = this.ViewState["CurrentPageIndex"];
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
				this.ViewState["CurrentPageIndex"] = value;
			}
		}

		/// <summary>Gets a collection of objects that represent the columns of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DataGridColumnCollection" /> object that contains a collection of objects that represent the columns of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</returns>
		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x06002E08 RID: 11784 RVA: 0x00096130 File Offset: 0x00094330
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.DataGridColumnCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Default")]
		[WebSysDescription("DataControls_Columns")]
		public virtual DataGridColumnCollection Columns
		{
			get
			{
				if (this.columnCollection == null)
				{
					this.columns = new ArrayList();
					this.columnCollection = new DataGridColumnCollection(this, this.columns);
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.columnCollection).TrackViewState();
					}
				}
				return this.columnCollection;
			}
		}

		/// <summary>Gets or sets the index of an item in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control to edit.</summary>
		/// <returns>The index of an item in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control to edit. The default value is -1, which indicates that no item in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control is being edited.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index is less than -1. </exception>
		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06002E09 RID: 11785 RVA: 0x00096170 File Offset: 0x00094370
		// (set) Token: 0x06002E0A RID: 11786 RVA: 0x00096199 File Offset: 0x00094399
		[WebCategory("Default")]
		[DefaultValue(-1)]
		[WebSysDescription("DataGrid_EditItemIndex")]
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

		/// <summary>Gets the style properties of the item selected for editing in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that contains the style properties of the item selected for editing in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object.</returns>
		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x06002E0B RID: 11787 RVA: 0x000961C0 File Offset: 0x000943C0
		[WebCategory("Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("DataGrid_EditItemStyle")]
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

		/// <summary>Gets the style properties of the footer section in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that contains the style properties of the footer section of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object.</returns>
		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x06002E0C RID: 11788 RVA: 0x000961EE File Offset: 0x000943EE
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

		/// <summary>Gets the style properties of the heading section in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that contains the style properties of the heading section in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object.</returns>
		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x06002E0D RID: 11789 RVA: 0x0009621C File Offset: 0x0009441C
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

		/// <summary>Gets a collection of <see cref="T:System.Web.UI.WebControls.DataGridItem" /> objects that represent the individual items in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DataGridItemCollection" /> that contains a collection of <see cref="T:System.Web.UI.WebControls.DataGridItem" /> objects representing the individual items in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</returns>
		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06002E0E RID: 11790 RVA: 0x0009624C File Offset: 0x0009444C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("DataGrid_Items")]
		public virtual DataGridItemCollection Items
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
					this.itemsCollection = new DataGridItemCollection(this.itemsArray);
				}
				return this.itemsCollection;
			}
		}

		/// <summary>Gets the style properties of the items in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that contains the style properties of the items in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object.</returns>
		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06002E0F RID: 11791 RVA: 0x00096299 File Offset: 0x00094499
		[WebCategory("Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("DataGrid_ItemStyle")]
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

		/// <summary>Gets the total number of pages required to display the items in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>The total number of pages required to display the items in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</returns>
		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06002E10 RID: 11792 RVA: 0x000962C8 File Offset: 0x000944C8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("DataGrid_PageCount")]
		public int PageCount
		{
			get
			{
				if (this.pagedDataSource != null)
				{
					return this.pagedDataSource.PageCount;
				}
				object obj = this.ViewState["PageCount"];
				if (obj == null)
				{
					return 0;
				}
				return (int)obj;
			}
		}

		/// <summary>Gets the style properties of the paging section of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DataGridPagerStyle" /> object that contains the style properties of the paging section of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control. The default value is an empty <see cref="T:System.Web.UI.WebControls.DataGridPagerStyle" /> object.</returns>
		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06002E11 RID: 11793 RVA: 0x00096305 File Offset: 0x00094505
		[WebCategory("Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("DataGrid_PagerStyle")]
		public virtual DataGridPagerStyle PagerStyle
		{
			get
			{
				if (this.pagerStyle == null)
				{
					this.pagerStyle = new DataGridPagerStyle(this);
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.pagerStyle).TrackViewState();
					}
				}
				return this.pagerStyle;
			}
		}

		/// <summary>Gets or sets the number of items to display on a single page of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>The number of items to display on a single page of the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control. The default value is 10.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified page size less than 1. </exception>
		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06002E12 RID: 11794 RVA: 0x00096334 File Offset: 0x00094534
		// (set) Token: 0x06002E13 RID: 11795 RVA: 0x0009635E File Offset: 0x0009455E
		[WebCategory("Paging")]
		[DefaultValue(10)]
		[WebSysDescription("DataGrid_PageSize")]
		public virtual int PageSize
		{
			get
			{
				object obj = this.ViewState["PageSize"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 10;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["PageSize"] = value;
			}
		}

		/// <summary>Gets or sets the index of the selected item in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>The index of the selected item in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index is less than -1. </exception>
		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06002E14 RID: 11796 RVA: 0x00096388 File Offset: 0x00094588
		// (set) Token: 0x06002E15 RID: 11797 RVA: 0x000963B4 File Offset: 0x000945B4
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
						DataGridItem dataGridItem = (DataGridItem)this.itemsArray[selectedIndex];
						if (dataGridItem.ItemType != ListItemType.EditItem)
						{
							ListItemType listItemType = ListItemType.Item;
							if (selectedIndex % 2 != 0)
							{
								listItemType = ListItemType.AlternatingItem;
							}
							dataGridItem.SetItemType(listItemType);
						}
					}
					if (value != -1 && this.itemsArray.Count > value)
					{
						DataGridItem dataGridItem = (DataGridItem)this.itemsArray[value];
						if (dataGridItem.ItemType != ListItemType.EditItem)
						{
							dataGridItem.SetItemType(ListItemType.SelectedItem);
						}
					}
				}
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.DataGridItem" /> object that represents the selected item in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DataGridItem" /> object that represents the selected item in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</returns>
		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x06002E16 RID: 11798 RVA: 0x00096468 File Offset: 0x00094668
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("DataGrid_SelectedItem")]
		public virtual DataGridItem SelectedItem
		{
			get
			{
				int selectedIndex = this.SelectedIndex;
				DataGridItem dataGridItem = null;
				if (selectedIndex != -1)
				{
					dataGridItem = this.Items[selectedIndex];
				}
				return dataGridItem;
			}
		}

		/// <summary>Gets the style properties of the currently selected item in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that contains the style properties of the currently selected item in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control. The default value is an empty <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object.</returns>
		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x06002E17 RID: 11799 RVA: 0x00096490 File Offset: 0x00094690
		[WebCategory("Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("DataGrid_SelectedItemStyle")]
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

		/// <summary>Gets or sets a value that indicates whether the footer is displayed in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> to display the footer; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x06002E18 RID: 11800 RVA: 0x000964C0 File Offset: 0x000946C0
		// (set) Token: 0x06002E19 RID: 11801 RVA: 0x000964E9 File Offset: 0x000946E9
		[WebCategory("Appearance")]
		[DefaultValue(false)]
		[WebSysDescription("DataControls_ShowFooter")]
		public virtual bool ShowFooter
		{
			get
			{
				object obj = this.ViewState["ShowFooter"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["ShowFooter"] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the header is displayed in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> to display the header; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x06002E1A RID: 11802 RVA: 0x00096504 File Offset: 0x00094704
		// (set) Token: 0x06002E1B RID: 11803 RVA: 0x0009652D File Offset: 0x0009472D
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

		/// <summary>Gets the <see cref="T:System.Web.UI.HtmlTextWriterTag" /> value for the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		/// <returns>Always returns <see langword="HtmlTextWriterTag.Table" />.</returns>
		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x06002E1C RID: 11804 RVA: 0x0008BA71 File Offset: 0x00089C71
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.Table;
			}
		}

		/// <summary>Gets or sets the virtual number of items in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control when custom paging is used.</summary>
		/// <returns>The virtual number of items in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control when custom paging is used.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified value is a negative number. </exception>
		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x06002E1D RID: 11805 RVA: 0x00096548 File Offset: 0x00094748
		// (set) Token: 0x06002E1E RID: 11806 RVA: 0x00096571 File Offset: 0x00094771
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("DataGrid_VisibleItemCount")]
		public virtual int VirtualItemCount
		{
			get
			{
				object obj = this.ViewState["VirtualItemCount"];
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
				this.ViewState["VirtualItemCount"] = value;
			}
		}

		/// <summary>Occurs when the <see langword="Cancel" /> button is clicked for an item in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		// Token: 0x1400006C RID: 108
		// (add) Token: 0x06002E1F RID: 11807 RVA: 0x00096598 File Offset: 0x00094798
		// (remove) Token: 0x06002E20 RID: 11808 RVA: 0x000965AB File Offset: 0x000947AB
		[WebCategory("Action")]
		[WebSysDescription("DataGrid_OnCancelCommand")]
		public event DataGridCommandEventHandler CancelCommand
		{
			add
			{
				base.Events.AddHandler(DataGrid.EventCancelCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGrid.EventCancelCommand, value);
			}
		}

		/// <summary>Occurs when the Delete button is clicked for an item in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		// Token: 0x1400006D RID: 109
		// (add) Token: 0x06002E21 RID: 11809 RVA: 0x000965BE File Offset: 0x000947BE
		// (remove) Token: 0x06002E22 RID: 11810 RVA: 0x000965D1 File Offset: 0x000947D1
		[WebCategory("Action")]
		[WebSysDescription("DataGrid_OnDeleteCommand")]
		public event DataGridCommandEventHandler DeleteCommand
		{
			add
			{
				base.Events.AddHandler(DataGrid.EventDeleteCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGrid.EventDeleteCommand, value);
			}
		}

		/// <summary>Occurs when the Edit button is clicked for an item in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		// Token: 0x1400006E RID: 110
		// (add) Token: 0x06002E23 RID: 11811 RVA: 0x000965E4 File Offset: 0x000947E4
		// (remove) Token: 0x06002E24 RID: 11812 RVA: 0x000965F7 File Offset: 0x000947F7
		[WebCategory("Action")]
		[WebSysDescription("DataGrid_OnEditCommand")]
		public event DataGridCommandEventHandler EditCommand
		{
			add
			{
				base.Events.AddHandler(DataGrid.EventEditCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGrid.EventEditCommand, value);
			}
		}

		/// <summary>Occurs when any button is clicked in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		// Token: 0x1400006F RID: 111
		// (add) Token: 0x06002E25 RID: 11813 RVA: 0x0009660A File Offset: 0x0009480A
		// (remove) Token: 0x06002E26 RID: 11814 RVA: 0x0009661D File Offset: 0x0009481D
		[WebCategory("Action")]
		[WebSysDescription("DataGrid_OnItemCommand")]
		public event DataGridCommandEventHandler ItemCommand
		{
			add
			{
				base.Events.AddHandler(DataGrid.EventItemCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGrid.EventItemCommand, value);
			}
		}

		/// <summary>Occurs on the server when an item in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control is created.</summary>
		// Token: 0x14000070 RID: 112
		// (add) Token: 0x06002E27 RID: 11815 RVA: 0x00096630 File Offset: 0x00094830
		// (remove) Token: 0x06002E28 RID: 11816 RVA: 0x00096643 File Offset: 0x00094843
		[WebCategory("Behavior")]
		[WebSysDescription("DataControls_OnItemCreated")]
		public event DataGridItemEventHandler ItemCreated
		{
			add
			{
				base.Events.AddHandler(DataGrid.EventItemCreated, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGrid.EventItemCreated, value);
			}
		}

		/// <summary>Occurs after an item is data bound to the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		// Token: 0x14000071 RID: 113
		// (add) Token: 0x06002E29 RID: 11817 RVA: 0x00096656 File Offset: 0x00094856
		// (remove) Token: 0x06002E2A RID: 11818 RVA: 0x00096669 File Offset: 0x00094869
		[WebCategory("Behavior")]
		[WebSysDescription("DataControls_OnItemDataBound")]
		public event DataGridItemEventHandler ItemDataBound
		{
			add
			{
				base.Events.AddHandler(DataGrid.EventItemDataBound, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGrid.EventItemDataBound, value);
			}
		}

		/// <summary>Occurs when one of the page selection elements is clicked.</summary>
		// Token: 0x14000072 RID: 114
		// (add) Token: 0x06002E2B RID: 11819 RVA: 0x0009667C File Offset: 0x0009487C
		// (remove) Token: 0x06002E2C RID: 11820 RVA: 0x0009668F File Offset: 0x0009488F
		[WebCategory("Action")]
		[WebSysDescription("DataGrid_OnPageIndexChanged")]
		public event DataGridPageChangedEventHandler PageIndexChanged
		{
			add
			{
				base.Events.AddHandler(DataGrid.EventPageIndexChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGrid.EventPageIndexChanged, value);
			}
		}

		/// <summary>Occurs when a column is sorted.</summary>
		// Token: 0x14000073 RID: 115
		// (add) Token: 0x06002E2D RID: 11821 RVA: 0x000966A2 File Offset: 0x000948A2
		// (remove) Token: 0x06002E2E RID: 11822 RVA: 0x000966B5 File Offset: 0x000948B5
		[WebCategory("Action")]
		[WebSysDescription("DataGrid_OnSortCommand")]
		public event DataGridSortCommandEventHandler SortCommand
		{
			add
			{
				base.Events.AddHandler(DataGrid.EventSortCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGrid.EventSortCommand, value);
			}
		}

		/// <summary>Occurs when the Update button is clicked for an item in the <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		// Token: 0x14000074 RID: 116
		// (add) Token: 0x06002E2F RID: 11823 RVA: 0x000966C8 File Offset: 0x000948C8
		// (remove) Token: 0x06002E30 RID: 11824 RVA: 0x000966DB File Offset: 0x000948DB
		[WebCategory("Action")]
		[WebSysDescription("DataGrid_OnUpdateCommand")]
		public event DataGridCommandEventHandler UpdateCommand
		{
			add
			{
				base.Events.AddHandler(DataGrid.EventUpdateCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataGrid.EventUpdateCommand, value);
			}
		}

		// Token: 0x06002E31 RID: 11825 RVA: 0x000966EE File Offset: 0x000948EE
		internal void StoreEnumerator(IEnumerator dataSource, object firstDataItem)
		{
			this.storedData = dataSource;
			this.firstDataItem = firstDataItem;
			this.storedDataValid = true;
		}

		// Token: 0x06002E32 RID: 11826 RVA: 0x00096708 File Offset: 0x00094908
		private ArrayList CreateAutoGeneratedColumns(PagedDataSource dataSource)
		{
			if (dataSource == null)
			{
				return null;
			}
			ArrayList arrayList = new ArrayList();
			bool flag = true;
			PropertyDescriptorCollection propertyDescriptorCollection = ((ITypedList)dataSource).GetItemProperties(new PropertyDescriptor[0]);
			if (propertyDescriptorCollection == null)
			{
				Type type = null;
				object obj = null;
				IEnumerable dataSource2 = dataSource.DataSource;
				Type type2 = dataSource2.GetType();
				PropertyInfo property = type2.GetProperty("Item", BindingFlags.Instance | BindingFlags.Public, null, null, new Type[] { typeof(int) }, null);
				if (property != null)
				{
					type = property.PropertyType;
				}
				if (type == null || type == typeof(object))
				{
					IEnumerator enumerator = dataSource.GetEnumerator();
					if (enumerator.MoveNext())
					{
						obj = enumerator.Current;
					}
					else
					{
						flag = false;
					}
					if (obj != null)
					{
						type = obj.GetType();
					}
					this.StoreEnumerator(enumerator, obj);
				}
				if (obj != null && obj is ICustomTypeDescriptor)
				{
					propertyDescriptorCollection = TypeDescriptor.GetProperties(obj);
				}
				else if (type != null)
				{
					if (BaseDataList.IsBindableType(type))
					{
						BoundColumn boundColumn = new BoundColumn();
						((IStateManager)boundColumn).TrackViewState();
						boundColumn.HeaderText = "Item";
						boundColumn.DataField = BoundColumn.thisExpr;
						boundColumn.SortExpression = "Item";
						boundColumn.SetOwner(this);
						arrayList.Add(boundColumn);
					}
					else
					{
						propertyDescriptorCollection = TypeDescriptor.GetProperties(type);
					}
				}
			}
			if (propertyDescriptorCollection != null && propertyDescriptorCollection.Count != 0)
			{
				foreach (object obj2 in propertyDescriptorCollection)
				{
					PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj2;
					Type propertyType = propertyDescriptor.PropertyType;
					if (BaseDataList.IsBindableType(propertyType))
					{
						BoundColumn boundColumn2 = new BoundColumn();
						((IStateManager)boundColumn2).TrackViewState();
						boundColumn2.HeaderText = propertyDescriptor.Name;
						boundColumn2.DataField = propertyDescriptor.Name;
						boundColumn2.SortExpression = propertyDescriptor.Name;
						boundColumn2.ReadOnly = propertyDescriptor.IsReadOnly;
						boundColumn2.SetOwner(this);
						arrayList.Add(boundColumn2);
					}
				}
			}
			if (arrayList.Count == 0 && flag)
			{
				throw new HttpException(SR.GetString("DataGrid_NoAutoGenColumns", new object[] { this.ID }));
			}
			return arrayList;
		}

		/// <summary>Creates the set of columns to be used to build up the control hierarchy. When <see cref="P:System.Web.UI.WebControls.DataGrid.AutoGenerateColumns" /> is true, the columns are created to match the data source and are appended to the set of columns defined in the <see cref="P:System.Web.UI.WebControls.DataGrid.Columns" /> collection.</summary>
		/// <param name="dataSource">The data source being used to create the control hierarchy </param>
		/// <param name="useDataSource">Whether to use the data source to generate columns automatically or to use saved state. </param>
		/// <returns>An <see cref="T:System.Collections.ArrayList" /> containing the effective set of columns in the right order.</returns>
		// Token: 0x06002E33 RID: 11827 RVA: 0x00096938 File Offset: 0x00094B38
		protected virtual ArrayList CreateColumnSet(PagedDataSource dataSource, bool useDataSource)
		{
			ArrayList arrayList = new ArrayList();
			DataGridColumn[] array = new DataGridColumn[this.Columns.Count];
			this.Columns.CopyTo(array, 0);
			for (int i = 0; i < array.Length; i++)
			{
				arrayList.Add(array[i]);
			}
			if (this.AutoGenerateColumns)
			{
				ArrayList arrayList2;
				if (useDataSource)
				{
					arrayList2 = this.CreateAutoGeneratedColumns(dataSource);
					this.autoGenColumnsArray = arrayList2;
				}
				else
				{
					arrayList2 = this.autoGenColumnsArray;
				}
				if (arrayList2 != null)
				{
					int count = arrayList2.Count;
					for (int i = 0; i < count; i++)
					{
						arrayList.Add(arrayList2[i]);
					}
				}
			}
			return arrayList;
		}

		/// <summary>Creates the control hierarchy that is used to render the <see cref="T:System.Web.UI.WebControls.DataGrid" />.</summary>
		/// <param name="useDataSource">Whether to use the data source to generate columns automatically or to use saved state. </param>
		/// <exception cref="T:System.Web.HttpException">
		///         <paramref name="useDataSource" /> is <see langword="true" />, the value of <see cref="P:System.Web.UI.WebControls.DataGrid.VirtualItemCount" /> is not set, and the selected data source does not implement the <see cref="T:System.Collections.ICollection" /> interface.- or -
		///         <paramref name="useDataSource" /> is <see langword="true" /> and the data source has an invalid <see cref="P:System.Web.UI.WebControls.PagedDataSource.CurrentPageIndex" /> property.</exception>
		// Token: 0x06002E34 RID: 11828 RVA: 0x000969D0 File Offset: 0x00094BD0
		protected override void CreateControlHierarchy(bool useDataSource)
		{
			this.pagedDataSource = this.CreatePagedDataSource();
			IEnumerator enumerator = null;
			int num = -1;
			ArrayList dataKeysArray = base.DataKeysArray;
			ArrayList arrayList = null;
			if (this.itemsArray != null)
			{
				this.itemsArray.Clear();
			}
			else
			{
				this.itemsArray = new ArrayList();
			}
			this.itemsCollection = null;
			if (!useDataSource)
			{
				num = (int)this.ViewState["_!ItemCount"];
				int num2 = (int)this.ViewState["_!DataSourceItemCount"];
				if (num != -1)
				{
					if (this.pagedDataSource.IsCustomPagingEnabled)
					{
						this.pagedDataSource.DataSource = new DummyDataSource(num);
					}
					else
					{
						this.pagedDataSource.DataSource = new DummyDataSource(num2);
					}
					enumerator = this.pagedDataSource.GetEnumerator();
					arrayList = this.CreateColumnSet(null, false);
					this.itemsArray.Capacity = num;
				}
			}
			else
			{
				dataKeysArray.Clear();
				IEnumerable data = this.GetData();
				if (data != null)
				{
					ICollection collection = data as ICollection;
					if (collection == null && this.pagedDataSource.IsPagingEnabled && !this.pagedDataSource.IsCustomPagingEnabled)
					{
						throw new HttpException(SR.GetString("DataGrid_Missing_VirtualItemCount", new object[] { this.ID }));
					}
					this.pagedDataSource.DataSource = data;
					if (this.pagedDataSource.IsPagingEnabled && (this.pagedDataSource.CurrentPageIndex < 0 || this.pagedDataSource.CurrentPageIndex >= this.pagedDataSource.PageCount))
					{
						throw new HttpException(SR.GetString("Invalid_CurrentPageIndex"));
					}
					arrayList = this.CreateColumnSet(this.pagedDataSource, useDataSource);
					if (this.storedDataValid)
					{
						enumerator = this.storedData;
					}
					else
					{
						enumerator = this.pagedDataSource.GetEnumerator();
					}
					if (collection != null)
					{
						int count = this.pagedDataSource.Count;
						dataKeysArray.Capacity = count;
						this.itemsArray.Capacity = count;
					}
				}
			}
			int num3 = 0;
			if (arrayList != null)
			{
				num3 = arrayList.Count;
			}
			if (num3 > 0)
			{
				DataGridColumn[] array = new DataGridColumn[num3];
				arrayList.CopyTo(array, 0);
				Table table = new ChildTable(string.IsNullOrEmpty(this.ID) ? null : this.ClientID);
				this.Controls.Add(table);
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Initialize();
				}
				TableRowCollection rows = table.Rows;
				int num4 = 0;
				int num5 = 0;
				string dataKeyField = this.DataKeyField;
				bool flag = useDataSource && dataKeyField.Length != 0;
				bool isPagingEnabled = this.pagedDataSource.IsPagingEnabled;
				int editItemIndex = this.EditItemIndex;
				int selectedIndex = this.SelectedIndex;
				if (this.pagedDataSource.IsPagingEnabled)
				{
					num5 = this.pagedDataSource.FirstIndexInPage;
				}
				num = 0;
				if (isPagingEnabled)
				{
					this.CreateItem(-1, -1, ListItemType.Pager, false, null, array, rows, this.pagedDataSource);
				}
				this.CreateItem(-1, -1, ListItemType.Header, useDataSource, null, array, rows, null);
				if (this.storedDataValid && this.firstDataItem != null)
				{
					if (flag)
					{
						object propertyValue = DataBinder.GetPropertyValue(this.firstDataItem, dataKeyField);
						dataKeysArray.Add(propertyValue);
					}
					ListItemType listItemType = ListItemType.Item;
					if (num4 == editItemIndex)
					{
						listItemType = ListItemType.EditItem;
					}
					else if (num4 == selectedIndex)
					{
						listItemType = ListItemType.SelectedItem;
					}
					DataGridItem dataGridItem = this.CreateItem(0, num5, listItemType, useDataSource, this.firstDataItem, array, rows, null);
					this.itemsArray.Add(dataGridItem);
					num++;
					num4++;
					num5++;
					this.storedDataValid = false;
					this.firstDataItem = null;
				}
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					if (flag)
					{
						object propertyValue2 = DataBinder.GetPropertyValue(obj, dataKeyField);
						dataKeysArray.Add(propertyValue2);
					}
					ListItemType listItemType = ListItemType.Item;
					if (num4 == editItemIndex)
					{
						listItemType = ListItemType.EditItem;
					}
					else if (num4 == selectedIndex)
					{
						listItemType = ListItemType.SelectedItem;
					}
					else if (num4 % 2 != 0)
					{
						listItemType = ListItemType.AlternatingItem;
					}
					DataGridItem dataGridItem = this.CreateItem(num4, num5, listItemType, useDataSource, obj, array, rows, null);
					this.itemsArray.Add(dataGridItem);
					num++;
					num5++;
					num4++;
				}
				this.CreateItem(-1, -1, ListItemType.Footer, useDataSource, null, array, rows, null);
				if (isPagingEnabled)
				{
					this.CreateItem(-1, -1, ListItemType.Pager, false, null, array, rows, this.pagedDataSource);
				}
			}
			if (useDataSource)
			{
				if (enumerator != null)
				{
					this.ViewState["_!ItemCount"] = num;
					if (this.pagedDataSource.IsPagingEnabled)
					{
						this.ViewState["PageCount"] = this.pagedDataSource.PageCount;
						this.ViewState["_!DataSourceItemCount"] = this.pagedDataSource.DataSourceCount;
					}
					else
					{
						this.ViewState["PageCount"] = 1;
						this.ViewState["_!DataSourceItemCount"] = num;
					}
				}
				else
				{
					this.ViewState["_!ItemCount"] = -1;
					this.ViewState["_!DataSourceItemCount"] = -1;
					this.ViewState["PageCount"] = 0;
				}
			}
			this.pagedDataSource = null;
		}

		/// <summary>Creates new control style.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> the represents the new style.</returns>
		// Token: 0x06002E35 RID: 11829 RVA: 0x00096ED0 File Offset: 0x000950D0
		protected override Style CreateControlStyle()
		{
			return new TableStyle
			{
				GridLines = GridLines.Both,
				CellSpacing = 0
			};
		}

		// Token: 0x06002E36 RID: 11830 RVA: 0x00096EF4 File Offset: 0x000950F4
		private DataGridItem CreateItem(int itemIndex, int dataSourceIndex, ListItemType itemType, bool dataBind, object dataItem, DataGridColumn[] columns, TableRowCollection rows, PagedDataSource pagedDataSource)
		{
			DataGridItem dataGridItem = this.CreateItem(itemIndex, dataSourceIndex, itemType);
			DataGridItemEventArgs e = new DataGridItemEventArgs(dataGridItem);
			if (itemType != ListItemType.Pager)
			{
				this.InitializeItem(dataGridItem, columns);
				if (dataBind)
				{
					dataGridItem.DataItem = dataItem;
				}
				this.OnItemCreated(e);
				rows.Add(dataGridItem);
				if (dataBind)
				{
					dataGridItem.DataBind();
					this.OnItemDataBound(e);
					dataGridItem.DataItem = null;
				}
			}
			else
			{
				this.InitializePager(dataGridItem, columns.Length, pagedDataSource);
				this.OnItemCreated(e);
				rows.Add(dataGridItem);
			}
			return dataGridItem;
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.WebControls.DataGridItem" /> object.</summary>
		/// <param name="itemIndex">The index for the <see cref="T:System.Web.UI.WebControls.DataGridItem" /> object.</param>
		/// <param name="dataSourceIndex">The index of the data item from the data source.</param>
		/// <param name="itemType">One of the <see cref="T:System.Web.UI.WebControls.ListItemType" /> values.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DataGridItem" /> object.</returns>
		// Token: 0x06002E37 RID: 11831 RVA: 0x00096F73 File Offset: 0x00095173
		protected virtual DataGridItem CreateItem(int itemIndex, int dataSourceIndex, ListItemType itemType)
		{
			return new DataGridItem(itemIndex, dataSourceIndex, itemType);
		}

		// Token: 0x06002E38 RID: 11832 RVA: 0x00096F80 File Offset: 0x00095180
		private PagedDataSource CreatePagedDataSource()
		{
			return new PagedDataSource
			{
				CurrentPageIndex = this.CurrentPageIndex,
				PageSize = this.PageSize,
				AllowPaging = this.AllowPaging,
				AllowCustomPaging = this.AllowCustomPaging,
				VirtualCount = this.VirtualItemCount
			};
		}

		/// <summary>Initializes the specified <see cref="T:System.Web.UI.WebControls.DataGridItem" /> object.</summary>
		/// <param name="item">The <see cref="T:System.Web.UI.WebControls.DataGridItem" /> to initialize.</param>
		/// <param name="columns">An array of <see cref="T:System.Web.UI.WebControls.DataGridColumn" /> objects that contains the columns in this <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</param>
		// Token: 0x06002E39 RID: 11833 RVA: 0x00096FD0 File Offset: 0x000951D0
		protected virtual void InitializeItem(DataGridItem item, DataGridColumn[] columns)
		{
			TableCellCollection cells = item.Cells;
			for (int i = 0; i < columns.Length; i++)
			{
				TableCell tableCell;
				if (item.ItemType == ListItemType.Header && this.UseAccessibleHeader)
				{
					tableCell = new TableHeaderCell();
					tableCell.Attributes["scope"] = "col";
				}
				else
				{
					tableCell = new TableCell();
				}
				columns[i].InitializeCell(tableCell, i, item.ItemType);
				cells.Add(tableCell);
			}
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.WebControls.DataGridItem" /> object that contains the paging UI.</summary>
		/// <param name="item">The <see cref="T:System.Web.UI.WebControls.DataGridItem" /> that contains the pager.</param>
		/// <param name="columnSpan">The number of columns to span the pager.</param>
		/// <param name="pagedDataSource">A <see cref="T:System.Web.UI.WebControls.PagedDataSource" /> that contains the properties for the pager.</param>
		// Token: 0x06002E3A RID: 11834 RVA: 0x00097040 File Offset: 0x00095240
		protected virtual void InitializePager(DataGridItem item, int columnSpan, PagedDataSource pagedDataSource)
		{
			TableCell tableCell = new TableCell();
			if (columnSpan > 1)
			{
				tableCell.ColumnSpan = columnSpan;
			}
			DataGridPagerStyle dataGridPagerStyle = this.PagerStyle;
			if (dataGridPagerStyle.Mode == PagerMode.NextPrev)
			{
				if (!pagedDataSource.IsFirstPage)
				{
					LinkButton linkButton = new DataGridLinkButton();
					linkButton.Text = dataGridPagerStyle.PrevPageText;
					linkButton.CommandName = "Page";
					linkButton.CommandArgument = "Prev";
					linkButton.CausesValidation = false;
					tableCell.Controls.Add(linkButton);
				}
				else
				{
					Label label = new Label();
					label.Text = dataGridPagerStyle.PrevPageText;
					tableCell.Controls.Add(label);
				}
				tableCell.Controls.Add(new LiteralControl("&nbsp;"));
				if (!pagedDataSource.IsLastPage)
				{
					LinkButton linkButton2 = new DataGridLinkButton();
					linkButton2.Text = dataGridPagerStyle.NextPageText;
					linkButton2.CommandName = "Page";
					linkButton2.CommandArgument = "Next";
					linkButton2.CausesValidation = false;
					tableCell.Controls.Add(linkButton2);
				}
				else
				{
					Label label2 = new Label();
					label2.Text = dataGridPagerStyle.NextPageText;
					tableCell.Controls.Add(label2);
				}
			}
			else
			{
				int pageCount = pagedDataSource.PageCount;
				int num = pagedDataSource.CurrentPageIndex + 1;
				int pageButtonCount = dataGridPagerStyle.PageButtonCount;
				int num2 = pageButtonCount;
				if (pageCount < num2)
				{
					num2 = pageCount;
				}
				int num3 = 1;
				int num4 = num2;
				if (num > num4)
				{
					int num5 = pagedDataSource.CurrentPageIndex / pageButtonCount;
					num3 = num5 * pageButtonCount + 1;
					num4 = num3 + pageButtonCount - 1;
					if (num4 > pageCount)
					{
						num4 = pageCount;
					}
					if (num4 - num3 + 1 < pageButtonCount)
					{
						num3 = Math.Max(1, num4 - pageButtonCount + 1);
					}
				}
				if (num3 != 1)
				{
					LinkButton linkButton3 = new DataGridLinkButton();
					linkButton3.Text = "...";
					linkButton3.CommandName = "Page";
					linkButton3.CommandArgument = (num3 - 1).ToString(NumberFormatInfo.InvariantInfo);
					linkButton3.CausesValidation = false;
					tableCell.Controls.Add(linkButton3);
					tableCell.Controls.Add(new LiteralControl("&nbsp;"));
				}
				for (int i = num3; i <= num4; i++)
				{
					string text = i.ToString(NumberFormatInfo.InvariantInfo);
					if (i == num)
					{
						Label label3 = new Label();
						label3.Text = text;
						tableCell.Controls.Add(label3);
					}
					else
					{
						LinkButton linkButton3 = new DataGridLinkButton();
						linkButton3.Text = text;
						linkButton3.CommandName = "Page";
						linkButton3.CommandArgument = text;
						linkButton3.CausesValidation = false;
						tableCell.Controls.Add(linkButton3);
					}
					if (i < num4)
					{
						tableCell.Controls.Add(new LiteralControl("&nbsp;"));
					}
				}
				if (pageCount > num4)
				{
					tableCell.Controls.Add(new LiteralControl("&nbsp;"));
					LinkButton linkButton3 = new DataGridLinkButton();
					linkButton3.Text = "...";
					linkButton3.CommandName = "Page";
					linkButton3.CommandArgument = (num4 + 1).ToString(NumberFormatInfo.InvariantInfo);
					linkButton3.CausesValidation = false;
					tableCell.Controls.Add(linkButton3);
				}
			}
			item.Cells.Add(tableCell);
		}

		/// <summary>Loads a saved state of the <see cref="T:System.Web.UI.WebControls.DataGrid" />.</summary>
		/// <param name="savedState">A saved state of the <see cref="T:System.Web.UI.WebControls.DataGrid" />. </param>
		// Token: 0x06002E3B RID: 11835 RVA: 0x00097350 File Offset: 0x00095550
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
					((IStateManager)this.Columns).LoadViewState(array[1]);
				}
				if (array[2] != null)
				{
					((IStateManager)this.PagerStyle).LoadViewState(array[2]);
				}
				if (array[3] != null)
				{
					((IStateManager)this.HeaderStyle).LoadViewState(array[3]);
				}
				if (array[4] != null)
				{
					((IStateManager)this.FooterStyle).LoadViewState(array[4]);
				}
				if (array[5] != null)
				{
					((IStateManager)this.ItemStyle).LoadViewState(array[5]);
				}
				if (array[6] != null)
				{
					((IStateManager)this.AlternatingItemStyle).LoadViewState(array[6]);
				}
				if (array[7] != null)
				{
					((IStateManager)this.SelectedItemStyle).LoadViewState(array[7]);
				}
				if (array[8] != null)
				{
					((IStateManager)this.EditItemStyle).LoadViewState(array[8]);
				}
				if (array[9] != null)
				{
					((IStateManager)base.ControlStyle).LoadViewState(array[9]);
				}
				if (array[10] != null)
				{
					object[] array2 = (object[])array[10];
					int num = array2.Length;
					if (num != 0)
					{
						this.autoGenColumnsArray = new ArrayList();
					}
					else
					{
						this.autoGenColumnsArray = null;
					}
					for (int i = 0; i < num; i++)
					{
						BoundColumn boundColumn = new BoundColumn();
						((IStateManager)boundColumn).TrackViewState();
						((IStateManager)boundColumn).LoadViewState(array2[i]);
						boundColumn.SetOwner(this);
						this.autoGenColumnsArray.Add(boundColumn);
					}
				}
			}
		}

		/// <summary>Passes the event raised by a control within the container up the page's UI server control hierarchy.</summary>
		/// <param name="source">The source of the event. </param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains event data.</param>
		/// <returns>
		///     <see langword="true" /> to indicate that this method is passing an event raised by a control within the container up the page's UI server control hierarchy; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002E3C RID: 11836 RVA: 0x0009748C File Offset: 0x0009568C
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			bool flag = false;
			if (e is DataGridCommandEventArgs)
			{
				DataGridCommandEventArgs e2 = (DataGridCommandEventArgs)e;
				this.OnItemCommand(e2);
				flag = true;
				string commandName = e2.CommandName;
				if (StringUtil.EqualsIgnoreCase(commandName, "Select"))
				{
					this.SelectedIndex = e2.Item.ItemIndex;
					this.OnSelectedIndexChanged(EventArgs.Empty);
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "Page"))
				{
					string text = (string)e2.CommandArgument;
					int num = this.CurrentPageIndex;
					if (StringUtil.EqualsIgnoreCase(text, "Next"))
					{
						num++;
					}
					else if (StringUtil.EqualsIgnoreCase(text, "Prev"))
					{
						num--;
					}
					else
					{
						num = int.Parse(text, CultureInfo.InvariantCulture) - 1;
					}
					DataGridPageChangedEventArgs e3 = new DataGridPageChangedEventArgs(source, num);
					this.OnPageIndexChanged(e3);
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "Sort"))
				{
					DataGridSortCommandEventArgs e4 = new DataGridSortCommandEventArgs(source, e2);
					this.OnSortCommand(e4);
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "Edit"))
				{
					this.OnEditCommand(e2);
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "Update"))
				{
					this.OnUpdateCommand(e2);
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "Cancel"))
				{
					this.OnCancelCommand(e2);
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "Delete"))
				{
					this.OnDeleteCommand(e2);
				}
			}
			return flag;
		}

		// Token: 0x06002E3D RID: 11837 RVA: 0x000975D0 File Offset: 0x000957D0
		internal void OnColumnsChanged()
		{
			if (base.Initialized)
			{
				base.RequiresDataBinding = true;
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DataGrid.CancelCommand" /> event. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DataGridCommandEventArgs" /> that contains event data. </param>
		// Token: 0x06002E3E RID: 11838 RVA: 0x000975E4 File Offset: 0x000957E4
		protected virtual void OnCancelCommand(DataGridCommandEventArgs e)
		{
			DataGridCommandEventHandler dataGridCommandEventHandler = (DataGridCommandEventHandler)base.Events[DataGrid.EventCancelCommand];
			if (dataGridCommandEventHandler != null)
			{
				dataGridCommandEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DataGrid.DeleteCommand" /> event. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DataGridCommandEventArgs" /> that contains event data. </param>
		// Token: 0x06002E3F RID: 11839 RVA: 0x00097614 File Offset: 0x00095814
		protected virtual void OnDeleteCommand(DataGridCommandEventArgs e)
		{
			DataGridCommandEventHandler dataGridCommandEventHandler = (DataGridCommandEventHandler)base.Events[DataGrid.EventDeleteCommand];
			if (dataGridCommandEventHandler != null)
			{
				dataGridCommandEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DataGrid.EditCommand" /> event. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DataGridCommandEventArgs" /> that contains event data. </param>
		// Token: 0x06002E40 RID: 11840 RVA: 0x00097644 File Offset: 0x00095844
		protected virtual void OnEditCommand(DataGridCommandEventArgs e)
		{
			DataGridCommandEventHandler dataGridCommandEventHandler = (DataGridCommandEventHandler)base.Events[DataGrid.EventEditCommand];
			if (dataGridCommandEventHandler != null)
			{
				dataGridCommandEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DataGrid.ItemCommand" /> event. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DataGridCommandEventArgs" /> that contains event data. </param>
		// Token: 0x06002E41 RID: 11841 RVA: 0x00097674 File Offset: 0x00095874
		protected virtual void OnItemCommand(DataGridCommandEventArgs e)
		{
			DataGridCommandEventHandler dataGridCommandEventHandler = (DataGridCommandEventHandler)base.Events[DataGrid.EventItemCommand];
			if (dataGridCommandEventHandler != null)
			{
				dataGridCommandEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DataGrid.ItemCreated" /> event. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DataGridItemEventArgs" /> that contains event data. </param>
		// Token: 0x06002E42 RID: 11842 RVA: 0x000976A4 File Offset: 0x000958A4
		protected virtual void OnItemCreated(DataGridItemEventArgs e)
		{
			DataGridItemEventHandler dataGridItemEventHandler = (DataGridItemEventHandler)base.Events[DataGrid.EventItemCreated];
			if (dataGridItemEventHandler != null)
			{
				dataGridItemEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DataGrid.ItemDataBound" /> event. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DataGridItemEventArgs" /> that contains event data. </param>
		// Token: 0x06002E43 RID: 11843 RVA: 0x000976D4 File Offset: 0x000958D4
		protected virtual void OnItemDataBound(DataGridItemEventArgs e)
		{
			DataGridItemEventHandler dataGridItemEventHandler = (DataGridItemEventHandler)base.Events[DataGrid.EventItemDataBound];
			if (dataGridItemEventHandler != null)
			{
				dataGridItemEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DataGrid.PageIndexChanged" /> event. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DataGridPageChangedEventArgs" /> that contains event data. </param>
		// Token: 0x06002E44 RID: 11844 RVA: 0x00097704 File Offset: 0x00095904
		protected virtual void OnPageIndexChanged(DataGridPageChangedEventArgs e)
		{
			DataGridPageChangedEventHandler dataGridPageChangedEventHandler = (DataGridPageChangedEventHandler)base.Events[DataGrid.EventPageIndexChanged];
			if (dataGridPageChangedEventHandler != null)
			{
				dataGridPageChangedEventHandler(this, e);
			}
		}

		// Token: 0x06002E45 RID: 11845 RVA: 0x00006164 File Offset: 0x00004364
		internal void OnPagerChanged()
		{
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DataGrid.SortCommand" /> event. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DataGridSortCommandEventArgs" /> that contains event data. </param>
		// Token: 0x06002E46 RID: 11846 RVA: 0x00097734 File Offset: 0x00095934
		protected virtual void OnSortCommand(DataGridSortCommandEventArgs e)
		{
			DataGridSortCommandEventHandler dataGridSortCommandEventHandler = (DataGridSortCommandEventHandler)base.Events[DataGrid.EventSortCommand];
			if (dataGridSortCommandEventHandler != null)
			{
				dataGridSortCommandEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DataGrid.UpdateCommand" /> event. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.DataGridCommandEventArgs" /> that contains event data. </param>
		// Token: 0x06002E47 RID: 11847 RVA: 0x00097764 File Offset: 0x00095964
		protected virtual void OnUpdateCommand(DataGridCommandEventArgs e)
		{
			DataGridCommandEventHandler dataGridCommandEventHandler = (DataGridCommandEventHandler)base.Events[DataGrid.EventUpdateCommand];
			if (dataGridCommandEventHandler != null)
			{
				dataGridCommandEventHandler(this, e);
			}
		}

		/// <summary>Sets up the control hierarchy for this <see cref="T:System.Web.UI.WebControls.DataGrid" /> control.</summary>
		// Token: 0x06002E48 RID: 11848 RVA: 0x00097794 File Offset: 0x00095994
		protected internal override void PrepareControlHierarchy()
		{
			if (this.Controls.Count == 0)
			{
				return;
			}
			Table table = (Table)this.Controls[0];
			table.CopyBaseAttributes(this);
			table.Caption = this.Caption;
			table.CaptionAlign = this.CaptionAlign;
			if (base.ControlStyleCreated)
			{
				table.ApplyStyle(base.ControlStyle);
			}
			else
			{
				table.GridLines = GridLines.Both;
				table.CellSpacing = 0;
			}
			TableRowCollection rows = table.Rows;
			int count = rows.Count;
			if (count == 0)
			{
				return;
			}
			int count2 = this.Columns.Count;
			DataGridColumn[] array = new DataGridColumn[count2];
			if (count2 > 0)
			{
				this.Columns.CopyTo(array, 0);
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
			int num = 0;
			bool flag = true;
			int i = 0;
			while (i < count)
			{
				DataGridItem dataGridItem = (DataGridItem)rows[i];
				switch (dataGridItem.ItemType)
				{
				case ListItemType.Header:
					if (!this.ShowHeader)
					{
						dataGridItem.Visible = false;
					}
					else
					{
						if (this.headerStyle != null)
						{
							dataGridItem.MergeStyle(this.headerStyle);
							goto IL_029E;
						}
						goto IL_029E;
					}
					break;
				case ListItemType.Footer:
					if (this.ShowFooter)
					{
						dataGridItem.MergeStyle(this.footerStyle);
						goto IL_029E;
					}
					dataGridItem.Visible = false;
					break;
				case ListItemType.Item:
					dataGridItem.MergeStyle(this.itemStyle);
					goto IL_029E;
				case ListItemType.AlternatingItem:
					dataGridItem.MergeStyle(style);
					goto IL_029E;
				case ListItemType.SelectedItem:
				{
					Style style2 = new TableItemStyle();
					if (dataGridItem.ItemIndex % 2 != 0)
					{
						style2.CopyFrom(style);
					}
					else
					{
						style2.CopyFrom(this.itemStyle);
					}
					style2.CopyFrom(this.selectedItemStyle);
					dataGridItem.MergeStyle(style2);
					goto IL_029E;
				}
				case ListItemType.EditItem:
				{
					Style style3 = new TableItemStyle();
					if (dataGridItem.ItemIndex % 2 != 0)
					{
						style3.CopyFrom(style);
					}
					else
					{
						style3.CopyFrom(this.itemStyle);
					}
					if (dataGridItem.ItemIndex == this.SelectedIndex)
					{
						style3.CopyFrom(this.selectedItemStyle);
					}
					style3.CopyFrom(this.editItemStyle);
					dataGridItem.MergeStyle(style3);
					goto IL_029E;
				}
				case ListItemType.Separator:
					goto IL_029E;
				case ListItemType.Pager:
					if (this.pagerStyle.Visible)
					{
						if (i == 0)
						{
							if (!this.pagerStyle.IsPagerOnTop)
							{
								dataGridItem.Visible = false;
								break;
							}
						}
						else if (!this.pagerStyle.IsPagerOnBottom)
						{
							dataGridItem.Visible = false;
							break;
						}
						dataGridItem.MergeStyle(this.pagerStyle);
						goto IL_029E;
					}
					dataGridItem.Visible = false;
					break;
				default:
					goto IL_029E;
				}
				IL_0375:
				i++;
				continue;
				IL_029E:
				TableCellCollection cells = dataGridItem.Cells;
				int count3 = cells.Count;
				if (count2 <= 0 || dataGridItem.ItemType == ListItemType.Pager)
				{
					goto IL_0375;
				}
				int num2 = count3;
				if (count2 < count3)
				{
					num2 = count2;
				}
				for (int j = 0; j < num2; j++)
				{
					if (!array[j].Visible)
					{
						cells[j].Visible = false;
					}
					else
					{
						if (dataGridItem.ItemType == ListItemType.Item && flag)
						{
							num++;
						}
						ListItemType itemType = dataGridItem.ItemType;
						Style style4;
						if (itemType != ListItemType.Header)
						{
							if (itemType != ListItemType.Footer)
							{
								style4 = array[j].ItemStyleInternal;
							}
							else
							{
								style4 = array[j].FooterStyleInternal;
							}
						}
						else
						{
							style4 = array[j].HeaderStyleInternal;
						}
						cells[j].MergeStyle(style4);
					}
				}
				if (dataGridItem.ItemType == ListItemType.Item)
				{
					flag = false;
					goto IL_0375;
				}
				goto IL_0375;
			}
			if (this.Items.Count > 0 && num != this.Items[0].Cells.Count && this.AllowPaging)
			{
				for (int k = 0; k < count; k++)
				{
					DataGridItem dataGridItem2 = (DataGridItem)rows[k];
					if (dataGridItem2.ItemType == ListItemType.Pager && dataGridItem2.Cells.Count > 0)
					{
						dataGridItem2.Cells[0].ColumnSpan = num;
					}
				}
			}
		}

		/// <summary>Saves the current state of the <see cref="T:System.Web.UI.WebControls.DataGrid" />.</summary>
		/// <returns>The saved state of the <see cref="T:System.Web.UI.WebControls.DataGrid" />.</returns>
		// Token: 0x06002E49 RID: 11849 RVA: 0x00097BA0 File Offset: 0x00095DA0
		protected override object SaveViewState()
		{
			object obj = base.SaveViewState();
			object obj2 = ((this.columnCollection != null) ? ((IStateManager)this.columnCollection).SaveViewState() : null);
			object obj3 = ((this.pagerStyle != null) ? ((IStateManager)this.pagerStyle).SaveViewState() : null);
			object obj4 = ((this.headerStyle != null) ? ((IStateManager)this.headerStyle).SaveViewState() : null);
			object obj5 = ((this.footerStyle != null) ? ((IStateManager)this.footerStyle).SaveViewState() : null);
			object obj6 = ((this.itemStyle != null) ? ((IStateManager)this.itemStyle).SaveViewState() : null);
			object obj7 = ((this.alternatingItemStyle != null) ? ((IStateManager)this.alternatingItemStyle).SaveViewState() : null);
			object obj8 = ((this.selectedItemStyle != null) ? ((IStateManager)this.selectedItemStyle).SaveViewState() : null);
			object obj9 = ((this.editItemStyle != null) ? ((IStateManager)this.editItemStyle).SaveViewState() : null);
			object obj10 = (base.ControlStyleCreated ? ((IStateManager)base.ControlStyle).SaveViewState() : null);
			object[] array = null;
			if (this.autoGenColumnsArray != null && this.autoGenColumnsArray.Count != 0)
			{
				array = new object[this.autoGenColumnsArray.Count];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = ((IStateManager)this.autoGenColumnsArray[i]).SaveViewState();
				}
			}
			return new object[]
			{
				obj, obj2, obj3, obj4, obj5, obj6, obj7, obj8, obj9, obj10,
				array
			};
		}

		/// <summary>Marks the starting point to begin tracking and saving changes to the control as part of the control view state.</summary>
		// Token: 0x06002E4A RID: 11850 RVA: 0x00097D30 File Offset: 0x00095F30
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this.columnCollection != null)
			{
				((IStateManager)this.columnCollection).TrackViewState();
			}
			if (this.pagerStyle != null)
			{
				((IStateManager)this.pagerStyle).TrackViewState();
			}
			if (this.headerStyle != null)
			{
				((IStateManager)this.headerStyle).TrackViewState();
			}
			if (this.footerStyle != null)
			{
				((IStateManager)this.footerStyle).TrackViewState();
			}
			if (this.itemStyle != null)
			{
				((IStateManager)this.itemStyle).TrackViewState();
			}
			if (this.alternatingItemStyle != null)
			{
				((IStateManager)this.alternatingItemStyle).TrackViewState();
			}
			if (this.selectedItemStyle != null)
			{
				((IStateManager)this.selectedItemStyle).TrackViewState();
			}
			if (this.editItemStyle != null)
			{
				((IStateManager)this.editItemStyle).TrackViewState();
			}
			if (base.ControlStyleCreated)
			{
				((IStateManager)base.ControlStyle).TrackViewState();
			}
		}

		// Token: 0x04001FC3 RID: 8131
		private static readonly object EventCancelCommand = new object();

		// Token: 0x04001FC4 RID: 8132
		private static readonly object EventDeleteCommand = new object();

		// Token: 0x04001FC5 RID: 8133
		private static readonly object EventEditCommand = new object();

		// Token: 0x04001FC6 RID: 8134
		private static readonly object EventItemCommand = new object();

		// Token: 0x04001FC7 RID: 8135
		private static readonly object EventItemCreated = new object();

		// Token: 0x04001FC8 RID: 8136
		private static readonly object EventItemDataBound = new object();

		// Token: 0x04001FC9 RID: 8137
		private static readonly object EventPageIndexChanged = new object();

		// Token: 0x04001FCA RID: 8138
		private static readonly object EventSortCommand = new object();

		// Token: 0x04001FCB RID: 8139
		private static readonly object EventUpdateCommand = new object();

		/// <summary>Represents the Sort command name. This field is read-only.</summary>
		// Token: 0x04001FCC RID: 8140
		public const string SortCommandName = "Sort";

		/// <summary>Represents the Select command name. This field is read-only.</summary>
		// Token: 0x04001FCD RID: 8141
		public const string SelectCommandName = "Select";

		/// <summary>Represents the Edit command name. This field is read-only.</summary>
		// Token: 0x04001FCE RID: 8142
		public const string EditCommandName = "Edit";

		/// <summary>Represents the Delete command name. This field is read-only.</summary>
		// Token: 0x04001FCF RID: 8143
		public const string DeleteCommandName = "Delete";

		/// <summary>Represents the Update command name. This field is read-only.</summary>
		// Token: 0x04001FD0 RID: 8144
		public const string UpdateCommandName = "Update";

		/// <summary>Represents the <see langword="Cancel" /> command name. This field is read-only.</summary>
		// Token: 0x04001FD1 RID: 8145
		public const string CancelCommandName = "Cancel";

		/// <summary>Represents the Page command name. This field is read-only.</summary>
		// Token: 0x04001FD2 RID: 8146
		public const string PageCommandName = "Page";

		/// <summary>Represents the Next command argument. This field is read-only.</summary>
		// Token: 0x04001FD3 RID: 8147
		public const string NextPageCommandArgument = "Next";

		/// <summary>Represents the Prev command argument. This field is read-only.</summary>
		// Token: 0x04001FD4 RID: 8148
		public const string PrevPageCommandArgument = "Prev";

		// Token: 0x04001FD5 RID: 8149
		internal const string DataSourceItemCountViewStateKey = "_!DataSourceItemCount";

		// Token: 0x04001FD6 RID: 8150
		private IEnumerator storedData;

		// Token: 0x04001FD7 RID: 8151
		private object firstDataItem;

		// Token: 0x04001FD8 RID: 8152
		private bool storedDataValid;

		// Token: 0x04001FD9 RID: 8153
		private PagedDataSource pagedDataSource;

		// Token: 0x04001FDA RID: 8154
		private ArrayList columns;

		// Token: 0x04001FDB RID: 8155
		private DataGridColumnCollection columnCollection;

		// Token: 0x04001FDC RID: 8156
		private TableItemStyle headerStyle;

		// Token: 0x04001FDD RID: 8157
		private TableItemStyle footerStyle;

		// Token: 0x04001FDE RID: 8158
		private TableItemStyle itemStyle;

		// Token: 0x04001FDF RID: 8159
		private TableItemStyle alternatingItemStyle;

		// Token: 0x04001FE0 RID: 8160
		private TableItemStyle selectedItemStyle;

		// Token: 0x04001FE1 RID: 8161
		private TableItemStyle editItemStyle;

		// Token: 0x04001FE2 RID: 8162
		private DataGridPagerStyle pagerStyle;

		// Token: 0x04001FE3 RID: 8163
		private ArrayList itemsArray;

		// Token: 0x04001FE4 RID: 8164
		private DataGridItemCollection itemsCollection;

		// Token: 0x04001FE5 RID: 8165
		private ArrayList autoGenColumnsArray;
	}
}
