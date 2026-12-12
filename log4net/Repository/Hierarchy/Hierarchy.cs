using System;
using System.Collections;
using System.Xml;
using log4net.Appender;
using log4net.Core;
using log4net.Util;

namespace log4net.Repository.Hierarchy
{
	/// <summary>
	/// Hierarchical organization of loggers
	/// </summary>
	/// <remarks>
	/// <para>
	/// <i>The casual user should not have to deal with this class
	/// directly.</i>
	/// </para>
	/// <para>
	/// This class is specialized in retrieving loggers by name and
	/// also maintaining the logger hierarchy. Implements the 
	/// <see cref="T:log4net.Repository.ILoggerRepository" /> interface.
	/// </para>
	/// <para>
	/// The structure of the logger hierarchy is maintained by the
	/// <see cref="M:GetLogger(string)" /> method. The hierarchy is such that children
	/// link to their parent but parents do not have any references to their
	/// children. Moreover, loggers can be instantiated in any order, in
	/// particular descendant before ancestor.
	/// </para>
	/// <para>
	/// In case a descendant is created before a particular ancestor,
	/// then it creates a provision node for the ancestor and adds itself
	/// to the provision node. Other descendants of the same ancestor add
	/// themselves to the previously created provision node.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x020000CD RID: 205
	public class Hierarchy : LoggerRepositorySkeleton, IBasicRepositoryConfigurator, IXmlRepositoryConfigurator
	{
		/// <summary>
		/// Event used to notify that a logger has been created.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Event raised when a logger is created.
		/// </para>
		/// </remarks>
		// Token: 0x1400000F RID: 15
		// (add) Token: 0x0600060D RID: 1549 RVA: 0x000124A5 File Offset: 0x000106A5
		// (remove) Token: 0x0600060E RID: 1550 RVA: 0x000124AE File Offset: 0x000106AE
		public event LoggerCreationEventHandler LoggerCreatedEvent
		{
			add
			{
				this.m_loggerCreatedEvent += value;
			}
			remove
			{
				this.m_loggerCreatedEvent -= value;
			}
		}

		/// <summary>
		/// Default constructor
		/// </summary>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Repository.Hierarchy.Hierarchy" /> class.
		/// </para>
		/// </remarks>
		// Token: 0x0600060F RID: 1551 RVA: 0x000124B7 File Offset: 0x000106B7
		public Hierarchy()
			: this(new DefaultLoggerFactory())
		{
		}

		/// <summary>
		/// Construct with properties
		/// </summary>
		/// <param name="properties">The properties to pass to this repository.</param>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Repository.Hierarchy.Hierarchy" /> class.
		/// </para>
		/// </remarks>
		// Token: 0x06000610 RID: 1552 RVA: 0x000124C4 File Offset: 0x000106C4
		public Hierarchy(PropertiesDictionary properties)
			: this(properties, new DefaultLoggerFactory())
		{
		}

		/// <summary>
		/// Construct with a logger factory
		/// </summary>
		/// <param name="loggerFactory">The factory to use to create new logger instances.</param>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Repository.Hierarchy.Hierarchy" /> class with 
		/// the specified <see cref="T:log4net.Repository.Hierarchy.ILoggerFactory" />.
		/// </para>
		/// </remarks>
		// Token: 0x06000611 RID: 1553 RVA: 0x000124D2 File Offset: 0x000106D2
		public Hierarchy(ILoggerFactory loggerFactory)
			: this(new PropertiesDictionary(), loggerFactory)
		{
		}

		/// <summary>
		/// Construct with properties and a logger factory
		/// </summary>
		/// <param name="properties">The properties to pass to this repository.</param>
		/// <param name="loggerFactory">The factory to use to create new logger instances.</param>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Repository.Hierarchy.Hierarchy" /> class with 
		/// the specified <see cref="T:log4net.Repository.Hierarchy.ILoggerFactory" />.
		/// </para>
		/// </remarks>
		// Token: 0x06000612 RID: 1554 RVA: 0x000124E0 File Offset: 0x000106E0
		public Hierarchy(PropertiesDictionary properties, ILoggerFactory loggerFactory)
			: base(properties)
		{
			if (loggerFactory == null)
			{
				throw new ArgumentNullException("loggerFactory");
			}
			this.m_defaultFactory = loggerFactory;
			this.m_ht = Hashtable.Synchronized(new Hashtable());
		}

