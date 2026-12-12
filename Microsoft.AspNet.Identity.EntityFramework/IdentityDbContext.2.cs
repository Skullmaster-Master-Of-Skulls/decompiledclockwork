using System;
using System.Data.Common;
using System.Data.Entity.Infrastructure;

namespace Microsoft.AspNet.Identity.EntityFramework
{
	/// <summary>
	/// Default IdentityDbContext that uses the default entity types for ASP.NET Identity Users, Roles, Claims, Logins. 
	/// Use this overload to add your own entity types.
	/// </summary>
	// Token: 0x0200000B RID: 11
	public class IdentityDbContext : IdentityDbContext<IdentityUser, IdentityRole, string, IdentityUserLogin, IdentityUserRole, IdentityUserClaim>
	{
		/// <summary>
		///     Default constructor which uses the DefaultConnection
		/// </summary>
		// Token: 0x0600006E RID: 110 RVA: 0x00006F89 File Offset: 0x00005189
		public IdentityDbContext()
			: this("DefaultConnection")
		{
		}

		/// <summary>
		///     Constructor which takes the connection string to use
		/// </summary>
		/// <param name="nameOrConnectionString"></param>
		// Token: 0x0600006F RID: 111 RVA: 0x00006F96 File Offset: 0x00005196
		public IdentityDbContext(string nameOrConnectionString)
			: base(nameOrConnectionString)
		{
		}

		/// <summary>
		///     Constructs a new context instance using the existing connection to connect to a database, and initializes it from
		///     the given model.  The connection will not be disposed when the context is disposed if contextOwnsConnection is
		///     false.
		/// </summary>
		/// <param name="existingConnection">An existing connection to use for the new context.</param>
		/// <param name="model">The model that will back this context.</param>
		/// <param name="contextOwnsConnection">
		///     Constructs a new context instance using the existing connection to connect to a
		///     database, and initializes it from the given model.  The connection will not be disposed when the context is
		///     disposed if contextOwnsConnection is false.
		/// </param>
		// Token: 0x06000070 RID: 112 RVA: 0x00006F9F File Offset: 0x0000519F
		public IdentityDbContext(DbConnection existingConnection, DbCompiledModel model, bool contextOwnsConnection)
			: base(existingConnection, model, contextOwnsConnection)
		{
		}

		/// <summary>
		///     Constructs a new context instance using conventions to create the name of
		///     the database to which a connection will be made, and initializes it from
		///     the given model.  The by-convention name is the full name (namespace + class
		///     name) of the derived context class.  See the class remarks for how this is
		///     used to create a connection.
		/// </summary>
		/// <param name="model">The model that will back this context.</param>
		// Token: 0x06000071 RID: 113 RVA: 0x00006FAA File Offset: 0x000051AA
		public IdentityDbContext(DbCompiledModel model)
			: base(model)
		{
		}

		/// <summary>
		///     Constructs a new context instance using the existing connection to connect
		///     to a database.  The connection will not be disposed when the context is disposed
		///     if contextOwnsConnection is false.
		/// </summary>
		/// <param name="existingConnection">An existing connection to use for the new context.</param>
		/// <param name="contextOwnsConnection">If set to true the connection is disposed when the context is disposed, otherwise
		///     the caller must dispose the connection.
		/// </param>
		// Token: 0x06000072 RID: 114 RVA: 0x00006FB3 File Offset: 0x000051B3
		public IdentityDbContext(DbConnection existingConnection, bool contextOwnsConnection)
			: base(existingConnection, contextOwnsConnection)
		{
		}

		/// <summary>
		///     Constructs a new context instance using the given string as the name or connection
		///     string for the database to which a connection will be made, and initializes
		///     it from the given model.  See the class remarks for how this is used to create
		///     a connection.
		/// </summary>
		/// <param name="nameOrConnectionString">Either the database name or a connection string.</param>
		/// <param name="model">The model that will back this context.</param>
		// Token: 0x06000073 RID: 115 RVA: 0x00006FBD File Offset: 0x000051BD
		public IdentityDbContext(string nameOrConnectionString, DbCompiledModel model)
			: base(nameOrConnectionString, model)
		{
		}
	}
}
