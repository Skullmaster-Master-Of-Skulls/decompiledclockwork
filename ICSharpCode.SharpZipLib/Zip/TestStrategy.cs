using System;

namespace ICSharpCode.SharpZipLib.Zip
{
	/// <summary>
	/// The strategy to apply to testing.
	/// </summary>
	// Token: 0x02000018 RID: 24
	public enum TestStrategy
	{
		/// <summary>
		/// Find the first error only.
		/// </summary>
		// Token: 0x040000C2 RID: 194
		FindFirstError,
		/// <summary>
		/// Find all possible errors.
		/// </summary>
		// Token: 0x040000C3 RID: 195
		FindAllErrors
	}
}
