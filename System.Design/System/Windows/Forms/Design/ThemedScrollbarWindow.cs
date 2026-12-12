using System;

namespace System.Windows.Forms.Design
{
	/// <summary>Represents a window and a value that indicates how its scrollbars should be themed when displayed in the Visual Studio designer.</summary>
	// Token: 0x020002ED RID: 749
	public struct ThemedScrollbarWindow
	{
		/// <summary>The window handle.</summary>
		// Token: 0x040017B9 RID: 6073
		public IntPtr Handle;

		/// <summary>A value that indicates how the window scrollbars should be themed when displayed in the Visual Studio designer.</summary>
		// Token: 0x040017BA RID: 6074
		public ThemedScrollbarMode Mode;
	}
}
