using System;
using System.Runtime.InteropServices;

namespace System.Web.Services.Interop
{
	// Token: 0x02000131 RID: 305
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct CallId
	{
		// Token: 0x06000A39 RID: 2617 RVA: 0x00045B0E File Offset: 0x00043D0E
		public CallId(string machine, int pid, IntPtr userThread, long stackPtr, string entryPoint, string destMachine)
		{
			this.szMachine = machine;
			this.dwPid = pid;
			this.userThread = userThread;
			this.addStackPointer = stackPtr;
			this.szEntryPoint = entryPoint;
			this.szDestinationMachine = destMachine;
		}

		// Token: 0x0400060B RID: 1547
		public string szMachine;

		// Token: 0x0400060C RID: 1548
		public int dwPid;

		// Token: 0x0400060D RID: 1549
		public IntPtr userThread;

		// Token: 0x0400060E RID: 1550
		public long addStackPointer;

		// Token: 0x0400060F RID: 1551
		public string szEntryPoint;

		// Token: 0x04000610 RID: 1552
		public string szDestinationMachine;
	}
}
