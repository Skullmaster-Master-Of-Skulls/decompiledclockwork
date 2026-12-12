using System;
using System.Data.Entity.Utilities;

namespace System.Data.Entity
{
	/// <summary>
	/// An implementation of <see cref="T:System.Data.Entity.IDatabaseInitializer`1" /> that does nothing. Using this
	/// initializer disables database initialization for the given context type. Passing an instance
	/// of this class to <see cref="M:System.Data.Entity.Database.SetInitializer``1(System.Data.Entity.IDatabaseInitializer{``0})" /> is equivalent to passing null.
	/// When <see cref="T:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver" /> is being used to resolve initializers an instance of
	/// this class must be used to disable initialization.
	/// </summary>
	/// <typeparam name="TContext">The type of the context.</typeparam>
	// Token: 0x020002CD RID: 717
	public class NullDatabaseInitializer<TContext> : IDatabaseInitializer<TContext> where TContext : DbContext
	{
		/// <inheritdoc />
		// Token: 0x06001952 RID: 6482 RVA: 0x0007E5B3 File Offset: 0x0007C7B3
		public virtual void InitializeDatabase(TContext context)
		{
			Check.NotNull<TContext>(context, "context");
		}
	}
}
