using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Specifies the start or end of a code region.</summary>
	// Token: 0x0200064E RID: 1614
	[ComVisible(true)]
	[Serializable]
	public enum CodeRegionMode
	{
		/// <summary>Not used.</summary>
		// Token: 0x04002BF7 RID: 11255
		None,
		/// <summary>Start of the region.</summary>
		// Token: 0x04002BF8 RID: 11256
		Start,
		/// <summary>End of the region.</summary>
		// Token: 0x04002BF9 RID: 11257
		End
	}
}
