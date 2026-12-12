using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002BB RID: 699
	internal sealed class DbConnectionOpenBusy : DbConnectionBusy
	{
		// Token: 0x06002A42 RID: 10818 RVA: 0x00116DF4 File Offset: 0x001161F4
		private DbConnectionOpenBusy()
			: base(ConnectionState.Open)
		{
		}

		// Token: 0x04001B16 RID: 6934
		internal static readonly DbConnectionInternal SingletonInstance = new DbConnectionOpenBusy();
	}
}
