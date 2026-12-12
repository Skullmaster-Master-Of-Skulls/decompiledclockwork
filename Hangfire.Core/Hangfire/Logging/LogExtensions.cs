using System;
using System.Globalization;

namespace Hangfire.Logging
{
	// Token: 0x02000119 RID: 281
	public static class LogExtensions
	{
		// Token: 0x06000725 RID: 1829 RVA: 0x00017958 File Offset: 0x00015B58
		public static bool IsDebugEnabled(this ILog logger)
		{
			LogExtensions.GuardAgainstNullLogger(logger);
			return logger.Log(LogLevel.Debug, null, null);
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x0001796C File Offset: 0x00015B6C
		public static bool IsErrorEnabled(this ILog logger)
		{
			LogExtensions.GuardAgainstNullLogger(logger);
			return logger.Log(LogLevel.Error, null, null);
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00017980 File Offset: 0x00015B80
		public static bool IsFatalEnabled(this ILog logger)
		{
			LogExtensions.GuardAgainstNullLogger(logger);
			return logger.Log(LogLevel.Fatal, null, null);
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x00017994 File Offset: 0x00015B94
		public static bool IsInfoEnabled(this ILog logger)
		{
			LogExtensions.GuardAgainstNullLogger(logger);
			return logger.Log(LogLevel.Info, null, null);
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x000179A8 File Offset: 0x00015BA8
		public static bool IsTraceEnabled(this ILog logger)
		{
			LogExtensions.GuardAgainstNullLogger(logger);
			return logger.Log(LogLevel.Trace, null, null);
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x000179BC File Offset: 0x00015BBC
		public static bool IsWarnEnabled(this ILog logger)
		{
			LogExtensions.GuardAgainstNullLogger(logger);
			return logger.Log(LogLevel.Warn, null, null);
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x000179D0 File Offset: 0x00015BD0
		public static void Debug(this ILog logger, Func<string> messageFunc)
		{
			LogExtensions.GuardAgainstNullLogger(logger);
			logger.Log(LogLevel.Debug, messageFunc, null);
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x000179E4 File Offset: 0x00015BE4
		public static void Debug(this ILog logger, string message)
		{
			if (logger.IsDebugEnabled())
			{
				logger.Log(LogLevel.Debug, message.AsFunc<string>(), null);
			}
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00017A00 File Offset: 0x00015C00
		public static void DebugFormat(this ILog logger, string message, params object[] args)
		{
			if (logger.IsDebugEnabled())
			{
				logger.LogFormat(LogLevel.Debug, message, args);
			}
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00017A18 File Offset: 0x00015C18
		public static void DebugException(this ILog logger, string message, Exception exception)
		{
			if (logger.IsDebugEnabled())
			{
				logger.Log(LogLevel.Debug, message.AsFunc<string>(), exception);
			}
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00017A34 File Offset: 0x00015C34
		public static void Error(this ILog logger, Func<string> messageFunc)
		{
			logger.Log(LogLevel.Error, messageFunc, null);
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x00017A40 File Offset: 0x00015C40
		public static void Error(this ILog logger, string message)
		{
			if (logger.IsErrorEnabled())
			{
				logger.Log(LogLevel.Error, message.AsFunc<string>(), null);
			}
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x00017A5C File Offset: 0x00015C5C
		public static void ErrorFormat(this ILog logger, string message, params object[] args)
		{
			if (logger.IsErrorEnabled())
			{
				logger.LogFormat(LogLevel.Error, message, args);
			}
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x00017A74 File Offset: 0x00015C74
		public static void ErrorException(this ILog logger, string message, Exception exception)
		{
			if (logger.IsErrorEnabled())
			{
				logger.Log(LogLevel.Error, message.AsFunc<string>(), exception);
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00017A90 File Offset: 0x00015C90
		public static void Fatal(this ILog logger, Func<string> messageFunc)
		{
			logger.Log(LogLevel.Fatal, messageFunc, null);
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00017A9C File Offset: 0x00015C9C
		public static void Fatal(this ILog logger, string message)
		{
			if (logger.IsFatalEnabled())
			{
				logger.Log(LogLevel.Fatal, message.AsFunc<string>(), null);
			}
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00017AB8 File Offset: 0x00015CB8
		public static void FatalFormat(this ILog logger, string message, params object[] args)
		{
			if (logger.IsFatalEnabled())
			{
				logger.LogFormat(LogLevel.Fatal, message, args);
			}
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x00017AD0 File Offset: 0x00015CD0
		public static void FatalException(this ILog logger, string message, Exception exception)
		{
			if (logger.IsFatalEnabled())
			{
				logger.Log(LogLevel.Fatal, message.AsFunc<string>(), exception);
			}
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00017AEC File Offset: 0x00015CEC
		public static void Info(this ILog logger, Func<string> messageFunc)
		{
			LogExtensions.GuardAgainstNullLogger(logger);
			logger.Log(LogLevel.Info, messageFunc, null);
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00017B00 File Offset: 0x00015D00
		public static void Info(this ILog logger, string message)
		{
			if (logger.IsInfoEnabled())
			{
				logger.Log(LogLevel.Info, message.AsFunc<string>(), null);
			}
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00017B1C File Offset: 0x00015D1C
		public static void InfoFormat(this ILog logger, string message, params object[] args)
		{
			if (logger.IsInfoEnabled())
			{
				logger.LogFormat(LogLevel.Info, message, args);
			}
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00017B34 File Offset: 0x00015D34
		public static void InfoException(this ILog logger, string message, Exception exception)
		{
			if (logger.IsInfoEnabled())
			{
				logger.Log(LogLevel.Info, message.AsFunc<string>(), exception);
			}
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x00017B50 File Offset: 0x00015D50
		public static void Trace(this ILog logger, Func<string> messageFunc)
		{
			LogExtensions.GuardAgainstNullLogger(logger);
			logger.Log(LogLevel.Trace, messageFunc, null);
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x00017B64 File Offset: 0x00015D64
		public static void Trace(this ILog logger, string message)
		{
			if (logger.IsTraceEnabled())
			{
				logger.Log(LogLevel.Trace, message.AsFunc<string>(), null);
			}
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00017B80 File Offset: 0x00015D80
		public static void TraceFormat(this ILog logger, string message, params object[] args)
		{
			if (logger.IsTraceEnabled())
			{
				logger.LogFormat(LogLevel.Trace, message, args);
			}
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00017B98 File Offset: 0x00015D98
		public static void TraceException(this ILog logger, string message, Exception exception)
		{
			if (logger.IsTraceEnabled())
			{
				logger.Log(LogLevel.Trace, message.AsFunc<string>(), exception);
			}
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00017BB4 File Offset: 0x00015DB4
		public static void Warn(this ILog logger, Func<string> messageFunc)
		{
			LogExtensions.GuardAgainstNullLogger(logger);
			logger.Log(LogLevel.Warn, messageFunc, null);
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x00017BC8 File Offset: 0x00015DC8
		public static void Warn(this ILog logger, string message)
		{
			if (logger.IsWarnEnabled())
			{
				logger.Log(LogLevel.Warn, message.AsFunc<string>(), null);
			}
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x00017BE4 File Offset: 0x00015DE4
		public static void WarnFormat(this ILog logger, string message, params object[] args)
		{
			if (logger.IsWarnEnabled())
			{
				logger.LogFormat(LogLevel.Warn, message, args);
			}
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x00017BFC File Offset: 0x00015DFC
		public static void WarnException(this ILog logger, string message, Exception exception)
		{
			if (logger.IsWarnEnabled())
			{
				logger.Log(LogLevel.Warn, message.AsFunc<string>(), exception);
			}
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00017C18 File Offset: 0x00015E18
		private static void GuardAgainstNullLogger(ILog logger)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00017C2C File Offset: 0x00015E2C
		private static void LogFormat(this ILog logger, LogLevel logLevel, string message, params object[] args)
		{
			string text = string.Format(CultureInfo.InvariantCulture, message, args);
			logger.Log(logLevel, text.AsFunc<string>(), null);
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00017C5C File Offset: 0x00015E5C
		private static Func<T> AsFunc<T>(this T value) where T : class
		{
			return new Func<T>(value.Return<T>);
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x00017C70 File Offset: 0x00015E70
		private static T Return<T>(this T value)
		{
			return value;
		}
	}
}
