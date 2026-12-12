using System;
using System.ComponentModel;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace System.Data.Entity.Infrastructure.Interception
{
	/// <summary>
	/// Represents contextual information associated with calls with return type <typeparamref name="TResult" />.
	/// </summary>
	/// <typeparam name="TResult">The return type of the target method.</typeparam>
	// Token: 0x0200016A RID: 362
	public abstract class MutableInterceptionContext<TResult> : DbInterceptionContext, IDbMutableInterceptionContext<TResult>, IDbMutableInterceptionContext
	{
		/// <summary>
		/// Constructs a new <see cref="T:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext`1" /> with no state.
		/// </summary>
		// Token: 0x06000B9E RID: 2974 RVA: 0x0003982C File Offset: 0x00037A2C
		protected MutableInterceptionContext()
		{
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext`1" /> by copying immutable state from the given
		/// interception context. Also see <see cref="M:System.Data.Entity.Infrastructure.Interception.DbInterceptionContext.Clone" />
		/// </summary>
		/// <param name="copyFrom">The context from which to copy state.</param>
		// Token: 0x06000B9F RID: 2975 RVA: 0x0003983F File Offset: 0x00037A3F
		protected MutableInterceptionContext(DbInterceptionContext copyFrom)
			: base(copyFrom)
		{
			Check.NotNull<DbInterceptionContext>(copyFrom, "copyFrom");
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x0003985F File Offset: 0x00037A5F
		InterceptionContextMutableData<TResult> IDbMutableInterceptionContext<TResult>.MutableData
		{
			get
			{
				return this._mutableData;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000BA1 RID: 2977 RVA: 0x00039867 File Offset: 0x00037A67
		InterceptionContextMutableData IDbMutableInterceptionContext.MutableData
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
		/// When an operation operation completes without throwing both this property and the <see cref="P:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext`1.Result" />
		/// property are set. However, the <see cref="P:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext`1.Result" /> property can be set or changed by interceptors,
		/// while this property will always represent the actual result returned by the operation, if any.
		/// </remarks>
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000BA2 RID: 2978 RVA: 0x0003986F File Offset: 0x00037A6F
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
		/// When an operation operation completes without throwing both this property and the <see cref="P:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext`1.OriginalResult" />
		/// property are set. However, this property can be set or changed by interceptors, while the
		/// <see cref="P:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext`1.OriginalResult" /> property will always represent the actual result returned by the
		/// operation, if any.
		/// </remarks>
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x0003987C File Offset: 0x00037A7C
		// (set) Token: 0x06000BA4 RID: 2980 RVA: 0x00039889 File Offset: 0x00037A89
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
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext`1.SuppressExecution" />, by setting an <see cref="P:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext`1.Exception" /> to be thrown, or
		/// by setting the operation result using <see cref="P:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext`1.Result" />.
		/// </summary>
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000BA5 RID: 2981 RVA: 0x00039897 File Offset: 0x00037A97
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
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000BA6 RID: 2982 RVA: 0x000398A4 File Offset: 0x00037AA4
		// (set) Token: 0x06000BA7 RID: 2983 RVA: 0x000398B1 File Offset: 0x00037AB1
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
		// Token: 0x06000BA8 RID: 2984 RVA: 0x000398BF File Offset: 0x00037ABF
		public void SuppressExecution()
		{
			this._mutableData.SuppressExecution();
		}

		/// <summary>
		/// If execution of the operation fails, then this property will contain the exception that was
		/// thrown. If the operation was suppressed or did not fail, then this property will always be null.
		/// </summary>
		/// <remarks>
		/// When an operation fails both this property and the <see cref="P:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext`1.Exception" /> property are set
		/// to the exception that was thrown. However, the <see cref="P:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext`1.Exception" /> property can be set or
		/// changed by interceptors, while this property will always represent the original exception thrown.
		/// </remarks>
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x000398CC File Offset: 0x00037ACC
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
		/// When an operation fails both this property and the <see cref="P:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext`1.OriginalException" /> property are set
		/// to the exception that was thrown. However, the this property can be set or changed by
		/// interceptors, while the <see cref="P:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext`1.OriginalException" /> property will always represent
		/// the original exception thrown.
		/// </remarks>
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000BAA RID: 2986 RVA: 0x000398D9 File Offset: 0x00037AD9
		// (set) Token: 0x06000BAB RID: 2987 RVA: 0x000398E6 File Offset: 0x00037AE6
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
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000BAC RID: 2988 RVA: 0x000398F4 File Offset: 0x00037AF4
		public TaskStatus TaskStatus
		{
			get
			{
				return this._mutableData.TaskStatus;
			}
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext`1" /> that contains all the contextual information in this
		/// interception context together with the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbInterceptionContext.IsAsync" /> flag set to true.
		/// </summary>
		/// <returns>A new interception context associated with the async flag set.</returns>
		// Token: 0x06000BAD RID: 2989 RVA: 0x00039901 File Offset: 0x00037B01
		public new MutableInterceptionContext<TResult> AsAsync()
		{
			return (MutableInterceptionContext<TResult>)base.AsAsync();
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext`1" /> that contains all the contextual information in this
		/// interception context with the addition of the given <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" />.
		/// </summary>
		/// <param name="context">The context to associate.</param>
		/// <returns>A new interception context associated with the given context.</returns>
		// Token: 0x06000BAE RID: 2990 RVA: 0x0003990E File Offset: 0x00037B0E
		public new MutableInterceptionContext<TResult> WithDbContext(DbContext context)
		{
			Check.NotNull<DbContext>(context, "context");
			return (MutableInterceptionContext<TResult>)base.WithDbContext(context);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext`1" /> that contains all the contextual information in this
		/// interception context with the addition of the given <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" />.
		/// </summary>
		/// <param name="context">The context to associate.</param>
		/// <returns>A new interception context associated with the given context.</returns>
		// Token: 0x06000BAF RID: 2991 RVA: 0x00039928 File Offset: 0x00037B28
		public new MutableInterceptionContext<TResult> WithObjectContext(ObjectContext context)
		{
			Check.NotNull<ObjectContext>(context, "context");
			return (MutableInterceptionContext<TResult>)base.WithObjectContext(context);
		}

		/// <inheritdoc />
		// Token: 0x06000BB0 RID: 2992 RVA: 0x00039942 File Offset: 0x00037B42
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06000BB1 RID: 2993 RVA: 0x0003994A File Offset: 0x00037B4A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06000BB2 RID: 2994 RVA: 0x00039953 File Offset: 0x00037B53
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <inheritdoc />
		// Token: 0x06000BB3 RID: 2995 RVA: 0x0003995B File Offset: 0x00037B5B
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x0400033C RID: 828
		private readonly InterceptionContextMutableData<TResult> _mutableData = new InterceptionContextMutableData<TResult>();
	}
}
