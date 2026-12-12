using System;
using System.Collections;
using System.ComponentModel;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>A data-bound list control that allows custom layout by repeating a specified template for each item displayed in the list.</summary>
	// Token: 0x020004B1 RID: 1201
	[DefaultEvent("ItemCommand")]
	[DefaultProperty("DataSource")]
	[Designer("System.Web.UI.Design.WebControls.RepeaterDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ParseChildren(true)]
	[PersistChildren(false)]
	public class Repeater : Control, INamingContainer
	{
		// Token: 0x17001181 RID: 4481
		// (get) Token: 0x06003BF3 RID: 15347 RVA: 0x000C2854 File Offset: 0x000C0A54
		private bool IsUsingModelBinders
		{
			get
			{
				return !string.IsNullOrEmpty(this.SelectMethod);
			}
		}

		// Token: 0x06003BF4 RID: 15348 RVA: 0x000C2864 File Offset: 0x000C0A64
		private void UpdateModelDataSourceProperties(ModelDataSource modelDataSource)
		{
			if (modelDataSource == null)
			{
				throw new ArgumentNullException("modelDataSource");
			}
			modelDataSource.UpdateProperties(this.ItemType, this.SelectMethod);
		}

		// Token: 0x17001182 RID: 4482
		// (get) Token: 0x06003BF5 RID: 15349 RVA: 0x000C2886 File Offset: 0x000C0A86
		// (set) Token: 0x06003BF6 RID: 15350 RVA: 0x000C28A2 File Offset: 0x000C0AA2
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

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.Repeater.CreatingModelDataSource" /> event.</summary>
		/// <param name="e">An object that provides access to the <see cref="T:System.Web.UI.WebControls.ModelDataSource" /> object that is being created. </param>
		// Token: 0x06003BF7 RID: 15351 RVA: 0x000C28BC File Offset: 0x000C0ABC
		protected virtual void OnCreatingModelDataSource(CreatingModelDataSourceEventArgs e)
		{
			CreatingModelDataSourceEventHandler creatingModelDataSourceEventHandler = base.Events[Repeater.EventCreatingModelDataSource] as CreatingModelDataSourceEventHandler;
			if (creatingModelDataSourceEventHandler != null)
			{
				creatingModelDataSourceEventHandler(this, e);
			}
		}

		/// <summary>Occurs when the <see cref="T:System.Web.UI.WebControls.ModelDataSource" /> object is being created.</summary>
		// Token: 0x140000E3 RID: 227
		// (add) Token: 0x06003BF8 RID: 15352 RVA: 0x000C28EA File Offset: 0x000C0AEA
		// (remove) Token: 0x06003BF9 RID: 15353 RVA: 0x000C28FD File Offset: 0x000C0AFD
		[WebCategory("Data")]
		[WebSysDescription("DataBoundControl_OnCreatingModelDataSource")]
		public event CreatingModelDataSourceEventHandler CreatingModelDataSource
		{
			add
			{
				base.Events.AddHandler(Repeater.EventCreatingModelDataSource, value);
			}
			remove
			{
				base.Events.RemoveHandler(Repeater.EventCreatingModelDataSource, value);
			}
		}

		/// <summary>The name of the model type for strongly typed data binding.</summary>
		/// <returns>The name of the model type.</returns>
		// Token: 0x17001183 RID: 4483
		// (get) Token: 0x06003BFA RID: 15354 RVA: 0x000C2910 File Offset: 0x000C0B10
		// (set) Token: 0x06003BFB RID: 15355 RVA: 0x000C2921 File Offset: 0x000C0B21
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
		// Token: 0x17001184 RID: 4484
		// (get) Token: 0x06003BFC RID: 15356 RVA: 0x000C293F File Offset: 0x000C0B3F
		// (set) Token: 0x06003BFD RID: 15357 RVA: 0x000C2950 File Offset: 0x000C0B50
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
		// Token: 0x140000E4 RID: 228
		// (add) Token: 0x06003BFE RID: 15358 RVA: 0x000C296E File Offset: 0x000C0B6E
		// (remove) Token: 0x06003BFF RID: 15359 RVA: 0x000C2981 File Offset: 0x000C0B81
		[WebCategory("Data")]
		[WebSysDescription("DataBoundControl_CallingDataMethods")]
		public event CallingDataMethodsEventHandler CallingDataMethods
		{
			add
			{
				base.Events.AddHandler(Repeater.EventCallingDataMethods, value);
			}
			remove
			{
				base.Events.RemoveHandler(Repeater.EventCallingDataMethods, value);
				if (this._modelDataSource != null)
				{
					this._modelDataSource.CallingDataMethods -= value;
				}
			}
		}

		/// <summary>Gets or sets the object implementing <see cref="T:System.Web.UI.ITemplate" /> that defines how alternating items in the control are displayed.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" /> that defines how alternating items are displayed. The default value is <see langword="null" />.</returns>
		// Token: 0x17001185 RID: 4485
		// (get) Token: 0x06003C00 RID: 15360 RVA: 0x000C29A8 File Offset: 0x000C0BA8
		// (set) Token: 0x06003C01 RID: 15361 RVA: 0x000C29B0 File Offset: 0x000C0BB0
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(RepeaterItem))]
		[WebSysDescription("Repeater_AlternatingItemTemplate")]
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

		/// <summary>Gets a <see cref="T:System.Web.UI.ControlCollection" /> that contains the child controls of the <see cref="T:System.Web.UI.WebControls.Repeater" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ControlCollection" /> that contains the child controls of the <see cref="T:System.Web.UI.WebControls.Repeater" /> control.</returns>
		// Token: 0x17001186 RID: 4486
		// (get) Token: 0x06003C02 RID: 15362 RVA: 0x0008538E File Offset: 0x0008358E
		public override ControlCollection Controls
		{
			get
			{
				this.EnsureChildControls();
				return base.Controls;
			}
		}

		/// <summary>Gets or sets the specific table in the <see cref="P:System.Web.UI.WebControls.Repeater.DataSource" /> to bind to the control.</summary>
		/// <returns>A string that specifies a table in the <see cref="P:System.Web.UI.WebControls.Repeater.DataSource" />.</returns>
		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x06003C03 RID: 15363 RVA: 0x000C29BC File Offset: 0x000C0BBC
		// (set) Token: 0x06003C04 RID: 15364 RVA: 0x000C29E9 File Offset: 0x000C0BE9
		[DefaultValue("")]
		[WebCategory("Data")]
		[WebSysDescription("Repeater_DataMember")]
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

		/// <summary>Gets or sets the data source that provides data for populating the list.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" /> or <see cref="T:System.ComponentModel.IListSource" /> object that contains a collection of values used to supply data to this control. The default value is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Web.UI.WebControls.Repeater.DataSource" /> object specified is not a supported source of data for the <see cref="T:System.Web.UI.WebControls.Repeater" /> control. </exception>
		/// <exception cref="T:System.Web.HttpException">The data source cannot be resolved because a value is specified for both the <see cref="P:System.Web.UI.WebControls.Repeater.DataSource" /> property and the <see cref="P:System.Web.UI.WebControls.Repeater.DataSourceID" /> property. </exception>
		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x06003C05 RID: 15365 RVA: 0x000C2A02 File Offset: 0x000C0C02
		// (set) Token: 0x06003C06 RID: 15366 RVA: 0x000C2A0C File Offset: 0x000C0C0C
		[Bindable(true)]
		[WebCategory("Data")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		/// <summary>Gets or sets the <see cref="P:System.Web.UI.Control.ID" /> property of the data source control that the <see cref="T:System.Web.UI.WebControls.Repeater" /> control should use to retrieve its data source.</summary>
		/// <returns>The <see langword="ID" /> property of the data source control.</returns>
		/// <exception cref="T:System.Web.HttpException">The data source cannot be resolved for one of the following reasons:A value is specified for both the <see cref="P:System.Web.UI.WebControls.Repeater.DataSource" /> and <see cref="P:System.Web.UI.WebControls.Repeater.DataSourceID" /> properties.The data source specified by the <see cref="P:System.Web.UI.WebControls.Repeater.DataSourceID" /> property cannot be found on the page.The data source specified by the <see cref="P:System.Web.UI.WebControls.Repeater.DataSourceID" /> property does not implement <see cref="T:System.Web.UI.IDataSource" />.</exception>
		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x06003C07 RID: 15367 RVA: 0x000C2A58 File Offset: 0x000C0C58
		// (set) Token: 0x06003C08 RID: 15368 RVA: 0x000C2A85 File Offset: 0x000C0C85
		[DefaultValue("")]
		[IDReferenceProperty(typeof(DataSourceControl))]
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

		/// <summary>Gets or sets a value indicating whether themes are applied to this control.</summary>
		/// <returns>
		///     <see langword="true" /> to use themes; otherwise, <see langword="false" />. The default is <see langword="false" />. </returns>
		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x06003C09 RID: 15369 RVA: 0x00075AE5 File Offset: 0x00073CE5
		// (set) Token: 0x06003C0A RID: 15370 RVA: 0x00075AED File Offset: 0x00073CED
		[Browsable(true)]
		public override bool EnableTheming
		{
			get
			{
				return base.EnableTheming;
			}
			set
			{
				base.EnableTheming = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.UI.ITemplate" /> that defines how the footer section of the <see cref="T:System.Web.UI.WebControls.Repeater" /> control is displayed.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" /> that defines how the footer section of the <see cref="T:System.Web.UI.WebControls.Repeater" /> control is displayed. The default value is <see langword="null" />.</returns>
		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x06003C0B RID: 15371 RVA: 0x000C2A9E File Offset: 0x000C0C9E
		// (set) Token: 0x06003C0C RID: 15372 RVA: 0x000C2AA6 File Offset: 0x000C0CA6
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(RepeaterItem))]
		[WebSysDescription("Repeater_FooterTemplate")]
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

		/// <summary>Gets or sets the <see cref="T:System.Web.UI.ITemplate" /> that defines how the header section of the <see cref="T:System.Web.UI.WebControls.Repeater" /> control is displayed.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" /> that defines how the header section of the <see cref="T:System.Web.UI.WebControls.Repeater" /> control is displayed. The default value is <see langword="null" />.</returns>
		// Token: 0x1700118C RID: 4492
		// (get) Token: 0x06003C0D RID: 15373 RVA: 0x000C2AAF File Offset: 0x000C0CAF
		// (set) Token: 0x06003C0E RID: 15374 RVA: 0x000C2AB7 File Offset: 0x000C0CB7
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(RepeaterItem))]
		[WebSysDescription("WebControl_HeaderTemplate")]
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

		/// <summary>Returns a value indicating whether the control has been initialized.</summary>
		/// <returns>
		///     <see langword="true" />, if the control has been initialized, otherwise, <see langword="false" />.</returns>
		// Token: 0x1700118D RID: 4493
		// (get) Token: 0x06003C0F RID: 15375 RVA: 0x000C2AC0 File Offset: 0x000C0CC0
		protected bool Initialized
		{
			get
			{
				return this._inited;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="P:System.Web.UI.WebControls.Repeater.DataSourceID" /> property is set. </summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.UI.WebControls.Repeater.DataSourceID" /> property is set to a value other than an empty string (""); otherwise, <see langword="false" />. </returns>
		// Token: 0x1700118E RID: 4494
		// (get) Token: 0x06003C10 RID: 15376 RVA: 0x000C2AC8 File Offset: 0x000C0CC8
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
		// Token: 0x1700118F RID: 4495
		// (get) Token: 0x06003C11 RID: 15377 RVA: 0x000C2AD8 File Offset: 0x000C0CD8
		protected bool IsDataBindingAutomatic
		{
			get
			{
				return this.IsBoundUsingDataSourceID || this.IsUsingModelBinders;
			}
		}

		/// <summary>Gets a collection of <see cref="T:System.Web.UI.WebControls.RepeaterItem" /> objects in the <see cref="T:System.Web.UI.WebControls.Repeater" /> control.</summary>
		/// <returns>A collection of <see cref="T:System.Web.UI.WebControls.RepeaterItem" /> objects. The default is an empty <see cref="T:System.Web.UI.WebControls.RepeaterItemCollection" />.</returns>
		// Token: 0x17001190 RID: 4496
		// (get) Token: 0x06003C12 RID: 15378 RVA: 0x000C2AEA File Offset: 0x000C0CEA
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("Repeater_Items")]
		public virtual RepeaterItemCollection Items
		{
			get
			{
				if (this.itemsCollection == null)
				{
					if (this.itemsArray == null)
					{
						this.EnsureChildControls();
					}
					this.itemsCollection = new RepeaterItemCollection(this.itemsArray);
				}
				return this.itemsCollection;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.UI.ITemplate" /> that defines how items in the <see cref="T:System.Web.UI.WebControls.Repeater" /> control are displayed.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ITemplate" /> that defines how items in the <see cref="T:System.Web.UI.WebControls.Repeater" /> control are displayed. The default value is <see langword="null" />.</returns>
		// Token: 0x17001191 RID: 4497
		// (get) Token: 0x06003C13 RID: 15379 RVA: 0x000C2B19 File Offset: 0x000C0D19
		// (set) Token: 0x06003C14 RID: 15380 RVA: 0x000C2B21 File Offset: 0x000C0D21
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(RepeaterItem))]
		[WebSysDescription("Repeater_ItemTemplate")]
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

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.UI.WebControls.Repeater" /> control needs to bind to its specified data source.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.Repeater" /> control needs to bind to a data source; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001192 RID: 4498
		// (get) Token: 0x06003C15 RID: 15381 RVA: 0x000C2B2A File Offset: 0x000C0D2A
		// (set) Token: 0x06003C16 RID: 15382 RVA: 0x000C2B32 File Offset: 0x000C0D32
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

		/// <summary>Gets a <see cref="T:System.Web.UI.DataSourceSelectArguments" /> object that the <see cref="T:System.Web.UI.WebControls.Repeater" /> control uses when retrieving data from a data source control. </summary>
		/// <returns>A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> object used to retrieve data. The default is the <see cref="P:System.Web.UI.DataSourceSelectArguments.Empty" /> value. </returns>
		// Token: 0x17001193 RID: 4499
		// (get) Token: 0x06003C17 RID: 15383 RVA: 0x000C2B3B File Offset: 0x000C0D3B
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

		/// <summary>Gets or sets the <see cref="T:System.Web.UI.ITemplate" /> interface that defines how the separator between items is displayed.</summary>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> that defines how the separator between items is displayed. The default is <see langword="null" />.</returns>
		// Token: 0x17001194 RID: 4500
		// (get) Token: 0x06003C18 RID: 15384 RVA: 0x000C2B57 File Offset: 0x000C0D57
		// (set) Token: 0x06003C19 RID: 15385 RVA: 0x000C2B5F File Offset: 0x000C0D5F
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(RepeaterItem))]
		[WebSysDescription("Repeater_SeparatorTemplate")]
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

		/// <summary>Occurs when a button is clicked in the <see cref="T:System.Web.UI.WebControls.Repeater" /> control.</summary>
		// Token: 0x140000E5 RID: 229
		// (add) Token: 0x06003C1A RID: 15386 RVA: 0x000C2B68 File Offset: 0x000C0D68
		// (remove) Token: 0x06003C1B RID: 15387 RVA: 0x000C2B7B File Offset: 0x000C0D7B
		[WebCategory("Action")]
		[WebSysDescription("Repeater_OnItemCommand")]
		public event RepeaterCommandEventHandler ItemCommand
		{
			add
			{
				base.Events.AddHandler(Repeater.EventItemCommand, value);
			}
			remove
			{
				base.Events.RemoveHandler(Repeater.EventItemCommand, value);
			}
		}

		/// <summary>Occurs when an item is created in the <see cref="T:System.Web.UI.WebControls.Repeater" /> control.</summary>
		// Token: 0x140000E6 RID: 230
		// (add) Token: 0x06003C1C RID: 15388 RVA: 0x000C2B8E File Offset: 0x000C0D8E
		// (remove) Token: 0x06003C1D RID: 15389 RVA: 0x000C2BA1 File Offset: 0x000C0DA1
		[WebCategory("Behavior")]
		[WebSysDescription("DataControls_OnItemCreated")]
		public event RepeaterItemEventHandler ItemCreated
		{
			add
			{
				base.Events.AddHandler(Repeater.EventItemCreated, value);
			}
			remove
			{
				base.Events.RemoveHandler(Repeater.EventItemCreated, value);
			}
		}

		/// <summary>Occurs after an item in the <see cref="T:System.Web.UI.WebControls.Repeater" /> control is data-bound but before it is rendered on the page.</summary>
		// Token: 0x140000E7 RID: 231
		// (add) Token: 0x06003C1E RID: 15390 RVA: 0x000C2BB4 File Offset: 0x000C0DB4
		// (remove) Token: 0x06003C1F RID: 15391 RVA: 0x000C2BC7 File Offset: 0x000C0DC7
		[WebCategory("Behavior")]
		[WebSysDescription("DataControls_OnItemDataBound")]
		public event RepeaterItemEventHandler ItemDataBound
		{
			add
			{
				base.Events.AddHandler(Repeater.EventItemDataBound, value);
			}
			remove
			{
				base.Events.RemoveHandler(Repeater.EventItemDataBound, value);
			}
		}

		// Token: 0x06003C20 RID: 15392 RVA: 0x000C2BDC File Offset: 0x000C0DDC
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
			if (!base.DesignMode && this.IsUsingModelBinders)
			{
				if (this.DataSourceID.Length != 0 || this.DataSource != null)
				{
					throw new InvalidOperationException(SR.GetString("DataControl_ItemType_MultipleDataSources", new object[] { this.ID }));
				}
				CreatingModelDataSourceEventArgs e = new CreatingModelDataSourceEventArgs();
				this.OnCreatingModelDataSource(e);
				if (e.ModelDataSource != null)
				{
					this.ModelDataSource = e.ModelDataSource;
				}
				this.UpdateModelDataSourceProperties(this.ModelDataSource);
				CallingDataMethodsEventHandler callingDataMethodsEventHandler = base.Events[Repeater.EventCallingDataMethods] as CallingDataMethodsEventHandler;
				if (callingDataMethodsEventHandler != null)
				{
					this.ModelDataSource.CallingDataMethods += callingDataMethodsEventHandler;
				}
				dataSource = this.ModelDataSource;
			}
			else
			{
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
			this._currentViewIsFromDataSourceID = this.IsDataBindingAutomatic;
			this._currentView = view;
			if (this._currentView != null && this._currentViewIsFromDataSourceID)
			{
				this._currentView.DataSourceViewChanged += this.OnDataSourceViewChanged;
			}
			this._currentViewValid = true;
			return this._currentView;
		}

		/// <summary>Called by the ASP.NET page framework to notify server controls that use composition-based implementation to create any child controls they contain in preparation for posting back or rendering.</summary>
		// Token: 0x06003C21 RID: 15393 RVA: 0x000C2DF6 File Offset: 0x000C0FF6
		protected internal override void CreateChildControls()
		{
			this.Controls.Clear();
			if (this.ViewState["_!ItemCount"] != null)
			{
				this.CreateControlHierarchy(false);
			}
			else
			{
				this.itemsArray = new ArrayList();
			}
			base.ClearChildViewState();
		}

		/// <summary>Creates a control hierarchy, with or without the specified data source.</summary>
		/// <param name="useDataSource">Indicates whether to use the specified data source. </param>
		// Token: 0x06003C22 RID: 15394 RVA: 0x000C2E30 File Offset: 0x000C1030
		protected virtual void CreateControlHierarchy(bool useDataSource)
		{
			IEnumerable enumerable = null;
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
				int num = (int)this.ViewState["_!ItemCount"];
				if (num != -1)
				{
					enumerable = new DummyDataSource(num);
					this.itemsArray.Capacity = num;
				}
				this.AddDataItemsIntoItemsArray(enumerable, useDataSource);
				return;
			}
			enumerable = this.GetData();
			this.PostGetDataAction(enumerable);
		}

		// Token: 0x06003C23 RID: 15395 RVA: 0x000C2EA7 File Offset: 0x000C10A7
		private void OnDataSourceViewSelectCallback(IEnumerable data)
		{
			this._asyncSelectPending = false;
			this.PostGetDataAction(data);
		}

		// Token: 0x06003C24 RID: 15396 RVA: 0x000C2EB8 File Offset: 0x000C10B8
		private void PostGetDataAction(IEnumerable dataSource)
		{
			if (this._asyncSelectPending)
			{
				return;
			}
			ICollection collection = dataSource as ICollection;
			if (collection != null)
			{
				this.itemsArray.Capacity = collection.Count;
			}
			int num = this.AddDataItemsIntoItemsArray(dataSource, true);
			this.ViewState["_!ItemCount"] = num;
		}

		// Token: 0x06003C25 RID: 15397 RVA: 0x000C2F08 File Offset: 0x000C1108
		private int AddDataItemsIntoItemsArray(IEnumerable dataSource, bool useDataSource)
		{
			int num = -1;
			if (dataSource != null)
			{
				int num2 = 0;
				bool flag = this.separatorTemplate != null;
				num = 0;
				if (this.headerTemplate != null)
				{
					this.CreateItem(-1, ListItemType.Header, useDataSource, null);
				}
				foreach (object obj in dataSource)
				{
					if (flag && num > 0)
					{
						this.CreateItem(num2 - 1, ListItemType.Separator, useDataSource, null);
					}
					ListItemType listItemType = ((num2 % 2 == 0) ? ListItemType.Item : ListItemType.AlternatingItem);
					RepeaterItem repeaterItem = this.CreateItem(num2, listItemType, useDataSource, obj);
					this.itemsArray.Add(repeaterItem);
					num++;
					num2++;
				}
				if (this.footerTemplate != null)
				{
					this.CreateItem(-1, ListItemType.Footer, useDataSource, null);
				}
			}
			return num;
		}

		/// <summary>Returns the <see cref="P:System.Web.UI.DataSourceSelectArguments.Empty" /> value. </summary>
		/// <returns>The <see cref="P:System.Web.UI.DataSourceSelectArguments.Empty" /> value.</returns>
		// Token: 0x06003C26 RID: 15398 RVA: 0x00085805 File Offset: 0x00083A05
		protected virtual DataSourceSelectArguments CreateDataSourceSelectArguments()
		{
			return DataSourceSelectArguments.Empty;
		}

		// Token: 0x06003C27 RID: 15399 RVA: 0x000C2FD8 File Offset: 0x000C11D8
		private RepeaterItem CreateItem(int itemIndex, ListItemType itemType, bool dataBind, object dataItem)
		{
			RepeaterItem repeaterItem = this.CreateItem(itemIndex, itemType);
			RepeaterItemEventArgs e = new RepeaterItemEventArgs(repeaterItem);
			this.InitializeItem(repeaterItem);
			if (dataBind)
			{
				repeaterItem.DataItem = dataItem;
			}
			this.OnItemCreated(e);
			this.Controls.Add(repeaterItem);
			if (dataBind)
			{
				repeaterItem.DataBind();
				this.OnItemDataBound(e);
				repeaterItem.DataItem = null;
			}
			return repeaterItem;
		}

		/// <summary>Creates a <see cref="T:System.Web.UI.WebControls.RepeaterItem" /> object with the specified item type and location within the <see cref="T:System.Web.UI.WebControls.Repeater" /> control.</summary>
		/// <param name="itemIndex">The specified location within the <see cref="T:System.Web.UI.WebControls.Repeater" /> control to place the created item. </param>
		/// <param name="itemType">A <see cref="T:System.Web.UI.WebControls.ListItemType" /> that represents the specified type of the <see cref="T:System.Web.UI.WebControls.Repeater" /> item to create. </param>
		/// <returns>The new <see cref="T:System.Web.UI.WebControls.RepeaterItem" /> object.</returns>
		// Token: 0x06003C28 RID: 15400 RVA: 0x000C3032 File Offset: 0x000C1232
		protected virtual RepeaterItem CreateItem(int itemIndex, ListItemType itemType)
		{
			return new RepeaterItem(itemIndex, itemType);
		}

		/// <summary>Binds the <see cref="T:System.Web.UI.WebControls.Repeater" /> control and all its child controls to the specified data source.</summary>
		// Token: 0x06003C29 RID: 15401 RVA: 0x000C303B File Offset: 0x000C123B
		public override void DataBind()
		{
			if (this.IsDataBindingAutomatic && base.DesignMode && base.Site == null)
			{
				return;
			}
			this.RequiresDataBinding = false;
			this.OnDataBinding(EventArgs.Empty);
		}

		/// <summary>Verifies that the <see cref="T:System.Web.UI.WebControls.Repeater" /> control requires data binding and that a valid data source control is specified before calling the <see cref="M:System.Web.UI.WebControls.Repeater.DataBind" /> method.</summary>
		// Token: 0x06003C2A RID: 15402 RVA: 0x000C3068 File Offset: 0x000C1268
		protected void EnsureDataBound()
		{
			try
			{
				this._throwOnDataPropertyChange = true;
				if (this.RequiresDataBinding && this.IsDataBindingAutomatic)
				{
					this.DataBind();
				}
			}
			finally
			{
				this._throwOnDataPropertyChange = false;
			}
		}

		/// <summary>Returns an <see cref="T:System.Collections.IEnumerable" /> interface from the data source.</summary>
		/// <returns>An object implementing <see cref="T:System.Collections.IEnumerable" /> that represents the data from the data source.</returns>
		// Token: 0x06003C2B RID: 15403 RVA: 0x000C30AC File Offset: 0x000C12AC
		protected virtual IEnumerable GetData()
		{
			DataSourceView dataSourceView = this.ConnectToDataSourceView();
			if (dataSourceView != null)
			{
				bool flag = false;
				if (AppSettings.EnableAsyncModelBinding)
				{
					ModelDataSourceView modelDataSourceView = dataSourceView as ModelDataSourceView;
					flag = modelDataSourceView != null && modelDataSourceView.IsSelectMethodAsync;
				}
				if (!flag)
				{
					return dataSourceView.ExecuteSelect(this.SelectArguments);
				}
				this._asyncSelectPending = true;
				dataSourceView.Select(this.SelectArguments, new DataSourceViewSelectCallback(this.OnDataSourceViewSelectCallback));
			}
			return null;
		}

		/// <summary>Populates iteratively the specified <see cref="T:System.Web.UI.WebControls.RepeaterItem" /> with a sub-hierarchy of child controls.</summary>
		/// <param name="item">The control to be initialized from an inline template. </param>
		// Token: 0x06003C2C RID: 15404 RVA: 0x000C3114 File Offset: 0x000C1314
		protected virtual void InitializeItem(RepeaterItem item)
		{
			ITemplate template = null;
			switch (item.ItemType)
			{
			case ListItemType.Header:
				template = this.headerTemplate;
				goto IL_005B;
			case ListItemType.Footer:
				template = this.footerTemplate;
				goto IL_005B;
			case ListItemType.Item:
				break;
			case ListItemType.AlternatingItem:
				template = this.alternatingItemTemplate;
				if (template != null)
				{
					goto IL_005B;
				}
				break;
			case ListItemType.SelectedItem:
			case ListItemType.EditItem:
				goto IL_005B;
			case ListItemType.Separator:
				template = this.separatorTemplate;
				goto IL_005B;
			default:
				goto IL_005B;
			}
			template = this.itemTemplate;
			IL_005B:
			if (template != null)
			{
				template.InstantiateIn(item);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.Repeater.ItemCommand" /> event if the <paramref name="EventArgs" /> parameter is an instance of <see cref="T:System.Web.UI.WebControls.RepeaterCommandEventArgs" />.</summary>
		/// <param name="sender">The source of the event. </param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data. </param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="E:System.Web.UI.WebControls.Repeater.ItemCommand" /> was raised, otherwise <see langword="false" />.</returns>
		// Token: 0x06003C2D RID: 15405 RVA: 0x000C3188 File Offset: 0x000C1388
		protected override bool OnBubbleEvent(object sender, EventArgs e)
		{
			bool flag = false;
			if (e is RepeaterCommandEventArgs)
			{
				this.OnItemCommand((RepeaterCommandEventArgs)e);
				flag = true;
			}
			return flag;
		}

		/// <summary>Raises the <see langword="DataBinding" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data. </param>
		// Token: 0x06003C2E RID: 15406 RVA: 0x000C31AE File Offset: 0x000C13AE
		protected override void OnDataBinding(EventArgs e)
		{
			base.OnDataBinding(e);
			this.Controls.Clear();
			base.ClearChildViewState();
			this.CreateControlHierarchy(true);
			base.ChildControlsCreated = true;
		}

		/// <summary>Determines whether data binding is required.</summary>
		/// <exception cref="T:System.Web.HttpException">
		///         <see cref="M:System.Web.UI.WebControls.Repeater.OnDataPropertyChanged" /> is called during the data-binding phase of the control.</exception>
		// Token: 0x06003C2F RID: 15407 RVA: 0x000C31D6 File Offset: 0x000C13D6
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

		/// <summary>Sets the <see cref="P:System.Web.UI.WebControls.Repeater.RequiresDataBinding" /> property to <see langword="true" />.</summary>
		/// <param name="sender">The source of the event. </param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data. </param>
		// Token: 0x06003C30 RID: 15408 RVA: 0x000C3215 File Offset: 0x000C1415
		protected virtual void OnDataSourceViewChanged(object sender, EventArgs e)
		{
			this.RequiresDataBinding = true;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Init" /> event. </summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data. </param>
		// Token: 0x06003C31 RID: 15409 RVA: 0x000C3220 File Offset: 0x000C1420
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
			if (!base.DesignMode && !string.IsNullOrEmpty(this.ItemType))
			{
				DataBoundControlHelper.EnableDynamicData(this, this.ItemType);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.Repeater.ItemCommand" /> event.</summary>
		/// <param name="e">The <see cref="T:System.Web.UI.WebControls.RepeaterCommandEventArgs" /> object that contains the event data. </param>
		// Token: 0x06003C32 RID: 15410 RVA: 0x000C3290 File Offset: 0x000C1490
		protected virtual void OnItemCommand(RepeaterCommandEventArgs e)
		{
			RepeaterCommandEventHandler repeaterCommandEventHandler = (RepeaterCommandEventHandler)base.Events[Repeater.EventItemCommand];
			if (repeaterCommandEventHandler != null)
			{
				repeaterCommandEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.Repeater.ItemCreated" /> event.</summary>
		/// <param name="e">The <see cref="T:System.Web.UI.WebControls.RepeaterItemEventArgs" /> object that contains the event data. </param>
		// Token: 0x06003C33 RID: 15411 RVA: 0x000C32C0 File Offset: 0x000C14C0
		protected virtual void OnItemCreated(RepeaterItemEventArgs e)
		{
			RepeaterItemEventHandler repeaterItemEventHandler = (RepeaterItemEventHandler)base.Events[Repeater.EventItemCreated];
			if (repeaterItemEventHandler != null)
			{
				repeaterItemEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.Repeater.ItemDataBound" /> event.</summary>
		/// <param name="e">The <see cref="T:System.Web.UI.WebControls.RepeaterItemEventArgs" /> object that contains the event data. </param>
		// Token: 0x06003C34 RID: 15412 RVA: 0x000C32F0 File Offset: 0x000C14F0
		protected virtual void OnItemDataBound(RepeaterItemEventArgs e)
		{
			RepeaterItemEventHandler repeaterItemEventHandler = (RepeaterItemEventHandler)base.Events[Repeater.EventItemDataBound];
			if (repeaterItemEventHandler != null)
			{
				repeaterItemEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Load" /> event and performs other initialization. </summary>
		/// <param name="e">The <see cref="T:System.Web.UI.WebControls.RepeaterItemEventArgs" /> object that contains the event data. </param>
		// Token: 0x06003C35 RID: 15413 RVA: 0x000C3320 File Offset: 0x000C1520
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

		// Token: 0x06003C36 RID: 15414 RVA: 0x000C338C File Offset: 0x000C158C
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
				this._pagePreLoadFired = true;
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">The <see cref="T:System.Web.UI.WebControls.RepeaterItemEventArgs" /> object contains the event data. </param>
		// Token: 0x06003C37 RID: 15415 RVA: 0x000C3408 File Offset: 0x000C1608
		protected internal override void OnPreRender(EventArgs e)
		{
			this.EnsureDataBound();
			base.OnPreRender(e);
		}

		/// <summary>Restores view-state information from a previous page request that was saved using the <see cref="M:System.Web.UI.WebControls.Repeater.SaveViewState" /> method.</summary>
		/// <param name="savedState">An object that represents the control state to restore.</param>
		// Token: 0x06003C38 RID: 15416 RVA: 0x000C3418 File Offset: 0x000C1618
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
		// Token: 0x06003C39 RID: 15417 RVA: 0x000C346C File Offset: 0x000C166C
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

		/// <summary>Causes tracking of view-state changes to the control so they can be stored in the control's <see cref="T:System.Web.UI.StateBag" /> object.</summary>
		// Token: 0x06003C3A RID: 15418 RVA: 0x000C34BB File Offset: 0x000C16BB
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this.IsUsingModelBinders)
			{
				((IStateManager)this.ModelDataSource).TrackViewState();
			}
		}

		// Token: 0x04002354 RID: 9044
		private static readonly object EventItemCreated = new object();

		// Token: 0x04002355 RID: 9045
		private static readonly object EventItemDataBound = new object();

		// Token: 0x04002356 RID: 9046
		private static readonly object EventItemCommand = new object();

		// Token: 0x04002357 RID: 9047
		private static readonly object EventCreatingModelDataSource = new object();

		// Token: 0x04002358 RID: 9048
		private static readonly object EventCallingDataMethods = new object();

		// Token: 0x04002359 RID: 9049
		internal const string ItemCountViewStateKey = "_!ItemCount";

		// Token: 0x0400235A RID: 9050
		private object dataSource;

		// Token: 0x0400235B RID: 9051
		private ITemplate headerTemplate;

		// Token: 0x0400235C RID: 9052
		private ITemplate footerTemplate;

		// Token: 0x0400235D RID: 9053
		private ITemplate itemTemplate;

		// Token: 0x0400235E RID: 9054
		private ITemplate alternatingItemTemplate;

		// Token: 0x0400235F RID: 9055
		private ITemplate separatorTemplate;

		// Token: 0x04002360 RID: 9056
		private ArrayList itemsArray;

		// Token: 0x04002361 RID: 9057
		private RepeaterItemCollection itemsCollection;

		// Token: 0x04002362 RID: 9058
		private bool _requiresDataBinding;

		// Token: 0x04002363 RID: 9059
		private bool _inited;

		// Token: 0x04002364 RID: 9060
		private bool _throwOnDataPropertyChange;

		// Token: 0x04002365 RID: 9061
		private DataSourceView _currentView;

		// Token: 0x04002366 RID: 9062
		private bool _currentViewIsFromDataSourceID;

		// Token: 0x04002367 RID: 9063
		private bool _currentViewValid;

		// Token: 0x04002368 RID: 9064
		private DataSourceSelectArguments _arguments;

		// Token: 0x04002369 RID: 9065
		private bool _pagePreLoadFired;

		// Token: 0x0400236A RID: 9066
		private string _itemType;

		// Token: 0x0400236B RID: 9067
		private string _selectMethod;

		// Token: 0x0400236C RID: 9068
		private ModelDataSource _modelDataSource;

		// Token: 0x0400236D RID: 9069
		private bool _asyncSelectPending;
	}
}
