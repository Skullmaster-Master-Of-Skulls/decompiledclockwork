using System;
using System.Security;
using log4net.Appender;
using log4net.Core;
using log4net.Util;

namespace log4net.Repository.Hierarchy
{
	/// <summary>
	/// Implementation of <see cref="T:log4net.Core.ILogger" /> used by <see cref="P:log4net.Repository.Hierarchy.Logger.Hierarchy" />
	/// </summary>
	/// <remarks>
	/// <para>
	/// Internal class used to provide implementation of <see cref="T:log4net.Core.ILogger" />
	/// interface. Applications should use <see cref="T:log4net.LogManager" /> to get
	/// logger instances.
	/// </para>
	/// <para>
	/// This is one of the central classes in the log4net implementation. One of the
	/// distinctive features of log4net are hierarchical loggers and their
	/// evaluation. The <see cref="P:log4net.Repository.Hierarchy.Logger.Hierarchy" /> organizes the <see cref="T:log4net.Repository.Hierarchy.Logger" />
	/// instances into a rooted tree hierarchy.
	/// </para>
	/// <para>
	/// The <see cref="T:log4net.Repository.Hierarchy.Logger" /> class is abstract. Only concrete subclasses of
	/// <see cref="T:log4net.Repository.Hierarchy.Logger" /> can be created. The <see cref="T:log4net.Repository.Hierarchy.ILoggerFactory" />
	/// is used to create instances of this type for the <see cref="P:log4net.Repository.Hierarchy.Logger.Hierarchy" />.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	/// <author>Aspi Havewala</author>
	/// <author>Douglas de la Torre</author>
	// Token: 0x020000C5 RID: 197
	public abstract class Logger : IAppenderAttachable, ILogger
	{
		/// <summary>
		/// This constructor created a new <see cref="T:log4net.Repository.Hierarchy.Logger" /> instance and
		/// sets its name.
		/// </summary>
		/// <param name="name">The name of the <see cref="T:log4net.Repository.Hierarchy.Logger" />.</param>
		/// <remarks>
		/// <para>
		/// This constructor is protected and designed to be used by
		/// a subclass that is not abstract.
		/// </para>
		/// <para>
		/// Loggers are constructed by <see cref="T:log4net.Repository.Hierarchy.ILoggerFactory" /> 
		/// objects. See <see cref="T:log4net.Repository.Hierarchy.DefaultLoggerFactory" /> for the default
		/// logger creator.
		/// </para>
		/// </remarks>
		// Token: 0x060005A5 RID: 1445 RVA: 0x00011887 File Offset: 0x0000FA87
		protected Logger(string name)
		{
			this.m_name = string.Intern(name);
		}

