using System;
using System.Diagnostics;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class with utility methods to help with debug only code.
	/// </summary>
	// Token: 0x02000002 RID: 2
	internal static class DebugUtils
	{
		/// <summary>
		/// Checks that the method which called this helper method
		/// was not called by any code outside of the Microsoft.Data.OData.dll.
		/// </summary>
		/// <remarks>
		/// The method is only called when in DEBUG builds, since it's quite expensive and we expect
		/// all our external callers to run DEBUG builds at least sometimes.
		/// The method is also called when compiling for FxCop analysis, as we run our official FxCop
		/// pass on RET build and we need to check that all internal methods call this one to check for accessibility
		/// even though only in debug builds.
		/// </remarks>
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		[Conditional("DEBUG")]
		internal static void CheckNoExternalCallers()
		{
		}

		/// <summary>
		/// Checks that the method which called this helper method
		/// was not called by any code outside of the Microsoft.Data.OData.dll.
		/// </summary>
		/// <param name="checkPublicMethods">Set to true if this check is called from a public method which should also be checked for non-external callers.
		/// In that case, make sure that the calling method will not get inlined!</param>
		/// <remarks>
		/// The method is only called when in DEBUG builds, since it's quite expensive and we expect
		/// all our external callers to run DEBUG builds at least sometimes.
		/// The method is also called when compiling for FxCop analysis, as we run our official FxCop
		/// pass on RET build and we need to check that all internal methods call this one to check for accessibility
		/// even though only in debug builds.
		/// </remarks>
		// Token: 0x06000002 RID: 2 RVA: 0x000020D2 File Offset: 0x000002D2
		[Conditional("DEBUG")]
		internal static void CheckNoExternalCallers(bool checkPublicMethods)
		{
		}
	}
}
