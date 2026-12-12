using System;
using System.ComponentModel;
using System.Data.Common;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Infrastructure.Interception
{
	/// <summary>
	/// Represents contextual information associated with calls to <see cref="T:System.Data.Common.DbTransaction" /> that don't return any results.
	/// </summary>
	// Token: 0x02000181 RID: 385
	public class DbTransactionInterceptionContext : MutableInterceptionContext
	{
		/// <summary>
		/// Constructs a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbTransactionInterceptionContext" /> with no state.
		/// </summary>
		// Token: 0x06000D36 RID: 3382 RVA: 0x0003C0A2 File Offset: 0x0003A2A2
		public DbTransactionInterceptionContext()
		{
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbTransactionInterceptionContext" /> by copying immutable state from the given
		/// interception context. Also see <see cref="M:System.Data.Entity.Infrastructure.Interception.DbTransactionInterceptionContext.Clone" />
		/// </summary>
		/// <param name="copyFrom">The context from which to copy state.</param>
		// Token: 0x06000D37 RID: 3383 RVA: 0x0003C0AC File Offset: 0x0003A2AC
		public DbTransactionInterceptionContext(DbInterceptionContext copyFrom)
			: base(copyFrom)
		{
			DbTransactionInterceptionContext dbTransactionInterceptionContext = copyFrom as DbTransactionInterceptionContext;
			if (dbTransactionInterceptionContext != null)
			{
				this._connection = dbTransactionInterceptionContext.Connection;
			}
			Check.NotNull<DbInterceptionContext>(copyFrom, "copyFrom");
		}

		/// <summary>
		/// The connection on which the transaction was started
		/// </summary>
		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000D38 RID: 3384 RVA: 0x0003C0E2 File Offset: 0x0003A2E2
		public DbConnection Connection
		{
			get
			{
				return this._connection;
			}
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbTransactionInterceptionContext" /> that contains all the contextual information in this
		/// interception context with the addition of the given <see cref="T:System.Data.Common.DbConnection" />.
		/// </summary>
		/// <param name="connection">The connection on which the transaction was started.</param>
		/// <returns>A new interception context that also contains the connection on which the transaction was started.</returns>
		// Token: 0x06000D39 RID: 3385 RVA: 0x0003C0EC File Offset: 0x0003A2EC
		public DbTransactionInterceptionContext WithConnection(DbConnection connection)
		{
			Check.NotNull<DbConnection>(connection, "connection");
			DbTransactionInterceptionContext dbTransactionInterceptionContext = this.TypedClone();
			dbTransactionInterceptionContext._connection = connection;
			return dbTransactionInterceptionContext;
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbTransactionInterceptionContext" /> that contains all the contextual information in this
		/// interception context together with the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbInterceptionContext.IsAsync" /> flag set to true.
		/// </summary>
		/// <returns>A new interception context associated with the async flag set.</returns>
		// Token: 0x06000D3A RID: 3386 RVA: 0x0003C114 File Offset: 0x0003A314
		public new DbTransactionInterceptionContext AsAsync()
		{
			return (DbTransactionInterceptionContext)base.AsAsync();
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbTransactionInterceptionContext" /> that contains all the contextual information in this
		/// interception context with the addition of the given <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" />.
		/// </summary>
		/// <param name="context">The context to associate.</param>
		/// <returns>A new interception context associated with the given context.</returns>
		// Token: 0x06000D3B RID: 3387 RVA: 0x0003C121 File Offset: 0x0003A321
		public new DbTransactionInterceptionContext WithDbContext(DbContext context)
		{
			Check.NotNull<DbContext>(context, "context");
			return (DbTransactionInterceptionContext)base.WithDbContext(context);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbTransactionInterceptionContext" /> that contains all the contextual information in this
		/// interception context with the addition of the given <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" />.
		/// </summary>
		/// <param name="context">The context to associate.</param>
		/// <returns>A new interception context associated with the given context.</returns>
		// Token: 0x06000D3C RID: 3388 RVA: 0x0003C13B File Offset: 0x0003A33B
		public new DbTransactionInterceptionContext WithObjectContext(ObjectContext context)
		{
			Check.NotNull<ObjectContext>(context, "context");
			return (DbTransactionInterceptionContext)base.WithObjectContext(context);
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x0003C155 File Offset: 0x0003A355
		private DbTransactionInterceptionContext TypedClone()
		{
			return (DbTransactionInterceptionContext)this.Clone();
		}

		/// <inheritdoc />
		// Token: 0x06000D3E RID: 3390 RVA: 0x0003C162 File Offset: 0x0003A362
		protected override DbInterceptionContext Clone()
		{
			return new DbTransactionInterceptionContext(this);
		}

		/// <inheritdoc />
		// Token: 0x06000D3F RID: 3391 RVA: 0x0003C16A File Offset: 0x0003A36A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06000D40 RID: 3392 RVA: 0x0003C172 File Offset: 0x0003A372
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06000D41 RID: 3393 RVA: 0x0003C17B File Offset: 0x0003A37B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <inheritdoc />
		// Token: 0x06000D42 RID: 3394 RVA: 0x0003C183 File Offset: 0x0003A383
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x0400039F RID: 927
		private DbConnection _connection;
	}
}
