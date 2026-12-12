using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004AB RID: 1195
	internal sealed class ReadOnlyDataSourceView : DataSourceView
	{
		// Token: 0x06003BD8 RID: 15320 RVA: 0x000C249B File Offset: 0x000C069B
		public ReadOnlyDataSourceView(ReadOnlyDataSource owner, string name, IEnumerable dataSource)
			: base(owner, name)
		{
			this._dataSource = dataSource;
		}

		// Token: 0x06003BD9 RID: 15321 RVA: 0x000C24AC File Offset: 0x000C06AC
		protected internal override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
		{
			arguments.RaiseUnsupportedCapabilitiesError(this);
			return this._dataSource;
		}

		// Token: 0x0400234D RID: 9037
		private IEnumerable _dataSource;
	}
}
