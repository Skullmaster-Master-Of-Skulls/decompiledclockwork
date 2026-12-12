using System;

namespace System.ComponentModel.Design
{
	/// <summary>Defines identifiers that indicate the display modes used by <see cref="T:System.ComponentModel.Design.ByteViewer" />.</summary>
	// Token: 0x020001AF RID: 431
	public enum DisplayMode
	{
		/// <summary>A hexadecimal format display.</summary>
		// Token: 0x04000936 RID: 2358
		Hexdump = 1,
		/// <summary>An ANSI format display.</summary>
		// Token: 0x04000937 RID: 2359
		Ansi,
		/// <summary>A Unicode format display.</summary>
		// Token: 0x04000938 RID: 2360
		Unicode,
		/// <summary>A display mode that automatically selects a display mode. In this mode, the bytes are examined to determine if they are hexadecimal or printable. If the bytes are in hexadecimal format, the <see cref="F:System.ComponentModel.Design.DisplayMode.Hexdump" /> mode is selected. If the characters match a printable character set, a test is run to automatically select either the <see cref="F:System.ComponentModel.Design.DisplayMode.Ansi" /> or <see cref="F:System.ComponentModel.Design.DisplayMode.Unicode" /> display mode.</summary>
		// Token: 0x04000939 RID: 2361
		Auto
	}
}
