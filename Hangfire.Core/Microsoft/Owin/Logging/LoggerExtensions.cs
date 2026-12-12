using System;
using System.Diagnostics;
using System.Globalization;

namespace Microsoft.Owin.Logging
{
	// Token: 0x0200017D RID: 381
	internal static class LoggerExtensions
	{
		// Token: 0x06000AFC RID: 2812 RVA: 0x00022564 File Offset: 0x00020764
		public static bool IsEnabled(this ILogger logger, TraceEventType eventType)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
			return logger.WriteCore(eventType, 0, null, null, null);
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x00022584 File Offset: 0x00020784
		public static void WriteVerbose(this ILogger logger, string data)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
			logger.WriteCore(TraceEventType.Verbose, 0, data, null, LoggerExtensions.TheMessage);
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x000225A8 File Offset: 0x000207A8
		public static void WriteInformation(this ILogger logger, string message)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
			logger.WriteCore(TraceEventType.Information, 0, message, null, LoggerExtensions.TheMessage);
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x000225CC File Offset: 0x000207CC
		public static void WriteWarning(this ILogger logger, string message, params string[] args)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
			logger.WriteCore(TraceEventType.Warning, 0, string.Format(CultureInfo.InvariantCulture, message, args), null, LoggerExtensions.TheMessage);
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x000225FC File Offset: 0x000207FC
		public static void WriteWarning(this ILogger logger, string message, Exception error)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
			logger.WriteCore(TraceEventType.Warning, 0, message, error, LoggerExtensions.TheMessageAndError);
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x00022620 File Offset: 0x00020820
		public static void WriteError(this ILogger logger, string message)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
			logger.WriteCore(TraceEventType.Error, 0, message, null, LoggerExtensions.TheMessage);
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x00022644 File Offset: 0x00020844
		public static void WriteError(this ILogger logger, string message, Exception error)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
			logger.WriteCore(TraceEventType.Error, 0, message, error, LoggerExtensions.TheMessageAndError);
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x00022668 File Offset: 0x00020868
		public static void WriteCritical(this ILogger logger, string message)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
			logger.WriteCore(TraceEventType.Critical, 0, message, null, LoggerExtensions.TheMessage);
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0002268C File Offset: 0x0002088C
		public static void WriteCritical(this ILogger logger, string message, Exception error)
		{
			if (logger == null)
			{
				throw new ArgumentNullException("logger");
			}
			logger.WriteCore(TraceEventType.Critical, 0, message, error, LoggerExtensions.TheMessageAndError);
		}

		// Token: 0x0400033E RID: 830
		private static readonly Func<object, Exception, string> TheMessage = (object message, Exception error) => (string)message;

		// Token: 0x0400033F RID: 831
		private static readonly Func<object, Exception, string> TheMessageAndError = (object message, Exception error) => string.Format(CultureInfo.CurrentCulture, "{0}\r\n{1}", new object[] { message, error });
	}
}
