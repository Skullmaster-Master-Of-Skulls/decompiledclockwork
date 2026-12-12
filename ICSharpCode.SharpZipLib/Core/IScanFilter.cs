using System;

namespace ICSharpCode.SharpZipLib.Core
{
	/// <summary>
	/// Scanning filters support filtering of names.
	/// </summary>
	// Token: 0x02000056 RID: 86
	public interface IScanFilter
	{
		/// <summary>
		/// Test a name to see if it 'matches' the filter.
		/// </summary>
		/// <param name="name">The name to test.</param>
		/// <returns>Returns true if the name matches the filter, false if it does not match.</returns>
		// Token: 0x060003B3 RID: 947
		bool IsMatch(string name);
	}
}
