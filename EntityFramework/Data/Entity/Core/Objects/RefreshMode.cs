using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Core.Objects
{
	/// <summary>
	/// Defines the different ways to handle modified properties when refreshing in-memory data from the database.
	/// </summary>
	// Token: 0x020005B8 RID: 1464
	[SuppressMessage("Microsoft.Design", "CA1008:EnumsShouldHaveZeroValue")]
	public enum RefreshMode
	{
		/// <summary>
		/// For unmodified client objects, same behavior as StoreWins.  For modified client
		/// objects, Refresh original values with store value, keeping all values on client
		/// object. The next time an update happens, all the client change units will be
		/// considered modified and require updating.
		/// </summary>
		// Token: 0x04001636 RID: 5686
		ClientWins = 2,
		/// <summary>
		/// Discard all changes on the client and refresh values with store values.
		/// Client original values is updated to match the store.
		/// </summary>
		// Token: 0x04001637 RID: 5687
		StoreWins = 1
	}
}
