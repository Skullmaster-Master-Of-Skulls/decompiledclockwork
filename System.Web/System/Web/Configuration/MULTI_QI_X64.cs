using System;
using System.Runtime.InteropServices;

namespace System.Web.Configuration
{
	// Token: 0x02000719 RID: 1817
	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	internal struct MULTI_QI_X64 : IDisposable
	{
		// Token: 0x06005783 RID: 22403 RVA: 0x00132A8A File Offset: 0x00130C8A
		internal MULTI_QI_X64(IntPtr pid)
		{
			this.piid = pid;
			this.pItf = IntPtr.Zero;
			this.hr = 0;
			this.padding = 0;
		}

		// Token: 0x06005784 RID: 22404 RVA: 0x00132AAC File Offset: 0x00130CAC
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

		// Token: 0x04002E8A RID: 11914
		internal IntPtr piid;

		// Token: 0x04002E8B RID: 11915
		internal IntPtr pItf;

		// Token: 0x04002E8C RID: 11916
		internal int hr;

		// Token: 0x04002E8D RID: 11917
		internal int padding;
	}
}
