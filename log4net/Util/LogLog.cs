using System;
using System.Collections;
using System.Diagnostics;

namespace log4net.Util
{
	/// <summary>
	/// Outputs log statements from within the log4net assembly.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Log4net components cannot make log4net logging calls. However, it is
	/// sometimes useful for the user to learn about what log4net is
	/// doing.
	/// </para>
	/// <para>
	/// All log4net internal debug calls go to the standard output stream
	/// whereas internal error messages are sent to the standard error output 
	/// stream.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x02000104 RID: 260
	public sealed class LogLog
	{
		/// <summary>
		/// The event raised when an internal message has been received.
		/// </summary>
		// Token: 0x14000011 RID: 17
		// (add) Token: 0x0600076E RID: 1902 RVA: 0x000176BC File Offset: 0x000158BC
		// (remove) Token: 0x0600076F RID: 1903 RVA: 0x000176F0 File Offset: 0x000158F0
		public static event LogReceivedEventHandler LogReceived;

		/// <summary>
		/// The Type that generated the internal message.
		/// </summary>
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x00017723 File Offset: 0x00015923
		public Type Source
		{
			get
			{
				return this.source;
			}
		}

		/// <summary>
		/// The DateTime stamp of when the internal message was received.
		/// </summary>
		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x0001772C File Offset: 0x0001592C
		public DateTime TimeStamp
		{
			get
			{
				return this.timeStampUtc.ToLocalTime();
			}
		}

		/// <summary>
		/// The UTC DateTime stamp of when the internal message was received.
		/// </summary>
		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x00017747 File Offset: 0x00015947
		public DateTime TimeStampUtc
		{
			get
			{
				return this.timeStampUtc;
			}
		}

		/// <summary>
		/// A string indicating the severity of the internal message.
		/// </summary>
		/// <remarks>
		/// "log4net: ", 
		/// "log4net:ERROR ", 
		/// "log4net:WARN "
		/// </remarks>
		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000773 RID: 1907 RVA: 0x0001774F File Offset: 0x0001594F
		public string Prefix
		{
			get
			{
				return this.prefix;
			}
		}

		/// <summary>
		/// The internal log message.
		/// </summary>
		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x00017757 File Offset: 0x00015957
		public string Message
		{
			get
			{
				return this.message;
			}
		}

		/// <summary>
		/// The Exception related to the message.
		/// </summary>
		/// <remarks>
		/// Optional. Will be null if no Exception was passed.
		/// </remarks>
		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x0001775F File Offset: 0x0001595F
		public Exception Exception
		{
			get
			{
				return this.exception;
			}
		}

