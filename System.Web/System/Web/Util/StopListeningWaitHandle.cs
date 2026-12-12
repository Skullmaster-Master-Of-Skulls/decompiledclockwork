using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using System.Web.Hosting;
using Microsoft.Win32.SafeHandles;

namespace System.Web.Util
{
	// Token: 0x020001CA RID: 458
	internal sealed class StopListeningWaitHandle : WaitHandle
	{
		// Token: 0x0600175A RID: 5978 RVA: 0x0004944C File Offset: 0x0004764C
		public StopListeningWaitHandle()
		{
			IntPtr intPtr = UnsafeIISMethods.MgdGetStopListeningEventHandle();
			SafeWaitHandle safeWaitHandle;
			if (!StopListeningWaitHandle.DuplicateHandle(StopListeningWaitHandle._processHandle, intPtr, StopListeningWaitHandle._processHandle, out safeWaitHandle, 0U, false, 2U))
			{
				int hrforLastWin32Error = Marshal.GetHRForLastWin32Error();
				Marshal.ThrowExceptionForHR(hrforLastWin32Error);
			}
			base.SafeWaitHandle = safeWaitHandle;
		}

		// Token: 0x0600175B RID: 5979
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern IntPtr GetCurrentProcess();

		// Token: 0x0600175C RID: 5980
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		[SuppressUnmanagedCodeSecurity]
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern bool DuplicateHandle([In] IntPtr hSourceProcessHandle, [In] IntPtr hSourceHandle, [In] IntPtr hTargetProcessHandle, out SafeWaitHandle lpTargetHandle, [In] uint dwDesiredAccess, [In] bool bInheritHandle, [In] uint dwOptions);

		// Token: 0x04001706 RID: 5894
		private static IntPtr _processHandle = StopListeningWaitHandle.GetCurrentProcess();
	}
}
