using System;

namespace Newtonsoft.Json.Linq
{
	/// <summary>
	/// Specifies how JSON arrays are merged together.
	/// </summary>
	// Token: 0x020000BF RID: 191
	public enum MergeArrayHandling
	{
		/// <summary>Concatenate arrays.</summary>
		// Token: 0x0400038E RID: 910
		Concat,
		/// <summary>Union arrays, skipping items that already exist.</summary>
		// Token: 0x0400038F RID: 911
		Union,
		/// <summary>Replace all array items.</summary>
		// Token: 0x04000390 RID: 912
		Replace,
		/// <summary>Merge array items together, matched by index.</summary>
		// Token: 0x04000391 RID: 913
		Merge
	}
}
