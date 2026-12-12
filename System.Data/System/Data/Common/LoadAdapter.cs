using System;

namespace System.Data.Common
{
	// Token: 0x02000118 RID: 280
	internal sealed class LoadAdapter : DataAdapter
	{
		// Token: 0x060011DB RID: 4571 RVA: 0x00235858 File Offset: 0x00234C58
		internal LoadAdapter()
		{
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x00235878 File Offset: 0x00234C78
		internal int FillFromReader(DataTable[] dataTables, IDataReader dataReader, int startRecord, int maxRecords)
		{
			return this.Fill(dataTables, dataReader, startRecord, maxRecords);
		}
	}
}
