using System;

namespace System.Data.SqlClient
{
	/// <summary>Defines the core behavior of authentication initializers that can be registered in the app.config file and provides a base for derived classes.</summary>
	// Token: 0x020001DE RID: 478
	public abstract class SqlAuthenticationInitializer
	{
		/// <summary>When overridden in a derived class, initializes the authentication initializer. This method is called by the <see cref="M:System.Data.SqlClient.SqlAuthenticationInitializer.#ctor" /> constructor during startup.</summary>
		// Token: 0x06001E12 RID: 7698
		public abstract void Initialize();
	}
}
