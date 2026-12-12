using System;
using System.Diagnostics;
using System.Globalization;

namespace Microsoft.Owin.Logging
{
	/// <summary>
	/// ILogger extension methods for common scenarios.
	/// </summary>
	// Token: 0x02000053 RID: 83
	public static class LoggerExtensions
	{
		/// <summary>
		/// Checks if the given TraceEventType is enabled.
		/// </summary>
		/// <param name="logger"></param>
		/// <param name="eventType"></param>
		/// <returns></returns>
		// Token: 0x060002BB RID: 699 RVA: 0x00008951 File Offset: 0x00006B51
		public static bool IsEnabled(this ILogger logger, TraceEventType eventType)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
			return logger.WriteCore(eventType, 0, null, null, null);
		}

		/// <summary>
		/// Writes a verbose log message.
		/// </summary>
		/// <param name="logger"></param>
		/// <param name="data"></param>
		// Token: 0x060002BC RID: 700 RVA: 0x0000896C File Offset: 0x00006B6C
		public static void WriteVerbose(this ILogger logger, string data)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
			logger.WriteCore(TraceEventType.Verbose, 0, data, null, LoggerExtensions.TheMessage);
		}

		/// <summary>
		/// Writes an informational log message.
		/// </summary>
		/// <param name="logger"></param>
		/// <param name="message"></param>
		// Token: 0x060002BD RID: 701 RVA: 0x0000898D File Offset: 0x00006B8D
		public static void WriteInformation(this ILogger logger, string message)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
			logger.WriteCore(TraceEventType.Information, 0, message, null, LoggerExtensions.TheMessage);
		}

		/// <summary>
		/// Writes a warning log message.
		/// </summary>
		/// <param name="logger"></param>
		/// <param name="message"></param>
		/// <param name="args"></param>
		// Token: 0x060002BE RID: 702 RVA: 0x000089AD File Offset: 0x00006BAD
		public static void WriteWarning(this ILogger logger, string message, params string[] args)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
			logger.WriteCore(TraceEventType.Warning, 0, string.Format(CultureInfo.InvariantCulture, message, args), null, LoggerExtensions.TheMessage);
		}

		/// <summary>
		/// Writes a warning log message.
		/// </summary>
		/// <param name="logger"></param>
		/// <param name="message"></param>
		/// <param name="error"></param>
		// Token: 0x060002BF RID: 703 RVA: 0x000089D8 File Offset: 0x00006BD8
		public static void WriteWarning(this ILogger logger, string message, Exception error)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
			logger.WriteCore(TraceEventType.Warning, 0, message, error, LoggerExtensions.TheMessageAndError);
		}

		/// <summary>
		/// Writes an error log message.
		/// </summary>
		/// <param name="logger"></param>
		/// <param name="message"></param>
		// Token: 0x060002C0 RID: 704 RVA: 0x000089F8 File Offset: 0x00006BF8
		public static void WriteError(this ILogger logger, string message)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
			logger.WriteCore(TraceEventType.Error, 0, message, null, LoggerExtensions.TheMessage);
		}

		/// <summary>
		/// Writes an error log message.
		/// </summary>
		/// <param name="logger"></param>
		/// <param name="message"></param>
		/// <param name="error"></param>
		// Token: 0x060002C1 RID: 705 RVA: 0x00008A18 File Offset: 0x00006C18
		public static void WriteError(this ILogger logger, string message, Exception error)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
			logger.WriteCore(TraceEventType.Error, 0, message, error, LoggerExtensions.TheMessageAndError);
		}

		/// <summary>
		/// Writes a critical log message.
		/// </summary>
		/// <param name="logger"></param>
		/// <param name="message"></param>
		// Token: 0x060002C2 RID: 706 RVA: 0x00008A38 File Offset: 0x00006C38
		public static void WriteCritical(this ILogger logger, string message)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
			logger.WriteCore(TraceEventType.Critical, 0, message, null, LoggerExtensions.TheMessage);
		}

		/// <summary>
		/// Writes a critical log message.
		/// </summary>
		/// <param name="logger"></param>
		/// <param name="message"></param>
		/// <param name="error"></param>
		// Token: 0x060002C3 RID: 707 RVA: 0x00008A58 File Offset: 0x00006C58
		public static void WriteCritical(this ILogger logger, string message, Exception error)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
			logger.WriteCore(TraceEventType.Critical, 0, message, error, LoggerExtensions.TheMessageAndError);
		}

		// Token: 0x040000D5 RID: 213
		private static readonly Func<object, Exception, string> TheMessage = (object message, Exception error) => (string)message;

		// Token: 0x040000D6 RID: 214
		private static readonly Func<object, Exception, string> TheMessageAndError = (object message, Exception error) => string.Format(CultureInfo.CurrentCulture, "{0}\r\n{1}", new object[] { message, error });
	}
}
