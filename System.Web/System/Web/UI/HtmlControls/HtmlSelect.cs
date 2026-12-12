using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Web.UI.WebControls;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Allows programmatic access to the HTML <see langword="&lt;select&gt;" /> element on the server.</summary>
	// Token: 0x02000359 RID: 857
	[DefaultEvent("ServerChange")]
	[ValidationProperty("Value")]
	[ControlBuilder(typeof(HtmlSelectBuilder))]
	[SupportsEventValidation]
	public class HtmlSelect : HtmlContainerControl, IPostBackDataHandler, IParserAccessor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> class.</summary>
		// Token: 0x0600275E RID: 10078 RVA: 0x0007FDA7 File Offset: 0x0007DFA7
		public HtmlSelect()
			: base("select")
		{
			this.cachedSelectedIndex = -1;
		}

		/// <summary>Gets or sets the set of data to bind to the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control from a <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSource" /> property with multiple sets of data.</summary>
		/// <returns>The set of data to bind to the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control from a <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSource" /> with multiple sets of data. The default value is an empty string (""), which indicates the property has not been set.</returns>
		/// <exception cref="T:System.Web.HttpException">The <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataMember" /> property is set during the data-binding phase of the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control. </exception>
		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x0600275F RID: 10079 RVA: 0x0007FDBC File Offset: 0x0007DFBC
		// (set) Token: 0x06002760 RID: 10080 RVA: 0x0007FDE9 File Offset: 0x0007DFE9
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebCategory("Data")]
		[WebSysDescription("HtmlSelect_DataMember")]
		public virtual string DataMember
		{
			get
			{
				object obj = this.ViewState["DataMember"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.Attributes["DataMember"] = HtmlControl.MapStringAttributeToString(value);
				this.OnDataPropertyChanged();
			}
		}

		/// <summary>Gets or sets the source of information to bind to the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" /> or <see cref="T:System.ComponentModel.IListSource" /> that contains a collection of values used to supply data to this control. The default value is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">The specified data source is not compatible with either <see cref="T:System.Collections.IEnumerable" /> or <see cref="T:System.ComponentModel.IListSource" />, and it is not <see langword="null" />. </exception>
		/// <exception cref="T:System.Web.HttpException">The data source cannot be resolved because a value is specified for both the <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSource" /> property and the <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSourceID" /> property. </exception>
		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x06002761 RID: 10081 RVA: 0x0007FE07 File Offset: 0x0007E007
		// (set) Token: 0x06002762 RID: 10082 RVA: 0x0007FE10 File Offset: 0x0007E010
		[WebCategory("Data")]
		[DefaultValue(null)]
		[WebSysDescription("BaseDataBoundControl_DataSource")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual object DataSource
		{
			get
			{
				return this.dataSource;
			}
			set
			{
				if (value == null || value is IListSource || value is IEnumerable)
				{
					this.dataSource = value;
					this.OnDataPropertyChanged();
					return;
				}
				throw new ArgumentException(SR.GetString("Invalid_DataSource_Type", new object[] { this.ID }));
			}
		}

		/// <summary>Gets or sets the <see cref="P:System.Web.UI.Control.ID" /> property of the data source control that the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control should use to retrieve its data source.</summary>
		/// <returns>The programmatic identifier assigned to the data source control. The default value is an empty string (""), which indicates that the property has not been set.</returns>
		/// <exception cref="T:System.Web.HttpException">The data source cannot be resolved because a value is specified for both the <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSource" /> property and the <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSourceID" /> property. </exception>
		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x06002763 RID: 10083 RVA: 0x0007FE5C File Offset: 0x0007E05C
		// (set) Token: 0x06002764 RID: 10084 RVA: 0x0007FE89 File Offset: 0x0007E089
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("BaseDataBoundControl_DataSourceID")]
		public virtual string DataSourceID
		{
			get
			{
				object obj = this.ViewState["DataSourceID"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["DataSourceID"] = value;
				this.OnDataPropertyChanged();
			}
		}

		/// <summary>Gets or sets the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.ListItem.Text" /> property of each item in the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</summary>
		/// <returns>The field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.ListItem.Text" /> property of each item in the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control. The default value is an empty string (""), which indicates that the property has not been set.</returns>
		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06002765 RID: 10085 RVA: 0x0007FEA4 File Offset: 0x0007E0A4
		// (set) Token: 0x06002766 RID: 10086 RVA: 0x0007FECC File Offset: 0x0007E0CC
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("HtmlSelect_DataTextField")]
		public virtual string DataTextField
		{
			get
			{
				string text = base.Attributes["DataTextField"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				base.Attributes["DataTextField"] = HtmlControl.MapStringAttributeToString(value);
				if (this._inited)
				{
					this.RequiresDataBinding = true;
				}
			}
		}

		/// <summary>Gets or sets the field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.ListItem.Value" /> property of each item in the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</summary>
		/// <returns>The field from the data source to bind to the <see cref="P:System.Web.UI.WebControls.ListItem.Value" /> property of each item in the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control. The default value is an empty string (""), which indicates that the property has not been set.</returns>
		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06002767 RID: 10087 RVA: 0x0007FEF4 File Offset: 0x0007E0F4
		// (set) Token: 0x06002768 RID: 10088 RVA: 0x0007FF1C File Offset: 0x0007E11C
		[WebCategory("Data")]
		[DefaultValue("")]
		[WebSysDescription("HtmlSelect_DataValueField")]
		public virtual string DataValueField
		{
			get
			{
				string text = base.Attributes["DataValueField"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				base.Attributes["DataValueField"] = HtmlControl.MapStringAttributeToString(value);
				if (this._inited)
				{
					this.RequiresDataBinding = true;
				}
			}
		}

		/// <summary>Gets or sets the content between the opening and closing tags of the control without automatically converting special characters to their equivalent HTML entities. This property is not supported for this control.</summary>
		/// <returns>The content between the opening and closing tags of the control.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt is made to read from or assign a value to this property. </exception>
		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06002769 RID: 10089 RVA: 0x0007FF43 File Offset: 0x0007E143
		// (set) Token: 0x0600276A RID: 10090 RVA: 0x0007FF43 File Offset: 0x0007E143
		public override string InnerHtml
		{
			get
			{
				throw new NotSupportedException(SR.GetString("InnerHtml_not_supported", new object[] { base.GetType().Name }));
			}
			set
			{
				throw new NotSupportedException(SR.GetString("InnerHtml_not_supported", new object[] { base.GetType().Name }));
			}
		}

		/// <summary>Gets or sets the content between the opening and closing tags of the control with automatic conversion of special characters to their equivalent HTML entities. This property is not supported for this control.</summary>
		/// <returns>The content between the opening and closing tags of the control.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt is made to read from or assign a value to this property. </exception>
		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x0600276B RID: 10091 RVA: 0x0007FF68 File Offset: 0x0007E168
		// (set) Token: 0x0600276C RID: 10092 RVA: 0x0007FF68 File Offset: 0x0007E168
		public override string InnerText
		{
			get
			{
				throw new NotSupportedException(SR.GetString("InnerText_not_supported", new object[] { base.GetType().Name }));
			}
			set
			{
				throw new NotSupportedException(SR.GetString("InnerText_not_supported", new object[] { base.GetType().Name }));
			}
		}

		/// <summary>Gets a value indicating whether a <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSourceID" /> property is defined for the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control. </summary>
		/// <returns>
		///     <see langword="true" /> if a data source control is defined; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x0600276D RID: 10093 RVA: 0x0007FF8D File Offset: 0x0007E18D
		protected bool IsBoundUsingDataSourceID
		{
			get
			{
				return this.DataSourceID.Length > 0;
			}
		}

		/// <summary>Gets a collection that contains the items listed in an <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.ListItemCollection" /> that contains the items listed in an <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</returns>
		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x0600276E RID: 10094 RVA: 0x0007FF9D File Offset: 0x0007E19D
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ListItemCollection Items
		{
			get
			{
				if (this.items == null)
				{
					this.items = new ListItemCollection();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this.items).TrackViewState();
					}
				}
				return this.items;
			}
		}

		/// <summary>Gets or sets a value indicating whether multiple items can be selected concurrently in the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> if multiple items can be concurrently selected in the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x0600276F RID: 10095 RVA: 0x0007FFCC File Offset: 0x0007E1CC
		// (set) Token: 0x06002770 RID: 10096 RVA: 0x0007FFFA File Offset: 0x0007E1FA
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool Multiple
		{
			get
			{
				string text = base.Attributes["multiple"];
				return text != null && text.Equals("multiple");
			}
			set
			{
				if (value)
				{
					base.Attributes["multiple"] = "multiple";
					return;
				}
				base.Attributes["multiple"] = null;
			}
		}

		/// <summary>Gets or sets the unique identifier name associated with the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</summary>
		/// <returns>The unique identifier name associated with the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</returns>
		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x06002771 RID: 10097 RVA: 0x0007F01B File Offset: 0x0007D21B
		// (set) Token: 0x06002772 RID: 10098 RVA: 0x00006164 File Offset: 0x00004364
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Name
		{
			get
			{
				return this.UniqueID;
			}
			set
			{
			}
		}

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x06002773 RID: 10099 RVA: 0x00080026 File Offset: 0x0007E226
		internal string RenderedNameAttribute
		{
			get
			{
				return this.Name;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control needs to bind to its specified data source.</summary>
		/// <returns>
		///     <see langword="true" /> if the control needs to bind to a data source; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06002774 RID: 10100 RVA: 0x0008002E File Offset: 0x0007E22E
		// (set) Token: 0x06002775 RID: 10101 RVA: 0x00080036 File Offset: 0x0007E236
		protected bool RequiresDataBinding
		{
			get
			{
				return this._requiresDataBinding;
			}
			set
			{
				this._requiresDataBinding = value;
			}
		}

		/// <summary>Gets or sets the ordinal index of the selected item in an <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</summary>
		/// <returns>The ordinal index of the selected item in an <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control. A value of <see langword="-1" /> indicates that no item is selected.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The property was set to a value greater than the number of items in the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control or less than <see langword="-1" />.</exception>
		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06002776 RID: 10102 RVA: 0x00080040 File Offset: 0x0007E240
		// (set) Token: 0x06002777 RID: 10103 RVA: 0x000800AC File Offset: 0x0007E2AC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[HtmlControlPersistable(false)]
		public virtual int SelectedIndex
		{
			get
			{
				for (int i = 0; i < this.Items.Count; i++)
				{
					if (this.Items[i].Selected)
					{
						return i;
					}
				}
				if (this.Size <= 1 && !this.Multiple)
				{
					if (this.Items.Count > 0)
					{
						this.Items[0].Selected = true;
					}
					return 0;
				}
				return -1;
			}
			set
			{
				if (this.Items.Count == 0)
				{
					this.cachedSelectedIndex = value;
					return;
				}
				if (value < -1 || value >= this.Items.Count)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ClearSelection();
				if (value >= 0)
				{
					this.Items[value].Selected = true;
				}
			}
		}

		/// <summary>Gets a collection that contains the zero-based indexes of all currently selected items in the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</summary>
		/// <returns>A collection that contains the zero-based indexes of all currently selected items in the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</returns>
		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06002778 RID: 10104 RVA: 0x00080108 File Offset: 0x0007E308
		protected virtual int[] SelectedIndices
		{
			get
			{
				int num = 0;
				int[] array = new int[3];
				for (int i = 0; i < this.Items.Count; i++)
				{
					if (this.Items[i].Selected)
					{
						if (num == array.Length)
						{
							int[] array2 = new int[num + num];
							array.CopyTo(array2, 0);
							array = array2;
						}
						array[num++] = i;
					}
				}
				int[] array3 = new int[num];
				Array.Copy(array, 0, array3, 0, num);
				return array3;
			}
		}

		/// <summary>Gets or sets the height (in rows) of the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</summary>
		/// <returns>The height (in rows) of the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</returns>
		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06002779 RID: 10105 RVA: 0x00080180 File Offset: 0x0007E380
		// (set) Token: 0x0600277A RID: 10106 RVA: 0x0007F212 File Offset: 0x0007D412
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Size
		{
			get
			{
				string text = base.Attributes["size"];
				if (text == null)
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.InvariantCulture);
			}
			set
			{
				base.Attributes["size"] = HtmlControl.MapIntegerAttributeToString(value);
			}
		}

		/// <summary>Gets the value of the selected item in the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control or sets the <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.SelectedIndex" /> property of the control to the index of the first item in the list with the specified value.</summary>
		/// <returns>The value of the selected item in the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control. If no item is selected in the control, <see cref="F:System.String.Empty" /> is returned.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.Value" /> property was set to an item greater than the number of items in the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control or less than <see langword="-1" />.</exception>
		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x0600277B RID: 10107 RVA: 0x000801B0 File Offset: 0x0007E3B0
		// (set) Token: 0x0600277C RID: 10108 RVA: 0x000801F0 File Offset: 0x0007E3F0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Value
		{
			get
			{
				int selectedIndex = this.SelectedIndex;
				if (selectedIndex >= 0 && selectedIndex < this.Items.Count)
				{
					return this.Items[selectedIndex].Value;
				}
				return string.Empty;
			}
			set
			{
				int num = this.Items.FindByValueInternal(value, true);
				if (num >= 0)
				{
					this.SelectedIndex = num;
				}
			}
		}

		/// <summary>Occurs when the selected items in the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control change between posts to the server.</summary>
		// Token: 0x14000048 RID: 72
		// (add) Token: 0x0600277D RID: 10109 RVA: 0x00080216 File Offset: 0x0007E416
		// (remove) Token: 0x0600277E RID: 10110 RVA: 0x00080229 File Offset: 0x0007E429
		[WebCategory("Action")]
		[WebSysDescription("HtmlSelect_OnServerChange")]
		public event EventHandler ServerChange
		{
			add
			{
				base.Events.AddHandler(HtmlSelect.EventServerChange, value);
			}
			remove
			{
				base.Events.RemoveHandler(HtmlSelect.EventServerChange, value);
			}
		}

		/// <summary>Adds a parsed child control to the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</summary>
		/// <param name="obj">The parsed child control to add. </param>
		/// <exception cref="T:System.Web.HttpException">The child control specified by the <paramref name="obj" /> parameter must be of the type <see cref="T:System.Web.UI.WebControls.ListItem" />.</exception>
		// Token: 0x0600277F RID: 10111 RVA: 0x0008023C File Offset: 0x0007E43C
		protected override void AddParsedSubObject(object obj)
		{
			if (obj is ListItem)
			{
				this.Items.Add((ListItem)obj);
				return;
			}
			throw new HttpException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
			{
				"HtmlSelect",
				obj.GetType().Name
			}));
		}

		/// <summary>Clears the list selection of the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control and sets the <see cref="P:System.Web.UI.WebControls.ListItem.Selected" /> property of all items to <see langword="false" />.</summary>
		// Token: 0x06002780 RID: 10112 RVA: 0x00080290 File Offset: 0x0007E490
		protected virtual void ClearSelection()
		{
			for (int i = 0; i < this.Items.Count; i++)
			{
				this.Items[i].Selected = false;
			}
		}

		// Token: 0x06002781 RID: 10113 RVA: 0x000802C8 File Offset: 0x0007E4C8
		private DataSourceView ConnectToDataSourceView()
		{
			if (this._currentViewValid && !base.DesignMode)
			{
				return this._currentView;
			}
			if (this._currentView != null && this._currentViewIsFromDataSourceID)
			{
				this._currentView.DataSourceViewChanged -= this.OnDataSourceViewChanged;
			}
			IDataSource dataSource = null;
			string dataSourceID = this.DataSourceID;
			if (dataSourceID.Length != 0)
			{
				Control control = DataBoundControlHelper.FindControl(this, dataSourceID);
				if (control == null)
				{
					throw new HttpException(SR.GetString("DataControl_DataSourceDoesntExist", new object[] { this.ID, dataSourceID }));
				}
				dataSource = control as IDataSource;
				if (dataSource == null)
				{
					throw new HttpException(SR.GetString("DataControl_DataSourceIDMustBeDataControl", new object[] { this.ID, dataSourceID }));
				}
			}
			if (dataSource == null)
			{
				dataSource = new ReadOnlyDataSource(this.DataSource, this.DataMember);
			}
			else if (this.DataSource != null)
			{
				throw new InvalidOperationException(SR.GetString("DataControl_MultipleDataSources", new object[] { this.ID }));
			}
			DataSourceView view = dataSource.GetView(this.DataMember);
			if (view == null)
			{
				throw new InvalidOperationException(SR.GetString("DataControl_ViewNotFound", new object[] { this.ID }));
			}
			this._currentViewIsFromDataSourceID = this.IsBoundUsingDataSourceID;
			this._currentView = view;
			if (this._currentView != null && this._currentViewIsFromDataSourceID)
			{
				this._currentView.DataSourceViewChanged += this.OnDataSourceViewChanged;
			}
			this._currentViewValid = true;
			return this._currentView;
		}

		/// <summary>Creates an <see cref="T:System.Web.UI.EmptyControlCollection" /> object for the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ControlCollection" /> to contain the current server control's child server controls. </returns>
		// Token: 0x06002782 RID: 10114 RVA: 0x0006080F File Offset: 0x0005EA0F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		/// <summary>Verifies that the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control requires data binding and that a valid data source control is specified before calling the <see cref="M:System.Web.UI.Control.DataBind" /> method.</summary>
		// Token: 0x06002783 RID: 10115 RVA: 0x00080438 File Offset: 0x0007E638
		protected void EnsureDataBound()
		{
			try
			{
				this._throwOnDataPropertyChange = true;
				if (this.RequiresDataBinding && this.DataSourceID.Length > 0)
				{
					this.DataBind();
				}
			}
			finally
			{
				this._throwOnDataPropertyChange = false;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.IEnumerable" /> object that represents the data source that is bound to the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" /> object. If no data source is specified, a default value of <see langword="null" /> is returned.</returns>
		/// <exception cref="T:System.Web.HttpException">The <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSourceID" /> property is not of type <see cref="T:System.Web.UI.IDataSource" />.- or - The <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSourceID" /> property is not of type <see cref="T:System.Web.UI.IHierarchicalDataSource" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">Both a <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSource" /> and a <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSourceID" /> property are defined for the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.- or -The requested data view cannot be found.</exception>
		// Token: 0x06002784 RID: 10116 RVA: 0x00080484 File Offset: 0x0007E684
		protected virtual IEnumerable GetData()
		{
			DataSourceView dataSourceView = this.ConnectToDataSourceView();
			if (dataSourceView != null)
			{
				return dataSourceView.ExecuteSelect(DataSourceSelectArguments.Empty);
			}
			return null;
		}

		/// <summary>Restores the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control's view state information from a previous page request that was saved by the <see cref="M:System.Web.UI.HtmlControls.HtmlSelect.SaveViewState" /> method.</summary>
		/// <param name="savedState">An <see cref="T:System.Object" /> that represents the control state to be restored.</param>
		// Token: 0x06002785 RID: 10117 RVA: 0x000804A8 File Offset: 0x0007E6A8
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				Triplet triplet = (Triplet)savedState;
				base.LoadViewState(triplet.First);
				((IStateManager)this.Items).LoadViewState(triplet.Second);
				object third = triplet.Third;
				if (third != null)
				{
					this.Select((int[])third);
				}
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.DataBinding" /> event of an <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data. </param>
		/// <exception cref="T:System.Web.HttpException">The <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSourceID" /> property is not of type <see cref="T:System.Web.UI.IDataSource" />.- or - The <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSourceID" /> property is not of type <see cref="T:System.Web.UI.IHierarchicalDataSource" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">Both a <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSource" /> and a <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSourceID" /> property are defined for the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.- or -The requested data view cannot be found.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.SelectedIndex" /> property was set to a value greater than the number of items in the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control or less than <see langword="-1" />.</exception>
		// Token: 0x06002786 RID: 10118 RVA: 0x000804F4 File Offset: 0x0007E6F4
		protected override void OnDataBinding(EventArgs e)
		{
			base.OnDataBinding(e);
			IEnumerable data = this.GetData();
			if (data != null)
			{
				bool flag = false;
				string dataTextField = this.DataTextField;
				string dataValueField = this.DataValueField;
				this.Items.Clear();
				ICollection collection = data as ICollection;
				if (collection != null)
				{
					this.Items.Capacity = collection.Count;
				}
				if (dataTextField.Length != 0 || dataValueField.Length != 0)
				{
					flag = true;
				}
				foreach (object obj in data)
				{
					ListItem listItem = new ListItem();
					if (flag)
					{
						if (dataTextField.Length > 0)
						{
							listItem.Text = DataBinder.GetPropertyValue(obj, dataTextField, null);
						}
						if (dataValueField.Length > 0)
						{
							listItem.Value = DataBinder.GetPropertyValue(obj, dataValueField, null);
						}
					}
					else
					{
						listItem.Text = (listItem.Value = obj.ToString());
					}
					this.Items.Add(listItem);
				}
			}
			if (this.cachedSelectedIndex != -1)
			{
				this.SelectedIndex = this.cachedSelectedIndex;
				this.cachedSelectedIndex = -1;
			}
			this.ViewState["_!DataBound"] = true;
			this.RequiresDataBinding = false;
		}

		/// <summary>Invoked when the <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSource" />, <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataMember" />, or <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSourceID" /> property is changed.</summary>
		/// <exception cref="T:System.Web.HttpException">An attempt was made to change the property value during the data-binding phase of the control.</exception>
		// Token: 0x06002787 RID: 10119 RVA: 0x00080644 File Offset: 0x0007E844
		protected virtual void OnDataPropertyChanged()
		{
			if (this._throwOnDataPropertyChange)
			{
				throw new HttpException(SR.GetString("DataBoundControl_InvalidDataPropertyChange", new object[] { this.ID }));
			}
			if (this._inited)
			{
				this.RequiresDataBinding = true;
			}
			this._currentViewValid = false;
		}

		/// <summary>Invoked when the <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSource" />, <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataMember" />, or <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSourceID" /> property is changed.</summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06002788 RID: 10120 RVA: 0x00080683 File Offset: 0x0007E883
		protected virtual void OnDataSourceViewChanged(object sender, EventArgs e)
		{
			this.RequiresDataBinding = true;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Init" /> event for the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06002789 RID: 10121 RVA: 0x0008068C File Offset: 0x0007E88C
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Page != null)
			{
				this.Page.PreLoad += this.OnPagePreLoad;
				if (!base.IsViewStateEnabled && this.Page.IsPostBack)
				{
					this.RequiresDataBinding = true;
				}
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Load" /> event for the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data. </param>
		/// <exception cref="T:System.Web.HttpException">The ID specified in the <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSourceID" /> property cannot be found.- or -The control specified in the <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSourceID" /> property is not of the type <see cref="T:System.Web.UI.IDataSource" />. </exception>
		/// <exception cref="T:System.InvalidOperationException">The data source cannot be resolved because a value is specified for both the <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSource" /> property and the <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataSourceID" /> property. - or -The requested <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.DataMember" /> property could not be found.</exception>
		// Token: 0x0600278A RID: 10122 RVA: 0x000806DC File Offset: 0x0007E8DC
		protected internal override void OnLoad(EventArgs e)
		{
			this._inited = true;
			this.ConnectToDataSourceView();
			if (this.Page != null && !this._pagePreLoadFired && this.ViewState["_!DataBound"] == null)
			{
				if (!this.Page.IsPostBack)
				{
					this.RequiresDataBinding = true;
				}
				else if (base.IsViewStateEnabled)
				{
					this.RequiresDataBinding = true;
				}
			}
			base.OnLoad(e);
		}

		// Token: 0x0600278B RID: 10123 RVA: 0x00080748 File Offset: 0x0007E948
		private void OnPagePreLoad(object sender, EventArgs e)
		{
			this._inited = true;
			if (this.Page != null)
			{
				this.Page.PreLoad -= this.OnPagePreLoad;
				if (!this.Page.IsPostBack)
				{
					this.RequiresDataBinding = true;
				}
				if (this.Page.IsPostBack && base.IsViewStateEnabled && this.ViewState["_!DataBound"] == null)
				{
					this.RequiresDataBinding = true;
				}
			}
			this._pagePreLoadFired = true;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event for the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x0600278C RID: 10124 RVA: 0x000807C4 File Offset: 0x0007E9C4
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null && !base.Disabled)
			{
				if (this.Size > 1)
				{
					this.Page.RegisterRequiresPostBack(this);
				}
				this.Page.RegisterEnabledControl(this);
			}
			this.EnsureDataBound();
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.HtmlControls.HtmlSelect.ServerChange" /> event of the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control. This allows you to provide a custom handler for the event.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x0600278D RID: 10125 RVA: 0x00080804 File Offset: 0x0007EA04
		protected virtual void OnServerChange(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HtmlSelect.EventServerChange];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control's attributes to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered content.</param>
		// Token: 0x0600278E RID: 10126 RVA: 0x00080834 File Offset: 0x0007EA34
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.ClientScript.RegisterForEventValidation(this.RenderedNameAttribute);
			}
			writer.WriteAttribute("name", this.RenderedNameAttribute);
			base.Attributes.Remove("name");
			base.Attributes.Remove("DataValueField");
			base.Attributes.Remove("DataTextField");
			base.Attributes.Remove("DataMember");
			base.Attributes.Remove("DataSourceID");
			base.RenderAttributes(writer);
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control's child controls to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered content.</param>
		/// <exception cref="T:System.Web.HttpException">Multiple items were selected but the <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.Multiple" /> property is set to <see langword="false" />.</exception>
		// Token: 0x0600278F RID: 10127 RVA: 0x000808C8 File Offset: 0x0007EAC8
		protected internal override void RenderChildren(HtmlTextWriter writer)
		{
			bool flag = false;
			bool flag2 = !this.Multiple;
			writer.WriteLine();
			int num = writer.Indent;
			writer.Indent = num + 1;
			ListItemCollection listItemCollection = this.Items;
			int count = listItemCollection.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					ListItem listItem = listItemCollection[i];
					writer.WriteBeginTag("option");
					if (listItem.Selected)
					{
						if (flag2)
						{
							if (flag)
							{
								throw new HttpException(SR.GetString("HtmlSelect_Cant_Multiselect_In_Single_Mode"));
							}
							flag = true;
						}
						writer.WriteAttribute("selected", "selected");
					}
					writer.WriteAttribute("value", listItem.Value, true);
					listItem.Attributes.Remove("text");
					listItem.Attributes.Remove("value");
					listItem.Attributes.Remove("selected");
					listItem.Attributes.Render(writer);
					writer.Write('>');
					HttpUtility.HtmlEncode(listItem.Text, writer);
					writer.WriteEndTag("option");
					writer.WriteLine();
				}
			}
			num = writer.Indent;
			writer.Indent = num - 1;
		}

		/// <summary>Saves any <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control view state changes that have occurred since the page was posted back to the server.</summary>
		/// <returns>The <see cref="T:System.Object" /> that contains the changes to the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> view state. If no view state is associated with the object, this method returns a null reference (<see langword="Nothing" /> in Visual Basic).</returns>
		// Token: 0x06002790 RID: 10128 RVA: 0x000809F8 File Offset: 0x0007EBF8
		protected override object SaveViewState()
		{
			object obj = base.SaveViewState();
			object obj2 = ((IStateManager)this.Items).SaveViewState();
			object obj3 = null;
			if (base.Events[HtmlSelect.EventServerChange] != null || base.Disabled || !this.Visible)
			{
				obj3 = this.SelectedIndices;
			}
			if (obj3 != null || obj2 != null || obj != null)
			{
				return new Triplet(obj, obj2, obj3);
			}
			return null;
		}

		/// <summary>Selects multiple items of the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control's <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.Items" /> collection.</summary>
		/// <param name="selectedIndices">An <see cref="T:System.Array" /> of type <see cref="T:System.Int32" /> that contains the items to select.</param>
		// Token: 0x06002791 RID: 10129 RVA: 0x00080A58 File Offset: 0x0007EC58
		protected virtual void Select(int[] selectedIndices)
		{
			this.ClearSelection();
			foreach (int num in selectedIndices)
			{
				if (num >= 0 && num < this.Items.Count)
				{
					this.Items[num].Selected = true;
				}
			}
		}

		/// <summary>Tracks view state changes to the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control so the changes can be stored in the control's <see cref="T:System.Web.UI.StateBag" /> object. This object is accessible through the <see cref="P:System.Web.UI.Control.ViewState" /> property.</summary>
		// Token: 0x06002792 RID: 10130 RVA: 0x00080AA1 File Offset: 0x0007ECA1
		protected override void TrackViewState()
		{
			base.TrackViewState();
			((IStateManager)this.Items).TrackViewState();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IPostBackDataHandler.LoadPostData(System.String,System.Collections.Specialized.NameValueCollection)" />. </summary>
		/// <param name="postDataKey">The key identifier for the control.</param>
		/// <param name="postCollection">The collection of all incoming name values.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control's state has changed as a result of a postback; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.SelectedIndex" /> property was set to a value greater than the number of items in the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control or less than <see langword="-1" />.</exception>
		// Token: 0x06002793 RID: 10131 RVA: 0x00080AB4 File Offset: 0x0007ECB4
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		/// <summary>Processes the postback data for the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control.</summary>
		/// <param name="postDataKey">The key identifier for the control.</param>
		/// <param name="postCollection">The collection of all incoming name values.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control's state has changed as a result of a postback; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Web.UI.HtmlControls.HtmlSelect.SelectedIndex" /> property was set to a value greater than the number of items in the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control or less than <see langword="-1" />.</exception>
		// Token: 0x06002794 RID: 10132 RVA: 0x00080AC0 File Offset: 0x0007ECC0
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string[] values = postCollection.GetValues(postDataKey);
			bool flag = false;
			if (values != null)
			{
				if (!this.Multiple)
				{
					int num = this.Items.FindByValueInternal(values[0], false);
					if (this.SelectedIndex != num)
					{
						this.SelectedIndex = num;
						flag = true;
					}
				}
				else
				{
					int num2 = values.Length;
					int[] selectedIndices = this.SelectedIndices;
					int[] array = new int[num2];
					for (int i = 0; i < num2; i++)
					{
						array[i] = this.Items.FindByValueInternal(values[i], false);
					}
					if (selectedIndices.Length == num2)
					{
						for (int j = 0; j < num2; j++)
						{
							if (array[j] != selectedIndices[j])
							{
								flag = true;
								break;
							}
						}
					}
					else
					{
						flag = true;
					}
					if (flag)
					{
						this.Select(array);
					}
				}
			}
			else if (this.SelectedIndex != -1)
			{
				this.SelectedIndex = -1;
				flag = true;
			}
			if (flag)
			{
				base.ValidateEvent(postDataKey);
			}
			return flag;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IPostBackDataHandler.RaisePostDataChangedEvent" />. </summary>
		// Token: 0x06002795 RID: 10133 RVA: 0x00080B9D File Offset: 0x0007ED9D
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		/// <summary>Calls the <see cref="M:System.Web.UI.HtmlControls.HtmlSelect.OnServerChange(System.EventArgs)" /> method to signal the <see cref="T:System.Web.UI.HtmlControls.HtmlSelect" /> control that the state of the control has changed.</summary>
		// Token: 0x06002796 RID: 10134 RVA: 0x00080BA5 File Offset: 0x0007EDA5
		protected virtual void RaisePostDataChangedEvent()
		{
			this.OnServerChange(EventArgs.Empty);
		}

		// Token: 0x04001DCC RID: 7628
		private static readonly object EventServerChange = new object();

		// Token: 0x04001DCD RID: 7629
		internal const string DataBoundViewStateKey = "_!DataBound";

		// Token: 0x04001DCE RID: 7630
		private object dataSource;

		// Token: 0x04001DCF RID: 7631
		private ListItemCollection items;

		// Token: 0x04001DD0 RID: 7632
		private int cachedSelectedIndex;

		// Token: 0x04001DD1 RID: 7633
		private bool _requiresDataBinding;

		// Token: 0x04001DD2 RID: 7634
		private bool _inited;

		// Token: 0x04001DD3 RID: 7635
		private bool _throwOnDataPropertyChange;

		// Token: 0x04001DD4 RID: 7636
		private DataSourceView _currentView;

		// Token: 0x04001DD5 RID: 7637
		private bool _currentViewIsFromDataSourceID;

		// Token: 0x04001DD6 RID: 7638
		private bool _currentViewValid;

		// Token: 0x04001DD7 RID: 7639
		private bool _pagePreLoadFired;
	}
}
