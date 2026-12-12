using System;

namespace System.Web.UI
{
	/// <summary>Represents a hierarchical data source that hierarchical data-bound controls such as <see cref="T:System.Web.UI.WebControls.TreeView" /> can bind to.</summary>
	// Token: 0x020002A5 RID: 677
	public interface IHierarchicalDataSource
	{
		/// <summary>Occurs when the data storage that the <see cref="T:System.Web.UI.IHierarchicalDataSource" /> interface represents has changed.</summary>
		// Token: 0x14000032 RID: 50
		// (add) Token: 0x06001F8E RID: 8078
		// (remove) Token: 0x06001F8F RID: 8079
		event EventHandler DataSourceChanged;

		/// <summary>Gets the view helper object for the <see cref="T:System.Web.UI.IHierarchicalDataSource" /> interface for the specified path.</summary>
		/// <param name="viewPath">The hierarchical path of the view to retrieve. </param>
		/// <returns>Returns a <see cref="T:System.Web.UI.HierarchicalDataSourceView" /> that represents a single view of the data at the hierarchical level identified by the <paramref name="viewPath" /> parameter.</returns>
		// Token: 0x06001F90 RID: 8080
		HierarchicalDataSourceView GetHierarchicalView(string viewPath);
	}
}
