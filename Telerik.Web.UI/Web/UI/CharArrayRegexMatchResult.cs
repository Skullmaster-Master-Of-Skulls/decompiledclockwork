using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This enum indicates the result of a call to the CharArrayLimitedRegex.Match(char[] pattern) method.
	/// * 'Fail' means that at some point the input char array does not match the pattern.
	///     The internal pattern progress is reset.
	/// * 'InProgress' means that the current array matches a subset of the pattern.
	/// * 'Success' means that the whole pattern matches after calling the Match method
	///     on a set of arrays consecutively. 'Success' is returned after zero or more 'InProgress' results.
	///     The pattern progrss is reset after reaching this result.
	/// </summary>
	// Token: 0x02000B0C RID: 2828
	internal enum CharArrayRegexMatchResult
	{
		// Token: 0x04001CAB RID: 7339
		Fail,
		// Token: 0x04001CAC RID: 7340
		InProgress,
		// Token: 0x04001CAD RID: 7341
		Success,
		// Token: 0x04001CAE RID: 7342
		Pass
	}
}
