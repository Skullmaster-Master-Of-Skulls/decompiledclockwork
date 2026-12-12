using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace System.Data.Entity.Infrastructure.Interception
{
	/// <summary>
	/// Represents contextual information associated with calls into <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbInterceptor" />
	/// implementations.
	/// </summary>
	/// <remarks>
	/// Note that specific types/operations that can be intercepted may use a more specific
	/// interception context derived from this class. For example, if SQL is being executed by
	/// a <see cref="T:System.Data.Entity.DbContext" />, then the DbContext will be contained in the
	/// <see cref="T:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1" /> instance that is passed to the methods
	/// of <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor" />.
	/// Instances of this class are publicly immutable for contextual information. To add
	/// contextual information use one of the With... or As... methods to create a new
	/// interception context containing the new information.
	/// </remarks>
	// Token: 0x0200014C RID: 332
	public class DbInterceptionContext
	{
		/// <summary>
		/// Constructs a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterceptionContext" /> with no state.
		/// </summary>
		// Token: 0x06000AD0 RID: 2768 RVA: 0x00037088 File Offset: 0x00035288
		public DbInterceptionContext()
		{
			this._dbContexts = new List<DbContext>();
			this._objectContexts = new List<ObjectContext>();
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterceptionContext" /> by copying state from the given
		/// interception context. See <see cref="M:System.Data.Entity.Infrastructure.Interception.DbInterceptionContext.Clone" />
		/// </summary>
		/// <param name="copyFrom">The context from which to copy state.</param>
		// Token: 0x06000AD1 RID: 2769 RVA: 0x000370CC File Offset: 0x000352CC
		protected DbInterceptionContext(DbInterceptionContext copyFrom)
		{
			Check.NotNull<DbInterceptionContext>(copyFrom, "copyFrom");
			this._dbContexts = copyFrom.DbContexts.Where<DbContext>((DbContext c) => c.InternalContext == null || !c.InternalContext.IsDisposed).ToList<DbContext>();
			this._objectContexts = copyFrom.ObjectContexts.Where<ObjectContext>((ObjectContext c) => !c.IsDisposed).ToList<ObjectContext>();
			this._isAsync = copyFrom._isAsync;
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x00037190 File Offset: 0x00035390
		private DbInterceptionContext(IEnumerable<DbInterceptionContext> copyFrom)
		{
			this._dbContexts = (from c in copyFrom.SelectMany<DbInterceptionContext, DbContext>((DbInterceptionContext c) => c.DbContexts).Distinct<DbContext>()
				where !c.InternalContext.IsDisposed
				select c).ToList<DbContext>();
			this._objectContexts = (from c in copyFrom.SelectMany<DbInterceptionContext, ObjectContext>((DbInterceptionContext c) => c.ObjectContexts).Distinct<ObjectContext>()
				where !c.IsDisposed
				select c).ToList<ObjectContext>();
			this._isAsync = copyFrom.Any<DbInterceptionContext>((DbInterceptionContext c) => c.IsAsync);
		}

		/// <summary>
		/// Gets all the <see cref="T:System.Data.Entity.DbContext" /> instances associated with this interception context.
		/// </summary>
		/// <remarks>
		/// This list usually contains zero or one items. However, it can contain more than one item if
		/// a single <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" /> has been used to construct multiple <see cref="T:System.Data.Entity.DbContext" />
		/// instances.
		/// </remarks>
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x00037276 File Offset: 0x00035476
		public IEnumerable<DbContext> DbContexts
		{
			get
			{
				return this._dbContexts;
			}
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterceptionContext" /> that contains all the contextual information in this
		/// interception context with the addition of the given <see cref="T:System.Data.Entity.DbContext" />.
		/// </summary>
		/// <param name="context">The context to associate.</param>
		/// <returns>A new interception context associated with the given context.</returns>
		// Token: 0x06000AD4 RID: 2772 RVA: 0x00037280 File Offset: 0x00035480
		public DbInterceptionContext WithDbContext(DbContext context)
		{
			Check.NotNull<DbContext>(context, "context");
			DbInterceptionContext dbInterceptionContext = this.Clone();
			if (!dbInterceptionContext._dbContexts.Contains(context, ObjectReferenceEqualityComparer.Default))
			{
				dbInterceptionContext._dbContexts.Add(context);
			}
			return dbInterceptionContext;
		}

		/// <summary>
		/// Gets all the <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" /> instances associated with this interception context.
		/// </summary>
		/// <remarks>
		/// This list usually contains zero or one items. However, it can contain more than one item when
		/// EF has created a new <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" /> for use in database creation and initialization, or
		/// if a single <see cref="T:System.Data.Entity.Core.EntityClient.EntityConnection" /> is used with multiple <see cref="P:System.Data.Entity.Infrastructure.Interception.DbInterceptionContext.ObjectContexts" />.
		/// </remarks>
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x000372C0 File Offset: 0x000354C0
		public IEnumerable<ObjectContext> ObjectContexts
		{
			get
			{
				return this._objectContexts;
			}
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterceptionContext" /> that contains all the contextual information in this
		/// interception context with the addition of the given <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" />.
		/// </summary>
		/// <param name="context">The context to associate.</param>
		/// <returns>A new interception context associated with the given context.</returns>
		// Token: 0x06000AD6 RID: 2774 RVA: 0x000372C8 File Offset: 0x000354C8
		public DbInterceptionContext WithObjectContext(ObjectContext context)
		{
			Check.NotNull<ObjectContext>(context, "context");
			DbInterceptionContext dbInterceptionContext = this.Clone();
			if (!dbInterceptionContext._objectContexts.Contains(context, ObjectReferenceEqualityComparer.Default))
			{
				dbInterceptionContext._objectContexts.Add(context);
			}
			return dbInterceptionContext;
		}

		/// <summary>
		/// True if the operation is being executed asynchronously, otherwise false.
		/// </summary>
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x00037308 File Offset: 0x00035508
		public bool IsAsync
		{
			get
			{
				return this._isAsync;
			}
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbInterceptionContext" /> that contains all the contextual information in this
		/// interception context the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbInterceptionContext.IsAsync" /> flag set to true.
		/// </summary>
		/// <returns>A new interception context associated with the async flag set.</returns>
		// Token: 0x06000AD8 RID: 2776 RVA: 0x00037310 File Offset: 0x00035510
		public DbInterceptionContext AsAsync()
		{
			DbInterceptionContext dbInterceptionContext = this.Clone();
			dbInterceptionContext._isAsync = true;
			return dbInterceptionContext;
		}

		/// <summary>
		/// Call this method when creating a copy of an interception context in order to add new state
		/// to it. Using this method instead of calling the constructor directly ensures virtual dispatch
		/// so that the new type will have the same type (and any specialized state) as the context that
		/// is being cloned.
		/// </summary>
		/// <returns>A new context with all state copied.</returns>
		// Token: 0x06000AD9 RID: 2777 RVA: 0x0003732C File Offset: 0x0003552C
		protected virtual DbInterceptionContext Clone()
		{
			return new DbInterceptionContext(this);
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x00037334 File Offset: 0x00035534
		internal static DbInterceptionContext Combine(IEnumerable<DbInterceptionContext> interceptionContexts)
		{
			return new DbInterceptionContext(interceptionContexts);
		}

		/// <inheritdoc />
		// Token: 0x06000ADB RID: 2779 RVA: 0x0003733C File Offset: 0x0003553C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06000ADC RID: 2780 RVA: 0x00037344 File Offset: 0x00035544
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06000ADD RID: 2781 RVA: 0x0003734D File Offset: 0x0003554D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>
		/// Gets the <see cref="T:System.Type" /> of the current instance.
		/// </summary>
		/// <returns>The exact runtime type of the current instance.</returns>
		// Token: 0x06000ADE RID: 2782 RVA: 0x00037355 File Offset: 0x00035555
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x040002E8 RID: 744
		private readonly IList<DbContext> _dbContexts;

		// Token: 0x040002E9 RID: 745
		private readonly IList<ObjectContext> _objectContexts;

		// Token: 0x040002EA RID: 746
		private bool _isAsync;
	}
}
