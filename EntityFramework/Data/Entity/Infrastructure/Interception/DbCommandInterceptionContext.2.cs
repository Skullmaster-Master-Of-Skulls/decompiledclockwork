using System;
using System.ComponentModel;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace System.Data.Entity.Infrastructure.Interception
{
	/// <summary>
	/// Represents contextual information associated with calls into <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbCommandInterceptor" />
	/// implementations including the result of the operation.
	/// </summary>
	/// <typeparam name="TResult">The type of the operation's results.</typeparam>
	/// <remarks>
	/// Instances of this class are publicly immutable for contextual information. To add
	/// contextual information use one of the With... or As... methods to create a new
	/// interception context containing the new information.
	/// </remarks>
	// Token: 0x02000179 RID: 377
	public class DbCommandInterceptionContext<TResult> : DbCommandInterceptionContext, IDbMutableInterceptionContext<TResult>, IDbMutableInterceptionContext
	{
		/// <summary>
		/// Constructs a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1" /> with no state.
		/// </summary>
		// Token: 0x06000C99 RID: 3225 RVA: 0x0003AECB File Offset: 0x000390CB
		public DbCommandInterceptionContext()
		{
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1" /> by copying immutable state from the given
		/// interception context. Also see <see cref="M:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1.Clone" />
		/// </summary>
		/// <param name="copyFrom">The context from which to copy state.</param>
		// Token: 0x06000C9A RID: 3226 RVA: 0x0003AEDE File Offset: 0x000390DE
		public DbCommandInterceptionContext(DbInterceptionContext copyFrom)
			: base(copyFrom)
		{
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000C9B RID: 3227 RVA: 0x0003AEF2 File Offset: 0x000390F2
		InterceptionContextMutableData IDbMutableInterceptionContext.MutableData
		{
			get
			{
				return this._mutableData;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000C9C RID: 3228 RVA: 0x0003AEFA File Offset: 0x000390FA
		InterceptionContextMutableData<TResult> IDbMutableInterceptionContext<TResult>.MutableData
		{
			get
			{
				return this._mutableData;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000C9D RID: 3229 RVA: 0x0003AF02 File Offset: 0x00039102
		internal InterceptionContextMutableData<TResult> MutableData
		{
			get
			{
				return this._mutableData;
			}
		}

		/// <summary>
		/// If execution of the operation completes without throwing, then this property will contain
		/// the result of the operation. If the operation was suppressed or did not fail, then this property
		/// will always contain the default value for the generic type.
		/// </summary>
		/// <remarks>
		/// When an operation operation completes without throwing both this property and the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1.Result" />
		/// property are set. However, the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1.Result" /> property can be set or changed by interceptors,
		/// while this property will always represent the actual result returned by the operation, if any.
		/// </remarks>
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000C9E RID: 3230 RVA: 0x0003AF0A File Offset: 0x0003910A
		public TResult OriginalResult
		{
			get
			{
				return this._mutableData.OriginalResult;
			}
		}

		/// <summary>
		/// If this property is set before the operation has executed, then execution of the operation will
		/// be suppressed and the set result will be returned instead. Otherwise, if the operation succeeds, then
		/// this property will be set to the returned result. In either case, interceptors that run
		/// after the operation can change this property to change the result that will be returned.
		/// </summary>
		/// <remarks>
		/// When an operation operation completes without throwing both this property and the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1.OriginalResult" />
		/// property are set. However, this property can be set or changed by interceptors, while the
		/// <see cref="P:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1.OriginalResult" /> property will always represent the actual result returned by the
		/// operation, if any.
		/// </remarks>
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000C9F RID: 3231 RVA: 0x0003AF17 File Offset: 0x00039117
		// (set) Token: 0x06000CA0 RID: 3232 RVA: 0x0003AF24 File Offset: 0x00039124
		public TResult Result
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
		/// When true, this flag indicates that that execution of the operation has been suppressed by
		/// one of the interceptors. This can be done before the operation has executed by calling
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1.SuppressExecution" />, by setting an <see cref="P:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1.Exception" /> to be thrown, or
		/// by setting the operation result using <see cref="P:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1.Result" />.
		/// </summary>
		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000CA1 RID: 3233 RVA: 0x0003AF32 File Offset: 0x00039132
		public bool IsExecutionSuppressed
		{
			get
			{
				return this._mutableData.IsExecutionSuppressed;
			}
		}

		/// <summary>
		/// Gets or sets a value containing arbitrary user-specified state information associated with the operation.
		/// </summary>
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000CA2 RID: 3234 RVA: 0x0003AF3F File Offset: 0x0003913F
		// (set) Token: 0x06000CA3 RID: 3235 RVA: 0x0003AF4C File Offset: 0x0003914C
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

		/// <summary>
		/// Prevents the operation from being executed if called before the operation has executed.
		/// </summary>
		/// <exception cref="T:System.InvalidOperationException">
		/// Thrown if this method is called after the operation has already executed.
		/// </exception>
		// Token: 0x06000CA4 RID: 3236 RVA: 0x0003AF5A File Offset: 0x0003915A
		public void SuppressExecution()
		{
			this._mutableData.SuppressExecution();
		}

		/// <summary>
		/// If execution of the operation fails, then this property will contain the exception that was
		/// thrown. If the operation was suppressed or did not fail, then this property will always be null.
		/// </summary>
		/// <remarks>
		/// When an operation fails both this property and the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1.Exception" /> property are set
		/// to the exception that was thrown. However, the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1.Exception" /> property can be set or
		/// changed by interceptors, while this property will always represent the original exception thrown.
		/// </remarks>
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x0003AF67 File Offset: 0x00039167
		public Exception OriginalException
		{
			get
			{
				return this._mutableData.OriginalException;
			}
		}

		/// <summary>
		/// If this property is set before the operation has executed, then execution of the operation will
		/// be suppressed and the set exception will be thrown instead. Otherwise, if the operation fails, then
		/// this property will be set to the exception that was thrown. In either case, interceptors that run
		/// after the operation can change this property to change the exception that will be thrown, or set this
		/// property to null to cause no exception to be thrown at all.
		/// </summary>
		/// <remarks>
		/// When an operation fails both this property and the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1.OriginalException" /> property are set
		/// to the exception that was thrown. However, the this property can be set or changed by
		/// interceptors, while the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1.OriginalException" /> property will always represent
		/// the original exception thrown.
		/// </remarks>
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000CA6 RID: 3238 RVA: 0x0003AF74 File Offset: 0x00039174
		// (set) Token: 0x06000CA7 RID: 3239 RVA: 0x0003AF81 File Offset: 0x00039181
		public Exception Exception
		{
			get
			{
				return this._mutableData.Exception;
			}
			set
			{
				this._mutableData.Exception = value;
			}
		}

		/// <summary>
		/// Set to the status of the <see cref="T:System.Threading.Tasks.Task`1" /> after an async operation has finished. Not used for
		/// synchronous operations.
		/// </summary>
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000CA8 RID: 3240 RVA: 0x0003AF8F File Offset: 0x0003918F
		public TaskStatus TaskStatus
		{
			get
			{
				return this._mutableData.TaskStatus;
			}
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1" /> that contains all the contextual information in this
		/// interception context together with the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbInterceptionContext.IsAsync" /> flag set to true.
		/// </summary>
		/// <returns>A new interception context associated with the async flag set.</returns>
		// Token: 0x06000CA9 RID: 3241 RVA: 0x0003AF9C File Offset: 0x0003919C
		public new DbCommandInterceptionContext<TResult> AsAsync()
		{
			return (DbCommandInterceptionContext<TResult>)base.AsAsync();
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1" /> that contains all the contextual information in this
		/// interception context together with the given <see cref="T:System.Data.CommandBehavior" />.
		/// </summary>
		/// <param name="commandBehavior">The command behavior to associate.</param>
		/// <returns>A new interception context associated with the given command behavior.</returns>
		// Token: 0x06000CAA RID: 3242 RVA: 0x0003AFA9 File Offset: 0x000391A9
		public new DbCommandInterceptionContext<TResult> WithCommandBehavior(CommandBehavior commandBehavior)
		{
			return (DbCommandInterceptionContext<TResult>)base.WithCommandBehavior(commandBehavior);
		}

		/// <inheritdoc />
		// Token: 0x06000CAB RID: 3243 RVA: 0x0003AFB7 File Offset: 0x000391B7
		protected override DbInterceptionContext Clone()
		{
			return new DbCommandInterceptionContext<TResult>(this);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1" /> that contains all the contextual information in this
		/// interception context with the addition of the given <see cref="T:System.Data.Entity.DbContext" />.
		/// </summary>
		/// <param name="context">The context to associate.</param>
		/// <returns>A new interception context associated with the given context.</returns>
		// Token: 0x06000CAC RID: 3244 RVA: 0x0003AFBF File Offset: 0x000391BF
		public new DbCommandInterceptionContext<TResult> WithDbContext(DbContext context)
		{
			Check.NotNull<DbContext>(context, "context");
			return (DbCommandInterceptionContext<TResult>)base.WithDbContext(context);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbCommandInterceptionContext`1" /> that contains all the contextual information in this
		/// interception context with the addition of the given <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" />.
		/// </summary>
		/// <param name="context">The context to associate.</param>
		/// <returns>A new interception context associated with the given context.</returns>
		// Token: 0x06000CAD RID: 3245 RVA: 0x0003AFD9 File Offset: 0x000391D9
		public new DbCommandInterceptionContext<TResult> WithObjectContext(ObjectContext context)
		{
			Check.NotNull<ObjectContext>(context, "context");
			return (DbCommandInterceptionContext<TResult>)base.WithObjectContext(context);
		}

		/// <inheritdoc />
		// Token: 0x06000CAE RID: 3246 RVA: 0x0003AFF3 File Offset: 0x000391F3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06000CAF RID: 3247 RVA: 0x0003AFFB File Offset: 0x000391FB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06000CB0 RID: 3248 RVA: 0x0003B004 File Offset: 0x00039204
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <inheritdoc />
		// Token: 0x06000CB1 RID: 3249 RVA: 0x0003B00C File Offset: 0x0003920C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x0400035A RID: 858
		private readonly InterceptionContextMutableData<TResult> _mutableData = new InterceptionContextMutableData<TResult>();
	}
}
