using System;
using System.Collections;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a design-time view of data for the <see cref="T:System.Web.UI.WebControls.SiteMapDataSource" /> and <see cref="T:System.Web.UI.Design.WebControls.SiteMapDataSourceDesigner" /> classes.</summary>
	// Token: 0x02000102 RID: 258
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class SiteMapDesignerDataSourceView : DesignerDataSourceView
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.UI.Design.WebControls.SiteMapDesignerDataSourceView" /> class using the provided <see cref="T:System.Web.UI.Design.WebControls.SiteMapDataSourceDesigner" /> object and view name.</summary>
		/// <param name="owner">The parent <see cref="T:System.Web.UI.Design.WebControls.SiteMapDataSourceDesigner" />.</param>
		/// <param name="viewName">The name of the view for which the data source provides data.</param>
		// Token: 0x06000926 RID: 2342 RVA: 0x00034CBA File Offset: 0x00032EBA
		public SiteMapDesignerDataSourceView(SiteMapDataSourceDesigner owner, string viewName)
			: base(owner, viewName)
		{
			this._owner = owner;
			this._siteMapDataSource = (SiteMapDataSource)this._owner.Component;
		}

		/// <summary>Gets a schema that describes the data that is represented by this <see cref="T:System.Web.UI.Design.WebControls.SiteMapDesignerDataSourceView" /> object.</summary>
		/// <returns>An <see cref="T:System.Web.UI.Design.IDataSourceViewSchema" /> or an object that derives from <see cref="T:System.Web.UI.Design.IDataSourceViewSchema" />.</returns>
		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x00034CE1 File Offset: 0x00032EE1
		public override IDataSourceViewSchema Schema
		{
			get
			{
				return SiteMapDesignerDataSourceView._siteMapViewSchema;
			}
		}

		/// <summary>Generates design-time data that matches the schema of the associated data source control using the provided number of rows and returns a Boolean value indicating whether the data is sample or real data.</summary>
		/// <param name="minimumRows">The minimum number of rows to retrieve or create.</param>
		/// <param name="isSampleData">
		///   <see langword="true" /> to indicate sample data; <see langword="false" /> to indicate real data.</param>
		/// <returns>Design-time data that matches the schema of the associated data source control.</returns>
		// Token: 0x06000928 RID: 2344 RVA: 0x00034CE8 File Offset: 0x00032EE8
		public override IEnumerable GetDesignTimeData(int minimumRows, out bool isSampleData)
		{
			string text = null;
			string text2 = null;
			SiteMapNodeCollection siteMapNodeCollection = null;
			text = this._siteMapDataSource.SiteMapProvider;
			text2 = this._siteMapDataSource.StartingNodeUrl;
			this._siteMapDataSource.Provider = this._owner.DesignTimeSiteMapProvider;
			try
			{
				this._siteMapDataSource.StartingNodeUrl = null;
				siteMapNodeCollection = ((SiteMapDataSourceView)((IDataSource)this._siteMapDataSource).GetView(base.Name)).Select(DataSourceSelectArguments.Empty) as SiteMapNodeCollection;
				isSampleData = false;
			}
			finally
			{
				this._siteMapDataSource.StartingNodeUrl = text2;
				this._siteMapDataSource.SiteMapProvider = text;
			}
			if (siteMapNodeCollection != null && siteMapNodeCollection.Count == 0)
			{
				isSampleData = true;
				return DesignTimeData.GetDesignTimeDataSource(DesignTimeData.CreateDummyDataBoundDataTable(), minimumRows);
			}
			return siteMapNodeCollection;
		}

		// Token: 0x04000559 RID: 1369
		private static readonly SiteMapDataSourceDesigner.SiteMapDataSourceViewSchema _siteMapViewSchema = new SiteMapDataSourceDesigner.SiteMapDataSourceViewSchema();

		// Token: 0x0400055A RID: 1370
		private SiteMapDataSourceDesigner _owner;

		// Token: 0x0400055B RID: 1371
		private SiteMapDataSource _siteMapDataSource;
	}
}
