using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a data view on a site map node or collection of nodes for a <see cref="T:System.Web.UI.WebControls.SiteMapDataSource" /> control.</summary>
	// Token: 0x020004C8 RID: 1224
	public class SiteMapHierarchicalDataSourceView : HierarchicalDataSourceView
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.SiteMapHierarchicalDataSourceView" /> class, adding the specified node to the <see cref="T:System.Web.UI.IHierarchicalEnumerable" /> collection that the data source view maintains.</summary>
		/// <param name="node">A <see cref="T:System.Web.SiteMapNode" /> that the data source view represents.</param>
		// Token: 0x06003CDD RID: 15581 RVA: 0x000C4BDE File Offset: 0x000C2DDE
		public SiteMapHierarchicalDataSourceView(SiteMapNode node)
		{
			this._collection = new SiteMapNodeCollection(node);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.SiteMapHierarchicalDataSourceView" /> class, setting the specified collection to the <see cref="T:System.Web.UI.IHierarchicalEnumerable" /> collection that the data source view maintains.</summary>
		/// <param name="collection">A <see cref="T:System.Web.SiteMapNodeCollection" /> that the data source view represents.</param>
		// Token: 0x06003CDE RID: 15582 RVA: 0x000C4BF2 File Offset: 0x000C2DF2
		public SiteMapHierarchicalDataSourceView(SiteMapNodeCollection collection)
		{
			this._collection = collection;
		}

		/// <summary>Gets the collection of the <see cref="T:System.Web.SiteMapNode" /> objects that represents the site navigation structure for the current user.</summary>
		/// <returns>An <see cref="T:System.Web.UI.IHierarchicalEnumerable" /> collection of site map nodes.</returns>
		// Token: 0x06003CDF RID: 15583 RVA: 0x000C4C01 File Offset: 0x000C2E01
		public override IHierarchicalEnumerable Select()
		{
			return this._collection;
		}

		// Token: 0x04002397 RID: 9111
		private SiteMapNodeCollection _collection;
	}
}
