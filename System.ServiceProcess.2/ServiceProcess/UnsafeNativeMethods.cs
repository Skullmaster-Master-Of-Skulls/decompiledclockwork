using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.ServiceProcess
{
	// Token: 0x0200001F RID: 31
	[ComVisible(false)]
	[SuppressUnmanagedCodeSecurity]
	internal static class UnsafeNativeMethods
	{
		// Token: 0x060000E5 RID: 229
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public unsafe static extern bool ControlService(IntPtr serviceHandle, int control, NativeMethods.SERVICE_STATUS* pStatus);

		// Token: 0x060000E6 RID: 230
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public unsafe static extern bool QueryServiceStatus(IntPtr serviceHandle, NativeMethods.SERVICE_STATUS* pStatus);

		// Token: 0x060000E7 RID: 231
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool EnumServicesStatus(IntPtr databaseHandle, int serviceType, int serviceState, IntPtr status, int size, out int bytesNeeded, out int servicesReturned, ref int resumeHandle);

		// Token: 0x060000E8 RID: 232
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool EnumServicesStatusEx(IntPtr databaseHandle, int infolevel, int serviceType, int serviceState, IntPtr status, int size, out int bytesNeeded, out int servicesReturned, ref int resumeHandle, string group);

		// Token: 0x060000E9 RID: 233
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern IntPtr OpenService(IntPtr databaseHandle, string serviceName, int access);

		// Token: 0x060000EA RID: 234
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool StartService(IntPtr serviceHandle, int argNum, IntPtr argPtrs);

		// Token: 0x060000EB RID: 235
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool EnumDependentServices(IntPtr serviceHandle, int serviceState, IntPtr bufferOfENUM_SERVICE_STATUS, int bufSize, ref int bytesNeeded, ref int numEnumerated);

		// Token: 0x060000EC RID: 236
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool QueryServiceConfig(IntPtr serviceHandle, IntPtr query_service_config_ptr, int bufferSize, out int bytesNeeded);
	}
}
