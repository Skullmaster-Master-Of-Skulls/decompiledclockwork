using System;
using System.Collections;
using log4net.Appender;
using log4net.Core;
using log4net.ObjectRenderer;
using log4net.Plugin;
using log4net.Util;

namespace log4net.Repository
{
	/// <summary>
	/// Base implementation of <see cref="T:log4net.Repository.ILoggerRepository" />
	/// </summary>
	/// <remarks>
	/// <para>
	/// Default abstract implementation of the <see cref="T:log4net.Repository.ILoggerRepository" /> interface.
	/// </para>
	/// <para>
	/// Skeleton implementation of the <see cref="T:log4net.Repository.ILoggerRepository" /> interface.
	/// All <see cref="T:log4net.Repository.ILoggerRepository" /> types can extend this type.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x020000CA RID: 202
	public abstract class LoggerRepositorySkeleton : ILoggerRepository, IFlushable
	{
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x060005E0 RID: 1504 RVA: 0x00011EAC File Offset: 0x000100AC
		// (remove) Token: 0x060005E1 RID: 1505 RVA: 0x00011EE4 File Offset: 0x000100E4
		private event LoggerRepositoryShutdownEventHandler m_shutdownEvent;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x060005E2 RID: 1506 RVA: 0x00011F1C File Offset: 0x0001011C
		// (remove) Token: 0x060005E3 RID: 1507 RVA: 0x00011F54 File Offset: 0x00010154
		private event LoggerRepositoryConfigurationResetEventHandler m_configurationResetEvent;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x060005E4 RID: 1508 RVA: 0x00011F8C File Offset: 0x0001018C
		// (remove) Token: 0x060005E5 RID: 1509 RVA: 0x00011FC4 File Offset: 0x000101C4
		private event LoggerRepositoryConfigurationChangedEventHandler m_configurationChangedEvent;

		/// <summary>
		/// Default Constructor
		/// </summary>
		/// <remarks>
		/// <para>
		/// Initializes the repository with default (empty) properties.
		/// </para>
		/// </remarks>
		// Token: 0x060005E6 RID: 1510 RVA: 0x00011FF9 File Offset: 0x000101F9
		protected LoggerRepositorySkeleton()
			: this(new PropertiesDictionary())
		{
		}

		/// <summary>
		/// Construct the repository using specific properties
		/// </summary>
		/// <param name="properties">the properties to set for this repository</param>
		/// <remarks>
		/// <para>
		/// Initializes the repository with specified properties.
		/// </para>
		/// </remarks>
		// Token: 0x060005E7 RID: 1511 RVA: 0x00012008 File Offset: 0x00010208
		protected LoggerRepositorySkeleton(PropertiesDictionary properties)
		{
			this.m_properties = properties;
			this.m_rendererMap = new RendererMap();
			this.m_pluginMap = new PluginMap(this);
			this.m_levelMap = new LevelMap();
			this.m_configurationMessages = EmptyCollection.Instance;
			this.m_configured = false;
			this.AddBuiltinLevels();
			this.m_threshold = Level.All;
		}

		/// <summary>
		/// The name of the repository
		/// </summary>
		/// <value>
		/// The string name of the repository
		/// </value>
		/// <remarks>
		/// <para>
		/// The name of this repository. The name is
		/// used to store and lookup the repositories 
		/// stored by the <see cref="T:log4net.Core.IRepositorySelector" />.
		/// </para>
		/// </remarks>
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x00012067 File Offset: 0x00010267
		// (set) Token: 0x060005E9 RID: 1513 RVA: 0x0001206F File Offset: 0x0001026F
		public virtual string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		/// <summary>
		/// The threshold for all events in this repository
		/// </summary>
		/// <value>
		/// The threshold for all events in this repository
		/// </value>
		/// <remarks>
		/// <para>
		/// The threshold for all events in this repository
		/// </para>
		/// </remarks>
		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x00012078 File Offset: 0x00010278
		// (set) Token: 0x060005EB RID: 1515 RVA: 0x00012080 File Offset: 0x00010280
		public virtual Level Threshold
		{
			get
			{
				return this.m_threshold;
			}
			set
			{
				if (value != null)
				{
					this.m_threshold = value;
					return;
				}
				LogLog.Warn(LoggerRepositorySkeleton.declaringType, "LoggerRepositorySkeleton: Threshold cannot be set to null. Setting to ALL");
				this.m_threshold = Level.All;
			}
		}

