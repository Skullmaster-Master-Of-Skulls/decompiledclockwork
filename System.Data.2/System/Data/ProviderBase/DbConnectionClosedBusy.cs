using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002BA RID: 698
	internal sealed class DbConnectionClosedBusy : DbConnectionBusy
	{
		// Token: 0x06002A40 RID: 10816 RVA: 0x00116DC8 File Offset: 0x001161C8
		private DbConnectionClosedBusy()
			: base(ConnectionState.Closed)
		{
		}

		// Token: 0x04001B15 RID: 6933
		internal static readonly DbConnectionInternal SingletonInstance = new DbConnectionClosedBusy();
	}
}
