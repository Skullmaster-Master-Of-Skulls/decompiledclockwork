using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004AA RID: 1194
	internal sealed class ReadOnlyDataSource : IDataSource
	{
		// Token: 0x06003BD2 RID: 15314 RVA: 0x000C242C File Offset: 0x000C062C
		public ReadOnlyDataSource(object dataSource, string dataMember)
		{
			this._dataSource = dataSource;
			this._dataMember = dataMember;
		}

		// Token: 0x140000E1 RID: 225
		// (add) Token: 0x06003BD3 RID: 15315 RVA: 0x00006164 File Offset: 0x00004364
		// (remove) Token: 0x06003BD4 RID: 15316 RVA: 0x00006164 File Offset: 0x00004364
		event EventHandler IDataSource.DataSourceChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x06003BD5 RID: 15317 RVA: 0x000C2444 File Offset: 0x000C0644
		DataSourceView IDataSource.GetView(string viewName)
		{
			IDataSource dataSource = this._dataSource as IDataSource;
			if (dataSource != null)
			{
				return dataSource.GetView(viewName);
			}
			IEnumerable resolvedDataSource = DataSourceHelper.GetResolvedDataSource(this._dataSource, this._dataMember);
			return new ReadOnlyDataSourceView(this, this._dataMember, resolvedDataSource);
		}

		// Token: 0x06003BD6 RID: 15318 RVA: 0x000C2487 File Offset: 0x000C0687
		ICollection IDataSource.GetViewNames()
		{
			return ReadOnlyDataSource.ViewNames;
		}

		// Token: 0x0400234A RID: 9034
		private static string[] ViewNames = new string[0];

		// Token: 0x0400234B RID: 9035
		private string _dataMember;

		// Token: 0x0400234C RID: 9036
		private object _dataSource;
	}
}
