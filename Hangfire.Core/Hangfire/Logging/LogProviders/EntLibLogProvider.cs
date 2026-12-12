using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq.Expressions;

namespace Hangfire.Logging.LogProviders
{
	// Token: 0x02000121 RID: 289
	public class EntLibLogProvider : ILogProvider
	{
		// Token: 0x06000764 RID: 1892 RVA: 0x00018134 File Offset: 0x00016334
		static EntLibLogProvider()
		{
			if (EntLibLogProvider.LogEntryType == null || EntLibLogProvider.LoggerType == null)
			{
				return;
			}
			EntLibLogProvider.WriteLogEntry = EntLibLogProvider.GetWriteLogEntry();
			EntLibLogProvider.ShouldLogEntry = EntLibLogProvider.GetShouldLogEntry();
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x000181B4 File Offset: 0x000163B4
		public EntLibLogProvider()
		{
			if (!EntLibLogProvider.IsLoggerAvailable())
			{
				throw new InvalidOperationException("Microsoft.Practices.EnterpriseLibrary.Logging.Logger not found");
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x000181D4 File Offset: 0x000163D4
		// (set) Token: 0x06000767 RID: 1895 RVA: 0x000181DC File Offset: 0x000163DC
		public static bool ProviderIsAvailableOverride
		{
			get
			{
				return EntLibLogProvider._providerIsAvailableOverride;
			}
			set
			{
				EntLibLogProvider._providerIsAvailableOverride = value;
			}
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x000181E4 File Offset: 0x000163E4
		public ILog GetLogger(string name)
		{
			return new EntLibLogProvider.EntLibLogger(name, EntLibLogProvider.WriteLogEntry, EntLibLogProvider.ShouldLogEntry);
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x000181F8 File Offset: 0x000163F8
		public static bool IsLoggerAvailable()
		{
			return EntLibLogProvider.ProviderIsAvailableOverride && EntLibLogProvider.LogEntryType != null;
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00018214 File Offset: 0x00016414
		private static Action<string, string, TraceEventType> GetWriteLogEntry()
		{
			ParameterExpression parameterExpression = Expression.Parameter(typeof(string), "logName");
			ParameterExpression parameterExpression2 = Expression.Parameter(typeof(string), "message");
			ParameterExpression parameterExpression3 = Expression.Parameter(typeof(TraceEventType), "severity");
			MemberInitExpression writeLogExpression = EntLibLogProvider.GetWriteLogExpression(parameterExpression2, parameterExpression3, parameterExpression);
			return Expression.Lambda<Action<string, string, TraceEventType>>(Expression.Call(EntLibLogProvider.LoggerType.GetMethod("Write", new Type[] { EntLibLogProvider.LogEntryType }), writeLogExpression), new ParameterExpression[] { parameterExpression, parameterExpression2, parameterExpression3 }).Compile();
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x000182AC File Offset: 0x000164AC
		private static Func<string, TraceEventType, bool> GetShouldLogEntry()
		{
			ParameterExpression parameterExpression = Expression.Parameter(typeof(string), "logName");
			ParameterExpression parameterExpression2 = Expression.Parameter(typeof(TraceEventType), "severity");
			MemberInitExpression writeLogExpression = EntLibLogProvider.GetWriteLogExpression(Expression.Constant("***dummy***"), parameterExpression2, parameterExpression);
			return Expression.Lambda<Func<string, TraceEventType, bool>>(Expression.Call(EntLibLogProvider.LoggerType.GetMethod("ShouldLog", new Type[] { EntLibLogProvider.LogEntryType }), writeLogExpression), new ParameterExpression[] { parameterExpression, parameterExpression2 }).Compile();
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00018334 File Offset: 0x00016534
		private static MemberInitExpression GetWriteLogExpression(Expression message, ParameterExpression severityParameter, ParameterExpression logNameParameter)
		{
			Type logEntryType = EntLibLogProvider.LogEntryType;
			return Expression.MemberInit(Expression.New(logEntryType), new MemberBinding[]
			{
				Expression.Bind(logEntryType.GetProperty("Message"), message),
				Expression.Bind(logEntryType.GetProperty("Severity"), severityParameter),
				Expression.Bind(logEntryType.GetProperty("TimeStamp"), Expression.Property(null, typeof(DateTime).GetProperty("UtcNow"))),
				Expression.Bind(logEntryType.GetProperty("Categories"), Expression.ListInit(Expression.New(typeof(List<string>)), typeof(List<string>).GetMethod("Add", new Type[] { typeof(string) }), new Expression[] { logNameParameter }))
			});
		}

		// Token: 0x04000245 RID: 581
		private const string TypeTemplate = "Microsoft.Practices.EnterpriseLibrary.Logging.{0}, Microsoft.Practices.EnterpriseLibrary.Logging";

		// Token: 0x04000246 RID: 582
		private static bool _providerIsAvailableOverride = true;

		// Token: 0x04000247 RID: 583
		private static readonly Type LogEntryType = Type.GetType(string.Format("Microsoft.Practices.EnterpriseLibrary.Logging.{0}, Microsoft.Practices.EnterpriseLibrary.Logging", "LogEntry"));

		// Token: 0x04000248 RID: 584
		private static readonly Type LoggerType = Type.GetType(string.Format("Microsoft.Practices.EnterpriseLibrary.Logging.{0}, Microsoft.Practices.EnterpriseLibrary.Logging", "Logger"));

		// Token: 0x04000249 RID: 585
		private static readonly Action<string, string, TraceEventType> WriteLogEntry;

		// Token: 0x0400024A RID: 586
		private static Func<string, TraceEventType, bool> ShouldLogEntry;

		// Token: 0x020001E3 RID: 483
		internal class EntLibLogger : ILog
		{
			// Token: 0x06000C77 RID: 3191 RVA: 0x00027B74 File Offset: 0x00025D74
			internal EntLibLogger(string loggerName, Action<string, string, TraceEventType> writeLog, Func<string, TraceEventType, bool> shouldLog)
			{
				this._loggerName = loggerName;
				this._writeLog = writeLog;
				this._shouldLog = shouldLog;
			}

			// Token: 0x06000C78 RID: 3192 RVA: 0x00027B94 File Offset: 0x00025D94
			public bool Log(LogLevel logLevel, Func<string> messageFunc, Exception exception)
			{
				TraceEventType traceEventType = EntLibLogProvider.EntLibLogger.MapSeverity(logLevel);
				if (messageFunc == null)
				{
					return this._shouldLog(this._loggerName, traceEventType);
				}
				if (exception != null)
				{
					return this.LogException(logLevel, messageFunc, exception);
				}
				this._writeLog(this._loggerName, messageFunc(), traceEventType);
				return true;
			}

			// Token: 0x06000C79 RID: 3193 RVA: 0x00027BF0 File Offset: 0x00025DF0
			public bool LogException(LogLevel logLevel, Func<string> messageFunc, Exception exception)
			{
				TraceEventType traceEventType = EntLibLogProvider.EntLibLogger.MapSeverity(logLevel);
				string text = messageFunc() + Environment.NewLine + exception;
				this._writeLog(this._loggerName, text, traceEventType);
				return true;
			}

			// Token: 0x06000C7A RID: 3194 RVA: 0x00027C30 File Offset: 0x00025E30
			private static TraceEventType MapSeverity(LogLevel logLevel)
			{
				switch (logLevel)
				{
				case LogLevel.Info:
					return TraceEventType.Information;
				case LogLevel.Warn:
					return TraceEventType.Warning;
				case LogLevel.Error:
					return TraceEventType.Error;
				case LogLevel.Fatal:
					return TraceEventType.Critical;
				default:
					return TraceEventType.Verbose;
				}
			}

			// Token: 0x04000419 RID: 1049
			private readonly string _loggerName;

			// Token: 0x0400041A RID: 1050
			private readonly Action<string, string, TraceEventType> _writeLog;

			// Token: 0x0400041B RID: 1051
			private readonly Func<string, TraceEventType, bool> _shouldLog;
		}
	}
}
