using System;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;

namespace System.IO.Ports
{
	// Token: 0x02000408 RID: 1032
	internal static class InternalResources
	{
		// Token: 0x0600269F RID: 9887 RVA: 0x000B1C15 File Offset: 0x000AFE15
		internal static void EndOfFile()
		{
			throw new EndOfStreamException(SR.GetString("IO_EOF_ReadBeyondEOF"));
		}

		// Token: 0x060026A0 RID: 9888 RVA: 0x000B1C28 File Offset: 0x000AFE28
		internal static string GetMessage(int errorCode)
		{
			StringBuilder stringBuilder = new StringBuilder(512);
			int num = SafeNativeMethods.FormatMessage(12800, IntPtr.Zero, (uint)errorCode, 0, stringBuilder, stringBuilder.Capacity, null);
			if (num != 0)
			{
				return stringBuilder.ToString();
			}
			return SR.GetString("IO_UnknownError", new object[] { errorCode });
		}

		// Token: 0x060026A1 RID: 9889 RVA: 0x000B1C7F File Offset: 0x000AFE7F
		internal static void FileNotOpen()
		{
			throw new ObjectDisposedException(null, SR.GetString("Port_not_open"));
		}

		// Token: 0x060026A2 RID: 9890 RVA: 0x000B1C91 File Offset: 0x000AFE91
		internal static void WrongAsyncResult()
		{
			throw new ArgumentException(SR.GetString("Arg_WrongAsyncResult"));
		}

		// Token: 0x060026A3 RID: 9891 RVA: 0x000B1CA2 File Offset: 0x000AFEA2
		internal static void EndReadCalledTwice()
		{
			throw new ArgumentException(SR.GetString("InvalidOperation_EndReadCalledMultiple"));
		}

		// Token: 0x060026A4 RID: 9892 RVA: 0x000B1CB3 File Offset: 0x000AFEB3
		internal static void EndWriteCalledTwice()
		{
			throw new ArgumentException(SR.GetString("InvalidOperation_EndWriteCalledMultiple"));
		}

		// Token: 0x060026A5 RID: 9893 RVA: 0x000B1CC4 File Offset: 0x000AFEC4
		internal static void WinIOError()
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			InternalResources.WinIOError(lastWin32Error, string.Empty);
		}

		// Token: 0x060026A6 RID: 9894 RVA: 0x000B1CE4 File Offset: 0x000AFEE4
		internal static void WinIOError(string str)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			InternalResources.WinIOError(lastWin32Error, str);
		}

		// Token: 0x060026A7 RID: 9895 RVA: 0x000B1D00 File Offset: 0x000AFF00
		internal static void WinIOError(int errorCode, string str)
		{
			if (errorCode <= 5)
			{
				if (errorCode - 2 > 1)
				{
					if (errorCode == 5)
					{
						if (str.Length == 0)
						{
							throw new UnauthorizedAccessException(SR.GetString("UnauthorizedAccess_IODenied_NoPathName"));
						}
						throw new UnauthorizedAccessException(SR.GetString("UnauthorizedAccess_IODenied_Path", new object[] { str }));
					}
				}
				else
				{
					if (str.Length == 0)
					{
						throw new IOException(SR.GetString("IO_PortNotFound"));
					}
					throw new IOException(SR.GetString("IO_PortNotFoundFileName", new object[] { str }));
				}
			}
			else if (errorCode != 32)
			{
				if (errorCode == 206)
				{
					throw new PathTooLongException(SR.GetString("IO_PathTooLong"));
				}
			}
			else
			{
				if (str.Length == 0)
				{
					throw new IOException(SR.GetString("IO_SharingViolation_NoFileName"));
				}
				throw new IOException(SR.GetString("IO_SharingViolation_File", new object[] { str }));
			}
			throw new IOException(InternalResources.GetMessage(errorCode), InternalResources.MakeHRFromErrorCode(errorCode));
		}

		// Token: 0x060026A8 RID: 9896 RVA: 0x000B1DEC File Offset: 0x000AFFEC
		internal static int MakeHRFromErrorCode(int errorCode)
		{
			return -2147024896 | errorCode;
		}
	}
}
