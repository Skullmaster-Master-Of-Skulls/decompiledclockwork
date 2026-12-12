using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004AD RID: 1197
	internal sealed class ReadOnlyHierarchicalDataSourceView : HierarchicalDataSourceView
	{
		// Token: 0x06003BDE RID: 15326 RVA: 0x000C2520 File Offset: 0x000C0720
		public ReadOnlyHierarchicalDataSourceView(IHierarchicalEnumerable dataSource)
		{
			this._dataSource = dataSource;
		}

		// Token: 0x06003BDF RID: 15327 RVA: 0x000C252F File Offset: 0x000C072F
		public override IHierarchicalEnumerable Select()
		{
			return this._dataSource;
		}

		// Token: 0x0400234F RID: 9039
		private IHierarchicalEnumerable _dataSource;
	}
}
