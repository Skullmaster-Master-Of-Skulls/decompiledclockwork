using System;
using System.Globalization;
using System.Text;
using a.f;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Provides static methods useful for processing IMAP4 strings, dates, folder names, etc.
	/// </summary>
	// Token: 0x02000195 RID: 405
	public class ImapUtils
	{
		// Token: 0x06000E7D RID: 3709 RVA: 0x00035E6F File Offset: 0x00034E6F
		private ImapUtils()
		{
		}

		/// <summary>
		/// Returns the string containing the current date of the local computer in the IMAP4 format.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginSearch(System.Boolean,System.String,System.String,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <returns>The string containing the current date of the local computer in the IMAP4 format.</returns>
		/// <remarks>This method can be used to build "search by today's date" expressions
		/// when using <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" /> or <see cref="M:MailBee.ImapMail.Imap.BeginSearch(System.Boolean,System.String,System.String,System.AsyncCallback,System.Object)" /> methods.
		/// The IMAP4 protocol allows the client to search messages only by dates, not by exact datetime values.</remarks>
		/// <example>
		/// This sample prints the current date of the local computer as IMAP4-formatted string.
		/// <code lang="C#">
		/// using System;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Console.WriteLine(MailBee.ImapMail.ImapUtils.GetImapDateString());
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Console.WriteLine(MailBee.ImapMail.ImapUtils.GetImapDateString())
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000E7E RID: 3710 RVA: 0x00035E77 File Offset: 0x00034E77
		public static string GetImapDateString()
		{
			return ImapUtils.GetImapDateString(DateTime.Today);
		}

		/// <summary>
		/// Returns the string containing the specified date value in the IMAP4 format.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginSearch(System.Boolean,System.String,System.String,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <param name="dt">The date and time value to return the date for.</param>
		/// <returns>The IMAP4 date string in "dd-MMM-yyyy" format.</returns>
		/// <remarks>This method can be used to build "search by date" expressions
		/// when using <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" /> or <see cref="M:MailBee.ImapMail.Imap.BeginSearch(System.Boolean,System.String,System.String,System.AsyncCallback,System.Object)" /> methods.
		/// The IMAP4 protocol allows the client to search messages only by dates, not by exact datetime values.</remarks>
		/// <example>
		/// This sample prints the current date of the local computer as IMAP4-formatted string. 
		/// <code lang="C#">
		/// using System;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Console.WriteLine(
		/// 			MailBee.ImapMail.ImapUtils.GetImapDateString(DateTime.Now));
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Console.WriteLine( _
		/// 			MailBee.ImapMail.ImapUtils.GetImapDateString(DateTime.Now))
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000E7F RID: 3711 RVA: 0x00035E83 File Offset: 0x00034E83
		public static string GetImapDateString(DateTime dt)
		{
			return ImapUtils.GetImapDateTimeString(dt, false, false);
		}

		/// <summary>
		/// Returns the string containing the current date and time of the local computer in the IMAP4 format.
		/// </summary>
		/// <returns>The current date and time of the local computer as string in "dd-MMM-yyyy HH:mm:ss +/-HHmm" format.</returns>
		/// <example>
		/// This sample prints the current datetime of the local computer as IMAP4-formatted string. 
		/// <code lang="C#">
		/// using System;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Console.WriteLine(MailBee.ImapMail.ImapUtils.GetImapDateTimeString());
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Console.WriteLine(MailBee.ImapMail.ImapUtils.GetImapDateTimeString())
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000E80 RID: 3712 RVA: 0x00035E8D File Offset: 0x00034E8D
		public static string GetImapDateTimeString()
		{
			return ImapUtils.GetImapDateTimeString(DateTime.Now);
		}

		/// <summary>
		/// Returns the string containing the specified local date and time value in the IMAP4 format.
		/// </summary>
		/// <param name="dt">The date and time in the timezone of the local computer.</param>
		/// <returns>The IMAP4 datetime string in "dd-MMM-yyyy HH:mm:ss +/-HHmm" format.</returns>
		/// <example>
		/// This sample prints the current datetime of the local computer as IMAP4-formatted string. 
		/// <code lang="C#">
		/// using System;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Console.WriteLine(
		/// 			MailBee.ImapMail.ImapUtils.GetImapDateTimeString(DateTime.Now));
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Console.WriteLine( _
		/// 			MailBee.ImapMail.ImapUtils.GetImapDateTimeString(DateTime.Now))
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000E81 RID: 3713 RVA: 0x00035E99 File Offset: 0x00034E99
		public static string GetImapDateTimeString(DateTime dt)
		{
			return ImapUtils.GetImapDateTimeString(dt, true, false);
		}

		/// <summary>
		/// Returns the string containing the specified date and time value in the IMAP4 format.
		/// </summary>
		/// <param name="dt">The date and time in UTC or local timezone.</param>
		/// <param name="includeTime">If <b>true</b>, the date, time, and timezone will be included into the resulting string;
		/// otherwise, only the date will be included.</param>
		/// <param name="isUtc">Indicates if <paramref name="dt" /> is UTC time or local time.
		/// Ignored if <paramref name="includeTime" /> is <b>false</b>.</param>
		/// <returns>The IMAP4 datetime string in "dd-MMM-yyyy HH:mm:ss +/-HHmm", "dd-MMM-yyyy HH:mm:ss", or "dd-MMM-yyyy" format.</returns>
		/// <remarks>
		/// <para>When <paramef name="isUtc" /> is <b>true</b>, the timezone part of the returned string will be "+0000";
		/// otherwise, the local timezone in "+/-HHmm" format (such as "-0500" for EST). However, if <paramref name="includeTime" />
		/// is <b>false</b>, the time and timezone information will not be appended to the resulting string.
		/// "</para>
		/// <para>When uploading messages with <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> method, the datetime value can contain all 3 fields (date, time, and timezone).
		/// When searching messages with <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" /> method, datetime values can contain only date field.</para>
		/// </remarks>
		/// <example>
		/// This sample prints UTC and local time versions of certain <see cref="T:System.DateTime" /> value as IMAP4-formatted strings. 
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Assume it's 31-Dec-2005 20:00:00 (24 hrs clock) now,
		/// 		// and the local timezone is EST (UTC minus 5 hrs 0 mins).
		/// 		DateTime dtLocal = DateTime.Now;
		/// 		DateTime dtUtc = dtLocal.ToUniversalTime();
		///
		/// 		Console.WriteLine(ImapUtils.GetImapDateTimeString(dtLocal, true, false));
		/// 		// The output: 31-Dec-2005 20:00:00 -0500
		///
		/// 		Console.WriteLine(ImapUtils.GetImapDateTimeString(dtUtc, true, true));
		/// 		// The output: 01-Jan-2006 01:00:00 +0000
		///
		/// 		Console.WriteLine(ImapUtils.GetImapDateTimeString(dtLocal, false, false));
		/// 		// The output: 31-Dec-2005
		///
		/// 		Console.WriteLine(ImapUtils.GetImapDateTimeString(dtUtc, false, true));
		/// 		// The output: 01-Jan-2006
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Assume it's 31-Dec-2005 20:00:00 (24 hrs clock) now,
		/// 		' and the local timezone is EST (UTC minus 5 hrs 0 mins).
		/// 		Dim dtLocal, dtUtc As DateTime
		///
		/// 		dtLocal = DateTime.Now()
		/// 		dtUtc = dtLocal.ToUniversalTime()
		///
		/// 		Console.WriteLine(ImapUtils.GetImapDateTimeString(dtLocal, True, False))
		/// 		' The output: 31-Dec-2005 20:00:00 -0500
		///
		/// 		Console.WriteLine(ImapUtils.GetImapDateTimeString(dtUtc, True, True))
		/// 		' The output: 01-Jan-2006 01:00:00 +0000
		///
		/// 		Console.WriteLine(ImapUtils.GetImapDateTimeString(dtLocal, False, False))
		/// 		' The output: 31-Dec-2005
		///
		/// 		Console.WriteLine(ImapUtils.GetImapDateTimeString(dtUtc, False, True))
		/// 		' The output: 01-Jan-2006
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000E82 RID: 3714 RVA: 0x00035EA4 File Offset: 0x00034EA4
		public static string GetImapDateTimeString(DateTime dt, bool includeTime, bool isUtc)
		{
			string text = null;
			if (isUtc)
			{
				if (includeTime)
				{
					text = "+0000";
				}
			}
			else if (includeTime)
			{
				TimeSpan utcOffset = TimeZone.CurrentTimeZone.GetUtcOffset(dt);
				if (utcOffset < TimeSpan.Zero)
				{
					text = " -";
				}
				else
				{
					text = " +";
				}
				text += Math.Abs(utcOffset.Hours).ToString("##00");
				text += Math.Abs(utcOffset.Minutes).ToString("##00");
			}
			return ImapUtils.GetImapDateTimeString(dt, includeTime, text);
		}

		/// <summary>
		/// Returns the string containing the specified date and time value in the IMAP4 format.
		/// </summary>
		/// <param name="dt">The date and time.</param>
		/// <param name="includeTime">If <b>true</b>, the date, time, and timezone will be included into the resulting string; otherwise, only the date will be included.</param>
		/// <param name="timeZoneOffset">The timezone string in "+/-HHmm" format, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if no timezone should be specified. Ignored if <paramref name="includeTime" /> is <b>false</b>.</param>
		/// <returns>The IMAP4 datetime string in "dd-MMM-yyyy HH:mm:ss +/-HHmm", "dd-MMM-yyyy HH:mm:ss", or "dd-MMM-yyyy" format.</returns>
		/// <remarks>
		/// <para>When uploading messages with <see cref="M:MailBee.ImapMail.Imap.UploadMessage(MailBee.Mime.MailMessage,System.String,System.String,System.String,System.Boolean,MailBee.ImapMail.UidPlusResult)" /> method, the datetime value can contain all 3 fields (date, time, and timezone).
		/// When searching messages with <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" /> method, datetime values can contain only date field.</para>
		/// </remarks>
		/// <example>
		/// This sample prints certain <see cref="T:System.DateTime" /> value as IMAP4-formatted string. 
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Assume it's 8 Apr 2006 14:45:50 (24 hrs clock) now,
		/// 		// and the local timezone is EDT (UTC minus 4 hrs 0 mins).
		/// 		DateTime dt = DateTime.Now;
		///
		/// 		Console.WriteLine(ImapUtils.GetImapDateTimeString(dt, true, "-0400"));
		/// 		// The output: 08-Apr-2006 14:45:50 -0400
		///
		/// 		Console.WriteLine(ImapUtils.GetImapDateTimeString(dt, false, "-0400"));
		/// 		// The output: 08-Apr-2006
		///
		/// 		Console.WriteLine(ImapUtils.GetImapDateTimeString(dt, true, null));
		/// 		// The output: 08-Apr-2006 14:45:50
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Assume it's 8 Apr 2006 14:45:50 (24 hrs clock) now,
		/// 		' and the local timezone is EDT (UTC minus 4 hrs 0 mins).
		///
		/// 		Dim dt As DateTime = DateTime.Now
		///
		/// 		Console.WriteLine(ImapUtils.GetImapDateTimeString(dt, True, "-0400"))
		/// 		' The output: 08-Apr-2006 14:45:50 -0400
		///
		/// 		Console.WriteLine(ImapUtils.GetImapDateTimeString(dt, False, "-0400"))
		/// 		' The output: 08-Apr-2006
		///
		/// 		Console.WriteLine(ImapUtils.GetImapDateTimeString(dt, True, CType(Nothing, String)))
		/// 		' The output: 08-Apr-2006 14:45:50
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000E83 RID: 3715 RVA: 0x00035F34 File Offset: 0x00034F34
		public static string GetImapDateTimeString(DateTime dt, bool includeTime, string timeZoneOffset)
		{
			if (timeZoneOffset == null || !includeTime)
			{
				timeZoneOffset = string.Empty;
			}
			if (timeZoneOffset.Length > 0 && !char.IsWhiteSpace(timeZoneOffset[0]))
			{
				timeZoneOffset = " " + timeZoneOffset;
			}
			string text = (includeTime ? "dd-MMM-yyyy HH:mm:ss" : "dd-MMM-yyyy");
			return dt.ToString(text, DateTimeFormatInfo.InvariantInfo) + timeZoneOffset;
		}

		/// <summary>
		/// Converts the datetime string in IMAP4 format into <see cref="T:System.DateTime" /> value.
		/// </summary>
		/// <param name="dateTimeString">The datetime string in IMAP4 format (can contain: date; date and time; date, time, and timezone).</param>
		/// <returns>The <see cref="T:System.DateTime" /> value representing the parsed IMA4 datetime string, or <see cref="F:System.DateTime.MinValue" /> if the
		/// specified datetime string could not be parsed.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="dateTimeString" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>The returned date is in UTC (GMT) time. To convert it into local time, the developer can use <see cref="M:System.DateTime.ToLocalTime" /> method.</remarks>
		/// <example>
		/// This sample parses a few IMAP4 datetime strings into <see cref="T:System.DateTime" /> structures
		/// and prints the results as UTC time and local time.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.ImapMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		DateTime dt;
		/// 		string dtString;
		///
		/// 		dtString = "08-Sep-2004 13:47:32 -0400";
		///
		/// 		Console.WriteLine(dtString);
		/// 		dt = ImapUtils.GetDateTimeFromImapDate(dtString);
		/// 		Console.WriteLine("UTC time: " + dt);
		/// 		Console.WriteLine("Local time: " + dt.ToLocalTime());
		/// 		Console.WriteLine();
		///
		/// 		dtString = "20-May-2005 00:47:32";
		///
		/// 		Console.WriteLine(dtString);
		/// 		dt = ImapUtils.GetDateTimeFromImapDate(dtString);
		/// 		Console.WriteLine("UTC time: " + dt);
		/// 		Console.WriteLine("Local time: " + dt.ToLocalTime());
		/// 		Console.WriteLine();
		///
		/// 		dtString = "31-Jan-2005";
		///
		/// 		Console.WriteLine(dtString);
		/// 		dt = ImapUtils.GetDateTimeFromImapDate(dtString);
		/// 		Console.WriteLine("UTC time: " + dt);
		/// 		Console.WriteLine("Local time: " + dt.ToLocalTime());
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Dim dt As DateTime
		/// 		Dim dtString As String
		///
		/// 		dtString = "08-Sep-2004 13:47:32 -0400"
		///
		/// 		Console.WriteLine(dtString)
		/// 		dt = ImapUtils.GetDateTimeFromImapDate(dtString)
		/// 		Console.WriteLine("UTC time: " &amp; dt)
		/// 		Console.WriteLine("Local time: " &amp; dt.ToLocalTime())
		/// 		Console.WriteLine()
		///
		/// 		dtString = "20-May-2005 00:47:32"
		///
		/// 		Console.WriteLine(dtString)
		/// 		dt = ImapUtils.GetDateTimeFromImapDate(dtString)
		/// 		Console.WriteLine("UTC time: " &amp; dt)
		/// 		Console.WriteLine("Local time: " &amp; dt.ToLocalTime())
		/// 		Console.WriteLine()
		///
		/// 		dtString = "31-Jan-2005"
		///
		/// 		Console.WriteLine(dtString)
		/// 		dt = ImapUtils.GetDateTimeFromImapDate(dtString)
		/// 		Console.WriteLine("UTC time: " &amp; dt)
		/// 		Console.WriteLine("Local time: " &amp; dt.ToLocalTime())
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000E84 RID: 3716 RVA: 0x00035F98 File Offset: 0x00034F98
		public static DateTime GetDateTimeFromImapDate(string dateTimeString)
		{
			if (dateTimeString == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			DateTime dateTime;
			try
			{
				dateTimeString = dateTimeString.Trim();
				string[] array = dateTimeString.Split(null);
				string text = "d-MMM-yyyy";
				if (array.Length >= 2 && array[1].IndexOf(':') > 0)
				{
					text += " H:m:s";
				}
				if (array.Length >= 3)
				{
					text += " zzz";
				}
				dateTime = DateTime.ParseExact(dateTimeString, text, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.AllowInnerWhite | DateTimeStyles.AdjustToUniversal);
			}
			catch
			{
				dateTime = DateTime.MinValue;
			}
			return dateTime;
		}

		/// <summary>
		/// Converts the specified string into the IMAP4 quoted string.
		/// <seealso cref="M:MailBee.ImapMail.ImapUtils.ToUtf8QuotedString(System.String)" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" />
		/// <seealso cref="M:MailBee.ImapMail.Imap.BeginSearch(System.Boolean,System.String,System.String,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <param name="s">The string to be converted into the IMAP4 quoted string.</param>
		/// <returns>The IMAP4 quoted string.</returns>
		/// <remarks>
		/// <para>This method escapes all quote and backslash characters and
		/// encloses the result in quotes. If <paramref name="s" /> is a null reference (<b>Nothing</b>)
		/// in Visual Basic), empty quoted string ("") is returned.</para>
		/// <para>The method can be used to build "search by text" expressions
		/// when using <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" /> or <see cref="M:MailBee.ImapMail.Imap.BeginSearch(System.Boolean,System.String,System.String,System.AsyncCallback,System.Object)" /> methods.</para>
		/// <note>If you need to search non-ASCII strings (non-English), use <see cref="M:MailBee.ImapMail.ImapUtils.ToUtf8QuotedString(System.String)" /> method instead.
		/// Also, <i>charset</i> parameter in <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" /> method call must be "UTF-8".</note>
		/// <note>With Gmail, use <see cref="M:MailBee.ImapMail.ImapUtils.ToLiteral(System.String)" /> method instead.</note>
		/// </remarks>
		// Token: 0x06000E85 RID: 3717 RVA: 0x00036024 File Offset: 0x00035024
		public static string ToQuotedString(string s)
		{
			if (s == null)
			{
				return "\"\"";
			}
			return "\"" + global::a.f.b.a(s) + "\"";
		}

		/// <summary>
		/// Converts the specified string into the IMAP4 quoted and UTF-8 encoded string.
		/// </summary>
		/// <param name="s">The string to be converted into the IMAP4 quoted and UTF-8 encoded string.</param>
		/// <returns>The IMAP4 quoted and UTF-8 encoded string.</returns>
		/// <remarks>The method can be used to build "search by non-English text" expressions
		/// when using <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" /> or <see cref="M:MailBee.ImapMail.Imap.BeginSearch(System.Boolean,System.String,System.String,System.AsyncCallback,System.Object)" /> methods.
		/// <note>With Gmail, use <see cref="M:MailBee.ImapMail.ImapUtils.ToLiteral(System.String)" /> method instead.</note>
		/// </remarks>
		// Token: 0x06000E86 RID: 3718 RVA: 0x00036044 File Offset: 0x00035044
		public static string ToUtf8QuotedString(string s)
		{
			if (s == null)
			{
				return "\"\"";
			}
			return "\"" + global::a.f.b.a(Global.DefaultEncoding.GetString(Encoding.UTF8.GetBytes(s))) + "\"";
		}

		/// <summary>
		/// Converts the specified string into the IMAP4 UTF-7 Modified quoted string.
		/// <seealso cref="M:MailBee.ImapMail.Imap.ExecuteCustomCommand(System.String,System.String)" />
		/// </summary>
		/// <param name="s">The string (usually, a folder name) to be converted into the IMAP4 UTF-7 Modified quoted string.</param>
		/// <returns>The IMAP4 UTF-7 Modified quoted string.</returns>
		/// <remarks>
		/// <para>This method converts the source string contents into UTF-7 Modified string and
		/// escapes all quote and backslash characters and
		/// encloses the result in quotes. If <paramref name="s" /> is a null reference (<b>Nothing</b>)
		/// in Visual Basic), empty quoted string ("") is returned.</para>
		/// <para>The method can be used to refer international folder names when building an IMAP4 request to
		/// create/delete/rename or otherwise manage folder manually (i.e.
		/// using <see cref="M:MailBee.ImapMail.Imap.ExecuteCustomCommand(System.String,System.String)" /> method).</para>
		/// <note><see cref="M:MailBee.ImapMail.Imap.SelectFolder(System.String)" />, <see cref="M:MailBee.ImapMail.Imap.CreateFolder(System.String)" />, etc
		/// apply character escaping and UTF-7 Modified transformations automatically
		/// (unless <see cref="P:MailBee.ImapMail.Imap.Utf7EncodeFolderNames" /> is <b>false</b>). The developer
		/// should not attempt to use <see cref="M:MailBee.ImapMail.ImapUtils.ToUtf7QuotedString(System.String)" /> method in this case.
		/// Even if <see cref="P:MailBee.ImapMail.Imap.Utf7EncodeFolderNames" /> is <b>false</b>, quote and backslash characters in folder names are still automatically escaped,
		/// and the developer should use <see cref="M:MailBee.ImapMail.ImapUtils.ToUtf7String(System.String)" /> rather than <see cref="M:MailBee.ImapMail.ImapUtils.ToUtf7QuotedString(System.String)" />
		/// to apply UTF-7 Modified.</note>
		/// </remarks>
		// Token: 0x06000E87 RID: 3719 RVA: 0x00036078 File Offset: 0x00035078
		public static string ToUtf7QuotedString(string s)
		{
			if (s == null)
			{
				return "\"\"";
			}
			return "\"" + global::a.f.b.a(s, true) + "\"";
		}

		/// <summary>
		/// Converts the specified string into the IMAP4 UTF-7 Modified string.
		/// <seealso cref="M:MailBee.ImapMail.ImapUtils.ToUtf7QuotedString(System.String)" />
		/// </summary>
		/// <param name="s">The string (usually, a folder name) to be converted into the IMAP4 UTF-7 Modified string.</param>
		/// <returns>The IMAP4 UTF-7 Modified string, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if <paramref name="s" /> is a null reference.</returns>
		/// <remarks>
		/// <para>
		/// <see cref="M:MailBee.ImapMail.ImapUtils.ToUtf7QuotedString(System.String)" /> method should be used in the case if the developer constructs
		/// the entire request manually (for instance, for further sending it to the server using
		/// <see cref="M:MailBee.ImapMail.Imap.ExecuteCustomCommand(System.String,System.String)" /> method) and wants the target string being enclosed in quotes
		/// (including proper escaping of any quotes inside the string) as well as being UTF-7M transformed.</para>
		/// <para><see cref="M:MailBee.ImapMail.ImapUtils.ToUtf7String(System.String)" /> method should be used for strings which will be quote/slash-escaped later (for instance, if the result
		/// of <see cref="M:MailBee.ImapMail.ImapUtils.ToUtf7String(System.String)" /> is passed to a method such as <see cref="M:MailBee.ImapMail.Imap.SelectFolder(System.String)" /> which automatically
		/// escapes folder names).</para>
		/// <note>By default (<see cref="P:MailBee.ImapMail.Imap.Utf7EncodeFolderNames" /> is <b>true</b>), all <see cref="T:MailBee.ImapMail.Imap" /> methods which deal with folder names
		/// apply UTF-7M automatically (and there is no need to use <see cref="M:MailBee.ImapMail.ImapUtils.ToUtf7String(System.String)" /> method).
		/// Even if <see cref="P:MailBee.ImapMail.Imap.Utf7EncodeFolderNames" /> is <b>false</b> and there is a need to process (e.g. select) a folder which
		/// name was received from the server, it's usually easier to directly use raw names of folders (e.g. <see cref="P:MailBee.ImapMail.Folder.RawName" />)
		/// than to manually convert decoded names (such as <see cref="P:MailBee.ImapMail.Folder.Name" />) back to UTF-7M.</note>
		/// </remarks>
		// Token: 0x06000E88 RID: 3720 RVA: 0x00036099 File Offset: 0x00035099
		public static string ToUtf7String(string s)
		{
			if (s == null)
			{
				return null;
			}
			return f.b(s);
		}

		/// <summary>
		/// Converts the specified string from the IMAP4 UTF-7 Modified encoding into human-readable form.
		/// <seealso cref="M:MailBee.ImapMail.ImapUtils.ToUtf7String(System.String)" />
		/// </summary>
		/// <param name="s">The string (usually, a folder name) to be converted from the IMAP4 UTF-7 Modified string.</param>
		/// <returns>The decoded human-readable string, or a null reference (<b>Nothing</b> in Visual Basic) if <paramref name="s" /> is a null reference.</returns>
		/// <remarks>
		/// This method can be used to decode UTF-7 Mofified folder names into real values.
		/// <note>All <see cref="T:MailBee.ImapMail.Imap" /> methods which deal with folder names
		/// apply UTF-7M automatically and produce <see cref="T:MailBee.ImapMail.Folder" /> objects which already have their <see cref="P:MailBee.ImapMail.Folder.Name" /> and <see cref="P:MailBee.ImapMail.Folder.ShortName" /> values
		/// properly decoded (although <see cref="P:MailBee.ImapMail.Folder.RawName" /> is also available). There is no need to use <see cref="M:MailBee.ImapMail.ImapUtils.FromUtf7String(System.String)" /> method in this case.
		/// The same is true for folder names in other objects (such as <see cref="T:MailBee.ImapMail.FolderStatus" />).</note>
		/// </remarks>
		// Token: 0x06000E89 RID: 3721 RVA: 0x000360A6 File Offset: 0x000350A6
		public static string FromUtf7String(string s)
		{
			if (s == null)
			{
				return null;
			}
			return f.a(s);
		}

		/// <overloads>Converts a text string into IMAP LITERAL+ string.</overloads>
		/// <summary>
		/// Converts a text string into UTF-8 encoded IMAP LITERAL+ string.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" />
		/// </summary>
		/// <param name="s">The text string to convert.</param>
		/// <returns>The UTF-8 encoded LITERAL+ string, or an empty quoted string ("") if the source string is an empty string or
		/// a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <remarks>
		/// <para>You'll typically use this method to build search string in UTF-8 charset when the IMAP server is Gmail.</para>
		/// <note>This method produces literals in very efficient LITERAL+ syntax. Gmail does not advertize the support of LITERAL+ extension but it's actually supported.</note>
		/// </remarks>
		// Token: 0x06000E8A RID: 3722 RVA: 0x000360B3 File Offset: 0x000350B3
		public static string ToLiteral(string s)
		{
			return ImapUtils.ToLiteral(s, null, null);
		}

		/// <summary>
		/// Converts a text string into IMAP LITERAL+ string.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" />
		/// </summary>
		/// <param name="s">The text string to convert.</param>
		/// <param name="charsetEncoding">Denotes the charset of the resulting string. If a null reference (<b>Nothing</b> in Visual Basic), <see cref="P:System.Text.Encoding.UTF8" /> is used.
		/// Must match the <i>charset</i> specified in <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" /> method call.</param>
		/// <param name="requestEncoding">Must match <see cref="P:MailBee.ImapMail.Imap.RequestEncoding" /> value. If a null reference,
		/// <see cref="P:MailBee.Global.DefaultEncoding" /> is used (<see cref="P:MailBee.ImapMail.Imap.RequestEncoding" /> uses the same default value).</param>
		/// <returns>The encoded LITERAL+ string, or an empty quoted string ("") if the source string is an empty string or
		/// a null reference.</returns>
		/// <remarks>
		/// <para>You'll typically use this method to build search string in non-ASCII charset when the IMAP server is Gmail.</para>
		/// <para>If you're using UTF-8 charset for search strings and you never changed <see cref="P:MailBee.ImapMail.Imap.RequestEncoding" /> from its default value,
		/// use <see cref="M:MailBee.ImapMail.ImapUtils.ToLiteral(System.String)" /> overload instead.</para>
		/// <note>This method produces literals in very efficient LITERAL+ syntax. Gmail does not advertize the support of LITERAL+ extension but it's actually supported.</note>
		/// </remarks>
		// Token: 0x06000E8B RID: 3723 RVA: 0x000360C0 File Offset: 0x000350C0
		public static string ToLiteral(string s, Encoding charsetEncoding, Encoding requestEncoding)
		{
			if (s == null || s == string.Empty)
			{
				return "\"\"";
			}
			if (charsetEncoding == null)
			{
				charsetEncoding = Encoding.UTF8;
			}
			if (requestEncoding == null)
			{
				requestEncoding = Global.DefaultEncoding;
			}
			byte[] bytes = charsetEncoding.GetBytes(s);
			return "{" + bytes.Length.ToString() + "+}\r\n" + requestEncoding.GetString(bytes, 0, bytes.Length);
		}

		/// <summary>
		/// Creates IMAP search query of AND type.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" />
		/// </summary>
		/// <param name="list">Search conditions to be ANDed.</param>
		/// <returns>The string containing ANDed search conditions.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// Any of the specified search conditions is a null reference (<b>Nothing</b> in Visual Basic) or an empty string,
		/// or if the specified list of search conditions is empty.
		/// </exception>
		/// <remarks>
		/// <para>This method allows you to produce ANDed query you can then pass to <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" /> method.
		/// You can combine this method with other methods like <see cref="M:MailBee.ImapMail.ImapUtils.AnyOf(System.String[])" /> to build complex and nested queries.</para>
		/// <para>For instance, <c>ImapUtils.AllOf("SINCE 1-Feb-1994", "FLAGGED", "OLD")</c> returns <c>(SINCE 1-Feb-1994 FLAGGED OLD)</c>.</para>
		/// </remarks>
		// Token: 0x06000E8C RID: 3724 RVA: 0x00036124 File Offset: 0x00035124
		public static string AllOf(params string[] list)
		{
			foreach (string text in list)
			{
				if (text == null || text == string.Empty)
				{
					throw new MailBeeInvalidArgumentException(22);
				}
			}
			int i = list.Length;
			if (i == 0)
			{
				throw new MailBeeInvalidArgumentException(22);
			}
			if (i != 1)
			{
				return "(" + string.Join(" ", list) + ")";
			}
			return list[0];
		}

		/// <summary>
		/// Creates IMAP search query of OR type.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" />
		/// </summary>
		/// <param name="list">Search conditions to be ORed.</param>
		/// <returns>The string containing ORed search conditions.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// Any of the specified search conditions is a null reference (<b>Nothing</b> in Visual Basic) or an empty string,
		/// or if the specified list of search conditions is empty.
		/// </exception>
		/// <remarks>
		/// <para>This method allows you to produce ORed query you can then pass to <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" /> method.
		/// You can combine this method with other methods like <see cref="M:MailBee.ImapMail.ImapUtils.AllOf(System.String[])" /> to build complex queries.</para>
		/// <para>For instance, <c>ImapUtils.AnyOf("SINCE 1-Feb-1994", "FLAGGED", "OLD")</c> returns <c>(OR (OR 1-Feb-1994 FLAGGED) OLD)</c>.</para>
		/// </remarks>
		// Token: 0x06000E8D RID: 3725 RVA: 0x00036190 File Offset: 0x00035190
		public static string AnyOf(params string[] list)
		{
			foreach (string text in list)
			{
				if (text == null || text == string.Empty)
				{
					throw new MailBeeInvalidArgumentException(22);
				}
			}
			int i = list.Length;
			if (i == 0)
			{
				throw new MailBeeInvalidArgumentException(22);
			}
			if (i != 1)
			{
				string text2 = list[0];
				for (int j = 1; j < list.Length; j++)
				{
					text2 = string.Concat(new string[]
					{
						"(OR ",
						text2,
						" ",
						list[j],
						")"
					});
				}
				return text2;
			}
			return list[0];
		}

		/// <summary>
		/// Creates IMAP search query of NOT type.
		/// <seealso cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" />
		/// </summary>
		/// <param name="s">Search condition to be inverted.</param>
		/// <returns>The string containing the inverted search condition.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// The specified string is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.
		/// </exception>
		/// <remarks>
		/// <para>This method allows you to produce the inverted query you can then pass to <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" /> method.
		/// You can combine this method with other methods like <see cref="M:MailBee.ImapMail.ImapUtils.AnyOf(System.String[])" /> to build complex queries.</para>
		/// <para>For instance, if <paramref name="s" /> is <c>SINCE 1-Feb-1994</c>, the return value is <c>NOT SINCE 1-Feb-1994</c>.</para>
		/// <note>Many IMAP search conditions already have native inverse versions. For instance, KEYWORD has UNKEYWORD counterpart.
		/// However, there is no harm to use NOT with such conditions (i.e. NOT KEYWORD has exacty the same effect as UNKEYWORD).</note>
		/// </remarks>
		// Token: 0x06000E8E RID: 3726 RVA: 0x00036228 File Offset: 0x00035228
		public static string Not(string s)
		{
			if (s == null || s == string.Empty)
			{
				throw new MailBeeInvalidArgumentException(22);
			}
			return "NOT " + s;
		}

		/// <summary>
		/// Creates IMAP search query of Gmail type.
		/// </summary>
		/// <param name="s">Search condition.</param>
		/// <returns>The string containing Gmail search condition wrapped with X-GM-RAW verb.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// The specified string is a null reference (<b>Nothing</b> in Visual Basic).
		/// </exception>
		/// <remarks>
		/// <para>This method lets you use search conditions in Gmail syntax when you work with Gmail-compatible server.
		/// For instance, <paramref name="s" /> can be <c>has:attachment in:unread</c> or <c>SomeWord</c> or <c>"Any text" in:read</c>. MailBee wraps it with a special IMAP search verb (X-GM-RAW) recognized by Gmail so that you can supply
		/// it to <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" /> method to find items with a familiar and flexible Gmail syntax. For instance, it allows for finding attachments while the standard IMAP syntax doesn't.</para>
		/// <para>Non-ASCII text is encoded in UTF-8 with this method. Thus, if you search non-ASCII, you must pass "utf-8" as <i>charset</i> value when calling
		/// <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" /> method.</para>
		/// <note>The mail server must support Gmail search syntax ("x-gm-ext-1" capability must be listed in <see cref="M:MailBee.ImapMail.Imap.GetExtensions" /> results).
		/// See <a href="https://developers.google.com/google-apps/gmail/imap_extensions" target="_blank">Google IMAP Extensions</a> for details.</note>
		/// </remarks>
		// Token: 0x06000E8F RID: 3727 RVA: 0x0003624D File Offset: 0x0003524D
		public static string GmailSearch(string s)
		{
			if (s == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			return "X-GM-RAW " + ImapUtils.ToLiteral(s);
		}
	}
}
