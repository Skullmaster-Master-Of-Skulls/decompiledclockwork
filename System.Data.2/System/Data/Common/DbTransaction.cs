using System;

namespace System.Data.Common
{
	/// <summary>The base class for a transaction.</summary>
	// Token: 0x020002FE RID: 766
	public abstract class DbTransaction : MarshalByRefObject, IDbTransaction, IDisposable
	{
		/// <summary>Specifies the <see cref="T:System.Data.Common.DbConnection" /> object associated with the transaction.</summary>
		/// <returns>The <see cref="T:System.Data.Common.DbConnection" /> object associated with the transaction.</returns>
		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x060030BB RID: 12475 RVA: 0x0012F7DC File Offset: 0x0012EBDC
		public DbConnection Connection
		{
			get
			{
				return this.DbConnection;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.Common.DbConnection" /> object associated with the transaction, or a null reference if the transaction is no longer valid.</summary>
		/// <returns>The <see cref="T:System.Data.Common.DbConnection" /> object associated with the transaction.</returns>
		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x060030BC RID: 12476 RVA: 0x0012F7F0 File Offset: 0x0012EBF0
		IDbConnection IDbTransaction.Connection
		{
			get
			{
				return this.DbConnection;
			}
		}

		/// <summary>Specifies the <see cref="T:System.Data.Common.DbConnection" /> object associated with the transaction.</summary>
		/// <returns>The <see cref="T:System.Data.Common.DbConnection" /> object associated with the transaction.</returns>
		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x060030BD RID: 12477
		protected abstract DbConnection DbConnection { get; }

		/// <summary>Specifies the <see cref="T:System.Data.IsolationLevel" /> for this transaction.</summary>
		/// <returns>The <see cref="T:System.Data.IsolationLevel" /> for this transaction.</returns>
		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x060030BE RID: 12478
		public abstract IsolationLevel IsolationLevel { get; }

		/// <summary>Commits the database transaction.</summary>
		// Token: 0x060030BF RID: 12479
		public abstract void Commit();

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Data.Common.DbTransaction" />.</summary>
		// Token: 0x060030C0 RID: 12480 RVA: 0x0012F804 File Offset: 0x0012EC04
		public void Dispose()
		{
			this.Dispose(true);
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Data.Common.DbTransaction" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">If <see langword="true" />, this method releases all resources held by any managed objects that this <see cref="T:System.Data.Common.DbTransaction" /> references.</param>
		// Token: 0x060030C1 RID: 12481 RVA: 0x0012F818 File Offset: 0x0012EC18
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>Rolls back a transaction from a pending state.</summary>
		// Token: 0x060030C2 RID: 12482
		public abstract void Rollback();
	}
}
