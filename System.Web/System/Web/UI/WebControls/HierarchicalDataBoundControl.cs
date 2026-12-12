using System;
using System.ComponentModel;
using System.Web.UI.WebControls.Adapters;

namespace System.Web.UI.WebControls
{
	/// <summary>Serves as the base class for all ASP.NET version 2.0 data-bound controls that display their data in hierarchical form.</summary>
	// Token: 0x0200042E RID: 1070
	[Designer("System.Web.UI.Design.WebControls.HierarchicalDataBoundControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public abstract class HierarchicalDataBoundControl : BaseDataBoundControl
	{
		/// <summary>Gets or sets the ID of the control from which the data-bound control retrieves its list of data items.</summary>
		/// <returns>The ID of a control that represents the data source from which the data-bound control retrieves its data. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x060033E8 RID: 13288 RVA: 0x00094692 File Offset: 0x00092892
		// (set) Token: 0x060033E9 RID: 13289 RVA: 0x0009469A File Offset: 0x0009289A
		[IDReferenceProperty(typeof(HierarchicalDataSourceControl))]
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

		// Token: 0x060033EA RID: 13290 RVA: 0x000A9180 File Offset: 0x000A7380
		private IHierarchicalDataSource ConnectToHierarchicalDataSource()
		{
			if (!this._currentDataSourceValid || base.DesignMode)
			{
				if (this._currentHierarchicalDataSource != null && this._currentDataSourceIsFromControl)
				{
					this._currentHierarchicalDataSource.DataSourceChanged -= this.OnDataSourceChanged;
				}
				this._currentHierarchicalDataSource = this.GetDataSource();
				this._currentDataSourceIsFromControl = base.IsBoundUsingDataSourceID;
				if (this._currentHierarchicalDataSource == null)
				{
					this._currentHierarchicalDataSource = new ReadOnlyHierarchicalDataSource(this.DataSource);
				}
				else if (this.DataSource != null)
				{
					throw new InvalidOperationException(SR.GetString("DataControl_MultipleDataSources", new object[] { this.ID }));
				}
				this._currentDataSourceValid = true;
				if (this._currentHierarchicalDataSource != null && this._currentDataSourceIsFromControl)
				{
					this._currentHierarchicalDataSource.DataSourceChanged += this.OnDataSourceChanged;
				}
				return this._currentHierarchicalDataSource;
			}
			if (!this._currentDataSourceIsFromControl && this.DataSourceID != null && this.DataSourceID.Length != 0)
			{
				throw new InvalidOperationException(SR.GetString("DataControl_MultipleDataSources", new object[] { this.ID }));
			}
			return this._currentHierarchicalDataSource;
		}

		/// <summary>Retrieves a <see cref="T:System.Web.UI.HierarchicalDataSourceView" /> object that the data-bound control uses to perform data operations.</summary>
		/// <param name="viewPath">The hierarchical path of the view to retrieve.</param>
		/// <returns>The <see cref="T:System.Web.UI.HierarchicalDataSourceView" /> object that the data-bound control uses to perform data operations. </returns>
		/// <exception cref="T:System.InvalidOperationException">A <see cref="T:System.Web.UI.HierarchicalDataSourceView" /> could not be retrieved for the specified <paramref name="viewPath" />.</exception>
		// Token: 0x060033EB RID: 13291 RVA: 0x000A9298 File Offset: 0x000A7498
		protected virtual HierarchicalDataSourceView GetData(string viewPath)
		{
			IHierarchicalDataSource hierarchicalDataSource = this.ConnectToHierarchicalDataSource();
			HierarchicalDataSourceView hierarchicalView = hierarchicalDataSource.GetHierarchicalView(viewPath);
			if (hierarchicalView == null)
			{
				throw new InvalidOperationException(SR.GetString("HierarchicalDataControl_ViewNotFound", new object[] { this.ID }));
			}
			return hierarchicalView;
		}

		/// <summary>Retrieves the <see cref="T:System.Web.UI.IHierarchicalDataSource" /> that the data-bound control is associated with, if any.</summary>
		/// <returns>An <see cref="T:System.Web.UI.IHierarchicalDataSource" /> instance that represents the data source identified by the <see cref="P:System.Web.UI.WebControls.DataBoundControl.DataSourceID" /> property. </returns>
		/// <exception cref="T:System.Web.HttpException">The data source control identified by the <see cref="P:System.Web.UI.WebControls.HierarchicalDataBoundControl.DataSourceID" /> property does not exist in the current container.- or -The data source control identified by the <see cref="P:System.Web.UI.WebControls.HierarchicalDataBoundControl.DataSourceID" /> property does not implement the <see cref="T:System.Web.UI.IHierarchicalDataSource" /> interface.</exception>
		// Token: 0x060033EC RID: 13292 RVA: 0x000A92DC File Offset: 0x000A74DC
		protected virtual IHierarchicalDataSource GetDataSource()
		{
			if (!base.DesignMode && this._currentDataSourceValid && this._currentHierarchicalDataSource != null)
			{
				return this._currentHierarchicalDataSource;
			}
			IHierarchicalDataSource hierarchicalDataSource = null;
			string dataSourceID = this.DataSourceID;
			if (dataSourceID.Length != 0)
			{
				Control control = DataBoundControlHelper.FindControl(this, dataSourceID);
				if (control == null)
				{
					throw new HttpException(SR.GetString("HierarchicalDataControl_DataSourceDoesntExist", new object[] { this.ID, dataSourceID }));
				}
				hierarchicalDataSource = control as IHierarchicalDataSource;
				if (hierarchicalDataSource == null)
				{
					throw new HttpException(SR.GetString("HierarchicalDataControl_DataSourceIDMustBeHierarchicalDataControl", new object[] { this.ID, dataSourceID }));
				}
			}
			return hierarchicalDataSource;
		}

		/// <summary>Sets the state of the control in view state as successfully bound to data.</summary>
		// Token: 0x060033ED RID: 13293 RVA: 0x0009496D File Offset: 0x00092B6D
		protected void MarkAsDataBound()
		{
			this.ViewState["_!DataBound"] = true;
		}

		/// <summary>Called when one of the base data source identification properties is changed, to re-bind the data-bound control to its data.</summary>
		// Token: 0x060033EE RID: 13294 RVA: 0x000A9375 File Offset: 0x000A7575
		protected override void OnDataPropertyChanged()
		{
			this._currentDataSourceValid = false;
			base.OnDataPropertyChanged();
		}

		/// <summary>Called when the <see cref="T:System.Web.UI.IHierarchicalDataSource" /> instance that the data-bound control works with raises the <see cref="E:System.Web.UI.IDataSource.DataSourceChanged" /> event.</summary>
		/// <param name="sender">The source of the event, the <see cref="T:System.Web.UI.IHierarchicalDataSource" /> object. </param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains event data.</param>
		// Token: 0x060033EF RID: 13295 RVA: 0x000A9384 File Offset: 0x000A7584
		protected virtual void OnDataSourceChanged(object sender, EventArgs e)
		{
			base.RequiresDataBinding = true;
		}

		/// <summary>Handles the <see cref="E:System.Web.UI.Control.Load" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains event data.</param>
		// Token: 0x060033F0 RID: 13296 RVA: 0x000A9390 File Offset: 0x000A7590
		protected internal override void OnLoad(EventArgs e)
		{
			base.ConfirmInitState();
			this.ConnectToHierarchicalDataSource();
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
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x060033F1 RID: 13297 RVA: 0x000A93F8 File Offset: 0x000A75F8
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

		/// <summary>When overridden in a derived class, binds data from the data source to the control.</summary>
		// Token: 0x060033F2 RID: 13298 RVA: 0x00006164 File Offset: 0x00004364
		protected internal virtual void PerformDataBinding()
		{
		}

		/// <summary>Retrieves data from the associated data source.</summary>
		// Token: 0x060033F3 RID: 13299 RVA: 0x000A9454 File Offset: 0x000A7654
		protected override void PerformSelect()
		{
			this.OnDataBinding(EventArgs.Empty);
			if (base.AdapterInternal != null)
			{
				HierarchicalDataBoundControlAdapter hierarchicalDataBoundControlAdapter = base.AdapterInternal as HierarchicalDataBoundControlAdapter;
				if (hierarchicalDataBoundControlAdapter != null)
				{
					hierarchicalDataBoundControlAdapter.PerformDataBinding();
				}
				else
				{
					this.PerformDataBinding();
				}
			}
			else
			{
				this.PerformDataBinding();
			}
			base.RequiresDataBinding = false;
			this.MarkAsDataBound();
			this.OnDataBound(EventArgs.Empty);
		}

		/// <summary>Verifies that the object a data-bound control binds to is one it can work with.</summary>
		/// <param name="dataSource">An object set to the <see cref="P:System.Web.UI.WebControls.BaseDataBoundControl.DataSource" /> property.</param>
		/// <exception cref="T:System.InvalidOperationException">
		///         <paramref name="dataSource" /> is not <see langword="null" /> and implements neither the <see cref="T:System.Web.UI.IHierarchicalEnumerable" /> nor the <see cref="T:System.Web.UI.IHierarchicalDataSource" /> interface.</exception>
		// Token: 0x060033F4 RID: 13300 RVA: 0x000A94B1 File Offset: 0x000A76B1
		protected override void ValidateDataSource(object dataSource)
		{
			if (dataSource == null || dataSource is IHierarchicalEnumerable || dataSource is IHierarchicalDataSource)
			{
				return;
			}
			throw new InvalidOperationException(SR.GetString("HierarchicalDataBoundControl_InvalidDataSource"));
		}

		// Token: 0x0400217F RID: 8575
		private IHierarchicalDataSource _currentHierarchicalDataSource;

		// Token: 0x04002180 RID: 8576
		private bool _currentDataSourceIsFromControl;

		// Token: 0x04002181 RID: 8577
		private bool _currentDataSourceValid;

		// Token: 0x04002182 RID: 8578
		private bool _pagePreLoadFired;

		// Token: 0x04002183 RID: 8579
		private const string DataBoundViewStateKey = "_!DataBound";
	}
}
