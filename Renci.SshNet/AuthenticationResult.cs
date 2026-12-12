using System;

namespace Renci.SshNet
{
	/// <summary>
	/// Represents possible authentication methods results
	/// </summary>
	// Token: 0x02000005 RID: 5
	public enum AuthenticationResult
	{
		/// <summary>
		/// Authentication was successful.
		/// </summary>
		// Token: 0x04000008 RID: 8
		Success,
		/// <summary>
		/// Authentication completed with partial success.
		/// </summary>
		// Token: 0x04000009 RID: 9
		PartialSuccess,
		/// <summary>
		/// Authentication failed.
		/// </summary>
		// Token: 0x0400000A RID: 10
		Failure
	}
}
