using System;

namespace Telerik.Web
{
	/// <summary>
	/// Describes an object which supports ClientState
	/// </summary>
	// Token: 0x02000F62 RID: 3938
	public interface IClientStateManager
	{
		/// <summary>
		/// Whether ClientState is supported by the object instance
		/// </summary>
		// Token: 0x17002F68 RID: 12136
		// (get) Token: 0x06009617 RID: 38423
		bool SupportsClientState { get; }

		/// <summary>
		/// Loads the client state for the object
		/// </summary>
		/// <param name="clientState"></param>
		// Token: 0x06009618 RID: 38424
		void LoadClientState(string clientState);

		/// <summary>
		/// Saves the client state for the object
		/// </summary>
		/// <returns></returns>
		// Token: 0x06009619 RID: 38425
		string SaveClientState();
	}
}
