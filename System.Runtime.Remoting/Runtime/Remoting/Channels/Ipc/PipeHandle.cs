using System;
using Microsoft.Win32.SafeHandles;

namespace System.Runtime.Remoting.Channels.Ipc
{
	// Token: 0x0200005E RID: 94
	internal class PipeHandle : CriticalHandleMinusOneIsInvalid
	{
		// Token: 0x060002FF RID: 767 RVA: 0x0000E73C File Offset: 0x0000D73C
		internal PipeHandle()
		{
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000E744 File Offset: 0x0000D744
		internal PipeHandle(IntPtr handle)
		{
			base.SetHandle(handle);
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000301 RID: 769 RVA: 0x0000E753 File Offset: 0x0000D753
		public IntPtr Handle
		{
			get
			{
				return this.handle;
			}
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000E75B File Offset: 0x0000D75B
		protected override bool ReleaseHandle()
		{
			return NativePipe.CloseHandle(this.handle) != 0;
		}
	}
}
