using System;
using System.Diagnostics;

namespace Hangfire.Logging.LogProviders
{
	// Token: 0x02000123 RID: 291
	public class LoupeLogProvider : ILogProvider
	{
		// Token: 0x06000775 RID: 1909 RVA: 0x0001856C File Offset: 0x0001676C
		public LoupeLogProvider()
		{
			if (!LoupeLogProvider.IsLoggerAvailable())
			{
				throw new InvalidOperationException("Gibraltar.Agent.Log (Loupe) not found");
			}
			this._logWriteDelegate = LoupeLogProvider.GetLogWriteDelegate();
		}

		/// <summary>
		/// Gets or sets a value indicating whether [provider is available override]. Used in tests.
		/// </summary>
		/// <value>
		/// <c>true</c> if [provider is available override]; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x00018594 File Offset: 0x00016794
		// (set) Token: 0x06000777 RID: 1911 RVA: 0x0001859C File Offset: 0x0001679C
		public static bool ProviderIsAvailableOverride
		{
			get
			{
				return LoupeLogProvider._providerIsAvailableOverride;
			}
			set
			{
				LoupeLogProvider._providerIsAvailableOverride = value;
			}
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x000185A4 File Offset: 0x000167A4
		public ILog GetLogger(string name)
		{
			return new LoupeLogProvider.LoupeLogger(name, this._logWriteDelegate);
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x000185B4 File Offset: 0x000167B4
		public static bool IsLoggerAvailable()
		{
			return LoupeLogProvider.ProviderIsAvailableOverride && LoupeLogProvider.GetLogManagerType() != null;
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x000185D0 File Offset: 0x000167D0
		private static Type GetLogManagerType()
		{
			return Type.GetType("Gibraltar.Agent.Log, Gibraltar.Agent");
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x000185DC File Offset: 0x000167DC
		private static LoupeLogProvider.WriteDelegate GetLogWriteDelegate()
		{
			Type logManagerType = LoupeLogProvider.GetLogManagerType();
			Type type = Type.GetType("Gibraltar.Agent.LogMessageSeverity, Gibraltar.Agent");
			Type type2 = Type.GetType("Gibraltar.Agent.LogWriteMode, Gibraltar.Agent");
			return (LoupeLogProvider.WriteDelegate)logManagerType.GetMethod("Write", new Type[]
			{
				type,
				typeof(string),
				typeof(int),
				typeof(Exception),
				typeof(bool),
				type2,
				typeof(string),
				typeof(string),
				typeof(string),
				typeof(string),
				typeof(object[])
			}).CreateDelegate(typeof(LoupeLogProvider.WriteDelegate));
		}

		// Token: 0x0400024D RID: 589
		private static bool _providerIsAvailableOverride = true;

		// Token: 0x0400024E RID: 590
		private readonly LoupeLogProvider.WriteDelegate _logWriteDelegate;

		// Token: 0x020001E6 RID: 486
		internal class LoupeLogger : ILog
		{
			// Token: 0x06000C81 RID: 3201 RVA: 0x000281D8 File Offset: 0x000263D8
			internal LoupeLogger(string category, LoupeLogProvider.WriteDelegate logWriteDelegate)
			{
				this._category = category;
				this._logWriteDelegate = logWriteDelegate;
				this._skipLevel = 1;
			}

			// Token: 0x06000C82 RID: 3202 RVA: 0x000281F8 File Offset: 0x000263F8
			public bool Log(LogLevel logLevel, Func<string> messageFunc, Exception exception)
			{
				if (messageFunc == null)
				{
					return true;
				}
				this._logWriteDelegate((int)this.ToLogMessageSeverity(logLevel), "LibLog", this._skipLevel, exception, true, 0, null, this._category, null, messageFunc(), new object[0]);
				return true;
			}

			// Token: 0x06000C83 RID: 3203 RVA: 0x00028248 File Offset: 0x00026448
			public TraceEventType ToLogMessageSeverity(LogLevel logLevel)
			{
				switch (logLevel)
				{
				case LogLevel.Trace:
					return TraceEventType.Verbose;
				case LogLevel.Debug:
					return TraceEventType.Verbose;
				case LogLevel.Info:
					return TraceEventType.Information;
				case LogLevel.Warn:
					return TraceEventType.Warning;
				case LogLevel.Error:
					return TraceEventType.Error;
				case LogLevel.Fatal:
					return TraceEventType.Critical;
				default:
					throw new ArgumentOutOfRangeException("logLevel");
				}
			}

			// Token: 0x04000427 RID: 1063
			private const string LogSystem = "LibLog";

			// Token: 0x04000428 RID: 1064
			private readonly string _category;

			// Token: 0x04000429 RID: 1065
			private readonly LoupeLogProvider.WriteDelegate _logWriteDelegate;

			// Token: 0x0400042A RID: 1066
			private readonly int _skipLevel;
		}

		/// <summary>
		/// The form of the Loupe Log.Write method we're using
		/// </summary>
		// Token: 0x020001E7 RID: 487
		// (Invoke) Token: 0x06000C85 RID: 3205
		internal delegate void WriteDelegate(int severity, string logSystem, int skipFrames, Exception exception, bool attributeToException, int writeMode, string detailsXml, string category, string caption, string description, params object[] args);
	}
}
