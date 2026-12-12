using System;
using System.Collections;
using System.Data;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a design-time view of data for the <see cref="T:System.Web.UI.Design.WebControls.SqlDataSourceDesigner" /> class.</summary>
	// Token: 0x02000120 RID: 288
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class SqlDesignerDataSourceView : DesignerDataSourceView
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.UI.Design.WebControls.SqlDesignerDataSourceView" /> class using the provided data source designer and name of the view.</summary>
		/// <param name="owner">The parent <see cref="T:System.Web.UI.Design.WebControls.SqlDataSourceDesigner" />.</param>
		/// <param name="viewName">The name of the view in the data source.</param>
		// Token: 0x06000A89 RID: 2697 RVA: 0x0004322F File Offset: 0x0004142F
		public SqlDesignerDataSourceView(SqlDataSourceDesigner owner, string viewName)
			: base(owner, viewName)
		{
			this._owner = owner;
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.DataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.DataSourceControl" /> object supports the <see cref="M:System.Web.UI.DataSourceView.ExecuteDelete(System.Collections.IDictionary,System.Collections.IDictionary)" /> method.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="M:System.Web.UI.DataSourceView.ExecuteDelete(System.Collections.IDictionary,System.Collections.IDictionary)" /> method is supported; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000A8A RID: 2698 RVA: 0x00043240 File Offset: 0x00041440
		public override bool CanDelete
		{
			get
			{
				return this._owner.SqlDataSource.DeleteCommand.Length > 0;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.DataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.DataSourceControl" /> object supports the <see cref="M:System.Web.UI.DataSourceView.ExecuteInsert(System.Collections.IDictionary)" /> method.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="M:System.Web.UI.DataSourceView.ExecuteInsert(System.Collections.IDictionary)" /> method is supported; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x0004325A File Offset: 0x0004145A
		public override bool CanInsert
		{
			get
			{
				return this._owner.SqlDataSource.InsertCommand.Length > 0;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.DataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.DataSourceControl" /> object supports paging through the data that is retrieved by the <see cref="M:System.Web.UI.DataSourceView.ExecuteSelect(System.Web.UI.DataSourceSelectArguments)" /> method.</summary>
		/// <returns>
		///   <see langword="true" /> if paging through the data retrieved by the <see cref="M:System.Web.UI.DataSourceView.ExecuteSelect(System.Web.UI.DataSourceSelectArguments)" /> method is supported; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000A8C RID: 2700 RVA: 0x0000445B File Offset: 0x0000265B
		public override bool CanPage
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.DataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.DataSourceControl" /> object supports retrieving the total number of data rows instead of the data itself.</summary>
		/// <returns>
		///   <see langword="true" /> if retrieving the total number of data rows is supported; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x0000445B File Offset: 0x0000265B
		public override bool CanRetrieveTotalRowCount
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.DataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.DataSourceControl" /> object supports a sorted view on the underlying data source.</summary>
		/// <returns>
		///   <see langword="true" /> if a sorted view on the underlying data source is supported; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000A8E RID: 2702 RVA: 0x00043274 File Offset: 0x00041474
		public override bool CanSort
		{
			get
			{
				return this._owner.SqlDataSource.DataSourceMode == SqlDataSourceMode.DataSet || this._owner.SqlDataSource.SortParameterName.Length > 0;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.UI.DataSourceView" /> object that is associated with the current <see cref="T:System.Web.UI.DataSourceControl" /> object supports the <see cref="M:System.Web.UI.DataSourceView.ExecuteUpdate(System.Collections.IDictionary,System.Collections.IDictionary,System.Collections.IDictionary)" /> method.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="M:System.Web.UI.DataSourceView.ExecuteUpdate(System.Collections.IDictionary,System.Collections.IDictionary,System.Collections.IDictionary)" /> method is supported; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000A8F RID: 2703 RVA: 0x000432A3 File Offset: 0x000414A3
		public override bool CanUpdate
		{
			get
			{
				return this._owner.SqlDataSource.UpdateCommand.Length > 0;
			}
		}

		/// <summary>Gets a schema that describes the data source view that is represented by this view object.</summary>
		/// <returns>An <see cref="T:System.Web.UI.Design.IDataSourceViewSchema" /> object.</returns>
		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000A90 RID: 2704 RVA: 0x000432C0 File Offset: 0x000414C0
		public override IDataSourceViewSchema Schema
		{
			get
			{
				DataTable dataTable = this._owner.LoadSchema();
				if (dataTable == null)
				{
					return null;
				}
				return new DataSetViewSchema(dataTable);
			}
		}

		/// <summary>Generates design-time data that matches the schema of the associated data source control using the provided number of rows and returns a value indicating whether the data is sample or real data.</summary>
		/// <param name="minimumRows">The minimum number of rows to return.</param>
		/// <param name="isSampleData">
		///   <see langword="true" /> to indicate that the returned data is sample data; <see langword="false" /> to indicate that the returned data is live data.</param>
		/// <returns>A <see cref="T:System.Web.UI.DataSourceView" /> object containing data to display at design time.</returns>
		// Token: 0x06000A91 RID: 2705 RVA: 0x000432E4 File Offset: 0x000414E4
		public override IEnumerable GetDesignTimeData(int minimumRows, out bool isSampleData)
		{
			DataTable dataTable = this._owner.LoadSchema();
			if (dataTable != null)
			{
				isSampleData = true;
				return DesignTimeData.GetDesignTimeDataSource(DesignTimeData.CreateSampleDataTable(new DataView(dataTable), true), minimumRows);
			}
			return base.GetDesignTimeData(minimumRows, out isSampleData);
		}

		// Token: 0x0400065B RID: 1627
		private SqlDataSourceDesigner _owner;
	}
}
