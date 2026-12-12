using System;
using System.Runtime.InteropServices;

namespace System.DirectoryServices.ActiveDirectory
{
	// Token: 0x02000104 RID: 260
	[StructLayout(LayoutKind.Sequential)]
	internal sealed class DS_REPL_CURSORS_3
	{
		// Token: 0x04000646 RID: 1606
		public int cNumCursors;

		// Token: 0x04000647 RID: 1607
		public int dwEnumerationContext;
	}
}
