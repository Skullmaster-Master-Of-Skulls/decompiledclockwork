using System;
using System.Globalization;
using log4net.Repository;
using log4net.Util;

namespace log4net.Core
{
	/// <summary>
	/// Implementation of <see cref="T:log4net.ILog" /> wrapper interface.
	/// </summary>
	/// <remarks>
	/// <para>
	/// This implementation of the <see cref="T:log4net.ILog" /> interface
	/// forwards to the <see cref="T:log4net.Core.ILogger" /> held by the base class.
	/// </para>
	/// <para>
	/// This logger has methods to allow the caller to log at the following
	/// levels:
	/// </para>
	/// <list type="definition">
	///   <item>
	///     <term>DEBUG</term>
	///     <description>
	///     The <see cref="M:Debug(object)" /> and <see cref="M:DebugFormat(string, object[])" /> methods log messages
	///     at the <c>DEBUG</c> level. That is the level with that name defined in the
	///     repositories <see cref="P:log4net.Repository.ILoggerRepository.LevelMap" />. The default value
	///     for this level is <see cref="F:log4net.Core.Level.Debug" />. The <see cref="P:log4net.Core.LogImpl.IsDebugEnabled" />
	///     property tests if this level is enabled for logging.
	///     </description>
	///   </item>
	///   <item>
	///     <term>INFO</term>
	///     <description>
	///     The <see cref="M:Info(object)" /> and <see cref="M:InfoFormat(string, object[])" /> methods log messages
	///     at the <c>INFO</c> level. That is the level with that name defined in the
	///     repositories <see cref="P:log4net.Repository.ILoggerRepository.LevelMap" />. The default value
	///     for this level is <see cref="F:log4net.Core.Level.Info" />. The <see cref="P:log4net.Core.LogImpl.IsInfoEnabled" />
	///     property tests if this level is enabled for logging.
	///     </description>
	///   </item>
	///   <item>
	///     <term>WARN</term>
	///     <description>
	///     The <see cref="M:Warn(object)" /> and <see cref="M:WarnFormat(string, object[])" /> methods log messages
	///     at the <c>WARN</c> level. That is the level with that name defined in the
	///     repositories <see cref="P:log4net.Repository.ILoggerRepository.LevelMap" />. The default value
	///     for this level is <see cref="F:log4net.Core.Level.Warn" />. The <see cref="P:log4net.Core.LogImpl.IsWarnEnabled" />
	///     property tests if this level is enabled for logging.
	///     </description>
	///   </item>
	///   <item>
	///     <term>ERROR</term>
	///     <description>
	///     The <see cref="M:Error(object)" /> and <see cref="M:ErrorFormat(string, object[])" /> methods log messages
	///     at the <c>ERROR</c> level. That is the level with that name defined in the
	///     repositories <see cref="P:log4net.Repository.ILoggerRepository.LevelMap" />. The default value
	///     for this level is <see cref="F:log4net.Core.Level.Error" />. The <see cref="P:log4net.Core.LogImpl.IsErrorEnabled" />
	///     property tests if this level is enabled for logging.
	///     </description>
	///   </item>
	///   <item>
	///     <term>FATAL</term>
	///     <description>
	///     The <see cref="M:Fatal(object)" /> and <see cref="M:FatalFormat(string, object[])" /> methods log messages
	///     at the <c>FATAL</c> level. That is the level with that name defined in the
	///     repositories <see cref="P:log4net.Repository.ILoggerRepository.LevelMap" />. The default value
	///     for this level is <see cref="F:log4net.Core.Level.Fatal" />. The <see cref="P:log4net.Core.LogImpl.IsFatalEnabled" />
	///     property tests if this level is enabled for logging.
	///     </description>
	///   </item>
	/// </list>
	/// <para>
	/// The values for these levels and their semantic meanings can be changed by 
	/// configuring the <see cref="P:log4net.Repository.ILoggerRepository.LevelMap" /> for the repository.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x02000072 RID: 114
	public class LogImpl : LoggerWrapperImpl, ILog, ILoggerWrapper
	{
		/// <summary>
		/// Construct a new wrapper for the specified logger.
		/// </summary>
		/// <param name="logger">The logger to wrap.</param>
		/// <remarks>
		/// <para>
		/// Construct a new wrapper for the specified logger.
		/// </para>
		/// </remarks>
		// Token: 0x06000401 RID: 1025 RVA: 0x0000D600 File Offset: 0x0000B800
		public LogImpl(ILogger logger)
			: base(logger)
		{
			logger.Repository.ConfigurationChanged += this.LoggerRepositoryConfigurationChanged;
			this.ReloadLevels(logger.Repository);
		}

