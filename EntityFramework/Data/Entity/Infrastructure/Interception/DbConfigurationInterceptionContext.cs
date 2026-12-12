using System;
using System.ComponentModel;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Infrastructure.Interception
{
	/// <summary>
	/// Represents contextual information associated with calls into <see cref="T:System.Data.Entity.Infrastructure.Interception.IDbConfigurationInterceptor" />
	/// implementations.
	/// </summary>
	/// <remarks>
	/// Instances of this class are publicly immutable for contextual information. To add
	/// contextual information use one of the With... or As... methods to create a new
	/// interception context containing the new information.
	/// </remarks>
	// Token: 0x0200014D RID: 333
	public class DbConfigurationInterceptionContext : DbInterceptionContext
	{
		/// <summary>
		/// Constructs a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbConfigurationInterceptionContext" /> with no state.
		/// </summary>
		// Token: 0x06000AE6 RID: 2790 RVA: 0x0003735D File Offset: 0x0003555D
		public DbConfigurationInterceptionContext()
		{
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbConfigurationInterceptionContext" /> by copying state from the given
		/// interception context. Also see <see cref="M:System.Data.Entity.Infrastructure.Interception.DbConfigurationInterceptionContext.Clone" />
		/// </summary>
		/// <param name="copyFrom">The context from which to copy state.</param>
		// Token: 0x06000AE7 RID: 2791 RVA: 0x00037365 File Offset: 0x00035565
		public DbConfigurationInterceptionContext(DbInterceptionContext copyFrom)
			: base(copyFrom)
		{
			Check.NotNull<DbInterceptionContext>(copyFrom, "copyFrom");
		}

		/// <inheritdoc />
		// Token: 0x06000AE8 RID: 2792 RVA: 0x0003737A File Offset: 0x0003557A
		protected override DbInterceptionContext Clone()
		{
			return new DbConfigurationInterceptionContext(this);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbConfigurationInterceptionContext" /> that contains all the contextual information in
		/// this interception context with the addition of the given <see cref="T:System.Data.Entity.DbContext" />.
		/// </summary>
		/// <param name="context">The context to associate.</param>
		/// <returns>A new interception context associated with the given context.</returns>
		// Token: 0x06000AE9 RID: 2793 RVA: 0x00037382 File Offset: 0x00035582
		public new DbConfigurationInterceptionContext WithDbContext(DbContext context)
		{
			Check.NotNull<DbContext>(context, "context");
			return (DbConfigurationInterceptionContext)base.WithDbContext(context);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbConfigurationInterceptionContext" /> that contains all the contextual information in
		/// this interception context with the addition of the given <see cref="T:System.Data.Entity.Core.Objects.ObjectContext" />.
		/// </summary>
		/// <param name="context">The context to associate.</param>
		/// <returns>A new interception context associated with the given context.</returns>
		// Token: 0x06000AEA RID: 2794 RVA: 0x0003739C File Offset: 0x0003559C
		public new DbConfigurationInterceptionContext WithObjectContext(ObjectContext context)
		{
			Check.NotNull<ObjectContext>(context, "context");
			return (DbConfigurationInterceptionContext)base.WithObjectContext(context);
		}

		/// <summary>
		/// Creates a new <see cref="T:System.Data.Entity.Infrastructure.Interception.DbConfigurationInterceptionContext" /> that contains all the contextual information in
		/// this interception context the <see cref="P:System.Data.Entity.Infrastructure.Interception.DbInterceptionContext.IsAsync" /> flag set to true.
		/// </summary>
		/// <returns>A new interception context associated with the async flag set.</returns>
		// Token: 0x06000AEB RID: 2795 RVA: 0x000373B6 File Offset: 0x000355B6
		public new DbConfigurationInterceptionContext AsAsync()
		{
			return (DbConfigurationInterceptionContext)base.AsAsync();
		}

		/// <inheritdoc />
		// Token: 0x06000AEC RID: 2796 RVA: 0x000373C3 File Offset: 0x000355C3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06000AED RID: 2797 RVA: 0x000373CB File Offset: 0x000355CB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06000AEE RID: 2798 RVA: 0x000373D4 File Offset: 0x000355D4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <inheritdoc />
		// Token: 0x06000AEF RID: 2799 RVA: 0x000373DC File Offset: 0x000355DC
		[EditorBrowsable(EditorBrowsableState.Never)]
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public new Type GetType()
		{
			return base.GetType();
		}
	}
}