		/// <summary>
		/// Has no appender warning been emitted
		/// </summary>
		/// <remarks>
		/// <para>
		/// Flag to indicate if we have already issued a warning
		/// about not having an appender warning.
		/// </para>
		/// </remarks>
		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0001250E File Offset: 0x0001070E
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x00012516 File Offset: 0x00010716
		public bool EmittedNoAppenderWarning
		{
			get
			{
				return this.m_emittedNoAppenderWarning;
			}
			set
			{
				this.m_emittedNoAppenderWarning = value;
			}
		}

		/// <summary>
		/// Get the root of this hierarchy
		/// </summary>
		/// <remarks>
		/// <para>
		/// Get the root of this hierarchy.
		/// </para>
		/// </remarks>
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x00012520 File Offset: 0x00010720
		public Logger Root
		{
			get
			{
				if (this.m_root == null)
				{
					lock (this)
					{
						if (this.m_root == null)
						{
							Logger logger = this.m_defaultFactory.CreateLogger(this, null);
							logger.Hierarchy = this;
							this.m_root = logger;
						}
					}
				}
				return this.m_root;
			}
		}

		/// <summary>
		/// Gets or sets the default <see cref="T:log4net.Repository.Hierarchy.ILoggerFactory" /> instance.
		/// </summary>
		/// <value>The default <see cref="T:log4net.Repository.Hierarchy.ILoggerFactory" /></value>
		/// <remarks>
		/// <para>
		/// The logger factory is used to create logger instances.
		/// </para>
		/// </remarks>
		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x00012588 File Offset: 0x00010788
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x00012590 File Offset: 0x00010790
		public ILoggerFactory LoggerFactory
		{
			get
			{
				return this.m_defaultFactory;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_defaultFactory = value;
			}
		}

		/// <summary>
		/// Test if a logger exists
		/// </summary>
		/// <param name="name">The name of the logger to lookup</param>
		/// <returns>The Logger object with the name specified</returns>
		/// <remarks>
		/// <para>
		/// Check if the named logger exists in the hierarchy. If so return
		/// its reference, otherwise returns <c>null</c>.
		/// </para>
		/// </remarks>
		// Token: 0x06000618 RID: 1560 RVA: 0x000125A8 File Offset: 0x000107A8
		public override ILogger Exists(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			ILogger logger;
			lock (this.m_ht)
			{
				logger = this.m_ht[new LoggerKey(name)] as Logger;
			}
			return logger;
		}

		/// <summary>
		/// Returns all the currently defined loggers in the hierarchy as an Array
		/// </summary>
		/// <returns>All the defined loggers</returns>
		/// <remarks>
		/// <para>
		/// Returns all the currently defined loggers in the hierarchy as an Array.
		/// The root logger is <b>not</b> included in the returned
		/// enumeration.
		/// </para>
		/// </remarks>
		// Token: 0x06000619 RID: 1561 RVA: 0x00012608 File Offset: 0x00010808
		public override ILogger[] GetCurrentLoggers()
		{
			ILogger[] array;
			lock (this.m_ht)
			{
				ArrayList arrayList = new ArrayList(this.m_ht.Count);
				foreach (object obj in this.m_ht.Values)
				{
					if (obj is Logger)
					{
						arrayList.Add(obj);
					}
				}
				array = (Logger[])arrayList.ToArray(typeof(Logger));
			}
			return array;
		}

