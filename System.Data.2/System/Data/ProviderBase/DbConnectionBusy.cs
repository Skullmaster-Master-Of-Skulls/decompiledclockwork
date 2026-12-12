using System;
using System.Data.Common;
using System.Threading.Tasks;

namespace System.Data.ProviderBase
{
	// Token: 0x020002B9 RID: 697
	internal abstract class DbConnectionBusy : DbConnectionClosed
	{
		// Token: 0x06002A3E RID: 10814 RVA: 0x00116D98 File Offset: 0x00116198
		protected DbConnectionBusy(ConnectionState state)
			: base(state, true, false)
		{
		}

		// Token: 0x06002A3F RID: 10815 RVA: 0x00116DB0 File Offset: 0x001161B0
		internal override bool TryOpenConnection(DbConnection outerConnection, DbConnectionFactory connectionFactory, TaskCompletionSource<DbConnectionInternal> retry, DbConnectionOptions userOptions)
		{
			throw ADP.ConnectionAlreadyOpen(base.State);
		}
	}
}
