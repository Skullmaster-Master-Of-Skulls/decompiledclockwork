using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000184 RID: 388
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	internal class NativeMethods
	{
		// Token: 0x06000C4B RID: 3147 RVA: 0x0003670E File Offset: 0x0003570E
		private NativeMethods()
		{
		}

		// Token: 0x06000C4C RID: 3148
		[DllImport("Kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool CloseHandle(IntPtr hObject);

		// Token: 0x06000C4D RID: 3149
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool LogonUser(string lpszUsername, string lpszDomain, string lpszPassword, LogonType dwLogonType, LogonProvider dwLogonProvider, ref IntPtr phToken);
	}
}
