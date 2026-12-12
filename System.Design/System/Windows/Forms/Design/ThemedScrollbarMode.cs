using System;

namespace System.Windows.Forms.Design
{
	/// <summary>A value that indicates whether the scrollbars of a window and its children will be themed when displayed in the Visual Studio designer.</summary>
	// Token: 0x020002EC RID: 748
	public enum ThemedScrollbarMode
	{
		/// <summary>The window and all of its children will have themed scrollbars.</summary>
		// Token: 0x040017B6 RID: 6070
		All = 1,
		/// <summary>The window and all of its children will not be themed.</summary>
		// Token: 0x040017B7 RID: 6071
		None,
		/// <summary>The window will have themed scrollbars but all of its children will not be themed.</summary>
		// Token: 0x040017B8 RID: 6072
		OnlyTopLevel
	}
}
