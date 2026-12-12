using System;

namespace Newtonsoft.Json.Linq
{
	/// <summary>
	/// Specifies how null value properties are merged.
	/// </summary>
	// Token: 0x020000C0 RID: 192
	[Flags]
	public enum MergeNullValueHandling
	{
		/// <summary>
		/// The content's null value properties will be ignored during merging.
		/// </summary>
		// Token: 0x04000393 RID: 915
		Ignore = 0,
		/// <summary>
		/// The content's null value properties will be merged.
		/// </summary>
		// Token: 0x04000394 RID: 916
		Merge = 1
	}
}
