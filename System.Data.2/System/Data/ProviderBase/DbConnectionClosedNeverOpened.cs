using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002BD RID: 701
	internal sealed class DbConnectionClosedNeverOpened : DbConnectionClosed
	{
		// Token: 0x06002A49 RID: 10825 RVA: 0x00116ED0 File Offset: 0x001162D0
		private DbConnectionClosedNeverOpened()
			: base(ConnectionState.Closed, false, true)
		{
		}

		// Token: 0x04001B18 RID: 6936
		internal static readonly DbConnectionInternal SingletonInstance = new DbConnectionClosedNeverOpened();
	}
}
