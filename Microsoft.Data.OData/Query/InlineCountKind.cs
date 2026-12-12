using System;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Possible values of $inlinecount.
	/// </summary>
	// Token: 0x020000AE RID: 174
	internal enum InlineCountKind
	{
		/// <summary>
		/// Do not include count in response.
		/// </summary>
		// Token: 0x04000159 RID: 345
		None,
		/// <summary>
		/// Include the count of all entries in response.
		/// </summary>
		// Token: 0x0400015A RID: 346
		AllPages
	}
}
