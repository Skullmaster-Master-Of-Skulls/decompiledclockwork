using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004AC RID: 1196
	internal sealed class ReadOnlyHierarchicalDataSource : IHierarchicalDataSource
	{
		// Token: 0x06003BDA RID: 15322 RVA: 0x000C24BB File Offset: 0x000C06BB
		public ReadOnlyHierarchicalDataSource(object dataSource)
		{
			this._dataSource = dataSource;
		}

		// Token: 0x140000E2 RID: 226
		// (add) Token: 0x06003BDB RID: 15323 RVA: 0x00006164 File Offset: 0x00004364
		// (remove) Token: 0x06003BDC RID: 15324 RVA: 0x00006164 File Offset: 0x00004364
		event EventHandler IHierarchicalDataSource.DataSourceChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x06003BDD RID: 15325 RVA: 0x000C24CC File Offset: 0x000C06CC
		HierarchicalDataSourceView IHierarchicalDataSource.GetHierarchicalView(string viewPath)
		{
			IHierarchicalDataSource hierarchicalDataSource = this._dataSource as IHierarchicalDataSource;
			if (hierarchicalDataSource != null)
			{
				return hierarchicalDataSource.GetHierarchicalView(viewPath);
			}
			IHierarchicalEnumerable hierarchicalEnumerable = this._dataSource as IHierarchicalEnumerable;
			if (hierarchicalEnumerable != null && viewPath != null && viewPath.Length != 0)
			{
				throw new InvalidOperationException(SR.GetString("ReadOnlyHierarchicalDataSourceView_CantAccessPathInEnumerable"));
			}
			return new ReadOnlyHierarchicalDataSourceView(hierarchicalEnumerable);
		}

		// Token: 0x0400234E RID: 9038
		private object _dataSource;
	}
}