		/// <summary>
		/// Return a new logger instance named as the first parameter using
		/// the default factory.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Return a new logger instance named as the first parameter using
		/// the default factory.
		/// </para>
		/// <para>
		/// If a logger of that name already exists, then it will be
		/// returned.  Otherwise, a new logger will be instantiated and
		/// then linked with its existing ancestors as well as children.
		/// </para>
		/// </remarks>
		/// <param name="name">The name of the logger to retrieve</param>
		/// <returns>The logger object with the name specified</returns>
		// Token: 0x0600061A RID: 1562 RVA: 0x000126C4 File Offset: 0x000108C4
		public override ILogger GetLogger(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return this.GetLogger(name, this.m_defaultFactory);
		}

		/// <summary>
		/// Shutting down a hierarchy will <i>safely</i> close and remove
		/// all appenders in all loggers including the root logger.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Shutting down a hierarchy will <i>safely</i> close and remove
		/// all appenders in all loggers including the root logger.
		/// </para>
		/// <para>
		/// Some appenders need to be closed before the
		/// application exists. Otherwise, pending logging events might be
		/// lost.
		/// </para>
		/// <para>
		/// The <c>Shutdown</c> method is careful to close nested
		/// appenders before closing regular appenders. This is allows
		/// configurations where a regular appender is attached to a logger
		/// and again to a nested appender.
		/// </para>
		/// </remarks>
		// Token: 0x0600061B RID: 1563 RVA: 0x000126E4 File Offset: 0x000108E4
		public override void Shutdown()
		{
			LogLog.Debug(Hierarchy.declaringType, "Shutdown called on Hierarchy [" + this.Name + "]");
			this.Root.CloseNestedAppenders();
			lock (this.m_ht)
			{
				ILogger[] currentLoggers = this.GetCurrentLoggers();
				foreach (Logger logger in currentLoggers)
				{
					logger.CloseNestedAppenders();
				}
				this.Root.RemoveAllAppenders();
				foreach (Logger logger2 in currentLoggers)
				{
					logger2.RemoveAllAppenders();
				}
			}
			base.Shutdown();
		}

		/// <summary>
		/// Reset all values contained in this hierarchy instance to their default.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Reset all values contained in this hierarchy instance to their
		/// default.  This removes all appenders from all loggers, sets
		/// the level of all non-root loggers to <c>null</c>,
		/// sets their additivity flag to <c>true</c> and sets the level
		/// of the root logger to <see cref="F:log4net.Core.Level.Debug" />. Moreover,
		/// message disabling is set its default "off" value.
		/// </para>
		/// <para>
		/// Existing loggers are not removed. They are just reset.
		/// </para>
		/// <para>
		/// This method should be used sparingly and with care as it will
		/// block all logging until it is completed.
		/// </para>
		/// </remarks>
		// Token: 0x0600061C RID: 1564 RVA: 0x000127B0 File Offset: 0x000109B0
		public override void ResetConfiguration()
		{
			this.Root.Level = this.LevelMap.LookupWithDefault(Level.Debug);
			this.Threshold = this.LevelMap.LookupWithDefault(Level.All);
			lock (this.m_ht)
			{
				this.Shutdown();
				foreach (Logger logger in this.GetCurrentLoggers())
				{
					logger.Level = null;
					logger.Additivity = true;
				}
			}
			base.ResetConfiguration();
			this.OnConfigurationChanged(null);
		}

		/// <summary>
		/// Log the logEvent through this hierarchy.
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
		// Token: 0x0600061D RID: 1565 RVA: 0x00012860 File Offset: 0x00010A60
		public override void Log(LoggingEvent logEvent)
		{
			if (logEvent == null)
			{
				throw new ArgumentNullException("logEvent");
			}
			this.GetLogger(logEvent.LoggerName, this.m_defaultFactory).Log(logEvent);
		}

