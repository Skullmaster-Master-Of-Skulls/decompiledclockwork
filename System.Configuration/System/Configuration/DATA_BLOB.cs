using System;
using System.Runtime.InteropServices;

namespace System.Configuration
{
	// Token: 0x0200004F RID: 79
	internal struct DATA_BLOB : IDisposable
	{
		// Token: 0x06000339 RID: 825 RVA: 0x000129C3 File Offset: 0x00010BC3
		void IDisposable.Dispose()
		{
			if (this.pbData != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this.pbData);
				this.pbData = IntPtr.Zero;
			}
		}

		// Token: 0x04000247 RID: 583
		public int cbData;

		// Token: 0x04000248 RID: 584
		public IntPtr pbData;
	}
}
