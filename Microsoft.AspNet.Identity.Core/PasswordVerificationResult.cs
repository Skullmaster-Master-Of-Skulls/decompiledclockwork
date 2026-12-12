using System;

namespace Microsoft.AspNet.Identity
{
	/// <summary>
	///     Return result for IPasswordHasher
	/// </summary>
	// Token: 0x0200001F RID: 31
	public enum PasswordVerificationResult
	{
		/// <summary>
		///     Password verification failed
		/// </summary>
		// Token: 0x0400000D RID: 13
		Failed,
		/// <summary>
		///     Success
		/// </summary>
		// Token: 0x0400000E RID: 14
		Success,
		/// <summary>
		///     Success but should update and rehash the password
		/// </summary>
		// Token: 0x0400000F RID: 15
		SuccessRehashNeeded
	}
}
