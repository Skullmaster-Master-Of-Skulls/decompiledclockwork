using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web.Hosting;
using Microsoft.Win32;

namespace System.Web.Util
{
	// Token: 0x02000208 RID: 520
	internal sealed class Misc
	{
		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x0600197E RID: 6526 RVA: 0x0004F88E File Offset: 0x0004DA8E
		internal static StringComparer CaseInsensitiveInvariantKeyComparer
		{
			get
			{
				if (Misc.s_caseInsensitiveInvariantKeyComparer == null)
				{
					Misc.s_caseInsensitiveInvariantKeyComparer = StringComparer.Create(CultureInfo.InvariantCulture, true);
				}
				return Misc.s_caseInsensitiveInvariantKeyComparer;
			}
		}

		// Token: 0x0600197F RID: 6527 RVA: 0x0004F8AC File Offset: 0x0004DAAC
		internal static void WriteUnhandledExceptionToEventLog(AppDomain appDomain, Exception exception)
		{
			if (appDomain == null || exception == null)
			{
				return;
			}
			ProcessImpersonationContext processImpersonationContext = null;
			try
			{
				processImpersonationContext = new ProcessImpersonationContext();
				string text = appDomain.GetData(".appId") as string;
				if (text == null)
				{
					text = appDomain.FriendlyName;
				}
				string text2 = SafeNativeMethods.GetCurrentProcessId().ToString(CultureInfo.InstalledUICulture);
				string @string = SR.Resources.GetString("Unhandled_Exception", CultureInfo.InstalledUICulture);
				Misc.ReportUnhandledException(exception, new string[] { @string, "\r\n\r\nApplication ID: ", text, "\r\n\r\nProcess ID: ", text2 });
			}
			catch
			{
			}
			finally
			{
				if (processImpersonationContext != null)
				{
					processImpersonationContext.Undo();
				}
			}
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x0004F960 File Offset: 0x0004DB60
		internal static void ReportUnhandledException(Exception e, string[] strings)
		{
			UnsafeNativeMethods.ReportUnhandledException(Misc.FormatExceptionMessage(e, strings));
		}

		// Token: 0x06001981 RID: 6529 RVA: 0x0004F970 File Offset: 0x0004DB70
		internal static string FormatExceptionMessage(Exception e, string[] strings)
		{
			StringBuilder stringBuilder = new StringBuilder(4096);
			for (int i = 0; i < strings.Length; i++)
			{
				stringBuilder.Append(strings[i]);
			}
			for (Exception ex = e; ex != null; ex = ex.InnerException)
			{
				if (ex == e)
				{
					stringBuilder.Append("\r\n\r\nException: ");
				}
				else
				{
					stringBuilder.Append("\r\n\r\nInnerException: ");
				}
				stringBuilder.Append(ex.GetType().FullName);
				stringBuilder.Append("\r\n\r\nMessage: ");
				stringBuilder.Append(ex.Message);
				stringBuilder.Append("\r\n\r\nStackTrace: ");
				stringBuilder.Append(ex.StackTrace);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001982 RID: 6530 RVA: 0x0004FA16 File Offset: 0x0004DC16
		internal static void CopyMemory(IntPtr src, int srcOffset, byte[] dest, int destOffset, int size)
		{
			Marshal.Copy(new IntPtr(src.ToInt64() + (long)srcOffset), dest, destOffset, size);
		}

		// Token: 0x06001983 RID: 6531 RVA: 0x0004FA30 File Offset: 0x0004DC30
		internal static void CopyMemory(byte[] src, int srcOffset, IntPtr dest, int destOffset, int size)
		{
			Marshal.Copy(src, srcOffset, new IntPtr(dest.ToInt64() + (long)destOffset), size);
		}

		// Token: 0x06001984 RID: 6532 RVA: 0x0004FA4C File Offset: 0x0004DC4C
		internal unsafe static void CopyMemory(IntPtr src, int srcOffset, IntPtr dest, int destOffset, int size)
		{
			byte* ptr = (byte*)(void*)src + srcOffset;
			byte* ptr2 = (byte*)(void*)dest + destOffset;
			StringUtil.memcpyimpl(ptr, ptr2, size);
		}

		// Token: 0x06001985 RID: 6533 RVA: 0x0004FA74 File Offset: 0x0004DC74
		internal static void ThrowIfFailedHr(int hresult)
		{
			if (hresult < 0)
			{
				Marshal.ThrowExceptionForHR(hresult);
			}
		}

		// Token: 0x06001986 RID: 6534 RVA: 0x0004FA80 File Offset: 0x0004DC80
		internal static IProcessHostSupportFunctions CreateLocalSupportFunctions(IProcessHostSupportFunctions proxyFunctions)
		{
			IProcessHostSupportFunctions processHostSupportFunctions = null;
			IntPtr iunknownForObject = Marshal.GetIUnknownForObject(proxyFunctions);
			if (IntPtr.Zero == iunknownForObject)
			{
				return null;
			}
			IntPtr zero = IntPtr.Zero;
			try
			{
				Guid guid = typeof(IProcessHostSupportFunctions).GUID;
				int num = Marshal.QueryInterface(iunknownForObject, ref guid, out zero);
				if (num < 0)
				{
					Marshal.ThrowExceptionForHR(num);
				}
				processHostSupportFunctions = (IProcessHostSupportFunctions)Marshal.GetObjectForIUnknown(zero);
			}
			finally
			{
				if (IntPtr.Zero != zero)
				{
					Marshal.Release(zero);
				}
				if (IntPtr.Zero != iunknownForObject)
				{
					Marshal.Release(iunknownForObject);
				}
			}
			return processHostSupportFunctions;
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x0004FB1C File Offset: 0x0004DD1C
		internal static RegistryKey OpenAspNetRegKey(string subKey)
		{
			string text = VersionInfo.SystemWebVersion;
			if (!string.IsNullOrEmpty(text))
			{
				int num = text.LastIndexOf('.');
				if (num > -1)
				{
					text = text.Substring(0, num + 1) + "0";
				}
			}
			string text2 = "Software\\Microsoft\\ASP.NET\\" + text;
			if (subKey != null)
			{
				text2 = text2 + "\\" + subKey;
			}
			return Registry.LocalMachine.OpenSubKey(text2);
		}

		// Token: 0x06001988 RID: 6536 RVA: 0x0004FB80 File Offset: 0x0004DD80
		[RegistryPermission(SecurityAction.LinkDemand, Unrestricted = true)]
		[RegistryPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static object GetAspNetRegValue(string subKey, string valueName, object defaultValue)
		{
			object obj;
			try
			{
				using (RegistryKey registryKey = Misc.OpenAspNetRegKey(subKey))
				{
					if (registryKey == null)
					{
						obj = defaultValue;
					}
					else
					{
						obj = registryKey.GetValue(valueName, defaultValue);
					}
				}
			}
			catch
			{
				obj = defaultValue;
			}
			return obj;
		}

		// Token: 0x040017CD RID: 6093
		private const string APPLICATION_ID = "\r\n\r\nApplication ID: ";

		// Token: 0x040017CE RID: 6094
		private const string PROCESS_ID = "\r\n\r\nProcess ID: ";

		// Token: 0x040017CF RID: 6095
		private const string EXCEPTION = "\r\n\r\nException: ";

		// Token: 0x040017D0 RID: 6096
		private const string INNER_EXCEPTION = "\r\n\r\nInnerException: ";

		// Token: 0x040017D1 RID: 6097
		private const string MESSAGE = "\r\n\r\nMessage: ";

		// Token: 0x040017D2 RID: 6098
		private const string STACK_TRACE = "\r\n\r\nStackTrace: ";

		// Token: 0x040017D3 RID: 6099
		private static StringComparer s_caseInsensitiveInvariantKeyComparer;
	}
}
