using System;
using System.Runtime.InteropServices;

namespace System.ComponentModel.Design
{
	/// <summary>Specifies the type of action that occurred to the related object's <see cref="T:System.Windows.Forms.Design.MenuCommands" /> collection.</summary>
	// Token: 0x020001B9 RID: 441
	[ComVisible(true)]
	public enum MenuCommandsChangedType
	{
		/// <summary>Specifies that one or more command objects were added.</summary>
		// Token: 0x0400094F RID: 2383
		CommandAdded,
		/// <summary>Specifies that one or more commands were removed.</summary>
		// Token: 0x04000950 RID: 2384
		CommandRemoved,
		/// <summary>Specifies that one or more commands have changed their status.</summary>
		// Token: 0x04000951 RID: 2385
		CommandChanged
	}
}
