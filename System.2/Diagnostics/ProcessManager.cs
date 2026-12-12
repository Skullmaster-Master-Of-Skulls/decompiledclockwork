using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace System.Diagnostics
{
	// Token: 0x020004F6 RID: 1270
	internal static class ProcessManager
	{
		// Token: 0x0600301A RID: 12314 RVA: 0x000D941C File Offset: 0x000D761C
		static ProcessManager()
		{
			Microsoft.Win32.NativeMethods.LUID luid = default(Microsoft.Win32.NativeMethods.LUID);
			if (!Microsoft.Win32.NativeMethods.LookupPrivilegeValue(null, "SeDebugPrivilege", out luid))
			{
				return;
			}
			IntPtr zero = IntPtr.Zero;
			try
			{
				if (Microsoft.Win32.NativeMethods.OpenProcessToken(new HandleRef(null, Microsoft.Win32.NativeMethods.GetCurrentProcess()), 32, out zero))
				{
					Microsoft.Win32.NativeMethods.TokenPrivileges tokenPrivileges = new Microsoft.Win32.NativeMethods.TokenPrivileges();
					tokenPrivileges.PrivilegeCount = 1;
					tokenPrivileges.Luid = luid;
					tokenPrivileges.Attributes = 2;
					Microsoft.Win32.NativeMethods.AdjustTokenPrivileges(new HandleRef(null, zero), false, tokenPrivileges, 0, IntPtr.Zero, IntPtr.Zero);
				}
			}
			finally
			{
				if (zero != IntPtr.Zero)
				{
					SafeNativeMethods.CloseHandle(zero);
				}
			}
		}

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x0600301B RID: 12315 RVA: 0x000D94BC File Offset: 0x000D76BC
		public static bool IsNt
		{
			get
			{
				return Environment.OSVersion.Platform == PlatformID.Win32NT;
			}
		}

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x0600301C RID: 12316 RVA: 0x000D94CB File Offset: 0x000D76CB
		public static bool IsOSOlderThanXP
		{
			get
			{
				return Environment.OSVersion.Version.Major < 5 || (Environment.OSVersion.Version.Major == 5 && Environment.OSVersion.Version.Minor == 0);
			}
		}

		// Token: 0x0600301D RID: 12317 RVA: 0x000D9508 File Offset: 0x000D7708
		public static ProcessInfo GetProcessInfo(int processId, string machineName)
		{
			bool flag = ProcessManager.IsRemoteMachine(machineName);
			if (!flag && ProcessManager.IsNt && Environment.OSVersion.Version.Major >= 5)
			{
				ProcessInfo[] processInfos = NtProcessInfoHelper.GetProcessInfos((int pid) => pid == processId);
				if (processInfos.Length == 1)
				{
					return processInfos[0];
				}
			}
			else
			{
				ProcessInfo[] processInfosCore = ProcessManager.GetProcessInfosCore(machineName, flag);
				foreach (ProcessInfo processInfo in processInfosCore)
				{
					if (processInfo.processId == processId)
					{
						return processInfo;
					}
				}
			}
			return null;
		}

		// Token: 0x0600301E RID: 12318 RVA: 0x000D959C File Offset: 0x000D779C
		public static ProcessInfo[] GetProcessInfos(string machineName)
		{
			bool flag = ProcessManager.IsRemoteMachine(machineName);
			return ProcessManager.GetProcessInfosCore(machineName, flag);
		}

		// Token: 0x0600301F RID: 12319 RVA: 0x000D95B8 File Offset: 0x000D77B8
		private static ProcessInfo[] GetProcessInfosCore(string machineName, bool isRemoteMachine)
		{
			if (ProcessManager.IsNt)
			{
				if (!isRemoteMachine && Environment.OSVersion.Version.Major >= 5)
				{
					return NtProcessInfoHelper.GetProcessInfos(null);
				}
				return NtProcessManager.GetProcessInfos(machineName, isRemoteMachine);
			}
			else
			{
				if (isRemoteMachine)
				{
					throw new PlatformNotSupportedException(SR.GetString("WinNTRequiredForRemote"));
				}
				return WinProcessManager.GetProcessInfos();
			}
		}

		// Token: 0x06003020 RID: 12320 RVA: 0x000D9608 File Offset: 0x000D7808
		public static int[] GetProcessIds()
		{
			if (ProcessManager.IsNt)
			{
				return NtProcessManager.GetProcessIds();
			}
			return WinProcessManager.GetProcessIds();
		}

		// Token: 0x06003021 RID: 12321 RVA: 0x000D961C File Offset: 0x000D781C
		public static int[] GetProcessIds(string machineName)
		{
			if (!ProcessManager.IsRemoteMachine(machineName))
			{
				return ProcessManager.GetProcessIds();
			}
			if (ProcessManager.IsNt)
			{
				return NtProcessManager.GetProcessIds(machineName, true);
			}
			throw new PlatformNotSupportedException(SR.GetString("WinNTRequiredForRemote"));
		}

		// Token: 0x06003022 RID: 12322 RVA: 0x000D964A File Offset: 0x000D784A
		public static bool IsProcessRunning(int processId, string machineName)
		{
			return ProcessManager.IsProcessRunning(processId, ProcessManager.GetProcessIds(machineName));
		}

		// Token: 0x06003023 RID: 12323 RVA: 0x000D9658 File Offset: 0x000D7858
		public static bool IsProcessRunning(int processId)
		{
			return ProcessManager.IsProcessRunning(processId, ProcessManager.GetProcessIds());
		}

		// Token: 0x06003024 RID: 12324 RVA: 0x000D9668 File Offset: 0x000D7868
		private static bool IsProcessRunning(int processId, int[] processIds)
		{
			for (int i = 0; i < processIds.Length; i++)
			{
				if (processIds[i] == processId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003025 RID: 12325 RVA: 0x000D968C File Offset: 0x000D788C
		public static int GetProcessIdFromHandle(Microsoft.Win32.SafeHandles.SafeProcessHandle processHandle)
		{
			if (ProcessManager.IsNt)
			{
				return NtProcessManager.GetProcessIdFromHandle(processHandle);
			}
			throw new PlatformNotSupportedException(SR.GetString("WinNTRequired"));
		}

		// Token: 0x06003026 RID: 12326 RVA: 0x000D96AC File Offset: 0x000D78AC
		public static IntPtr GetMainWindowHandle(int processId)
		{
			MainWindowFinder mainWindowFinder = new MainWindowFinder();
			return mainWindowFinder.FindMainWindow(processId);
		}

		// Token: 0x06003027 RID: 12327 RVA: 0x000D96C6 File Offset: 0x000D78C6
		public static ModuleInfo[] GetModuleInfos(int processId)
		{
			if (ProcessManager.IsNt)
			{
				return NtProcessManager.GetModuleInfos(processId);
			}
			return WinProcessManager.GetModuleInfos(processId);
		}

		// Token: 0x06003028 RID: 12328 RVA: 0x000D96DC File Offset: 0x000D78DC
		public static Microsoft.Win32.SafeHandles.SafeProcessHandle OpenProcess(int processId, int access, bool throwIfExited)
		{
			Microsoft.Win32.SafeHandles.SafeProcessHandle safeProcessHandle = Microsoft.Win32.NativeMethods.OpenProcess(access, false, processId);
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (!safeProcessHandle.IsInvalid)
			{
				return safeProcessHandle;
			}
			if (processId == 0)
			{
				throw new Win32Exception(5);
			}
			if (ProcessManager.IsProcessRunning(processId))
			{
				throw new Win32Exception(lastWin32Error);
			}
			if (throwIfExited)
			{
				throw new InvalidOperationException(SR.GetString("ProcessHasExited", new object[] { processId.ToString(CultureInfo.CurrentCulture) }));
			}
			return Microsoft.Win32.SafeHandles.SafeProcessHandle.InvalidHandle;
		}

		// Token: 0x06003029 RID: 12329 RVA: 0x000D9748 File Offset: 0x000D7948
		public static Microsoft.Win32.SafeHandles.SafeThreadHandle OpenThread(int threadId, int access)
		{
			Microsoft.Win32.SafeHandles.SafeThreadHandle safeThreadHandle2;
			try
			{
				Microsoft.Win32.SafeHandles.SafeThreadHandle safeThreadHandle = Microsoft.Win32.NativeMethods.OpenThread(access, false, threadId);
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (safeThreadHandle.IsInvalid)
				{
					if (lastWin32Error == 87)
					{
						throw new InvalidOperationException(SR.GetString("ThreadExited", new object[] { threadId.ToString(CultureInfo.CurrentCulture) }));
					}
					throw new Win32Exception(lastWin32Error);
				}
				else
				{
					safeThreadHandle2 = safeThreadHandle;
				}
			}
			catch (EntryPointNotFoundException ex)
			{
				throw new PlatformNotSupportedException(SR.GetString("Win2000Required"), ex);
			}
			return safeThreadHandle2;
		}

		// Token: 0x0600302A RID: 12330 RVA: 0x000D97C4 File Offset: 0x000D79C4
		public static bool IsRemoteMachine(string machineName)
		{
			if (machineName == null)
			{
				throw new ArgumentNullException("machineName");
			}
			if (machineName.Length == 0)
			{
				throw new ArgumentException(SR.GetString("InvalidParameter", new object[] { "machineName", machineName }));
			}
			string text;
			if (machineName.StartsWith("\\", StringComparison.Ordinal))
			{
				text = machineName.Substring(2);
			}
			else
			{
				text = machineName;
			}
			if (text.Equals("."))
			{
				return false;
			}
			StringBuilder stringBuilder = new StringBuilder(256);
			SafeNativeMethods.GetComputerName(stringBuilder, new int[] { stringBuilder.Capacity });
			string text2 = stringBuilder.ToString();
			return string.Compare(text2, text, StringComparison.OrdinalIgnoreCase) != 0;
		}
	}
}