		/// <summary>
		/// RendererMap accesses the object renderer map for this repository.
		/// </summary>
		/// <value>
		/// RendererMap accesses the object renderer map for this repository.
		/// </value>
		/// <remarks>
		/// <para>
		/// RendererMap accesses the object renderer map for this repository.
		/// </para>
		/// <para>
		/// The RendererMap holds a mapping between types and
		/// <see cref="T:log4net.ObjectRenderer.IObjectRenderer" /> objects.
		/// </para>
		/// </remarks>
		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x000120AD File Offset: 0x000102AD
		public virtual RendererMap RendererMap
		{
			get
			{
				return this.m_rendererMap;
			}
		}

		/// <summary>
		/// The plugin map for this repository.
		/// </summary>
		/// <value>
		/// The plugin map for this repository.
		/// </value>
		/// <remarks>
		/// <para>
		/// The plugin map holds the <see cref="T:log4net.Plugin.IPlugin" /> instances
		/// that have been attached to this repository.
		/// </para>
		/// </remarks>
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x000120B5 File Offset: 0x000102B5
		public virtual PluginMap PluginMap
		{
			get
			{
				return this.m_pluginMap;
			}
		}

		/// <summary>
		/// Get the level map for the Repository.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Get the level map for the Repository.
		/// </para>
		/// <para>
		/// The level map defines the mappings between
		/// level names and <see cref="T:log4net.Core.Level" /> objects in
		/// this repository.
		/// </para>
		/// </remarks>
		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x000120BD File Offset: 0x000102BD
		public virtual LevelMap LevelMap
		{
			get
			{
				return this.m_levelMap;
			}
		}

		/// <summary>
		/// Test if logger exists
		/// </summary>
		/// <param name="name">The name of the logger to lookup</param>
		/// <returns>The Logger object with the name specified</returns>
		/// <remarks>
		/// <para>
		/// Check if the named logger exists in the repository. If so return
		/// its reference, otherwise returns <c>null</c>.
		/// </para>
		/// </remarks>
		// Token: 0x060005EF RID: 1519
		public abstract ILogger Exists(string name);

		/// <summary>
		/// Returns all the currently defined loggers in the repository
		/// </summary>
		/// <returns>All the defined loggers</returns>
		/// <remarks>
		/// <para>
		/// Returns all the currently defined loggers in the repository as an Array.
		/// </para>
		/// </remarks>
		// Token: 0x060005F0 RID: 1520
		public abstract ILogger[] GetCurrentLoggers();

		/// <summary>
		/// Return a new logger instance
		/// </summary>
		/// <param name="name">The name of the logger to retrieve</param>
		/// <returns>The logger object with the name specified</returns>
		/// <remarks>
		/// <para>
		/// Return a new logger instance.
		/// </para>
		/// <para>
		/// If a logger of that name already exists, then it will be
		/// returned. Otherwise, a new logger will be instantiated and
		/// then linked with its existing ancestors as well as children.
		/// </para>
		/// </remarks>
		// Token: 0x060005F1 RID: 1521
		public abstract ILogger GetLogger(string name);

		/// <summary>
		/// Shutdown the repository
		/// </summary>
		/// <remarks>
		/// <para>
		/// Shutdown the repository. Can be overridden in a subclass.
		/// This base class implementation notifies the <see cref="E:log4net.Repository.LoggerRepositorySkeleton.ShutdownEvent" />
		/// listeners and all attached plugins of the shutdown event.
		/// </para>
		/// </remarks>
		// Token: 0x060005F2 RID: 1522 RVA: 0x000120C8 File Offset: 0x000102C8
		public virtual void Shutdown()
		{
			foreach (IPlugin plugin in this.PluginMap.AllPlugins)
			{
				plugin.Shutdown();
			}
			this.OnShutdown(null);
		}

		/// <summary>
		/// Reset the repositories configuration to a default state
		/// </summary>
		/// <remarks>
		/// <para>
		/// Reset all values contained in this instance to their
		/// default state.
		/// </para>
		/// <para>
		/// Existing loggers are not removed. They are just reset.
		/// </para>
		/// <para>
		/// This method should be used sparingly and with care as it will
		/// block all logging until it is completed.
		/// </para>
		/// </remarks>
		// Token: 0x060005F3 RID: 1523 RVA: 0x00012128 File Offset: 0x00010328
		public virtual void ResetConfiguration()
		{
			this.m_rendererMap.Clear();
			this.m_levelMap.Clear();
			this.m_configurationMessages = EmptyCollection.Instance;
			this.AddBuiltinLevels();
			this.Configured = false;
			this.OnConfigurationReset(null);
		}

