using System;
using System.ComponentModel;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace System.Data.Entity.Infrastructure.Interception
{
	/// <summary>
	/// Represents contextual information associated with calls to property setters of type <typeparamref name="TValue" />.
	/// </summary>
	/// <remarks>
	/// An instance of this class is passed to the dispatch methods and does not contain mutable information such as
	/// the result of the operation. This mutable information is obtained from the <see cref="T:System.Data.Entity.Infrastructure.Interception.PropertyInterceptionContext`1" />
	/// that is passed to the interceptors. Instances of this class are publicly immutable. To add contextual information
	/// use one of the With... or As... methods to create a new interception context containing the new information.
	/// </remarks>
	/// <typeparam name="TValue">The type of the target property.</typeparam>
	// Token: 0x02000175 RID: 373
	public class PropertyInterceptionContext<TValue> : DbInterceptionContext, IDbMutableInterceptionContext
	{
		/// <summary>
		/// Constructs a new <see cref="T:System.Data.Entity.Infrastructure.Interception.PropertyInterceptionContext`1" /> with no state.
		/// </summary>
		// Token: 0x06000C4D RID: 3149 RVA: 0x0003A793 File Offset: 0x00038993
		public PropertyInterceptionContext()
		{
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.PropertyInterceptionContext`1" /> by copying immutable state from the given
		/// interception context. Also see <see cref="M:System.Data.Entity.Infrastructure.Interception.PropertyInterceptionContext`1.Clone" />
		/// </summary>
		/// <param name="copyFrom">The context from which to copy state.</param>
		// Token: 0x06000C4E RID: 3150 RVA: 0x0003A7A8 File Offset: 0x000389A8
		public PropertyInterceptionContext(DbInterceptionContext copyFrom)
			: base(copyFrom)
		{
			Check.NotNull<DbInterceptionContext>(copyFrom, "copyFrom");
			PropertyInterceptionContext<TValue> propertyInterceptionContext = copyFrom as PropertyInterceptionContext<TValue>;
			if (propertyInterceptionContext != null)
			{
				this._value = propertyInterceptionContext._value;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000C4F RID: 3151 RVA: 0x0003A7E9 File Offset: 0x000389E9
		InterceptionContextMutableData IDbMutableInterceptionContext.MutableData
		{
			get
			{
				return this._mutableData;
			}
		}

		/// <summary>
		/// The value that will be assigned to the target property.
		/// </summary>
		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000C50 RID: 3152 RVA: 0x0003A7F1 File Offset: 0x000389F1
		public TValue Value
		{
			get
			{
				return this._value;
			}
		}

		/// <summary>
		/// Gets or sets a value containing arbitrary user-specified state information associated with the operation.
		/// </summary>
		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000C51 RID: 3153 RVA: 0x0003A7F9 File Offset: 0x000389F9
		// (set) Token: 0x06000C52 RID: 3154 RVA: 0x0003A806 File Offset: 0x00038A06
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
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.BeginTransactionInterceptionContext" /> that contains all the contextual information in this
		/// interception context together with the given property value.
		/// </summary>
		/// <param name="value">The value that will be assigned to the target property.</param>
		/// <returns>A new interception context associated with the given property value.</returns>
		// Token: 0x06000C53 RID: 3155 RVA: 0x0003A814 File Offset: 0x00038A14
		public PropertyInterceptionContext<TValue> WithValue(TValue value)
		{
			PropertyInterceptionContext<TValue> propertyInterceptionContext = this.TypedClone();
			propertyInterceptionContext._value = value;
			return propertyInterceptionContext;
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x0003A830 File Offset: 0x00038A30
		private PropertyInterceptionContext<TValue> TypedClone()
		{
			return (PropertyInterceptionContext<TValue>)this.Clone();
		}

		/// <inheritdoc />
		// Token: 0x06000C55 RID: 3157 RVA: 0x0003A83D File Offset: 0x00038A3D
		protected override DbInterceptionContext Clone()
		{
			return new PropertyInterceptionContext<TValue>(this);
		}

		/// <summary>
		/// When true, this flag indicates that that execution of the operation has been suppressed by
		/// one of the interceptors. This can be done before the operation has executed by calling
		/// <see cref="M:System.Data.Entity.Infrastructure.Interception.PropertyInterceptionContext`1.SuppressExecution" /> or by setting an <see cref="P:System.Data.Entity.Infrastructure.Interception.PropertyInterceptionContext`1.Exception" /> to be thrown
		/// </summary>
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000C56 RID: 3158 RVA: 0x0003A845 File Offset: 0x00038A45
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
		// Token: 0x06000C57 RID: 3159 RVA: 0x0003A852 File Offset: 0x00038A52
		public void SuppressExecution()
		{
			this._mutableData.SuppressExecution();
		}

		/// <summary>
		/// If execution of the operation fails, then this property will contain the exception that was
		/// thrown. If the operation was suppressed or did not fail, then this property will always be null.
		/// </summary>
		/// <remarks>
		/// When an operation fails both this property and the <see cref="P:System.Data.Entity.Infrastructure.Interception.PropertyInterceptionContext`1.Exception" /> property are set
		/// to the exception that was thrown. However, the <see cref="P:System.Data.Entity.Infrastructure.Interception.PropertyInterceptionContext`1.Exception" /> property can be set or
		/// changed by interceptors, while this property will always represent the original exception thrown.
		/// </remarks>
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000C58 RID: 3160 RVA: 0x0003A85F File Offset: 0x00038A5F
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
		/// When an operation fails both this property and the <see cref="P:System.Data.Entity.Infrastructure.Interception.PropertyInterceptionContext`1.OriginalException" /> property are set
		/// to the exception that was thrown. However, the this property can be set or changed by
		/// interceptors, while the <see cref="P:System.Data.Entity.Infrastructure.Interception.PropertyInterceptionContext`1.OriginalException" /> property will always represent
		/// the original exception thrown.
		/// </remarks>
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x0003A86C File Offset: 0x00038A6C
		// (set) Token: 0x06000C5A RID: 3162 RVA: 0x0003A879 File Offset: 0x00038A79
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
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000C5B RID: 3163 RVA: 0x0003A887 File Offset: 0x00038A87
		public TaskStatus TaskStatus
		{
			get
			{
				return this._mutableData.TaskStatus;
			}
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.PropertyInterceptionContext`1" /> that contains all the contextual information in this
		/// interception context together with the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbInterceptionContext.IsAsync" /> flag set to true.
		/// </summary>
		/// <returns>A new interception context associated with the async flag set.</returns>
		// Token: 0x06000C5C RID: 3164 RVA: 0x0003A894 File Offset: 0x00038A94
		public new PropertyInterceptionContext<TValue> AsAsync()
		{
			return (PropertyInterceptionContext<TValue>)base.AsAsync();
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.PropertyInterceptionContext`1" /> that contains all the contextual information in this
		/// interception context with the addition of the given <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" />.
		/// </summary>
		/// <param name="context">The context to associate.</param>
		/// <returns>A new interception context associated with the given context.</returns>
		// Token: 0x06000C5D RID: 3165 RVA: 0x0003A8A1 File Offset: 0x00038AA1
		public new PropertyInterceptionContext<TValue> WithDbContext(DbContext context)
		{
			Check.NotNull<DbContext>(context, "context");
			return (PropertyInterceptionContext<TValue>)base.WithDbContext(context);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.PropertyInterceptionContext`1" /> that contains all the contextual information in this
		/// interception context with the addition of the given <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" />.
		/// </summary>
		/// <param name="context">The context to associate.</param>
		/// <returns>A new interception context associated with the given context.</returns>
		// Token: 0x06000C5E RID: 3166 RVA: 0x0003A8BB File Offset: 0x00038ABB
		public new PropertyInterceptionContext<TValue> WithObjectContext(ObjectContext context)
		{
			Check.NotNull<ObjectContext>(context, "context");
			return (PropertyInterceptionContext<TValue>)base.WithObjectContext(context);
		}

		/// <inheritdoc />
		// Token: 0x06000C5F RID: 3167 RVA: 0x0003A8D5 File Offset: 0x00038AD5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06000C60 RID: 3168 RVA: 0x0003A8DD File Offset: 0x00038ADD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06000C61 RID: 3169 RVA: 0x0003A8E6 File Offset: 0x00038AE6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <inheritdoc />
		// Token: 0x06000C62 RID: 3170 RVA: 0x0003A8EE File Offset: 0x00038AEE
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x04000344 RID: 836
		private readonly InterceptionContextMutableData _mutableData = new InterceptionContextMutableData();

		// Token: 0x04000345 RID: 837
		private TValue _value;
	}
}
