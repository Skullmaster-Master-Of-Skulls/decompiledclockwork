using System;
using System.Data.Common;
using System.Threading.Tasks;
using System.Transactions;

namespace System.Data.ProviderBase
{
	// Token: 0x020002B8 RID: 696
	internal abstract class DbConnectionClosed : DbConnectionInternal
	{
		// Token: 0x06002A33 RID: 10803 RVA: 0x00116CB8 File Offset: 0x001160B8
		protected DbConnectionClosed(ConnectionState state, bool hidePassword, bool allowSetConnectionString)
			: base(state, hidePassword, allowSetConnectionString)
		{
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06002A34 RID: 10804 RVA: 0x00116CD0 File Offset: 0x001160D0
		public override string ServerVersion
		{
			get
			{
				throw ADP.ClosedConnectionError();
			}
		}

		// Token: 0x06002A35 RID: 10805 RVA: 0x00116CE4 File Offset: 0x001160E4
		protected override void Activate(Transaction transaction)
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A36 RID: 10806 RVA: 0x00116CF8 File Offset: 0x001160F8
		public override DbTransaction BeginTransaction(IsolationLevel il)
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A37 RID: 10807 RVA: 0x00116D0C File Offset: 0x0011610C
		public override void ChangeDatabase(string database)
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A38 RID: 10808 RVA: 0x00116D20 File Offset: 0x00116120
		internal override void CloseConnection(DbConnection owningObject, DbConnectionFactory connectionFactory)
		{
		}

		// Token: 0x06002A39 RID: 10809 RVA: 0x00116D30 File Offset: 0x00116130
		protected override void Deactivate()
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A3A RID: 10810 RVA: 0x00116D44 File Offset: 0x00116144
		public override void EnlistTransaction(Transaction transaction)
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A3B RID: 10811 RVA: 0x00116D58 File Offset: 0x00116158
		protected internal override DataTable GetSchema(DbConnectionFactory factory, DbConnectionPoolGroup poolGroup, DbConnection outerConnection, string collectionName, string[] restrictions)
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A3C RID: 10812 RVA: 0x00116D6C File Offset: 0x0011616C
		protected override DbReferenceCollection CreateReferenceCollection()
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x06002A3D RID: 10813 RVA: 0x00116D80 File Offset: 0x00116180
		internal override bool TryOpenConnection(DbConnection outerConnection, DbConnectionFactory connectionFactory, TaskCompletionSource<DbConnectionInternal> retry, DbConnectionOptions userOptions)
		{
			return base.TryOpenConnectionInternal(outerConnection, connectionFactory, retry, userOptions);
		}
	}
}
