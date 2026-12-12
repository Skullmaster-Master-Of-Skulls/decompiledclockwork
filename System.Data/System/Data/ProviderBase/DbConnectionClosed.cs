using System;
using System.Data.Common;
using System.Transactions;

namespace System.Data.ProviderBase
{
	// Token: 0x02000266 RID: 614
	internal abstract class DbConnectionClosed : DbConnectionInternal
	{
		// Token: 0x060020E7 RID: 8423 RVA: 0x00282968 File Offset: 0x00281D68
		protected DbConnectionClosed(ConnectionState state, bool hidePassword, bool allowSetConnectionString)
			: base(state, hidePassword, allowSetConnectionString)
		{
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x060020E8 RID: 8424 RVA: 0x00282988 File Offset: 0x00281D88
		public override string ServerVersion
		{
			get
			{
				throw ADP.ClosedConnectionError();
			}
		}

		// Token: 0x060020E9 RID: 8425 RVA: 0x002829A8 File Offset: 0x00281DA8
		protected override void Activate(Transaction transaction)
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x060020EA RID: 8426 RVA: 0x002829C8 File Offset: 0x00281DC8
		public override DbTransaction BeginTransaction(IsolationLevel il)
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x060020EB RID: 8427 RVA: 0x002829E8 File Offset: 0x00281DE8
		public override void ChangeDatabase(string database)
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x060020EC RID: 8428 RVA: 0x00282A08 File Offset: 0x00281E08
		internal override void CloseConnection(DbConnection owningObject, DbConnectionFactory connectionFactory)
		{
		}

		// Token: 0x060020ED RID: 8429 RVA: 0x00282A18 File Offset: 0x00281E18
		protected override void Deactivate()
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x060020EE RID: 8430 RVA: 0x00282A38 File Offset: 0x00281E38
		public override void EnlistTransaction(Transaction transaction)
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x060020EF RID: 8431 RVA: 0x00282A58 File Offset: 0x00281E58
		protected internal override DataTable GetSchema(DbConnectionFactory factory, DbConnectionPoolGroup poolGroup, DbConnection outerConnection, string collectionName, string[] restrictions)
		{
			throw ADP.ClosedConnectionError();
		}

		// Token: 0x060020F0 RID: 8432 RVA: 0x00282A78 File Offset: 0x00281E78
		internal override void OpenConnection(DbConnection outerConnection, DbConnectionFactory connectionFactory)
		{
			if (connectionFactory.SetInnerConnectionFrom(outerConnection, DbConnectionClosedConnecting.SingletonInstance, this))
			{
				DbConnectionInternal dbConnectionInternal = null;
				try
				{
					connectionFactory.PermissionDemand(outerConnection);
					dbConnectionInternal = connectionFactory.GetConnection(outerConnection);
				}
				catch
				{
					connectionFactory.SetInnerConnectionTo(outerConnection, this);
					throw;
				}
				if (dbConnectionInternal == null)
				{
					connectionFactory.SetInnerConnectionTo(outerConnection, this);
					throw ADP.InternalConnectionError(ADP.ConnectionError.GetConnectionReturnsNull);
				}
				connectionFactory.SetInnerConnectionEvent(outerConnection, dbConnectionInternal);
			}
		}
	}
}