		/// <summary>
		/// Formats Prefix, Source, and Message in the same format as the value
		/// sent to Console.Out and Trace.Write.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000776 RID: 1910 RVA: 0x00017767 File Offset: 0x00015967
		public override string ToString()
		{
			return this.Prefix + this.Source.Name + ": " + this.Message;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.Util.LogLog" /> class. 
		/// </summary>
		/// <param name="source"></param>
		/// <param name="prefix"></param>
		/// <param name="message"></param>
		/// <param name="exception"></param>
		// Token: 0x06000777 RID: 1911 RVA: 0x0001778A File Offset: 0x0001598A
		public LogLog(Type source, string prefix, string message, Exception exception)
		{
			this.timeStampUtc = DateTime.UtcNow;
			this.source = source;
			this.prefix = prefix;
			this.message = message;
			this.exception = exception;
		}

		/// <summary>
		/// Static constructor that initializes logging by reading 
		/// settings from the application configuration file.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The <c>log4net.Internal.Debug</c> application setting
		/// controls internal debugging. This setting should be set
		/// to <c>true</c> to enable debugging.
		/// </para>
		/// <para>
		/// The <c>log4net.Internal.Quiet</c> application setting
		/// suppresses all internal logging including error messages. 
		/// This setting should be set to <c>true</c> to enable message
		/// suppression.
		/// </para>
		/// </remarks>
		// Token: 0x06000778 RID: 1912 RVA: 0x000177BC File Offset: 0x000159BC
		static LogLog()
		{
			try
			{
				LogLog.InternalDebugging = OptionConverter.ToBoolean(SystemInfo.GetAppSetting("log4net.Internal.Debug"), false);
				LogLog.QuietMode = OptionConverter.ToBoolean(SystemInfo.GetAppSetting("log4net.Internal.Quiet"), false);
				LogLog.EmitInternalMessages = OptionConverter.ToBoolean(SystemInfo.GetAppSetting("log4net.Internal.Emit"), true);
			}
			catch (Exception ex)
			{
				LogLog.Error(typeof(LogLog), "Exception while reading ConfigurationSettings. Check your .config file is well formed XML.", ex);
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether log4net internal logging
		/// is enabled or disabled.
		/// </summary>
		/// <value>
		/// <c>true</c> if log4net internal logging is enabled, otherwise 
		/// <c>false</c>.
		/// </value>
		/// <remarks>
		/// <para>
		/// When set to <c>true</c>, internal debug level logging will be 
		/// displayed.
		/// </para>
		/// <para>
		/// This value can be set by setting the application setting 
		/// <c>log4net.Internal.Debug</c> in the application configuration
		/// file.
		/// </para>
		/// <para>
		/// The default value is <c>false</c>, i.e. debugging is
		/// disabled.
		/// </para>
		/// </remarks>
		/// <example>
		/// <para>
		/// The following example enables internal debugging using the 
		/// application configuration file :
		/// </para>
		/// <code lang="XML" escaped="true">
		/// <configuration>
		/// 	<appSettings>
		/// 		<add key="log4net.Internal.Debug" value="true" />
		/// 	</appSettings>
		/// </configuration>
		/// </code>
		/// </example>
		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x00017844 File Offset: 0x00015A44
		// (set) Token: 0x0600077A RID: 1914 RVA: 0x0001784B File Offset: 0x00015A4B
		public static bool InternalDebugging
		{
			get
			{
				return LogLog.s_debugEnabled;
			}
			set
			{
				LogLog.s_debugEnabled = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether log4net should generate no output
		/// from internal logging, not even for errors. 
		/// </summary>
		/// <value>
		/// <c>true</c> if log4net should generate no output at all from internal 
		/// logging, otherwise <c>false</c>.
		/// </value>
		/// <remarks>
		/// <para>
		/// When set to <c>true</c> will cause internal logging at all levels to be 
		/// suppressed. This means that no warning or error reports will be logged. 
		/// This option overrides the <see cref="P:log4net.Util.LogLog.InternalDebugging" /> setting and 
		/// disables all debug also.
		/// </para>
		/// <para>This value can be set by setting the application setting
		/// <c>log4net.Internal.Quiet</c> in the application configuration file.
		/// </para>
		/// <para>
		/// The default value is <c>false</c>, i.e. internal logging is not
		/// disabled.
		/// </para>
		/// </remarks>
		/// <example>
		/// The following example disables internal logging using the 
		/// application configuration file :
		/// <code lang="XML" escaped="true">
		/// <configuration>
		/// 	<appSettings>
		/// 		<add key="log4net.Internal.Quiet" value="true" />
		/// 	</appSettings>
		/// </configuration>
		/// </code>
		/// </example>
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600077B RID: 1915 RVA: 0x00017853 File Offset: 0x00015A53
		// (set) Token: 0x0600077C RID: 1916 RVA: 0x0001785A File Offset: 0x00015A5A
		public static bool QuietMode
		{
			get
			{
				return LogLog.s_quietMode;
			}
			set
			{
				LogLog.s_quietMode = value;
			}
		}

		/// <summary>
		///
		/// </summary>
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x00017862 File Offset: 0x00015A62
		// (set) Token: 0x0600077E RID: 1918 RVA: 0x00017869 File Offset: 0x00015A69
		public static bool EmitInternalMessages
		{
			get
			{
				return LogLog.s_emitInternalMessages;
			}
			set
			{
				LogLog.s_emitInternalMessages = value;
			}
		}

		/// <summary>
		/// Raises the LogReceived event when an internal messages is received.
		/// </summary>
		/// <param name="source"></param>
		/// <param name="prefix"></param>
		/// <param name="message"></param>
		/// <param name="exception"></param>
		// Token: 0x0600077F RID: 1919 RVA: 0x00017871 File Offset: 0x00015A71
		public static void OnLogReceived(Type source, string prefix, string message, Exception exception)
		{
			if (LogLog.LogReceived != null)
			{
				LogLog.LogReceived(null, new LogReceivedEventArgs(new LogLog(source, prefix, message, exception)));
			}
		}

		/// <summary>
		/// Test if LogLog.Debug is enabled for output.
		/// </summary>
		/// <value>
		/// <c>true</c> if Debug is enabled
		/// </value>
		/// <remarks>
		/// <para>
		/// Test if LogLog.Debug is enabled for output.
		/// </para>
		/// </remarks>
		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x00017893 File Offset: 0x00015A93
		public static bool IsDebugEnabled
		{
			get
			{
				return LogLog.s_debugEnabled && !LogLog.s_quietMode;
			}
		}

		/// <summary>
		/// Writes log4net internal debug messages to the 
		/// standard output stream.
		/// </summary>
		/// <param name="source"></param>
		/// <param name="message">The message to log.</param>
		/// <remarks>
		/// <para>
		/// All internal debug messages are prepended with 
		/// the string "log4net: ".
		/// </para>
		/// </remarks>
		// Token: 0x06000781 RID: 1921 RVA: 0x000178A6 File Offset: 0x00015AA6
		public static void Debug(Type source, string message)
		{
			if (LogLog.IsDebugEnabled)
			{
				if (LogLog.EmitInternalMessages)
				{
					LogLog.EmitOutLine("log4net: " + message);
				}
				LogLog.OnLogReceived(source, "log4net: ", message, null);
			}
		}

		/// <summary>
		/// Writes log4net internal debug messages to the 
		/// standard output stream.
		/// </summary>
		/// <param name="source">The Type that generated this message.</param>
		/// <param name="message">The message to log.</param>
		/// <param name="exception">An exception to log.</param>
		/// <remarks>
		/// <para>
		/// All internal debug messages are prepended with 
		/// the string "log4net: ".
		/// </para>
		/// </remarks>
		// Token: 0x06000782 RID: 1922 RVA: 0x000178D3 File Offset: 0x00015AD3
		public static void Debug(Type source, string message, Exception exception)
		{
			if (LogLog.IsDebugEnabled)
			{
				if (LogLog.EmitInternalMessages)
				{
					LogLog.EmitOutLine("log4net: " + message);
					if (exception != null)
					{
						LogLog.EmitOutLine(exception.ToString());
					}
				}
				LogLog.OnLogReceived(source, "log4net: ", message, exception);
			}
		}

		/// <summary>
		/// Test if LogLog.Warn is enabled for output.
		/// </summary>
		/// <value>
		/// <c>true</c> if Warn is enabled
		/// </value>
		/// <remarks>
		/// <para>
		/// Test if LogLog.Warn is enabled for output.
		/// </para>
		/// </remarks>
		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x0001790E File Offset: 0x00015B0E
		public static bool IsWarnEnabled
		{
			get
			{
				return !LogLog.s_quietMode;
			}
		}

		/// <summary>
		/// Writes log4net internal warning messages to the 
		/// standard error stream.
		/// </summary>
		/// <param name="source">The Type that generated this message.</param>
		/// <param name="message">The message to log.</param>
		/// <remarks>
		/// <para>
		/// All internal warning messages are prepended with 
		/// the string "log4net:WARN ".
		/// </para>
		/// </remarks>
		// Token: 0x06000784 RID: 1924 RVA: 0x00017918 File Offset: 0x00015B18
		public static void Warn(Type source, string message)
		{
			if (LogLog.IsWarnEnabled)
			{
				if (LogLog.EmitInternalMessages)
				{
					LogLog.EmitErrorLine("log4net:WARN " + message);
				}
				LogLog.OnLogReceived(source, "log4net:WARN ", message, null);
			}
		}

		/// <summary>
		/// Writes log4net internal warning messages to the 
		/// standard error stream.
		/// </summary>
		/// <param name="source">The Type that generated this message.</param>
		/// <param name="message">The message to log.</param>
		/// <param name="exception">An exception to log.</param>
		/// <remarks>
		/// <para>
		/// All internal warning messages are prepended with 
		/// the string "log4net:WARN ".
		/// </para>
		/// </remarks>
		// Token: 0x06000785 RID: 1925 RVA: 0x00017945 File Offset: 0x00015B45
		public static void Warn(Type source, string message, Exception exception)
		{
			if (LogLog.IsWarnEnabled)
			{
				if (LogLog.EmitInternalMessages)
				{
					LogLog.EmitErrorLine("log4net:WARN " + message);
					if (exception != null)
					{
						LogLog.EmitErrorLine(exception.ToString());
					}
				}
				LogLog.OnLogReceived(source, "log4net:WARN ", message, exception);
			}
		}

		/// <summary>
		/// Test if LogLog.Error is enabled for output.
		/// </summary>
		/// <value>
		/// <c>true</c> if Error is enabled
		/// </value>
		/// <remarks>
		/// <para>
		/// Test if LogLog.Error is enabled for output.
		/// </para>
		/// </remarks>
		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x00017980 File Offset: 0x00015B80
		public static bool IsErrorEnabled
		{
			get
			{
				return !LogLog.s_quietMode;
			}
		}

		/// <summary>
		/// Writes log4net internal error messages to the 
		/// standard error stream.
		/// </summary>
		/// <param name="source">The Type that generated this message.</param>
		/// <param name="message">The message to log.</param>
		/// <remarks>
		/// <para>
		/// All internal error messages are prepended with 
		/// the string "log4net:ERROR ".
		/// </para>
		/// </remarks>
		// Token: 0x06000787 RID: 1927 RVA: 0x0001798A File Offset: 0x00015B8A
		public static void Error(Type source, string message)
		{
			if (LogLog.IsErrorEnabled)
			{
				if (LogLog.EmitInternalMessages)
				{
					LogLog.EmitErrorLine("log4net:ERROR " + message);
				}
				LogLog.OnLogReceived(source, "log4net:ERROR ", message, null);
			}
		}

		/// <summary>
		/// Writes log4net internal error messages to the 
		/// standard error stream.
		/// </summary>
		/// <param name="source">The Type that generated this message.</param>
		/// <param name="message">The message to log.</param>
		/// <param name="exception">An exception to log.</param>
		/// <remarks>
		/// <para>
		/// All internal debug messages are prepended with 
		/// the string "log4net:ERROR ".
		/// </para>
		/// </remarks>
		// Token: 0x06000788 RID: 1928 RVA: 0x000179B7 File Offset: 0x00015BB7
		public static void Error(Type source, string message, Exception exception)
		{
			if (LogLog.IsErrorEnabled)
			{
				if (LogLog.EmitInternalMessages)
				{
					LogLog.EmitErrorLine("log4net:ERROR " + message);
					if (exception != null)
					{
						LogLog.EmitErrorLine(exception.ToString());
					}
				}
				LogLog.OnLogReceived(source, "log4net:ERROR ", message, exception);
			}
		}

		/// <summary>
		/// Writes output to the standard output stream.  
		/// </summary>
		/// <param name="message">The message to log.</param>
		/// <remarks>
		/// <para>
		/// Writes to both Console.Out and System.Diagnostics.Trace.
		/// Note that the System.Diagnostics.Trace is not supported
		/// on the Compact Framework.
		/// </para>
		/// <para>
		/// If the AppDomain is not configured with a config file then
		/// the call to System.Diagnostics.Trace may fail. This is only
		/// an issue if you are programmatically creating your own AppDomains.
		/// </para>
		/// </remarks>
		// Token: 0x06000789 RID: 1929 RVA: 0x000179F4 File Offset: 0x00015BF4
		private static void EmitOutLine(string message)
		{
			try
			{
				Console.Out.WriteLine(message);
				Trace.WriteLine(message);
			}
			catch
			{
			}
		}

		/// <summary>
		/// Writes output to the standard error stream.  
		/// </summary>
		/// <param name="message">The message to log.</param>
		/// <remarks>
		/// <para>
		/// Writes to both Console.Error and System.Diagnostics.Trace.
		/// Note that the System.Diagnostics.Trace is not supported
		/// on the Compact Framework.
		/// </para>
		/// <para>
		/// If the AppDomain is not configured with a config file then
		/// the call to System.Diagnostics.Trace may fail. This is only
		/// an issue if you are programmatically creating your own AppDomains.
		/// </para>
		/// </remarks>
		// Token: 0x0600078A RID: 1930 RVA: 0x00017A28 File Offset: 0x00015C28
		private static void EmitErrorLine(string message)
		{
			try
			{
				Console.Error.WriteLine(message);
				Trace.WriteLine(message);
			}
			catch
			{
			}
		}

		// Token: 0x040002C2 RID: 706
		private const string PREFIX = "log4net: ";

		// Token: 0x040002C3 RID: 707
		private const string ERR_PREFIX = "log4net:ERROR ";

		// Token: 0x040002C4 RID: 708
		private const string WARN_PREFIX = "log4net:WARN ";

		// Token: 0x040002C6 RID: 710
		private readonly Type source;

		// Token: 0x040002C7 RID: 711
		private readonly DateTime timeStampUtc;

		// Token: 0x040002C8 RID: 712
		private readonly string prefix;

		// Token: 0x040002C9 RID: 713
		private readonly string message;

		// Token: 0x040002CA RID: 714
		private readonly Exception exception;

		/// <summary>
		///  Default debug level
		/// </summary>
		// Token: 0x040002CB RID: 715
		private static bool s_debugEnabled = false;

		/// <summary>
		/// In quietMode not even errors generate any output.
		/// </summary>
		// Token: 0x040002CC RID: 716
		private static bool s_quietMode = false;

		// Token: 0x040002CD RID: 717
		private static bool s_emitInternalMessages = true;

		/// <summary>
		/// Subscribes to the LogLog.LogReceived event and stores messages
		/// to the supplied IList instance.
		/// </summary>
		// Token: 0x02000105 RID: 261
		public class LogReceivedAdapter : IDisposable
		{
			/// <summary>
			///
			/// </summary>
			/// <param name="items"></param>
			// Token: 0x0600078B RID: 1931 RVA: 0x00017A5C File Offset: 0x00015C5C
			public LogReceivedAdapter(IList items)
			{
				this.items = items;
				this.handler = new LogReceivedEventHandler(this.LogLog_LogReceived);
				LogLog.LogReceived += this.handler;
			}

			// Token: 0x0600078C RID: 1932 RVA: 0x00017A88 File Offset: 0x00015C88
			private void LogLog_LogReceived(object source, LogReceivedEventArgs e)
			{
				this.items.Add(e.LogLog);
			}

			/// <summary>
			///
			/// </summary>
			// Token: 0x17000190 RID: 400
			// (get) Token: 0x0600078D RID: 1933 RVA: 0x00017A9C File Offset: 0x00015C9C
			public IList Items
			{
				get
				{
					return this.items;
				}
			}

			/// <summary>
			///
			/// </summary>
			// Token: 0x0600078E RID: 1934 RVA: 0x00017AA4 File Offset: 0x00015CA4
			public void Dispose()
			{
				LogLog.LogReceived -= this.handler;
			}

			// Token: 0x040002CE RID: 718
			private readonly IList items;

			// Token: 0x040002CF RID: 719
			private readonly LogReceivedEventHandler handler;
		}
	}
}
