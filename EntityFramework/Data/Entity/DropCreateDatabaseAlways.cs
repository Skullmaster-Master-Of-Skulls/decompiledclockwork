using System;
using System.Data.Entity.Infrastructure.DependencyResolution;
using System.Data.Entity.Internal;
using System.Data.Entity.Utilities;

namespace System.Data.Entity
{
	/// <summary>
	/// An implementation of IDatabaseInitializer that will always recreate and optionally re-seed the
	/// database the first time that a context is used in the app domain.
	/// To seed the database, create a derived class and override the Seed method.
	/// </summary>
	/// <typeparam name="TContext"> The type of the context. </typeparam>
	// Token: 0x0200073E RID: 1854
	public class DropCreateDatabaseAlways<TContext> : IDatabaseInitializer<TContext> where TContext : DbContext
	{
		// Token: 0x060053F4 RID: 21492 RVA: 0x0017072F File Offset: 0x0016E92F
		static DropCreateDatabaseAlways()
		{
			DbConfigurationManager.Instance.EnsureLoadedForContext(typeof(TContext));
		}

		/// <summary>
		/// Executes the strategy to initialize the database for the given context.
		/// </summary>
		/// <param name="context"> The context. </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="context" />
		/// is
		/// <c>null</c>
		/// .
		/// </exception>
		// Token: 0x060053F5 RID: 21493 RVA: 0x00170748 File Offset: 0x0016E948
		public virtual void InitializeDatabase(TContext context)
		{
			Check.NotNull<TContext>(context, "context");
			context.Database.Delete();
			context.Database.Create(DatabaseExistenceState.DoesNotExist);
			this.Seed(context);
			context.SaveChanges();
		}

		/// <summary>
		/// A method that should be overridden to actually add data to the context for seeding.
		/// The default implementation does nothing.
		/// </summary>
		/// <param name="context"> The context to seed. </param>
		// Token: 0x060053F6 RID: 21494 RVA: 0x0017079C File Offset: 0x0016E99C
		protected virtual void Seed(TContext context)
		{
		}
	}
}
