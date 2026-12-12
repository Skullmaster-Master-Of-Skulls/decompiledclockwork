using System;

namespace Telerik.Web.UI.Dock
{
	/// <summary>
	///  Specifies the type of the repository that will be used for storing state data.
	/// </summary>
	// Token: 0x02000B11 RID: 2833
	public enum DockLayoutPersistenceRepository
	{
		/// <summary>
		/// Specifies that no repository for storing the state will be used 
		/// </summary>
		// Token: 0x04001CB1 RID: 7345
		None,
		/// <summary>
		/// Speicifies that <see cref="T:Telerik.Web.UI.PersistenceFramework.CookieStateStorageProvider" /> will be used to store the state in a cookie
		/// </summary>
		// Token: 0x04001CB2 RID: 7346
		Cookies,
		/// <summary>
		/// Speicifies that <see cref="T:Telerik.Web.UI.PersistenceFramework.AppDataStorageProvider" /> will be used to store the state
		/// in a file located in App_Data folder
		/// </summary>
		// Token: 0x04001CB3 RID: 7347
		FileSystem,
		/// <summary>
		/// Speicifies that custom <see cref="T:Telerik.Web.UI.PersistenceFramework.IStateStorageProvider" /> will be used to store the state
		/// </summary>
		// Token: 0x04001CB4 RID: 7348
		Custom = 4
	}
}
