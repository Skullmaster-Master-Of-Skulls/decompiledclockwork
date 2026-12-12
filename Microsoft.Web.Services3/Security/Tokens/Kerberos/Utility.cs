using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace Microsoft.Web.Services3.Security.Tokens.Kerberos
{
	// Token: 0x0200025F RID: 607
	internal class Utility
	{
		// Token: 0x06001197 RID: 4503 RVA: 0x0004D521 File Offset: 0x0004C521
		private Utility()
		{
		}

		// Token: 0x06001198 RID: 4504 RVA: 0x0004D52C File Offset: 0x0004C52C
		internal static string GetStatusMessage(string apiName, uint status)
		{
			return SR.GetString("WSE594", new object[]
			{
				apiName,
				Utility.GetStatusMessage(status)
			});
		}

		// Token: 0x06001199 RID: 4505 RVA: 0x0004D558 File Offset: 0x0004C558
		internal static string GetStatusMessage(uint status)
		{
			return Utility.GetWinErrorMessage(NativeMethods.LsaNtStatusToWinError(status));
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x0004D568 File Offset: 0x0004C568
		internal static string GetWinErrorMessage(string apiName, uint winErrorCode)
		{
			return SR.GetString("WSE594", new object[]
			{
				apiName,
				Utility.GetWinErrorMessage(winErrorCode)
			});
		}

		// Token: 0x0600119B RID: 4507 RVA: 0x0004D594 File Offset: 0x0004C594
		private static string GetWinErrorMessage(uint winErrorCode)
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			if (NativeMethods.FormatMessage(FormatMessageFlags.FORMAT_MESSAGE_FROM_SYSTEM, IntPtr.Zero, winErrorCode, 0U, stringBuilder, 1024U, IntPtr.Zero) == 0U)
			{
				return SR.GetString("WSE595", new object[] { winErrorCode.ToString(CultureInfo.InvariantCulture) });
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x0004D5F8 File Offset: 0x0004C5F8
		internal static DateTime TimestampToDateTime(SECURITY_INTEGER timestamp)
		{
			long num = (long)timestamp.HighPart << 32;
			num += (long)((ulong)timestamp.LowPart);
			return DateTime.FromFileTime(num);
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x0004D620 File Offset: 0x0004C620
		internal static DateTime FromFileTime(global::System.Runtime.InteropServices.ComTypes.FILETIME fileTime)
		{
			long num = (long)fileTime.dwHighDateTime << 32;
			num += (long)fileTime.dwLowDateTime;
			return DateTime.FromFileTime(num);
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x0004D64A File Offset: 0x0004C64A
		internal static byte[] BufferToByteArray(IntPtr bufPtr, uint bufSize)
		{
			return Utility.BufferToByteArray(bufPtr, 0, (int)bufSize);
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x0004D654 File Offset: 0x0004C654
		internal static byte[] BufferToByteArray(IntPtr bufPtr, int offset, int length)
		{
			byte[] array = null;
			if (length > 0)
			{
				array = new byte[length];
				Marshal.Copy(bufPtr, array, offset, length);
			}
			return array;
		}
	}
}
