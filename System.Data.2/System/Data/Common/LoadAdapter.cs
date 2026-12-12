using System;

namespace System.Data.Common
{
	// Token: 0x020002D6 RID: 726
	internal sealed class LoadAdapter : DataAdapter
	{
		// Token: 0x06002D1B RID: 11547 RVA: 0x00123008 File Offset: 0x00122408
		internal LoadAdapter()
		{
		}

		// Token: 0x06002D1C RID: 11548 RVA: 0x0012301C File Offset: 0x0012241C
		internal int FillFromReader(DataTable[] dataTables, IDataReader dataReader, int startRecord, int maxRecords)
		{
			return this.Fill(dataTables, dataReader, startRecord, maxRecords);
		}
	}
}
