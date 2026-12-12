using System;
using System.ComponentModel;
using System.Data.Entity.Core.Common.CommandTrees;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Infrastructure.Interception
{
	/// <summary>
	/// Represents contextual information associated with calls into <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbCommandTreeInterceptor" />
	/// implementations.
	/// </summary>
	/// <remarks>
	/// Instances of this class are publicly immutable for contextual information. To add
	/// contextual information use one of the With... or As... methods to create a new
	/// interception context containing the new information.
	/// </remarks>
	// Token: 0x0200017C RID: 380
	public class DbCommandTreeInterceptionContext : DbInterceptionContext, IDbMutableInterceptionContext<DbCommandTree>, IDbMutableInterceptionContext
	{
		/// <summary>
		/// Constructs a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbCommandTreeInterceptionContext" /> with no state.
		/// </summary>
		// Token: 0x06000CBD RID: 3261 RVA: 0x0003B07D File Offset: 0x0003927D
		public DbCommandTreeInterceptionContext()
		{
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbCommandTreeInterceptionContext" /> by copying state from the given
		/// interception context. Also see <see cref="M:System.Data.Entity.Infrastructure.Interception.DbCommandTreeInterceptionContext.Clone" />
		/// </summary>
		/// <param name="copyFrom">The context from which to copy state.</param>
		// Token: 0x06000CBE RID: 3262 RVA: 0x0003B090 File Offset: 0x00039290
		public DbCommandTreeInterceptionContext(DbInterceptionContext copyFrom)
			: base(copyFrom)
		{
			Check.NotNull<DbInterceptionContext>(copyFrom, "copyFrom");
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000CBF RID: 3263 RVA: 0x0003B0B0 File Offset: 0x000392B0
		internal InterceptionContextMutableData<DbCommandTree> MutableData
		{
			get
			{
				return this._mutableData;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x0003B0B8 File Offset: 0x000392B8
		InterceptionContextMutableData<DbCommandTree> IDbMutableInterceptionContext<DbCommandTree>.MutableData
		{
			get
			{
				return this._mutableData;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000CC1 RID: 3265 RVA: 0x0003B0C0 File Offset: 0x000392C0
		InterceptionContextMutableData IDbMutableInterceptionContext.MutableData
		{
			get
			{
				return this._mutableData;
			}
		}

		/// <summary>
		/// The original tree created by Entity Framework. Interceptors can change the
		/// <see cref="P:System.Data.Entity.Infrastructure.Interception.DbCommandTreeInterceptionContext.Result" /> property to change the tree that will be used, but the
		/// <see cref="P:System.Data.Entity.Infrastructure.Interception.DbCommandTreeInterceptionContext.OriginalResult" /> will always be the tree created by Entity Framework.
		/// </summary>
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x0003B0C8 File Offset: 0x000392C8
		public DbCommandTree OriginalResult
		{
			get
			{
				return this._mutableData.OriginalResult;
			}
		}

		/// <summary>
		/// The command tree that will be used by Entity Framework. This starts as the tree contained in the 
		/// the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbCommandTreeInterceptionContext.OriginalResult" /> property but can be set by interceptors to change
		/// the tree that will be used by Entity Framework.
		/// </summary>
		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000CC3 RID: 3267 RVA: 0x0003B0D5 File Offset: 0x000392D5
		// (set) Token: 0x06000CC4 RID: 3268 RVA: 0x0003B0E2 File Offset: 0x000392E2
		public DbCommandTree Result
		{
			get
			{
				return this._mutableData.Result;
			}
			set
			{
				this._mutableData.Result = value;
			}
		}

		/// <summary>
		/// Gets or sets a value containing arbitrary user-specified state information associated with the operation.
		/// </summary>
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000CC5 RID: 3269 RVA: 0x0003B0F0 File Offset: 0x000392F0
		// (set) Token: 0x06000CC6 RID: 3270 RVA: 0x0003B0FD File Offset: 0x000392FD
		public object UserState
		{
			get
			{
				return this._mutableData.UserState;
			}
			set
			{
				this._mutableData.UserState = value;
			}
		}

		/// <inheritdoc />
		// Token: 0x06000CC7 RID: 3271 RVA: 0x0003B10B File Offset: 0x0003930B
		protected override DbInterceptionContext Clone()
		{
			return new DbCommandTreeInterceptionContext(this);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbCommandTreeInterceptionContext" /> that contains all the contextual information in this
		/// interception context with the addition of the given <see cref="T:System.Data.Entity.DbContext" />.
		/// </summary>
		/// <param name="context">The context to associate.</param>
		/// <returns>A new interception context associated with the given context.</returns>
		// Token: 0x06000CC8 RID: 3272 RVA: 0x0003B113 File Offset: 0x00039313
		public new DbCommandTreeInterceptionContext WithDbContext(DbContext context)
		{
			Check.NotNull<DbContext>(context, "context");
			return (DbCommandTreeInterceptionContext)base.WithDbContext(context);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbCommandTreeInterceptionContext" /> that contains all the contextual information in this
		/// interception context with the addition of the given <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" />.
		/// </summary>
		/// <param name="context">The context to associate.</param>
		/// <returns>A new interception context associated with the given context.</returns>
		// Token: 0x06000CC9 RID: 3273 RVA: 0x0003B12D File Offset: 0x0003932D
		public new DbCommandTreeInterceptionContext WithObjectContext(ObjectContext context)
		{
			Check.NotNull<ObjectContext>(context, "context");
			return (DbCommandTreeInterceptionContext)base.WithObjectContext(context);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbCommandTreeInterceptionContext" /> that contains all the contextual information in this
		/// interception context the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbInterceptionContext.IsAsync" /> flag set to true.
		/// </summary>
		/// <returns>A new interception context associated with the async flag set.</returns>
		// Token: 0x06000CCA RID: 3274 RVA: 0x0003B147 File Offset: 0x00039347
		public new DbCommandTreeInterceptionContext AsAsync()
		{
			return (DbCommandTreeInterceptionContext)base.AsAsync();
		}

		/// <inheritdoc />
		// Token: 0x06000CCB RID: 3275 RVA: 0x0003B154 File Offset: 0x00039354
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06000CCC RID: 3276 RVA: 0x0003B15C File Offset: 0x0003935C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06000CCD RID: 3277 RVA: 0x0003B165 File Offset: 0x00039365
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <inheritdoc />
		// Token: 0x06000CCE RID: 3278 RVA: 0x0003B16D File Offset: 0x0003936D
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x0400035D RID: 861
		private readonly InterceptionContextMutableData<DbCommandTree> _mutableData = new InterceptionContextMutableData<DbCommandTree>();
	}
}
