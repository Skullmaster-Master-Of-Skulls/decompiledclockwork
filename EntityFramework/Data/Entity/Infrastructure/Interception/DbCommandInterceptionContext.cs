using System;
using System.ComponentModel;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Infrastructure.Interception
{
	/// <summary>
	/// Represents contextual information associated with calls into <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor" />
	/// implementations.
	/// </summary>
	/// <remarks>
	/// An instance of this class is passed to the dispatch methods of <see cref="T:System.Data.Entity.Infrastructure.Interception.DbCommandDispatcher" />
	/// and does not contain mutable information such as the result of the operation. This mutable information
	/// is obtained from the <see cref="T:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1" /> that is passed to the interceptors.
	/// Instances of this class are publicly immutable. To add contextual information use one of the
	/// With... or As... methods to create a new interception context containing the new information.
	/// </remarks>
	// Token: 0x02000178 RID: 376
	public class DbCommandInterceptionContext : DbInterceptionContext
	{
		/// <summary>
		/// Constructs a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext" /> with no state.
		/// </summary>
		// Token: 0x06000C8C RID: 3212 RVA: 0x0003ADED File Offset: 0x00038FED
		public DbCommandInterceptionContext()
		{
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext" /> by copying state from the given
		/// interception context. Also see <see cref="M:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext.Clone" />
		/// </summary>
		/// <param name="copyFrom">The context from which to copy state.</param>
		// Token: 0x06000C8D RID: 3213 RVA: 0x0003ADF8 File Offset: 0x00038FF8
		public DbCommandInterceptionContext(DbInterceptionContext copyFrom)
			: base(copyFrom)
		{
			Check.NotNull<DbInterceptionContext>(copyFrom, "copyFrom");
			DbCommandInterceptionContext dbCommandInterceptionContext = copyFrom as DbCommandInterceptionContext;
			if (dbCommandInterceptionContext != null)
			{
				this._commandBehavior = dbCommandInterceptionContext._commandBehavior;
			}
		}

		/// <summary>
		/// The <see cref="P:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext.CommandBehavior" /> that will be used or has been used to execute the command with a
		/// <see cref="T:System.Data.Common.DbDataReader" />. This property is only used for <see cref="M:System.Data.Common.DbCommand.ExecuteReader(System.Data.CommandBehavior)" />
		/// and its async counterparts.
		/// </summary>
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000C8E RID: 3214 RVA: 0x0003AE2E File Offset: 0x0003902E
		public CommandBehavior CommandBehavior
		{
			get
			{
				return this._commandBehavior;
			}
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext" /> that contains all the contextual information in this
		/// interception context together with the given <see cref="P:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext.CommandBehavior" />.
		/// </summary>
		/// <param name="commandBehavior">The command behavior to associate.</param>
		/// <returns>A new interception context associated with the given command behavior.</returns>
		// Token: 0x06000C8F RID: 3215 RVA: 0x0003AE38 File Offset: 0x00039038
		public DbCommandInterceptionContext WithCommandBehavior(CommandBehavior commandBehavior)
		{
			DbCommandInterceptionContext dbCommandInterceptionContext = this.TypedClone();
			dbCommandInterceptionContext._commandBehavior = commandBehavior;
			return dbCommandInterceptionContext;
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x0003AE54 File Offset: 0x00039054
		private DbCommandInterceptionContext TypedClone()
		{
			return (DbCommandInterceptionContext)this.Clone();
		}

		/// <inheritdoc />
		// Token: 0x06000C91 RID: 3217 RVA: 0x0003AE61 File Offset: 0x00039061
		protected override DbInterceptionContext Clone()
		{
			return new DbCommandInterceptionContext(this);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext" /> that contains all the contextual information in this
		/// interception context with the addition of the given <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" />.
		/// </summary>
		/// <param name="context">The context to associate.</param>
		/// <returns>A new interception context associated with the given context.</returns>
		// Token: 0x06000C92 RID: 3218 RVA: 0x0003AE69 File Offset: 0x00039069
		public new DbCommandInterceptionContext WithDbContext(DbContext context)
		{
			Check.NotNull<DbContext>(context, "context");
			return (DbCommandInterceptionContext)base.WithDbContext(context);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext" /> that contains all the contextual information in this
		/// interception context with the addition of the given <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" />.
		/// </summary>
		/// <param name="context">The context to associate.</param>
		/// <returns>A new interception context associated with the given context.</returns>
		// Token: 0x06000C93 RID: 3219 RVA: 0x0003AE83 File Offset: 0x00039083
		public new DbCommandInterceptionContext WithObjectContext(ObjectContext context)
		{
			Check.NotNull<ObjectContext>(context, "context");
			return (DbCommandInterceptionContext)base.WithObjectContext(context);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext" /> that contains all the contextual information in this
		/// interception context the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbInterceptionContext.IsAsync" /> flag set to true.
		/// </summary>
		/// <returns>A new interception context associated with the async flag set.</returns>
		// Token: 0x06000C94 RID: 3220 RVA: 0x0003AE9D File Offset: 0x0003909D
		public new DbCommandInterceptionContext AsAsync()
		{
			return (DbCommandInterceptionContext)base.AsAsync();
		}

		/// <inheritdoc />
		// Token: 0x06000C95 RID: 3221 RVA: 0x0003AEAA File Offset: 0x000390AA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06000C96 RID: 3222 RVA: 0x0003AEB2 File Offset: 0x000390B2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06000C97 RID: 3223 RVA: 0x0003AEBB File Offset: 0x000390BB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <inheritdoc />
		// Token: 0x06000C98 RID: 3224 RVA: 0x0003AEC3 File Offset: 0x000390C3
		[EditorBrowsable(EditorBrowsableState.Never)]
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x04000359 RID: 857
		private CommandBehavior _commandBehavior;
	}
}
