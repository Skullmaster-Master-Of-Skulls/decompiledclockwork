using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;

namespace System.ServiceProcess
{
	// Token: 0x0200000D RID: 13
	[ComVisible(false)]
	[SuppressUnmanagedCodeSecurity]
	internal static class SafeNativeMethods
	{
		// Token: 0x06000021 RID: 33
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern IntPtr OpenSCManager(string machineName, string databaseName, int access);

		// Token: 0x06000022 RID: 34
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool CloseServiceHandle(IntPtr handle);

		// Token: 0x06000023 RID: 35
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		public static extern int LsaClose(IntPtr objectHandle);

		// Token: 0x06000024 RID: 36
		[DllImport("advapi32.dll")]
		public static extern int LsaFreeMemory(IntPtr ptr);

		// Token: 0x06000025 RID: 37
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		public static extern int LsaNtStatusToWinError(int ntStatus);

		// Token: 0x06000026 RID: 38
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool GetServiceKeyName(IntPtr SCMHandle, string displayName, StringBuilder shortName, ref int shortNameLength);

		// Token: 0x06000027 RID: 39
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool GetServiceDisplayName(IntPtr SCMHandle, string shortName, StringBuilder displayName, ref int displayNameLength);
	}
}