		/// <summary>
		/// Log the logEvent through this repository.
		/// </summary>
		/// <param name="logEvent">the event to log</param>
		/// <remarks>
		/// <para>
		/// This method should not normally be used to log.
		/// The <see cref="T:log4net.ILog" /> interface should be used 
		/// for routine logging. This interface can be obtained
		/// using the <see cref="M:log4net.LogManager.GetLogger(string)" /> method.
		/// </para>
		/// <para>
		/// The <c>logEvent</c> is delivered to the appropriate logger and
		/// that logger is then responsible for logging the event.
		/// </para>
		/// </remarks>
		// Token: 0x060005F4 RID: 1524
		public abstract void Log(LoggingEvent logEvent);

		/// <summary>
		/// Flag indicates if this repository has been configured.
		/// </summary>
		/// <value>
		/// Flag indicates if this repository has been configured.
		/// </value>
		/// <remarks>
		/// <para>
		/// Flag indicates if this repository has been configured.
		/// </para>
		/// </remarks>
		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x0001215F File Offset: 0x0001035F
		// (set) Token: 0x060005F6 RID: 1526 RVA: 0x00012167 File Offset: 0x00010367
		public virtual bool Configured
		{
			get
			{
				return this.m_configured;
			}
			set
			{
				this.m_configured = value;
			}
		}

		/// <summary>
		/// Contains a list of internal messages captures during the 
		/// last configuration.
		/// </summary>
		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x00012170 File Offset: 0x00010370
		// (set) Token: 0x060005F8 RID: 1528 RVA: 0x00012178 File Offset: 0x00010378
		public virtual ICollection ConfigurationMessages
		{
			get
			{
				return this.m_configurationMessages;
			}
			set
			{
				this.m_configurationMessages = value;
			}
		}

		/// <summary>
		/// Event to notify that the repository has been shutdown.
		/// </summary>
		/// <value>
		/// Event to notify that the repository has been shutdown.
		/// </value>
		/// <remarks>
		/// <para>
		/// Event raised when the repository has been shutdown.
		/// </para>
		/// </remarks>
		// Token: 0x1400000C RID: 12
		// (add) Token: 0x060005F9 RID: 1529 RVA: 0x00012181 File Offset: 0x00010381
		// (remove) Token: 0x060005FA RID: 1530 RVA: 0x0001218A File Offset: 0x0001038A
		public event LoggerRepositoryShutdownEventHandler ShutdownEvent
		{
			add
			{
				this.m_shutdownEvent += value;
			}
			remove
			{
				this.m_shutdownEvent -= value;
			}
		}

		/// <summary>
		/// Event to notify that the repository has had its configuration reset.
		/// </summary>
		/// <value>
		/// Event to notify that the repository has had its configuration reset.
		/// </value>
		/// <remarks>
		/// <para>
		/// Event raised when the repository's configuration has been
		/// reset to default.
		/// </para>
		/// </remarks>
		// Token: 0x1400000D RID: 13
		// (add) Token: 0x060005FB RID: 1531 RVA: 0x00012193 File Offset: 0x00010393
		// (remove) Token: 0x060005FC RID: 1532 RVA: 0x0001219C File Offset: 0x0001039C
		public event LoggerRepositoryConfigurationResetEventHandler ConfigurationReset
		{
			add
			{
				this.m_configurationResetEvent += value;
			}
			remove
			{
				this.m_configurationResetEvent -= value;
			}
		}

		/// <summary>
		/// Event to notify that the repository has had its configuration changed.
		/// </summary>
		/// <value>
		/// Event to notify that the repository has had its configuration changed.
		/// </value>
		/// <remarks>
		/// <para>
		/// Event raised when the repository's configuration has been changed.
		/// </para>
		/// </remarks>
		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060005FD RID: 1533 RVA: 0x000121A5 File Offset: 0x000103A5
		// (remove) Token: 0x060005FE RID: 1534 RVA: 0x000121AE File Offset: 0x000103AE
		public event LoggerRepositoryConfigurationChangedEventHandler ConfigurationChanged
		{
			add
			{
				this.m_configurationChangedEvent += value;
			}
			remove
			{
				this.m_configurationChangedEvent -= value;
			}
		}

