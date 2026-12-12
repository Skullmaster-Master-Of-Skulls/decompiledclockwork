using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the location where a ResolveName operation searches for contacts.
	/// </summary>
	// Token: 0x0200022F RID: 559
	public enum ResolveNameSearchLocation
	{
		/// <summary>
		/// The name is resolved against the Global Address List.
		/// </summary>
		// Token: 0x04000F3C RID: 3900
		DirectoryOnly,
		/// <summary>
		/// The name is resolved against the Global Address List and then against the Contacts folder if no match was found.
		/// </summary>
		// Token: 0x04000F3D RID: 3901
		DirectoryThenContacts,
		/// <summary>
		/// The name is resolved against the Contacts folder.
		/// </summary>
		// Token: 0x04000F3E RID: 3902
		ContactsOnly,
		/// <summary>
		/// The name is resolved against the Contacts folder and then against the Global Address List if no match was found.
		/// </summary>
		// Token: 0x04000F3F RID: 3903
		ContactsThenDirectory
	}
}