		/// <summary>
		/// Gets or sets the parent logger in the hierarchy.
		/// </summary>
		/// <value>
		/// The parent logger in the hierarchy.
		/// </value>
		/// <remarks>
		/// <para>
		/// Part of the Composite pattern that makes the hierarchy.
		/// The hierarchy is parent linked rather than child linked.
		/// </para>
		/// </remarks>
		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x000118AD File Offset: 0x0000FAAD
		// (set) Token: 0x060005A7 RID: 1447 RVA: 0x000118B5 File Offset: 0x0000FAB5
		public virtual Logger Parent
		{
			get
			{
				return this.m_parent;
			}
			set
			{
				this.m_parent = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating if child loggers inherit their parent's appenders.
		/// </summary>
		/// <value>
		/// <c>true</c> if child loggers inherit their parent's appenders.
		/// </value>
		/// <remarks>
		/// <para>
		/// Additivity is set to <c>true</c> by default, that is children inherit
		/// the appenders of their ancestors by default. If this variable is
		/// set to <c>false</c> then the appenders found in the
		/// ancestors of this logger are not used. However, the children
		/// of this logger will inherit its appenders, unless the children
		/// have their additivity flag set to <c>false</c> too. See
		/// the user manual for more details.
		/// </para>
		/// </remarks>
		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x000118BE File Offset: 0x0000FABE
		// (set) Token: 0x060005A9 RID: 1449 RVA: 0x000118C6 File Offset: 0x0000FAC6
		public virtual bool Additivity
		{
			get
			{
				return this.m_additive;
			}
			set
			{
				this.m_additive = value;
			}
		}

		/// <summary>
		/// Gets the effective level for this logger.
		/// </summary>
		/// <returns>The nearest level in the logger hierarchy.</returns>
		/// <remarks>
		/// <para>
		/// Starting from this logger, searches the logger hierarchy for a
		/// non-null level and returns it. Otherwise, returns the level of the
		/// root logger.
		/// </para>
		/// <para>The Logger class is designed so that this method executes as
		/// quickly as possible.</para>
		/// </remarks>
		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x000118D0 File Offset: 0x0000FAD0
		public virtual Level EffectiveLevel
		{
			get
			{
				for (Logger logger = this; logger != null; logger = logger.m_parent)
				{
					Level level = logger.m_level;
					if (level != null)
					{
						return level;
					}
				}
				return null;
			}
		}

		/// <summary>
		/// Gets or sets the <see cref="P:log4net.Repository.Hierarchy.Logger.Hierarchy" /> where this 
		/// <c>Logger</c> instance is attached to.
		/// </summary>
		/// <value>The hierarchy that this logger belongs to.</value>
		/// <remarks>
		/// <para>
		/// This logger must be attached to a single <see cref="P:log4net.Repository.Hierarchy.Logger.Hierarchy" />.
		/// </para>
		/// </remarks>
		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x000118F8 File Offset: 0x0000FAF8
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x00011900 File Offset: 0x0000FB00
		public virtual Hierarchy Hierarchy
		{
			get
			{
				return this.m_hierarchy;
			}
			set
			{
				this.m_hierarchy = value;
			}
		}

		/// <summary>
		/// Gets or sets the assigned <see cref="P:log4net.Repository.Hierarchy.Logger.Level" />, if any, for this Logger.  
		/// </summary>
		/// <value>
		/// The <see cref="P:log4net.Repository.Hierarchy.Logger.Level" /> of this logger.
		/// </value>
		/// <remarks>
		/// <para>
		/// The assigned <see cref="P:log4net.Repository.Hierarchy.Logger.Level" /> can be <c>null</c>.
		/// </para>
		/// </remarks>
		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x00011909 File Offset: 0x0000FB09
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x00011911 File Offset: 0x0000FB11
		public virtual Level Level
		{
			get
			{
				return this.m_level;
			}
			set
			{
				this.m_level = value;
			}
		}

		/// <summary>
		/// Add <paramref name="newAppender" /> to the list of appenders of this
		/// Logger instance.
		/// </summary>
		/// <param name="newAppender">An appender to add to this logger</param>
		/// <remarks>
		/// <para>
		/// Add <paramref name="newAppender" /> to the list of appenders of this
		/// Logger instance.
		/// </para>
		/// <para>
		/// If <paramref name="newAppender" /> is already in the list of
		/// appenders, then it won't be added again.
		/// </para>
		/// </remarks>
		// Token: 0x060005AF RID: 1455 RVA: 0x0001191C File Offset: 0x0000FB1C
		public virtual void AddAppender(IAppender newAppender)
		{
			if (newAppender == null)
			{
				throw new ArgumentNullException("newAppender");
			}
			this.m_appenderLock.AcquireWriterLock();
			try
			{
				if (this.m_appenderAttachedImpl == null)
				{
					this.m_appenderAttachedImpl = new AppenderAttachedImpl();
				}
				this.m_appenderAttachedImpl.AddAppender(newAppender);
			}
			finally
			{
				this.m_appenderLock.ReleaseWriterLock();
			}
		}

		/// <summary>
		/// Get the appenders contained in this logger as an 
		/// <see cref="T:System.Collections.ICollection" />.
		/// </summary>
		/// <returns>A collection of the appenders in this logger</returns>
		/// <remarks>
		/// <para>
		/// Get the appenders contained in this logger as an 
		/// <see cref="T:System.Collections.ICollection" />. If no appenders 
		/// can be found, then a <see cref="T:log4net.Util.EmptyCollection" /> is returned.
		/// </para>
		/// </remarks>
		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x00011980 File Offset: 0x0000FB80
		public virtual AppenderCollection Appenders
		{
			get
			{
				this.m_appenderLock.AcquireReaderLock();
				AppenderCollection appenderCollection;
				try
				{
					if (this.m_appenderAttachedImpl == null)
					{
						appenderCollection = AppenderCollection.EmptyCollection;
					}
					else
					{
						appenderCollection = this.m_appenderAttachedImpl.Appenders;
					}
				}
				finally
				{
					this.m_appenderLock.ReleaseReaderLock();
				}
				return appenderCollection;
			}
		}

		/// <summary>
		/// Look for the appender named as <c>name</c>
		/// </summary>
		/// <param name="name">The name of the appender to lookup</param>
		/// <returns>The appender with the name specified, or <c>null</c>.</returns>
		/// <remarks>
		/// <para>
		/// Returns the named appender, or null if the appender is not found.
		/// </para>
		/// </remarks>
		// Token: 0x060005B1 RID: 1457 RVA: 0x000119D4 File Offset: 0x0000FBD4
		public virtual IAppender GetAppender(string name)
		{
			this.m_appenderLock.AcquireReaderLock();
			IAppender appender;
			try
			{
				if (this.m_appenderAttachedImpl == null || name == null)
				{
					appender = null;
				}
				else
				{
					appender = this.m_appenderAttachedImpl.GetAppender(name);
				}
			}
			finally
			{
				this.m_appenderLock.ReleaseReaderLock();
			}
			return appender;
		}

		/// <summary>
		/// Remove all previously added appenders from this Logger instance.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Remove all previously added appenders from this Logger instance.
		/// </para>
		/// <para>
		/// This is useful when re-reading configuration information.
		/// </para>
		/// </remarks>
		// Token: 0x060005B2 RID: 1458 RVA: 0x00011A28 File Offset: 0x0000FC28
		public virtual void RemoveAllAppenders()
		{
			this.m_appenderLock.AcquireWriterLock();
			try
			{
				if (this.m_appenderAttachedImpl != null)
				{
					this.m_appenderAttachedImpl.RemoveAllAppenders();
					this.m_appenderAttachedImpl = null;
				}
			}
			finally
			{
				this.m_appenderLock.ReleaseWriterLock();
			}
		}

		/// <summary>
		/// Remove the appender passed as parameter form the list of appenders.
		/// </summary>
		/// <param name="appender">The appender to remove</param>
		/// <returns>The appender removed from the list</returns>
		/// <remarks>
		/// <para>
		/// Remove the appender passed as parameter form the list of appenders.
		/// The appender removed is not closed.
		/// If you are discarding the appender you must call
		/// <see cref="M:log4net.Appender.IAppender.Close" /> on the appender removed.
		/// </para>
		/// </remarks>
		// Token: 0x060005B3 RID: 1459 RVA: 0x00011A78 File Offset: 0x0000FC78
		public virtual IAppender RemoveAppender(IAppender appender)
		{
			this.m_appenderLock.AcquireWriterLock();
			try
			{
				if (appender != null && this.m_appenderAttachedImpl != null)
				{
					return this.m_appenderAttachedImpl.RemoveAppender(appender);
				}
			}
			finally
			{
				this.m_appenderLock.ReleaseWriterLock();
			}
			return null;
		}

		/// <summary>
		/// Remove the appender passed as parameter form the list of appenders.
		/// </summary>
		/// <param name="name">The name of the appender to remove</param>
		/// <returns>The appender removed from the list</returns>
		/// <remarks>
		/// <para>
		/// Remove the named appender passed as parameter form the list of appenders.
		/// The appender removed is not closed.
		/// If you are discarding the appender you must call
		/// <see cref="M:log4net.Appender.IAppender.Close" /> on the appender removed.
		/// </para>
		/// </remarks>
		// Token: 0x060005B4 RID: 1460 RVA: 0x00011ACC File Offset: 0x0000FCCC
		public virtual IAppender RemoveAppender(string name)
		{
			this.m_appenderLock.AcquireWriterLock();
			try
			{
				if (name != null && this.m_appenderAttachedImpl != null)
				{
					return this.m_appenderAttachedImpl.RemoveAppender(name);
				}
			}
			finally
			{
				this.m_appenderLock.ReleaseWriterLock();
			}
			return null;
		}

		/// <summary>
		/// Gets the logger name.
		/// </summary>
		/// <value>
		/// The name of the logger.
		/// </value>
		/// <remarks>
		/// <para>
		/// The name of this logger
		/// </para>
		/// </remarks>
		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x00011B20 File Offset: 0x0000FD20
		public virtual string Name
		{
			get
			{
				return this.m_name;
			}
		}

		/// <summary>
		/// This generic form is intended to be used by wrappers.
		/// </summary>
		/// <param name="callerStackBoundaryDeclaringType">The declaring type of the method that is
		/// the stack boundary into the logging system for this call.</param>
		/// <param name="level">The level of the message to be logged.</param>
		/// <param name="message">The message object to log.</param>
		/// <param name="exception">The exception to log, including its stack trace.</param>
		/// <remarks>
		/// <para>
		/// Generate a logging event for the specified <paramref name="level" /> using
		/// the <paramref name="message" /> and <paramref name="exception" />.
		/// </para>
		/// <para>
		/// This method must not throw any exception to the caller.
		/// </para>
		/// </remarks>
		// Token: 0x060005B6 RID: 1462 RVA: 0x00011B28 File Offset: 0x0000FD28
		public virtual void Log(Type callerStackBoundaryDeclaringType, Level level, object message, Exception exception)
		{
			try
			{
				if (this.IsEnabledFor(level))
				{
					this.ForcedLog((callerStackBoundaryDeclaringType != null) ? callerStackBoundaryDeclaringType : Logger.declaringType, level, message, exception);
				}
			}
			catch (Exception ex)
			{
				LogLog.Error(Logger.declaringType, "Exception while logging", ex);
			}
		}

		/// <summary>
		/// This is the most generic printing method that is intended to be used 
		/// by wrappers.
		/// </summary>
		/// <param name="logEvent">The event being logged.</param>
		/// <remarks>
		/// <para>
		/// Logs the specified logging event through this logger.
		/// </para>
		/// <para>
		/// This method must not throw any exception to the caller.
		/// </para>
		/// </remarks>
		// Token: 0x060005B7 RID: 1463 RVA: 0x00011B80 File Offset: 0x0000FD80
		public virtual void Log(LoggingEvent logEvent)
		{
			try
			{
				if (logEvent != null && this.IsEnabledFor(logEvent.Level))
				{
					this.ForcedLog(logEvent);
				}
			}
			catch (Exception ex)
			{
				LogLog.Error(Logger.declaringType, "Exception while logging", ex);
			}
		}

		/// <summary>
		/// Checks if this logger is enabled for a given <see cref="P:log4net.Repository.Hierarchy.Logger.Level" /> passed as parameter.
		/// </summary>
		/// <param name="level">The level to check.</param>
		/// <returns>
		/// <c>true</c> if this logger is enabled for <c>level</c>, otherwise <c>false</c>.
		/// </returns>
		/// <remarks>
		/// <para>
		/// Test if this logger is going to log events of the specified <paramref name="level" />.
		/// </para>
		/// <para>
		/// This method must not throw any exception to the caller.
		/// </para>
		/// </remarks>
		// Token: 0x060005B8 RID: 1464 RVA: 0x00011BCC File Offset: 0x0000FDCC
		public virtual bool IsEnabledFor(Level level)
		{
			try
			{
				if (level != null)
				{
					if (this.m_hierarchy.IsDisabled(level))
					{
						return false;
					}
					return level >= this.EffectiveLevel;
				}
			}
			catch (Exception ex)
			{
				LogLog.Error(Logger.declaringType, "Exception while logging", ex);
			}
			return false;
		}

		/// <summary>
		/// Gets the <see cref="T:log4net.Repository.ILoggerRepository" /> where this 
		/// <c>Logger</c> instance is attached to.
		/// </summary>
		/// <value>
		/// The <see cref="T:log4net.Repository.ILoggerRepository" /> that this logger belongs to.
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets the <see cref="T:log4net.Repository.ILoggerRepository" /> where this 
		/// <c>Logger</c> instance is attached to.
		/// </para>
		/// </remarks>
		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00011C2C File Offset: 0x0000FE2C
		public ILoggerRepository Repository
		{
			get
			{
				return this.m_hierarchy;
			}
		}

		/// <summary>
		/// Deliver the <see cref="T:log4net.Core.LoggingEvent" /> to the attached appenders.
		/// </summary>
		/// <param name="loggingEvent">The event to log.</param>
		/// <remarks>
		/// <para>
		/// Call the appenders in the hierarchy starting at
		/// <c>this</c>. If no appenders could be found, emit a
		/// warning.
		/// </para>
		/// <para>
		/// This method calls all the appenders inherited from the
		/// hierarchy circumventing any evaluation of whether to log or not
		/// to log the particular log request.
		/// </para>
		/// </remarks>
		// Token: 0x060005BA RID: 1466 RVA: 0x00011C34 File Offset: 0x0000FE34
		protected virtual void CallAppenders(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			int num = 0;
			for (Logger logger = this; logger != null; logger = logger.m_parent)
			{
				if (logger.m_appenderAttachedImpl != null)
				{
					logger.m_appenderLock.AcquireReaderLock();
					try
					{
						if (logger.m_appenderAttachedImpl != null)
						{
							num += logger.m_appenderAttachedImpl.AppendLoopOnAppenders(loggingEvent);
						}
					}
					finally
					{
						logger.m_appenderLock.ReleaseReaderLock();
					}
				}
				if (!logger.m_additive)
				{
					break;
				}
			}
			if (!this.m_hierarchy.EmittedNoAppenderWarning && num == 0)
			{
				this.m_hierarchy.EmittedNoAppenderWarning = true;
				LogLog.Debug(Logger.declaringType, string.Concat(new string[]
				{
					"No appenders could be found for logger [",
					this.Name,
					"] repository [",
					this.Repository.Name,
					"]"
				}));
				LogLog.Debug(Logger.declaringType, "Please initialize the log4net system properly.");
				try
				{
					LogLog.Debug(Logger.declaringType, "    Current AppDomain context information: ");
					LogLog.Debug(Logger.declaringType, "       BaseDirectory   : " + SystemInfo.ApplicationBaseDirectory);
					LogLog.Debug(Logger.declaringType, "       FriendlyName    : " + AppDomain.CurrentDomain.FriendlyName);
					LogLog.Debug(Logger.declaringType, "       DynamicDirectory: " + AppDomain.CurrentDomain.DynamicDirectory);
				}
				catch (SecurityException)
				{
				}
			}
		}

		/// <summary>
		/// Closes all attached appenders implementing the <see cref="T:log4net.Core.IAppenderAttachable" /> interface.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Used to ensure that the appenders are correctly shutdown.
		/// </para>
		/// </remarks>
		// Token: 0x060005BB RID: 1467 RVA: 0x00011D9C File Offset: 0x0000FF9C
		public virtual void CloseNestedAppenders()
		{
			this.m_appenderLock.AcquireWriterLock();
			try
			{
				if (this.m_appenderAttachedImpl != null)
				{
					AppenderCollection appenders = this.m_appenderAttachedImpl.Appenders;
					foreach (IAppender appender in appenders)
					{
						if (appender is IAppenderAttachable)
						{
							appender.Close();
						}
					}
				}
			}
			finally
			{
				this.m_appenderLock.ReleaseWriterLock();
			}
		}

		/// <summary>
		/// This is the most generic printing method. This generic form is intended to be used by wrappers
		/// </summary>
		/// <param name="level">The level of the message to be logged.</param>
		/// <param name="message">The message object to log.</param>
		/// <param name="exception">The exception to log, including its stack trace.</param>
		/// <remarks>
		/// <para>
		/// Generate a logging event for the specified <paramref name="level" /> using
		/// the <paramref name="message" />.
		/// </para>
		/// </remarks>
		// Token: 0x060005BC RID: 1468 RVA: 0x00011E2C File Offset: 0x0001002C
		public virtual void Log(Level level, object message, Exception exception)
		{
			if (this.IsEnabledFor(level))
			{
				this.ForcedLog(Logger.declaringType, level, message, exception);
			}
		}

		/// <summary>
		/// Creates a new logging event and logs the event without further checks.
		/// </summary>
		/// <param name="callerStackBoundaryDeclaringType">The declaring type of the method that is
		/// the stack boundary into the logging system for this call.</param>
		/// <param name="level">The level of the message to be logged.</param>
		/// <param name="message">The message object to log.</param>
		/// <param name="exception">The exception to log, including its stack trace.</param>
		/// <remarks>
		/// <para>
		/// Generates a logging event and delivers it to the attached
		/// appenders.
		/// </para>
		/// </remarks>
		// Token: 0x060005BD RID: 1469 RVA: 0x00011E45 File Offset: 0x00010045
		protected virtual void ForcedLog(Type callerStackBoundaryDeclaringType, Level level, object message, Exception exception)
		{
			this.CallAppenders(new LoggingEvent(callerStackBoundaryDeclaringType, this.Hierarchy, this.Name, level, message, exception));
		}

		/// <summary>
		/// Creates a new logging event and logs the event without further checks.
		/// </summary>
		/// <param name="logEvent">The event being logged.</param>
		/// <remarks>
		/// <para>
		/// Delivers the logging event to the attached appenders.
		/// </para>
		/// </remarks>
		// Token: 0x060005BE RID: 1470 RVA: 0x00011E63 File Offset: 0x00010063
		protected virtual void ForcedLog(LoggingEvent logEvent)
		{
			logEvent.EnsureRepository(this.Hierarchy);
			this.CallAppenders(logEvent);
		}

		/// <summary>
		/// The fully qualified type of the Logger class.
		/// </summary>
		// Token: 0x0400024B RID: 587
		private static readonly Type declaringType = typeof(Logger);

		/// <summary>
		/// The name of this logger.
		/// </summary>
		// Token: 0x0400024C RID: 588
		private readonly string m_name;

		/// <summary>
		/// The assigned level of this logger. 
		/// </summary>
		/// <remarks>
		/// <para>
		/// The <c>level</c> variable need not be 
		/// assigned a value in which case it is inherited 
		/// form the hierarchy.
		/// </para>
		/// </remarks>
		// Token: 0x0400024D RID: 589
		private Level m_level;

		/// <summary>
		/// The parent of this logger.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The parent of this logger. 
		/// All loggers have at least one ancestor which is the root logger.
		/// </para>
		/// </remarks>
		// Token: 0x0400024E RID: 590
		private Logger m_parent;

		/// <summary>
		/// Loggers need to know what Hierarchy they are in.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Loggers need to know what Hierarchy they are in.
		/// The hierarchy that this logger is a member of is stored
		/// here.
		/// </para>
		/// </remarks>
		// Token: 0x0400024F RID: 591
		private Hierarchy m_hierarchy;

		/// <summary>
		/// Helper implementation of the <see cref="T:log4net.Core.IAppenderAttachable" /> interface
		/// </summary>
		// Token: 0x04000250 RID: 592
		private AppenderAttachedImpl m_appenderAttachedImpl;

		/// <summary>
		/// Flag indicating if child loggers inherit their parents appenders
		/// </summary>
		/// <remarks>
		/// <para>
		/// Additivity is set to true by default, that is children inherit
		/// the appenders of their ancestors by default. If this variable is
		/// set to <c>false</c> then the appenders found in the
		/// ancestors of this logger are not used. However, the children
		/// of this logger will inherit its appenders, unless the children
		/// have their additivity flag set to <c>false</c> too. See
		/// the user manual for more details.
		/// </para>
		/// </remarks>
		// Token: 0x04000251 RID: 593
		private bool m_additive = true;

		/// <summary>
		/// Lock to protect AppenderAttachedImpl variable m_appenderAttachedImpl
		/// </summary>
		// Token: 0x04000252 RID: 594
		private readonly ReaderWriterLock m_appenderLock = new ReaderWriterLock();
	}
}
