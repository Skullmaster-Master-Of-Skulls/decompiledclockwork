using System;

namespace Telerik.Web.UI.PersistenceFramework
{
	/// <summary>
	/// StateStorageProvider interface that should be implemented by the different storage providers
	/// </summary>
	// Token: 0x02000C1B RID: 3099
	public interface IStateStorageProvider
	{
		/// <summary>
		/// Save the provided serialized state to the repository
		/// </summary>
		/// <param name="key">The key identifier for the stored state</param>
		/// <param name="serializedState">State's serialized value that should be stored in the repository</param>
		// Token: 0x060075FB RID: 30203
		void SaveStateToStorage(string key, string serializedState);

		/// <summary>
		/// Retrieves stored state from the repository
		/// </summary>
		/// <param name="key">The key identifier for the stored state</param>
		/// <returns>State value corresponding to the provided key</returns>
		// Token: 0x060075FC RID: 30204
		string LoadStateFromStorage(string key);
	}
}
