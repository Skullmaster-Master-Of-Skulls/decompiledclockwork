using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using JetBrains.Annotations;
using NLog.Common;
using NLog.Config;
using NLog.Internal;
using NLog.Internal.Fakeables;
using NLog.Targets;

namespace NLog
{
	/// <summary>
	/// Creates and manages instances of <see cref="T:NLog.Logger" /> objects.
	/// </summary>
	// Token: 0x0200011D RID: 285
	public class LogFactory : IDisposable
	{
		/// <summary>
		/// Occurs when logging <see cref="P:NLog.LogFactory.Configuration" /> changes.
		/// </summary>
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600081A RID: 2074 RVA: 0x00012194 File Offset: 0x00010394
		// (remove) Token: 0x0600081B RID: 2075 RVA: 0x000121CC File Offset: 0x000103CC
		public event EventHandler<LoggingConfigurationChangedEventArgs> ConfigurationChanged;

		/// <summary>
		/// Occurs when logging <see cref="P:NLog.LogFactory.Configuration" /> gets reloaded.
		/// </summary>
		// Token: 0x14000008 RID: 8
		// (add) Token: 0x0600081C RID: 2076 RVA: 0x00012204 File Offset: 0x00010404
		// (remove) Token: 0x0600081D RID: 2077 RVA: 0x0001223C File Offset: 0x0001043C
		public event EventHandler<LoggingConfigurationReloadedEventArgs> ConfigurationReloaded;

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogFactory" /> class.
		/// </summary>
		// Token: 0x0600081E RID: 2078 RVA: 0x00012274 File Offset: 0x00010474
		public LogFactory()
		{
			this.watcher = new MultiFileWatcher();
			this.watcher.OnChange += new FileSystemEventHandler(this.ConfigFileChanged);
			LogFactory.CurrentAppDomain.DomainUnload += this.currentAppDomain_DomainUnload;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogFactory" /> class.
		/// </summary>
		/// <param name="config">The config.</param>
		// Token: 0x0600081F RID: 2079 RVA: 0x000122E0 File Offset: 0x000104E0
		public LogFactory(LoggingConfiguration config)
			: this()
		{
			this.Configuration = config;
		}

		/// <summary>
		/// Gets the current <see cref="T:NLog.Internal.Fakeables.IAppDomain" />.
		/// </summary>
		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x000122EF File Offset: 0x000104EF
		// (set) Token: 0x06000821 RID: 2081 RVA: 0x00012305 File Offset: 0x00010505
		public static IAppDomain CurrentAppDomain
		{
			get
			{
				IAppDomain appDomain;
				if ((appDomain = LogFactory.currentAppDomain) == null)
				{
					appDomain = (LogFactory.currentAppDomain = AppDomainWrapper.CurrentDomain);
				}
				return appDomain;
			}
			set
			{
				LogFactory.currentAppDomain = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether exceptions should be thrown. See also <see cref="P:NLog.LogFactory.ThrowConfigExceptions" />.
		/// </summary>
		/// <value>A value of <c>true</c> if exception should be thrown; otherwise, <c>false</c>.</value>
		/// <remarks>By default exceptions are not thrown under any circumstances.</remarks>
		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000822 RID: 2082 RVA: 0x0001230D File Offset: 0x0001050D
		// (set) Token: 0x06000823 RID: 2083 RVA: 0x00012315 File Offset: 0x00010515
		public bool ThrowExceptions { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether <see cref="T:NLog.NLogConfigurationException" /> should be thrown.
		///
		/// If <c>null</c> then <see cref="P:NLog.LogFactory.ThrowExceptions" /> is used.
		/// </summary>
		/// <value>A value of <c>true</c> if exception should be thrown; otherwise, <c>false</c>.</value>
		/// <remarks>
		/// This option is for backwards-compatiblity.
		/// By default exceptions are not thrown under any circumstances.
		///
		/// </remarks>
		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000824 RID: 2084 RVA: 0x0001231E File Offset: 0x0001051E
		// (set) Token: 0x06000825 RID: 2085 RVA: 0x00012326 File Offset: 0x00010526
		public bool? ThrowConfigExceptions { get; set; }

		/// <summary>
		/// Gets or sets the current logging configuration. After setting this property all
		/// existing loggers will be re-configured, so that there is no need to call <see cref="M:NLog.LogFactory.ReconfigExistingLoggers" />
		/// manually.
		/// </summary>
		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x00012330 File Offset: 0x00010530
		// (set) Token: 0x06000827 RID: 2087 RVA: 0x00012478 File Offset: 0x00010678
		public LoggingConfiguration Configuration
		{
			get
			{
				if (this.configLoaded)
				{
					return this.config;
				}
				LoggingConfiguration loggingConfiguration;
				lock (this.syncRoot)
				{
					if (this.configLoaded)
					{
						loggingConfiguration = this.config;
					}
					else
					{
						if (this.config == null)
						{
							this.config = XmlLoggingConfiguration.AppConfig;
						}
						if (this.config == null)
						{
							IEnumerable<string> enumerable = this.GetCandidateConfigFilePaths();
							foreach (string text in enumerable)
							{
								if (File.Exists(text))
								{
									this.LoadLoggingConfiguration(text);
									break;
								}
							}
						}
						if (this.config != null)
						{
							try
							{
								this.config.Dump();
								try
								{
									this.watcher.Watch(this.config.FileNamesToWatch);
								}
								catch (Exception ex)
								{
									if (ex.MustBeRethrownImmediately())
									{
										throw;
									}
									InternalLogger.Warn(ex, "Cannot start file watching. File watching is disabled");
								}
								this.config.InitializeAll();
								this.LogConfigurationInitialized();
							}
							finally
							{
								this.configLoaded = true;
							}
						}
						loggingConfiguration = this.config;
					}
				}
				return loggingConfiguration;
			}
			set
			{
				try
				{
					this.watcher.StopWatching();
				}
				catch (Exception ex)
				{
					InternalLogger.Error(ex, "Cannot stop file watching.");
					if (ex.MustBeRethrown())
					{
						throw;
					}
				}
				lock (this.syncRoot)
				{
					LoggingConfiguration loggingConfiguration = this.config;
					if (loggingConfiguration != null)
					{
						InternalLogger.Info("Closing old configuration.");
						this.Flush();
						loggingConfiguration.Close();
					}
					this.config = value;
					if (this.config == null)
					{
						this.configLoaded = false;
					}
					else
					{
						try
						{
							this.config.Dump();
							this.config.InitializeAll();
							this.ReconfigExistingLoggers();
							try
							{
								this.watcher.Watch(this.config.FileNamesToWatch);
							}
							catch (Exception ex2)
							{
								InternalLogger.Warn(ex2, "Cannot start file watching: {0}", new object[] { string.Join(",", this.config.FileNamesToWatch.ToArray<string>()) });
								if (ex2.MustBeRethrown())
								{
									throw;
								}
							}
						}
						finally
						{
							this.configLoaded = true;
						}
					}
					this.OnConfigurationChanged(new LoggingConfigurationChangedEventArgs(value, loggingConfiguration));
				}
			}
		}

		/// <summary>
		/// Gets or sets the global log threshold. Log events below this threshold are not logged.
		/// </summary>
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000828 RID: 2088 RVA: 0x000125C0 File Offset: 0x000107C0
		// (set) Token: 0x06000829 RID: 2089 RVA: 0x000125C8 File Offset: 0x000107C8
		public LogLevel GlobalThreshold
		{
			get
			{
				return this.globalThreshold;
			}
			set
			{
				lock (this.syncRoot)
				{
					this.globalThreshold = value;
					this.ReconfigExistingLoggers();
				}
			}
		}

		/// <summary>
		/// Gets the default culture info to use as <see cref="P:NLog.LogEventInfo.FormatProvider" />.
		/// </summary>
		/// <value>
		/// Specific culture info or null to use <see cref="P:System.Globalization.CultureInfo.CurrentCulture" />
		/// </value>
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x00012610 File Offset: 0x00010810
		[CanBeNull]
		public CultureInfo DefaultCultureInfo
		{
			get
			{
				LoggingConfiguration configuration = this.Configuration;
				if (configuration == null)
				{
					return null;
				}
				return configuration.DefaultCultureInfo;
			}
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x0001262F File Offset: 0x0001082F
		private void LogConfigurationInitialized()
		{
			InternalLogger.Info("Configuration initialized.");
			InternalLogger.LogAssemblyVersion(typeof(ILogger).Assembly);
		}

		/// <summary>
		/// Performs application-defined tasks associated with freeing, releasing, or resetting 
		/// unmanaged resources.
		/// </summary>
		// Token: 0x0600082C RID: 2092 RVA: 0x0001264F File Offset: 0x0001084F
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Creates a logger that discards all log messages.
		/// </summary>
		/// <returns>Null logger instance.</returns>
		// Token: 0x0600082D RID: 2093 RVA: 0x00012660 File Offset: 0x00010860
		public Logger CreateNullLogger()
		{
			TargetWithFilterChain[] array = new TargetWithFilterChain[LogLevel.MaxLevel.Ordinal + 1];
			Logger logger = new Logger();
			logger.Initialize(string.Empty, new LoggerConfiguration(array, false), this);
			return logger;
		}

		/// <summary>
		/// Gets the logger with the name of the current class. 
		/// </summary>
		/// <returns>The logger.</returns>
		/// <remarks>This is a slow-running method. 
		/// Make sure you're not doing this in a loop.</remarks>
		// Token: 0x0600082E RID: 2094 RVA: 0x0001269C File Offset: 0x0001089C
		[MethodImpl(MethodImplOptions.NoInlining)]
		public Logger GetCurrentClassLogger()
		{
			StackFrame stackFrame = new StackFrame(1, false);
			return this.GetLogger(stackFrame.GetMethod().DeclaringType.FullName);
		}

		/// <summary>
		/// Gets the logger with the name of the current class. 
		/// </summary>
		/// <returns>The logger with type <typeparamref name="T" />.</returns>
		/// <typeparam name="T">Type of the logger</typeparam>
		/// <remarks>This is a slow-running method. 
		/// Make sure you're not doing this in a loop.</remarks>
		// Token: 0x0600082F RID: 2095 RVA: 0x000126C8 File Offset: 0x000108C8
		[MethodImpl(MethodImplOptions.NoInlining)]
		public T GetCurrentClassLogger<T>() where T : Logger
		{
			StackFrame stackFrame = new StackFrame(1, false);
			return (T)((object)this.GetLogger(stackFrame.GetMethod().DeclaringType.FullName, typeof(T)));
		}

		/// <summary>
		/// Gets a custom logger with the name of the current class. Use <paramref name="loggerType" /> to pass the type of the needed Logger.
		/// </summary>
		/// <param name="loggerType">The type of the logger to create. The type must inherit from <see cref="T:NLog.Logger" /></param>
		/// <returns>The logger of type <paramref name="loggerType" />.</returns>
		/// <remarks>This is a slow-running method. Make sure you are not calling this method in a 
		/// loop.</remarks>
		// Token: 0x06000830 RID: 2096 RVA: 0x00012704 File Offset: 0x00010904
		[MethodImpl(MethodImplOptions.NoInlining)]
		public Logger GetCurrentClassLogger(Type loggerType)
		{
			StackFrame stackFrame = new StackFrame(1, false);
			return this.GetLogger(stackFrame.GetMethod().DeclaringType.FullName, loggerType);
		}

		/// <summary>
		/// Gets the specified named logger.
		/// </summary>
		/// <param name="name">Name of the logger.</param>
		/// <returns>The logger reference. Multiple calls to <c>GetLogger</c> with the same argument 
		/// are not guaranteed to return the same logger reference.</returns>
		// Token: 0x06000831 RID: 2097 RVA: 0x00012730 File Offset: 0x00010930
		public Logger GetLogger(string name)
		{
			return this.GetLogger(new LogFactory.LoggerCacheKey(name, typeof(Logger)));
		}

		/// <summary>
		/// Gets the specified named logger.
		/// </summary>
		/// <param name="name">Name of the logger.</param>
		/// <typeparam name="T">Type of the logger</typeparam>
		/// <returns>The logger reference with type <typeparamref name="T" />. Multiple calls to <c>GetLogger</c> with the same argument 
		/// are not guaranteed to return the same logger reference.</returns>
		// Token: 0x06000832 RID: 2098 RVA: 0x00012748 File Offset: 0x00010948
		public T GetLogger<T>(string name) where T : Logger
		{
			return (T)((object)this.GetLogger(new LogFactory.LoggerCacheKey(name, typeof(T))));
		}

		/// <summary>
		/// Gets the specified named logger.  Use <paramref name="loggerType" /> to pass the type of the needed Logger.
		/// </summary>
		/// <param name="name">Name of the logger.</param>
		/// <param name="loggerType">The type of the logger to create. The type must inherit from <see cref="T:NLog.Logger" />.</param>
		/// <returns>The logger of type <paramref name="loggerType" />. Multiple calls to <c>GetLogger</c> with the 
		/// same argument aren't guaranteed to return the same logger reference.</returns>
		// Token: 0x06000833 RID: 2099 RVA: 0x00012765 File Offset: 0x00010965
		public Logger GetLogger(string name, Type loggerType)
		{
			return this.GetLogger(new LogFactory.LoggerCacheKey(name, loggerType));
		}

		/// <summary>
		/// Loops through all loggers previously returned by GetLogger and recalculates their 
		/// target and filter list. Useful after modifying the configuration programmatically
		/// to ensure that all loggers have been properly configured.
		/// </summary>
		// Token: 0x06000834 RID: 2100 RVA: 0x00012774 File Offset: 0x00010974
		public void ReconfigExistingLoggers()
		{
			if (this.config != null)
			{
				this.config.InitializeAll();
			}
			List<Logger> list = new List<Logger>(this.loggerCache.Loggers);
			foreach (Logger logger in list)
			{
				logger.SetConfiguration(this.GetConfigurationForLogger(logger.Name, this.config));
			}
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		// Token: 0x06000835 RID: 2101 RVA: 0x000127F8 File Offset: 0x000109F8
		public void Flush()
		{
			this.Flush(LogFactory.defaultFlushTimeout);
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		/// <param name="timeout">Maximum time to allow for the flush. Any messages after that time 
		/// will be discarded.</param>
		// Token: 0x06000836 RID: 2102 RVA: 0x00012824 File Offset: 0x00010A24
		public void Flush(TimeSpan timeout)
		{
			try
			{
				AsyncHelpers.RunSynchronously(delegate(AsyncContinuation cb)
				{
					this.Flush(cb, timeout);
				});
			}
			catch (Exception ex)
			{
				InternalLogger.Error(ex, "Error with flush.");
				if (ex.MustBeRethrown())
				{
					throw;
				}
			}
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		/// <param name="timeoutMilliseconds">Maximum time to allow for the flush. Any messages 
		/// after that time will be discarded.</param>
		// Token: 0x06000837 RID: 2103 RVA: 0x00012888 File Offset: 0x00010A88
		public void Flush(int timeoutMilliseconds)
		{
			this.Flush(TimeSpan.FromMilliseconds((double)timeoutMilliseconds));
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		// Token: 0x06000838 RID: 2104 RVA: 0x00012897 File Offset: 0x00010A97
		public void Flush(AsyncContinuation asyncContinuation)
		{
			this.Flush(asyncContinuation, TimeSpan.MaxValue);
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		/// <param name="timeoutMilliseconds">Maximum time to allow for the flush. Any messages 
		/// after that time will be discarded.</param>
		// Token: 0x06000839 RID: 2105 RVA: 0x000128A5 File Offset: 0x00010AA5
		public void Flush(AsyncContinuation asyncContinuation, int timeoutMilliseconds)
		{
			this.Flush(asyncContinuation, TimeSpan.FromMilliseconds((double)timeoutMilliseconds));
		}

		/// <summary>
		/// Flush any pending log messages (in case of asynchronous targets).
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		/// <param name="timeout">Maximum time to allow for the flush. Any messages after that time will be discarded.</param>
		// Token: 0x0600083A RID: 2106 RVA: 0x000128B8 File Offset: 0x00010AB8
		public void Flush(AsyncContinuation asyncContinuation, TimeSpan timeout)
		{
			try
			{
				InternalLogger.Trace("LogFactory.Flush({0})", new object[] { timeout });
				LoggingConfiguration configuration = this.Configuration;
				if (configuration != null)
				{
					InternalLogger.Trace("Flushing all targets...");
					configuration.FlushAllTargets(AsyncHelpers.WithTimeout(asyncContinuation, timeout));
				}
				else
				{
					asyncContinuation(null);
				}
			}
			catch (Exception ex)
			{
				if (this.ThrowExceptions)
				{
					throw;
				}
				InternalLogger.Error(ex, "Error with flush.");
			}
		}

		/// <summary>
		/// Decreases the log enable counter and if it reaches -1 the logs are disabled.
		/// </summary>
		/// <remarks>
		/// Logging is enabled if the number of <see cref="M:NLog.LogFactory.ResumeLogging" /> calls is greater than 
		/// or equal to <see cref="M:NLog.LogFactory.SuspendLogging" /> calls.
		/// </remarks>
		/// <returns>An object that implements IDisposable whose Dispose() method re-enables logging. 
		/// To be used with C# <c>using ()</c> statement.</returns>
		// Token: 0x0600083B RID: 2107 RVA: 0x00012934 File Offset: 0x00010B34
		[Obsolete("Use SuspendLogging() instead.")]
		public IDisposable DisableLogging()
		{
			return this.SuspendLogging();
		}

		/// <summary>
		/// Increases the log enable counter and if it reaches 0 the logs are disabled.
		/// </summary>
		/// <remarks>
		/// Logging is enabled if the number of <see cref="M:NLog.LogFactory.ResumeLogging" /> calls is greater than 
		/// or equal to <see cref="M:NLog.LogFactory.SuspendLogging" /> calls.</remarks>
		// Token: 0x0600083C RID: 2108 RVA: 0x0001293C File Offset: 0x00010B3C
		[Obsolete("Use ResumeLogging() instead.")]
		public void EnableLogging()
		{
			this.ResumeLogging();
		}

		/// <summary>
		/// Decreases the log enable counter and if it reaches -1 the logs are disabled.
		/// </summary>
		/// <remarks>
		/// Logging is enabled if the number of <see cref="M:NLog.LogFactory.ResumeLogging" /> calls is greater than 
		/// or equal to <see cref="M:NLog.LogFactory.SuspendLogging" /> calls.
		/// </remarks>
		/// <returns>An object that implements IDisposable whose Dispose() method re-enables logging. 
		/// To be used with C# <c>using ()</c> statement.</returns>
		// Token: 0x0600083D RID: 2109 RVA: 0x00012944 File Offset: 0x00010B44
		public IDisposable SuspendLogging()
		{
			lock (this.syncRoot)
			{
				this.logsEnabled--;
				if (this.logsEnabled == -1)
				{
					this.ReconfigExistingLoggers();
				}
			}
			return new LogFactory.LogEnabler(this);
		}

		/// <summary>
		/// Increases the log enable counter and if it reaches 0 the logs are disabled.
		/// </summary>
		/// <remarks>Logging is enabled if the number of <see cref="M:NLog.LogFactory.ResumeLogging" /> calls is greater 
		/// than or equal to <see cref="M:NLog.LogFactory.SuspendLogging" /> calls.</remarks>
		// Token: 0x0600083E RID: 2110 RVA: 0x000129A4 File Offset: 0x00010BA4
		public void ResumeLogging()
		{
			lock (this.syncRoot)
			{
				this.logsEnabled++;
				if (this.logsEnabled == 0)
				{
					this.ReconfigExistingLoggers();
				}
			}
		}

		/// <summary>
		/// Returns <see langword="true" /> if logging is currently enabled.
		/// </summary>
		/// <returns>A value of <see langword="true" /> if logging is currently enabled, 
		/// <see langword="false" /> otherwise.</returns>
		/// <remarks>Logging is enabled if the number of <see cref="M:NLog.LogFactory.ResumeLogging" /> calls is greater 
		/// than or equal to <see cref="M:NLog.LogFactory.SuspendLogging" /> calls.</remarks>
		// Token: 0x0600083F RID: 2111 RVA: 0x000129FC File Offset: 0x00010BFC
		public bool IsLoggingEnabled()
		{
			return this.logsEnabled >= 0;
		}

		/// <summary>
		/// Invoke the Changed event; called whenever list changes
		/// </summary>
		/// <param name="e">Event arguments.</param>
		// Token: 0x06000840 RID: 2112 RVA: 0x00012A0C File Offset: 0x00010C0C
		protected virtual void OnConfigurationChanged(LoggingConfigurationChangedEventArgs e)
		{
			EventHandler<LoggingConfigurationChangedEventArgs> configurationChanged = this.ConfigurationChanged;
			if (configurationChanged != null)
			{
				configurationChanged(this, e);
			}
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x00012A2C File Offset: 0x00010C2C
		internal void ReloadConfigOnTimer(object state)
		{
			LoggingConfiguration loggingConfiguration = (LoggingConfiguration)state;
			InternalLogger.Info("Reloading configuration...");
			lock (this.syncRoot)
			{
				if (this.reloadTimer != null)
				{
					this.reloadTimer.Dispose();
					this.reloadTimer = null;
				}
				if (this.IsDisposing)
				{
					this.watcher.Dispose();
				}
				else
				{
					this.watcher.StopWatching();
					try
					{
						if (this.Configuration != loggingConfiguration)
						{
							throw new NLogConfigurationException("Config changed in between. Not reloading.");
						}
						LoggingConfiguration loggingConfiguration2 = loggingConfiguration.Reload();
						XmlLoggingConfiguration xmlLoggingConfiguration = loggingConfiguration2 as XmlLoggingConfiguration;
						if (xmlLoggingConfiguration != null && (xmlLoggingConfiguration.InitializeSucceeded == null || !xmlLoggingConfiguration.InitializeSucceeded.Value))
						{
							throw new NLogConfigurationException("Configuration.Reload() failed. Invalid XML?");
						}
						if (loggingConfiguration2 == null)
						{
							throw new NLogConfigurationException("Configuration.Reload() returned null. Not reloading.");
						}
						this.Configuration = loggingConfiguration2;
						if (this.ConfigurationReloaded != null)
						{
							this.ConfigurationReloaded(this, new LoggingConfigurationReloadedEventArgs(true, null));
						}
					}
					catch (Exception ex)
					{
						if (ex is NLogConfigurationException)
						{
							InternalLogger.Warn(ex, "NLog configuration while reloading");
						}
						else if (ex.MustBeRethrown())
						{
							throw;
						}
						this.watcher.Watch(loggingConfiguration.FileNamesToWatch);
						EventHandler<LoggingConfigurationReloadedEventArgs> configurationReloaded = this.ConfigurationReloaded;
						if (configurationReloaded != null)
						{
							configurationReloaded(this, new LoggingConfigurationReloadedEventArgs(false, ex));
						}
					}
				}
			}
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x00012BB0 File Offset: 0x00010DB0
		private void GetTargetsByLevelForLogger(string name, IEnumerable<LoggingRule> rules, TargetWithFilterChain[] targetsByLevel, TargetWithFilterChain[] lastTargetsByLevel, bool[] suppressedLevels)
		{
			List<LoggingRule> list = new List<LoggingRule>(rules);
			foreach (LoggingRule loggingRule in list)
			{
				if (loggingRule.NameMatches(name))
				{
					for (int i = 0; i <= LogLevel.MaxLevel.Ordinal; i++)
					{
						if (i >= this.GlobalThreshold.Ordinal && !suppressedLevels[i] && loggingRule.IsLoggingEnabledForLevel(LogLevel.FromOrdinal(i)))
						{
							if (loggingRule.Final)
							{
								suppressedLevels[i] = true;
							}
							foreach (Target target in loggingRule.Targets.ToList<Target>())
							{
								TargetWithFilterChain targetWithFilterChain = new TargetWithFilterChain(target, loggingRule.Filters);
								if (lastTargetsByLevel[i] != null)
								{
									lastTargetsByLevel[i].NextInChain = targetWithFilterChain;
								}
								else
								{
									targetsByLevel[i] = targetWithFilterChain;
								}
								lastTargetsByLevel[i] = targetWithFilterChain;
							}
						}
					}
					this.GetTargetsByLevelForLogger(name, loggingRule.ChildRules, targetsByLevel, lastTargetsByLevel, suppressedLevels);
				}
			}
			for (int j = 0; j <= LogLevel.MaxLevel.Ordinal; j++)
			{
				TargetWithFilterChain targetWithFilterChain2 = targetsByLevel[j];
				if (targetWithFilterChain2 != null)
				{
					targetWithFilterChain2.PrecalculateStackTraceUsage();
				}
			}
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x00012D08 File Offset: 0x00010F08
		internal LoggerConfiguration GetConfigurationForLogger(string name, LoggingConfiguration configuration)
		{
			TargetWithFilterChain[] array = new TargetWithFilterChain[LogLevel.MaxLevel.Ordinal + 1];
			TargetWithFilterChain[] array2 = new TargetWithFilterChain[LogLevel.MaxLevel.Ordinal + 1];
			bool[] array3 = new bool[LogLevel.MaxLevel.Ordinal + 1];
			if (configuration != null && this.IsLoggingEnabled())
			{
				this.GetTargetsByLevelForLogger(name, configuration.LoggingRules, array, array2, array3);
			}
			InternalLogger.Debug("Targets for {0} by level:", new object[] { name });
			for (int i = 0; i <= LogLevel.MaxLevel.Ordinal; i++)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} =>", new object[] { LogLevel.FromOrdinal(i) });
				for (TargetWithFilterChain targetWithFilterChain = array[i]; targetWithFilterChain != null; targetWithFilterChain = targetWithFilterChain.NextInChain)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " {0}", new object[] { targetWithFilterChain.Target.Name });
					if (targetWithFilterChain.FilterChain.Count > 0)
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " ({0} filters)", new object[] { targetWithFilterChain.FilterChain.Count });
					}
				}
				InternalLogger.Debug(stringBuilder.ToString());
			}
			return new LoggerConfiguration(array, configuration != null && configuration.ExceptionLoggingOldStyle);
		}

		/// <summary>
		/// Releases unmanaged and - optionally - managed resources.
		/// </summary>
		/// <param name="disposing"><c>True</c> to release both managed and unmanaged resources;
		/// <c>false</c> to release only unmanaged resources.</param>
		// Token: 0x06000844 RID: 2116 RVA: 0x00012E65 File Offset: 0x00011065
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.watcher.Dispose();
				if (this.reloadTimer != null)
				{
					this.reloadTimer.Dispose();
					this.reloadTimer = null;
				}
			}
		}

		/// <summary>
		/// Get file paths (including filename) for the possible NLog config files. 
		/// </summary>
		/// <returns>The filepaths to the possible config file</returns>
		// Token: 0x06000845 RID: 2117 RVA: 0x00012E8F File Offset: 0x0001108F
		public IEnumerable<string> GetCandidateConfigFilePaths()
		{
			if (this.candidateConfigFilePaths != null)
			{
				return this.candidateConfigFilePaths.AsReadOnly();
			}
			return LogFactory.GetDefaultCandidateConfigFilePaths();
		}

		/// <summary>
		/// Overwrite the paths (including filename) for the possible NLog config files.
		/// </summary>
		/// <param name="filePaths">The filepaths to the possible config file</param>
		// Token: 0x06000846 RID: 2118 RVA: 0x00012EAA File Offset: 0x000110AA
		public void SetCandidateConfigFilePaths(IEnumerable<string> filePaths)
		{
			this.candidateConfigFilePaths = new List<string>();
			if (filePaths != null)
			{
				this.candidateConfigFilePaths.AddRange(filePaths);
			}
		}

		/// <summary>
		/// Clear the candidate file paths and return to the defaults.
		/// </summary>
		// Token: 0x06000847 RID: 2119 RVA: 0x00012EC6 File Offset: 0x000110C6
		public void ResetCandidateConfigFilePath()
		{
			this.candidateConfigFilePaths = null;
		}

		/// <summary>
		/// Get default file paths (including filename) for possible NLog config files. 
		/// </summary>
		// Token: 0x06000848 RID: 2120 RVA: 0x000131C4 File Offset: 0x000113C4
		private static IEnumerable<string> GetDefaultCandidateConfigFilePaths()
		{
			if (LogFactory.CurrentAppDomain.BaseDirectory != null)
			{
				yield return Path.Combine(LogFactory.CurrentAppDomain.BaseDirectory, "NLog.config");
			}
			string cf = LogFactory.CurrentAppDomain.ConfigurationFile;
			if (cf != null)
			{
				yield return Path.ChangeExtension(cf, ".nlog");
				if (cf.Contains(".vshost."))
				{
					yield return Path.ChangeExtension(cf.Replace(".vshost.", "."), ".nlog");
				}
				IEnumerable<string> privateBinPaths = LogFactory.CurrentAppDomain.PrivateBinPath;
				if (privateBinPaths != null)
				{
					foreach (string path in privateBinPaths)
					{
						if (path != null)
						{
							yield return Path.Combine(path, "NLog.config");
						}
					}
				}
			}
			Assembly nlogAssembly = typeof(LogFactory).Assembly;
			if (!nlogAssembly.GlobalAssemblyCache && !string.IsNullOrEmpty(nlogAssembly.Location))
			{
				yield return nlogAssembly.Location + ".nlog";
			}
			yield break;
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x000131DC File Offset: 0x000113DC
		private Logger GetLogger(LogFactory.LoggerCacheKey cacheKey)
		{
			Logger logger2;
			lock (this.syncRoot)
			{
				Logger logger = this.loggerCache.Retrieve(cacheKey);
				if (logger != null)
				{
					logger2 = logger;
				}
				else
				{
					Logger logger3;
					if (cacheKey.ConcreteType != null && cacheKey.ConcreteType != typeof(Logger))
					{
						string fullName = cacheKey.ConcreteType.FullName;
						try
						{
							if (cacheKey.ConcreteType.IsStaticClass())
							{
								string text = string.Format("GetLogger / GetCurrentClassLogger is '{0}' as loggerType can be a static class and should inherit from Logger", fullName);
								InternalLogger.Error(text);
								if (this.ThrowExceptions)
								{
									throw new NLogRuntimeException(text);
								}
								logger3 = LogFactory.CreateDefaultLogger(ref cacheKey);
							}
							else
							{
								object obj2 = FactoryHelper.CreateInstance(cacheKey.ConcreteType);
								logger3 = obj2 as Logger;
								if (logger3 == null)
								{
									string text2 = string.Format("GetLogger / GetCurrentClassLogger got '{0}' as loggerType which doesn't inherit from Logger", fullName);
									InternalLogger.Error(text2);
									if (this.ThrowExceptions)
									{
										throw new NLogRuntimeException(text2);
									}
									logger3 = LogFactory.CreateDefaultLogger(ref cacheKey);
								}
							}
							goto IL_0118;
						}
						catch (Exception ex)
						{
							InternalLogger.Error(ex, "GetLogger / GetCurrentClassLogger. Cannot create instance of type '{0}'. It should have an default contructor. ", new object[] { fullName });
							if (ex.MustBeRethrown())
							{
								throw;
							}
							logger3 = LogFactory.CreateDefaultLogger(ref cacheKey);
							goto IL_0118;
						}
					}
					logger3 = new Logger();
					IL_0118:
					if (cacheKey.ConcreteType != null)
					{
						logger3.Initialize(cacheKey.Name, this.GetConfigurationForLogger(cacheKey.Name, this.Configuration), this);
					}
					this.loggerCache.InsertOrUpdate(cacheKey, logger3);
					logger2 = logger3;
				}
			}
			return logger2;
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x00013384 File Offset: 0x00011584
		private static Logger CreateDefaultLogger(ref LogFactory.LoggerCacheKey cacheKey)
		{
			cacheKey = new LogFactory.LoggerCacheKey(cacheKey.Name, typeof(Logger));
			return new Logger();
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x000133B0 File Offset: 0x000115B0
		private void ConfigFileChanged(object sender, EventArgs args)
		{
			InternalLogger.Info("Configuration file change detected! Reloading in {0}ms...", new object[] { 1000 });
			lock (this.syncRoot)
			{
				if (this.reloadTimer == null)
				{
					this.reloadTimer = new Timer(new TimerCallback(this.ReloadConfigOnTimer), this.Configuration, 1000, -1);
				}
				else
				{
					this.reloadTimer.Change(1000, -1);
				}
			}
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x00013448 File Offset: 0x00011648
		private void LoadLoggingConfiguration(string configFile)
		{
			InternalLogger.Debug("Loading config from {0}", new object[] { configFile });
			this.config = new XmlLoggingConfiguration(configFile, this);
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x00013478 File Offset: 0x00011678
		private void currentAppDomain_DomainUnload(object sender, EventArgs e)
		{
			lock (this.syncRoot)
			{
				this.IsDisposing = true;
				if (this.reloadTimer != null)
				{
					this.reloadTimer.Dispose();
					this.reloadTimer = null;
				}
			}
		}

		// Token: 0x0400026D RID: 621
		private const int ReconfigAfterFileChangedTimeout = 1000;

		// Token: 0x0400026E RID: 622
		private Timer reloadTimer;

		// Token: 0x0400026F RID: 623
		private readonly MultiFileWatcher watcher;

		// Token: 0x04000270 RID: 624
		private static TimeSpan defaultFlushTimeout = TimeSpan.FromSeconds(15.0);

		// Token: 0x04000271 RID: 625
		private static IAppDomain currentAppDomain;

		// Token: 0x04000272 RID: 626
		private readonly object syncRoot = new object();

		// Token: 0x04000273 RID: 627
		private LoggingConfiguration config;

		// Token: 0x04000274 RID: 628
		private LogLevel globalThreshold = LogLevel.MinLevel;

		// Token: 0x04000275 RID: 629
		private bool configLoaded;

		// Token: 0x04000276 RID: 630
		private int logsEnabled;

		// Token: 0x04000277 RID: 631
		private readonly LogFactory.LoggerCache loggerCache = new LogFactory.LoggerCache();

		/// <summary>
		/// Overwrite possible file paths (including filename) for possible NLog config files. 
		/// When this property is <c>null</c>, the default file paths (<see cref="M:NLog.LogFactory.GetCandidateConfigFilePaths" /> are used.
		/// </summary>
		// Token: 0x04000278 RID: 632
		private List<string> candidateConfigFilePaths;

		/// <summary>
		/// Currenty this logfactory is disposing?
		/// </summary>
		// Token: 0x0400027B RID: 635
		private bool IsDisposing;

		/// <summary>
		/// Logger cache key.
		/// </summary>
		// Token: 0x0200011E RID: 286
		internal class LoggerCacheKey : IEquatable<LogFactory.LoggerCacheKey>
		{
			// Token: 0x17000180 RID: 384
			// (get) Token: 0x0600084F RID: 2127 RVA: 0x000134E9 File Offset: 0x000116E9
			// (set) Token: 0x06000850 RID: 2128 RVA: 0x000134F1 File Offset: 0x000116F1
			public string Name { get; private set; }

			// Token: 0x17000181 RID: 385
			// (get) Token: 0x06000851 RID: 2129 RVA: 0x000134FA File Offset: 0x000116FA
			// (set) Token: 0x06000852 RID: 2130 RVA: 0x00013502 File Offset: 0x00011702
			public Type ConcreteType { get; private set; }

			// Token: 0x06000853 RID: 2131 RVA: 0x0001350B File Offset: 0x0001170B
			public LoggerCacheKey(string name, Type concreteType)
			{
				this.Name = name;
				this.ConcreteType = concreteType;
			}

			/// <summary>
			/// Serves as a hash function for a particular type.
			/// </summary>
			/// <returns>
			/// A hash code for the current <see cref="T:System.Object" />.
			/// </returns>
			// Token: 0x06000854 RID: 2132 RVA: 0x00013521 File Offset: 0x00011721
			public override int GetHashCode()
			{
				return this.ConcreteType.GetHashCode() ^ this.Name.GetHashCode();
			}

			/// <summary>
			/// Determines if two objects are equal in value.
			/// </summary>
			/// <param name="obj">Other object to compare to.</param>
			/// <returns>True if objects are equal, false otherwise.</returns>
			// Token: 0x06000855 RID: 2133 RVA: 0x0001353C File Offset: 0x0001173C
			public override bool Equals(object obj)
			{
				LogFactory.LoggerCacheKey loggerCacheKey = obj as LogFactory.LoggerCacheKey;
				return !object.ReferenceEquals(loggerCacheKey, null) && this.ConcreteType == loggerCacheKey.ConcreteType && loggerCacheKey.Name == this.Name;
			}

			/// <summary>
			/// Determines if two objects of the same type are equal in value.
			/// </summary>
			/// <param name="key">Other object to compare to.</param>
			/// <returns>True if objects are equal, false otherwise.</returns>
			// Token: 0x06000856 RID: 2134 RVA: 0x00013581 File Offset: 0x00011781
			public bool Equals(LogFactory.LoggerCacheKey key)
			{
				return !object.ReferenceEquals(key, null) && this.ConcreteType == key.ConcreteType && key.Name == this.Name;
			}
		}

		/// <summary>
		/// Logger cache.
		/// </summary>
		// Token: 0x0200011F RID: 287
		private class LoggerCache
		{
			/// <summary>
			/// Inserts or updates. 
			/// </summary>
			/// <param name="cacheKey"></param>
			/// <param name="logger"></param>
			// Token: 0x06000857 RID: 2135 RVA: 0x000135B4 File Offset: 0x000117B4
			public void InsertOrUpdate(LogFactory.LoggerCacheKey cacheKey, Logger logger)
			{
				this.loggerCache[cacheKey] = new WeakReference(logger);
			}

			// Token: 0x06000858 RID: 2136 RVA: 0x000135C8 File Offset: 0x000117C8
			public Logger Retrieve(LogFactory.LoggerCacheKey cacheKey)
			{
				WeakReference weakReference;
				if (this.loggerCache.TryGetValue(cacheKey, out weakReference))
				{
					return weakReference.Target as Logger;
				}
				return null;
			}

			// Token: 0x17000182 RID: 386
			// (get) Token: 0x06000859 RID: 2137 RVA: 0x000135F2 File Offset: 0x000117F2
			public IEnumerable<Logger> Loggers
			{
				get
				{
					return this.GetLoggers();
				}
			}

			// Token: 0x0600085A RID: 2138 RVA: 0x000135FC File Offset: 0x000117FC
			private IEnumerable<Logger> GetLoggers()
			{
				List<Logger> list = new List<Logger>(this.loggerCache.Count);
				foreach (WeakReference weakReference in this.loggerCache.Values)
				{
					Logger logger = weakReference.Target as Logger;
					if (logger != null)
					{
						list.Add(logger);
					}
				}
				return list;
			}

			// Token: 0x04000280 RID: 640
			private readonly Dictionary<LogFactory.LoggerCacheKey, WeakReference> loggerCache = new Dictionary<LogFactory.LoggerCacheKey, WeakReference>();
		}

		/// <summary>
		/// Enables logging in <see cref="M:System.IDisposable.Dispose" /> implementation.
		/// </summary>
		// Token: 0x02000120 RID: 288
		private class LogEnabler : IDisposable
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:NLog.LogFactory.LogEnabler" /> class.
			/// </summary>
			/// <param name="factory">The factory.</param>
			// Token: 0x0600085C RID: 2140 RVA: 0x0001368B File Offset: 0x0001188B
			public LogEnabler(LogFactory factory)
			{
				this.factory = factory;
			}

			/// <summary>
			/// Enables logging.
			/// </summary>
			// Token: 0x0600085D RID: 2141 RVA: 0x0001369A File Offset: 0x0001189A
			void IDisposable.Dispose()
			{
				this.factory.ResumeLogging();
			}

			// Token: 0x04000281 RID: 641
			private LogFactory factory;
		}
	}
}
