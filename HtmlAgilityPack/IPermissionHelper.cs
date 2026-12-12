using System;

namespace HtmlAgilityPack
{
	/// <summary>
	/// An interface for getting permissions of the running application
	/// </summary>
	// Token: 0x02000017 RID: 23
	public interface IPermissionHelper
	{
		/// <summary>
		/// Checks to see if Registry access is available to the caller
		/// </summary>
		/// <returns></returns>
		// Token: 0x060001CE RID: 462
		bool GetIsRegistryAvailable();

		/// <summary>
		/// Checks to see if DNS information is available to the caller
		/// </summary>
		/// <returns></returns>
		// Token: 0x060001CF RID: 463
		bool GetIsDnsAvailable();
	}
}
