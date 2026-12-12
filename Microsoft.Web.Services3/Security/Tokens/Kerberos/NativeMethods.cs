using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;

namespace Microsoft.Web.Services3.Security.Tokens.Kerberos
{
	// Token: 0x0200025E RID: 606
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	internal class NativeMethods
	{
		// Token: 0x06001188 RID: 4488 RVA: 0x0004D504 File Offset: 0x0004C504
		private NativeMethods()
		{
		}

		// Token: 0x06001189 RID: 4489
		[DllImport("Kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool CloseHandle(IntPtr hObject);

		// Token: 0x0600118A RID: 4490
		[DllImport("Advapi32.dll")]
		internal static extern uint LsaNtStatusToWinError(uint status);

		// Token: 0x0600118B RID: 4491
		[DllImport("Kernel32.dll")]
		internal static extern uint LocalFileTimeToFileTime([MarshalAs(UnmanagedType.LPStruct)] SECURITY_INTEGER lpLocalFileTime, [MarshalAs(UnmanagedType.LPStruct)] SECURITY_INTEGER lpFileTime);

		// Token: 0x0600118C RID: 4492
		[DllImport("Kernel32.dll")]
		internal static extern uint FormatMessage(FormatMessageFlags dwFlags, IntPtr lpSource, uint dwMessageId, uint dwLanguageId, StringBuilder lpBuffer, uint nSize, IntPtr Arguments);

		// Token: 0x0600118D RID: 4493
		[DllImport("security.Dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		internal static extern int AcquireCredentialsHandleW(string pszPrincipal, string pPackage, int fCredentialUse, IntPtr pvLogonId, IntPtr pAuthData, IntPtr pGetKeyFn, IntPtr pvGetKeyArgument, IntPtr phCredential, out long ptsExpiry);

		// Token: 0x0600118E RID: 4494
		[DllImport("secur32.dll")]
		internal static extern uint FreeCredentialsHandle(IntPtr phCredential);

		// Token: 0x0600118F RID: 4495
		[DllImport("secur32.dll")]
		internal static extern uint AcceptSecurityContext(IntPtr phCredential, IntPtr phContext, IntPtr pInput, uint fContextReq, uint TargetDataRep, IntPtr phNewContext, IntPtr pOutput, ref uint pfContextAttr, [MarshalAs(UnmanagedType.LPStruct)] SECURITY_INTEGER ptsTimeStamp);

		// Token: 0x06001190 RID: 4496
		[DllImport("secur32.dll")]
		internal static extern uint DeleteSecurityContext(IntPtr phContext);

		// Token: 0x06001191 RID: 4497
		[DllImport("secur32.dll")]
		internal static extern uint FreeContextBuffer(IntPtr buffer);

		// Token: 0x06001192 RID: 4498
		[DllImport("secur32.dll")]
		internal static extern uint InitializeSecurityContext(IntPtr phCredential, IntPtr phContext, string pszTargetName, uint fContextReq, uint Reserved1, uint TargetDataRep, IntPtr pInput, uint Reserved2, IntPtr phNewContext, IntPtr pOutput, ref uint pfContextAttr, [MarshalAs(UnmanagedType.LPStruct)] SECURITY_INTEGER ptsExpiry);

		// Token: 0x06001193 RID: 4499
		[DllImport("secur32.dll")]
		internal static extern uint QueryContextAttributes(IntPtr phContext, SecPkgAttr ulAttribute, ref SecPkgContext_SessionKey pBuffer);

		// Token: 0x06001194 RID: 4500
		[DllImport("secur32.dll")]
		internal static extern uint QueryContextAttributes(IntPtr phContext, SecPkgAttr ulAttribute, ref SecPkgContext_NativeNames pBuffer);

		// Token: 0x06001195 RID: 4501
		[DllImport("secur32.dll")]
		internal static extern uint QuerySecurityContextToken(IntPtr phContext, ref IntPtr phToken);

		// Token: 0x04000A9C RID: 2716
		private const string SECUR32 = "secur32.dll";

		// Token: 0x04000A9D RID: 2717
		private const string KERNEL32 = "Kernel32.dll";

		// Token: 0x04000A9E RID: 2718
		private const string ADVAPI32 = "Advapi32.dll";

		// Token: 0x04000A9F RID: 2719
		internal const int KERB_LOGON_FLAG_ALLOW_EXPIRED_TICKET = 1;

		// Token: 0x04000AA0 RID: 2720
		internal const string SE_SECURITY_NAME = "SeTcbPrivilege";

		// Token: 0x04000AA1 RID: 2721
		internal const int STATUS_SUCCESS = 0;

		// Token: 0x04000AA2 RID: 2722
		internal const uint TOKENBUFSIZE = 12288U;

		// Token: 0x04000AA3 RID: 2723
		internal static int TOKEN_ADJUST_PRIVILEGES = 32;

		// Token: 0x04000AA4 RID: 2724
		internal static int TOKEN_QUERY = 8;

		// Token: 0x04000AA5 RID: 2725
		internal static int SE_PRIVILEGE_ENABLED = 2;
	}
}