		/// <summary>
		/// Returns all the Appenders that are currently configured
		/// </summary>
		/// <returns>An array containing all the currently configured appenders</returns>
		/// <remarks>
		/// <para>
		/// Returns all the <see cref="T:log4net.Appender.IAppender" /> instances that are currently configured.
		/// All the loggers are searched for appenders. The appenders may also be containers
		/// for appenders and these are also searched for additional loggers.
		/// </para>
		/// <para>
		/// The list returned is unordered but does not contain duplicates.
		/// </para>
		/// </remarks>
		// Token: 0x0600061E RID: 1566 RVA: 0x00012888 File Offset: 0x00010A88
		public override IAppender[] GetAppenders()
		{
			ArrayList arrayList = new ArrayList();
			Hierarchy.CollectAppenders(arrayList, this.Root);
			foreach (Logger logger in this.GetCurrentLoggers())
			{
				Hierarchy.CollectAppenders(arrayList, logger);
			}
			return (IAppender[])arrayList.ToArray(typeof(IAppender));
		}

		/// <summary>
		/// Collect the appenders from an <see cref="T:log4net.Core.IAppenderAttachable" />.
		/// The appender may also be a container.
		/// </summary>
		/// <param name="appenderList"></param>
		/// <param name="appender"></param>
		// Token: 0x0600061F RID: 1567 RVA: 0x000128E4 File Offset: 0x00010AE4
		private static void CollectAppender(ArrayList appenderList, IAppender appender)
		{
			if (!appenderList.Contains(appender))
			{
				appenderList.Add(appender);
				IAppenderAttachable appenderAttachable = appender as IAppenderAttachable;
				if (appenderAttachable != null)
				{
					Hierarchy.CollectAppenders(appenderList, appenderAttachable);
				}
			}
		}

		/// <summary>
		/// Collect the appenders from an <see cref="T:log4net.Core.IAppenderAttachable" /> container
		/// </summary>
		/// <param name="appenderList"></param>
		/// <param name="container"></param>
		// Token: 0x06000620 RID: 1568 RVA: 0x00012914 File Offset: 0x00010B14
		private static void CollectAppenders(ArrayList appenderList, IAppenderAttachable container)
		{
			foreach (IAppender appender in container.Appenders)
			{
				Hierarchy.CollectAppender(appenderList, appender);
			}
		}

		/// <summary>
		/// Initialize the log4net system using the specified appender
		/// </summary>
		/// <param name="appender">the appender to use to log all logging events</param>
		// Token: 0x06000621 RID: 1569 RVA: 0x00012968 File Offset: 0x00010B68
		void IBasicRepositoryConfigurator.Configure(IAppender appender)
		{
			this.BasicRepositoryConfigure(new IAppender[] { appender });
		}

		/// <summary>
		/// Initialize the log4net system using the specified appenders
		/// </summary>
		/// <param name="appenders">the appenders to use to log all logging events</param>
		// Token: 0x06000622 RID: 1570 RVA: 0x00012987 File Offset: 0x00010B87
		void IBasicRepositoryConfigurator.Configure(params IAppender[] appenders)
		{
			this.BasicRepositoryConfigure(appenders);
		}

		/// <summary>
		/// Initialize the log4net system using the specified appenders
		/// </summary>
		/// <param name="appenders">the appenders to use to log all logging events</param>
		/// <remarks>
		/// <para>
		/// This method provides the same functionality as the 
		/// <see cref="M:IBasicRepositoryConfigurator.Configure(IAppender)" /> method implemented
		/// on this object, but it is protected and therefore can be called by subclasses.
		/// </para>
		/// </remarks>
		// Token: 0x06000623 RID: 1571 RVA: 0x00012990 File Offset: 0x00010B90
		protected void BasicRepositoryConfigure(params IAppender[] appenders)
		{
			ArrayList arrayList = new ArrayList();
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				foreach (IAppender appender in appenders)
				{
					this.Root.AddAppender(appender);
				}
			}
			this.Configured = true;
			this.ConfigurationMessages = arrayList;
			this.OnConfigurationChanged(new ConfigurationChangedEventArgs(arrayList));
		}