		/// <summary>
		/// Repository specific properties
		/// </summary>
		/// <value>
		/// Repository specific properties
		/// </value>
		/// <remarks>
		/// These properties can be specified on a repository specific basis
		/// </remarks>
		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x000121B7 File Offset: 0x000103B7
		public PropertiesDictionary Properties
		{
			get
			{
				return this.m_properties;
			}
		}

		/// <summary>
		/// Returns all the Appenders that are configured as an Array.
		/// </summary>
		/// <returns>All the Appenders</returns>
		/// <remarks>
		/// <para>
		/// Returns all the Appenders that are configured as an Array.
		/// </para>
		/// </remarks>
		// Token: 0x06000600 RID: 1536
		public abstract IAppender[] GetAppenders();

		// Token: 0x06000601 RID: 1537 RVA: 0x000121C0 File Offset: 0x000103C0
		private void AddBuiltinLevels()
		{
			this.m_levelMap.Add(Level.Off);
			this.m_levelMap.Add(Level.Emergency);
			this.m_levelMap.Add(Level.Fatal);
			this.m_levelMap.Add(Level.Alert);
			this.m_levelMap.Add(Level.Critical);
			this.m_levelMap.Add(Level.Severe);
			this.m_levelMap.Add(Level.Error);
			this.m_levelMap.Add(Level.Warn);
			this.m_levelMap.Add(Level.Notice);
			this.m_levelMap.Add(Level.Info);
			this.m_levelMap.Add(Level.Debug);
			this.m_levelMap.Add(Level.Fine);
			this.m_levelMap.Add(Level.Trace);
			this.m_levelMap.Add(Level.Finer);
			this.m_levelMap.Add(Level.Verbose);
			this.m_levelMap.Add(Level.Finest);
			this.m_levelMap.Add(Level.All);
		}

		/// <summary>
		/// Adds an object renderer for a specific class. 
		/// </summary>
		/// <param name="typeToRender">The type that will be rendered by the renderer supplied.</param>
		/// <param name="rendererInstance">The object renderer used to render the object.</param>
		/// <remarks>
		/// <para>
		/// Adds an object renderer for a specific class. 
		/// </para>
		/// </remarks>
		// Token: 0x06000602 RID: 1538 RVA: 0x000122DD File Offset: 0x000104DD
		public virtual void AddRenderer(Type typeToRender, IObjectRenderer rendererInstance)
		{
			if (typeToRender == null)
			{
				throw new ArgumentNullException("typeToRender");
			}
			if (rendererInstance == null)
			{
				throw new ArgumentNullException("rendererInstance");
			}
			this.m_rendererMap.Put(typeToRender, rendererInstance);
		}

		/// <summary>
		/// Notify the registered listeners that the repository is shutting down
		/// </summary>
		/// <param name="e">Empty EventArgs</param>
		/// <remarks>
		/// <para>
		/// Notify any listeners that this repository is shutting down.
		/// </para>
		/// </remarks>
		// Token: 0x06000603 RID: 1539 RVA: 0x00012310 File Offset: 0x00010510
		protected virtual void OnShutdown(EventArgs e)
		{
			if (e == null)
			{
				e = EventArgs.Empty;
			}
			LoggerRepositoryShutdownEventHandler shutdownEvent = this.m_shutdownEvent;
			if (shutdownEvent != null)
			{
				shutdownEvent(this, e);
			}
		}

		/// <summary>
		/// Notify the registered listeners that the repository has had its configuration reset
		/// </summary>
		/// <param name="e">Empty EventArgs</param>
		/// <remarks>
		/// <para>
		/// Notify any listeners that this repository's configuration has been reset.
		/// </para>
		/// </remarks>
		// Token: 0x06000604 RID: 1540 RVA: 0x0001233C File Offset: 0x0001053C
		protected virtual void OnConfigurationReset(EventArgs e)
		{
			if (e == null)
			{
				e = EventArgs.Empty;
			}
			LoggerRepositoryConfigurationResetEventHandler configurationResetEvent = this.m_configurationResetEvent;
			if (configurationResetEvent != null)
			{
				configurationResetEvent(this, e);
			}
		}

