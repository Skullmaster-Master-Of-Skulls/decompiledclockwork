using System;

namespace Microsoft.Owin.Security.DataProtection
{
	/// <summary>
	/// Service used to protect and unprotect data
	/// </summary>
	// Token: 0x0200000D RID: 13
	public interface IDataProtector
	{
		/// <summary>
		/// Called to protect user data.
		/// </summary>
		/// <param name="userData">The original data that must be protected</param>
		/// <returns>A different byte array that may be unprotected or altered only by software that has access to 
		/// the an identical IDataProtection service.</returns>
		// Token: 0x06000019 RID: 25
		byte[] Protect(byte[] userData);

		/// <summary>
		/// Called to unprotect user data
		/// </summary>
		/// <param name="protectedData">The byte array returned by a call to Protect on an identical IDataProtection service.</param>
		/// <returns>The byte array identical to the original userData passed to Protect.</returns>
		// Token: 0x0600001A RID: 26
		byte[] Unprotect(byte[] protectedData);
	}
}