		/// <summary>
		/// Virtual method called when the configuration of the repository changes
		/// </summary>
		/// <param name="repository">the repository holding the levels</param>
		/// <remarks>
		/// <para>
		/// Virtual method called when the configuration of the repository changes
		/// </para>
		/// </remarks>
		// Token: 0x06000402 RID: 1026 RVA: 0x0000D62C File Offset: 0x0000B82C
		protected virtual void ReloadLevels(ILoggerRepository repository)
		{
			LevelMap levelMap = repository.LevelMap;
			this.m_levelDebug = levelMap.LookupWithDefault(Level.Debug);
			this.m_levelInfo = levelMap.LookupWithDefault(Level.Info);
			this.m_levelWarn = levelMap.LookupWithDefault(Level.Warn);
			this.m_levelError = levelMap.LookupWithDefault(Level.Error);
			this.m_levelFatal = levelMap.LookupWithDefault(Level.Fatal);
		}

		/// <summary>
		/// Logs a message object with the <c>DEBUG</c> level.
		/// </summary>
		/// <param name="message">The message object to log.</param>
		/// <remarks>
		/// <para>
		/// This method first checks if this logger is <c>DEBUG</c>
		/// enabled by comparing the level of this logger with the 
		/// <c>DEBUG</c> level. If this logger is
		/// <c>DEBUG</c> enabled, then it converts the message object
		/// (passed as parameter) to a string by invoking the appropriate
		/// <see cref="T:log4net.ObjectRenderer.IObjectRenderer" />. It then 
		/// proceeds to call all the registered appenders in this logger 
		/// and also higher in the hierarchy depending on the value of the 
		/// additivity flag.
		/// </para>
		/// <para>
		/// <b>WARNING</b> Note that passing an <see cref="T:System.Exception" /> 
		/// to this method will print the name of the <see cref="T:System.Exception" /> 
		/// but no stack trace. To print a stack trace use the 
		/// <see cref="M:Debug(object,Exception)" /> form instead.
		/// </para>
		/// </remarks>
		// Token: 0x06000403 RID: 1027 RVA: 0x0000D695 File Offset: 0x0000B895
		public virtual void Debug(object message)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, message, null);
		}

		/// <summary>
		/// Logs a message object with the <c>DEBUG</c> level
		/// </summary>
		/// <param name="message">The message object to log.</param>
		/// <param name="exception">The exception to log, including its stack trace.</param>
		/// <remarks>
		/// <para>
		/// Logs a message object with the <c>DEBUG</c> level including
		/// the stack trace of the <see cref="T:System.Exception" /> <paramref name="exception" /> passed
		/// as a parameter.
		/// </para>
		/// <para>
		/// See the <see cref="M:Debug(object)" /> form for more detailed information.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Debug(object)" />
		// Token: 0x06000404 RID: 1028 RVA: 0x0000D6AF File Offset: 0x0000B8AF
		public virtual void Debug(object message, Exception exception)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, message, exception);
		}

		/// <summary>
		/// Logs a formatted message string with the <c>DEBUG</c> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="args">An Object array containing zero or more objects to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// The string is formatted using the <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		/// format provider. To specify a localized provider use the
		/// <see cref="M:DebugFormat(IFormatProvider,string,object[])" /> method.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Debug(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x06000405 RID: 1029 RVA: 0x0000D6C9 File Offset: 0x0000B8C9
		public virtual void DebugFormat(string format, params object[] args)
		{
			if (this.IsDebugEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, new SystemStringFormat(CultureInfo.InvariantCulture, format, args), null);
			}
		}

		/// <summary>
		/// Logs a formatted message string with the <c>DEBUG</c> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// The string is formatted using the <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		/// format provider. To specify a localized provider use the
		/// <see cref="M:DebugFormat(IFormatProvider,string,object[])" /> method.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Debug(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x06000406 RID: 1030 RVA: 0x0000D6F8 File Offset: 0x0000B8F8
		public virtual void DebugFormat(string format, object arg0)
		{
			if (this.IsDebugEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[] { arg0 }), null);
			}
		}

		/// <summary>
		/// Logs a formatted message string with the <c>DEBUG</c> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <param name="arg1">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// The string is formatted using the <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		/// format provider. To specify a localized provider use the
		/// <see cref="M:DebugFormat(IFormatProvider,string,object[])" /> method.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Debug(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x06000407 RID: 1031 RVA: 0x0000D73C File Offset: 0x0000B93C
		public virtual void DebugFormat(string format, object arg0, object arg1)
		{
			if (this.IsDebugEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[] { arg0, arg1 }), null);
			}
		}

		/// <summary>
		/// Logs a formatted message string with the <c>DEBUG</c> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <param name="arg1">An Object to format</param>
		/// <param name="arg2">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// The string is formatted using the <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		/// format provider. To specify a localized provider use the
		/// <see cref="M:DebugFormat(IFormatProvider,string,object[])" /> method.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Debug(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x06000408 RID: 1032 RVA: 0x0000D784 File Offset: 0x0000B984
		public virtual void DebugFormat(string format, object arg0, object arg1, object arg2)
		{
			if (this.IsDebugEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[] { arg0, arg1, arg2 }), null);
			}
		}

		/// <summary>
		/// Logs a formatted message string with the <c>DEBUG</c> level.
		/// </summary>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> that supplies culture-specific formatting information</param>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="args">An Object array containing zero or more objects to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Debug(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x06000409 RID: 1033 RVA: 0x0000D7D0 File Offset: 0x0000B9D0
		public virtual void DebugFormat(IFormatProvider provider, string format, params object[] args)
		{
			if (this.IsDebugEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelDebug, new SystemStringFormat(provider, format, args), null);
			}
		}

		/// <summary>
		/// Logs a message object with the <c>INFO</c> level.
		/// </summary>
		/// <param name="message">The message object to log.</param>
		/// <remarks>
		/// <para>
		/// This method first checks if this logger is <c>INFO</c>
		/// enabled by comparing the level of this logger with the 
		/// <c>INFO</c> level. If this logger is
		/// <c>INFO</c> enabled, then it converts the message object
		/// (passed as parameter) to a string by invoking the appropriate
		/// <see cref="T:log4net.ObjectRenderer.IObjectRenderer" />. It then 
		/// proceeds to call all the registered appenders in this logger 
		/// and also higher in the hierarchy depending on the value of 
		/// the additivity flag.
		/// </para>
		/// <para>
		/// <b>WARNING</b> Note that passing an <see cref="T:System.Exception" /> 
		/// to this method will print the name of the <see cref="T:System.Exception" /> 
		/// but no stack trace. To print a stack trace use the 
		/// <see cref="M:Info(object,Exception)" /> form instead.
		/// </para>
		/// </remarks>
		// Token: 0x0600040A RID: 1034 RVA: 0x0000D7F9 File Offset: 0x0000B9F9
		public virtual void Info(object message)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, message, null);
		}

		/// <summary>
		/// Logs a message object with the <c>INFO</c> level.
		/// </summary>
		/// <param name="message">The message object to log.</param>
		/// <param name="exception">The exception to log, including its stack trace.</param>
		/// <remarks>
		/// <para>
		/// Logs a message object with the <c>INFO</c> level including
		/// the stack trace of the <see cref="T:System.Exception" /> <paramref name="exception" /> 
		/// passed as a parameter.
		/// </para>
		/// <para>
		/// See the <see cref="M:Info(object)" /> form for more detailed information.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Info(object)" />
		// Token: 0x0600040B RID: 1035 RVA: 0x0000D813 File Offset: 0x0000BA13
		public virtual void Info(object message, Exception exception)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, message, exception);
		}

		/// <summary>
		/// Logs a formatted message string with the <c>INFO</c> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="args">An Object array containing zero or more objects to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// The string is formatted using the <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		/// format provider. To specify a localized provider use the
		/// <see cref="M:InfoFormat(IFormatProvider,string,object[])" /> method.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Info(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x0600040C RID: 1036 RVA: 0x0000D82D File Offset: 0x0000BA2D
		public virtual void InfoFormat(string format, params object[] args)
		{
			if (this.IsInfoEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, new SystemStringFormat(CultureInfo.InvariantCulture, format, args), null);
			}
		}

		/// <summary>
		/// Logs a formatted message string with the <c>INFO</c> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// The string is formatted using the <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		/// format provider. To specify a localized provider use the
		/// <see cref="M:InfoFormat(IFormatProvider,string,object[])" /> method.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Info(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x0600040D RID: 1037 RVA: 0x0000D85C File Offset: 0x0000BA5C
		public virtual void InfoFormat(string format, object arg0)
		{
			if (this.IsInfoEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[] { arg0 }), null);
			}
		}

		/// <summary>
		/// Logs a formatted message string with the <c>INFO</c> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <param name="arg1">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// The string is formatted using the <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		/// format provider. To specify a localized provider use the
		/// <see cref="M:InfoFormat(IFormatProvider,string,object[])" /> method.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Info(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x0600040E RID: 1038 RVA: 0x0000D8A0 File Offset: 0x0000BAA0
		public virtual void InfoFormat(string format, object arg0, object arg1)
		{
			if (this.IsInfoEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[] { arg0, arg1 }), null);
			}
		}

		/// <summary>
		/// Logs a formatted message string with the <c>INFO</c> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <param name="arg1">An Object to format</param>
		/// <param name="arg2">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// The string is formatted using the <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		/// format provider. To specify a localized provider use the
		/// <see cref="M:InfoFormat(IFormatProvider,string,object[])" /> method.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Info(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x0600040F RID: 1039 RVA: 0x0000D8E8 File Offset: 0x0000BAE8
		public virtual void InfoFormat(string format, object arg0, object arg1, object arg2)
		{
			if (this.IsInfoEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[] { arg0, arg1, arg2 }), null);
			}
		}

		/// <summary>
		/// Logs a formatted message string with the <c>INFO</c> level.
		/// </summary>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> that supplies culture-specific formatting information</param>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="args">An Object array containing zero or more objects to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Info(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x06000410 RID: 1040 RVA: 0x0000D934 File Offset: 0x0000BB34
		public virtual void InfoFormat(IFormatProvider provider, string format, params object[] args)
		{
			if (this.IsInfoEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelInfo, new SystemStringFormat(provider, format, args), null);
			}
		}

		/// <summary>
		/// Logs a message object with the <c>WARN</c> level.
		/// </summary>
		/// <param name="message">the message object to log</param>
		/// <remarks>
		/// <para>
		/// This method first checks if this logger is <c>WARN</c>
		/// enabled by comparing the level of this logger with the 
		/// <c>WARN</c> level. If this logger is
		/// <c>WARN</c> enabled, then it converts the message object
		/// (passed as parameter) to a string by invoking the appropriate
		/// <see cref="T:log4net.ObjectRenderer.IObjectRenderer" />. It then 
		/// proceeds to call all the registered appenders in this logger and 
		/// also higher in the hierarchy depending on the value of the 
		/// additivity flag.
		/// </para>
		/// <para>
		/// <b>WARNING</b> Note that passing an <see cref="T:System.Exception" /> to this
		/// method will print the name of the <see cref="T:System.Exception" /> but no
		/// stack trace. To print a stack trace use the 
		/// <see cref="M:Warn(object,Exception)" /> form instead.
		/// </para>
		/// </remarks>
		// Token: 0x06000411 RID: 1041 RVA: 0x0000D95D File Offset: 0x0000BB5D
		public virtual void Warn(object message)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, message, null);
		}

		/// <summary>
		/// Logs a message object with the <c>WARN</c> level
		/// </summary>
		/// <param name="message">The message object to log.</param>
		/// <param name="exception">The exception to log, including its stack trace.</param>
		/// <remarks>
		/// <para>
		/// Logs a message object with the <c>WARN</c> level including
		/// the stack trace of the <see cref="T:System.Exception" /> <paramref name="exception" /> 
		/// passed as a parameter.
		/// </para>
		/// <para>
		/// See the <see cref="M:Warn(object)" /> form for more detailed information.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Warn(object)" />
		// Token: 0x06000412 RID: 1042 RVA: 0x0000D977 File Offset: 0x0000BB77
		public virtual void Warn(object message, Exception exception)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, message, exception);
		}

		/// <summary>
		/// Logs a formatted message string with the <c>WARN</c> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="args">An Object array containing zero or more objects to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// The string is formatted using the <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		/// format provider. To specify a localized provider use the
		/// <see cref="M:WarnFormat(IFormatProvider,string,object[])" /> method.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Warn(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x06000413 RID: 1043 RVA: 0x0000D991 File Offset: 0x0000BB91
		public virtual void WarnFormat(string format, params object[] args)
		{
			if (this.IsWarnEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, new SystemStringFormat(CultureInfo.InvariantCulture, format, args), null);
			}
		}

		/// <summary>
		/// Logs a formatted message string with the <c>WARN</c> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// The string is formatted using the <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		/// format provider. To specify a localized provider use the
		/// <see cref="M:WarnFormat(IFormatProvider,string,object[])" /> method.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Warn(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x06000414 RID: 1044 RVA: 0x0000D9C0 File Offset: 0x0000BBC0
		public virtual void WarnFormat(string format, object arg0)
		{
			if (this.IsWarnEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[] { arg0 }), null);
			}
		}

		/// <summary>
		/// Logs a formatted message string with the <c>WARN</c> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <param name="arg1">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// The string is formatted using the <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		/// format provider. To specify a localized provider use the
		/// <see cref="M:WarnFormat(IFormatProvider,string,object[])" /> method.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Warn(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x06000415 RID: 1045 RVA: 0x0000DA04 File Offset: 0x0000BC04
		public virtual void WarnFormat(string format, object arg0, object arg1)
		{
			if (this.IsWarnEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[] { arg0, arg1 }), null);
			}
		}

		/// <summary>
		/// Logs a formatted message string with the <c>WARN</c> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <param name="arg1">An Object to format</param>
		/// <param name="arg2">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// The string is formatted using the <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		/// format provider. To specify a localized provider use the
		/// <see cref="M:WarnFormat(IFormatProvider,string,object[])" /> method.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Warn(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x06000416 RID: 1046 RVA: 0x0000DA4C File Offset: 0x0000BC4C
		public virtual void WarnFormat(string format, object arg0, object arg1, object arg2)
		{
			if (this.IsWarnEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[] { arg0, arg1, arg2 }), null);
			}
		}

		/// <summary>
		/// Logs a formatted message string with the <c>WARN</c> level.
		/// </summary>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> that supplies culture-specific formatting information</param>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="args">An Object array containing zero or more objects to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Warn(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x06000417 RID: 1047 RVA: 0x0000DA98 File Offset: 0x0000BC98
		public virtual void WarnFormat(IFormatProvider provider, string format, params object[] args)
		{
			if (this.IsWarnEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelWarn, new SystemStringFormat(provider, format, args), null);
			}
		}

		/// <summary>
		/// Logs a message object with the <c>ERROR</c> level.
		/// </summary>
		/// <param name="message">The message object to log.</param>
		/// <remarks>
		/// <para>
		/// This method first checks if this logger is <c>ERROR</c>
		/// enabled by comparing the level of this logger with the 
		/// <c>ERROR</c> level. If this logger is
		/// <c>ERROR</c> enabled, then it converts the message object
		/// (passed as parameter) to a string by invoking the appropriate
		/// <see cref="T:log4net.ObjectRenderer.IObjectRenderer" />. It then 
		/// proceeds to call all the registered appenders in this logger and 
		/// also higher in the hierarchy depending on the value of the 
		/// additivity flag.
		/// </para>
		/// <para>
		/// <b>WARNING</b> Note that passing an <see cref="T:System.Exception" /> to this
		/// method will print the name of the <see cref="T:System.Exception" /> but no
		/// stack trace. To print a stack trace use the 
		/// <see cref="M:Error(object,Exception)" /> form instead.
		/// </para>
		/// </remarks>
		// Token: 0x06000418 RID: 1048 RVA: 0x0000DAC1 File Offset: 0x0000BCC1
		public virtual void Error(object message)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, message, null);
		}

		/// <summary>
		/// Logs a message object with the <c>ERROR</c> level
		/// </summary>
		/// <param name="message">The message object to log.</param>
		/// <param name="exception">The exception to log, including its stack trace.</param>
		/// <remarks>
		/// <para>
		/// Logs a message object with the <c>ERROR</c> level including
		/// the stack trace of the <see cref="T:System.Exception" /> <paramref name="exception" /> 
		/// passed as a parameter.
		/// </para>
		/// <para>
		/// See the <see cref="M:Error(object)" /> form for more detailed information.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Error(object)" />
		// Token: 0x06000419 RID: 1049 RVA: 0x0000DADB File Offset: 0x0000BCDB
		public virtual void Error(object message, Exception exception)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, message, exception);
		}

		/// <summary>
		/// Logs a formatted message string with the <c>ERROR</c> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="args">An Object array containing zero or more objects to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// The string is formatted using the <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		/// format provider. To specify a localized provider use the
		/// <see cref="M:ErrorFormat(IFormatProvider,string,object[])" /> method.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Error(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x0600041A RID: 1050 RVA: 0x0000DAF5 File Offset: 0x0000BCF5
		public virtual void ErrorFormat(string format, params object[] args)
		{
			if (this.IsErrorEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, new SystemStringFormat(CultureInfo.InvariantCulture, format, args), null);
			}
		}

		/// <summary>
		/// Logs a formatted message string with the <c>ERROR</c> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// The string is formatted using the <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		/// format provider. To specify a localized provider use the
		/// <see cref="M:ErrorFormat(IFormatProvider,string,object[])" /> method.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Error(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x0600041B RID: 1051 RVA: 0x0000DB24 File Offset: 0x0000BD24
		public virtual void ErrorFormat(string format, object arg0)
		{
			if (this.IsErrorEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[] { arg0 }), null);
			}
		}

		/// <summary>
		/// Logs a formatted message string with the <c>ERROR</c> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <param name="arg1">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// The string is formatted using the <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		/// format provider. To specify a localized provider use the
		/// <see cref="M:ErrorFormat(IFormatProvider,string,object[])" /> method.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Error(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x0600041C RID: 1052 RVA: 0x0000DB68 File Offset: 0x0000BD68
		public virtual void ErrorFormat(string format, object arg0, object arg1)
		{
			if (this.IsErrorEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[] { arg0, arg1 }), null);
			}
		}

		/// <summary>
		/// Logs a formatted message string with the <c>ERROR</c> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <param name="arg1">An Object to format</param>
		/// <param name="arg2">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// The string is formatted using the <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		/// format provider. To specify a localized provider use the
		/// <see cref="M:ErrorFormat(IFormatProvider,string,object[])" /> method.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Error(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x0600041D RID: 1053 RVA: 0x0000DBB0 File Offset: 0x0000BDB0
		public virtual void ErrorFormat(string format, object arg0, object arg1, object arg2)
		{
			if (this.IsErrorEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[] { arg0, arg1, arg2 }), null);
			}
		}

		/// <summary>
		/// Logs a formatted message string with the <c>ERROR</c> level.
		/// </summary>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> that supplies culture-specific formatting information</param>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="args">An Object array containing zero or more objects to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Error(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x0600041E RID: 1054 RVA: 0x0000DBFC File Offset: 0x0000BDFC
		public virtual void ErrorFormat(IFormatProvider provider, string format, params object[] args)
		{
			if (this.IsErrorEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelError, new SystemStringFormat(provider, format, args), null);
			}
		}

		/// <summary>
		/// Logs a message object with the <c>FATAL</c> level.
		/// </summary>
		/// <param name="message">The message object to log.</param>
		/// <remarks>
		/// <para>
		/// This method first checks if this logger is <c>FATAL</c>
		/// enabled by comparing the level of this logger with the 
		/// <c>FATAL</c> level. If this logger is
		/// <c>FATAL</c> enabled, then it converts the message object
		/// (passed as parameter) to a string by invoking the appropriate
		/// <see cref="T:log4net.ObjectRenderer.IObjectRenderer" />. It then 
		/// proceeds to call all the registered appenders in this logger and 
		/// also higher in the hierarchy depending on the value of the 
		/// additivity flag.
		/// </para>
		/// <para>
		/// <b>WARNING</b> Note that passing an <see cref="T:System.Exception" /> to this
		/// method will print the name of the <see cref="T:System.Exception" /> but no
		/// stack trace. To print a stack trace use the 
		/// <see cref="M:Fatal(object,Exception)" /> form instead.
		/// </para>
		/// </remarks>
		// Token: 0x0600041F RID: 1055 RVA: 0x0000DC25 File Offset: 0x0000BE25
		public virtual void Fatal(object message)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, message, null);
		}

		/// <summary>
		/// Logs a message object with the <c>FATAL</c> level
		/// </summary>
		/// <param name="message">The message object to log.</param>
		/// <param name="exception">The exception to log, including its stack trace.</param>
		/// <remarks>
		/// <para>
		/// Logs a message object with the <c>FATAL</c> level including
		/// the stack trace of the <see cref="T:System.Exception" /> <paramref name="exception" /> 
		/// passed as a parameter.
		/// </para>
		/// <para>
		/// See the <see cref="M:Fatal(object)" /> form for more detailed information.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Fatal(object)" />
		// Token: 0x06000420 RID: 1056 RVA: 0x0000DC3F File Offset: 0x0000BE3F
		public virtual void Fatal(object message, Exception exception)
		{
			this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, message, exception);
		}

		/// <summary>
		/// Logs a formatted message string with the <c>FATAL</c> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="args">An Object array containing zero or more objects to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// The string is formatted using the <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		/// format provider. To specify a localized provider use the
		/// <see cref="M:FatalFormat(IFormatProvider,string,object[])" /> method.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Fatal(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x06000421 RID: 1057 RVA: 0x0000DC59 File Offset: 0x0000BE59
		public virtual void FatalFormat(string format, params object[] args)
		{
			if (this.IsFatalEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, new SystemStringFormat(CultureInfo.InvariantCulture, format, args), null);
			}
		}

		/// <summary>
		/// Logs a formatted message string with the <c>FATAL</c> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// The string is formatted using the <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		/// format provider. To specify a localized provider use the
		/// <see cref="M:FatalFormat(IFormatProvider,string,object[])" /> method.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Fatal(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x06000422 RID: 1058 RVA: 0x0000DC88 File Offset: 0x0000BE88
		public virtual void FatalFormat(string format, object arg0)
		{
			if (this.IsFatalEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[] { arg0 }), null);
			}
		}

		/// <summary>
		/// Logs a formatted message string with the <c>FATAL</c> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <param name="arg1">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// The string is formatted using the <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		/// format provider. To specify a localized provider use the
		/// <see cref="M:FatalFormat(IFormatProvider,string,object[])" /> method.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Fatal(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x06000423 RID: 1059 RVA: 0x0000DCCC File Offset: 0x0000BECC
		public virtual void FatalFormat(string format, object arg0, object arg1)
		{
			if (this.IsFatalEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[] { arg0, arg1 }), null);
			}
		}

		/// <summary>
		/// Logs a formatted message string with the <c>FATAL</c> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <param name="arg1">An Object to format</param>
		/// <param name="arg2">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// The string is formatted using the <see cref="P:System.Globalization.CultureInfo.InvariantCulture" />
		/// format provider. To specify a localized provider use the
		/// <see cref="M:FatalFormat(IFormatProvider,string,object[])" /> method.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Fatal(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x06000424 RID: 1060 RVA: 0x0000DD14 File Offset: 0x0000BF14
		public virtual void FatalFormat(string format, object arg0, object arg1, object arg2)
		{
			if (this.IsFatalEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, new SystemStringFormat(CultureInfo.InvariantCulture, format, new object[] { arg0, arg1, arg2 }), null);
			}
		}

		/// <summary>
		/// Logs a formatted message string with the <c>FATAL</c> level.
		/// </summary>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> that supplies culture-specific formatting information</param>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="args">An Object array containing zero or more objects to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <see cref="M:String.Format(IFormatProvider, string, object[])" /> method. See
		/// <c>String.Format</c> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Fatal(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		// Token: 0x06000425 RID: 1061 RVA: 0x0000DD60 File Offset: 0x0000BF60
		public virtual void FatalFormat(IFormatProvider provider, string format, params object[] args)
		{
			if (this.IsFatalEnabled)
			{
				this.Logger.Log(LogImpl.ThisDeclaringType, this.m_levelFatal, new SystemStringFormat(provider, format, args), null);
			}
		}

		/// <summary>
		/// Checks if this logger is enabled for the <c>DEBUG</c>
		/// level.
		/// </summary>
		/// <value>
		/// <c>true</c> if this logger is enabled for <c>DEBUG</c> events,
		/// <c>false</c> otherwise.
		/// </value>
		/// <remarks>
		/// <para>
		/// This function is intended to lessen the computational cost of
		/// disabled log debug statements.
		/// </para>
		/// <para>
		/// For some <c>log</c> Logger object, when you write:
		/// </para>
		/// <code lang="C#">
		/// log.Debug("This is entry number: " + i );
		/// </code>
		/// <para>
		/// You incur the cost constructing the message, concatenation in
		/// this case, regardless of whether the message is logged or not.
		/// </para>
		/// <para>
		/// If you are worried about speed, then you should write:
		/// </para>
		/// <code lang="C#">
		/// if (log.IsDebugEnabled())
		/// { 
		///  log.Debug("This is entry number: " + i );
		/// }
		/// </code>
		/// <para>
		/// This way you will not incur the cost of parameter
		/// construction if debugging is disabled for <c>log</c>. On
		/// the other hand, if the <c>log</c> is debug enabled, you
		/// will incur the cost of evaluating whether the logger is debug
		/// enabled twice. Once in <c>IsDebugEnabled</c> and once in
		/// the <c>Debug</c>.  This is an insignificant overhead
		/// since evaluating a logger takes about 1% of the time it
		/// takes to actually log.
		/// </para>
		/// </remarks>
		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x0000DD89 File Offset: 0x0000BF89
		public virtual bool IsDebugEnabled
		{
			get
			{
				return this.Logger.IsEnabledFor(this.m_levelDebug);
			}
		}

		/// <summary>
		/// Checks if this logger is enabled for the <c>INFO</c> level.
		/// </summary>
		/// <value>
		/// <c>true</c> if this logger is enabled for <c>INFO</c> events,
		/// <c>false</c> otherwise.
		/// </value>
		/// <remarks>
		/// <para>
		/// See <see cref="P:log4net.Core.LogImpl.IsDebugEnabled" /> for more information and examples 
		/// of using this method.
		/// </para>
		/// </remarks>
		/// <seealso cref="P:log4net.Core.LogImpl.IsDebugEnabled" />
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x0000DD9C File Offset: 0x0000BF9C
		public virtual bool IsInfoEnabled
		{
			get
			{
				return this.Logger.IsEnabledFor(this.m_levelInfo);
			}
		}

		/// <summary>
		/// Checks if this logger is enabled for the <c>WARN</c> level.
		/// </summary>
		/// <value>
		/// <c>true</c> if this logger is enabled for <c>WARN</c> events,
		/// <c>false</c> otherwise.
		/// </value>
		/// <remarks>
		/// <para>
		/// See <see cref="P:log4net.Core.LogImpl.IsDebugEnabled" /> for more information and examples 
		/// of using this method.
		/// </para>
		/// </remarks>
		/// <seealso cref="P:log4net.ILog.IsDebugEnabled" />
		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x0000DDAF File Offset: 0x0000BFAF
		public virtual bool IsWarnEnabled
		{
			get
			{
				return this.Logger.IsEnabledFor(this.m_levelWarn);
			}
		}

		/// <summary>
		/// Checks if this logger is enabled for the <c>ERROR</c> level.
		/// </summary>
		/// <value>
		/// <c>true</c> if this logger is enabled for <c>ERROR</c> events,
		/// <c>false</c> otherwise.
		/// </value>
		/// <remarks>
		/// <para>
		/// See <see cref="P:log4net.Core.LogImpl.IsDebugEnabled" /> for more information and examples of using this method.
		/// </para>
		/// </remarks>
		/// <seealso cref="P:log4net.ILog.IsDebugEnabled" />
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x0000DDC2 File Offset: 0x0000BFC2
		public virtual bool IsErrorEnabled
		{
			get
			{
				return this.Logger.IsEnabledFor(this.m_levelError);
			}
		}

		/// <summary>
		/// Checks if this logger is enabled for the <c>FATAL</c> level.
		/// </summary>
		/// <value>
		/// <c>true</c> if this logger is enabled for <c>FATAL</c> events,
		/// <c>false</c> otherwise.
		/// </value>
		/// <remarks>
		/// <para>
		/// See <see cref="P:log4net.Core.LogImpl.IsDebugEnabled" /> for more information and examples of using this method.
		/// </para>
		/// </remarks>
		/// <seealso cref="P:log4net.ILog.IsDebugEnabled" />
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x0000DDD5 File Offset: 0x0000BFD5
		public virtual bool IsFatalEnabled
		{
			get
			{
				return this.Logger.IsEnabledFor(this.m_levelFatal);
			}
		}

		/// <summary>
		/// Event handler for the <see cref="E:log4net.Repository.ILoggerRepository.ConfigurationChanged" /> event
		/// </summary>
		/// <param name="sender">the repository</param>
		/// <param name="e">Empty</param>
		// Token: 0x0600042B RID: 1067 RVA: 0x0000DDE8 File Offset: 0x0000BFE8
		private void LoggerRepositoryConfigurationChanged(object sender, EventArgs e)
		{
			ILoggerRepository loggerRepository = sender as ILoggerRepository;
			if (loggerRepository != null)
			{
				this.ReloadLevels(loggerRepository);
			}
		}

		/// <summary>
		/// The fully qualified name of this declaring type not the type of any subclass.
		/// </summary>
		// Token: 0x040001C2 RID: 450
		private static readonly Type ThisDeclaringType = typeof(LogImpl);

		// Token: 0x040001C3 RID: 451
		private Level m_levelDebug;

		// Token: 0x040001C4 RID: 452
		private Level m_levelInfo;

		// Token: 0x040001C5 RID: 453
		private Level m_levelWarn;

		// Token: 0x040001C6 RID: 454
		private Level m_levelError;

		// Token: 0x040001C7 RID: 455
		private Level m_levelFatal;
	}
}