		/// <summary>
		/// Notify the registered listeners that the repository has had its configuration changed
		/// </summary>
		/// <param name="e">Empty EventArgs</param>
		/// <remarks>
		/// <para>
		/// Notify any listeners that this repository's configuration has changed.
		/// </para>
		/// </remarks>
		// Token: 0x06000605 RID: 1541 RVA: 0x00012368 File Offset: 0x00010568
		protected virtual void OnConfigurationChanged(EventArgs e)
		{
			if (e == null)
			{
				e = EventArgs.Empty;
			}
			LoggerRepositoryConfigurationChangedEventHandler configurationChangedEvent = this.m_configurationChangedEvent;
			if (configurationChangedEvent != null)
			{
				configurationChangedEvent(this, e);
			}
		}

		/// <summary>
		/// Raise a configuration changed event on this repository
		/// </summary>
		/// <param name="e">EventArgs.Empty</param>
		/// <remarks>
		/// <para>
		/// Applications that programmatically change the configuration of the repository should
		/// raise this event notification to notify listeners.
		/// </para>
		/// </remarks>
		// Token: 0x06000606 RID: 1542 RVA: 0x00012391 File Offset: 0x00010591
		public void RaiseConfigurationChanged(EventArgs e)
		{
			this.OnConfigurationChanged(e);
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0001239C File Offset: 0x0001059C
		private static int GetWaitTime(DateTime startTimeUtc, int millisecondsTimeout)
		{
			if (millisecondsTimeout == -1)
			{
				return -1;
			}
			if (millisecondsTimeout == 0)
			{
				return 0;
			}
			int num = (int)(DateTime.UtcNow - startTimeUtc).TotalMilliseconds;
			int num2 = millisecondsTimeout - num;
			if (num2 < 0)
			{
				num2 = 0;
			}
			return num2;
		}

		/// <summary>
		/// Flushes all configured Appenders that implement <see cref="T:log4net.Appender.IFlushable" />.
		/// </summary>
		/// <param name="millisecondsTimeout">The maximum time in milliseconds to wait for logging events from asycnhronous appenders to be flushed,
		/// or <see cref="F:System.Threading.Timeout.Infinite" /> to wait indefinitely.</param>
		/// <returns><c>True</c> if all logging events were flushed successfully, else <c>false</c>.</returns>
		// Token: 0x06000608 RID: 1544 RVA: 0x000123D4 File Offset: 0x000105D4
		public bool Flush(int millisecondsTimeout)
		{
			if (millisecondsTimeout < -1)
			{
				throw new ArgumentOutOfRangeException("millisecondsTimeout", "Timeout must be -1 (Timeout.Infinite) or non-negative");
			}
			bool flag = true;
			DateTime utcNow = DateTime.UtcNow;
			foreach (IAppender appender in this.GetAppenders())
			{
				IFlushable flushable = appender as IFlushable;
				if (flushable != null && appender is BufferingAppenderSkeleton)
				{
					int waitTime = LoggerRepositorySkeleton.GetWaitTime(utcNow, millisecondsTimeout);
					if (!flushable.Flush(waitTime))
					{
						flag = false;
					}
				}
			}
			foreach (IAppender appender2 in this.GetAppenders())
			{
				IFlushable flushable2 = appender2 as IFlushable;
				if (flushable2 != null && !(appender2 is BufferingAppenderSkeleton))
				{
					int waitTime2 = LoggerRepositorySkeleton.GetWaitTime(utcNow, millisecondsTimeout);
					if (!flushable2.Flush(waitTime2))
					{
						flag = false;
					}
				}
			}
			return flag;
		}

		// Token: 0x04000254 RID: 596
		private string m_name;

		// Token: 0x04000255 RID: 597
		private RendererMap m_rendererMap;

		// Token: 0x04000256 RID: 598
		private PluginMap m_pluginMap;

		// Token: 0x04000257 RID: 599
		private LevelMap m_levelMap;

		// Token: 0x04000258 RID: 600
		private Level m_threshold;

		// Token: 0x04000259 RID: 601
		private bool m_configured;

		// Token: 0x0400025A RID: 602
		private ICollection m_configurationMessages;

		// Token: 0x0400025E RID: 606
		private PropertiesDictionary m_properties;

		/// <summary>
		/// The fully qualified type of the LoggerRepositorySkeleton class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x0400025F RID: 607
		private static readonly Type declaringType = typeof(LoggerRepositorySkeleton);
	}
}
