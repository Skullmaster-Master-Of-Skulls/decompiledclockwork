using System;
using System.ComponentModel.Design;
using System.Design;
using System.Security.Permissions;

namespace System.Web.UI.Design
{
	/// <summary>Provides design-time support in a visual designer for the <see cref="T:System.Web.UI.HierarchicalDataSourceControl" /> control.</summary>
	// Token: 0x02000043 RID: 67
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class HierarchicalDataSourceDesigner : ControlDesigner, IHierarchicalDataSourceDesigner
	{
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600023F RID: 575 RVA: 0x0000F40C File Offset: 0x0000D60C
		// (remove) Token: 0x06000240 RID: 576 RVA: 0x0000F444 File Offset: 0x0000D644
		private event EventHandler _dataSourceChangedEvent;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000241 RID: 577 RVA: 0x0000F47C File Offset: 0x0000D67C
		// (remove) Token: 0x06000242 RID: 578 RVA: 0x0000F4B4 File Offset: 0x0000D6B4
		private event EventHandler _schemaRefreshedEvent;

		/// <summary>Gets the action list collection for the control designer.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.Design.DesignerActionListCollection" /> object that contains the <see cref="T:System.ComponentModel.Design.DesignerActionList" /> items for the control designer.</returns>
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000243 RID: 579 RVA: 0x0000F4EC File Offset: 0x0000D6EC
		public override DesignerActionListCollection ActionLists
		{
			get
			{
				DesignerActionListCollection designerActionListCollection = new DesignerActionListCollection();
				designerActionListCollection.AddRange(base.ActionLists);
				designerActionListCollection.Add(new HierarchicalDataSourceDesigner.HierarchicalDataSourceDesignerActionList(this));
				return designerActionListCollection;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="M:System.Web.UI.Design.IHierarchicalDataSourceDesigner.Configure" /> method can be called.</summary>
		/// <returns>This implementation always returns <see langword="false" />.</returns>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000445B File Offset: 0x0000265B
		public virtual bool CanConfigure
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="M:System.Web.UI.Design.IHierarchicalDataSourceDesigner.RefreshSchema(System.Boolean)" /> method can be called.</summary>
		/// <returns>This implementation always returns <see langword="false" />.</returns>
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000245 RID: 581 RVA: 0x0000445B File Offset: 0x0000265B
		public virtual bool CanRefreshSchema
		{
			get
			{
				return false;
			}
		}

		/// <summary>Occurs when any property of the associated data source changes.</summary>
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000246 RID: 582 RVA: 0x0000F519 File Offset: 0x0000D719
		// (remove) Token: 0x06000247 RID: 583 RVA: 0x0000F522 File Offset: 0x0000D722
		public event EventHandler DataSourceChanged
		{
			add
			{
				this._dataSourceChangedEvent += value;
			}
			remove
			{
				this._dataSourceChangedEvent -= value;
			}
		}

		/// <summary>Occurs after the schema has been refreshed.</summary>
		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000248 RID: 584 RVA: 0x0000F52B File Offset: 0x0000D72B
		// (remove) Token: 0x06000249 RID: 585 RVA: 0x0000F534 File Offset: 0x0000D734
		public event EventHandler SchemaRefreshed
		{
			add
			{
				this._schemaRefreshedEvent += value;
			}
			remove
			{
				this._schemaRefreshedEvent -= value;
			}
		}

		/// <summary>Indicates whether data source events have been disabled.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="E:System.Web.UI.Design.HierarchicalDataSourceDesigner.DataSourceChanged" /> or <see cref="E:System.Web.UI.Design.HierarchicalDataSourceDesigner.SchemaRefreshed" /> event has been disabled; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0000F53D File Offset: 0x0000D73D
		protected bool SuppressingDataSourceEvents
		{
			get
			{
				return this._suppressEventsCount > 0;
			}
		}

		/// <summary>Launches the configuration wizard for the underlying data source.</summary>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x0600024B RID: 587 RVA: 0x0000C5AC File Offset: 0x0000A7AC
		public virtual void Configure()
		{
			throw new NotSupportedException();
		}

		/// <summary>Gets the HTML markup that is used to represent the control at design time.</summary>
		/// <returns>The HTML markup used to represent the control at design time.</returns>
		// Token: 0x0600024C RID: 588 RVA: 0x0000C5B3 File Offset: 0x0000A7B3
		public override string GetDesignTimeHtml()
		{
			return base.CreatePlaceHolderDesignTimeHtml();
		}

		/// <summary>Gets the named data source view associated with the data source control.</summary>
		/// <param name="viewPath">The unique path to the block of data to use in creating the view.</param>
		/// <returns>A <see cref="T:System.Web.UI.Design.DesignerHierarchicalDataSourceView" /> object.</returns>
		// Token: 0x0600024D RID: 589 RVA: 0x00003598 File Offset: 0x00001798
		public virtual DesignerHierarchicalDataSourceView GetView(string viewPath)
		{
			return null;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Design.HierarchicalDataSourceDesigner.DataSourceChanged" /> event when the properties of the data source have changed and the <see cref="P:System.Web.UI.Design.HierarchicalDataSourceDesigner.SuppressingDataSourceEvents" /> property value is <see langword="false" />.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object provided by the calling object.</param>
		// Token: 0x0600024E RID: 590 RVA: 0x0000F548 File Offset: 0x0000D748
		protected virtual void OnDataSourceChanged(EventArgs e)
		{
			if (this.SuppressingDataSourceEvents)
			{
				this._raiseDataSourceChangedEvent = true;
				return;
			}
			if (this._dataSourceChangedEvent != null)
			{
				this._dataSourceChangedEvent(this, e);
			}
			this._raiseDataSourceChangedEvent = false;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Design.HierarchicalDataSourceDesigner.SchemaRefreshed" /> event when the schema of the data source has changed and the <see cref="P:System.Web.UI.Design.HierarchicalDataSourceDesigner.SuppressingDataSourceEvents" /> property value is <see langword="false" />.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object.</param>
		// Token: 0x0600024F RID: 591 RVA: 0x0000F576 File Offset: 0x0000D776
		protected virtual void OnSchemaRefreshed(EventArgs e)
		{
			if (this.SuppressingDataSourceEvents)
			{
				this._raiseSchemaRefreshedEvent = true;
				return;
			}
			if (this._schemaRefreshedEvent != null)
			{
				this._schemaRefreshedEvent(this, e);
			}
			this._raiseSchemaRefreshedEvent = false;
		}

		/// <summary>Refreshes the schema of the data.</summary>
		/// <param name="preferSilent">This parameter is not used in this implementation. However, it should be supported in derived classes.</param>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06000250 RID: 592 RVA: 0x0000C5AC File Offset: 0x0000A7AC
		public virtual void RefreshSchema(bool preferSilent)
		{
			throw new NotSupportedException();
		}

		/// <summary>Restores data source events after they have been suppressed.</summary>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.UI.Design.HierarchicalDataSourceDesigner.SuppressingDataSourceEvents" /> property is <see langword="false" />.</exception>
		// Token: 0x06000251 RID: 593 RVA: 0x0000F5A4 File Offset: 0x0000D7A4
		public virtual void ResumeDataSourceEvents()
		{
			if (this._suppressEventsCount == 0)
			{
				throw new InvalidOperationException(SR.GetString("DataSource_CannotResumeEvents"));
			}
			this._suppressEventsCount--;
			if (this._suppressEventsCount == 0)
			{
				if (this._raiseDataSourceChangedEvent)
				{
					this.OnDataSourceChanged(EventArgs.Empty);
				}
				if (this._raiseSchemaRefreshedEvent)
				{
					this.OnSchemaRefreshed(EventArgs.Empty);
				}
			}
		}

		/// <summary>Postpones all data source events until after the <see cref="M:System.Web.UI.Design.HierarchicalDataSourceDesigner.ResumeDataSourceEvents" /> method is called.</summary>
		// Token: 0x06000252 RID: 594 RVA: 0x0000F605 File Offset: 0x0000D805
		public virtual void SuppressDataSourceEvents()
		{
			this._suppressEventsCount++;
		}

		// Token: 0x0400015C RID: 348
		private int _suppressEventsCount;

		// Token: 0x0400015D RID: 349
		private bool _raiseDataSourceChangedEvent;

		// Token: 0x0400015E RID: 350
		private bool _raiseSchemaRefreshedEvent;

		// Token: 0x020003B3 RID: 947
		private class HierarchicalDataSourceDesignerActionList : DesignerActionList
		{
			// Token: 0x06002609 RID: 9737 RVA: 0x000EC5C6 File Offset: 0x000EA7C6
			public HierarchicalDataSourceDesignerActionList(HierarchicalDataSourceDesigner parent)
				: base(parent.Component)
			{
				this._parent = parent;
			}

			// Token: 0x17000803 RID: 2051
			// (get) Token: 0x0600260A RID: 9738 RVA: 0x00003B0F File Offset: 0x00001D0F
			// (set) Token: 0x0600260B RID: 9739 RVA: 0x00003937 File Offset: 0x00001B37
			public override bool AutoShow
			{
				get
				{
					return true;
				}
				set
				{
				}
			}

			// Token: 0x0600260C RID: 9740 RVA: 0x000EC5DB File Offset: 0x000EA7DB
			public void Configure()
			{
				this._parent.Configure();
			}

			// Token: 0x0600260D RID: 9741 RVA: 0x000EC5E8 File Offset: 0x000EA7E8
			public void RefreshSchema()
			{
				this._parent.RefreshSchema(false);
			}

			// Token: 0x0600260E RID: 9742 RVA: 0x000EC5F8 File Offset: 0x000EA7F8
			public override DesignerActionItemCollection GetSortedActionItems()
			{
				DesignerActionItemCollection designerActionItemCollection = new DesignerActionItemCollection();
				if (this._parent.CanConfigure)
				{
					designerActionItemCollection.Add(new DesignerActionMethodItem(this, "Configure", SR.GetString("DataSourceDesigner_ConfigureDataSourceVerb"), SR.GetString("DataSourceDesigner_DataActionGroup"), SR.GetString("DataSourceDesigner_ConfigureDataSourceVerbDesc"), true)
					{
						AllowAssociate = true
					});
				}
				if (this._parent.CanRefreshSchema)
				{
					designerActionItemCollection.Add(new DesignerActionMethodItem(this, "RefreshSchema", SR.GetString("DataSourceDesigner_RefreshSchemaVerb"), SR.GetString("DataSourceDesigner_DataActionGroup"), SR.GetString("DataSourceDesigner_RefreshSchemaVerbDesc"), false)
					{
						AllowAssociate = true
					});
				}
				return designerActionItemCollection;
			}

			// Token: 0x04001BAE RID: 7086
			private HierarchicalDataSourceDesigner _parent;
		}
	}
}
