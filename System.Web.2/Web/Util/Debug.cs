using System;
using System.Diagnostics;

namespace System.Web.Util
{
	// Token: 0x0200075C RID: 1884
	internal static class Debug
	{
		// Token: 0x06005BB6 RID: 23478 RVA: 0x001705D3 File Offset: 0x0016F5D3
		[Conditional("DBG")]
		internal static void Trace(string tagName, string message)
		{
		}

		// Token: 0x06005BB7 RID: 23479 RVA: 0x001705D5 File Offset: 0x0016F5D5
		[Conditional("DBG")]
		internal static void Trace(string tagName, string message, bool includePrefix)
		{
		}

		// Token: 0x06005BB8 RID: 23480 RVA: 0x001705D7 File Offset: 0x0016F5D7
		[Conditional("DBG")]
		internal static void Trace(string tagName, string message, Exception e)
		{
		}

		// Token: 0x06005BB9 RID: 23481 RVA: 0x001705D9 File Offset: 0x0016F5D9
		[Conditional("DBG")]
		internal static void Trace(string tagName, Exception e)
		{
		}

		// Token: 0x06005BBA RID: 23482 RVA: 0x001705DB File Offset: 0x0016F5DB
		[Conditional("DBG")]
		internal static void Trace(string tagName, string message, Exception e, bool includePrefix)
		{
		}

		// Token: 0x06005BBB RID: 23483 RVA: 0x001705DD File Offset: 0x0016F5DD
		[Conditional("DBG")]
		public static void TraceException(string tagName, Exception e)
		{
		}

		// Token: 0x06005BBC RID: 23484 RVA: 0x001705DF File Offset: 0x0016F5DF
		[Conditional("DBG")]
		internal static void Assert(bool assertion, string message)
		{
		}

		// Token: 0x06005BBD RID: 23485 RVA: 0x001705E1 File Offset: 0x0016F5E1
		[Conditional("DBG")]
		internal static void Assert(bool assertion)
		{
		}

		// Token: 0x06005BBE RID: 23486 RVA: 0x001705E3 File Offset: 0x0016F5E3
		[Conditional("DBG")]
		internal static void Fail(string message)
		{
		}

		// Token: 0x06005BBF RID: 23487 RVA: 0x001705E5 File Offset: 0x0016F5E5
		internal static bool IsTagEnabled(string tagName)
		{
			return false;
		}

		// Token: 0x06005BC0 RID: 23488 RVA: 0x001705E8 File Offset: 0x0016F5E8
		internal static bool IsTagPresent(string tagName)
		{
			return false;
		}

		// Token: 0x06005BC1 RID: 23489 RVA: 0x001705EB File Offset: 0x0016F5EB
		[Conditional("DBG")]
		internal static void Break()
		{
		}

		// Token: 0x06005BC2 RID: 23490 RVA: 0x001705ED File Offset: 0x0016F5ED
		[Conditional("DBG")]
		internal static void AlwaysValidate(string tagName)
		{
		}

		// Token: 0x06005BC3 RID: 23491 RVA: 0x001705EF File Offset: 0x0016F5EF
		[Conditional("DBG")]
		internal static void CheckValid(bool assertion, string message)
		{
		}

		// Token: 0x06005BC4 RID: 23492 RVA: 0x001705F1 File Offset: 0x0016F5F1
		[Conditional("DBG")]
		internal static void Validate(object obj)
		{
		}

		// Token: 0x06005BC5 RID: 23493 RVA: 0x001705F3 File Offset: 0x0016F5F3
		[Conditional("DBG")]
		internal static void Validate(string tagName, object obj)
		{
		}

		// Token: 0x06005BC6 RID: 23494 RVA: 0x001705F5 File Offset: 0x0016F5F5
		[Conditional("DBG")]
		internal static void Dump(string tagName, object obj)
		{
		}

		// Token: 0x06005BC7 RID: 23495 RVA: 0x001705F7 File Offset: 0x0016F5F7
		internal static string FormatUtcDate(DateTime utcTime)
		{
			return string.Empty;
		}

		// Token: 0x06005BC8 RID: 23496 RVA: 0x001705FE File Offset: 0x0016F5FE
		internal static string FormatLocalDate(DateTime localTime)
		{
			return string.Empty;
		}

		// Token: 0x0400311A RID: 12570
		internal const string TAG_INTERNAL = "Internal";

		// Token: 0x0400311B RID: 12571
		internal const string TAG_EXTERNAL = "External";

		// Token: 0x0400311C RID: 12572
		internal const string TAG_ALL = "*";

		// Token: 0x0400311D RID: 12573
		internal const string DATE_FORMAT = "yyyy/MM/dd HH:mm:ss.ffff";

		// Token: 0x0400311E RID: 12574
		internal const string TIME_FORMAT = "HH:mm:ss:ffff";
	}
}
