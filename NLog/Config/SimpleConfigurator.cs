using System;
using NLog.Targets;

namespace NLog.Config
{
	/// <summary>
	/// Provides simple programmatic configuration API used for trivial logging cases.
	///
	/// Warning, these methods will overwrite the current config.
	/// </summary>
	// Token: 0x02000058 RID: 88
	public static class SimpleConfigurator
	{
		/// <summary>
		/// Configures NLog for console logging so that all messages above and including
		/// the <see cref="F:NLog.LogLevel.Info" /> level are output to the console.
		/// </summary>
		// Token: 0x060001D9 RID: 473 RVA: 0x00006A71 File Offset: 0x00004C71
		public static void ConfigureForConsoleLogging()
		{
			SimpleConfigurator.ConfigureForConsoleLogging(LogLevel.Info);
		}

		/// <summary>
		/// Configures NLog for console logging so that all messages above and including
		/// the specified level are output to the console.
		/// </summary>
		/// <param name="minLevel">The minimal logging level.</param>
		// Token: 0x060001DA RID: 474 RVA: 0x00006A80 File Offset: 0x00004C80
		public static void ConfigureForConsoleLogging(LogLevel minLevel)
		{
			ConsoleTarget consoleTarget = new ConsoleTarget();
			LoggingConfiguration loggingConfiguration = new LoggingConfiguration();
			LoggingRule loggingRule = new LoggingRule("*", minLevel, consoleTarget);
			loggingConfiguration.LoggingRules.Add(loggingRule);
			LogManager.Configuration = loggingConfiguration;
		}

		/// <summary>
		/// Configures NLog for to log to the specified target so that all messages 
		/// above and including the <see cref="F:NLog.LogLevel.Info" /> level are output.
		/// </summary>
		/// <param name="target">The target to log all messages to.</param>
		// Token: 0x060001DB RID: 475 RVA: 0x00006AB8 File Offset: 0x00004CB8
		public static void ConfigureForTargetLogging(Target target)
		{
			SimpleConfigurator.ConfigureForTargetLogging(target, LogLevel.Info);
		}

		/// <summary>
		/// Configures NLog for to log to the specified target so that all messages 
		/// above and including the specified level are output.
		/// </summary>
		/// <param name="target">The target to log all messages to.</param>
		/// <param name="minLevel">The minimal logging level.</param>
		// Token: 0x060001DC RID: 476 RVA: 0x00006AC8 File Offset: 0x00004CC8
		public static void ConfigureForTargetLogging(Target target, LogLevel minLevel)
		{
			LoggingConfiguration loggingConfiguration = new LoggingConfiguration();
			LoggingRule loggingRule = new LoggingRule("*", minLevel, target);
			loggingConfiguration.LoggingRules.Add(loggingRule);
			LogManager.Configuration = loggingConfiguration;
		}

		/// <summary>
		/// Configures NLog for file logging so that all messages above and including
		/// the <see cref="F:NLog.LogLevel.Info" /> level are written to the specified file.
		/// </summary>
		/// <param name="fileName">Log file name.</param>
		// Token: 0x060001DD RID: 477 RVA: 0x00006AFA File Offset: 0x00004CFA
		public static void ConfigureForFileLogging(string fileName)
		{
			SimpleConfigurator.ConfigureForFileLogging(fileName, LogLevel.Info);
		}

		/// <summary>
		/// Configures NLog for file logging so that all messages above and including
		/// the specified level are written to the specified file.
		/// </summary>
		/// <param name="fileName">Log file name.</param>
		/// <param name="minLevel">The minimal logging level.</param>
		// Token: 0x060001DE RID: 478 RVA: 0x00006B08 File Offset: 0x00004D08
		public static void ConfigureForFileLogging(string fileName, LogLevel minLevel)
		{
			SimpleConfigurator.ConfigureForTargetLogging(new FileTarget
			{
				FileName = fileName
			}, minLevel);
		}
	}
}
