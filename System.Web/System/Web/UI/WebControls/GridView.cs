using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Security.Cryptography;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Displays the values of a data source in a table where each column represents a field and each row represents a record. The <see cref="T:System.Web.UI.WebControls.GridView" /> control enables you to select, sort, and edit these items.</summary>
	// Token: 0x02000414 RID: 1044
	[Designer("System.Web.UI.Design.WebControls.GridViewDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ControlValueProperty("SelectedValue")]
	[DefaultEvent("SelectedIndexChanged")]
	[SupportsEventValidation]
	[DataKeyProperty("SelectedPersistedDataKey")]
	public class GridView : CompositeDataBoundControl, IPostBackContainer, IPostBackEventHandler, ICallbackContainer, ICallbackEventHandler, IPersistedSelector, IDataKeysControl, IDataBoundListControl, IDataBoundControl, IFieldControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.GridView" /> class.</summary>
		// Token: 0x06003250 RID: 12880 RVA: 0x000A37B0 File Offset: 0x000A19B0
		public GridView()
		{
		}

		// Token: 0x06003251 RID: 12881 RVA: 0x000A37E3 File Offset: 0x000A19E3
		internal GridView(IStateFormatter2 stateFormatter)
		{
			this._stateFormatter = stateFormatter;
		}

		/// <summary>Gets or sets the name of the method to call in order to update data.</summary>
		/// <returns>The name of the method.</returns>
		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06003252 RID: 12882 RVA: 0x0009A0A3 File Offset: 0x000982A3
		// (set) Token: 0x06003253 RID: 12883 RVA: 0x0009A0AB File Offset: 0x000982AB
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

		/// <summary>Gets or sets the name of the method to call in order to delete data.</summary>
		/// <returns>The name of the method.</returns>
		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x06003254 RID: 12884 RVA: 0x0009A0B4 File Offset: 0x000982B4
		// (set) Token: 0x06003255 RID: 12885 RVA: 0x0009A0BC File Offset: 0x000982BC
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

		/// <summary>Gets or sets a value that indicates whether custom paging is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if custom paging is enabled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x06003256 RID: 12886 RVA: 0x000A3820 File Offset: 0x000A1A20
		// (set) Token: 0x06003257 RID: 12887 RVA: 0x00095F9D File Offset: 0x0009419D
		[WebCategory("Paging")]
		[DefaultValue(false)]
		[WebSysDescription("GridView_AllowCustomPaging")]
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

		/// <summary>Gets or sets a value indicating whether the paging feature is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if the paging feature is enabled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x06003258 RID: 12888 RVA: 0x000A384C File Offset: 0x000A1A4C
		// (set) Token: 0x06003259 RID: 12889 RVA: 0x000A3878 File Offset: 0x000A1A78
		[WebCategory("Paging")]
		[DefaultValue(false)]
		[WebSysDescription("GridView_AllowPaging")]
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

		/// <summary>Gets or sets a value indicating whether the sorting feature is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if the sorting feature is enabled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x0600325A RID: 12890 RVA: 0x000A38B8 File Offset: 0x000A1AB8
		// (set) Token: 0x0600325B RID: 12891 RVA: 0x000A38E4 File Offset: 0x000A1AE4
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("GridView_AllowSorting")]
		public virtual bool AllowSorting
		{
			get
			{
				object obj = this.ViewState["AllowSorting"];
				return obj != null && (bool)obj;
			}
			set
			{
				bool allowSorting = this.AllowSorting;
				if (value != allowSorting)
				{
					this.ViewState["AllowSorting"] = value;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that enables you to set the appearance of alternating data rows in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that represents the style of alternating data rows in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x0600325C RID: 12892 RVA: 0x000A3921 File Offset: 0x000A1B21
		[WebCategory("Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("GridView_AlternatingRowStyle")]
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

		/// <summary>Gets or sets a value indicating whether a <see cref="T:System.Web.UI.WebControls.CommandField" /> field column with a Delete button for each data row is automatically added to a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> to automatically add a <see cref="T:System.Web.UI.WebControls.CommandField" /> field column with a Delete button for each data row; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x0600325D RID: 12893 RVA: 0x000A3950 File Offset: 0x000A1B50
		// (set) Token: 0x0600325E RID: 12894 RVA: 0x000A397C File Offset: 0x000A1B7C
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("GridView_AutoGenerateDeleteButton")]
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

		/// <summary>Gets or sets a value indicating whether a <see cref="T:System.Web.UI.WebControls.CommandField" /> field column with an Edit button for each data row is automatically added to a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> to automatically add a <see cref="T:System.Web.UI.WebControls.CommandField" /> field column with an Edit button for each data row; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x0600325F RID: 12895 RVA: 0x000A39BC File Offset: 0x000A1BBC
		// (set) Token: 0x06003260 RID: 12896 RVA: 0x000A39E8 File Offset: 0x000A1BE8
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("GridView_AutoGenerateEditButton")]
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

		/// <summary>Gets or sets a value indicating whether a <see cref="T:System.Web.UI.WebControls.CommandField" /> field column with a Select button for each data row is automatically added to a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> to automatically add a <see cref="T:System.Web.UI.WebControls.CommandField" /> field column with a Select button for each data row; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x06003261 RID: 12897 RVA: 0x000A3A28 File Offset: 0x000A1C28
		// (set) Token: 0x06003262 RID: 12898 RVA: 0x000A3A54 File Offset: 0x000A1C54
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("GridView_AutoGenerateSelectButton")]
		public virtual bool AutoGenerateSelectButton
		{
			get
			{
				object obj = this.ViewState["AutoGenerateSelectButton"];
				return obj != null && (bool)obj;
			}
			set
			{
				bool autoGenerateSelectButton = this.AutoGenerateSelectButton;
				if (value != autoGenerateSelectButton)
				{
					this.ViewState["AutoGenerateSelectButton"] = value;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether bound fields are automatically created for each field in the data source.</summary>
		/// <returns>
		///     <see langword="true" /> to automatically create bound fields for each field in the data source; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x06003263 RID: 12899 RVA: 0x000A3A94 File Offset: 0x000A1C94
		// (set) Token: 0x06003264 RID: 12900 RVA: 0x000A3AC0 File Offset: 0x000A1CC0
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
				bool autoGenerateColumns = this.AutoGenerateColumns;
				if (value != autoGenerateColumns)
				{
					this.ViewState["AutoGenerateColumns"] = value;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		/// <summary>Gets or sets the URL to an image to display in the background of a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>The URL of an image to display in the background of the <see cref="T:System.Web.UI.WebControls.GridView" /> control. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x06003265 RID: 12901 RVA: 0x000960AD File Offset: 0x000942AD
		// (set) Token: 0x06003266 RID: 12902 RVA: 0x000960CD File Offset: 0x000942CD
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

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.GridViewRow" /> object that represents the bottom pager row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.GridViewRow" /> that represents the bottom pager row in the control.</returns>
		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06003267 RID: 12903 RVA: 0x000A3AFD File Offset: 0x000A1CFD
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual GridViewRow BottomPagerRow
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

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06003268 RID: 12904 RVA: 0x000A3B14 File Offset: 0x000A1D14
		private IOrderedDictionary BoundFieldValues
		{
			get
			{
				if (this._boundFieldValues == null)
				{
					int num = this.Columns.Count;
					if (this.AutoGenerateColumns)
					{
						num += 10;
					}
					this._boundFieldValues = new OrderedDictionary(num);
				}
				return this._boundFieldValues;
			}
		}

		/// <summary>Gets or sets the text to render in an HTML caption element in a <see cref="T:System.Web.UI.WebControls.GridView" /> control. This property is provided to make the control more accessible to users of assistive technology devices.</summary>
		/// <returns>A string that represents the text to render in an HTML caption element in a <see cref="T:System.Web.UI.WebControls.GridView" /> control. The default value is an empty string ("").</returns>
		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06003269 RID: 12905 RVA: 0x000A3B54 File Offset: 0x000A1D54
		// (set) Token: 0x0600326A RID: 12906 RVA: 0x000852C9 File Offset: 0x000834C9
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

		/// <summary>Gets or sets the horizontal or vertical position of the HTML caption element in a <see cref="T:System.Web.UI.WebControls.GridView" /> control. This property is provided to make the control more accessible to users of assistive technology devices.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.TableCaptionAlign" /> values. The default is <see langword="TableCaptionAlign.NotSet" />, which uses the browser's default setting.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified value is not one of the <see cref="T:System.Web.UI.WebControls.TableCaptionAlign" /> enumeration values.</exception>
		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x0600326B RID: 12907 RVA: 0x000A3B84 File Offset: 0x000A1D84
		// (set) Token: 0x0600326C RID: 12908 RVA: 0x00085305 File Offset: 0x00083505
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
		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x0600326D RID: 12909 RVA: 0x00085330 File Offset: 0x00083530
		// (set) Token: 0x0600326E RID: 12910 RVA: 0x0008534C File Offset: 0x0008354C
		[WebCategory("Layout")]
		[DefaultValue(-1)]
		[WebSysDescription("GridView_CellPadding")]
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
		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x0600326F RID: 12911 RVA: 0x0008535F File Offset: 0x0008355F
		// (set) Token: 0x06003270 RID: 12912 RVA: 0x0008537B File Offset: 0x0008357B
		[WebCategory("Layout")]
		[DefaultValue(0)]
		[WebSysDescription("GridView_CellSpacing")]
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

		/// <summary>Gets a collection of <see cref="T:System.Web.UI.WebControls.DataControlField" /> objects that represent the column fields in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DataControlFieldCollection" /> that contains all the column fields in the <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x06003271 RID: 12913 RVA: 0x000A3BB0 File Offset: 0x000A1DB0
		[DefaultValue(null)]
		[Editor("System.Web.UI.Design.WebControls.DataControlFieldTypeEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[MergableProperty(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebCategory("Default")]
		[WebSysDescription("DataControls_Columns")]
		public virtual DataControlFieldCollection Columns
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

		/// <summary>Gets or sets the control that will automatically generate the columns for a <see cref="T:System.Web.UI.WebControls.GridView" /> control that uses ASP.NET Dynamic Data features.</summary>
		/// <returns>The control that will automatically generate the columns for a <see cref="T:System.Web.UI.WebControls.GridView" /> control that uses ASP.NET Dynamic Data features.</returns>
		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x06003272 RID: 12914 RVA: 0x000A3C00 File Offset: 0x000A1E00
		// (set) Token: 0x06003273 RID: 12915 RVA: 0x000A3C08 File Offset: 0x000A1E08
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IAutoFieldGenerator ColumnsGenerator
		{
			get
			{
				return this._columnsGenerator;
			}
			set
			{
				this._columnsGenerator = value;
			}
		}

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x06003274 RID: 12916 RVA: 0x000A3C11 File Offset: 0x000A1E11
		private IAutoFieldGenerator ColumnsGeneratorInternal
		{
			get
			{
				return this.ColumnsGenerator ?? this._defaultColumnsGenerator;
			}
		}

		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x06003275 RID: 12917 RVA: 0x000A3C23 File Offset: 0x000A1E23
		private ArrayList DataKeysArrayList
		{
			get
			{
				if (this._dataKeysArrayList == null)
				{
					this._dataKeysArrayList = new ArrayList();
				}
				return this._dataKeysArrayList;
			}
		}

		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x06003276 RID: 12918 RVA: 0x000A3C3E File Offset: 0x000A1E3E
		private ArrayList ClientIDRowSuffixArrayList
		{
			get
			{
				if (this._clientIDRowSuffixArrayList == null)
				{
					this._clientIDRowSuffixArrayList = new ArrayList();
				}
				return this._clientIDRowSuffixArrayList;
			}
		}

		/// <summary>Gets a collection of <see cref="T:System.Web.UI.WebControls.DataKey" /> objects that represent the data key value of each row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DataKeyArray" /> that contains the data key of each row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x06003277 RID: 12919 RVA: 0x000A3C59 File Offset: 0x000A1E59
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("GridView_DataKeys")]
		public virtual DataKeyArray DataKeys
		{
			get
			{
				if (this._dataKeyArray == null)
				{
					this._dataKeyArray = new DataKeyArray(this.DataKeysArrayList);
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._dataKeyArray).TrackViewState();
					}
				}
				return this._dataKeyArray;
			}
		}

		/// <summary>Gets the data values that are used to uniquely identify each instance of a data-bound control when ASP.NET generates the <see cref="P:System.Web.UI.Control.ClientID" /> value.</summary>
		/// <returns>The data values that are used to uniquely identify each instance of a data-bound control when ASP.NET generates the <see cref="P:System.Web.UI.Control.ClientID" /> value.</returns>
		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x06003278 RID: 12920 RVA: 0x000A3C8D File Offset: 0x000A1E8D
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public DataKeyArray ClientIDRowSuffixDataKeys
		{
			get
			{
				if (this._clientIDRowSuffixArray == null)
				{
					this._clientIDRowSuffixArray = new DataKeyArray(this.ClientIDRowSuffixArrayList);
				}
				return this._clientIDRowSuffixArray;
			}
		}

		/// <summary>Gets or sets an array that contains the names of the primary key fields for the items displayed in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>An array that contains the names of the primary key fields for the items displayed in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x06003279 RID: 12921 RVA: 0x000A3CB0 File Offset: 0x000A1EB0
		// (set) Token: 0x0600327A RID: 12922 RVA: 0x000A3CE0 File Offset: 0x000A1EE0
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
					this.ClearDataKeys();
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x0600327B RID: 12923 RVA: 0x000A3D30 File Offset: 0x000A1F30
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

		/// <summary>Gets or sets the index of the row to edit.</summary>
		/// <returns>The zero-based index of the row to edit. The default is -1, which indicates that no row is being edited.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index is less than -1.</exception>
		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x0600327C RID: 12924 RVA: 0x000A3D54 File Offset: 0x000A1F54
		// (set) Token: 0x0600327D RID: 12925 RVA: 0x000A3D5C File Offset: 0x000A1F5C
		[WebCategory("Default")]
		[DefaultValue(-1)]
		[WebSysDescription("GridView_EditIndex")]
		public virtual int EditIndex
		{
			get
			{
				return this._editIndex;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				int editIndex = this.EditIndex;
				if (editIndex != value)
				{
					if (value == -1)
					{
						this.BoundFieldValues.Clear();
					}
					this._editIndex = value;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that enables you to set the appearance of the row selected for editing in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that represents the style of the row being edited in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x0600327E RID: 12926 RVA: 0x000A3DA8 File Offset: 0x000A1FA8
		[WebCategory("Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("GridView_EditRowStyle")]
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

		/// <summary>Gets or sets a value that indicates whether a validator control will handle exceptions that occur during insert or update operations.</summary>
		/// <returns>
		///     <see langword="true" /> if a validator control will handle exceptions that occur during insert or update operations; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x0600327F RID: 12927 RVA: 0x000A3DD8 File Offset: 0x000A1FD8
		// (set) Token: 0x06003280 RID: 12928 RVA: 0x0009A5F5 File Offset: 0x000987F5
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

		/// <summary>Gets or sets a value that indicates whether the selection of a row is based on index or on data-key values.</summary>
		/// <returns>
		///     <see langword="true" /> if the row selection is based on data-key values; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x06003281 RID: 12929 RVA: 0x000A3E04 File Offset: 0x000A2004
		// (set) Token: 0x06003282 RID: 12930 RVA: 0x000A3E2D File Offset: 0x000A202D
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("GridView_EnablePersistedSelection")]
		public virtual bool EnablePersistedSelection
		{
			get
			{
				object obj = this.ViewState["EnablePersistedSelection"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["EnablePersistedSelection"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether client-side callbacks are used for sorting and paging operations.</summary>
		/// <returns>
		///     <see langword="true" /> to use client-side callbacks for sorting and paging operations; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="P:System.Web.UI.WebControls.GridView.Columns" /> collection contains a column that does not support callbacks, such as <see cref="T:System.Web.UI.WebControls.TemplateField" />.</exception>
		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x06003283 RID: 12931 RVA: 0x000A3E48 File Offset: 0x000A2048
		// (set) Token: 0x06003284 RID: 12932 RVA: 0x000A3E71 File Offset: 0x000A2071
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("GridView_EnableSortingAndPagingCallbacks")]
		public virtual bool EnableSortingAndPagingCallbacks
		{
			get
			{
				object obj = this.ViewState["EnableSortingAndPagingCallbacks"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["EnableSortingAndPagingCallbacks"] = value;
			}
		}

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x06003285 RID: 12933 RVA: 0x000A3E8C File Offset: 0x000A208C
		// (set) Token: 0x06003286 RID: 12934 RVA: 0x0009A6F9 File Offset: 0x000988F9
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

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that enables you to set the appearance of the empty data row rendered when a <see cref="T:System.Web.UI.WebControls.GridView" /> control is bound to a data source that does not contain any records.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that enables you to set the appearance of the null row.</returns>
		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x06003287 RID: 12935 RVA: 0x000A3EB5 File Offset: 0x000A20B5
		[WebCategory("Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("GridView_EmptyDataRowStyle")]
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

		/// <summary>Gets or sets the user-defined content for the empty data row rendered when a <see cref="T:System.Web.UI.WebControls.GridView" /> control is bound to a data source that does not contain any records.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" /> that contains the custom content for the empty data row. The default value is <see langword="null" />, which indicates that this property is not set.</returns>
		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x06003288 RID: 12936 RVA: 0x000A3EE3 File Offset: 0x000A20E3
		// (set) Token: 0x06003289 RID: 12937 RVA: 0x000A3EEB File Offset: 0x000A20EB
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(GridViewRow))]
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

		/// <summary>Gets or sets the text to display in the empty data row rendered when a <see cref="T:System.Web.UI.WebControls.GridView" /> control is bound to a data source that does not contain any records.</summary>
		/// <returns>The text to display in the empty data row. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x0600328A RID: 12938 RVA: 0x000A3EF4 File Offset: 0x000A20F4
		// (set) Token: 0x0600328B RID: 12939 RVA: 0x0009A5B9 File Offset: 0x000987B9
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

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.GridViewRow" /> object that represents the footer row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.GridViewRow" /> that represents the footer row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x0600328C RID: 12940 RVA: 0x000A3F21 File Offset: 0x000A2121
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual GridViewRow FooterRow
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

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that enables you to set the appearance of the footer row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that represents the style of the footer row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x0600328D RID: 12941 RVA: 0x000A3F37 File Offset: 0x000A2137
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("DataControls_FooterStyle")]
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

		/// <summary>Gets or sets the gridline style for a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.GridLines" /> values. The default is <see langword="GridLines.Both" />.</returns>
		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x0600328E RID: 12942 RVA: 0x00085522 File Offset: 0x00083722
		// (set) Token: 0x0600328F RID: 12943 RVA: 0x0008553E File Offset: 0x0008373E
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

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.GridViewRow" /> object that represents the header row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.GridViewRow" /> that represents the header row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x06003290 RID: 12944 RVA: 0x000A3F65 File Offset: 0x000A2165
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual GridViewRow HeaderRow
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

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that enables you to set the appearance of the header row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that represents the style of the header row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x06003291 RID: 12945 RVA: 0x000A3F7B File Offset: 0x000A217B
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("DataControls_HeaderStyle")]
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

		/// <summary>Gets or sets the horizontal alignment of a <see cref="T:System.Web.UI.WebControls.GridView" /> control on the page.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.HorizontalAlign" /> values. The default is <see langword="HorizontalAlign.NotSet" />.</returns>
		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x06003292 RID: 12946 RVA: 0x00085551 File Offset: 0x00083751
		// (set) Token: 0x06003293 RID: 12947 RVA: 0x0008556D File Offset: 0x0008376D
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

		/// <summary>Determines whether the specified data type can be bound to a column in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> that represents the data type to test. </param>
		/// <returns>
		///     <see langword="true" /> if the specified data type can be bound to a column in a <see cref="T:System.Web.UI.WebControls.GridView" /> control; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003294 RID: 12948 RVA: 0x0009CCB7 File Offset: 0x0009AEB7
		public virtual bool IsBindableType(Type type)
		{
			return DataBoundControlHelper.IsBindableType(type, this.RenderingCompatibility >= VersionUtil.Framework45);
		}

		/// <summary>Gets the number of pages required to display the records of the data source in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>The number of pages in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x06003295 RID: 12949 RVA: 0x000A3FA9 File Offset: 0x000A21A9
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("GridView_PageCount")]
		public virtual int PageCount
		{
			get
			{
				if (this._pageCount < 0)
				{
					return 0;
				}
				return this._pageCount;
			}
		}

		/// <summary>Gets or sets the index of the currently displayed page.</summary>
		/// <returns>The zero-based index of the currently displayed page.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Web.UI.WebControls.GridView.PageIndex" /> property is set to a value less than 0.</exception>
		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x06003296 RID: 12950 RVA: 0x000A3FBC File Offset: 0x000A21BC
		// (set) Token: 0x06003297 RID: 12951 RVA: 0x000A3FC4 File Offset: 0x000A21C4
		[Browsable(true)]
		[DefaultValue(0)]
		[WebCategory("Paging")]
		[WebSysDescription("GridView_PageIndex")]
		public virtual int PageIndex
		{
			get
			{
				return this._pageIndex;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				int pageIndex = this.PageIndex;
				if (pageIndex != value)
				{
					this._pageIndex = value;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.PagerSettings" /> object that enables you to set the properties of the pager buttons in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.PagerSettings" /> that enables you to set the properties of the pager buttons in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x06003298 RID: 12952 RVA: 0x000A4004 File Offset: 0x000A2204
		[WebCategory("Paging")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("GridView_PagerSettings")]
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

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that enables you to set the appearance of the pager row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that represents the style of the pager row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x06003299 RID: 12953 RVA: 0x000A4054 File Offset: 0x000A2254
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

		/// <summary>Gets or sets the custom content for the pager row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" /> that contains the custom content for the pager row. The default value is null, which indicates that this property is not set.</returns>
		// Token: 0x17000EB3 RID: 3763
		// (get) Token: 0x0600329A RID: 12954 RVA: 0x000A4082 File Offset: 0x000A2282
		// (set) Token: 0x0600329B RID: 12955 RVA: 0x000A408A File Offset: 0x000A228A
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(GridViewRow))]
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

		/// <summary>Gets or sets the number of records to display on a page in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>The number of records to display on a single page. The default is 10.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Web.UI.WebControls.GridView.PageSize" /> property is set to a value less than 1. </exception>
		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x0600329C RID: 12956 RVA: 0x000A4094 File Offset: 0x000A2294
		// (set) Token: 0x0600329D RID: 12957 RVA: 0x000A40C0 File Offset: 0x000A22C0
		[WebCategory("Paging")]
		[DefaultValue(10)]
		[WebSysDescription("GridView_PageSize")]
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
				int pageSize = this.PageSize;
				if (pageSize != value)
				{
					this.ViewState["PageSize"] = value;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		/// <summary>Gets or sets the names of the data fields whose values are appended to the <see cref="P:System.Web.UI.Control.ClientID" /> property value to uniquely identify each instance of a data-bound control.</summary>
		/// <returns>The names of the data fields whose values are used to uniquely identify each instance of a data-bound control when ASP.NET generates the <see cref="P:System.Web.UI.Control.ClientID" /> value.</returns>
		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x0600329E RID: 12958 RVA: 0x000A410C File Offset: 0x000A230C
		// (set) Token: 0x0600329F RID: 12959 RVA: 0x000A413C File Offset: 0x000A233C
		[DefaultValue(null)]
		[TypeConverter(typeof(StringArrayConverter))]
		[WebCategory("Data")]
		public virtual string[] ClientIDRowSuffix
		{
			get
			{
				object clientIDRowSuffix = this._clientIDRowSuffix;
				if (clientIDRowSuffix != null)
				{
					return (string[])((string[])clientIDRowSuffix).Clone();
				}
				return new string[0];
			}
			set
			{
				if (!DataBoundControlHelper.CompareStringArrays(value, this.ClientIDRowSuffixInternal))
				{
					if (value != null)
					{
						this._clientIDRowSuffix = (string[])value.Clone();
					}
					else
					{
						this._clientIDRowSuffix = null;
					}
					this._clientIDRowSuffixArrayList = null;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x060032A0 RID: 12960 RVA: 0x000A418C File Offset: 0x000A238C
		private string[] ClientIDRowSuffixInternal
		{
			get
			{
				object clientIDRowSuffix = this._clientIDRowSuffix;
				if (clientIDRowSuffix != null)
				{
					return (string[])clientIDRowSuffix;
				}
				return new string[0];
			}
		}

		/// <summary>Gets or sets the name of the column to use as the column header for the <see cref="T:System.Web.UI.WebControls.GridView" /> control. This property is provided to make the control more accessible to users of assistive technology devices.</summary>
		/// <returns>The name of the column to use as the column header. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x060032A1 RID: 12961 RVA: 0x000A41B0 File Offset: 0x000A23B0
		// (set) Token: 0x060032A2 RID: 12962 RVA: 0x000A41DD File Offset: 0x000A23DD
		[DefaultValue("")]
		[TypeConverter("System.Web.UI.Design.DataColumnSelectionConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[WebCategory("Accessibility")]
		[WebSysDescription("GridView_RowHeaderColumn")]
		public virtual string RowHeaderColumn
		{
			get
			{
				object obj = this.ViewState["RowHeaderColumn"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["RowHeaderColumn"] = value;
			}
		}

		/// <summary>Gets a collection of <see cref="T:System.Web.UI.WebControls.GridViewRow" /> objects that represent the data rows in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.GridViewRowCollection" /> that contains all the data rows in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x060032A3 RID: 12963 RVA: 0x000A41F0 File Offset: 0x000A23F0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("GridView_Rows")]
		public virtual GridViewRowCollection Rows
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
					this._rowsCollection = new GridViewRowCollection(this._rowsArray);
				}
				return this._rowsCollection;
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that enables you to set the appearance of the data rows in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that represents the style of the data rows in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x060032A4 RID: 12964 RVA: 0x000A423D File Offset: 0x000A243D
		[WebCategory("Styles")]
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

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.DataKey" /> object that contains the data key value for the selected row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.DataKey" /> for the selected row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control. The default is <see langword="null" />, which indicates that no row is currently selected.</returns>
		/// <exception cref="T:System.InvalidOperationException">No data keys are specified in the <see cref="P:System.Web.UI.WebControls.GridView.DataKeyNames" /> property.</exception>
		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x060032A5 RID: 12965 RVA: 0x000A426C File Offset: 0x000A246C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual DataKey SelectedDataKey
		{
			get
			{
				if (this.DataKeyNamesInternal == null || this.DataKeyNamesInternal.Length == 0)
				{
					throw new InvalidOperationException(SR.GetString("GridView_DataKeyNamesMustBeSpecified", new object[] { this.ID }));
				}
				DataKeyArray dataKeys = this.DataKeys;
				int selectedIndex = this.SelectedIndex;
				if (dataKeys != null && selectedIndex < dataKeys.Count && selectedIndex > -1)
				{
					return dataKeys[selectedIndex];
				}
				return null;
			}
		}

		/// <summary>Gets or sets the index of the selected row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>The zero-based index of the selected row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control. The default is -1, which indicates that no row is currently selected.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Web.UI.WebControls.GridView.SelectedIndex" /> property is set to a value less than -1. </exception>
		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x060032A6 RID: 12966 RVA: 0x000A42D0 File Offset: 0x000A24D0
		// (set) Token: 0x060032A7 RID: 12967 RVA: 0x000A42D8 File Offset: 0x000A24D8
		[Bindable(true)]
		[DefaultValue(-1)]
		[WebSysDescription("GridView_SelectedIndex")]
		public virtual int SelectedIndex
		{
			get
			{
				return this._selectedIndex;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				int selectedIndex = this._selectedIndex;
				this._selectedIndex = value;
				if (this.DataKeyNamesInternal.Length != 0 && this.EnablePersistedSelection)
				{
					this.SelectedPersistedDataKey = this.SelectedDataKey;
				}
				if (this._rowsArray != null)
				{
					if (selectedIndex != -1 && this._rowsArray.Count > selectedIndex)
					{
						GridViewRow gridViewRow = (GridViewRow)this._rowsArray[selectedIndex];
						gridViewRow.RowType = DataControlRowType.DataRow;
						gridViewRow.RowState &= ~DataControlRowState.Selected;
					}
					if (value != -1 && this._rowsArray.Count > value)
					{
						GridViewRow gridViewRow = (GridViewRow)this._rowsArray[value];
						gridViewRow.RowState |= DataControlRowState.Selected;
					}
				}
			}
		}

		/// <summary>Gets the data key value of the selected row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>The data key value of the selected row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000EBC RID: 3772
		// (get) Token: 0x060032A8 RID: 12968 RVA: 0x000A4394 File Offset: 0x000A2594
		[Browsable(false)]
		public object SelectedValue
		{
			get
			{
				DataKey selectedDataKey = this.SelectedDataKey;
				if (selectedDataKey != null)
				{
					return this.SelectedDataKey.Value;
				}
				return null;
			}
		}

		/// <summary>Gets a reference to a <see cref="T:System.Web.UI.WebControls.GridViewRow" /> object that represents the selected row in the control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.GridViewRow" /> that represents the selected row in the control.</returns>
		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x060032A9 RID: 12969 RVA: 0x000A43B8 File Offset: 0x000A25B8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("GridView_SelectedRow")]
		public virtual GridViewRow SelectedRow
		{
			get
			{
				int selectedIndex = this.SelectedIndex;
				GridViewRow gridViewRow = null;
				if (selectedIndex != -1)
				{
					gridViewRow = this.Rows[selectedIndex];
				}
				return gridViewRow;
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> object that enables you to set the appearance of the selected row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that represents the style of the selected row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x060032AA RID: 12970 RVA: 0x000A43E0 File Offset: 0x000A25E0
		[WebCategory("Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("GridView_SelectedRowStyle")]
		public TableItemStyle SelectedRowStyle
		{
			get
			{
				if (this._selectedRowStyle == null)
				{
					this._selectedRowStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._selectedRowStyle).TrackViewState();
					}
				}
				return this._selectedRowStyle;
			}
		}

		/// <summary>Gets or sets a value indicating whether the footer row is displayed in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> to display the footer row; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000EBF RID: 3775
		// (get) Token: 0x060032AB RID: 12971 RVA: 0x000A4410 File Offset: 0x000A2610
		// (set) Token: 0x060032AC RID: 12972 RVA: 0x000A443C File Offset: 0x000A263C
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
				bool showFooter = this.ShowFooter;
				if (value != showFooter)
				{
					this.ViewState["ShowFooter"] = value;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether the header row is displayed in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> to display the header row; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x060032AD RID: 12973 RVA: 0x000A447C File Offset: 0x000A267C
		// (set) Token: 0x060032AE RID: 12974 RVA: 0x000A44A8 File Offset: 0x000A26A8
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
				bool showHeader = this.ShowHeader;
				if (value != showHeader)
				{
					this.ViewState["ShowHeader"] = value;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		/// <summary>Gets or sets a value that indicates whether the heading of a column in the <see cref="T:System.Web.UI.WebControls.GridView" /> control is visible when the column has no data. </summary>
		/// <returns>
		///     <see langword="true" /> if the header is visible; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000EC1 RID: 3777
		// (get) Token: 0x060032AF RID: 12975 RVA: 0x000A44E8 File Offset: 0x000A26E8
		// (set) Token: 0x060032B0 RID: 12976 RVA: 0x000A4514 File Offset: 0x000A2714
		[WebCategory("Appearance")]
		[DefaultValue(false)]
		[WebSysDescription("GridView_ShowHeaderWhenEmpty")]
		public virtual bool ShowHeaderWhenEmpty
		{
			get
			{
				object obj = this.ViewState["ShowHeaderWhenEmpty"];
				return obj != null && (bool)obj;
			}
			set
			{
				bool showHeaderWhenEmpty = this.ShowHeaderWhenEmpty;
				if (value != showHeaderWhenEmpty)
				{
					this.ViewState["ShowHeaderWhenEmpty"] = value;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		/// <summary>Gets the sort direction of the column being sorted.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.SortDirection" /> values. The default is <see langword="SortDirection.Ascending" />.</returns>
		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x060032B1 RID: 12977 RVA: 0x000A4551 File Offset: 0x000A2751
		[Browsable(false)]
		[DefaultValue(SortDirection.Ascending)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("GridView_SortDirection")]
		public virtual SortDirection SortDirection
		{
			get
			{
				return this.SortDirectionInternal;
			}
		}

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x060032B2 RID: 12978 RVA: 0x000A4559 File Offset: 0x000A2759
		// (set) Token: 0x060032B3 RID: 12979 RVA: 0x000A4561 File Offset: 0x000A2761
		private SortDirection SortDirectionInternal
		{
			get
			{
				return this._sortDirection;
			}
			set
			{
				if (value < SortDirection.Ascending || value > SortDirection.Descending)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (this._sortDirection != value)
				{
					this._sortDirection = value;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		/// <summary>Gets the sort expression associated with the column or columns being sorted.</summary>
		/// <returns>The sort expression associated with the column or columns being sorted.</returns>
		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x060032B4 RID: 12980 RVA: 0x000A4595 File Offset: 0x000A2795
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("GridView_SortExpression")]
		public virtual string SortExpression
		{
			get
			{
				return this.SortExpressionInternal;
			}
		}

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x060032B5 RID: 12981 RVA: 0x000A459D File Offset: 0x000A279D
		// (set) Token: 0x060032B6 RID: 12982 RVA: 0x000A45A5 File Offset: 0x000A27A5
		private string SortExpressionInternal
		{
			get
			{
				return this._sortExpression;
			}
			set
			{
				if (this._sortExpression != value)
				{
					this._sortExpression = value;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		/// <summary>Gets or sets the CSS style for a <see cref="T:System.Web.UI.WebControls.GridView" /> column when the column is sorted in ascending order. </summary>
		/// <returns>
		///     <see langword="true" /> if a style is applied to the <see cref="T:System.Web.UI.WebControls.GridView" /> control when the column is sorted in ascending order; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x060032B7 RID: 12983 RVA: 0x000A45CB File Offset: 0x000A27CB
		[WebCategory("Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("GridView_SortedAscendingCellStyle")]
		public TableItemStyle SortedAscendingCellStyle
		{
			get
			{
				if (this._sortedAscendingCellStyle == null)
				{
					this._sortedAscendingCellStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._sortedAscendingCellStyle).TrackViewState();
					}
				}
				return this._sortedAscendingCellStyle;
			}
		}

		/// <summary>Gets or sets the CSS style to apply to a <see cref="T:System.Web.UI.WebControls.GridView" /> column heading when the column is sorted in ascending order.</summary>
		/// <returns>
		///     <see langword="true" /> if a style is applied to the <see cref="T:System.Web.UI.WebControls.GridView" /> heading when the column is sorted in ascending order; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x060032B8 RID: 12984 RVA: 0x000A45F9 File Offset: 0x000A27F9
		[WebCategory("Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("GridView_SortedAscendingHeaderStyle")]
		public TableItemStyle SortedAscendingHeaderStyle
		{
			get
			{
				if (this._sortedAscendingHeaderStyle == null)
				{
					this._sortedAscendingHeaderStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._sortedAscendingHeaderStyle).TrackViewState();
					}
				}
				return this._sortedAscendingHeaderStyle;
			}
		}

		/// <summary>Gets or sets the style of a <see cref="T:System.Web.UI.WebControls.GridView" /> column when the column is sorted in descending order.</summary>
		/// <returns>
		///     <see langword="true" /> if a style is applied to the <see cref="T:System.Web.UI.WebControls.GridView" /> when the column is sorted in descending order; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x060032B9 RID: 12985 RVA: 0x000A4627 File Offset: 0x000A2827
		[WebCategory("Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("GridView_SortedDescendingCellStyle")]
		public TableItemStyle SortedDescendingCellStyle
		{
			get
			{
				if (this._sortedDescendingCellStyle == null)
				{
					this._sortedDescendingCellStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._sortedDescendingCellStyle).TrackViewState();
					}
				}
				return this._sortedDescendingCellStyle;
			}
		}

		/// <summary>Gets or sets the style to apply to a <see cref="T:System.Web.UI.WebControls.GridView" /> column heading when the column is sorted in descending order.</summary>
		/// <returns>
		///     <see langword="true" /> if a style is applied to the <see cref="T:System.Web.UI.WebControls.GridView" /> heading when the column is sorted in descending order; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000EC9 RID: 3785
		// (get) Token: 0x060032BA RID: 12986 RVA: 0x000A4655 File Offset: 0x000A2855
		[WebCategory("Styles")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("GridView_SortedDescendingHeaderStyle")]
		public TableItemStyle SortedDescendingHeaderStyle
		{
			get
			{
				if (this._sortedDescendingHeaderStyle == null)
				{
					this._sortedDescendingHeaderStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._sortedDescendingHeaderStyle).TrackViewState();
					}
				}
				return this._sortedDescendingHeaderStyle;
			}
		}

		// Token: 0x17000ECA RID: 3786
		// (get) Token: 0x060032BB RID: 12987 RVA: 0x000A4683 File Offset: 0x000A2883
		private IStateFormatter2 StateFormatter
		{
			get
			{
				if (this._stateFormatter == null)
				{
					this._stateFormatter = this.Page.CreateStateFormatter();
				}
				return this._stateFormatter;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.HtmlTextWriterTag" /> value for the <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>The <see cref="T:System.Web.UI.HtmlTextWriterTag" /> value for the <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000ECB RID: 3787
		// (get) Token: 0x060032BC RID: 12988 RVA: 0x000A46A4 File Offset: 0x000A28A4
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				if (!this.EnableSortingAndPagingCallbacks)
				{
					return HtmlTextWriterTag.Table;
				}
				return HtmlTextWriterTag.Div;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.GridViewRow" /> object that represents the top pager row in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.GridViewRow" /> that represents the top pager row in the control.</returns>
		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x060032BD RID: 12989 RVA: 0x000A46B3 File Offset: 0x000A28B3
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual GridViewRow TopPagerRow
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

		/// <summary>Gets or sets a value indicating whether a <see cref="T:System.Web.UI.WebControls.GridView" /> control renders its header in an accessible format. This property is provided to make the control more accessible to users of assistive technology devices.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.GridView" /> control renders its header in an accessible format; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x060032BE RID: 12990 RVA: 0x000A46CC File Offset: 0x000A28CC
		// (set) Token: 0x060032BF RID: 12991 RVA: 0x000A46F8 File Offset: 0x000A28F8
		[DefaultValue(true)]
		[WebCategory("Accessibility")]
		[WebSysDescription("Table_UseAccessibleHeader")]
		public virtual bool UseAccessibleHeader
		{
			get
			{
				object obj = this.ViewState["UseAccessibleHeader"];
				return obj == null || (bool)obj;
			}
			set
			{
				bool useAccessibleHeader = this.UseAccessibleHeader;
				if (useAccessibleHeader != value)
				{
					this.ViewState["UseAccessibleHeader"] = value;
					if (base.Initialized)
					{
						base.RequiresDataBinding = true;
					}
				}
			}
		}

		/// <summary>Gets or sets the virtual number of items in the data source that the <see cref="T:System.Web.UI.WebControls.GridView" /> control is bound to when custom paging is used.</summary>
		/// <returns>The virtual number of items in the data source that the <see cref="T:System.Web.UI.WebControls.GridView" /> control is bound to when custom paging is used.</returns>
		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x060032C0 RID: 12992 RVA: 0x000A4738 File Offset: 0x000A2938
		// (set) Token: 0x060032C1 RID: 12993 RVA: 0x00096571 File Offset: 0x00094771
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("GridView_VirtualItemCount")]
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

		/// <summary>Gets or sets the data-key value for the persisted selected item in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>The data key for the persisted selected item in a <see cref="T:System.Web.UI.WebControls.GridView" /> control. The default is <see langword="null" />, which indicates that no item is currently selected.</returns>
		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x060032C2 RID: 12994 RVA: 0x000A4761 File Offset: 0x000A2961
		// (set) Token: 0x060032C3 RID: 12995 RVA: 0x000A4769 File Offset: 0x000A2969
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual DataKey SelectedPersistedDataKey
		{
			get
			{
				return this._persistedDataKey;
			}
			set
			{
				this._persistedDataKey = value;
				if (base.IsTrackingViewState && this._persistedDataKey != null)
				{
					((IStateManager)this._persistedDataKey).TrackViewState();
				}
			}
		}

		/// <summary>Occurs when a row's Delete button is clicked, but after the <see cref="T:System.Web.UI.WebControls.GridView" /> control deletes the row.</summary>
		// Token: 0x14000096 RID: 150
		// (add) Token: 0x060032C4 RID: 12996 RVA: 0x000A478D File Offset: 0x000A298D
		// (remove) Token: 0x060032C5 RID: 12997 RVA: 0x000A47A0 File Offset: 0x000A29A0
		[WebCategory("Action")]
		[WebSysDescription("DataControls_OnRowDeleted")]
		public event GridViewDeletedEventHandler RowDeleted
		{
			add
			{
				base.Events.AddHandler(GridView.EventRowDeleted, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridView.EventRowDeleted, value);
			}
		}

		/// <summary>Occurs when a row's Update button is clicked, but after the <see cref="T:System.Web.UI.WebControls.GridView" /> control updates the row.</summary>
		// Token: 0x14000097 RID: 151
		// (add) Token: 0x060032C6 RID: 12998 RVA: 0x000A47B3 File Offset: 0x000A29B3
		// (remove) Token: 0x060032C7 RID: 12999 RVA: 0x000A47C6 File Offset: 0x000A29C6
		[WebCategory("Action")]
		[WebSysDescription("DataControls_OnItemUpdated")]
		public event GridViewUpdatedEventHandler RowUpdated
		{
			add
			{
				base.Events.AddHandler(GridView.EventRowUpdated, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridView.EventRowUpdated, value);
			}
		}

		/// <summary>Occurs when the Cancel button of a row in edit mode is clicked, but before the row exits edit mode.</summary>
		// Token: 0x14000098 RID: 152
		// (add) Token: 0x060032C8 RID: 13000 RVA: 0x000A47D9 File Offset: 0x000A29D9
		// (remove) Token: 0x060032C9 RID: 13001 RVA: 0x000A47EC File Offset: 0x000A29EC
		[WebCategory("Action")]
		[WebSysDescription("GridView_OnRowCancelingEdit")]
		public event GridViewCancelEditEventHandler RowCancelingEdit
		{
			add
			{
				base.Events.AddHandler(GridView.EventRowCancelingEdit, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridView.EventRowCancelingEdit, value);
			}
		}

		/// <summary>Occurs when a row's Delete button is clicked, but before the <see cref="T:System.Web.UI.WebControls.GridView" /> control deletes the row.</summary>
		// Token: 0x14000099 RID: 153
		// (add) Token: 0x060032CA RID: 13002 RVA: 0x000A47FF File Offset: 0x000A29FF
		// (remove) Token: 0x060032CB RID: 13003 RVA: 0x000A4812 File Offset: 0x000A2A12
		[WebCategory("Action")]
		[WebSysDescription("DataControls_OnItemDeleting")]
		public event GridViewDeleteEventHandler RowDeleting
		{
			add
			{
				base.Events.AddHandler(GridView.EventRowDeleting, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridView.EventRowDeleting, value);
			}
		}

		/// <summary>Occurs when a row's Edit button is clicked, but before the <see cref="T:System.Web.UI.WebControls.GridView" /> control enters edit mode.</summary>
		// Token: 0x1400009A RID: 154
		// (add) Token: 0x060032CC RID: 13004 RVA: 0x000A4825 File Offset: 0x000A2A25
		// (remove) Token: 0x060032CD RID: 13005 RVA: 0x000A4838 File Offset: 0x000A2A38
		[WebCategory("Action")]
		[WebSysDescription("GridView_OnRowEditing")]
		public event GridViewEditEventHandler RowEditing
		{
			add
			{
				base.Events.AddHandler(GridView.EventRowEditing, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridView.EventRowEditing, value);
			}
		}

		/// <summary>Occurs when one of the pager buttons is clicked, but after the <see cref="T:System.Web.UI.WebControls.GridView" /> control handles the paging operation.</summary>
		// Token: 0x1400009B RID: 155
		// (add) Token: 0x060032CE RID: 13006 RVA: 0x000A484B File Offset: 0x000A2A4B
		// (remove) Token: 0x060032CF RID: 13007 RVA: 0x000A485E File Offset: 0x000A2A5E
		[WebCategory("Action")]
		[WebSysDescription("GridView_OnPageIndexChanged")]
		public event EventHandler PageIndexChanged
		{
			add
			{
				base.Events.AddHandler(GridView.EventPageIndexChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridView.EventPageIndexChanged, value);
			}
		}

		/// <summary>Occurs when one of the pager buttons is clicked, but before the <see cref="T:System.Web.UI.WebControls.GridView" /> control handles the paging operation.</summary>
		// Token: 0x1400009C RID: 156
		// (add) Token: 0x060032D0 RID: 13008 RVA: 0x000A4871 File Offset: 0x000A2A71
		// (remove) Token: 0x060032D1 RID: 13009 RVA: 0x000A4884 File Offset: 0x000A2A84
		[WebCategory("Action")]
		[WebSysDescription("GridView_OnPageIndexChanging")]
		public event GridViewPageEventHandler PageIndexChanging
		{
			add
			{
				base.Events.AddHandler(GridView.EventPageIndexChanging, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridView.EventPageIndexChanging, value);
			}
		}

		/// <summary>Occurs when a row's Select button is clicked, but after the <see cref="T:System.Web.UI.WebControls.GridView" /> control handles the select operation.</summary>
		// Token: 0x1400009D RID: 157
		// (add) Token: 0x060032D2 RID: 13010 RVA: 0x000A4897 File Offset: 0x000A2A97
		// (remove) Token: 0x060032D3 RID: 13011 RVA: 0x000A48AA File Offset: 0x000A2AAA
		[WebCategory("Action")]
		[WebSysDescription("GridView_OnSelectedIndexChanged")]
		public event EventHandler SelectedIndexChanged
		{
			add
			{
				base.Events.AddHandler(GridView.EventSelectedIndexChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridView.EventSelectedIndexChanged, value);
			}
		}

		/// <summary>Occurs when a row's Select button is clicked, but before the <see cref="T:System.Web.UI.WebControls.GridView" /> control handles the select operation.</summary>
		// Token: 0x1400009E RID: 158
		// (add) Token: 0x060032D4 RID: 13012 RVA: 0x000A48BD File Offset: 0x000A2ABD
		// (remove) Token: 0x060032D5 RID: 13013 RVA: 0x000A48D0 File Offset: 0x000A2AD0
		[WebCategory("Action")]
		[WebSysDescription("GridView_OnSelectedIndexChanging")]
		public event GridViewSelectEventHandler SelectedIndexChanging
		{
			add
			{
				base.Events.AddHandler(GridView.EventSelectedIndexChanging, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridView.EventSelectedIndexChanging, value);
			}
		}

		/// <summary>Occurs when the hyperlink to sort a column is clicked, but after the <see cref="T:System.Web.UI.WebControls.GridView" /> control handles the sort operation.</summary>
		// Token: 0x1400009F RID: 159
		// (add) Token: 0x060032D6 RID: 13014 RVA: 0x000A48E3 File Offset: 0x000A2AE3
		// (remove) Token: 0x060032D7 RID: 13015 RVA: 0x000A48F6 File Offset: 0x000A2AF6
		[WebCategory("Action")]
		[WebSysDescription("GridView_OnSorted")]
		public event EventHandler Sorted
		{
			add
			{
				base.Events.AddHandler(GridView.EventSorted, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridView.EventSorted, value);
			}
		}

		/// <summary>Occurs when the hyperlink to sort a column is clicked, but before the <see cref="T:System.Web.UI.WebControls.GridView" /> control handles the sort operation.</summary>
		// Token: 0x140000A0 RID: 160
		// (add) Token: 0x060032D8 RID: 13016 RVA: 0x000A4909 File Offset: 0x000A2B09
		// (remove) Token: 0x060032D9 RID: 13017 RVA: 0x000A491C File Offset: 0x000A2B1C
		[WebCategory("Action")]
		[WebSysDescription("GridView_OnSorting")]
		public event GridViewSortEventHandler Sorting
		{
			add
			{
				base.Events.AddHandler(GridView.EventSorting, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridView.EventSorting, value);
			}
		}

		/// <summary>Occurs when a row's Update button is clicked, but before the <see cref="T:System.Web.UI.WebControls.GridView" /> control updates the row.</summary>
		// Token: 0x140000A1 RID: 161
		// (add) Token: 0x060032DA RID: 13018 RVA: 0x000A492F File Offset: 0x000A2B2F
		// (remove) Token: 0x060032DB RID: 13019 RVA: 0x000A4942 File Offset: 0x000A2B42
		[WebCategory("Action")]
		[WebSysDescription("DataControls_OnItemUpdating")]
		public event GridViewUpdateEventHandler RowUpdating
		{
			add
			{
				base.Events.AddHandler(GridView.EventRowUpdating, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridView.EventRowUpdating, value);
			}
		}

		/// <summary>Occurs when a button is clicked in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		// Token: 0x140000A2 RID: 162
		// (add) Token: 0x060032DC RID: 13020 RVA: 0x000A4955 File Offset: 0x000A2B55
		// (remove) Token: 0x060032DD RID: 13021 RVA: 0x000A4968 File Offset: 0x000A2B68
		[WebCategory("Action")]
		[WebSysDescription("GridView_OnRowCommand")]
		public event GridViewCommandEventHandler RowCommand
		{
			add
			{
				base.Events.AddHandler(GridView.EventRowCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridView.EventRowCommand, value);
			}
		}

		/// <summary>Occurs when a row is created in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		// Token: 0x140000A3 RID: 163
		// (add) Token: 0x060032DE RID: 13022 RVA: 0x000A497B File Offset: 0x000A2B7B
		// (remove) Token: 0x060032DF RID: 13023 RVA: 0x000A498E File Offset: 0x000A2B8E
		[WebCategory("Behavior")]
		[WebSysDescription("GridView_OnRowCreated")]
		public event GridViewRowEventHandler RowCreated
		{
			add
			{
				base.Events.AddHandler(GridView.EventRowCreated, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridView.EventRowCreated, value);
			}
		}

		/// <summary>Occurs when a data row is bound to data in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		// Token: 0x140000A4 RID: 164
		// (add) Token: 0x060032E0 RID: 13024 RVA: 0x000A49A1 File Offset: 0x000A2BA1
		// (remove) Token: 0x060032E1 RID: 13025 RVA: 0x000A49B4 File Offset: 0x000A2BB4
		[WebCategory("Data")]
		[WebSysDescription("GridView_OnRowDataBound")]
		public event GridViewRowEventHandler RowDataBound
		{
			add
			{
				base.Events.AddHandler(GridView.EventRowDataBound, value);
			}
			remove
			{
				base.Events.RemoveHandler(GridView.EventRowDataBound, value);
			}
		}

		// Token: 0x060032E2 RID: 13026 RVA: 0x000A49C7 File Offset: 0x000A2BC7
		internal void StoreEnumerator(IEnumerator dataSource, object firstDataRow)
		{
			this._storedData = dataSource;
			this._firstDataRow = firstDataRow;
			this._storedDataValid = true;
		}

		// Token: 0x060032E3 RID: 13027 RVA: 0x000A49E0 File Offset: 0x000A2BE0
		private string BuildCallbackArgument(string sortExpression, SortDirection sortDirection)
		{
			string[] array = new string[7];
			array[0] = "\"";
			array[1] = this.PageIndex.ToString();
			array[2] = "|";
			int num = 3;
			int num2 = (int)sortDirection;
			array[num] = num2.ToString();
			array[4] = "|";
			array[5] = this.StateFormatter.Serialize(sortExpression, Purpose.WebForms_GridView_SortExpression);
			array[6] = "|\"";
			return string.Concat(array);
		}

		// Token: 0x060032E4 RID: 13028 RVA: 0x000A4A4C File Offset: 0x000A2C4C
		private string BuildCallbackArgument(int pageIndex)
		{
			if (string.IsNullOrEmpty(this._sortExpressionSerialized))
			{
				this._sortExpressionSerialized = this.StateFormatter.Serialize(this.SortExpression, Purpose.WebForms_GridView_SortExpression);
			}
			return string.Concat(new string[]
			{
				"\"",
				pageIndex.ToString(),
				"|",
				((int)this.SortDirection).ToString(),
				"|",
				this._sortExpressionSerialized,
				"|\""
			});
		}

		// Token: 0x060032E5 RID: 13029 RVA: 0x000A4AD1 File Offset: 0x000A2CD1
		private void ClearDataKeys()
		{
			this._dataKeysArrayList = null;
		}

		/// <summary>Creates an automatically generated column field.</summary>
		/// <param name="fieldProperties">An <see cref="T:System.Web.UI.WebControls.AutoGeneratedFieldProperties" /> that represents the properties of the automatically generated column field to create.</param>
		/// <returns>An <see cref="T:System.Web.UI.WebControls.AutoGeneratedField" /> that represents the automatically generated column field specified by the <paramref name="fieldProperties" /> parameter.</returns>
		// Token: 0x060032E6 RID: 13030 RVA: 0x000A4ADC File Offset: 0x000A2CDC
		[Obsolete("This is kept for backward compatibility - this API is no more used")]
		protected virtual AutoGeneratedField CreateAutoGeneratedColumn(AutoGeneratedFieldProperties fieldProperties)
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

		/// <summary>Creates the control hierarchy used to render the <see cref="T:System.Web.UI.WebControls.GridView" /> control using the specified data source.</summary>
		/// <param name="dataSource">An <see cref="T:System.Collections.IEnumerable" /> that contains the data source for the <see cref="T:System.Web.UI.WebControls.GridView" /> control. </param>
		/// <param name="dataBinding">
		///       <see langword="true" /> to indicate that the child controls are bound to data; otherwise, <see langword="false" />. </param>
		/// <returns>The number of rows created.</returns>
		/// <exception cref="T:System.Web.HttpException">
		///         <paramref name="dataSource" /> returns a null <see cref="T:System.Web.UI.DataSourceView" />.-or-
		///         <paramref name="dataSource" /> does not implement the <see cref="T:System.Collections.ICollection" /> interface and cannot return a <see cref="P:System.Web.UI.DataSourceSelectArguments.TotalRowCount" />. -or-
		///         <see cref="P:System.Web.UI.WebControls.GridView.AllowPaging" /> is <see langword="true" /> and <paramref name="dataSource" /> does not implement the <see cref="T:System.Collections.ICollection" /> interface and cannot perform data source paging.-or-
		///         <paramref name="dataSource" /> does not implement the <see cref="T:System.Collections.ICollection" /> interface and <paramref name="dataBinding" /> is set to <see langword="false" />.</exception>
		// Token: 0x060032E7 RID: 13031 RVA: 0x000A4B2C File Offset: 0x000A2D2C
		protected override int CreateChildControls(IEnumerable dataSource, bool dataBinding)
		{
			PagedDataSource pagedDataSource;
			IEnumerator enumerator;
			int num2;
			ArrayList dataKeysArrayList;
			ArrayList clientIDRowSuffixArrayList;
			ICollection collection2;
			int num3;
			int num4;
			ICollection collection3;
			checked
			{
				if (dataBinding)
				{
					bool allowPaging = this.AllowPaging;
					DataSourceView data = this.GetData();
					DataSourceSelectArguments selectArguments = base.SelectArguments;
					if (data == null)
					{
						throw new HttpException(SR.GetString("DataBoundControl_NullView", new object[] { this.ID }));
					}
					bool flag = allowPaging && data.CanPage;
					if (allowPaging && !data.CanPage && dataSource != null && !(dataSource is ICollection))
					{
						selectArguments.StartRowIndex = this.PageSize * this.PageIndex;
						selectArguments.MaximumRows = this.PageSize;
						data.Select(selectArguments, new DataSourceViewSelectCallback(this.SelectCallback));
					}
					if (flag)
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
							int num = this.PageIndex * this.PageSize;
							pagedDataSource = this.CreateServerPagedDataSource(num + collection.Count);
						}
					}
					else
					{
						pagedDataSource = this.CreatePagedDataSource();
					}
				}
				else
				{
					pagedDataSource = this.CreatePagedDataSource();
				}
				enumerator = null;
				num2 = 0;
				dataKeysArrayList = this.DataKeysArrayList;
				clientIDRowSuffixArrayList = this.ClientIDRowSuffixArrayList;
				collection2 = null;
				num3 = -1;
				num4 = 0;
				collection3 = dataSource as ICollection;
				if (dataBinding)
				{
					dataKeysArrayList.Clear();
					clientIDRowSuffixArrayList.Clear();
					if (dataSource != null && collection3 == null && pagedDataSource.IsPagingEnabled && !pagedDataSource.IsServerPagingEnabled)
					{
						throw new HttpException(SR.GetString("GridView_Missing_VirtualItemCount", new object[] { this.ID }));
					}
				}
				else if (collection3 == null)
				{
					throw new HttpException(SR.GetString("DataControls_DataSourceMustBeCollectionWhenNotDataBinding"));
				}
				this._pageCount = 0;
			}
			if (dataSource != null)
			{
				pagedDataSource.DataSource = dataSource;
				if (pagedDataSource.IsPagingEnabled && dataBinding)
				{
					int pageCount = pagedDataSource.PageCount;
					if (pagedDataSource.CurrentPageIndex >= pageCount)
					{
						int num5 = pageCount - 1;
						pagedDataSource.CurrentPageIndex = (this._pageIndex = num5);
					}
				}
				collection2 = this.CreateColumns(dataBinding ? pagedDataSource : null, dataBinding);
				if (collection3 != null)
				{
					num3 = collection3.Count;
					int num6 = (pagedDataSource.IsPagingEnabled ? pagedDataSource.PageSize : collection3.Count);
					num4 = num6;
					if (dataBinding)
					{
						dataKeysArrayList.Capacity = num6;
						clientIDRowSuffixArrayList.Capacity = num6;
					}
					if (pagedDataSource.DataSourceCount == 0)
					{
						this._pageCount = 0;
					}
					else
					{
						this._pageCount = pagedDataSource.PageCount;
					}
				}
			}
			this._rowsArray = new ArrayList(num4);
			this._rowsCollection = null;
			this._dataKeyArray = null;
			this._clientIDRowSuffixArray = null;
			Table table = this.CreateChildTable();
			this.Controls.Add(table);
			TableRowCollection rows = table.Rows;
			if (dataSource == null)
			{
				if (this.EmptyDataTemplate != null || this.EmptyDataText.Length > 0)
				{
					this.CreateRow(-1, -1, DataControlRowType.EmptyDataRow, DataControlRowState.Normal, dataBinding, null, new DataControlField[0], rows, null);
				}
				else
				{
					this.Controls.Clear();
				}
				return 0;
			}
			int num7 = 0;
			if (collection2 != null)
			{
				num7 = collection2.Count;
			}
			DataControlField[] array = new DataControlField[num7];
			if (num7 > 0)
			{
				collection2.CopyTo(array, 0);
				bool flag2 = false;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].Initialize(this.AllowSorting, this))
					{
						flag2 = true;
					}
					if (this.DetermineRenderClientScript())
					{
						array[i].ValidateSupportsCallback();
					}
				}
				if (flag2)
				{
					base.RequiresDataBinding = true;
				}
			}
			int num8 = 0;
			int num9 = 0;
			string[] dataKeyNamesInternal = this.DataKeyNamesInternal;
			bool flag3 = dataBinding && dataKeyNamesInternal.Length != 0;
			bool flag4 = dataBinding && this.ClientIDRowSuffixInternal.Length != 0;
			bool isPagingEnabled = pagedDataSource.IsPagingEnabled;
			int editIndex = this.EditIndex;
			if (num3 == -1)
			{
				if (this._storedDataValid)
				{
					if (this._firstDataRow != null)
					{
						num3 = 1;
					}
					else
					{
						num3 = 0;
					}
				}
				else
				{
					IEnumerator enumerator2 = dataSource.GetEnumerator();
					if (enumerator2.MoveNext())
					{
						object obj = enumerator2.Current;
						this.StoreEnumerator(enumerator2, obj);
						num3 = 1;
					}
					else
					{
						num3 = 0;
					}
				}
			}
			if (num3 == 0)
			{
				bool flag5 = false;
				if (this.ShowHeader && this.ShowHeaderWhenEmpty && array.Length != 0)
				{
					this._headerRow = this.CreateRow(-1, -1, DataControlRowType.Header, DataControlRowState.Normal, dataBinding, null, array, rows, null);
					flag5 = true;
				}
				if (this.EmptyDataTemplate != null || this.EmptyDataText.Length > 0)
				{
					this.CreateRow(-1, -1, DataControlRowType.EmptyDataRow, DataControlRowState.Normal, dataBinding, null, array, rows, null);
					flag5 = true;
				}
				if (!flag5)
				{
					this.Controls.Clear();
				}
				this._storedDataValid = false;
				this._firstDataRow = null;
				return 0;
			}
			if (num7 > 0)
			{
				if (pagedDataSource.IsPagingEnabled)
				{
					num9 = pagedDataSource.FirstIndexInPage;
				}
				if (isPagingEnabled && this.PagerSettings.Visible && this._pagerSettings.IsPagerOnTop)
				{
					this._topPagerRow = this.CreateRow(-1, -1, DataControlRowType.Pager, DataControlRowState.Normal, dataBinding, null, array, rows, pagedDataSource);
				}
				this._headerRow = this.CreateRow(-1, -1, DataControlRowType.Header, DataControlRowState.Normal, dataBinding, null, array, rows, null);
				if (!this.ShowHeader)
				{
					this._headerRow.Visible = false;
				}
				if (flag3)
				{
					this.ResetPersistedSelectedIndex();
				}
				DataControlRowType dataControlRowType;
				if (this._storedDataValid)
				{
					enumerator = this._storedData;
					if (this._firstDataRow != null)
					{
						if (flag3)
						{
							OrderedDictionary orderedDictionary = new OrderedDictionary(dataKeyNamesInternal.Length);
							foreach (string text in dataKeyNamesInternal)
							{
								object propertyValue = DataBinder.GetPropertyValue(this._firstDataRow, text);
								orderedDictionary.Add(text, propertyValue);
							}
							if (dataKeysArrayList.Count == num8)
							{
								dataKeysArrayList.Add(new DataKey(orderedDictionary, dataKeyNamesInternal));
							}
							else
							{
								dataKeysArrayList[num8] = new DataKey(orderedDictionary, dataKeyNamesInternal);
							}
						}
						if (flag4)
						{
							OrderedDictionary orderedDictionary2 = new OrderedDictionary(this.ClientIDRowSuffixInternal.Length);
							foreach (string text2 in this.ClientIDRowSuffixInternal)
							{
								object propertyValue2 = DataBinder.GetPropertyValue(this._firstDataRow, text2);
								orderedDictionary2.Add(text2, propertyValue2);
							}
							if (clientIDRowSuffixArrayList.Count == num8)
							{
								clientIDRowSuffixArrayList.Add(new DataKey(orderedDictionary2, this.ClientIDRowSuffixInternal));
							}
							else
							{
								clientIDRowSuffixArrayList[num8] = new DataKey(orderedDictionary2, this.ClientIDRowSuffixInternal);
							}
						}
						if (flag3 && this.EnablePersistedSelection && num8 < dataKeysArrayList.Count)
						{
							this.SetPersistedDataKey(num8, (DataKey)dataKeysArrayList[num8]);
						}
						dataControlRowType = DataControlRowType.DataRow;
						DataControlRowState dataControlRowState = DataControlRowState.Normal;
						if (num8 == editIndex)
						{
							dataControlRowState |= DataControlRowState.Edit;
						}
						if (num8 == this._selectedIndex)
						{
							dataControlRowState |= DataControlRowState.Selected;
						}
						GridViewRow gridViewRow = this.CreateRow(0, num9, dataControlRowType, dataControlRowState, dataBinding, this._firstDataRow, array, rows, null);
						this._rowsArray.Add(gridViewRow);
						num2++;
						num8++;
						num9++;
						this._storedDataValid = false;
						this._firstDataRow = null;
					}
				}
				else
				{
					enumerator = pagedDataSource.GetEnumerator();
				}
				dataControlRowType = DataControlRowType.DataRow;
				while (enumerator.MoveNext())
				{
					object obj2 = enumerator.Current;
					if (flag3)
					{
						OrderedDictionary orderedDictionary3 = new OrderedDictionary(dataKeyNamesInternal.Length);
						foreach (string text3 in dataKeyNamesInternal)
						{
							object propertyValue3 = DataBinder.GetPropertyValue(obj2, text3);
							orderedDictionary3.Add(text3, propertyValue3);
						}
						if (dataKeysArrayList.Count == num8)
						{
							dataKeysArrayList.Add(new DataKey(orderedDictionary3, dataKeyNamesInternal));
						}
						else
						{
							dataKeysArrayList[num8] = new DataKey(orderedDictionary3, dataKeyNamesInternal);
						}
					}
					if (flag4)
					{
						OrderedDictionary orderedDictionary4 = new OrderedDictionary(this.ClientIDRowSuffixInternal.Length);
						foreach (string text4 in this.ClientIDRowSuffixInternal)
						{
							object propertyValue4 = DataBinder.GetPropertyValue(obj2, text4);
							orderedDictionary4.Add(text4, propertyValue4);
						}
						if (clientIDRowSuffixArrayList.Count == num8)
						{
							clientIDRowSuffixArrayList.Add(new DataKey(orderedDictionary4, this.ClientIDRowSuffixInternal));
						}
						else
						{
							clientIDRowSuffixArrayList[num8] = new DataKey(orderedDictionary4, this.ClientIDRowSuffixInternal);
						}
					}
					if (flag3 && this.EnablePersistedSelection && num8 < dataKeysArrayList.Count)
					{
						this.SetPersistedDataKey(num8, (DataKey)dataKeysArrayList[num8]);
					}
					DataControlRowState dataControlRowState = DataControlRowState.Normal;
					if (num8 == editIndex)
					{
						dataControlRowState |= DataControlRowState.Edit;
					}
					if (num8 == this._selectedIndex)
					{
						dataControlRowState |= DataControlRowState.Selected;
					}
					if (num8 % 2 != 0)
					{
						dataControlRowState |= DataControlRowState.Alternate;
					}
					GridViewRow gridViewRow = this.CreateRow(num8, num9, dataControlRowType, dataControlRowState, dataBinding, obj2, array, rows, null);
					this._rowsArray.Add(gridViewRow);
					num2++;
					num9++;
					num8++;
				}
				if (num8 == 0)
				{
					this.CreateRow(-1, -1, DataControlRowType.EmptyDataRow, DataControlRowState.Normal, dataBinding, null, array, rows, null);
				}
				this._footerRow = this.CreateRow(-1, -1, DataControlRowType.Footer, DataControlRowState.Normal, dataBinding, null, array, rows, null);
				if (!this.ShowFooter)
				{
					this._footerRow.Visible = false;
				}
				if (isPagingEnabled && this.PagerSettings.Visible && this._pagerSettings.IsPagerOnBottom)
				{
					this._bottomPagerRow = this.CreateRow(-1, -1, DataControlRowType.Pager, DataControlRowState.Normal, dataBinding, null, array, rows, pagedDataSource);
				}
			}
			int num10 = -1;
			if (dataBinding)
			{
				if (enumerator != null)
				{
					if (pagedDataSource.IsPagingEnabled)
					{
						this._pageCount = pagedDataSource.PageCount;
						if (pagedDataSource.IsCustomPagingEnabled)
						{
							num10 = num2;
						}
						else
						{
							num10 = pagedDataSource.DataSourceCount;
						}
					}
					else
					{
						this._pageCount = 1;
						num10 = num2;
					}
				}
				else
				{
					this._pageCount = 0;
				}
			}
			if (this.PageCount == 1)
			{
				if (this._topPagerRow != null)
				{
					this._topPagerRow.Visible = false;
				}
				if (this._bottomPagerRow != null)
				{
					this._bottomPagerRow.Visible = false;
				}
			}
			return num10;
		}

		/// <summary>Creates a new child table.</summary>
		/// <returns>Always returns a new <see cref="T:System.Web.UI.WebControls.Table" /> that represents the child table.</returns>
		// Token: 0x060032E8 RID: 13032 RVA: 0x0009BCB4 File Offset: 0x00099EB4
		protected virtual Table CreateChildTable()
		{
			return new ChildTable(string.IsNullOrEmpty(this.ID) ? null : this.ClientID);
		}

		/// <summary>Creates the default style for the control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that represents the style for the control.</returns>
		// Token: 0x060032E9 RID: 13033 RVA: 0x000A5448 File Offset: 0x000A3648
		protected override Style CreateControlStyle()
		{
			return new TableStyle
			{
				GridLines = GridLines.Both,
				CellSpacing = 0
			};
		}

		/// <summary>Creates the set of column fields used to build the control hierarchy.</summary>
		/// <param name="dataSource">A <see cref="T:System.Web.UI.WebControls.PagedDataSource" /> that represents the data source. </param>
		/// <param name="useDataSource">
		///       <see langword="true" /> to use the data source specified by the <paramref name="dataSource" /> parameter; otherwise, <see langword="false" />. </param>
		/// <returns>A <see cref="T:System.Collections.ICollection" /> that contains the fields used to build the control hierarchy.</returns>
		// Token: 0x060032EA RID: 13034 RVA: 0x000A546C File Offset: 0x000A366C
		protected virtual ICollection CreateColumns(PagedDataSource dataSource, bool useDataSource)
		{
			ArrayList arrayList = new ArrayList();
			bool autoGenerateEditButton = this.AutoGenerateEditButton;
			bool autoGenerateDeleteButton = this.AutoGenerateDeleteButton;
			bool autoGenerateSelectButton = this.AutoGenerateSelectButton;
			if (autoGenerateEditButton || autoGenerateDeleteButton || autoGenerateSelectButton)
			{
				CommandField commandField = new CommandField();
				commandField.ButtonType = ButtonType.Link;
				if (autoGenerateEditButton)
				{
					commandField.ShowEditButton = true;
				}
				if (autoGenerateDeleteButton)
				{
					commandField.ShowDeleteButton = true;
				}
				if (autoGenerateSelectButton)
				{
					commandField.ShowSelectButton = true;
				}
				arrayList.Add(commandField);
			}
			foreach (object obj in this.Columns)
			{
				DataControlField dataControlField = (DataControlField)obj;
				arrayList.Add(dataControlField);
			}
			if (this.AutoGenerateColumns)
			{
				if (this.ColumnsGeneratorInternal is GridViewColumnsGenerator)
				{
					((GridViewColumnsGenerator)this.ColumnsGeneratorInternal).DataItem = dataSource;
					((GridViewColumnsGenerator)this.ColumnsGeneratorInternal).InDataBinding = useDataSource;
				}
				arrayList.AddRange(this.ColumnsGeneratorInternal.GenerateFields(this));
			}
			return arrayList;
		}

		/// <summary>Creates the <see cref="T:System.Web.UI.DataSourceSelectArguments" /> object that contains the arguments that get passed to the data source for processing.</summary>
		/// <returns>A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> that contains the arguments that get passed to the data source.</returns>
		// Token: 0x060032EB RID: 13035 RVA: 0x000A5574 File Offset: 0x000A3774
		protected override DataSourceSelectArguments CreateDataSourceSelectArguments()
		{
			DataSourceSelectArguments dataSourceSelectArguments = new DataSourceSelectArguments();
			DataSourceView data = this.GetData();
			bool flag = this.AllowPaging && data.CanPage;
			string text = this.SortExpressionInternal;
			if (this.SortDirectionInternal == SortDirection.Descending && !string.IsNullOrEmpty(text))
			{
				text += " DESC";
			}
			dataSourceSelectArguments.SortExpression = text;
			if (flag)
			{
				if (data.CanRetrieveTotalRowCount)
				{
					dataSourceSelectArguments.RetrieveTotalRowCount = true;
					dataSourceSelectArguments.MaximumRows = this.PageSize;
				}
				else
				{
					dataSourceSelectArguments.MaximumRows = -1;
				}
				dataSourceSelectArguments.StartRowIndex = checked(this.PageSize * this.PageIndex);
			}
			return dataSourceSelectArguments;
		}

		// Token: 0x060032EC RID: 13036 RVA: 0x000A5608 File Offset: 0x000A3808
		private void CreateNextPrevPager(TableRow row, PagedDataSource pagedDataSource, bool addFirstLastPageButtons)
		{
			PagerSettings pagerSettings = this.PagerSettings;
			string previousPageImageUrl = pagerSettings.PreviousPageImageUrl;
			string nextPageImageUrl = pagerSettings.NextPageImageUrl;
			bool isFirstPage = pagedDataSource.IsFirstPage;
			bool isLastPage = pagedDataSource.IsLastPage;
			if (addFirstLastPageButtons && !isFirstPage)
			{
				TableCell tableCell = new TableCell();
				row.Cells.Add(tableCell);
				string firstPageImageUrl = pagerSettings.FirstPageImageUrl;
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
				TableCell tableCell4 = new TableCell();
				row.Cells.Add(tableCell4);
				string lastPageImageUrl = pagerSettings.LastPageImageUrl;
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

		// Token: 0x060032ED RID: 13037 RVA: 0x000A597C File Offset: 0x000A3B7C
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
				int num6 = pagedDataSource.CurrentPageIndex / pageButtonCount;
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
				TableCell tableCell = new TableCell();
				row.Cells.Add(tableCell);
				string firstPageImageUrl = pagerSettings.FirstPageImageUrl;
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
				TableCell tableCell5 = new TableCell();
				row.Cells.Add(tableCell5);
				string lastPageImageUrl = pagerSettings.LastPageImageUrl;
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

		// Token: 0x060032EE RID: 13038 RVA: 0x000A5D88 File Offset: 0x000A3F88
		private GridViewRow CreateRow(int rowIndex, int dataSourceIndex, DataControlRowType rowType, DataControlRowState rowState, bool dataBind, object dataItem, DataControlField[] fields, TableRowCollection rows, PagedDataSource pagedDataSource)
		{
			GridViewRow gridViewRow = this.CreateRow(rowIndex, dataSourceIndex, rowType, rowState);
			GridViewRowEventArgs e = new GridViewRowEventArgs(gridViewRow);
			if (rowType != DataControlRowType.Pager)
			{
				this.InitializeRow(gridViewRow, fields);
			}
			else
			{
				this.InitializePager(gridViewRow, fields.Length, pagedDataSource);
			}
			if (dataBind)
			{
				gridViewRow.DataItem = dataItem;
			}
			this.OnRowCreated(e);
			rows.Add(gridViewRow);
			if (dataBind)
			{
				gridViewRow.DataBind();
				this.OnRowDataBound(e);
				gridViewRow.DataItem = null;
			}
			return gridViewRow;
		}

		/// <summary>Creates a row in the <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <param name="rowIndex">The index of the row to create. </param>
		/// <param name="dataSourceIndex">The index of the data source item to bind to the row. </param>
		/// <param name="rowType">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowType" /> values. </param>
		/// <param name="rowState">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> values. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.GridViewRow" /> created using the specified parameters.</returns>
		// Token: 0x060032EF RID: 13039 RVA: 0x000A5DF9 File Offset: 0x000A3FF9
		protected virtual GridViewRow CreateRow(int rowIndex, int dataSourceIndex, DataControlRowType rowType, DataControlRowState rowState)
		{
			return new GridViewRow(rowIndex, dataSourceIndex, rowType, rowState);
		}

		// Token: 0x060032F0 RID: 13040 RVA: 0x000A5E08 File Offset: 0x000A4008
		private PagedDataSource CreatePagedDataSource()
		{
			return new PagedDataSource
			{
				CurrentPageIndex = this.PageIndex,
				PageSize = this.PageSize,
				AllowPaging = this.AllowPaging,
				AllowCustomPaging = this.AllowCustomPaging,
				AllowServerPaging = false,
				VirtualCount = this.VirtualItemCount
			};
		}

		// Token: 0x060032F1 RID: 13041 RVA: 0x000A5E60 File Offset: 0x000A4060
		private PagedDataSource CreateServerPagedDataSource(int totalRowCount)
		{
			return new PagedDataSource
			{
				CurrentPageIndex = this.PageIndex,
				PageSize = this.PageSize,
				AllowPaging = this.AllowPaging,
				AllowCustomPaging = false,
				AllowServerPaging = true,
				VirtualCount = totalRowCount
			};
		}

		/// <summary>Binds the data source to the <see cref="T:System.Web.UI.WebControls.GridView" /> control. This method cannot be inherited.</summary>
		// Token: 0x060032F2 RID: 13042 RVA: 0x0009BCD1 File Offset: 0x00099ED1
		public sealed override void DataBind()
		{
			base.DataBind();
		}

		/// <summary>Deletes the record at the specified index from the data source.</summary>
		/// <param name="rowIndex">The index of the row to delete.</param>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Web.UI.WebControls.GridView" /> control is not bound to a data source control.</exception>
		/// <exception cref="T:System.NotSupportedException">The data source control that the <see cref="T:System.Web.UI.WebControls.GridView" /> control is bound to does not support delete operations, or there is no delete command defined for the data source.</exception>
		// Token: 0x060032F3 RID: 13043 RVA: 0x000A5EAD File Offset: 0x000A40AD
		public virtual void DeleteRow(int rowIndex)
		{
			this.ResetModelValidationGroup(this.EnableModelValidation, string.Empty);
			this.HandleDelete(null, rowIndex);
		}

		// Token: 0x060032F4 RID: 13044 RVA: 0x000A5EC8 File Offset: 0x000A40C8
		private bool DetermineRenderClientScript()
		{
			if (!this._renderClientScriptValid)
			{
				this._renderClientScript = false;
				if (this.EnableSortingAndPagingCallbacks && this.Context != null && this.Page != null && this.Page.RequestInternal != null && this.Page.Request.Browser.SupportsCallback && !base.IsParentedToUpdatePanel)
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

		/// <summary>Retrieves the values of each field declared within the specified row and stores them in the specified <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> object.</summary>
		/// <param name="fieldValues">An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> used to store the field values.</param>
		/// <param name="row">The <see cref="T:System.Web.UI.WebControls.GridViewRow" /> from which to retrieve the field values.</param>
		/// <param name="includeReadOnlyFields">
		///       <see langword="true" /> to include read-only fields; otherwise, <see langword="false" />.</param>
		/// <param name="includePrimaryKey">
		///       <see langword="true" /> to include the primary key field or fields; otherwise, <see langword="false" />.</param>
		// Token: 0x060032F5 RID: 13045 RVA: 0x000A5FA0 File Offset: 0x000A41A0
		protected virtual void ExtractRowValues(IOrderedDictionary fieldValues, GridViewRow row, bool includeReadOnlyFields, bool includePrimaryKey)
		{
			if (fieldValues == null)
			{
				return;
			}
			ICollection collection = this.CreateColumns(null, false);
			int count = collection.Count;
			object[] array = new object[count];
			string[] dataKeyNamesInternal = this.DataKeyNamesInternal;
			collection.CopyTo(array, 0);
			int num = 0;
			while (num < count && num < row.Cells.Count)
			{
				if (((DataControlField)array[num]).Visible)
				{
					OrderedDictionary orderedDictionary = new OrderedDictionary();
					((DataControlField)array[num]).ExtractValuesFromCell(orderedDictionary, row.Cells[num] as DataControlFieldCell, row.RowState, includeReadOnlyFields);
					foreach (object obj in orderedDictionary)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						if (!includePrimaryKey)
						{
							object[] array2 = dataKeyNamesInternal;
							if (Array.IndexOf<object>(array2, dictionaryEntry.Key) != -1)
							{
								continue;
							}
						}
						fieldValues[dictionaryEntry.Key] = dictionaryEntry.Value;
					}
				}
				num++;
			}
		}

		/// <summary>Returns the result of a callback event that targets a control.</summary>
		/// <returns>The results of the callback.</returns>
		// Token: 0x060032F6 RID: 13046 RVA: 0x000A60B4 File Offset: 0x000A42B4
		protected virtual string GetCallbackResult()
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			IStateFormatter2 stateFormatter = this.StateFormatter;
			this.RenderTableContents(htmlTextWriter);
			htmlTextWriter.Flush();
			htmlTextWriter.Close();
			string text = stateFormatter.Serialize(this.SaveDataKeysState(), Purpose.WebForms_GridView_DataKeys);
			string text2 = stateFormatter.Serialize(this.SortExpression, Purpose.WebForms_GridView_SortExpression);
			return string.Concat(new string[]
			{
				Convert.ToString(this.PageIndex, CultureInfo.InvariantCulture),
				"|",
				Convert.ToString((int)this.SortDirection, CultureInfo.InvariantCulture),
				"|",
				text2,
				"|",
				text,
				"|",
				stringWriter.ToString()
			});
		}

		/// <summary>Creates the callback script for a button that performs a sorting operation.</summary>
		/// <param name="buttonControl">The button control for which to create the callback script.</param>
		/// <param name="argument">The arguments to pass to the callback script.</param>
		/// <returns>The callback script for a button that performs a sorting operation.</returns>
		// Token: 0x060032F7 RID: 13047 RVA: 0x000A6178 File Offset: 0x000A4378
		protected virtual string GetCallbackScript(IButtonControl buttonControl, string argument)
		{
			if (this.DetermineRenderClientScript())
			{
				if (string.IsNullOrEmpty(argument) && buttonControl.CommandName == "Sort")
				{
					argument = this.BuildCallbackArgument(buttonControl.CommandArgument, this.SortDirection);
				}
				if (this.Page != null)
				{
					this.Page.ClientScript.RegisterForEventValidation(this.UniqueID, argument);
				}
				string text = "javascript:__gv" + this.ClientID + ".callback";
				return text + "(" + argument + "); return false;";
			}
			return null;
		}

		// Token: 0x060032F8 RID: 13048 RVA: 0x000A6203 File Offset: 0x000A4403
		private int GetRowIndex(GridViewRow row, string commandArgument)
		{
			if (row != null)
			{
				return row.RowIndex;
			}
			return Convert.ToInt32(commandArgument, CultureInfo.InvariantCulture);
		}

		// Token: 0x060032F9 RID: 13049 RVA: 0x000A621A File Offset: 0x000A441A
		private bool TryGetRowIndex(GridViewRow row, string commandArgument, out int rowIndex)
		{
			if (row != null)
			{
				rowIndex = row.RowIndex;
				return true;
			}
			return int.TryParse(commandArgument, NumberStyles.Integer, CultureInfo.InvariantCulture, out rowIndex);
		}

		// Token: 0x060032FA RID: 13050 RVA: 0x000A6238 File Offset: 0x000A4438
		private void HandleCancel(int rowIndex)
		{
			bool isDataBindingAutomatic = base.IsDataBindingAutomatic;
			GridViewCancelEditEventArgs e = new GridViewCancelEditEventArgs(rowIndex);
			this.OnRowCancelingEdit(e);
			if (e.Cancel)
			{
				return;
			}
			if (isDataBindingAutomatic)
			{
				this.EditIndex = -1;
			}
			base.RequiresDataBinding = true;
		}

		// Token: 0x060032FB RID: 13051 RVA: 0x000A6274 File Offset: 0x000A4474
		private void HandleDelete(GridViewRow row, int rowIndex)
		{
			DataSourceView dataSourceView = null;
			bool isDataBindingAutomatic = base.IsDataBindingAutomatic;
			if (isDataBindingAutomatic)
			{
				dataSourceView = this.GetData();
				if (dataSourceView == null)
				{
					throw new HttpException(SR.GetString("GridView_DataSourceReturnedNullView", new object[] { this.ID }));
				}
			}
			if (row == null && rowIndex < this.Rows.Count)
			{
				row = this.Rows[rowIndex];
			}
			GridViewDeleteEventArgs e = new GridViewDeleteEventArgs(rowIndex);
			if (row != null)
			{
				this.ExtractRowValues(e.Values, row, true, false);
			}
			if (this.DataKeys.Count > rowIndex)
			{
				foreach (object obj in this.DataKeys[rowIndex].Values)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					e.Keys.Add(dictionaryEntry.Key, dictionaryEntry.Value);
					if (e.Values.Contains(dictionaryEntry.Key))
					{
						e.Values.Remove(dictionaryEntry.Key);
					}
				}
			}
			this.OnRowDeleting(e);
			if (e.Cancel)
			{
				return;
			}
			this._deletedRowIndex = rowIndex;
			if (isDataBindingAutomatic)
			{
				this._deleteKeys = e.Keys;
				this._deleteValues = e.Values;
				dataSourceView.Delete(e.Keys, e.Values, new DataSourceViewOperationCallback(this.HandleDeleteCallback));
			}
		}

		// Token: 0x060032FC RID: 13052 RVA: 0x000A63E4 File Offset: 0x000A45E4
		private bool HandleDeleteCallback(int affectedRows, Exception ex)
		{
			GridViewDeletedEventArgs e = new GridViewDeletedEventArgs(affectedRows, ex);
			e.SetKeys(this._deleteKeys);
			e.SetValues(this._deleteValues);
			this.OnRowDeleted(e);
			this._deleteKeys = null;
			this._deleteValues = null;
			if (ex != null && !e.ExceptionHandled && this.PageIsValidAfterModelException())
			{
				return false;
			}
			this.EditIndex = -1;
			if (affectedRows > 0)
			{
				int num;
				if (this.AllowPaging && this.AllowCustomPaging)
				{
					num = this.VirtualItemCount;
				}
				else
				{
					num = (int)this.ViewState["_!ItemCount"];
				}
				int num2 = Math.Max(0, num - affectedRows);
				if (this.AllowPaging)
				{
					int num3 = Math.Max(1, checked(num2 + this.PageSize - 1) / this.PageSize);
					this._pageIndex = Math.Min(this._pageIndex, num3 - 1);
				}
				if (this.SelectedIndex >= 0)
				{
					if (num2 == 0)
					{
						this.SelectedIndex = -1;
					}
					else
					{
						int num4 = (this.AllowPaging ? (this.PageIndex * this.PageSize + this.SelectedIndex) : this.SelectedIndex);
						if (num4 > num2)
						{
							int num5 = (this.AllowPaging ? (num2 % this.PageSize) : num2);
							this.SelectedIndex = num5;
						}
					}
				}
			}
			this._deletedRowIndex = -1;
			base.RequiresDataBinding = true;
			return true;
		}

		// Token: 0x060032FD RID: 13053 RVA: 0x000A6524 File Offset: 0x000A4724
		private void HandleEdit(int rowIndex)
		{
			GridViewEditEventArgs e = new GridViewEditEventArgs(rowIndex);
			this.OnRowEditing(e);
			if (e.Cancel)
			{
				return;
			}
			this.EditIndex = e.NewEditIndex;
			base.RequiresDataBinding = true;
		}

		// Token: 0x060032FE RID: 13054 RVA: 0x000A655C File Offset: 0x000A475C
		private bool HandleEvent(EventArgs e, bool causesValidation, string validationGroup)
		{
			bool flag = false;
			this.ResetModelValidationGroup(causesValidation, validationGroup);
			GridViewCommandEventArgs e2 = e as GridViewCommandEventArgs;
			if (e2 != null)
			{
				this.OnRowCommand(e2);
				if (e2.Handled)
				{
					return true;
				}
				flag = true;
				string commandName = e2.CommandName;
				int num2;
				if (StringUtil.EqualsIgnoreCase(commandName, "Select"))
				{
					this.HandleSelect(this.GetRowIndex(e2.Row, (string)e2.CommandArgument));
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "Page"))
				{
					string text = (string)e2.CommandArgument;
					int num = this.PageIndex;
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
				else if (StringUtil.EqualsIgnoreCase(commandName, "Sort"))
				{
					this.HandleSort((string)e2.CommandArgument);
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "Edit"))
				{
					this.HandleEdit(this.GetRowIndex(e2.Row, (string)e2.CommandArgument));
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "Update"))
				{
					this.HandleUpdate(e2.Row, this.GetRowIndex(e2.Row, (string)e2.CommandArgument), causesValidation);
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "Cancel"))
				{
					this.HandleCancel(this.GetRowIndex(e2.Row, (string)e2.CommandArgument));
				}
				else if (StringUtil.EqualsIgnoreCase(commandName, "Delete"))
				{
					this.HandleDelete(e2.Row, this.GetRowIndex(e2.Row, (string)e2.CommandArgument));
				}
				else if (this.TryGetRowIndex(e2.Row, (string)e2.CommandArgument, out num2))
				{
					flag = this.HandleCommand(e2.Row, num2, commandName);
				}
			}
			return flag;
		}

		// Token: 0x060032FF RID: 13055 RVA: 0x000A6770 File Offset: 0x000A4970
		private bool HandleCommand(GridViewRow row, int rowIndex, string commandName)
		{
			DataSourceView dataSourceView = null;
			if (!base.IsDataBindingAutomatic)
			{
				return false;
			}
			dataSourceView = this.GetData();
			if (dataSourceView == null)
			{
				throw new HttpException(SR.GetString("GridView_DataSourceReturnedNullView", new object[] { this.ID }));
			}
			if (row == null && rowIndex < this.Rows.Count)
			{
				row = this.Rows[rowIndex];
			}
			if (!dataSourceView.CanExecute(commandName))
			{
				return false;
			}
			OrderedDictionary orderedDictionary = new OrderedDictionary();
			OrderedDictionary orderedDictionary2 = new OrderedDictionary();
			if (row != null)
			{
				this.ExtractRowValues(orderedDictionary, row, true, false);
			}
			if (this.DataKeys.Count > rowIndex)
			{
				foreach (object obj in this.DataKeys[rowIndex].Values)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					orderedDictionary2.Add(dictionaryEntry.Key, dictionaryEntry.Value);
					if (orderedDictionary.Contains(dictionaryEntry.Key))
					{
						orderedDictionary.Remove(dictionaryEntry.Key);
					}
				}
			}
			dataSourceView.ExecuteCommand(commandName, orderedDictionary2, orderedDictionary, new DataSourceViewOperationCallback(this.HandleCommandCallback));
			return true;
		}

		// Token: 0x06003300 RID: 13056 RVA: 0x000A68A0 File Offset: 0x000A4AA0
		private bool HandleCommandCallback(int affectedRows, Exception ex)
		{
			if (ex != null && this.PageIsValidAfterModelException())
			{
				return false;
			}
			this.EditIndex = -1;
			base.RequiresDataBinding = true;
			return true;
		}

		// Token: 0x06003301 RID: 13057 RVA: 0x000A68C0 File Offset: 0x000A4AC0
		private void HandlePage(int newPage)
		{
			if (!this.AllowPaging)
			{
				return;
			}
			GridViewPageEventArgs e = new GridViewPageEventArgs(newPage);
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
				this.ClearDataKeys();
				this.EditIndex = -1;
				this._pageIndex = e.NewPageIndex;
			}
			this.OnPageIndexChanged(EventArgs.Empty);
			base.RequiresDataBinding = true;
		}

		// Token: 0x06003302 RID: 13058 RVA: 0x000A694C File Offset: 0x000A4B4C
		private void HandleSelect(int rowIndex)
		{
			GridViewSelectEventArgs e = new GridViewSelectEventArgs(rowIndex);
			this.OnSelectedIndexChanging(e);
			if (e.Cancel)
			{
				return;
			}
			this.SelectedIndex = e.NewSelectedIndex;
			this.OnSelectedIndexChanged(EventArgs.Empty);
		}

		// Token: 0x06003303 RID: 13059 RVA: 0x000A6988 File Offset: 0x000A4B88
		private void HandleSort(string sortExpression)
		{
			if (!this.AllowSorting)
			{
				return;
			}
			SortDirection sortDirection = SortDirection.Ascending;
			if (this.SortExpressionInternal == sortExpression && this.SortDirectionInternal == SortDirection.Ascending)
			{
				sortDirection = SortDirection.Descending;
			}
			this.HandleSort(sortExpression, sortDirection);
		}

		// Token: 0x06003304 RID: 13060 RVA: 0x000A69C0 File Offset: 0x000A4BC0
		private void HandleSort(string sortExpression, SortDirection sortDirection)
		{
			bool isDataBindingAutomatic = base.IsDataBindingAutomatic;
			GridViewSortEventArgs e = new GridViewSortEventArgs(sortExpression, sortDirection);
			this.OnSorting(e);
			if (e.Cancel)
			{
				return;
			}
			if (isDataBindingAutomatic)
			{
				this.ClearDataKeys();
				if (this.GetData() == null)
				{
					throw new HttpException(SR.GetString("GridView_DataSourceReturnedNullView", new object[] { this.ID }));
				}
				this.EditIndex = -1;
				this.SortExpressionInternal = e.SortExpression;
				this.SortDirectionInternal = e.SortDirection;
				this._pageIndex = 0;
			}
			this.OnSorted(EventArgs.Empty);
			base.RequiresDataBinding = true;
		}

		// Token: 0x06003305 RID: 13061 RVA: 0x000A6A58 File Offset: 0x000A4C58
		private void HandleUpdate(GridViewRow row, int rowIndex, bool causesValidation)
		{
			if (causesValidation && this.Page != null && !this.Page.IsValid)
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
					throw new HttpException(SR.GetString("GridView_DataSourceReturnedNullView", new object[] { this.ID }));
				}
			}
			GridViewUpdateEventArgs e = new GridViewUpdateEventArgs(rowIndex);
			foreach (object obj in this.BoundFieldValues)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				e.OldValues.Add(dictionaryEntry.Key, dictionaryEntry.Value);
			}
			if (this.DataKeys.Count > rowIndex)
			{
				foreach (object obj2 in this.DataKeys[rowIndex].Values)
				{
					DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
					e.Keys.Add(dictionaryEntry2.Key, dictionaryEntry2.Value);
				}
			}
			if (row == null && this.Rows.Count > rowIndex)
			{
				row = this.Rows[rowIndex];
			}
			if (row != null)
			{
				this.ExtractRowValues(e.NewValues, row, false, true);
			}
			this.OnRowUpdating(e);
			if (e.Cancel)
			{
				return;
			}
			if (isDataBindingAutomatic)
			{
				this._updateKeys = e.Keys;
				this._updateOldValues = e.OldValues;
				this._updateNewValues = e.NewValues;
				dataSourceView.Update(e.Keys, e.NewValues, e.OldValues, new DataSourceViewOperationCallback(this.HandleUpdateCallback));
			}
		}

		// Token: 0x06003306 RID: 13062 RVA: 0x000A6C24 File Offset: 0x000A4E24
		private bool HandleUpdateCallback(int affectedRows, Exception ex)
		{
			GridViewUpdatedEventArgs e = new GridViewUpdatedEventArgs(affectedRows, ex);
			e.SetKeys(this._updateKeys);
			e.SetOldValues(this._updateOldValues);
			e.SetNewValues(this._updateNewValues);
			this.OnRowUpdated(e);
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
				this.EditIndex = -1;
				base.RequiresDataBinding = true;
			}
			return true;
		}

		/// <summary>Initializes the pager row displayed when the paging feature is enabled.</summary>
		/// <param name="row">A <see cref="T:System.Web.UI.WebControls.GridViewRow" /> that represents the pager row to initialize. </param>
		/// <param name="columnSpan">The number of columns the pager row should span. </param>
		/// <param name="pagedDataSource">A <see cref="T:System.Web.UI.WebControls.PagedDataSource" /> that represents the data source. </param>
		// Token: 0x06003307 RID: 13063 RVA: 0x000A6CD0 File Offset: 0x000A4ED0
		protected virtual void InitializePager(GridViewRow row, int columnSpan, PagedDataSource pagedDataSource)
		{
			TableCell tableCell = new TableCell();
			if (columnSpan > 1)
			{
				tableCell.ColumnSpan = columnSpan;
			}
			PagerSettings pagerSettings = this.PagerSettings;
			if (this._pagerTemplate != null)
			{
				this.InitializeTemplateRow(row, columnSpan);
				return;
			}
			PagerTable pagerTable = new PagerTable();
			TableRow tableRow = new TableRow();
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
			tableCell.Controls.Add(pagerTable);
			pagerTable.Rows.Add(tableRow);
			row.Cells.Add(tableCell);
		}

		/// <summary>Initializes a row in the <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <param name="row">A <see cref="T:System.Web.UI.WebControls.GridViewRow" /> that represents the row to initialize. </param>
		/// <param name="fields">An array of <see cref="T:System.Web.UI.WebControls.DataControlField" /> objects that represent the column fields in the <see cref="T:System.Web.UI.WebControls.GridView" /> control. </param>
		// Token: 0x06003308 RID: 13064 RVA: 0x000A6D84 File Offset: 0x000A4F84
		protected virtual void InitializeRow(GridViewRow row, DataControlField[] fields)
		{
			DataControlRowType rowType = row.RowType;
			DataControlRowState rowState = row.RowState;
			int rowIndex = row.RowIndex;
			bool flag = false;
			if (rowType == DataControlRowType.EmptyDataRow)
			{
				this.InitializeTemplateRow(row, fields.Length);
				return;
			}
			TableCellCollection cells = row.Cells;
			string rowHeaderColumn = this.RowHeaderColumn;
			if (rowType == DataControlRowType.Header)
			{
				flag = this.UseAccessibleHeader;
			}
			for (int i = 0; i < fields.Length; i++)
			{
				DataControlFieldCell dataControlFieldCell;
				if (rowType == DataControlRowType.Header && flag)
				{
					dataControlFieldCell = new DataControlFieldHeaderCell(fields[i]);
					((DataControlFieldHeaderCell)dataControlFieldCell).Scope = TableHeaderScope.Column;
					((DataControlFieldHeaderCell)dataControlFieldCell).AbbreviatedText = fields[i].AccessibleHeaderText;
				}
				else
				{
					BoundField boundField = fields[i] as BoundField;
					if (rowHeaderColumn.Length > 0 && boundField != null && boundField.DataField == rowHeaderColumn)
					{
						dataControlFieldCell = new DataControlFieldHeaderCell(fields[i]);
						((DataControlFieldHeaderCell)dataControlFieldCell).Scope = TableHeaderScope.Row;
					}
					else
					{
						dataControlFieldCell = new DataControlFieldCell(fields[i]);
					}
				}
				DataControlCellType dataControlCellType;
				if (rowType != DataControlRowType.Header)
				{
					if (rowType != DataControlRowType.Footer)
					{
						dataControlCellType = DataControlCellType.DataCell;
					}
					else
					{
						dataControlCellType = DataControlCellType.Footer;
					}
				}
				else
				{
					dataControlCellType = DataControlCellType.Header;
				}
				fields[i].InitializeCell(dataControlFieldCell, dataControlCellType, rowState, rowIndex);
				cells.Add(dataControlFieldCell);
			}
		}

		// Token: 0x06003309 RID: 13065 RVA: 0x000A6EA0 File Offset: 0x000A50A0
		private void InitializeTemplateRow(GridViewRow row, int columnSpan)
		{
			TableCell tableCell = null;
			ITemplate template = null;
			DataControlRowType rowType = row.RowType;
			if (rowType != DataControlRowType.Pager)
			{
				if (rowType == DataControlRowType.EmptyDataRow)
				{
					if (this._emptyDataTemplate != null)
					{
						tableCell = new TableCell();
						template = this._emptyDataTemplate;
					}
					else
					{
						tableCell = new TableCell();
						string emptyDataText = this.EmptyDataText;
						if (emptyDataText.Length > 0)
						{
							tableCell.Text = emptyDataText;
						}
					}
				}
			}
			else if (this._pagerTemplate != null)
			{
				tableCell = new TableCell();
				template = this._pagerTemplate;
			}
			if (tableCell != null)
			{
				if (columnSpan > 1)
				{
					tableCell.ColumnSpan = columnSpan;
				}
				if (template != null)
				{
					template.InstantiateIn(tableCell);
				}
				row.Cells.Add(tableCell);
			}
		}

		/// <summary>Loads the state of the properties in the <see cref="T:System.Web.UI.WebControls.GridView" /> control that need to be persisted, even when the <see cref="P:System.Web.UI.Control.EnableViewState" /> property is set to <see langword="false" />.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that contains the saved control state values for the control.</param>
		// Token: 0x0600330A RID: 13066 RVA: 0x000A6F30 File Offset: 0x000A5130
		protected internal override void LoadControlState(object savedState)
		{
			this._editIndex = -1;
			this._pageIndex = 0;
			this._selectedIndex = -1;
			this._sortExpression = string.Empty;
			this._sortDirection = SortDirection.Ascending;
			this._dataKeyNames = new string[0];
			this._pageCount = -1;
			object[] array = savedState as object[];
			if (array != null)
			{
				base.LoadControlState(array[0]);
				if (array[1] != null)
				{
					this._editIndex = (int)array[1];
				}
				if (array[2] != null)
				{
					this._pageIndex = (int)array[2];
				}
				if (array[3] != null)
				{
					this._selectedIndex = (int)array[3];
				}
				if (array[4] != null)
				{
					this._sortExpression = (string)array[4];
				}
				if (array[5] != null)
				{
					this._sortDirection = (SortDirection)array[5];
				}
				if (array[6] != null)
				{
					this._dataKeyNames = (string[])array[6];
				}
				if (array[7] != null)
				{
					this.LoadDataKeysState(array[7]);
				}
				if (array[8] != null)
				{
					this._pageCount = (int)array[8];
				}
				if (array[9] != null && this._dataKeyNames != null && this._dataKeyNames.Length != 0)
				{
					this._persistedDataKey = new DataKey(new OrderedDictionary(this._dataKeyNames.Length), this._dataKeyNames);
					((IStateManager)this._persistedDataKey).LoadViewState(array[9]);
				}
				if (array[10] != null)
				{
					this._clientIDRowSuffix = (string[])array[10];
				}
				if (array[11] != null)
				{
					this.LoadClientIDRowSuffixDataKeysState(array[11]);
					return;
				}
			}
			else
			{
				base.LoadControlState(null);
			}
		}

		// Token: 0x0600330B RID: 13067 RVA: 0x000A7094 File Offset: 0x000A5294
		private void LoadDataKeysState(object state)
		{
			if (state != null)
			{
				object[] array = (object[])state;
				string[] dataKeyNamesInternal = this.DataKeyNamesInternal;
				int num = dataKeyNamesInternal.Length;
				this.ClearDataKeys();
				for (int i = 0; i < array.Length; i++)
				{
					this.DataKeysArrayList.Add(new DataKey(new OrderedDictionary(num), dataKeyNamesInternal));
					((IStateManager)this.DataKeysArrayList[i]).LoadViewState(array[i]);
				}
			}
		}

		// Token: 0x0600330C RID: 13068 RVA: 0x000A70FC File Offset: 0x000A52FC
		private void LoadClientIDRowSuffixDataKeysState(object state)
		{
			if (state != null)
			{
				object[] array = (object[])state;
				string[] clientIDRowSuffixInternal = this.ClientIDRowSuffixInternal;
				int num = clientIDRowSuffixInternal.Length;
				this._clientIDRowSuffixArrayList = null;
				for (int i = 0; i < array.Length; i++)
				{
					this.ClientIDRowSuffixArrayList.Add(new DataKey(new OrderedDictionary(num), clientIDRowSuffixInternal));
					((IStateManager)this.ClientIDRowSuffixArrayList[i]).LoadViewState(array[i]);
				}
			}
		}

		// Token: 0x0600330D RID: 13069 RVA: 0x000A7164 File Offset: 0x000A5364
		private bool LoadHiddenFieldState(string pageIndex, string sortDirection, string sortExpressionSerialized, string dataKeysSerialized)
		{
			bool flag = false;
			int num = int.Parse(pageIndex, CultureInfo.InvariantCulture);
			SortDirection sortDirection2 = (SortDirection)int.Parse(sortDirection, CultureInfo.InvariantCulture);
			string text = string.Empty;
			object obj = null;
			if (!string.IsNullOrEmpty(sortExpressionSerialized) || !string.IsNullOrEmpty(dataKeysSerialized))
			{
				if (this.Page == null)
				{
					throw new InvalidOperationException();
				}
				if (!string.IsNullOrEmpty(sortExpressionSerialized))
				{
					text = (string)this.StateFormatter.Deserialize(sortExpressionSerialized, Purpose.WebForms_GridView_SortExpression);
				}
				if (!string.IsNullOrEmpty(dataKeysSerialized))
				{
					obj = this.StateFormatter.Deserialize(dataKeysSerialized, Purpose.WebForms_GridView_DataKeys);
				}
			}
			if (this._pageIndex != num || this._sortDirection != sortDirection2 || this._sortExpression != text)
			{
				flag = true;
				this._pageIndex = num;
				this._sortExpression = text;
				this._sortDirection = sortDirection2;
				if (obj != null)
				{
					if (this._dataKeysArrayList != null)
					{
						this._dataKeysArrayList.Clear();
					}
					this.LoadDataKeysState(obj);
				}
			}
			return flag;
		}

		/// <summary>Loads the previously saved view state of the <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that contains the saved view state values for the control. </param>
		// Token: 0x0600330E RID: 13070 RVA: 0x000A7248 File Offset: 0x000A5448
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				object[] array = (object[])savedState;
				base.LoadViewState(array[0]);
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
					((IStateManager)this.RowStyle).LoadViewState(array[5]);
				}
				if (array[6] != null)
				{
					((IStateManager)this.AlternatingRowStyle).LoadViewState(array[6]);
				}
				if (array[7] != null)
				{
					((IStateManager)this.SelectedRowStyle).LoadViewState(array[7]);
				}
				if (array[8] != null)
				{
					((IStateManager)this.EditRowStyle).LoadViewState(array[8]);
				}
				if (array[9] != null)
				{
					((IStateManager)this.PagerSettings).LoadViewState(array[9]);
				}
				if (array[10] != null)
				{
					OrderedDictionaryStateHelper.LoadViewState((OrderedDictionary)this.BoundFieldValues, (ArrayList)array[10]);
				}
				if (array[11] != null)
				{
					((IStateManager)base.ControlStyle).LoadViewState(array[11]);
				}
				if (array[12] != null)
				{
					((IStateManager)this.ColumnsGeneratorInternal).LoadViewState(array[12]);
				}
				if (array[13] != null)
				{
					((IStateManager)this.SortedAscendingCellStyle).LoadViewState(array[13]);
				}
				if (array[14] != null)
				{
					((IStateManager)this.SortedDescendingCellStyle).LoadViewState(array[14]);
				}
				if (array[15] != null)
				{
					((IStateManager)this.SortedAscendingHeaderStyle).LoadViewState(array[15]);
				}
				if (array[16] != null)
				{
					((IStateManager)this.SortedDescendingHeaderStyle).LoadViewState(array[16]);
					return;
				}
			}
			else
			{
				base.LoadViewState(null);
			}
		}

		/// <summary>Determines whether the event for the Web server control is passed up the page's user interface (UI) server control hierarchy.</summary>
		/// <param name="source">The source of the event. </param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains event data. </param>
		/// <returns>
		///     <see langword="true" /> if the event has been canceled; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600330F RID: 13071 RVA: 0x000A73C4 File Offset: 0x000A55C4
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			bool flag = false;
			string text = string.Empty;
			GridViewCommandEventArgs e2 = e as GridViewCommandEventArgs;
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

		/// <summary>Rebinds the <see cref="T:System.Web.UI.WebControls.GridView" /> control to its data after the <see cref="P:System.Web.UI.WebControls.DataBoundControl.DataMember" />, <see cref="P:System.Web.UI.WebControls.BaseDataBoundControl.DataSource" />, or <see cref="P:System.Web.UI.WebControls.DataBoundControl.DataSourceID" /> property is changed.</summary>
		// Token: 0x06003310 RID: 13072 RVA: 0x000A7409 File Offset: 0x000A5609
		protected override void OnDataPropertyChanged()
		{
			this._storedDataValid = false;
			base.OnDataPropertyChanged();
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.DataSourceView.DataSourceViewChanged" /> event.</summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06003311 RID: 13073 RVA: 0x000A7418 File Offset: 0x000A5618
		protected override void OnDataSourceViewChanged(object sender, EventArgs e)
		{
			this.ClearDataKeys();
			base.OnDataSourceViewChanged(sender, e);
		}

		// Token: 0x06003312 RID: 13074 RVA: 0x0009CFBE File Offset: 0x0009B1BE
		private void OnFieldsChanged(object sender, EventArgs e)
		{
			if (base.Initialized)
			{
				base.RequiresDataBinding = true;
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Init" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains event data. </param>
		// Token: 0x06003313 RID: 13075 RVA: 0x000A7428 File Offset: 0x000A5628
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Page != null)
			{
				if (this.DataKeyNames.Length != 0 && !this.AutoGenerateColumns)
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

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.GridView.PageIndexChanged" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains event data. </param>
		// Token: 0x06003314 RID: 13076 RVA: 0x000A7490 File Offset: 0x000A5690
		protected virtual void OnPageIndexChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[GridView.EventPageIndexChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Sets the initialized state of the data-bound control before the control is loaded.</summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06003315 RID: 13077 RVA: 0x000A74C0 File Offset: 0x000A56C0
		protected override void OnPagePreLoad(object sender, EventArgs e)
		{
			if (this.Page != null && !this.Page.IsCallback && this.Page.RequestValueCollection != null)
			{
				string text = "__gv" + this.ClientID + "__hidden";
				string text2 = this.Page.RequestValueCollection[text];
				if (!string.IsNullOrEmpty(text2) && this.ParseHiddenFieldState(text2))
				{
					this._editIndex = -1;
					base.RequiresDataBinding = true;
				}
			}
			base.OnPagePreLoad(sender, e);
		}

		// Token: 0x06003316 RID: 13078 RVA: 0x0009CFBE File Offset: 0x0009B1BE
		private void OnPagerPropertyChanged(object sender, EventArgs e)
		{
			if (base.Initialized)
			{
				base.RequiresDataBinding = true;
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.GridView.PageIndexChanging" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.GridViewPageEventArgs" /> that contains event data. </param>
		/// <exception cref="T:System.Web.HttpException">There is no handler for the <see cref="E:System.Web.UI.WebControls.GridView.PageIndexChanging" /> event.</exception>
		// Token: 0x06003317 RID: 13079 RVA: 0x000A7540 File Offset: 0x000A5740
		protected virtual void OnPageIndexChanging(GridViewPageEventArgs e)
		{
			bool isDataBindingAutomatic = base.IsDataBindingAutomatic;
			GridViewPageEventHandler gridViewPageEventHandler = (GridViewPageEventHandler)base.Events[GridView.EventPageIndexChanging];
			if (gridViewPageEventHandler != null)
			{
				gridViewPageEventHandler(this, e);
				return;
			}
			if (!isDataBindingAutomatic && !e.Cancel)
			{
				throw new HttpException(SR.GetString("GridView_UnhandledEvent", new object[] { this.ID, "PageIndexChanging" }));
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06003318 RID: 13080 RVA: 0x000A75A8 File Offset: 0x000A57A8
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.DetermineRenderClientScript() && this.Page != null)
			{
				string text = "__gv" + this.ClientID;
				ClientScriptManager clientScript = this.Page.ClientScript;
				clientScript.RegisterClientScriptResource(typeof(GridView), "GridView.js");
				string callbackEventReference = clientScript.GetCallbackEventReference(this, text + ".getHiddenFieldContents(arg)", "GridView_OnCallback", text);
				string text2 = text + "__hidden";
				clientScript.RegisterHiddenField(text2, string.Empty);
				IStateFormatter2 stateFormatter = this.StateFormatter;
				string text3 = stateFormatter.Serialize(this.SortExpression, Purpose.WebForms_GridView_SortExpression);
				string text4 = string.Format(CultureInfo.InvariantCulture, "\r\nvar {0} = new GridView();\r\n{0}.stateField = document.getElementById('{1}');\r\n{0}.panelElement = document.getElementById('{0}__div');\r\n{0}.pageIndex = {3};\r\n{0}.sortExpression = \"{4}\";\r\n{0}.sortDirection = {5};\r\n{0}.setStateField();\r\n{0}.callback = function(arg) {{\r\n    {2};\r\n}};", new object[]
				{
					text,
					text2,
					callbackEventReference,
					this.PageIndex,
					text3,
					(int)this.SortDirection
				});
				clientScript.RegisterStartupScript(typeof(GridView), text, text4, true);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.GridView.RowCancelingEdit" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.GridViewCancelEditEventArgs" /> that contains event data. </param>
		/// <exception cref="T:System.Web.HttpException">There is no handler for the <see cref="E:System.Web.UI.WebControls.GridView.RowCancelingEdit" /> event.</exception>
		// Token: 0x06003319 RID: 13081 RVA: 0x000A76AC File Offset: 0x000A58AC
		protected virtual void OnRowCancelingEdit(GridViewCancelEditEventArgs e)
		{
			bool isDataBindingAutomatic = base.IsDataBindingAutomatic;
			GridViewCancelEditEventHandler gridViewCancelEditEventHandler = (GridViewCancelEditEventHandler)base.Events[GridView.EventRowCancelingEdit];
			if (gridViewCancelEditEventHandler != null)
			{
				gridViewCancelEditEventHandler(this, e);
				return;
			}
			if (!isDataBindingAutomatic && !e.Cancel)
			{
				throw new HttpException(SR.GetString("GridView_UnhandledEvent", new object[] { this.ID, "RowCancelingEdit" }));
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.GridView.RowCommand" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.GridViewCommandEventArgs" /> that contains event data.</param>
		// Token: 0x0600331A RID: 13082 RVA: 0x000A7714 File Offset: 0x000A5914
		protected virtual void OnRowCommand(GridViewCommandEventArgs e)
		{
			GridViewCommandEventHandler gridViewCommandEventHandler = (GridViewCommandEventHandler)base.Events[GridView.EventRowCommand];
			if (gridViewCommandEventHandler != null)
			{
				gridViewCommandEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.GridView.RowCreated" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.GridViewRowEventArgs" /> that contains event data. </param>
		// Token: 0x0600331B RID: 13083 RVA: 0x000A7744 File Offset: 0x000A5944
		protected virtual void OnRowCreated(GridViewRowEventArgs e)
		{
			GridViewRowEventHandler gridViewRowEventHandler = (GridViewRowEventHandler)base.Events[GridView.EventRowCreated];
			if (gridViewRowEventHandler != null)
			{
				gridViewRowEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.GridView.RowDataBound" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.GridViewRowEventArgs" /> that contains event data.</param>
		// Token: 0x0600331C RID: 13084 RVA: 0x000A7774 File Offset: 0x000A5974
		protected virtual void OnRowDataBound(GridViewRowEventArgs e)
		{
			GridViewRowEventHandler gridViewRowEventHandler = (GridViewRowEventHandler)base.Events[GridView.EventRowDataBound];
			if (gridViewRowEventHandler != null)
			{
				gridViewRowEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.GridView.RowDeleted" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.GridViewDeletedEventArgs" /> that contains event data. </param>
		// Token: 0x0600331D RID: 13085 RVA: 0x000A77A4 File Offset: 0x000A59A4
		protected virtual void OnRowDeleted(GridViewDeletedEventArgs e)
		{
			GridViewDeletedEventHandler gridViewDeletedEventHandler = (GridViewDeletedEventHandler)base.Events[GridView.EventRowDeleted];
			if (gridViewDeletedEventHandler != null)
			{
				gridViewDeletedEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.GridView.RowDeleting" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.GridViewDeleteEventArgs" /> that contains event data. </param>
		/// <exception cref="T:System.Web.HttpException">There is no handler for the <see cref="E:System.Web.UI.WebControls.GridView.RowDeleting" /> event.</exception>
		// Token: 0x0600331E RID: 13086 RVA: 0x000A77D4 File Offset: 0x000A59D4
		protected virtual void OnRowDeleting(GridViewDeleteEventArgs e)
		{
			bool isDataBindingAutomatic = base.IsDataBindingAutomatic;
			GridViewDeleteEventHandler gridViewDeleteEventHandler = (GridViewDeleteEventHandler)base.Events[GridView.EventRowDeleting];
			if (gridViewDeleteEventHandler != null)
			{
				gridViewDeleteEventHandler(this, e);
				return;
			}
			if (!isDataBindingAutomatic && !e.Cancel)
			{
				throw new HttpException(SR.GetString("GridView_UnhandledEvent", new object[] { this.ID, "RowDeleting" }));
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.GridView.RowEditing" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.GridViewEditEventArgs" /> that contains event data. </param>
		/// <exception cref="T:System.Web.HttpException">There is no handler for the <see cref="E:System.Web.UI.WebControls.GridView.RowEditing" /> event.</exception>
		// Token: 0x0600331F RID: 13087 RVA: 0x000A783C File Offset: 0x000A5A3C
		protected virtual void OnRowEditing(GridViewEditEventArgs e)
		{
			bool isDataBindingAutomatic = base.IsDataBindingAutomatic;
			GridViewEditEventHandler gridViewEditEventHandler = (GridViewEditEventHandler)base.Events[GridView.EventRowEditing];
			if (gridViewEditEventHandler != null)
			{
				gridViewEditEventHandler(this, e);
				return;
			}
			if (!isDataBindingAutomatic && !e.Cancel)
			{
				throw new HttpException(SR.GetString("GridView_UnhandledEvent", new object[] { this.ID, "RowEditing" }));
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.GridView.RowUpdated" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.GridViewUpdatedEventArgs" /> that contains event data.</param>
		// Token: 0x06003320 RID: 13088 RVA: 0x000A78A4 File Offset: 0x000A5AA4
		protected virtual void OnRowUpdated(GridViewUpdatedEventArgs e)
		{
			GridViewUpdatedEventHandler gridViewUpdatedEventHandler = (GridViewUpdatedEventHandler)base.Events[GridView.EventRowUpdated];
			if (gridViewUpdatedEventHandler != null)
			{
				gridViewUpdatedEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.GridView.RowUpdating" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.GridViewUpdateEventArgs" /> that contains event data.</param>
		/// <exception cref="T:System.Web.HttpException">There is no handler for the <see cref="E:System.Web.UI.WebControls.GridView.RowUpdating" /> event.</exception>
		// Token: 0x06003321 RID: 13089 RVA: 0x000A78D4 File Offset: 0x000A5AD4
		protected virtual void OnRowUpdating(GridViewUpdateEventArgs e)
		{
			bool isDataBindingAutomatic = base.IsDataBindingAutomatic;
			GridViewUpdateEventHandler gridViewUpdateEventHandler = (GridViewUpdateEventHandler)base.Events[GridView.EventRowUpdating];
			if (gridViewUpdateEventHandler != null)
			{
				gridViewUpdateEventHandler(this, e);
				return;
			}
			if (!isDataBindingAutomatic && !e.Cancel)
			{
				throw new HttpException(SR.GetString("GridView_UnhandledEvent", new object[] { this.ID, "RowUpdating" }));
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.GridView.SelectedIndexChanged" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains event data.</param>
		// Token: 0x06003322 RID: 13090 RVA: 0x000A793C File Offset: 0x000A5B3C
		protected virtual void OnSelectedIndexChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[GridView.EventSelectedIndexChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.GridView.SelectedIndexChanging" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.GridViewSelectEventArgs" /> that contains event data.</param>
		// Token: 0x06003323 RID: 13091 RVA: 0x000A796C File Offset: 0x000A5B6C
		protected virtual void OnSelectedIndexChanging(GridViewSelectEventArgs e)
		{
			GridViewSelectEventHandler gridViewSelectEventHandler = (GridViewSelectEventHandler)base.Events[GridView.EventSelectedIndexChanging];
			if (gridViewSelectEventHandler != null)
			{
				gridViewSelectEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.GridView.Sorted" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains event data.</param>
		// Token: 0x06003324 RID: 13092 RVA: 0x000A799C File Offset: 0x000A5B9C
		protected virtual void OnSorted(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[GridView.EventSorted];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.GridView.Sorting" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.GridViewSortEventArgs" /> that contains event data.</param>
		/// <exception cref="T:System.Web.HttpException">There is no handler for the <see cref="E:System.Web.UI.WebControls.GridView.Sorting" /> event.</exception>
		// Token: 0x06003325 RID: 13093 RVA: 0x000A79CC File Offset: 0x000A5BCC
		protected virtual void OnSorting(GridViewSortEventArgs e)
		{
			bool isDataBindingAutomatic = base.IsDataBindingAutomatic;
			GridViewSortEventHandler gridViewSortEventHandler = (GridViewSortEventHandler)base.Events[GridView.EventSorting];
			if (gridViewSortEventHandler != null)
			{
				gridViewSortEventHandler(this, e);
				return;
			}
			if (!isDataBindingAutomatic && !e.Cancel)
			{
				throw new HttpException(SR.GetString("GridView_UnhandledEvent", new object[] { this.ID, "Sorting" }));
			}
		}

		// Token: 0x06003326 RID: 13094 RVA: 0x000A7A34 File Offset: 0x000A5C34
		private bool PageIsValidAfterModelException()
		{
			if (this._modelValidationGroup == null)
			{
				return true;
			}
			this.Page.Validate(this._modelValidationGroup);
			return this.Page.IsValid;
		}

		// Token: 0x06003327 RID: 13095 RVA: 0x000A7A5C File Offset: 0x000A5C5C
		private bool ParseHiddenFieldState(string state)
		{
			string[] array = state.Split(new char[] { '|' });
			return array.Length == 4 && this.LoadHiddenFieldState(array[0], array[1], array[2], array[3]);
		}

		/// <summary>Binds the specified data source to the <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <param name="data">An <see cref="T:System.Collections.IEnumerable" /> that contains the data source.</param>
		// Token: 0x06003328 RID: 13096 RVA: 0x000A7A98 File Offset: 0x000A5C98
		protected internal override void PerformDataBinding(IEnumerable data)
		{
			base.PerformDataBinding(data);
			int editIndex = this.EditIndex;
			if (base.IsDataBindingAutomatic && editIndex != -1 && editIndex < this.Rows.Count && base.IsViewStateEnabled)
			{
				this.BoundFieldValues.Clear();
				this.ExtractRowValues(this.BoundFieldValues, this.Rows[editIndex], true, false);
			}
			if (this.EnablePersistedSelection)
			{
				string[] dataKeyNamesInternal = this.DataKeyNamesInternal;
				if (dataKeyNamesInternal == null || dataKeyNamesInternal.Length == 0)
				{
					throw new InvalidOperationException(SR.GetString("GridView_PersistedSelectionRequiresDataKeysNames"));
				}
			}
		}

		// Token: 0x06003329 RID: 13097 RVA: 0x000A7B20 File Offset: 0x000A5D20
		private void ApplySortingStyle(TableCell cell, DataControlField field, TableItemStyle ascendingStyle, TableItemStyle descendingStyle)
		{
			if (!string.IsNullOrEmpty(this.SortExpression) && string.Equals(field.SortExpression, this.SortExpression, StringComparison.OrdinalIgnoreCase))
			{
				if (this.SortDirection == SortDirection.Ascending)
				{
					cell.MergeStyle(ascendingStyle);
					return;
				}
				cell.MergeStyle(descendingStyle);
			}
		}

		/// <summary>Establishes the control hierarchy.</summary>
		// Token: 0x0600332A RID: 13098 RVA: 0x000A7B5C File Offset: 0x000A5D5C
		protected internal virtual void PrepareControlHierarchy()
		{
			if (this.Controls.Count == 0)
			{
				return;
			}
			bool controlStyleCreated = base.ControlStyleCreated;
			Table table = (Table)this.Controls[0];
			table.CopyBaseAttributes(this);
			if (controlStyleCreated && !base.ControlStyle.IsEmpty)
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
			TableRowCollection rows = table.Rows;
			Style style = null;
			if (this._alternatingRowStyle != null)
			{
				style = new TableItemStyle();
				style.CopyFrom(this._rowStyle);
				style.CopyFrom(this._alternatingRowStyle);
			}
			else
			{
				style = this._rowStyle;
			}
			int num = 0;
			bool flag = true;
			foreach (object obj in rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				switch (gridViewRow.RowType)
				{
				case DataControlRowType.Header:
					if (this.ShowHeader && this._headerStyle != null)
					{
						gridViewRow.MergeStyle(this._headerStyle);
					}
					break;
				case DataControlRowType.Footer:
					if (this.ShowFooter && this._footerStyle != null)
					{
						gridViewRow.MergeStyle(this._footerStyle);
					}
					break;
				case DataControlRowType.DataRow:
					if ((gridViewRow.RowState & DataControlRowState.Edit) != DataControlRowState.Normal)
					{
						Style style2 = new TableItemStyle();
						if (gridViewRow.RowIndex % 2 != 0)
						{
							style2.CopyFrom(style);
						}
						else
						{
							style2.CopyFrom(this._rowStyle);
						}
						if (gridViewRow.RowIndex == this.SelectedIndex)
						{
							style2.CopyFrom(this._selectedRowStyle);
						}
						style2.CopyFrom(this._editRowStyle);
						gridViewRow.MergeStyle(style2);
					}
					else if ((gridViewRow.RowState & DataControlRowState.Selected) != DataControlRowState.Normal)
					{
						Style style3 = new TableItemStyle();
						if (gridViewRow.RowIndex % 2 != 0)
						{
							style3.CopyFrom(style);
						}
						else
						{
							style3.CopyFrom(this._rowStyle);
						}
						style3.CopyFrom(this._selectedRowStyle);
						gridViewRow.MergeStyle(style3);
					}
					else if ((gridViewRow.RowState & DataControlRowState.Alternate) != DataControlRowState.Normal)
					{
						gridViewRow.MergeStyle(style);
					}
					else
					{
						gridViewRow.MergeStyle(this._rowStyle);
					}
					break;
				case DataControlRowType.Pager:
					if (gridViewRow.Visible && this._pagerStyle != null)
					{
						gridViewRow.MergeStyle(this._pagerStyle);
					}
					break;
				case DataControlRowType.EmptyDataRow:
					gridViewRow.MergeStyle(this._emptyDataRowStyle);
					break;
				}
				bool flag2 = (gridViewRow.RowState & DataControlRowState.Selected) == DataControlRowState.Normal || ((gridViewRow.RowState & DataControlRowState.Selected) != DataControlRowState.Normal && this._selectedRowStyle == null);
				if (gridViewRow.RowType != DataControlRowType.Pager && gridViewRow.RowType != DataControlRowType.EmptyDataRow)
				{
					foreach (object obj2 in gridViewRow.Cells)
					{
						TableCell tableCell = (TableCell)obj2;
						DataControlFieldCell dataControlFieldCell = tableCell as DataControlFieldCell;
						if (dataControlFieldCell != null)
						{
							DataControlField containingField = dataControlFieldCell.ContainingField;
							if (containingField != null)
							{
								if (!containingField.Visible)
								{
									tableCell.Visible = false;
								}
								else
								{
									if (gridViewRow.RowType == DataControlRowType.DataRow && flag)
									{
										num++;
									}
									Style style4;
									switch (gridViewRow.RowType)
									{
									case DataControlRowType.Header:
										style4 = containingField.HeaderStyleInternal;
										this.ApplySortingStyle(tableCell, containingField, this._sortedAscendingHeaderStyle, this._sortedDescendingHeaderStyle);
										break;
									case DataControlRowType.Footer:
										style4 = containingField.FooterStyleInternal;
										break;
									case DataControlRowType.DataRow:
										style4 = containingField.ItemStyleInternal;
										if (flag2)
										{
											this.ApplySortingStyle(tableCell, containingField, this._sortedAscendingCellStyle, this._sortedDescendingCellStyle);
										}
										break;
									default:
										style4 = containingField.ItemStyleInternal;
										break;
									}
									if (style4 != null)
									{
										tableCell.MergeStyle(style4);
									}
									if (gridViewRow.RowType == DataControlRowType.DataRow)
									{
										foreach (object obj3 in tableCell.Controls)
										{
											Control control = (Control)obj3;
											WebControl webControl = control as WebControl;
											Style controlStyleInternal = containingField.ControlStyleInternal;
											if (webControl != null && controlStyleInternal != null && !controlStyleInternal.IsEmpty)
											{
												webControl.ControlStyle.CopyFrom(controlStyleInternal);
											}
										}
									}
								}
							}
						}
					}
					if (gridViewRow.RowType == DataControlRowType.DataRow)
					{
						flag = false;
					}
				}
			}
			if (this.Rows.Count > 0 && num != this.Rows[0].Cells.Count)
			{
				if (this._topPagerRow != null && this._topPagerRow.Cells.Count > 0)
				{
					this._topPagerRow.Cells[0].ColumnSpan = num;
				}
				if (this._bottomPagerRow != null && this._bottomPagerRow.Cells.Count > 0)
				{
					this._bottomPagerRow.Cells[0].ColumnSpan = num;
				}
			}
		}

		/// <summary>Creates the arguments for the callback handler in the <see cref="M:System.Web.UI.ClientScriptManager.GetCallbackEventReference(System.Web.UI.Control,System.String,System.String,System.String,System.Boolean)" /> method.</summary>
		/// <param name="eventArgument">The argument to pass to the event handler.</param>
		// Token: 0x0600332B RID: 13099 RVA: 0x000A80A0 File Offset: 0x000A62A0
		protected virtual void RaiseCallbackEvent(string eventArgument)
		{
			string[] array = eventArgument.Split(new char[] { '|' });
			IStateFormatter2 stateFormatter = this.StateFormatter;
			base.ValidateEvent(this.UniqueID, string.Concat(new string[]
			{
				"\"",
				array[0],
				"|",
				array[1],
				"|",
				array[2],
				"|",
				array[3],
				"\""
			}));
			this.LoadHiddenFieldState(array[4], array[5], array[6], array[7]);
			int num = int.Parse(array[0], CultureInfo.InvariantCulture);
			string text = array[2];
			int num2 = int.Parse(array[1], CultureInfo.InvariantCulture);
			if (num == this.PageIndex)
			{
				SortDirection sortDirection = SortDirection.Ascending;
				string text2 = (string)stateFormatter.Deserialize(text, Purpose.WebForms_GridView_SortExpression);
				if (text2 == this.SortExpressionInternal && this.SortDirectionInternal == SortDirection.Ascending)
				{
					sortDirection = SortDirection.Descending;
				}
				this.SortExpressionInternal = text2;
				this.SortDirectionInternal = sortDirection;
				this._pageIndex = 0;
			}
			else
			{
				this.EditIndex = -1;
				this._pageIndex = num;
			}
			this.DataBind();
		}

		/// <summary>Raises the appropriate events for the <see cref="T:System.Web.UI.WebControls.GridView" /> control when it posts back to the server.</summary>
		/// <param name="eventArgument">The event argument from which to create a <see cref="T:System.Web.UI.WebControls.CommandEventArgs" /> for the event or events that are raised.</param>
		// Token: 0x0600332C RID: 13100 RVA: 0x000A81B8 File Offset: 0x000A63B8
		protected virtual void RaisePostBackEvent(string eventArgument)
		{
			base.ValidateEvent(this.UniqueID, eventArgument);
			int num = eventArgument.IndexOf('$');
			if (num < 0)
			{
				return;
			}
			CommandEventArgs e = new CommandEventArgs(eventArgument.Substring(0, num), eventArgument.Substring(num + 1));
			GridViewCommandEventArgs e2 = new GridViewCommandEventArgs(null, this, e);
			this.HandleEvent(e2, false, string.Empty);
		}

		/// <summary>Renders the Web server control content to the client's browser using the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> used to render the server control content on the client's browser. </param>
		// Token: 0x0600332D RID: 13101 RVA: 0x000A820E File Offset: 0x000A640E
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.Render(writer, !base.DesignMode);
		}

		// Token: 0x0600332E RID: 13102 RVA: 0x000A8220 File Offset: 0x000A6420
		private void Render(HtmlTextWriter writer, bool renderPanel)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			this.PrepareControlHierarchy();
			if (renderPanel)
			{
				string clientID = this.ClientID;
				if (this.DetermineRenderClientScript())
				{
					if (clientID == null)
					{
						throw new HttpException(SR.GetString("GridView_MustBeParented"));
					}
					StringBuilder stringBuilder = new StringBuilder("__gv", clientID.Length + 9);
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

		// Token: 0x0600332F RID: 13103 RVA: 0x000A82BB File Offset: 0x000A64BB
		private void RenderTableContents(HtmlTextWriter writer)
		{
			this.Render(writer, false);
		}

		// Token: 0x06003330 RID: 13104 RVA: 0x000A82C5 File Offset: 0x000A64C5
		private void ResetModelValidationGroup(bool causesValidation, string validationGroup)
		{
			this._modelValidationGroup = null;
			if (causesValidation)
			{
				this.Page.Validate(validationGroup);
				if (this.EnableModelValidation)
				{
					this._modelValidationGroup = validationGroup;
				}
			}
		}

		/// <summary>Saves the state of the properties in the <see cref="T:System.Web.UI.WebControls.GridView" /> control that need to be persisted, even when the <see cref="P:System.Web.UI.Control.EnableViewState" /> property is set to <see langword="false" />.</summary>
		/// <returns>Returns the server control's current view state. If there is no view state associated with the control, this method returns <see langword="null" />.</returns>
		// Token: 0x06003331 RID: 13105 RVA: 0x000A82EC File Offset: 0x000A64EC
		protected internal override object SaveControlState()
		{
			object obj = base.SaveControlState();
			if (obj != null || this._pageIndex != 0 || this._editIndex != -1 || this._selectedIndex != -1 || (this._sortExpression != null && this._sortExpression.Length != 0) || (this._sortDirection != SortDirection.Ascending || (this._dataKeyNames != null && this._dataKeyNames.Length != 0)) || (this._dataKeysArrayList != null && this._dataKeysArrayList.Count > 0) || this._pageCount != -1)
			{
				return new object[]
				{
					obj,
					(this._editIndex == -1) ? null : this._editIndex,
					(this._pageIndex == 0) ? null : this._pageIndex,
					(this._selectedIndex == -1) ? null : this._selectedIndex,
					(this._sortExpression == null || this._sortExpression.Length == 0) ? null : this._sortExpression,
					(this._sortDirection == SortDirection.Ascending) ? null : ((int)this._sortDirection),
					(this._dataKeyNames == null || this._dataKeyNames.Length == 0) ? null : this._dataKeyNames,
					this.SaveDataKeysState(),
					this._pageCount,
					(this._persistedDataKey == null) ? null : ((IStateManager)this._persistedDataKey).SaveViewState(),
					(this._clientIDRowSuffix == null || this._clientIDRowSuffix.Length == 0) ? null : this._clientIDRowSuffix,
					this.SaveClientIDRowSuffixDataKeysState()
				};
			}
			return true;
		}

		// Token: 0x06003332 RID: 13106 RVA: 0x000A8480 File Offset: 0x000A6680
		private object SaveDataKeysState()
		{
			object obj = new object();
			int num = 0;
			if (this._dataKeysArrayList != null && this._dataKeysArrayList.Count > 0)
			{
				num = this._dataKeysArrayList.Count;
				obj = new object[num];
				for (int i = 0; i < num; i++)
				{
					((object[])obj)[i] = ((IStateManager)this._dataKeysArrayList[i]).SaveViewState();
				}
			}
			if (this._dataKeysArrayList != null && num != 0)
			{
				return obj;
			}
			return null;
		}

		// Token: 0x06003333 RID: 13107 RVA: 0x000A84F8 File Offset: 0x000A66F8
		private object SaveClientIDRowSuffixDataKeysState()
		{
			object obj = new object();
			int num = 0;
			if (this._clientIDRowSuffixArrayList != null && this._clientIDRowSuffixArrayList.Count > 0)
			{
				num = this._clientIDRowSuffixArrayList.Count;
				obj = new object[num];
				for (int i = 0; i < num; i++)
				{
					((object[])obj)[i] = ((IStateManager)this._clientIDRowSuffixArrayList[i]).SaveViewState();
				}
			}
			if (this._clientIDRowSuffixArrayList != null && num != 0)
			{
				return obj;
			}
			return null;
		}

		/// <summary>Loads the previously saved view state of the <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>A <see cref="T:System.Object" /> that contains the saved view state values for the control.</returns>
		// Token: 0x06003334 RID: 13108 RVA: 0x000A8570 File Offset: 0x000A6770
		protected override object SaveViewState()
		{
			object obj = base.SaveViewState();
			object obj2 = ((this._fieldCollection != null) ? ((IStateManager)this._fieldCollection).SaveViewState() : null);
			object obj3 = ((this._pagerStyle != null) ? ((IStateManager)this._pagerStyle).SaveViewState() : null);
			object obj4 = ((this._headerStyle != null) ? ((IStateManager)this._headerStyle).SaveViewState() : null);
			object obj5 = ((this._footerStyle != null) ? ((IStateManager)this._footerStyle).SaveViewState() : null);
			object obj6 = ((this._rowStyle != null) ? ((IStateManager)this._rowStyle).SaveViewState() : null);
			object obj7 = ((this._alternatingRowStyle != null) ? ((IStateManager)this._alternatingRowStyle).SaveViewState() : null);
			object obj8 = ((this._selectedRowStyle != null) ? ((IStateManager)this._selectedRowStyle).SaveViewState() : null);
			object obj9 = ((this._editRowStyle != null) ? ((IStateManager)this._editRowStyle).SaveViewState() : null);
			object obj10 = ((this._boundFieldValues != null) ? OrderedDictionaryStateHelper.SaveViewState(this._boundFieldValues) : null);
			object obj11 = ((this._pagerSettings != null) ? ((IStateManager)this._pagerSettings).SaveViewState() : null);
			object obj12 = (base.ControlStyleCreated ? ((IStateManager)base.ControlStyle).SaveViewState() : null);
			object obj13 = ((this._sortedAscendingCellStyle != null) ? ((IStateManager)this._sortedAscendingCellStyle).SaveViewState() : null);
			object obj14 = ((this._sortedDescendingCellStyle != null) ? ((IStateManager)this._sortedDescendingCellStyle).SaveViewState() : null);
			object obj15 = ((this._sortedAscendingHeaderStyle != null) ? ((IStateManager)this._sortedAscendingHeaderStyle).SaveViewState() : null);
			object obj16 = ((this._sortedDescendingHeaderStyle != null) ? ((IStateManager)this._sortedDescendingHeaderStyle).SaveViewState() : null);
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
				obj11,
				obj10,
				obj12,
				(this.ColumnsGeneratorInternal is IStateManager) ? ((IStateManager)this.ColumnsGeneratorInternal).SaveViewState() : null,
				obj13,
				obj14,
				obj15,
				obj16
			};
		}

		// Token: 0x06003335 RID: 13109 RVA: 0x000A877C File Offset: 0x000A697C
		private void ResetPersistedSelectedIndex()
		{
			if (this.EnablePersistedSelection && this._persistedDataKey != null)
			{
				this._selectedIndex = -1;
			}
		}

		// Token: 0x06003336 RID: 13110 RVA: 0x000A8795 File Offset: 0x000A6995
		private void SetPersistedDataKey(int dataItemIndex, DataKey currentKey)
		{
			if (this._persistedDataKey == null)
			{
				if (this._selectedIndex == dataItemIndex)
				{
					this._persistedDataKey = currentKey;
					return;
				}
			}
			else if (this._persistedDataKey.Equals(currentKey))
			{
				this._selectedIndex = dataItemIndex;
			}
		}

		/// <summary>Sets the page index of the <see cref="T:System.Web.UI.WebControls.GridView" /> control by using the row index.</summary>
		/// <param name="rowIndex">The index of the row on the page to edit.</param>
		// Token: 0x06003337 RID: 13111 RVA: 0x000A87C5 File Offset: 0x000A69C5
		public void SetPageIndex(int rowIndex)
		{
			this.HandlePage(rowIndex);
		}

		/// <summary>Selects the row to edit in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <param name="rowIndex">The index of the row to edit.</param>
		// Token: 0x06003338 RID: 13112 RVA: 0x000A87CE File Offset: 0x000A69CE
		public void SelectRow(int rowIndex)
		{
			this.HandleSelect(rowIndex);
		}

		/// <summary>Puts a row in edit mode in a <see cref="T:System.Web.UI.WebControls.GridView" /> control by using the specified row index.</summary>
		/// <param name="rowIndex">The index of the row to edit.</param>
		// Token: 0x06003339 RID: 13113 RVA: 0x000A87D7 File Offset: 0x000A69D7
		public void SetEditRow(int rowIndex)
		{
			this.HandleEdit(rowIndex);
		}

		// Token: 0x0600333A RID: 13114 RVA: 0x000A87E0 File Offset: 0x000A69E0
		private void SelectCallback(IEnumerable data)
		{
			throw new HttpException(SR.GetString("DataBoundControl_DataSourceDoesntSupportPaging", new object[] { this.DataSourceID }));
		}

		/// <summary>Sorts the <see cref="T:System.Web.UI.WebControls.GridView" /> control based on the specified sort expression and direction.</summary>
		/// <param name="sortExpression">The sort expression with which to sort the <see cref="T:System.Web.UI.WebControls.GridView" /> control.</param>
		/// <param name="sortDirection">One of the <see cref="T:System.Web.UI.WebControls.SortDirection" /> values.</param>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Web.UI.WebControls.GridView" /> control is bound to a data source control, but the <see cref="T:System.Web.UI.DataSourceView" /> that is associated with the data source is <see langword="null" />.</exception>
		// Token: 0x0600333B RID: 13115 RVA: 0x000A8800 File Offset: 0x000A6A00
		public virtual void Sort(string sortExpression, SortDirection sortDirection)
		{
			this.HandleSort(sortExpression, sortDirection);
		}

		/// <summary>Tracks view-state changes to the <see cref="T:System.Web.UI.WebControls.GridView" /> control so they can be stored in the control's <see cref="T:System.Web.UI.StateBag" /> object. This object is accessible through the <see cref="P:System.Web.UI.Control.ViewState" /> property.</summary>
		// Token: 0x0600333C RID: 13116 RVA: 0x000A880C File Offset: 0x000A6A0C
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
			if (this._sortedAscendingCellStyle != null)
			{
				((IStateManager)this._sortedAscendingCellStyle).TrackViewState();
			}
			if (this._sortedDescendingCellStyle != null)
			{
				((IStateManager)this._sortedDescendingCellStyle).TrackViewState();
			}
			if (this._sortedAscendingHeaderStyle != null)
			{
				((IStateManager)this._sortedAscendingHeaderStyle).TrackViewState();
			}
			if (this._sortedDescendingHeaderStyle != null)
			{
				((IStateManager)this._sortedDescendingHeaderStyle).TrackViewState();
			}
			if (this._alternatingRowStyle != null)
			{
				((IStateManager)this._alternatingRowStyle).TrackViewState();
			}
			if (this._selectedRowStyle != null)
			{
				((IStateManager)this._selectedRowStyle).TrackViewState();
			}
			if (this._editRowStyle != null)
			{
				((IStateManager)this._editRowStyle).TrackViewState();
			}
			if (this._pagerSettings != null)
			{
				((IStateManager)this._pagerSettings).TrackViewState();
			}
			if (base.ControlStyleCreated)
			{
				((IStateManager)base.ControlStyle).TrackViewState();
			}
			if (this._dataKeyArray != null)
			{
				((IStateManager)this._dataKeyArray).TrackViewState();
			}
		}

		// Token: 0x0600333D RID: 13117 RVA: 0x000A893C File Offset: 0x000A6B3C
		internal override void UpdateModelDataSourceProperties(ModelDataSource modelDataSource)
		{
			string text = ((this.DataKeyNamesInternal.Length != 0) ? this.DataKeyNamesInternal[0] : "");
			modelDataSource.UpdateProperties(this.ItemType, this.SelectMethod, this.UpdateMethod, base.InsertMethod, this.DeleteMethod, text);
		}

		/// <summary>Updates the record at the specified row index using the field values of the row.</summary>
		/// <param name="rowIndex">The index of the row to update.</param>
		/// <param name="causesValidation">
		///       <see langword="true" /> to perform page validation when this method is called; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.Web.HttpException">The <see cref="T:System.Web.UI.WebControls.GridView" /> control is bound to a data source control, but the <see cref="T:System.Web.UI.DataSourceView" /> associated with the data source is <see langword="null" />.</exception>
		// Token: 0x0600333E RID: 13118 RVA: 0x000A8987 File Offset: 0x000A6B87
		public virtual void UpdateRow(int rowIndex, bool causesValidation)
		{
			this.ResetModelValidationGroup(causesValidation, string.Empty);
			this.HandleUpdate(null, rowIndex, causesValidation);
		}

		/// <summary>Raises the appropriate events for the <see cref="T:System.Web.UI.WebControls.GridView" /> control when it posts back to the server.</summary>
		/// <param name="eventArgument">The event argument from which to create a <see cref="T:System.Web.UI.WebControls.CommandEventArgs" /> for the event or events that are raised.</param>
		// Token: 0x0600333F RID: 13119 RVA: 0x000A899E File Offset: 0x000A6B9E
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEvent(eventArgument);
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.PostBackOptions" /> object that represents the postback behavior of the specified button control.</summary>
		/// <param name="buttonControl">The button control for which to create the callback script.</param>
		/// <returns>A <see cref="T:System.Web.UI.PostBackOptions" /> that represents the postback behavior of the specified button control.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="buttonControl" /> parameter contains <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///         <paramref name="buttonControl" /> causes validation and is attempting to post back to the same container it validates.</exception>
		// Token: 0x06003340 RID: 13120 RVA: 0x000A89A8 File Offset: 0x000A6BA8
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

		/// <summary>Creates the callback script for a button that performs a sorting operation.</summary>
		/// <param name="buttonControl">The button control for which to create the callback script.</param>
		/// <param name="argument">The arguments to pass to the callback script.</param>
		/// <returns>The callback script for a button that performs a sorting operation.</returns>
		// Token: 0x06003341 RID: 13121 RVA: 0x000A8A1D File Offset: 0x000A6C1D
		string ICallbackContainer.GetCallbackScript(IButtonControl buttonControl, string argument)
		{
			return this.GetCallbackScript(buttonControl, argument);
		}

		/// <summary>Creates the arguments for the callback handler in the <see cref="M:System.Web.UI.ClientScriptManager.GetCallbackEventReference(System.Web.UI.Control,System.String,System.String,System.String,System.Boolean)" /> method.</summary>
		/// <param name="eventArgument">The argument to pass to the event handler.</param>
		// Token: 0x06003342 RID: 13122 RVA: 0x000A8A27 File Offset: 0x000A6C27
		void ICallbackEventHandler.RaiseCallbackEvent(string eventArgument)
		{
			this.RaiseCallbackEvent(eventArgument);
		}

		/// <summary>Returns the result of a callback event that targets a control.</summary>
		/// <returns>The results of the callback.</returns>
		// Token: 0x06003343 RID: 13123 RVA: 0x000A8A30 File Offset: 0x000A6C30
		string ICallbackEventHandler.GetCallbackResult()
		{
			return this.GetCallbackResult();
		}

		/// <summary>For a description of this member, see <see cref="P:System.Web.UI.WebControls.IPersistedSelector.DataKey" />.</summary>
		/// <returns>The data-key value for the persisted selected record in a data-bound control.</returns>
		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x06003344 RID: 13124 RVA: 0x000A8A38 File Offset: 0x000A6C38
		// (set) Token: 0x06003345 RID: 13125 RVA: 0x000A8A40 File Offset: 0x000A6C40
		DataKey IPersistedSelector.DataKey
		{
			get
			{
				return this.SelectedPersistedDataKey;
			}
			set
			{
				this.SelectedPersistedDataKey = value;
			}
		}

		/// <summary>Gets the data values that are used to uniquely identify each instance of a data-bound control when ASP.NET generates the <see cref="P:System.Web.UI.Control.ClientID" /> value.</summary>
		/// <returns>The data values that are used to uniquely identify each instance of a data-bound control when ASP.NET generates the <see cref="P:System.Web.UI.Control.ClientID" /> value.</returns>
		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x06003346 RID: 13126 RVA: 0x000A8A49 File Offset: 0x000A6C49
		DataKeyArray IDataKeysControl.ClientIDRowSuffixDataKeys
		{
			get
			{
				return this.ClientIDRowSuffixDataKeys;
			}
		}

		/// <summary>Gets a collection of objects that represent the <see cref="P:System.Web.UI.WebControls.GridView.DataKeys" /> value in a data-bound control.</summary>
		/// <returns>An array that contains the data key of each row in a data-bound control.</returns>
		// Token: 0x17000ED2 RID: 3794
		// (get) Token: 0x06003347 RID: 13127 RVA: 0x000A8A51 File Offset: 0x000A6C51
		DataKeyArray IDataBoundListControl.DataKeys
		{
			get
			{
				return this.DataKeys;
			}
		}

		/// <summary>Gets the object that contains the data key value for the selected row in a data-bound control.</summary>
		/// <returns>The data-key value for the selected row. </returns>
		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x06003348 RID: 13128 RVA: 0x000A8A59 File Offset: 0x000A6C59
		DataKey IDataBoundListControl.SelectedDataKey
		{
			get
			{
				return this.SelectedDataKey;
			}
		}

		/// <summary>Gets or sets the index of the selected row in the data-bound control.</summary>
		/// <returns>The index of the selected row in the data-bound control.</returns>
		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x06003349 RID: 13129 RVA: 0x000A8A61 File Offset: 0x000A6C61
		// (set) Token: 0x0600334A RID: 13130 RVA: 0x000A8A69 File Offset: 0x000A6C69
		int IDataBoundListControl.SelectedIndex
		{
			get
			{
				return this.SelectedIndex;
			}
			set
			{
				this.SelectedIndex = value;
			}
		}

		/// <summary>Gets or sets the names of the data fields whose values are appended to the <see cref="P:System.Web.UI.Control.ClientID" /> property value to uniquely identify each instance of a data-bound control.</summary>
		/// <returns>The names of the data fields whose values are used to uniquely identify each instance of a data-bound control when ASP.NET generates the <see cref="P:System.Web.UI.Control.ClientID" /> value.</returns>
		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x0600334B RID: 13131 RVA: 0x000A8A72 File Offset: 0x000A6C72
		// (set) Token: 0x0600334C RID: 13132 RVA: 0x000A8A7A File Offset: 0x000A6C7A
		string[] IDataBoundListControl.ClientIDRowSuffix
		{
			get
			{
				return this.ClientIDRowSuffix;
			}
			set
			{
				this.ClientIDRowSuffix = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the selection of a row is based on index or on data-key values.</summary>
		/// <returns>
		///     <see langword="true" /> if the row selection is based on data-key values; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x0600334D RID: 13133 RVA: 0x000A8A83 File Offset: 0x000A6C83
		// (set) Token: 0x0600334E RID: 13134 RVA: 0x000A8A8B File Offset: 0x000A6C8B
		bool IDataBoundListControl.EnablePersistedSelection
		{
			get
			{
				return this.EnablePersistedSelection;
			}
			set
			{
				this.EnablePersistedSelection = value;
			}
		}

		/// <summary>Gets or sets the ID of the data source from which the data-bound control retrieves the list of data items.</summary>
		/// <returns>The ID of the data source from which the data-bound control retrieves data items.</returns>
		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x0600334F RID: 13135 RVA: 0x0009DF9F File Offset: 0x0009C19F
		// (set) Token: 0x06003350 RID: 13136 RVA: 0x0009DFA7 File Offset: 0x0009C1A7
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

		/// <summary>Gets or sets the data source object from which the data-bound control retrieves the list of data items.</summary>
		/// <returns>The data source object from which the data-bound control retrieves the list of data items</returns>
		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x06003351 RID: 13137 RVA: 0x0009DFB0 File Offset: 0x0009C1B0
		IDataSource IDataBoundControl.DataSourceObject
		{
			get
			{
				return base.DataSourceObject;
			}
		}

		/// <summary>Gets or sets the data source object from which the data-bound control retrieves the list of data items. </summary>
		/// <returns>The data source object that the data-bound control uses.</returns>
		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x06003352 RID: 13138 RVA: 0x0009DFB8 File Offset: 0x0009C1B8
		// (set) Token: 0x06003353 RID: 13139 RVA: 0x0009DFC0 File Offset: 0x0009C1C0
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

		/// <summary>Gets or sets the names of the primary key fields for the items displayed in a data-bound control.</summary>
		/// <returns>An array that contains the names of the primary-key fields for the items that are displayed in a <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x06003354 RID: 13140 RVA: 0x000A8A94 File Offset: 0x000A6C94
		// (set) Token: 0x06003355 RID: 13141 RVA: 0x000A8A9C File Offset: 0x000A6C9C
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

		/// <summary>Gets or sets the table that is exposed by the data source control to bind to the data-bound control. </summary>
		/// <returns>The table that is exposed by the data source control to bind to the data-bound control.</returns>
		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x06003356 RID: 13142 RVA: 0x0009DFDA File Offset: 0x0009C1DA
		// (set) Token: 0x06003357 RID: 13143 RVA: 0x0009DFE2 File Offset: 0x0009C1E2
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

		/// <summary>Gets or sets the control that automatically generates the columns for a data-bound control for use by ASP.NET Dynamic Data. </summary>
		/// <returns>The control that automatically generates the columns for a data-bound control.</returns>
		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x06003358 RID: 13144 RVA: 0x000A8AA5 File Offset: 0x000A6CA5
		// (set) Token: 0x06003359 RID: 13145 RVA: 0x000A8AAD File Offset: 0x000A6CAD
		IAutoFieldGenerator IFieldControl.FieldsGenerator
		{
			get
			{
				return this.ColumnsGenerator;
			}
			set
			{
				this.ColumnsGenerator = value;
			}
		}

		// Token: 0x04002117 RID: 8471
		private static readonly object EventPageIndexChanging = new object();

		// Token: 0x04002118 RID: 8472
		private static readonly object EventPageIndexChanged = new object();

		// Token: 0x04002119 RID: 8473
		private static readonly object EventRowCancelingEdit = new object();

		// Token: 0x0400211A RID: 8474
		private static readonly object EventRowCommand = new object();

		// Token: 0x0400211B RID: 8475
		private static readonly object EventRowCreated = new object();

		// Token: 0x0400211C RID: 8476
		private static readonly object EventRowDataBound = new object();

		// Token: 0x0400211D RID: 8477
		private static readonly object EventRowDeleted = new object();

		// Token: 0x0400211E RID: 8478
		private static readonly object EventRowDeleting = new object();

		// Token: 0x0400211F RID: 8479
		private static readonly object EventRowEditing = new object();

		// Token: 0x04002120 RID: 8480
		private static readonly object EventRowUpdated = new object();

		// Token: 0x04002121 RID: 8481
		private static readonly object EventRowUpdating = new object();

		// Token: 0x04002122 RID: 8482
		private static readonly object EventSelectedIndexChanging = new object();

		// Token: 0x04002123 RID: 8483
		private static readonly object EventSelectedIndexChanged = new object();

		// Token: 0x04002124 RID: 8484
		private static readonly object EventSorted = new object();

		// Token: 0x04002125 RID: 8485
		private static readonly object EventSorting = new object();

		// Token: 0x04002126 RID: 8486
		private IEnumerator _storedData;

		// Token: 0x04002127 RID: 8487
		private object _firstDataRow;

		// Token: 0x04002128 RID: 8488
		private bool _storedDataValid;

		// Token: 0x04002129 RID: 8489
		private int _pageCount = -1;

		// Token: 0x0400212A RID: 8490
		private DataControlFieldCollection _fieldCollection;

		// Token: 0x0400212B RID: 8491
		private TableItemStyle _headerStyle;

		// Token: 0x0400212C RID: 8492
		private TableItemStyle _footerStyle;

		// Token: 0x0400212D RID: 8493
		private TableItemStyle _rowStyle;

		// Token: 0x0400212E RID: 8494
		private TableItemStyle _alternatingRowStyle;

		// Token: 0x0400212F RID: 8495
		private TableItemStyle _selectedRowStyle;

		// Token: 0x04002130 RID: 8496
		private TableItemStyle _editRowStyle;

		// Token: 0x04002131 RID: 8497
		private TableItemStyle _emptyDataRowStyle;

		// Token: 0x04002132 RID: 8498
		private TableItemStyle _pagerStyle;

		// Token: 0x04002133 RID: 8499
		private TableItemStyle _sortedAscendingCellStyle;

		// Token: 0x04002134 RID: 8500
		private TableItemStyle _sortedDescendingCellStyle;

		// Token: 0x04002135 RID: 8501
		private TableItemStyle _sortedAscendingHeaderStyle;

		// Token: 0x04002136 RID: 8502
		private TableItemStyle _sortedDescendingHeaderStyle;

		// Token: 0x04002137 RID: 8503
		private PagerSettings _pagerSettings;

		// Token: 0x04002138 RID: 8504
		private ITemplate _pagerTemplate;

		// Token: 0x04002139 RID: 8505
		private ITemplate _emptyDataTemplate;

		// Token: 0x0400213A RID: 8506
		private GridViewRow _bottomPagerRow;

		// Token: 0x0400213B RID: 8507
		private GridViewRow _footerRow;

		// Token: 0x0400213C RID: 8508
		private GridViewRow _headerRow;

		// Token: 0x0400213D RID: 8509
		private GridViewRow _topPagerRow;

		// Token: 0x0400213E RID: 8510
		private ArrayList _rowsArray;

		// Token: 0x0400213F RID: 8511
		private GridViewRowCollection _rowsCollection;

		// Token: 0x04002140 RID: 8512
		private DataKeyArray _dataKeyArray;

		// Token: 0x04002141 RID: 8513
		private ArrayList _dataKeysArrayList;

		// Token: 0x04002142 RID: 8514
		private DataKeyArray _clientIDRowSuffixArray;

		// Token: 0x04002143 RID: 8515
		private ArrayList _clientIDRowSuffixArrayList;

		// Token: 0x04002144 RID: 8516
		private OrderedDictionary _boundFieldValues;

		// Token: 0x04002145 RID: 8517
		private string[] _dataKeyNames;

		// Token: 0x04002146 RID: 8518
		private string[] _clientIDRowSuffix;

		// Token: 0x04002147 RID: 8519
		private DataKey _persistedDataKey;

		// Token: 0x04002148 RID: 8520
		private int _editIndex = -1;

		// Token: 0x04002149 RID: 8521
		private int _selectedIndex = -1;

		// Token: 0x0400214A RID: 8522
		private int _pageIndex;

		// Token: 0x0400214B RID: 8523
		private string _sortExpression = string.Empty;

		// Token: 0x0400214C RID: 8524
		private SortDirection _sortDirection;

		// Token: 0x0400214D RID: 8525
		private string _sortExpressionSerialized;

		// Token: 0x0400214E RID: 8526
		private string _modelValidationGroup;

		// Token: 0x0400214F RID: 8527
		private IAutoFieldGenerator _columnsGenerator;

		// Token: 0x04002150 RID: 8528
		private GridViewColumnsGenerator _defaultColumnsGenerator = new GridViewColumnsGenerator();

		// Token: 0x04002151 RID: 8529
		private IOrderedDictionary _updateKeys;

		// Token: 0x04002152 RID: 8530
		private IOrderedDictionary _updateOldValues;

		// Token: 0x04002153 RID: 8531
		private IOrderedDictionary _updateNewValues;

		// Token: 0x04002154 RID: 8532
		private IOrderedDictionary _deleteKeys;

		// Token: 0x04002155 RID: 8533
		private IOrderedDictionary _deleteValues;

		// Token: 0x04002156 RID: 8534
		private int _deletedRowIndex;

		// Token: 0x04002157 RID: 8535
		private bool _renderClientScript;

		// Token: 0x04002158 RID: 8536
		private bool _renderClientScriptValid;

		// Token: 0x04002159 RID: 8537
		private IStateFormatter2 _stateFormatter;

		// Token: 0x0400215A RID: 8538
		private const string startupScriptFormat = "\r\nvar {0} = new GridView();\r\n{0}.stateField = document.getElementById('{1}');\r\n{0}.panelElement = document.getElementById('{0}__div');\r\n{0}.pageIndex = {3};\r\n{0}.sortExpression = \"{4}\";\r\n{0}.sortDirection = {5};\r\n{0}.setStateField();\r\n{0}.callback = function(arg) {{\r\n    {2};\r\n}};";
	}
}
