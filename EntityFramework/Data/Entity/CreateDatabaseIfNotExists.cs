using System;
using System.Data.Entity.Infrastructure.DependencyResolution;
using System.Data.Entity.Internal;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;

namespace System.Data.Entity
{
	/// <summary>
	/// An implementation of IDatabaseInitializer that will recreate and optionally re-seed the
	/// database only if the database does not exist.
	/// To seed the database, create a derived class and override the Seed method.
	/// </summary>
	/// <typeparam name="TContext"> The type of the context. </typeparam>
	// Token: 0x02000732 RID: 1842
	public class CreateDatabaseIfNotExists<TContext> : IDatabaseInitializer<TContext> where TContext : DbContext
	{
		// Token: 0x06005341 RID: 21313 RVA: 0x0016EF2C File Offset: 0x0016D12C
		static CreateDatabaseIfNotExists()
		{
			DbConfigurationManager.Instance.EnsureLoadedForContext(typeof(TContext));
		}

		/// <summary>
		/// Executes the strategy to initialize the database for the given context.
		/// </summary>
		/// <param name="context"> The context. </param>
		// Token: 0x06005342 RID: 21314 RVA: 0x0016EF44 File Offset: 0x0016D144
		public virtual void InitializeDatabase(TContext context)
		{
			Check.NotNull<TContext>(context, "context");
			DatabaseExistenceState databaseExistenceState = new DatabaseTableChecker().AnyModelTableExists(context.InternalContext);
			if (databaseExistenceState == DatabaseExistenceState.Exists)
			{
				if (!context.Database.CompatibleWithModel(false, databaseExistenceState))
				{
					throw Error.DatabaseInitializationStrategy_ModelMismatch(context.GetType().Name);
				}
			}
			else
			{
				context.Database.Create(databaseExistenceState);
				this.Seed(context);
				context.SaveChanges();
			}
		}

		/// <summary>
		/// A method that should be overridden to actually add data to the context for seeding.
		/// The default implementation does nothing.
		/// </summary>
		/// <param name="context"> The context to seed. </param>
		// Token: 0x06005343 RID: 21315 RVA: 0x0016EFCF File Offset: 0x0016D1CF
		protected virtual void Seed(TContext context)
		{
		}
	}
}
