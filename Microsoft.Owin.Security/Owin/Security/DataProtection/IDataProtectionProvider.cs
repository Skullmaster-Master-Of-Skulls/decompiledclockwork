using System;

namespace Microsoft.Owin.Security.DataProtection
{
	/// <summary>
	/// Factory used to create IDataProtection instances
	/// </summary>
	// Token: 0x0200000B RID: 11
	public interface IDataProtectionProvider
	{
		/// <summary>
		/// Returns a new instance of IDataProtection for the provider.
		/// </summary>
		/// <param name="purposes">Additional entropy used to ensure protected data may only be unprotected for the correct purposes.</param>
		/// <returns>An instance of a data protection service</returns>
		// Token: 0x06000016 RID: 22
		IDataProtector Create(params string[] purposes);
	}
}
