using System;

namespace NLog.Internal
{
	/// <summary>
	/// Supported operating systems.
	/// </summary>
	/// <remarks>
	/// If you add anything here, make sure to add the appropriate detection
	/// code to <see cref="T:NLog.Internal.PlatformDetector" />
	/// </remarks>
	// Token: 0x020000AB RID: 171
	internal enum RuntimeOS
	{
		/// <summary>
		/// Any operating system.
		/// </summary>
		// Token: 0x04000118 RID: 280
		Any,
		/// <summary>
		/// Unix/Linux operating systems.
		/// </summary>
		// Token: 0x04000119 RID: 281
		Unix,
		/// <summary>
		/// Windows CE.
		/// </summary>
		// Token: 0x0400011A RID: 282
		WindowsCE,
		/// <summary>
		/// Desktop versions of Windows (95,98,ME).
		/// </summary>
		// Token: 0x0400011B RID: 283
		Windows,
		/// <summary>
		/// Windows NT, 2000, 2003 and future versions based on NT technology.
		/// </summary>
		// Token: 0x0400011C RID: 284
		WindowsNT,
		/// <summary>
		/// Unknown operating system.
		/// </summary>
		// Token: 0x0400011D RID: 285
		Unknown
	}
}
