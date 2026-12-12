using System;
using System.ComponentModel;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Infrastructure.Interception
{
	/// <summary>
	/// Represents contextual information associated with calls to property setters of type <typeparamref name="TValue" /> on a <see cref="T:System.Data.Common.DbConnection" />.
	/// </summary>
	/// <typeparam name="TValue">The type of the target property.</typeparam>
	// Token: 0x02000176 RID: 374
	public class DbConnectionPropertyInterceptionContext<TValue> : PropertyInterceptionContext<TValue>
	{
		/// <summary>
		/// Constructs a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbConnectionPropertyInterceptionContext`1" /> with no state.
		/// </summary>
		// Token: 0x06000C63 RID: 3171 RVA: 0x0003A8F6 File Offset: 0x00038AF6
		public DbConnectionPropertyInterceptionContext()
		{
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbConnectionPropertyInterceptionContext`1" /> by copying immutable state from the given
		/// interception context. Also see <see cref="M:System.Data.Entity.Infrastructure.Interception.DbConnectionPropertyInterceptionContext`1.Clone" />
		/// </summary>
		/// <param name="copyFrom">The context from which to copy state.</param>
		// Token: 0x06000C64 RID: 3172 RVA: 0x0003A8FE File Offset: 0x00038AFE
		public DbConnectionPropertyInterceptionContext(DbInterceptionContext copyFrom)
			: base(copyFrom)
		{
			Check.NotNull<DbInterceptionContext>(copyFrom, "copyFrom");
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbConnectionPropertyInterceptionContext`1" /> that contains all the contextual information in this
		/// interception context together with the given property value.
		/// </summary>
		/// <param name="value">The value that will be assigned to the target property.</param>
		/// <returns>A new interception context associated with the given property value.</returns>
		// Token: 0x06000C65 RID: 3173 RVA: 0x0003A913 File Offset: 0x00038B13
		public new DbConnectionPropertyInterceptionContext<TValue> WithValue(TValue value)
		{
			return (DbConnectionPropertyInterceptionContext<TValue>)base.WithValue(value);
		}

		/// <inheritdoc />
		// Token: 0x06000C66 RID: 3174 RVA: 0x0003A921 File Offset: 0x00038B21
		protected override DbInterceptionContext Clone()
		{
			return new DbConnectionPropertyInterceptionContext<TValue>(this);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbConnectionPropertyInterceptionContext`1" /> that contains all the contextual information in this
		/// interception context together with the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbInterceptionContext.IsAsync" /> flag set to true.
		/// </summary>
		/// <returns>A new interception context associated with the async flag set.</returns>
		// Token: 0x06000C67 RID: 3175 RVA: 0x0003A929 File Offset: 0x00038B29
		public new DbConnectionPropertyInterceptionContext<TValue> AsAsync()
		{
			return (DbConnectionPropertyInterceptionContext<TValue>)base.AsAsync();
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbConnectionPropertyInterceptionContext`1" /> that contains all the contextual information in this
		/// interception context with the addition of the given <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" />.
		/// </summary>
		/// <param name="context">The context to associate.</param>
		/// <returns>A new interception context associated with the given context.</returns>
		// Token: 0x06000C68 RID: 3176 RVA: 0x0003A936 File Offset: 0x00038B36
		public new DbConnectionPropertyInterceptionContext<TValue> WithDbContext(DbContext context)
		{
			Check.NotNull<DbContext>(context, "context");
			return (DbConnectionPropertyInterceptionContext<TValue>)base.WithDbContext(context);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbConnectionPropertyInterceptionContext`1" /> that contains all the contextual information in this
		/// interception context with the addition of the given <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" />.
		/// </summary>
		/// <param name="context">The context to associate.</param>
		/// <returns>A new interception context associated with the given context.</returns>
		// Token: 0x06000C69 RID: 3177 RVA: 0x0003A950 File Offset: 0x00038B50
		public new DbConnectionPropertyInterceptionContext<TValue> WithObjectContext(ObjectContext context)
		{
			Check.NotNull<ObjectContext>(context, "context");
			return (DbConnectionPropertyInterceptionContext<TValue>)base.WithObjectContext(context);
		}

		/// <inheritdoc />
		// Token: 0x06000C6A RID: 3178 RVA: 0x0003A96A File Offset: 0x00038B6A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06000C6B RID: 3179 RVA: 0x0003A972 File Offset: 0x00038B72
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06000C6C RID: 3180 RVA: 0x0003A97B File Offset: 0x00038B7B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <inheritdoc />
		// Token: 0x06000C6D RID: 3181 RVA: 0x0003A983 File Offset: 0x00038B83
		[EditorBrowsable(EditorBrowsableState.Never)]
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public new Type GetType()
		{
			return base.GetType();
		}
	}
}
