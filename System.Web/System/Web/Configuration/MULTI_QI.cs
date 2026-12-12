using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration
{
	// Token: 0x02000718 RID: 1816
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	internal struct MULTI_QI : IDisposable
	{
		// Token: 0x06005781 RID: 22401 RVA: 0x00132A01 File Offset: 0x00130C01
		internal MULTI_QI(IntPtr pid)
		{
			this.piid = pid;
			this.pItf = IntPtr.Zero;
			this.hr = 0;
		}

		// Token: 0x06005782 RID: 22402 RVA: 0x00132A1C File Offset: 0x00130C1C
		void IDisposable.Dispose()
		{
			if (this.pItf != IntPtr.Zero)
			{
				Marshal.Release(this.pItf);
				this.pItf = IntPtr.Zero;
			}
			if (this.piid != IntPtr.Zero)
			{
				Marshal.FreeCoTaskMem(this.piid);
				this.piid = IntPtr.Zero;
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x04002E87 RID: 11911
		internal IntPtr piid;

		// Token: 0x04002E88 RID: 11912
		internal IntPtr pItf;

		// Token: 0x04002E89 RID: 11913
		internal int hr;
	}
}
