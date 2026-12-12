using System;
using System.Collections;
using System.ComponentModel;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Serves as the abstract base class for data listing controls, such as <see cref="T:System.Web.UI.WebControls.DataList" /> and <see cref="T:System.Web.UI.WebControls.DataGrid" />. This class provides the methods and properties common to all data listing controls.</summary>
	// Token: 0x0200037C RID: 892
	[DefaultEvent("SelectedIndexChanged")]
	[DefaultProperty("DataSource")]
	[Designer("System.Web.UI.Design.WebControls.BaseDataListDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public abstract class BaseDataList : WebControl
	{
		/// <summary>Gets or sets the text to render in an HTML caption element in the control. This property is provided to make the control more accessible to users of assistive technology devices.</summary>
		/// <returns>A string that represents the text to render in an HTML caption element in the control. The default value is an empty string ("").</returns>
		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x0600292C RID: 10540 RVA: 0x0008529C File Offset: 0x0008349C
		// (set) Token: 0x0600292D RID: 10541 RVA: 0x000852C9 File Offset: 0x000834C9
		[DefaultValue("")]
		[Localizable(true)]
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

		/// <summary>Gets or sets the horizontal or vertical position of the HTML caption element in a control. This property is provided to make the control more accessible to users of assistive technology devices.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.TableCaptionAlign" /> enumeration values. The default value is <see langword="NotSet" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified type is not one of the <see cref="T:System.Web.UI.WebControls.TableCaptionAlign" /> enumeration values. </exception>
		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x0600292E RID: 10542 RVA: 0x000852DC File Offset: 0x000834DC
		// (set) Token: 0x0600292F RID: 10543 RVA: 0x00085305 File Offset: 0x00083505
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
		/// <returns>The amount of space (in pixels) between the contents of a cell and the cell's border. The default value is -1, which indicates that this property is not set.</returns>
		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06002930 RID: 10544 RVA: 0x00085330 File Offset: 0x00083530
		// (set) Token: 0x06002931 RID: 10545 RVA: 0x0008534C File Offset: 0x0008354C
		[WebCategory("Layout")]
		[DefaultValue(-1)]
		[WebSysDescription("BaseDataList_CellPadding")]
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
		/// <returns>The amount of space (in pixels) between cells. The default value is 0.</returns>
		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06002932 RID: 10546 RVA: 0x0008535F File Offset: 0x0008355F
		// (set) Token: 0x06002933 RID: 10547 RVA: 0x0008537B File Offset: 0x0008357B
		[WebCategory("Layout")]
		[DefaultValue(0)]
		[WebSysDescription("BaseDataList_CellSpacing")]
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

		/// <summary>Gets a <see cref="T:System.Web.UI.ControlCollection" /> object that contains a collection of child controls in a data listing control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ControlCollection" /> that contains a collection of child controls in a data listing control.</returns>
		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x06002934 RID: 10548 RVA: 0x0008538E File Offset: 0x0008358E
		public override ControlCollection Controls
		{
			get
			{
				this.EnsureChildControls();
				return base.Controls;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.WebControls.DataKeyCollection" /> object that stores the key values of each record in a data listing control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DataKeyCollection" /> that stores the key values of each record in a data listing control.</returns>
		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06002935 RID: 10549 RVA: 0x0008539C File Offset: 0x0008359C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("BaseDataList_DataKeys")]
		public DataKeyCollection DataKeys
		{
			get
			{
				if (this.dataKeysCollection == null)
				{
					this.dataKeysCollection = new DataKeyCollection(this.DataKeysArray);
				}
				return this.dataKeysCollection;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.ArrayList" /> object that contains the key values of each record in a data listing control.</summary>
		/// <returns>An <see cref="T:System.Collections.ArrayList" /> that contains the key values of each record in a data listing control.</returns>
		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x06002936 RID: 10550 RVA: 0x000853C0 File Offset: 0x000835C0
		protected ArrayList DataKeysArray
		{
			get
			{
				object obj = this.ViewState["DataKeys"];
				if (obj == null)
				{
					obj = new ArrayList();
					this.ViewState["DataKeys"] = obj;
				}
				return (ArrayList)obj;
			}
		}

		/// <summary>Gets or sets the key field in the data source specified by the <see cref="P:System.Web.UI.WebControls.BaseDataList.DataSource" /> property.</summary>
		/// <returns>The name of the key field in the data source specified by <see cref="P:System.Web.UI.WebControls.BaseDataList.DataSource" />.</returns>
		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06002937 RID: 10551 RVA: 0x00085400 File Offset: 0x00083600
		// (set) Token: 0x06002938 RID: 10552 RVA: 0x0008542D File Offset: 0x0008362D
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Data")]
		[WebSysDescription("BaseDataList_DataKeyField")]
		public virtual string DataKeyField
		{
			get
			{
				object obj = this.ViewState["DataKeyField"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["DataKeyField"] = value;
			}
		}

		/// <summary>Gets or sets the specific data member in a multimember data source to bind to a data listing control.</summary>
		/// <returns>A data member from a multimember data source. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06002939 RID: 10553 RVA: 0x00085440 File Offset: 0x00083640
		// (set) Token: 0x0600293A RID: 10554 RVA: 0x0008546D File Offset: 0x0008366D
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Data")]
		[WebSysDescription("BaseDataList_DataMember")]
		public string DataMember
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
				this.ViewState["DataMember"] = value;
				this.OnDataPropertyChanged();
			}
		}

		/// <summary>Gets or sets the source containing a list of values used to populate the items within the control.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" /> or <see cref="T:System.ComponentModel.IListSource" /> that contains a collection of values used to supply data to this control. The default value is <see langword="null" />.</returns>
		/// <exception cref="T:System.Web.HttpException">The data source cannot be resolved because a value is specified for both the <see cref="P:System.Web.UI.WebControls.BaseDataList.DataSource" /> property and the <see cref="P:System.Web.UI.WebControls.BaseDataList.DataSourceID" /> property. </exception>
		/// <exception cref="T:System.ArgumentException">The data source is of an invalid type. The data source must be <see langword="null" /> or implement either the <see cref="T:System.Collections.IEnumerable" /> or the <see cref="T:System.ComponentModel.IListSource" /> interface.</exception>
		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x0600293B RID: 10555 RVA: 0x00085486 File Offset: 0x00083686
		// (set) Token: 0x0600293C RID: 10556 RVA: 0x00085490 File Offset: 0x00083690
		[Bindable(true)]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Themeable(false)]
		[WebCategory("Data")]
		[WebSysDescription("BaseDataBoundControl_DataSource")]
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

		/// <summary>Gets or sets the <see cref="P:System.Web.UI.Control.ID" /> property of the data source control that the data listing control should use to retrieve its data source.</summary>
		/// <returns>The programmatic identifier assigned to the data source control.</returns>
		/// <exception cref="T:System.Web.HttpException">The data source cannot be resolved because a value is specified for both the <see cref="P:System.Web.UI.WebControls.BaseDataList.DataSource" /> property and the <see cref="P:System.Web.UI.WebControls.BaseDataList.DataSourceID" /> property. </exception>
		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x0600293D RID: 10557 RVA: 0x000854DC File Offset: 0x000836DC
		// (set) Token: 0x0600293E RID: 10558 RVA: 0x00085509 File Offset: 0x00083709
		[DefaultValue("")]
		[IDReferenceProperty(typeof(DataSourceControl))]
		[Themeable(false)]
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

		/// <summary>Gets or sets a value that specifies whether the border between the cells of a data listing control is displayed.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.GridLines" /> values. The default value is <see langword="Both" />.</returns>
		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x0600293F RID: 10559 RVA: 0x00085522 File Offset: 0x00083722
		// (set) Token: 0x06002940 RID: 10560 RVA: 0x0008553E File Offset: 0x0008373E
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

		/// <summary>Gets or sets the horizontal alignment of a data listing control within its container.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.HorizontalAlign" /> values. The default value is <see langword="NotSet" />.</returns>
		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x06002941 RID: 10561 RVA: 0x00085551 File Offset: 0x00083751
		// (set) Token: 0x06002942 RID: 10562 RVA: 0x0008556D File Offset: 0x0008376D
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

		/// <summary>Gets a value indicating whether the control has been initialized.</summary>
		/// <returns>
		///     <see langword="true" /> if the control has been initialized; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x06002943 RID: 10563 RVA: 0x00085580 File Offset: 0x00083780
		protected bool Initialized
		{
			get
			{
				return this._inited;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="P:System.Web.UI.WebControls.BaseDataList.DataSourceID" /> property is set.</summary>
		/// <returns>
		///     <see langword="true" /> if <see cref="P:System.Web.UI.WebControls.BaseDataList.DataSourceID" /> is set to a value other than <see cref="F:System.String.Empty" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x06002944 RID: 10564 RVA: 0x00085588 File Offset: 0x00083788
		protected bool IsBoundUsingDataSourceID
		{
			get
			{
				return this.DataSourceID.Length > 0;
			}
		}

		/// <summary>Gets a value that indicates whether the control should set the <see langword="disabled" /> attribute of the rendered HTML element to "disabled" when the control's <see cref="P:System.Web.UI.WebControls.WebControl.IsEnabled" /> property is <see langword="false" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.UI.Control.RenderingCompatibility" /> property indicates an ASP.NET version lower than 4.0; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06002945 RID: 10565 RVA: 0x00085070 File Offset: 0x00083270
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		/// <summary>Gets or sets a value indicating whether the data listing control needs to bind to its specified data source.</summary>
		/// <returns>
		///     <see langword="true" /> if the control needs to bind to a data source; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x06002946 RID: 10566 RVA: 0x00085598 File Offset: 0x00083798
		// (set) Token: 0x06002947 RID: 10567 RVA: 0x000855A0 File Offset: 0x000837A0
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

		/// <summary>Gets a <see cref="T:System.Web.UI.DataSourceSelectArguments" /> object that the data-bound control uses when retrieving data from a data source control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> used by the data-bound control to retrieve data. The default is to return the value from <see cref="M:System.Web.UI.WebControls.BaseDataList.CreateDataSourceSelectArguments" />.</returns>
		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x06002948 RID: 10568 RVA: 0x000855A9 File Offset: 0x000837A9
		protected DataSourceSelectArguments SelectArguments
		{
			get
			{
				if (this._arguments == null)
				{
					this._arguments = this.CreateDataSourceSelectArguments();
				}
				return this._arguments;
			}
		}

		/// <summary>Gets or sets a value indicating whether the data listing control renders its header in an accessible format. This property is provided to make the control more accessible to users of assistive technology devices.</summary>
		/// <returns>
		///     <see langword="true" /> if the control renders its header in an accessible format; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x06002949 RID: 10569 RVA: 0x000855C8 File Offset: 0x000837C8
		// (set) Token: 0x0600294A RID: 10570 RVA: 0x000855F1 File Offset: 0x000837F1
		[DefaultValue(false)]
		[WebCategory("Accessibility")]
		[WebSysDescription("Table_UseAccessibleHeader")]
		public virtual bool UseAccessibleHeader
		{
			get
			{
				object obj = this.ViewState["UseAccessibleHeader"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["UseAccessibleHeader"] = value;
			}
		}

		/// <summary>Occurs when a different item is selected in a data listing control between posts to the server.</summary>
		// Token: 0x1400004C RID: 76
		// (add) Token: 0x0600294B RID: 10571 RVA: 0x00085609 File Offset: 0x00083809
		// (remove) Token: 0x0600294C RID: 10572 RVA: 0x0008561C File Offset: 0x0008381C
		[WebCategory("Action")]
		[WebSysDescription("BaseDataList_OnSelectedIndexChanged")]
		public event EventHandler SelectedIndexChanged
		{
			add
			{
				base.Events.AddHandler(BaseDataList.EventSelectedIndexChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(BaseDataList.EventSelectedIndexChanged, value);
			}
		}

		/// <summary>Notifies the server control that an element, either XML or HTML, was parsed, and adds the element to the server control's <see cref="T:System.Web.UI.ControlCollection" /> collection.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> that represents the parsed element.</param>
		// Token: 0x0600294D RID: 10573 RVA: 0x00006164 File Offset: 0x00004364
		protected override void AddParsedSubObject(object obj)
		{
		}

		// Token: 0x0600294E RID: 10574 RVA: 0x00085630 File Offset: 0x00083830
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

		/// <summary>Creates a child control using the view state.</summary>
		// Token: 0x0600294F RID: 10575 RVA: 0x0008579D File Offset: 0x0008399D
		protected internal override void CreateChildControls()
		{
			this.Controls.Clear();
			if (this.ViewState["_!ItemCount"] == null)
			{
				if (this.RequiresDataBinding)
				{
					this.EnsureDataBound();
					return;
				}
			}
			else
			{
				this.CreateControlHierarchy(false);
				base.ClearChildViewState();
			}
		}

		/// <summary>When overridden in a derived class, creates the control hierarchy for the data listing control with or without the specified data source.</summary>
		/// <param name="useDataSource">
		///       <see langword="true" /> to use the control's data source; otherwise, <see langword="false" />.</param>
		// Token: 0x06002950 RID: 10576
		protected abstract void CreateControlHierarchy(bool useDataSource);

		/// <summary>Binds the control and all its child controls to the specified data source.</summary>
		// Token: 0x06002951 RID: 10577 RVA: 0x000857D8 File Offset: 0x000839D8
		public override void DataBind()
		{
			if (this.IsBoundUsingDataSourceID && base.DesignMode && base.Site == null)
			{
				return;
			}
			this.RequiresDataBinding = false;
			this.OnDataBinding(EventArgs.Empty);
		}

		/// <summary>Creates a default <see cref="T:System.Web.UI.DataSourceSelectArguments" /> object used by the data-bound control if no arguments are specified.</summary>
		/// <returns>A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> initialized to <see cref="P:System.Web.UI.DataSourceSelectArguments.Empty" />.</returns>
		// Token: 0x06002952 RID: 10578 RVA: 0x00085805 File Offset: 0x00083A05
		protected virtual DataSourceSelectArguments CreateDataSourceSelectArguments()
		{
			return DataSourceSelectArguments.Empty;
		}

		/// <summary>Verifies that the data listing control requires data binding and that a valid data source control is specified before calling the <see cref="M:System.Web.UI.WebControls.BaseDataList.DataBind" /> method.</summary>
		// Token: 0x06002953 RID: 10579 RVA: 0x0008580C File Offset: 0x00083A0C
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

		/// <summary>Returns an <see cref="T:System.Collections.IEnumerable" />-implemented object that represents the data source.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" />-implemented object that represents the data source.</returns>
		// Token: 0x06002954 RID: 10580 RVA: 0x00085858 File Offset: 0x00083A58
		protected virtual IEnumerable GetData()
		{
			this.ConnectToDataSourceView();
			if (this._currentView != null)
			{
				return this._currentView.ExecuteSelect(this.SelectArguments);
			}
			return null;
		}

		/// <summary>Determines whether the specified data type can be bound to a list control that derives from the <see cref="T:System.Web.UI.WebControls.BaseDataList" /> class.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> that contains the data type to test. </param>
		/// <returns>
		///     <see langword="true" /> if the specified data type can be bound to a list control that derives from the <see cref="T:System.Web.UI.WebControls.BaseDataList" /> class; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002955 RID: 10581 RVA: 0x0008587C File Offset: 0x00083A7C
		public static bool IsBindableType(Type type)
		{
			return type.IsPrimitive || type == typeof(string) || type == typeof(DateTime) || type == typeof(decimal);
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.DataBinding" /> event of a <see cref="T:System.Web.UI.WebControls.BaseDataList" /> control.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06002956 RID: 10582 RVA: 0x000858BC File Offset: 0x00083ABC
		protected override void OnDataBinding(EventArgs e)
		{
			base.OnDataBinding(e);
			this.Controls.Clear();
			base.ClearChildViewState();
			this.dataKeysCollection = null;
			this.CreateControlHierarchy(true);
			base.ChildControlsCreated = true;
			this.TrackViewState();
		}

		/// <summary>Called when one of the base data source identification properties is changed, to rebind the data-bound control to its data.</summary>
		/// <exception cref="T:System.Web.HttpException">An attempt was made to change the property value during the data-binding phase of the control.</exception>
		// Token: 0x06002957 RID: 10583 RVA: 0x000858F1 File Offset: 0x00083AF1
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

		/// <summary>Raises the <see cref="E:System.Web.UI.DataSourceView.DataSourceViewChanged" /> event.</summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06002958 RID: 10584 RVA: 0x00085930 File Offset: 0x00083B30
		protected virtual void OnDataSourceViewChanged(object sender, EventArgs e)
		{
			this.RequiresDataBinding = true;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Init" /> event for the <see cref="T:System.Web.UI.WebControls.BaseDataList" /> control.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06002959 RID: 10585 RVA: 0x0008593C File Offset: 0x00083B3C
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

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Load" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x0600295A RID: 10586 RVA: 0x0008598C File Offset: 0x00083B8C
		protected internal override void OnLoad(EventArgs e)
		{
			this._inited = true;
			this.ConnectToDataSourceView();
			if (this.Page != null && !this._pagePreLoadFired && this.ViewState["_!ItemCount"] == null)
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

		// Token: 0x0600295B RID: 10587 RVA: 0x000859F8 File Offset: 0x00083BF8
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
				if (this.Page.IsPostBack && base.IsViewStateEnabled && this.ViewState["_!ItemCount"] == null)
				{
					this.RequiresDataBinding = true;
				}
			}
			this._pagePreLoadFired = true;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x0600295C RID: 10588 RVA: 0x00085A74 File Offset: 0x00083C74
		protected internal override void OnPreRender(EventArgs e)
		{
			this.EnsureDataBound();
			base.OnPreRender(e);
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.BaseDataList.SelectedIndexChanged" /> event of a <see cref="T:System.Web.UI.WebControls.BaseDataList" /> control. </summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x0600295D RID: 10589 RVA: 0x00085A84 File Offset: 0x00083C84
		protected virtual void OnSelectedIndexChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[BaseDataList.EventSelectedIndexChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Sets up the control hierarchy for the data-bound control.</summary>
		// Token: 0x0600295E RID: 10590
		protected internal abstract void PrepareControlHierarchy();

		/// <summary>Renders the control to the specified HTML writer.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the output stream to render on the client. </param>
		// Token: 0x0600295F RID: 10591 RVA: 0x00085AB2 File Offset: 0x00083CB2
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.PrepareControlHierarchy();
			this.RenderContents(writer);
		}

		// Token: 0x04001E49 RID: 7753
		private static readonly object EventSelectedIndexChanged = new object();

		// Token: 0x04001E4A RID: 7754
		internal const string ItemCountViewStateKey = "_!ItemCount";

		// Token: 0x04001E4B RID: 7755
		private object dataSource;

		// Token: 0x04001E4C RID: 7756
		private DataKeyCollection dataKeysCollection;

		// Token: 0x04001E4D RID: 7757
		private bool _requiresDataBinding;

		// Token: 0x04001E4E RID: 7758
		private bool _inited;

		// Token: 0x04001E4F RID: 7759
		private bool _throwOnDataPropertyChange;

		// Token: 0x04001E50 RID: 7760
		private DataSourceView _currentView;

		// Token: 0x04001E51 RID: 7761
		private bool _currentViewIsFromDataSourceID;

		// Token: 0x04001E52 RID: 7762
		private bool _currentViewValid;

		// Token: 0x04001E53 RID: 7763
		private DataSourceSelectArguments _arguments;

		// Token: 0x04001E54 RID: 7764
		private bool _pagePreLoadFired;
	}
}
