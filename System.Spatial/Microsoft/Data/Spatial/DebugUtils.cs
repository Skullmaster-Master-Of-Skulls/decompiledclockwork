using System;
using System.Diagnostics;

namespace Microsoft.Data.Spatial
{
	/// <summary>
	/// Dummy class for code that is shared with ODataLib.
	/// The ODataLib version of this class has an implementation, but this version is just provided
	/// so that we don't have to conditionally compile all references to it in the shared code.
	/// Since it is debug-only anyway, there is no harm in leaving this no-op version so that the shared code is cleaner.
	/// </summary>
	// Token: 0x02000062 RID: 98
	internal static class DebugUtils
	{
		/// <summary>
		/// Dummy method to allow shared code to compile.
		/// </summary>
		// Token: 0x0600027C RID: 636 RVA: 0x00006D6E File Offset: 0x00004F6E
		[Conditional("DEBUG")]
		internal static void CheckNoExternalCallers()
		{
		}
	}
}
