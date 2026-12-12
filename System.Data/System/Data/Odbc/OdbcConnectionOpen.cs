using System;
using System.Data.Common;
using System.Data.ProviderBase;
using System.Transactions;

namespace System.Data.Odbc
{
	// Token: 0x020001DD RID: 477
	internal sealed class OdbcConnectionOpen : DbConnectionInternal
	{
		// Token: 0x06001AA1 RID: 6817 RVA: 0x0025EEE8 File Offset: 0x0025E2E8
		internal OdbcConnectionOpen(OdbcConnection outerConnection, OdbcConnectionString connectionOptions)
		{
			OdbcEnvironmentHandle globalEnvironmentHandle = OdbcEnvironment.GetGlobalEnvironmentHandle();
			outerConnection.ConnectionHandle = new OdbcConnectionHandle(outerConnection, connectionOptions, globalEnvironmentHandle);
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06001AA2 RID: 6818 RVA: 0x0025EF18 File Offset: 0x0025E318
		internal OdbcConnection OuterConnection
		{
			get
			{
				OdbcConnection odbcConnection = (OdbcConnection)base.Owner;
				if (odbcConnection == null)
				{
					throw ADP.InvalidOperation("internal connection without an outer connection?");
				}
				return odbcConnection;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06001AA3 RID: 6819 RVA: 0x0025EF48 File Offset: 0x0025E348
		public override string ServerVersion
		{
			get
			{
				return this.OuterConnection.Open_GetServerVersion();
			}
		}

		// Token: 0x06001AA4 RID: 6820 RVA: 0x0025EF68 File Offset: 0x0025E368
		protected override void Activate(Transaction transaction)
		{
			OdbcConnection.ExecutePermission.Demand();
		}

		// Token: 0x06001AA5 RID: 6821 RVA: 0x0025EF88 File Offset: 0x0025E388
		public override DbTransaction BeginTransaction(IsolationLevel isolevel)
		{
			return this.BeginOdbcTransaction(isolevel);
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x0025EFA8 File Offset: 0x0025E3A8
		internal OdbcTransaction BeginOdbcTransaction(IsolationLevel isolevel)
		{
			return this.OuterConnection.Open_BeginTransaction(isolevel);
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x0025EFC8 File Offset: 0x0025E3C8
		public override void ChangeDatabase(string value)
		{
			this.OuterConnection.Open_ChangeDatabase(value);
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x0025EFE8 File Offset: 0x0025E3E8
		protected override DbReferenceCollection CreateReferenceCollection()
		{
			return new OdbcReferenceCollection();
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x0025F008 File Offset: 0x0025E408
		protected override void Deactivate()
		{
			base.NotifyWeakReference(0);
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x0025F028 File Offset: 0x0025E428
		public override void EnlistTransaction(Transaction transaction)
		{
			this.OuterConnection.Open_EnlistTransaction(transaction);
		}
	}
}
