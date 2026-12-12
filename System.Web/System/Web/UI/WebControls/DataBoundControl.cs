using System;
using System.Collections;
using System.ComponentModel;
using System.Web.UI.WebControls.Adapters;

namespace System.Web.UI.WebControls
{
	/// <summary>Serves as the base class for all ASP.NET version 2.0 data-bound controls that display their data in list or tabular form.</summary>
	// Token: 0x020003AC RID: 940
	[Designer("System.Web.UI.Design.WebControls.DataBoundControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public abstract class DataBoundControl : BaseDataBoundControl
	{
		/// <summary>Gets or sets the name of the list of data that the data-bound control binds to, in cases where the data source contains more than one distinct list of data items.</summary>
		/// <returns>The name of the specific list of data that the data-bound control binds to, if more than one list is supplied by a data source control. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x06002D60 RID: 11616 RVA: 0x0009451C File Offset: 0x0009271C
		// (set) Token: 0x06002D61 RID: 11617 RVA: 0x00094549 File Offset: 0x00092749
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Data")]
		[WebSysDescription("DataBoundControl_DataMember")]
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
				this.ViewState["DataMember"] = value;
				this.OnDataPropertyChanged();
			}
		}

		/// <summary>Gets a value that indicates whether model binding is in use.</summary>
		/// <returns>
		///     <see langword="true" /> if model binding is in use; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x06002D62 RID: 11618 RVA: 0x00094562 File Offset: 0x00092762
		protected override bool IsUsingModelBinders
		{
			get
			{
				return !string.IsNullOrEmpty(this.SelectMethod);
			}
		}

		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x06002D63 RID: 11619 RVA: 0x00094572 File Offset: 0x00092772
		// (set) Token: 0x06002D64 RID: 11620 RVA: 0x0009458E File Offset: 0x0009278E
		private ModelDataSource ModelDataSource
		{
			get
			{
				if (this._modelDataSource == null)
				{
					this._modelDataSource = new ModelDataSource(this);
				}
				return this._modelDataSource;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._modelDataSource = value;
			}
		}

		/// <summary>Occurs when the <see cref="T:System.Web.UI.WebControls.ModelDataSource" /> object is being created.</summary>
		// Token: 0x14000068 RID: 104
		// (add) Token: 0x06002D65 RID: 11621 RVA: 0x000945A5 File Offset: 0x000927A5
		// (remove) Token: 0x06002D66 RID: 11622 RVA: 0x000945B8 File Offset: 0x000927B8
		[WebCategory("Data")]
		[WebSysDescription("DataBoundControl_OnCreatingModelDataSource")]
		public event CreatingModelDataSourceEventHandler CreatingModelDataSource
		{
			add
			{
				base.Events.AddHandler(DataBoundControl.EventCreatingModelDataSource, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataBoundControl.EventCreatingModelDataSource, value);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.DataBoundControl.CreatingModelDataSource" /> event.</summary>
		/// <param name="e">An object that provides access to the <see cref="T:System.Web.UI.WebControls.ModelDataSource" /> object that is being created.</param>
		// Token: 0x06002D67 RID: 11623 RVA: 0x000945CC File Offset: 0x000927CC
		protected virtual void OnCreatingModelDataSource(CreatingModelDataSourceEventArgs e)
		{
			CreatingModelDataSourceEventHandler creatingModelDataSourceEventHandler = base.Events[DataBoundControl.EventCreatingModelDataSource] as CreatingModelDataSourceEventHandler;
			if (creatingModelDataSourceEventHandler != null)
			{
				creatingModelDataSourceEventHandler(this, e);
			}
		}

		/// <summary>Gets or sets the name of the data item type for strongly typed data binding.</summary>
		/// <returns>The name of the model type.</returns>
		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x06002D68 RID: 11624 RVA: 0x000945FA File Offset: 0x000927FA
		// (set) Token: 0x06002D69 RID: 11625 RVA: 0x0009460B File Offset: 0x0009280B
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Data")]
		[WebSysDescription("DataBoundControl_ItemType")]
		public virtual string ItemType
		{
			get
			{
				return this._itemType ?? string.Empty;
			}
			set
			{
				if (!string.Equals(this._itemType, value, StringComparison.OrdinalIgnoreCase))
				{
					this._itemType = value;
					this.OnDataPropertyChanged();
				}
			}
		}

		/// <summary>The name of the method to call in order to read data.</summary>
		/// <returns>The name of the method.</returns>
		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x06002D6A RID: 11626 RVA: 0x00094629 File Offset: 0x00092829
		// (set) Token: 0x06002D6B RID: 11627 RVA: 0x0009463A File Offset: 0x0009283A
		[DefaultValue("")]
		[Themeable(false)]
		[WebCategory("Data")]
		[WebSysDescription("DataBoundControl_SelectMethod")]
		public virtual string SelectMethod
		{
			get
			{
				return this._selectMethod ?? string.Empty;
			}
			set
			{
				if (!string.Equals(this._selectMethod, value, StringComparison.OrdinalIgnoreCase))
				{
					this._selectMethod = value;
					this.OnDataPropertyChanged();
				}
			}
		}

		/// <summary>Occurs when data methods are being called.</summary>
		// Token: 0x14000069 RID: 105
		// (add) Token: 0x06002D6C RID: 11628 RVA: 0x00094658 File Offset: 0x00092858
		// (remove) Token: 0x06002D6D RID: 11629 RVA: 0x0009466B File Offset: 0x0009286B
		[WebCategory("Data")]
		[WebSysDescription("DataBoundControl_CallingDataMethods")]
		public event CallingDataMethodsEventHandler CallingDataMethods
		{
			add
			{
				base.Events.AddHandler(DataBoundControl.EventCallingDataMethods, value);
			}
			remove
			{
				base.Events.RemoveHandler(DataBoundControl.EventCallingDataMethods, value);
				if (this._modelDataSource != null)
				{
					this._modelDataSource.CallingDataMethods -= value;
				}
			}
		}

		/// <summary>Gets or sets the ID of the control from which the data-bound control retrieves its list of data items.</summary>
		/// <returns>The ID of a control that represents the data source from which the data-bound control retrieves its data.</returns>
		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x06002D6E RID: 11630 RVA: 0x00094692 File Offset: 0x00092892
		// (set) Token: 0x06002D6F RID: 11631 RVA: 0x0009469A File Offset: 0x0009289A
		[IDReferenceProperty(typeof(DataSourceControl))]
		public override string DataSourceID
		{
			get
			{
				return base.DataSourceID;
			}
			set
			{
				base.DataSourceID = value;
			}
		}

		/// <summary>Gets an object that implements the <see cref="T:System.Web.UI.IDataSource" /> interface, which provides access to the object's data content.</summary>
		/// <returns>An object with access to its data content.</returns>
		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x06002D70 RID: 11632 RVA: 0x000946A3 File Offset: 0x000928A3
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IDataSource DataSourceObject
		{
			get
			{
				return this.GetDataSource();
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.DataSourceSelectArguments" /> object that the data-bound control uses when retrieving data from a data source control. </summary>
		/// <returns>A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> value used by the data-bound control to retrieve data. The default is <see cref="P:System.Web.UI.DataSourceSelectArguments.Empty" />. </returns>
		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x06002D71 RID: 11633 RVA: 0x000946AB File Offset: 0x000928AB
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

		// Token: 0x06002D72 RID: 11634 RVA: 0x000946C8 File Offset: 0x000928C8
		internal void EnsureSingleDataSource()
		{
			if (!base.DesignMode)
			{
				if (this.IsUsingModelBinders)
				{
					if (this.DataSourceID.Length != 0 || this.DataSource != null)
					{
						throw new InvalidOperationException(SR.GetString("DataControl_ItemType_MultipleDataSources", new object[] { this.ID }));
					}
				}
				else if (this.DataSourceID.Length != 0 && this.DataSource != null)
				{
					throw new InvalidOperationException(SR.GetString("DataControl_MultipleDataSources", new object[] { this.ID }));
				}
			}
		}

		// Token: 0x06002D73 RID: 11635 RVA: 0x00094750 File Offset: 0x00092950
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
			this.EnsureSingleDataSource();
			this._currentDataSource = this.GetDataSource();
			string dataMember = this.DataMember;
			if (this._currentDataSource == null)
			{
				this._currentDataSource = new ReadOnlyDataSource(this.DataSource, dataMember);
			}
			this._currentDataSourceValid = true;
			DataSourceView view = this._currentDataSource.GetView(dataMember);
			if (view == null)
			{
				throw new InvalidOperationException(SR.GetString("DataControl_ViewNotFound", new object[] { this.ID }));
			}
			this._currentViewIsFromDataSourceID = base.IsDataBindingAutomatic;
			this._currentView = view;
			if (this._currentView != null && this._currentViewIsFromDataSourceID)
			{
				this._currentView.DataSourceViewChanged += this.OnDataSourceViewChanged;
			}
			this._currentViewValid = true;
			return this._currentView;
		}

		/// <summary>Creates a default <see cref="T:System.Web.UI.DataSourceSelectArguments" /> object used by the data-bound control if no arguments are specified.</summary>
		/// <returns>A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> initialized to <see cref="P:System.Web.UI.DataSourceSelectArguments.Empty" />. </returns>
		// Token: 0x06002D74 RID: 11636 RVA: 0x00085805 File Offset: 0x00083A05
		protected virtual DataSourceSelectArguments CreateDataSourceSelectArguments()
		{
			return DataSourceSelectArguments.Empty;
		}

		/// <summary>Retrieves a <see cref="T:System.Web.UI.DataSourceView" /> object that the data-bound control uses to perform data operations.</summary>
		/// <returns>The <see cref="T:System.Web.UI.DataSourceView" /> that the data-bound control uses to perform data operations. If the <see cref="P:System.Web.UI.WebControls.DataBoundControl.DataMember" /> property is set, a specific, named <see cref="T:System.Web.UI.DataSourceView" /> is returned; otherwise, the default <see cref="T:System.Web.UI.DataSourceView" /> is returned.</returns>
		/// <exception cref="T:System.InvalidOperationException">Both the <see cref="P:System.Web.UI.WebControls.BaseDataBoundControl.DataSource" /> and <see cref="P:System.Web.UI.WebControls.BaseDataBoundControl.DataSourceID" /> properties are set.- or -The <see cref="P:System.Web.UI.WebControls.DataBoundControl.DataMember" /> property is set but a <see cref="T:System.Web.UI.DataSourceView" /> object by that name does not exist.</exception>
		// Token: 0x06002D75 RID: 11637 RVA: 0x00094850 File Offset: 0x00092A50
		protected virtual DataSourceView GetData()
		{
			return this.ConnectToDataSourceView();
		}

		/// <summary>Retrieves the <see cref="T:System.Web.UI.IDataSource" /> interface that the data-bound control is associated with, if any.</summary>
		/// <returns>An <see cref="T:System.Web.UI.IDataSource" /> that represents the data source identified by <see cref="P:System.Web.UI.WebControls.DataBoundControl.DataSourceID" />. </returns>
		/// <exception cref="T:System.Web.HttpException">The control identified by the <see cref="P:System.Web.UI.WebControls.DataBoundControl.DataSourceID" /> property does not exist in the current container.- or -The control identified by the <see cref="P:System.Web.UI.WebControls.DataBoundControl.DataSourceID" /> property does not implement the <see cref="T:System.Web.UI.IDataSource" /> interface.</exception>
		// Token: 0x06002D76 RID: 11638 RVA: 0x00094868 File Offset: 0x00092A68
		protected virtual IDataSource GetDataSource()
		{
			if (!base.DesignMode && this.IsUsingModelBinders)
			{
				CreatingModelDataSourceEventArgs e = new CreatingModelDataSourceEventArgs();
				this.OnCreatingModelDataSource(e);
				if (e.ModelDataSource != null)
				{
					this.ModelDataSource = e.ModelDataSource;
				}
				this.UpdateModelDataSourceProperties(this.ModelDataSource);
				CallingDataMethodsEventHandler callingDataMethodsEventHandler = base.Events[DataBoundControl.EventCallingDataMethods] as CallingDataMethodsEventHandler;
				if (callingDataMethodsEventHandler != null)
				{
					this.ModelDataSource.CallingDataMethods += callingDataMethodsEventHandler;
				}
				return this.ModelDataSource;
			}
			if (!base.DesignMode && this._currentDataSourceValid && this._currentDataSource != null)
			{
				return this._currentDataSource;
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
			return dataSource;
		}

		/// <summary>Sets the state of the control in view state as successfully bound to data.</summary>
		// Token: 0x06002D77 RID: 11639 RVA: 0x0009496D File Offset: 0x00092B6D
		protected void MarkAsDataBound()
		{
			this.ViewState["_!DataBound"] = true;
		}

		/// <summary>Rebinds the data-bound control to its data after one of the base data source identification properties changes.</summary>
		// Token: 0x06002D78 RID: 11640 RVA: 0x00094985 File Offset: 0x00092B85
		protected override void OnDataPropertyChanged()
		{
			this._currentViewValid = false;
			this._currentDataSourceValid = false;
			base.OnDataPropertyChanged();
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.DataSourceView.DataSourceViewChanged" /> event.</summary>
		/// <param name="sender">The source of the event, the <see cref="T:System.Web.UI.DataSourceView" />.</param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains event data.</param>
		// Token: 0x06002D79 RID: 11641 RVA: 0x0009499B File Offset: 0x00092B9B
		protected virtual void OnDataSourceViewChanged(object sender, EventArgs e)
		{
			if (!this._ignoreDataSourceViewChanged)
			{
				base.RequiresDataBinding = true;
			}
		}

		// Token: 0x06002D7A RID: 11642 RVA: 0x000949AC File Offset: 0x00092BAC
		private void OnDataSourceViewSelectCallback(IEnumerable data)
		{
			this._ignoreDataSourceViewChanged = false;
			if (base.IsDataBindingAutomatic)
			{
				this.OnDataBinding(EventArgs.Empty);
			}
			if (base.AdapterInternal != null)
			{
				DataBoundControlAdapter dataBoundControlAdapter = base.AdapterInternal as DataBoundControlAdapter;
				if (dataBoundControlAdapter != null)
				{
					dataBoundControlAdapter.PerformDataBinding(data);
				}
				else
				{
					this.PerformDataBinding(data);
				}
			}
			else
			{
				this.PerformDataBinding(data);
			}
			this.OnDataBound(EventArgs.Empty);
		}

		/// <summary>Handles the <see cref="E:System.Web.UI.Control.Load" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains event data.</param>
		// Token: 0x06002D7B RID: 11643 RVA: 0x00094A10 File Offset: 0x00092C10
		protected internal override void OnLoad(EventArgs e)
		{
			base.ConfirmInitState();
			this.ConnectToDataSourceView();
			if (this.Page != null && !this._pagePreLoadFired && this.ViewState["_!DataBound"] == null)
			{
				if (!this.Page.IsPostBack)
				{
					base.RequiresDataBinding = true;
				}
				else if (base.IsViewStateEnabled)
				{
					base.RequiresDataBinding = true;
				}
			}
			base.OnLoad(e);
		}

		/// <summary>Sets the initialized state of the data-bound control before the control is loaded.</summary>
		/// <param name="sender">The <see cref="T:System.Web.UI.Page" /> that raised the event.</param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06002D7C RID: 11644 RVA: 0x00094A78 File Offset: 0x00092C78
		protected override void OnPagePreLoad(object sender, EventArgs e)
		{
			base.OnPagePreLoad(sender, e);
			if (this.Page != null)
			{
				if (!this.Page.IsPostBack)
				{
					base.RequiresDataBinding = true;
				}
				else if (base.IsViewStateEnabled && this.ViewState["_!DataBound"] == null)
				{
					base.RequiresDataBinding = true;
				}
			}
			this._pagePreLoadFired = true;
		}

		/// <summary>When overridden in a derived class, binds data from the data source to the control. </summary>
		/// <param name="data">The <see cref="T:System.Collections.IEnumerable" /> list of data returned from a <see cref="M:System.Web.UI.WebControls.DataBoundControl.PerformSelect" /> method call.</param>
		// Token: 0x06002D7D RID: 11645 RVA: 0x00006164 File Offset: 0x00004364
		protected internal virtual void PerformDataBinding(IEnumerable data)
		{
		}

		/// <summary>Retrieves data from the associated data source.</summary>
		// Token: 0x06002D7E RID: 11646 RVA: 0x00094AD4 File Offset: 0x00092CD4
		protected override void PerformSelect()
		{
			if (!base.IsDataBindingAutomatic)
			{
				this.OnDataBinding(EventArgs.Empty);
			}
			DataSourceView data = this.GetData();
			this._arguments = this.CreateDataSourceSelectArguments();
			this._ignoreDataSourceViewChanged = true;
			base.RequiresDataBinding = false;
			this.MarkAsDataBound();
			data.Select(this._arguments, new DataSourceViewSelectCallback(this.OnDataSourceViewSelectCallback));
		}

		/// <summary>Verifies that the object a data-bound control binds to is one it can work with.</summary>
		/// <param name="dataSource">An object set to the <see cref="P:System.Web.UI.WebControls.BaseDataBoundControl.DataSource" /> property.</param>
		/// <exception cref="T:System.InvalidOperationException">The object passed by the <paramref name="dataSource" /> parameter is not <see langword="null" /> or a recognized type.</exception>
		// Token: 0x06002D7F RID: 11647 RVA: 0x00094B33 File Offset: 0x00092D33
		protected override void ValidateDataSource(object dataSource)
		{
			if (dataSource == null || dataSource is IListSource || dataSource is IEnumerable || dataSource is IDataSource)
			{
				return;
			}
			throw new InvalidOperationException(SR.GetString("DataBoundControl_InvalidDataSourceType"));
		}

		/// <summary>Restores view-state information from a previous page request that was saved by the <see cref="M:System.Web.UI.WebControls.DataBoundControl.SaveViewState" /> method.</summary>
		/// <param name="savedState">An object that represents the view state to restore.</param>
		// Token: 0x06002D80 RID: 11648 RVA: 0x00094B60 File Offset: 0x00092D60
		protected override void LoadViewState(object savedState)
		{
			if (this.IsUsingModelBinders)
			{
				Pair pair = (Pair)savedState;
				if (savedState == null)
				{
					base.LoadViewState(null);
					return;
				}
				base.LoadViewState(pair.First);
				if (pair.Second != null)
				{
					((IStateManager)this.ModelDataSource).LoadViewState(pair.Second);
					return;
				}
			}
			else
			{
				base.LoadViewState(savedState);
			}
		}

		/// <summary>Saves any view-state changes that have occurred since the time the page was posted back to the server.</summary>
		/// <returns>The control's current view state. If there is no view state associated with the control, this method returns <see langword="null" />.</returns>
		// Token: 0x06002D81 RID: 11649 RVA: 0x00094BB4 File Offset: 0x00092DB4
		protected override object SaveViewState()
		{
			object obj = base.SaveViewState();
			if (!this.IsUsingModelBinders)
			{
				return obj;
			}
			Pair pair = new Pair();
			pair.First = obj;
			pair.Second = ((IStateManager)this.ModelDataSource).SaveViewState();
			if (pair.First == null && pair.Second == null)
			{
				return null;
			}
			return pair;
		}

		/// <summary>Causes view-state changes to the control to be tracked so they can be stored in the control's <see cref="T:System.Web.UI.StateBag" /> object.</summary>
		// Token: 0x06002D82 RID: 11650 RVA: 0x00094C03 File Offset: 0x00092E03
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this.IsUsingModelBinders)
			{
				((IStateManager)this.ModelDataSource).TrackViewState();
			}
		}

		// Token: 0x06002D83 RID: 11651 RVA: 0x00094C1E File Offset: 0x00092E1E
		internal virtual void UpdateModelDataSourceProperties(ModelDataSource modelDataSource)
		{
			modelDataSource.UpdateProperties(this.ItemType, this.SelectMethod);
		}

		// Token: 0x04001F7E RID: 8062
		private DataSourceView _currentView;

		// Token: 0x04001F7F RID: 8063
		private bool _currentViewIsFromDataSourceID;

		// Token: 0x04001F80 RID: 8064
		private bool _currentViewValid;

		// Token: 0x04001F81 RID: 8065
		private IDataSource _currentDataSource;

		// Token: 0x04001F82 RID: 8066
		private bool _currentDataSourceValid;

		// Token: 0x04001F83 RID: 8067
		private DataSourceSelectArguments _arguments;

		// Token: 0x04001F84 RID: 8068
		private bool _pagePreLoadFired;

		// Token: 0x04001F85 RID: 8069
		private bool _ignoreDataSourceViewChanged;

		// Token: 0x04001F86 RID: 8070
		private string _itemType;

		// Token: 0x04001F87 RID: 8071
		private string _selectMethod;

		// Token: 0x04001F88 RID: 8072
		private ModelDataSource _modelDataSource;

		// Token: 0x04001F89 RID: 8073
		private const string DataBoundViewStateKey = "_!DataBound";

		// Token: 0x04001F8A RID: 8074
		private static readonly object EventCreatingModelDataSource = new object();

		// Token: 0x04001F8B RID: 8075
		private static readonly object EventCallingDataMethods = new object();
	}
}
