using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Web.Util
{
	// Token: 0x020001F2 RID: 498
	internal static class Debug
	{
		// Token: 0x060018BA RID: 6330 RVA: 0x00006164 File Offset: 0x00004364
		[Conditional("DBG")]
		internal static void Trace(string tagName, string message)
		{
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x00006164 File Offset: 0x00004364
		[Conditional("DBG")]
		internal static void Trace(string tagName, string message, bool includePrefix)
		{
		}

		// Token: 0x060018BC RID: 6332 RVA: 0x00006164 File Offset: 0x00004364
		[Conditional("DBG")]
		internal static void Trace(string tagName, string message, Exception e)
		{
		}

		// Token: 0x060018BD RID: 6333 RVA: 0x00006164 File Offset: 0x00004364
		[Conditional("DBG")]
		internal static void Trace(string tagName, Exception e)
		{
		}

		// Token: 0x060018BE RID: 6334 RVA: 0x00006164 File Offset: 0x00004364
		[Conditional("DBG")]
		internal static void Trace(string tagName, string message, Exception e, bool includePrefix)
		{
		}

		// Token: 0x060018BF RID: 6335 RVA: 0x00006164 File Offset: 0x00004364
		[Conditional("DBG")]
		public static void TraceException(string tagName, Exception e)
		{
		}

		// Token: 0x060018C0 RID: 6336 RVA: 0x00006164 File Offset: 0x00004364
		[Conditional("DBG")]
		internal static void Assert(bool assertion, string message)
		{
		}

		// Token: 0x060018C1 RID: 6337 RVA: 0x00006164 File Offset: 0x00004364
		[Conditional("DBG")]
		internal static void Assert(bool assertion)
		{
		}

		// Token: 0x060018C2 RID: 6338 RVA: 0x00006164 File Offset: 0x00004364
		[Conditional("DBG")]
		internal static void Fail(string message)
		{
		}

		// Token: 0x060018C3 RID: 6339 RVA: 0x00007722 File Offset: 0x00005922
		internal static bool IsTagEnabled(string tagName)
		{
			return false;
		}

		// Token: 0x060018C4 RID: 6340 RVA: 0x00007722 File Offset: 0x00005922
		internal static bool IsTagPresent(string tagName)
		{
			return false;
		}

		// Token: 0x060018C5 RID: 6341 RVA: 0x0004C94F File Offset: 0x0004AB4F
		internal static bool IsDebuggerPresent()
		{
			return Debug.NativeMethods.IsDebuggerPresent() || Debugger.IsAttached;
		}

		// Token: 0x060018C6 RID: 6342 RVA: 0x00006164 File Offset: 0x00004364
		[Conditional("DBG")]
		internal static void Break()
		{
		}

		// Token: 0x060018C7 RID: 6343 RVA: 0x00006164 File Offset: 0x00004364
		[Conditional("DBG")]
		internal static void AlwaysValidate(string tagName)
		{
		}

		// Token: 0x060018C8 RID: 6344 RVA: 0x00006164 File Offset: 0x00004364
		[Conditional("DBG")]
		internal static void CheckValid(bool assertion, string message)
		{
		}

		// Token: 0x060018C9 RID: 6345 RVA: 0x00006164 File Offset: 0x00004364
		[Conditional("DBG")]
		internal static void Validate(object obj)
		{
		}

		// Token: 0x060018CA RID: 6346 RVA: 0x00006164 File Offset: 0x00004364
		[Conditional("DBG")]
		internal static void ValidateArrayBounds<T>(T[] array, int offset, int count)
		{
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x00006164 File Offset: 0x00004364
		[Conditional("DBG")]
		internal static void Validate(string tagName, object obj)
		{
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x00006164 File Offset: 0x00004364
		[Conditional("DBG")]
		internal static void Dump(string tagName, object obj)
		{
		}

		// Token: 0x060018CD RID: 6349 RVA: 0x0002871A File Offset: 0x0002691A
		internal static string FormatUtcDate(DateTime utcTime)
		{
			return string.Empty;
		}

		// Token: 0x060018CE RID: 6350 RVA: 0x0002871A File Offset: 0x0002691A
		internal static string FormatLocalDate(DateTime localTime)
		{
			return string.Empty;
		}

		// Token: 0x04001789 RID: 6025
		internal const string TAG_INTERNAL = "Internal";

		// Token: 0x0400178A RID: 6026
		internal const string TAG_EXTERNAL = "External";

		// Token: 0x0400178B RID: 6027
		internal const string TAG_ALL = "*";

		// Token: 0x0400178C RID: 6028
		internal const string DATE_FORMAT = "yyyy/MM/dd HH:mm:ss.ffff";

		// Token: 0x0400178D RID: 6029
		internal const string TIME_FORMAT = "HH:mm:ss:ffff";

		// Token: 0x02000946 RID: 2374
		[SuppressUnmanagedCodeSecurity]
		private static class NativeMethods
		{
			// Token: 0x0600697A RID: 27002
			[DllImport("kernel32.dll")]
			internal static extern bool IsDebuggerPresent();
		}
	}
}
