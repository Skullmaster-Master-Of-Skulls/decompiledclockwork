using System;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace System.Diagnostics
{
	// Token: 0x020004F5 RID: 1269
	internal class MainWindowFinder
	{
		// Token: 0x06003016 RID: 12310 RVA: 0x000D9368 File Offset: 0x000D7568
		public IntPtr FindMainWindow(int processId)
		{
			this.bestHandle = (IntPtr)0;
			this.processId = processId;
			Microsoft.Win32.NativeMethods.EnumThreadWindowsCallback enumThreadWindowsCallback = new Microsoft.Win32.NativeMethods.EnumThreadWindowsCallback(this.EnumWindowsCallback);
			Microsoft.Win32.NativeMethods.EnumWindows(enumThreadWindowsCallback, IntPtr.Zero);
			GC.KeepAlive(enumThreadWindowsCallback);
			return this.bestHandle;
		}

		// Token: 0x06003017 RID: 12311 RVA: 0x000D93AD File Offset: 0x000D75AD
		private bool IsMainWindow(IntPtr handle)
		{
			return !(Microsoft.Win32.NativeMethods.GetWindow(new HandleRef(this, handle), 4) != (IntPtr)0) && Microsoft.Win32.NativeMethods.IsWindowVisible(new HandleRef(this, handle));
		}

		// Token: 0x06003018 RID: 12312 RVA: 0x000D93DC File Offset: 0x000D75DC
		private bool EnumWindowsCallback(IntPtr handle, IntPtr extraParameter)
		{
			int num;
			Microsoft.Win32.NativeMethods.GetWindowThreadProcessId(new HandleRef(this, handle), out num);
			if (num == this.processId && this.IsMainWindow(handle))
			{
				this.bestHandle = handle;
				return false;
			}
			return true;
		}

		// Token: 0x0400286D RID: 10349
		private IntPtr bestHandle;

		// Token: 0x0400286E RID: 10350
		private int processId;
	}
}
