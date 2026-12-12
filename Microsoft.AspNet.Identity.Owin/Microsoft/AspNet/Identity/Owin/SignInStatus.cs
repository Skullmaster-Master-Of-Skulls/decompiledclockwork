using System;

namespace Microsoft.AspNet.Identity.Owin
{
	/// <summary>
	/// Possible results from a sign in attempt
	/// </summary>
	// Token: 0x02000012 RID: 18
	public enum SignInStatus
	{
		/// <summary>
		/// Sign in was successful
		/// </summary>
		// Token: 0x04000018 RID: 24
		Success,
		/// <summary>
		/// User is locked out
		/// </summary>
		// Token: 0x04000019 RID: 25
		LockedOut,
		/// <summary>
		/// Sign in requires addition verification (i.e. two factor)
		/// </summary>
		// Token: 0x0400001A RID: 26
		RequiresVerification,
		/// <summary>
		/// Sign in failed
		/// </summary>
		// Token: 0x0400001B RID: 27
		Failure
	}
}
