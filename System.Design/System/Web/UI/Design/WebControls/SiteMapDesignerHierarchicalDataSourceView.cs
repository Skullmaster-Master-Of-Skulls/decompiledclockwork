using System;
using System.Security.Permissions;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a design-time view of hierarchical data for the <see cref="T:System.Web.SiteMap" /> class.</summary>
	// Token: 0x02000103 RID: 259
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class SiteMapDesignerHierarchicalDataSourceView : DesignerHierarchicalDataSourceView
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.WebControls.SiteMapDesignerHierarchicalDataSourceView" /> class.</summary>
		/// <param name="owner">The <see cref="T:System.Web.UI.Design.WebControls.SiteMapDataSourceDesigner" /> that is the designer for the associated <see cref="T:System.Web.UI.WebControls.SiteMapDataSource" />.</param>
		/// <param name="viewPath">An XPath query that defines the block of data to use for the view.</param>
		// Token: 0x0600092A RID: 2346 RVA: 0x00034DB0 File Offset: 0x00032FB0
		public SiteMapDesignerHierarchicalDataSourceView(SiteMapDataSourceDesigner owner, string viewPath)
			: base(owner, viewPath)
		{
			this._owner = owner;
		}

		/// <summary>Gets a schema that describes the data source view that is represented by this view object.</summary>
		/// <returns>A schema that describes the data source view that is represented by this view object.</returns>
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x00034DC1 File Offset: 0x00032FC1
		public override IDataSourceSchema Schema
		{
			get
			{
				return SiteMapDataSourceDesigner.SiteMapHierarchicalSchema;
			}
		}

		/// <summary>Generates design-time data that matches the schema of the associated data source control and returns a value indicating whether the data is sample data or real data.</summary>
		/// <param name="isSampleData">
		///   <see langword="true" /> to indicate that the returned data is sample data; <see langword="false" /> to indicate that the returned data is real data.</param>
		/// <returns>Design-time data that matches the schema of the associated data source control.</returns>
		// Token: 0x0600092C RID: 2348 RVA: 0x00034DC8 File Offset: 0x00032FC8
		public override IHierarchicalEnumerable GetDesignTimeData(out bool isSampleData)
		{
			string text = null;
			string text2 = null;
			IHierarchicalEnumerable hierarchicalEnumerable = null;
			isSampleData = true;
			text = this._owner.SiteMapDataSource.SiteMapProvider;
			text2 = this._owner.SiteMapDataSource.StartingNodeUrl;
			this._owner.SiteMapDataSource.Provider = this._owner.DesignTimeSiteMapProvider;
			try
			{
				this._owner.SiteMapDataSource.StartingNodeUrl = null;
				hierarchicalEnumerable = ((IHierarchicalDataSource)this._owner.SiteMapDataSource).GetHierarchicalView(base.Path).Select();
				isSampleData = false;
			}
			finally
			{
				this._owner.SiteMapDataSource.StartingNodeUrl = text2;
				this._owner.SiteMapDataSource.SiteMapProvider = text;
			}
			return hierarchicalEnumerable;
		}

		// Token: 0x0400055C RID: 1372
		private SiteMapDataSourceDesigner _owner;
	}
}
