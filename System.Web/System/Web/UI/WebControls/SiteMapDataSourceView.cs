using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides a strongly typed <see cref="T:System.Web.UI.HierarchicalDataSourceView" /> object for the <see cref="T:System.Web.UI.WebControls.SiteMapDataSource" /> control.</summary>
	// Token: 0x020004C7 RID: 1223
	public class SiteMapDataSourceView : DataSourceView
	{
		/// <summary>Initializes a new named instance of the <see cref="T:System.Web.UI.WebControls.SiteMapDataSourceView" /> class, adding the single specified node to the internal collection of nodes.</summary>
		/// <param name="owner">The <see cref="T:System.Web.UI.WebControls.SiteMapDataSource" /> that the <see cref="T:System.Web.UI.WebControls.SiteMapDataSourceView" /> is associated with.</param>
		/// <param name="name">The name of the view.</param>
		/// <param name="node">The <see cref="T:System.Web.SiteMapNode" /> to add to the internal <see cref="T:System.Web.SiteMapNodeCollection" />. </param>
		// Token: 0x06003CD8 RID: 15576 RVA: 0x000C4B7A File Offset: 0x000C2D7A
		public SiteMapDataSourceView(SiteMapDataSource owner, string name, SiteMapNode node)
			: base(owner, name)
		{
			this._owner = owner;
			this._collection = new SiteMapNodeCollection(node);
		}

		/// <summary>Initializes a new named instance of the <see cref="T:System.Web.UI.WebControls.SiteMapDataSourceView" /> class, setting the internal collection of nodes to the specified node collection.</summary>
		/// <param name="owner">The <see cref="T:System.Web.UI.WebControls.SiteMapDataSource" /> that the <see cref="T:System.Web.UI.WebControls.SiteMapDataSourceView" /> is associated with.</param>
		/// <param name="name">The name of the view.</param>
		/// <param name="collection">A <see cref="T:System.Web.SiteMapNodeCollection" /> of nodes that the <see cref="T:System.Web.UI.WebControls.SiteMapDataSourceView" /> provides a view of. </param>
		// Token: 0x06003CD9 RID: 15577 RVA: 0x000C4B97 File Offset: 0x000C2D97
		public SiteMapDataSourceView(SiteMapDataSource owner, string name, SiteMapNodeCollection collection)
			: base(owner, name)
		{
			this._owner = owner;
			this._collection = collection;
		}

		/// <summary>Gets the collection of the <see cref="T:System.Web.SiteMapNode" /> objects that represents the site navigation structure for the current user.</summary>
		/// <param name="arguments">A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> that is used to request operations on the data beyond basic data retrieval.</param>
		/// <returns>A <see cref="T:System.Web.SiteMapNodeCollection" /> that represents the site navigation structure for the current user.</returns>
		/// <exception cref="T:System.NotSupportedException">The <paramref name="arguments" /> passed to the <see cref="M:System.Web.UI.WebControls.SiteMapDataSourceView.Select(System.Web.UI.DataSourceSelectArguments)" /> specify that the data source should perform some additional work while retrieving data to enable paging or sorting through the retrieved data, but the data source control does not support the requested capability.</exception>
		// Token: 0x06003CDA RID: 15578 RVA: 0x000C4BAF File Offset: 0x000C2DAF
		protected internal override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
		{
			arguments.RaiseUnsupportedCapabilitiesError(this);
			return this._collection;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.DataSourceView.DataSourceViewChanged" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains event data.</param>
		// Token: 0x06003CDB RID: 15579 RVA: 0x000C4BBE File Offset: 0x000C2DBE
		protected override void OnDataSourceViewChanged(EventArgs e)
		{
			this._collection = this._owner.GetPathNodeCollection(base.Name);
			base.OnDataSourceViewChanged(e);
		}

		/// <summary>Gets the collection of the <see cref="T:System.Web.SiteMapNode" /> objects that represents the site navigation structure for the current user.</summary>
		/// <param name="arguments">A <see cref="T:System.Web.UI.DataSourceSelectArguments" /> that is used to request operations on the data beyond basic data retrieval.</param>
		/// <returns>A <see cref="T:System.Web.SiteMapNodeCollection" /> that represents the site navigation structure for the current user. </returns>
		/// <exception cref="T:System.NotSupportedException">The <paramref name="arguments" /> passed to the <see cref="M:System.Web.UI.WebControls.SiteMapDataSourceView.Select(System.Web.UI.DataSourceSelectArguments)" /> specify that the data source should perform some additional work while retrieving data to enable paging or sorting through the retrieved data, but the data source control does not support the requested capability.</exception>
		// Token: 0x06003CDC RID: 15580 RVA: 0x000B9054 File Offset: 0x000B7254
		public IEnumerable Select(DataSourceSelectArguments arguments)
		{
			return this.ExecuteSelect(arguments);
		}

		// Token: 0x04002395 RID: 9109
		private SiteMapNodeCollection _collection;

		// Token: 0x04002396 RID: 9110
		private SiteMapDataSource _owner;
	}
}
