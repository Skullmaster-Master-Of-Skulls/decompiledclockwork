using System;
using System.ComponentModel;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace System.Data.Entity.Infrastructure.Interception
{
	/// <summary>
	/// Represents contextual information associated with calls that don't return any results.
	/// </summary>
	// Token: 0x02000173 RID: 371
	public abstract class MutableInterceptionContext : DbInterceptionContext, IDbMutableInterceptionContext
	{
		/// <summary>
		/// Constructs a new <see cref="T:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext" /> with no state.
		/// </summary>
		// Token: 0x06000C30 RID: 3120 RVA: 0x0003A5FD File Offset: 0x000387FD
		protected MutableInterceptionContext()
		{
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext" /> by copying immutable state from the given
		/// interception context. Also see <see cref="M:System.Data.Entity.Infrastructure.Interception.DbInterceptionContext.Clone" />
		/// </summary>
		/// <param name="copyFrom">The context from which to copy state.</param>
		// Token: 0x06000C31 RID: 3121 RVA: 0x0003A610 File Offset: 0x00038810
		protected MutableInterceptionContext(DbInterceptionContext copyFrom)
			: base(copyFrom)
		{
			Check.NotNull<DbInterceptionContext>(copyFrom, "copyFrom");
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000C32 RID: 3122 RVA: 0x0003A630 File Offset: 0x00038830
		InterceptionContextMutableData IDbMutableInterceptionContext.MutableData
		{
			get
			{
				return this._mutableData;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000C33 RID: 3123 RVA: 0x0003A638 File Offset: 0x00038838
		internal InterceptionContextMutableData MutableData
		{
			get
			{
				return this._mutableData;
			}
		}

		/// <summary>
		/// When true, this flag indicates that that execution of the operation has been suppressed by
		/// one of the interceptors. This can be done before the operation has executed by calling
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext.SuppressExecution" /> or by setting an <see cref="P:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext.Exception" /> to be thrown
		/// </summary>
		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000C34 RID: 3124 RVA: 0x0003A640 File Offset: 0x00038840
		public bool IsExecutionSuppressed
		{
			get
			{
				return this._mutableData.IsExecutionSuppressed;
			}
		}

		/// <summary>
		/// Prevents the operation from being executed if called before the operation has executed.
		/// </summary>
		/// <exception cref="T:System.InvalidOperationException">
		/// Thrown if this method is called after the operation has already executed.
		/// </exception>
		// Token: 0x06000C35 RID: 3125 RVA: 0x0003A64D File Offset: 0x0003884D
		public void SuppressExecution()
		{
			this._mutableData.SuppressExecution();
		}

		/// <summary>
		/// If execution of the operation fails, then this property will contain the exception that was
		/// thrown. If the operation was suppressed or did not fail, then this property will always be null.
		/// </summary>
		/// <remarks>
		/// When an operation fails both this property and the <see cref="P:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext.Exception" /> property are set
		/// to the exception that was thrown. However, the <see cref="P:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext.Exception" /> property can be set or
		/// changed by interceptors, while this property will always represent the original exception thrown.
		/// </remarks>
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000C36 RID: 3126 RVA: 0x0003A65A File Offset: 0x0003885A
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
		/// When an operation fails both this property and the <see cref="P:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext.OriginalException" /> property are set
		/// to the exception that was thrown. However, the this property can be set or changed by
		/// interceptors, while the <see cref="P:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext.OriginalException" /> property will always represent
		/// the original exception thrown.
		/// </remarks>
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000C37 RID: 3127 RVA: 0x0003A667 File Offset: 0x00038867
		// (set) Token: 0x06000C38 RID: 3128 RVA: 0x0003A674 File Offset: 0x00038874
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
		/// Set to the status of the <see cref="T:System.Threading.Tasks.Task" /> after an async operation has finished. Not used for
		/// synchronous operations.
		/// </summary>
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000C39 RID: 3129 RVA: 0x0003A682 File Offset: 0x00038882
		public TaskStatus TaskStatus
		{
			get
			{
				return this._mutableData.TaskStatus;
			}
		}

		/// <summary>
		/// Gets or sets a value containing arbitrary user-specified state information associated with the operation.
		/// </summary>
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000C3A RID: 3130 RVA: 0x0003A68F File Offset: 0x0003888F
		// (set) Token: 0x06000C3B RID: 3131 RVA: 0x0003A69C File Offset: 0x0003889C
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
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext" /> that contains all the contextual information in this
		/// interception context together with the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbInterceptionContext.IsAsync" /> flag set to true.
		/// </summary>
		/// <returns>A new interception context associated with the async flag set.</returns>
		// Token: 0x06000C3C RID: 3132 RVA: 0x0003A6AA File Offset: 0x000388AA
		public new MutableInterceptionContext AsAsync()
		{
			return (MutableInterceptionContext)base.AsAsync();
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext" /> that contains all the contextual information in this
		/// interception context with the addition of the given <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" />.
		/// </summary>
		/// <param name="context">The context to associate.</param>
		/// <returns>A new interception context associated with the given context.</returns>
		// Token: 0x06000C3D RID: 3133 RVA: 0x0003A6B7 File Offset: 0x000388B7
		public new MutableInterceptionContext WithDbContext(DbContext context)
		{
			Check.NotNull<DbContext>(context, "context");
			return (MutableInterceptionContext)base.WithDbContext(context);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.MutableInterceptionContext" /> that contains all the contextual information in this
		/// interception context with the addition of the given <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" />.
		/// </summary>
		/// <param name="context">The context to associate.</param>
		/// <returns>A new interception context associated with the given context.</returns>
		// Token: 0x06000C3E RID: 3134 RVA: 0x0003A6D1 File Offset: 0x000388D1
		public new MutableInterceptionContext WithObjectContext(ObjectContext context)
		{
			Check.NotNull<ObjectContext>(context, "context");
			return (MutableInterceptionContext)base.WithObjectContext(context);
		}

		/// <inheritdoc />
		// Token: 0x06000C3F RID: 3135 RVA: 0x0003A6EB File Offset: 0x000388EB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06000C40 RID: 3136 RVA: 0x0003A6F3 File Offset: 0x000388F3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06000C41 RID: 3137 RVA: 0x0003A6FC File Offset: 0x000388FC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <inheritdoc />
		// Token: 0x06000C42 RID: 3138 RVA: 0x0003A704 File Offset: 0x00038904
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x04000343 RID: 835
		private readonly InterceptionContextMutableData _mutableData = new InterceptionContextMutableData();
	}
}
