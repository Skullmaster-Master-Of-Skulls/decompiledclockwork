using System;

namespace System.Web.Profile
{
	/// <summary>Describes the authentication type of user profiles to be searched.</summary>
	// Token: 0x0200015E RID: 350
	public enum ProfileAuthenticationOption
	{
		/// <summary>Search only anonymous profiles.</summary>
		// Token: 0x04001504 RID: 5380
		Anonymous,
		/// <summary>Search only authenticated profiles.</summary>
		// Token: 0x04001505 RID: 5381
		Authenticated,
		/// <summary>Search all profiles.</summary>
		// Token: 0x04001506 RID: 5382
		All
	}
}
