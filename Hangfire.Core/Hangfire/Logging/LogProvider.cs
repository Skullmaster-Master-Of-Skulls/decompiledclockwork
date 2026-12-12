using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using Hangfire.Logging.LogProviders;

namespace Hangfire.Logging
{
	/// <summary>
	/// Provides a mechanism to create instances of <see cref="T:Hangfire.Logging.ILog" /> objects.
	/// </summary>
	// Token: 0x0200011B RID: 283
	public static class LogProvider
	{
		/// <summary>
		/// Gets a logger for the specified type.
		/// </summary>
		/// <typeparam name="T">The type whose name will be used for the logger.</typeparam>
		/// <returns>An instance of <see cref="T:Hangfire.Logging.ILog" /></returns>
		// Token: 0x06000748 RID: 1864 RVA: 0x00017C74 File Offset: 0x00015E74
		public static ILog For<T>()
		{
			return LogProvider.GetLogger(typeof(T));
		}

		/// <summary>
		/// Gets a logger for the current class.
		/// </summary>
		/// <returns>An instance of <see cref="T:Hangfire.Logging.ILog" /></returns>
		// Token: 0x06000749 RID: 1865 RVA: 0x00017C88 File Offset: 0x00015E88
		public static ILog GetCurrentClassLogger()
		{
			return LogProvider.GetLogger(new StackFrame(1, false).GetMethod().DeclaringType);
		}

		/// <summary>
		/// Gets a logger for the specified type.
		/// </summary>
		/// <param name="type">The type whose name will be used for the logger.</param>
		/// <returns>An instance of <see cref="T:Hangfire.Logging.ILog" /></returns>
		// Token: 0x0600074A RID: 1866 RVA: 0x00017CA0 File Offset: 0x00015EA0
		public static ILog GetLogger(Type type)
		{
			return LogProvider.GetLogger(type.FullName);
		}

		/// <summary>
		/// Gets a logger with the specified name.
		/// </summary>
		/// <param name="name">The name.</param>
		/// <returns>An instance of <see cref="T:Hangfire.Logging.ILog" /></returns>
		// Token: 0x0600074B RID: 1867 RVA: 0x00017CB0 File Offset: 0x00015EB0
		public static ILog GetLogger(string name)
		{
			ILogProvider logProvider = LogProvider._currentLogProvider ?? LogProvider.ResolveLogProvider();
			if (logProvider != null)
			{
				return new LoggerExecutionWrapper(logProvider.GetLogger(name));
			}
			return new LogProvider.NoOpLogger();
		}

		/// <summary>
		/// Sets the current log provider.
		/// </summary>
		/// <param name="logProvider">The log provider.</param>
		// Token: 0x0600074C RID: 1868 RVA: 0x00017CF0 File Offset: 0x00015EF0
		public static void SetCurrentLogProvider(ILogProvider logProvider)
		{
			LogProvider._currentLogProvider = logProvider;
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x00017CF8 File Offset: 0x00015EF8
		private static ILogProvider ResolveLogProvider()
		{
			try
			{
				foreach (Tuple<LogProvider.IsLoggerAvailable, LogProvider.CreateLogProvider> tuple in LogProvider.LogProviderResolvers)
				{
					if (tuple.Item1())
					{
						return tuple.Item2();
					}
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("Exception occured resolving a log provider. Logging for this assembly {0} is disabled. {1}", typeof(LogProvider).GetTypeInfo().Assembly.FullName, ex);
			}
			return null;
		}

		// Token: 0x0400023D RID: 573
		private static ILogProvider _currentLogProvider;

		// Token: 0x0400023E RID: 574
		internal static readonly List<Tuple<LogProvider.IsLoggerAvailable, LogProvider.CreateLogProvider>> LogProviderResolvers = new List<Tuple<LogProvider.IsLoggerAvailable, LogProvider.CreateLogProvider>>
		{
			new Tuple<LogProvider.IsLoggerAvailable, LogProvider.CreateLogProvider>(new LogProvider.IsLoggerAvailable(SerilogLogProvider.IsLoggerAvailable), () => new SerilogLogProvider()),
			new Tuple<LogProvider.IsLoggerAvailable, LogProvider.CreateLogProvider>(new LogProvider.IsLoggerAvailable(NLogLogProvider.IsLoggerAvailable), () => new NLogLogProvider()),
			new Tuple<LogProvider.IsLoggerAvailable, LogProvider.CreateLogProvider>(new LogProvider.IsLoggerAvailable(Log4NetLogProvider.IsLoggerAvailable), () => new Log4NetLogProvider()),
			new Tuple<LogProvider.IsLoggerAvailable, LogProvider.CreateLogProvider>(new LogProvider.IsLoggerAvailable(EntLibLogProvider.IsLoggerAvailable), () => new EntLibLogProvider()),
			new Tuple<LogProvider.IsLoggerAvailable, LogProvider.CreateLogProvider>(new LogProvider.IsLoggerAvailable(LoupeLogProvider.IsLoggerAvailable), () => new LoupeLogProvider()),
			new Tuple<LogProvider.IsLoggerAvailable, LogProvider.CreateLogProvider>(new LogProvider.IsLoggerAvailable(ElmahLogProvider.IsLoggerAvailable), () => new ElmahLogProvider())
		};

		// Token: 0x020001DB RID: 475
		// (Invoke) Token: 0x06000C59 RID: 3161
		internal delegate bool IsLoggerAvailable();

		// Token: 0x020001DC RID: 476
		// (Invoke) Token: 0x06000C5D RID: 3165
		internal delegate ILogProvider CreateLogProvider();

		// Token: 0x020001DD RID: 477
		internal class NoOpLogger : ILog
		{
			// Token: 0x06000C60 RID: 3168 RVA: 0x00025A7C File Offset: 0x00023C7C
			public bool Log(LogLevel logLevel, Func<string> messageFunc, Exception exception)
			{
				return false;
			}
		}
	}
}