		/// <summary>
		/// Initialize the log4net system using the specified config
		/// </summary>
		/// <param name="element">the element containing the root of the config</param>
		// Token: 0x06000624 RID: 1572 RVA: 0x00012A08 File Offset: 0x00010C08
		void IXmlRepositoryConfigurator.Configure(XmlElement element)
		{
			this.XmlRepositoryConfigure(element);
		}

		/// <summary>
		/// Initialize the log4net system using the specified config
		/// </summary>
		/// <param name="element">the element containing the root of the config</param>
		/// <remarks>
		/// <para>
		/// This method provides the same functionality as the 
		/// <see cref="M:IBasicRepositoryConfigurator.Configure(IAppender)" /> method implemented
		/// on this object, but it is protected and therefore can be called by subclasses.
		/// </para>
		/// </remarks>
		// Token: 0x06000625 RID: 1573 RVA: 0x00012A14 File Offset: 0x00010C14
		protected void XmlRepositoryConfigure(XmlElement element)
		{
			ArrayList arrayList = new ArrayList();
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlHierarchyConfigurator xmlHierarchyConfigurator = new XmlHierarchyConfigurator(this);
				xmlHierarchyConfigurator.Configure(element);
			}
			this.Configured = true;
			this.ConfigurationMessages = arrayList;
			this.OnConfigurationChanged(new ConfigurationChangedEventArgs(arrayList));
		}

		/// <summary>
		/// Test if this hierarchy is disabled for the specified <see cref="T:log4net.Core.Level" />.
		/// </summary>
		/// <param name="level">The level to check against.</param>
		/// <returns>
		/// <c>true</c> if the repository is disabled for the level argument, <c>false</c> otherwise.
		/// </returns>
		/// <remarks>
		/// <para>
		/// If this hierarchy has not been configured then this method will
		/// always return <c>true</c>.
		/// </para>
		/// <para>
		/// This method will return <c>true</c> if this repository is
		/// disabled for <c>level</c> object passed as parameter and
		/// <c>false</c> otherwise.
		/// </para>
		/// <para>
		/// See also the <see cref="P:log4net.Repository.ILoggerRepository.Threshold" /> property.
		/// </para>
		/// </remarks>
		// Token: 0x06000626 RID: 1574 RVA: 0x00012A74 File Offset: 0x00010C74
		public bool IsDisabled(Level level)
		{
			if (level == null)
			{
				throw new ArgumentNullException("level");
			}
			return !this.Configured || this.Threshold > level;
		}

		/// <summary>
		/// Clear all logger definitions from the internal hashtable
		/// </summary>
		/// <remarks>
		/// <para>
		/// This call will clear all logger definitions from the internal
		/// hashtable. Invoking this method will irrevocably mess up the
		/// logger hierarchy.
		/// </para>
		/// <para>
		/// You should <b>really</b> know what you are doing before
		/// invoking this method.
		/// </para>
		/// </remarks>
		// Token: 0x06000627 RID: 1575 RVA: 0x00012A9C File Offset: 0x00010C9C
		public void Clear()
		{
			lock (this.m_ht)
			{
				this.m_ht.Clear();
			}
		}

		/// <summary>
		/// Return a new logger instance named as the first parameter using
		/// <paramref name="factory" />.
		/// </summary>
		/// <param name="name">The name of the logger to retrieve</param>
		/// <param name="factory">The factory that will make the new logger instance</param>
		/// <returns>The logger object with the name specified</returns>
		/// <remarks>
		/// <para>
		/// If a logger of that name already exists, then it will be
		/// returned. Otherwise, a new logger will be instantiated by the
		/// <paramref name="factory" /> parameter and linked with its existing
		/// ancestors as well as children.
		/// </para>
		/// </remarks>
		// Token: 0x06000628 RID: 1576 RVA: 0x00012AE4 File Offset: 0x00010CE4
		public Logger GetLogger(string name, ILoggerFactory factory)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (factory == null)
			{
				throw new ArgumentNullException("factory");
			}
			LoggerKey loggerKey = new LoggerKey(name);
			Logger logger2;
			lock (this.m_ht)
			{
				object obj = this.m_ht[loggerKey];
				if (obj == null)
				{
					Logger logger = factory.CreateLogger(this, name);
					logger.Hierarchy = this;
					this.m_ht[loggerKey] = logger;
					this.UpdateParents(logger);
					this.OnLoggerCreationEvent(logger);
					logger2 = logger;
				}
				else
				{
					Logger logger3 = obj as Logger;
					if (logger3 != null)
					{
						logger2 = logger3;
					}
					else
					{
						ProvisionNode provisionNode = obj as ProvisionNode;
						if (provisionNode != null)
						{
							Logger logger = factory.CreateLogger(this, name);
							logger.Hierarchy = this;
							this.m_ht[loggerKey] = logger;
							Hierarchy.UpdateChildren(provisionNode, logger);
							this.UpdateParents(logger);
							this.OnLoggerCreationEvent(logger);
							logger2 = logger;
						}
						else
						{
							logger2 = null;
						}
					}
				}
			}
			return logger2;
		}

		/// <summary>
		/// Sends a logger creation event to all registered listeners
		/// </summary>
		/// <param name="logger">The newly created logger</param>
		/// <remarks>
		/// Raises the logger creation event.
		/// </remarks>
		// Token: 0x06000629 RID: 1577 RVA: 0x00012BE0 File Offset: 0x00010DE0
		protected virtual void OnLoggerCreationEvent(Logger logger)
		{
			LoggerCreationEventHandler loggerCreatedEvent = this.m_loggerCreatedEvent;
			if (loggerCreatedEvent != null)
			{
				loggerCreatedEvent(this, new LoggerCreationEventArgs(logger));
			}
		}

		/// <summary>
		/// Updates all the parents of the specified logger
		/// </summary>
		/// <param name="log">The logger to update the parents for</param>
		/// <remarks>
		/// <para>
		/// This method loops through all the <i>potential</i> parents of
		/// <paramref name="log" />. There 3 possible cases:
		/// </para>
		/// <list type="number">
		/// 	<item>
		/// 		<term>No entry for the potential parent of <paramref name="log" /> exists</term>
		/// 		<description>
		/// 		We create a ProvisionNode for this potential 
		/// 		parent and insert <paramref name="log" /> in that provision node.
		/// 		</description>
		/// 	</item>
		/// 	<item>
		/// 		<term>The entry is of type Logger for the potential parent.</term>
		/// 		<description>
		/// 		The entry is <paramref name="log" />'s nearest existing parent. We 
		/// 		update <paramref name="log" />'s parent field with this entry. We also break from 
		/// 		he loop because updating our parent's parent is our parent's 
		/// 		responsibility.
		/// 		</description>
		/// 	</item>
		/// 	<item>
		/// 		<term>The entry is of type ProvisionNode for this potential parent.</term>
		/// 		<description>
		/// 		We add <paramref name="log" /> to the list of children for this 
		/// 		potential parent.
		/// 		</description>
		/// 	</item>
		/// </list>
		/// </remarks>
		// Token: 0x0600062A RID: 1578 RVA: 0x00012C04 File Offset: 0x00010E04
		private void UpdateParents(Logger log)
		{
			string name = log.Name;
			int length = name.Length;
			bool flag = false;
			for (int i = name.LastIndexOf('.', length - 1); i >= 0; i = name.LastIndexOf('.', i - 1))
			{
				string text = name.Substring(0, i);
				LoggerKey loggerKey = new LoggerKey(text);
				object obj = this.m_ht[loggerKey];
				if (obj == null)
				{
					ProvisionNode provisionNode = new ProvisionNode(log);
					this.m_ht[loggerKey] = provisionNode;
				}
				else
				{
					Logger logger = obj as Logger;
					if (logger != null)
					{
						flag = true;
						log.Parent = logger;
						break;
					}
					ProvisionNode provisionNode2 = obj as ProvisionNode;
					if (provisionNode2 != null)
					{
						provisionNode2.Add(log);
					}
					else
					{
						LogLog.Error(Hierarchy.declaringType, "Unexpected object type [" + obj.GetType() + "] in ht.", new LogException());
					}
				}
				if (i == 0)
				{
					break;
				}
			}
			if (!flag)
			{
				log.Parent = this.Root;
			}
		}

		/// <summary>
		/// Replace a <see cref="T:log4net.Repository.Hierarchy.ProvisionNode" /> with a <see cref="T:log4net.Repository.Hierarchy.Logger" /> in the hierarchy.
		/// </summary>
		/// <param name="pn"></param>
		/// <param name="log"></param>
		/// <remarks>
		/// <para>
		/// We update the links for all the children that placed themselves
		/// in the provision node 'pn'. The second argument 'log' is a
		/// reference for the newly created Logger, parent of all the
		/// children in 'pn'.
		/// </para>
		/// <para>
		/// We loop on all the children 'c' in 'pn'.
		/// </para>
		/// <para>
		/// If the child 'c' has been already linked to a child of
		/// 'log' then there is no need to update 'c'.
		/// </para>
		/// <para>
		/// Otherwise, we set log's parent field to c's parent and set
		/// c's parent field to log.
		/// </para>
		/// </remarks>
		// Token: 0x0600062B RID: 1579 RVA: 0x00012CEC File Offset: 0x00010EEC
		private static void UpdateChildren(ProvisionNode pn, Logger log)
		{
			for (int i = 0; i < pn.Count; i++)
			{
				Logger logger = (Logger)pn[i];
				if (!logger.Parent.Name.StartsWith(log.Name))
				{
					log.Parent = logger.Parent;
					logger.Parent = log;
				}
			}
		}

		/// <summary>
		/// Define or redefine a Level using the values in the <see cref="T:log4net.Repository.Hierarchy.Hierarchy.LevelEntry" /> argument
		/// </summary>
		/// <param name="levelEntry">the level values</param>
		/// <remarks>
		/// <para>
		/// Define or redefine a Level using the values in the <see cref="T:log4net.Repository.Hierarchy.Hierarchy.LevelEntry" /> argument
		/// </para>
		/// <para>
		/// Supports setting levels via the configuration file.
		/// </para>
		/// </remarks>
		// Token: 0x0600062C RID: 1580 RVA: 0x00012D44 File Offset: 0x00010F44
		internal void AddLevel(Hierarchy.LevelEntry levelEntry)
		{
			if (levelEntry == null)
			{
				throw new ArgumentNullException("levelEntry");
			}
			if (levelEntry.Name == null)
			{
				throw new ArgumentNullException("levelEntry.Name");
			}
			if (levelEntry.Value == -1)
			{
				Level level = this.LevelMap[levelEntry.Name];
				if (level == null)
				{
					throw new InvalidOperationException("Cannot redefine level [" + levelEntry.Name + "] because it is not defined in the LevelMap. To define the level supply the level value.");
				}
				levelEntry.Value = level.Value;
			}
			this.LevelMap.Add(levelEntry.Name, levelEntry.Value, levelEntry.DisplayName);
		}

		/// <summary>
		/// Set a Property using the values in the <see cref="T:log4net.Repository.Hierarchy.Hierarchy.LevelEntry" /> argument
		/// </summary>
		/// <param name="propertyEntry">the property value</param>
		/// <remarks>
		/// <para>
		/// Set a Property using the values in the <see cref="T:log4net.Repository.Hierarchy.Hierarchy.LevelEntry" /> argument.
		/// </para>
		/// <para>
		/// Supports setting property values via the configuration file.
		/// </para>
		/// </remarks>
		// Token: 0x0600062D RID: 1581 RVA: 0x00012DDA File Offset: 0x00010FDA
		internal void AddProperty(PropertyEntry propertyEntry)
		{
			if (propertyEntry == null)
			{
				throw new ArgumentNullException("propertyEntry");
			}
			if (propertyEntry.Key == null)
			{
				throw new ArgumentNullException("propertyEntry.Key");
			}
			base.Properties[propertyEntry.Key] = propertyEntry.Value;
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x0600062E RID: 1582 RVA: 0x00012E14 File Offset: 0x00011014
		// (remove) Token: 0x0600062F RID: 1583 RVA: 0x00012E4C File Offset: 0x0001104C
		private event LoggerCreationEventHandler m_loggerCreatedEvent;

		// Token: 0x04000260 RID: 608
		private ILoggerFactory m_defaultFactory;

		// Token: 0x04000261 RID: 609
		private Hashtable m_ht;

		// Token: 0x04000262 RID: 610
		private Logger m_root;

		// Token: 0x04000263 RID: 611
		private bool m_emittedNoAppenderWarning;

		/// <summary>
		/// The fully qualified type of the Hierarchy class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x04000265 RID: 613
		private static readonly Type declaringType = typeof(Hierarchy);

		/// <summary>
		/// A class to hold the value, name and display name for a level
		/// </summary>
		/// <remarks>
		/// <para>
		/// A class to hold the value, name and display name for a level
		/// </para>
		/// </remarks>
		// Token: 0x020000CE RID: 206
		internal class LevelEntry
		{
			/// <summary>
			/// Value of the level
			/// </summary>
			/// <remarks>
			/// <para>
			/// If the value is not set (defaults to -1) the value will be looked
			/// up for the current level with the same name.
			/// </para>
			/// </remarks>
			// Token: 0x17000154 RID: 340
			// (get) Token: 0x06000631 RID: 1585 RVA: 0x00012E92 File Offset: 0x00011092
			// (set) Token: 0x06000632 RID: 1586 RVA: 0x00012E9A File Offset: 0x0001109A
			public int Value
			{
				get
				{
					return this.m_levelValue;
				}
				set
				{
					this.m_levelValue = value;
				}
			}

			/// <summary>
			/// Name of the level
			/// </summary>
			/// <value>
			/// The name of the level
			/// </value>
			/// <remarks>
			/// <para>
			/// The name of the level.
			/// </para>
			/// </remarks>
			// Token: 0x17000155 RID: 341
			// (get) Token: 0x06000633 RID: 1587 RVA: 0x00012EA3 File Offset: 0x000110A3
			// (set) Token: 0x06000634 RID: 1588 RVA: 0x00012EAB File Offset: 0x000110AB
			public string Name
			{
				get
				{
					return this.m_levelName;
				}
				set
				{
					this.m_levelName = value;
				}
			}

			/// <summary>
			/// Display name for the level
			/// </summary>
			/// <value>
			/// The display name of the level
			/// </value>
			/// <remarks>
			/// <para>
			/// The display name of the level.
			/// </para>
			/// </remarks>
			// Token: 0x17000156 RID: 342
			// (get) Token: 0x06000635 RID: 1589 RVA: 0x00012EB4 File Offset: 0x000110B4
			// (set) Token: 0x06000636 RID: 1590 RVA: 0x00012EBC File Offset: 0x000110BC
			public string DisplayName
			{
				get
				{
					return this.m_levelDisplayName;
				}
				set
				{
					this.m_levelDisplayName = value;
				}
			}

			/// <summary>
			/// Override <c>Object.ToString</c> to return sensible debug info
			/// </summary>
			/// <returns>string info about this object</returns>
			// Token: 0x06000637 RID: 1591 RVA: 0x00012EC8 File Offset: 0x000110C8
			public override string ToString()
			{
				return string.Concat(new object[] { "LevelEntry(Value=", this.m_levelValue, ", Name=", this.m_levelName, ", DisplayName=", this.m_levelDisplayName, ")" });
			}

			// Token: 0x04000266 RID: 614
			private int m_levelValue = -1;

			// Token: 0x04000267 RID: 615
			private string m_levelName;

			// Token: 0x04000268 RID: 616
			private string m_levelDisplayName;
		}
	}
}
