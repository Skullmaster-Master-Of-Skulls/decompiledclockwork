using System;
using System.Collections;
using System.ComponentModel;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Serves as the base class for controls that bind to data using an ASP.NET data source control.</summary>
	// Token: 0x0200037B RID: 891
	[Designer("System.Web.UI.Design.WebControls.BaseDataBoundControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultProperty("DataSourceID")]
	public abstract class BaseDataBoundControl : WebControl
	{
		/// <summary>Gets or sets the object from which the data-bound control retrieves its list of data items.</summary>
		/// <returns>An object that represents the data source from which the data-bound control retrieves its data. The default is <see langword="null" />.</returns>
		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x06002912 RID: 10514 RVA: 0x00084FC2 File Offset: 0x000831C2
		// (set) Token: 0x06002913 RID: 10515 RVA: 0x00084FCA File Offset: 0x000831CA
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
				return this._dataSource;
			}
			set
			{
				if (value != null)
				{
					this.ValidateDataSource(value);
				}
				this._dataSource = value;
				this.OnDataPropertyChanged();
			}
		}

		/// <summary>Gets or sets the ID of the control from which the data-bound control retrieves its list of data items.</summary>
		/// <returns>The ID of a control that represents the data source from which the data-bound control retrieves its data. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x06002914 RID: 10516 RVA: 0x00084FE4 File Offset: 0x000831E4
		// (set) Token: 0x06002915 RID: 10517 RVA: 0x00085011 File Offset: 0x00083211
		[DefaultValue("")]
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
				if (string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(this.DataSourceID))
				{
					this._requiresBindToNull = true;
				}
				this.ViewState["DataSourceID"] = value;
				this.OnDataPropertyChanged();
			}
		}

		/// <summary>Gets a value indicating whether the data-bound control has been initialized.</summary>
		/// <returns>
		///     <see langword="true" /> if the data-bound control has been initialized; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x06002916 RID: 10518 RVA: 0x00085046 File Offset: 0x00083246
		protected bool Initialized
		{
			get
			{
				return this._inited;
			}
		}

		/// <summary>When implemented in a derived class, gets a value that indicates whether the control is using model binders.</summary>
		/// <returns>
		///     <see langword="true" /> if the control is using model binders; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x06002917 RID: 10519 RVA: 0x00007722 File Offset: 0x00005922
		protected virtual bool IsUsingModelBinders
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="P:System.Web.UI.WebControls.BaseDataBoundControl.DataSourceID" /> property is set.</summary>
		/// <returns>The value<see langword=" true" /> is returned if the <see cref="P:System.Web.UI.WebControls.BaseDataBoundControl.DataSourceID" /> property is set to value other than <see cref="F:System.String.Empty" />; otherwise, the value is <see langword="false" />.</returns>
		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x06002918 RID: 10520 RVA: 0x0008504E File Offset: 0x0008324E
		protected bool IsBoundUsingDataSourceID
		{
			get
			{
				return this.DataSourceID.Length > 0;
			}
		}

		/// <summary>Gets a value that indicates whether data binding is automatic.</summary>
		/// <returns>
		///     <see langword="true" /> if data binding is automatic; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x06002919 RID: 10521 RVA: 0x0008505E File Offset: 0x0008325E
		protected internal bool IsDataBindingAutomatic
		{
			get
			{
				return this.IsBoundUsingDataSourceID || this.IsUsingModelBinders;
			}
		}

		/// <summary>Gets a value that indicates whether the control should set the <see langword="disabled" /> attribute of the rendered HTML element to "disabled" when the control's <see cref="P:System.Web.UI.WebControls.WebControl.IsEnabled" /> property is <see langword="false" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.UI.Control.RenderingCompatibility" /> property indicates an ASP.NET version lower than 4.0; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x0600291A RID: 10522 RVA: 0x00085070 File Offset: 0x00083270
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="M:System.Web.UI.WebControls.BaseDataBoundControl.DataBind" /> method should be called. </summary>
		/// <returns>The returned value is<see langword=" true" /> if the data-bound control's <see cref="M:System.Web.UI.WebControls.BaseDataBoundControl.DataBind" /> method should be called before the control is rendered; otherwise, the value is <see langword="false" />.</returns>
		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x0600291B RID: 10523 RVA: 0x00085082 File Offset: 0x00083282
		// (set) Token: 0x0600291C RID: 10524 RVA: 0x0008508A File Offset: 0x0008328A
		protected bool RequiresDataBinding
		{
			get
			{
				return this._requiresDataBinding;
			}
			set
			{
				if (value && this._preRendered && this.IsDataBindingAutomatic && this.Page != null && !this.Page.IsCallback)
				{
					this._requiresDataBinding = true;
					this.EnsureDataBound();
					return;
				}
				this._requiresDataBinding = value;
			}
		}

		/// <summary>Occurs after the server control binds to a data source.</summary>
		// Token: 0x1400004B RID: 75
		// (add) Token: 0x0600291D RID: 10525 RVA: 0x000850C9 File Offset: 0x000832C9
		// (remove) Token: 0x0600291E RID: 10526 RVA: 0x000850DC File Offset: 0x000832DC
		[WebCategory("Data")]
		[WebSysDescription("BaseDataBoundControl_OnDataBound")]
		public event EventHandler DataBound
		{
			add
			{
				base.Events.AddHandler(BaseDataBoundControl.EventDataBound, value);
			}
			remove
			{
				base.Events.RemoveHandler(BaseDataBoundControl.EventDataBound, value);
			}
		}

		/// <summary>Sets the initialized state of the data-bound control.</summary>
		// Token: 0x0600291F RID: 10527 RVA: 0x000850EF File Offset: 0x000832EF
		protected void ConfirmInitState()
		{
			this._inited = true;
		}

		/// <summary>Binds a data source to the invoked server control and all its child controls.</summary>
		// Token: 0x06002920 RID: 10528 RVA: 0x000850F8 File Offset: 0x000832F8
		public override void DataBind()
		{
			if (base.DesignMode)
			{
				IDictionary designModeState = this.GetDesignModeState();
				if ((designModeState == null || designModeState["EnableDesignTimeDataBinding"] == null) && base.Site == null)
				{
					return;
				}
			}
			this.PerformSelect();
		}

		/// <summary>Calls the <see cref="M:System.Web.UI.WebControls.BaseDataBoundControl.DataBind" /> method if the <see cref="P:System.Web.UI.WebControls.BaseDataBoundControl.DataSourceID" /> property is set and the data-bound control is marked to require binding.</summary>
		// Token: 0x06002921 RID: 10529 RVA: 0x00085134 File Offset: 0x00083334
		protected virtual void EnsureDataBound()
		{
			try
			{
				this._throwOnDataPropertyChange = true;
				if (this.RequiresDataBinding && (this.IsDataBindingAutomatic || this._requiresBindToNull))
				{
					this.DataBind();
					this._requiresBindToNull = false;
				}
			}
			finally
			{
				this._throwOnDataPropertyChange = false;
			}
		}

		// Token: 0x06002922 RID: 10530 RVA: 0x00085188 File Offset: 0x00083388
		internal void InternalEnsureDataBound()
		{
			this.EnsureDataBound();
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.BaseDataBoundControl.DataBound" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data.</param>
		// Token: 0x06002923 RID: 10531 RVA: 0x00085190 File Offset: 0x00083390
		protected virtual void OnDataBound(EventArgs e)
		{
			EventHandler eventHandler = base.Events[BaseDataBoundControl.EventDataBound] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Rebinds the data-bound control to its data after one of the base data source identification properties changes.</summary>
		/// <exception cref="T:System.Web.HttpException">An attempt was made to change the property value during the data-binding phase of the control.</exception>
		// Token: 0x06002924 RID: 10532 RVA: 0x000851BE File Offset: 0x000833BE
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
		}

		/// <summary>Handles the <see cref="E:System.Web.UI.Control.Init" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data.</param>
		// Token: 0x06002925 RID: 10533 RVA: 0x000851F8 File Offset: 0x000833F8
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

		/// <summary>Sets the initialized state of the data-bound control before the control is loaded.</summary>
		/// <param name="sender">The <see cref="T:System.Web.UI.Page" /> that raised the event.</param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data.</param>
		// Token: 0x06002926 RID: 10534 RVA: 0x00085248 File Offset: 0x00083448
		protected virtual void OnPagePreLoad(object sender, EventArgs e)
		{
			this._inited = true;
			if (this.Page != null)
			{
				this.Page.PreLoad -= this.OnPagePreLoad;
			}
		}

		/// <summary>Handles the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data.</param>
		// Token: 0x06002927 RID: 10535 RVA: 0x00085271 File Offset: 0x00083471
		protected internal override void OnPreRender(EventArgs e)
		{
			this._preRendered = true;
			this.EnsureDataBound();
			base.OnPreRender(e);
		}

		/// <summary>When overridden in a derived class, controls how data is retrieved and bound to the control.</summary>
		// Token: 0x06002928 RID: 10536
		protected abstract void PerformSelect();

		/// <summary>When overridden in a derived class, verifies that the object a data-bound control binds to is one it can work with.</summary>
		/// <param name="dataSource">The object to verify. Typically an instance of <see cref="T:System.Collections.IEnumerable" />, <see cref="T:System.ComponentModel.IListSource" />, <see cref="T:System.Web.UI.IDataSource" />, or <see cref="T:System.Web.UI.IHierarchicalDataSource" />.</param>
		// Token: 0x06002929 RID: 10537
		protected abstract void ValidateDataSource(object dataSource);

		// Token: 0x04001E42 RID: 7746
		private static readonly object EventDataBound = new object();

		// Token: 0x04001E43 RID: 7747
		private object _dataSource;

		// Token: 0x04001E44 RID: 7748
		private bool _requiresDataBinding;

		// Token: 0x04001E45 RID: 7749
		private bool _inited;

		// Token: 0x04001E46 RID: 7750
		private bool _preRendered;

		// Token: 0x04001E47 RID: 7751
		private bool _requiresBindToNull;

		// Token: 0x04001E48 RID: 7752
		private bool _throwOnDataPropertyChange;
	}
}
