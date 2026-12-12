using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the type of a service object.
	/// </summary>
	// Token: 0x02000241 RID: 577
	public enum ServiceObjectType
	{
		/// <summary>
		/// The object is a folder.
		/// </summary>
		// Token: 0x040011C3 RID: 4547
		Folder,
		/// <summary>
		/// The object is an item.
		/// </summary>
		// Token: 0x040011C4 RID: 4548
		Item,
		/// <summary>
		/// Data represents a conversation
		/// </summary>
		// Token: 0x040011C5 RID: 4549
		Conversation
	}
}
