using System;
using System.ComponentModel.Design;
using System.Design;
using System.Security.Permissions;

namespace System.Web.UI.Design
{
	/// <summary>Provides design-time support in a design host for the <see cref="T:System.Web.UI.DataSourceControl" /> class.</summary>
	// Token: 0x0200002C RID: 44
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class DataSourceDesigner : ControlDesigner, IDataSourceDesigner
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000159 RID: 345 RVA: 0x0000C470 File Offset: 0x0000A670
		// (remove) Token: 0x0600015A RID: 346 RVA: 0x0000C4A8 File Offset: 0x0000A6A8
		private event EventHandler _dataSourceChangedEvent;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600015B RID: 347 RVA: 0x0000C4E0 File Offset: 0x0000A6E0
		// (remove) Token: 0x0600015C RID: 348 RVA: 0x0000C518 File Offset: 0x0000A718
		private event EventHandler _schemaRefreshedEvent;

		/// <summary>Gets a list of items that are used to create an action list menu at design time.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.Design.DesignerActionListCollection" /> object containing the action list items for the control designer.</returns>
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600015D RID: 349 RVA: 0x0000C550 File Offset: 0x0000A750
		public override DesignerActionListCollection ActionLists
		{
			get
			{
				DesignerActionListCollection designerActionListCollection = new DesignerActionListCollection();
				designerActionListCollection.AddRange(base.ActionLists);
				designerActionListCollection.Add(new DataSourceDesigner.DataSourceDesignerActionList(this));
				return designerActionListCollection;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="M:System.Web.UI.Design.DataSourceDesigner.Configure" /> method can be called.</summary>
		/// <returns>
		///   <see langword="true" /> if <see cref="M:System.Web.UI.Design.DataSourceDesigner.Configure" /> can be called; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600015E RID: 350 RVA: 0x0000445B File Offset: 0x0000265B
		public virtual bool CanConfigure
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="M:System.Web.UI.Design.DataSourceDesigner.RefreshSchema(System.Boolean)" /> method can be called.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="M:System.Web.UI.Design.DataSourceDesigner.RefreshSchema(System.Boolean)" /> can be called; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600015F RID: 351 RVA: 0x0000445B File Offset: 0x0000265B
		public virtual bool CanRefreshSchema
		{
			get
			{
				return false;
			}
		}

		/// <summary>Occurs when any property of the associated data source changes.</summary>
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000160 RID: 352 RVA: 0x0000C57D File Offset: 0x0000A77D
		// (remove) Token: 0x06000161 RID: 353 RVA: 0x0000C586 File Offset: 0x0000A786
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
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000162 RID: 354 RVA: 0x0000C58F File Offset: 0x0000A78F
		// (remove) Token: 0x06000163 RID: 355 RVA: 0x0000C598 File Offset: 0x0000A798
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

		/// <summary>Gets a value indicating whether the <see cref="E:System.Web.UI.Design.DataSourceDesigner.DataSourceChanged" /> event or the <see cref="M:System.Web.UI.Design.DataSourceDesigner.RefreshSchema(System.Boolean)" /> method occurs.</summary>
		/// <returns>
		///   <see langword="true" /> if events are being suppressed; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000164 RID: 356 RVA: 0x0000C5A1 File Offset: 0x0000A7A1
		protected bool SuppressingDataSourceEvents
		{
			get
			{
				return this._suppressEventsCount > 0;
			}
		}

		/// <summary>Launches the data source configuration utility in the design host.</summary>
		/// <exception cref="T:System.NotSupportedException">An attempt was made to invoke this method in the base class.</exception>
		// Token: 0x06000165 RID: 357 RVA: 0x0000C5AC File Offset: 0x0000A7AC
		public virtual void Configure()
		{
			throw new NotSupportedException();
		}

		/// <summary>Retrieves the HTML markup for displaying the associated data source control at design time.</summary>
		/// <returns>The markup for the design-time display.</returns>
		// Token: 0x06000166 RID: 358 RVA: 0x0000C5B3 File Offset: 0x0000A7B3
		public override string GetDesignTimeHtml()
		{
			return base.CreatePlaceHolderDesignTimeHtml();
		}

		/// <summary>Retrieves a <see cref="T:System.Web.UI.Design.DesignerDataSourceView" /> object that is identified by the view name.</summary>
		/// <param name="viewName">The name of the view.</param>
		/// <returns>This implementation always returns <see langword="null" />.</returns>
		// Token: 0x06000167 RID: 359 RVA: 0x00003598 File Offset: 0x00001798
		public virtual DesignerDataSourceView GetView(string viewName)
		{
			return null;
		}

		/// <summary>Returns an array of the view names that are available in this data source.</summary>
		/// <returns>An array of view names.</returns>
		// Token: 0x06000168 RID: 360 RVA: 0x0000C5BB File Offset: 0x0000A7BB
		public virtual string[] GetViewNames()
		{
			return new string[0];
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Design.DataSourceDesigner.DataSourceChanged" /> event when the properties of the data source have changed and the <see cref="P:System.Web.UI.Design.DataSourceDesigner.SuppressingDataSourceEvents" /> value is <see langword="false" />.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object provided by the calling object.</param>
		// Token: 0x06000169 RID: 361 RVA: 0x0000C5C3 File Offset: 0x0000A7C3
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

		/// <summary>Raises the <see cref="E:System.Web.UI.Design.DataSourceDesigner.SchemaRefreshed" /> event when the schema of the data source has changed and the <see cref="P:System.Web.UI.Design.DataSourceDesigner.SuppressingDataSourceEvents" /> value is <see langword="false" />.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object.</param>
		// Token: 0x0600016A RID: 362 RVA: 0x0000C5F1 File Offset: 0x0000A7F1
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

		/// <summary>Refreshes the schema from the data source, while optionally suppressing events.</summary>
		/// <param name="preferSilent">
		///   <see langword="true" /> to allow events when refreshing the schema; <see langword="false" /> to disable the <see cref="E:System.Web.UI.Design.DataSourceDesigner.DataSourceChanged" /> and <see cref="E:System.Web.UI.Design.DataSourceDesigner.SchemaRefreshed" /> events when refreshing the schema.</param>
		/// <exception cref="T:System.NotSupportedException">An attempt was made to invoke this method in the base class.</exception>
		// Token: 0x0600016B RID: 363 RVA: 0x0000C5AC File Offset: 0x0000A7AC
		public virtual void RefreshSchema(bool preferSilent)
		{
			throw new NotSupportedException();
		}

		/// <summary>Restores data source events after the data source events have been suppressed.</summary>
		/// <exception cref="T:System.InvalidOperationException">An attempt was made to invoke this method in the base class.</exception>
		// Token: 0x0600016C RID: 364 RVA: 0x0000C620 File Offset: 0x0000A820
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

		/// <summary>Postpones all data source events until after the <see cref="M:System.Web.UI.Design.DataSourceDesigner.ResumeDataSourceEvents" /> method is called.</summary>
		// Token: 0x0600016D RID: 365 RVA: 0x0000C681 File Offset: 0x0000A881
		public virtual void SuppressDataSourceEvents()
		{
			this._suppressEventsCount++;
		}

		/// <summary>Provides a value that indicates whether two schemas are equal.</summary>
		/// <param name="schema1">The first schema to compare (derived from the <see cref="T:System.Web.UI.Design.IDataSourceSchema" />).</param>
		/// <param name="schema2">The second schema to compare.</param>
		/// <returns>
		///   <see langword="true" /> if both schemas are equivalent; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600016E RID: 366 RVA: 0x0000C694 File Offset: 0x0000A894
		public static bool SchemasEquivalent(IDataSourceSchema schema1, IDataSourceSchema schema2)
		{
			if ((schema1 == null) ^ (schema2 == null))
			{
				return false;
			}
			if (schema1 == null && schema2 == null)
			{
				return true;
			}
			IDataSourceViewSchema[] views = schema1.GetViews();
			IDataSourceViewSchema[] views2 = schema2.GetViews();
			if ((views == null) ^ (views2 == null))
			{
				return false;
			}
			if (views == null && views2 == null)
			{
				return true;
			}
			int num = views.Length;
			int num2 = views2.Length;
			if (num != num2)
			{
				return false;
			}
			foreach (IDataSourceViewSchema dataSourceViewSchema in views)
			{
				bool flag = false;
				string name = dataSourceViewSchema.Name;
				foreach (IDataSourceViewSchema dataSourceViewSchema2 in views2)
				{
					if (name == dataSourceViewSchema2.Name && DataSourceDesigner.ViewSchemasEquivalent(dataSourceViewSchema, dataSourceViewSchema2))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>Provides a value that determines whether two schema views are equal.</summary>
		/// <param name="viewSchema1">The first view to compare (derived from the <see cref="T:System.Web.UI.Design.IDataSourceViewSchema" />).</param>
		/// <param name="viewSchema2">The second view to compare.</param>
		/// <returns>
		///   <see langword="true" /> if both views are equivalent; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600016F RID: 367 RVA: 0x0000C754 File Offset: 0x0000A954
		public static bool ViewSchemasEquivalent(IDataSourceViewSchema viewSchema1, IDataSourceViewSchema viewSchema2)
		{
			if ((viewSchema1 == null) ^ (viewSchema2 == null))
			{
				return false;
			}
			if (viewSchema1 == null && viewSchema2 == null)
			{
				return true;
			}
			IDataSourceFieldSchema[] fields = viewSchema1.GetFields();
			IDataSourceFieldSchema[] fields2 = viewSchema2.GetFields();
			if ((fields == null) ^ (fields2 == null))
			{
				return false;
			}
			if (fields == null && fields2 == null)
			{
				return true;
			}
			int num = fields.Length;
			int num2 = fields2.Length;
			if (num != num2)
			{
				return false;
			}
			foreach (IDataSourceFieldSchema dataSourceFieldSchema in fields)
			{
				bool flag = false;
				string name = dataSourceFieldSchema.Name;
				Type dataType = dataSourceFieldSchema.DataType;
				foreach (IDataSourceFieldSchema dataSourceFieldSchema2 in fields2)
				{
					if (name == dataSourceFieldSchema2.Name && dataType == dataSourceFieldSchema2.DataType)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04000115 RID: 277
		private int _suppressEventsCount;

		// Token: 0x04000116 RID: 278
		private bool _raiseDataSourceChangedEvent;

		// Token: 0x04000117 RID: 279
		private bool _raiseSchemaRefreshedEvent;

		// Token: 0x020003AE RID: 942
		private class DataSourceDesignerActionList : DesignerActionList
		{
			// Token: 0x060025F3 RID: 9715 RVA: 0x000EC3D3 File Offset: 0x000EA5D3
			public DataSourceDesignerActionList(DataSourceDesigner parent)
				: base(parent.Component)
			{
				this._parent = parent;
			}

			// Token: 0x170007FC RID: 2044
			// (get) Token: 0x060025F4 RID: 9716 RVA: 0x00003B0F File Offset: 0x00001D0F
			// (set) Token: 0x060025F5 RID: 9717 RVA: 0x00003937 File Offset: 0x00001B37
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

			// Token: 0x060025F6 RID: 9718 RVA: 0x000EC3E8 File Offset: 0x000EA5E8
			public void Configure()
			{
				this._parent.Configure();
			}

			// Token: 0x060025F7 RID: 9719 RVA: 0x000EC3F5 File Offset: 0x000EA5F5
			public void RefreshSchema()
			{
				this._parent.RefreshSchema(false);
			}

			// Token: 0x060025F8 RID: 9720 RVA: 0x000EC404 File Offset: 0x000EA604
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

			// Token: 0x04001BA8 RID: 7080
			private DataSourceDesigner _parent;
		}
	}
}
