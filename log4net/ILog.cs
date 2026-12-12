using System;
using log4net.Core;

namespace log4net
{
	/// <summary>
	/// The ILog interface is use by application to log messages into
	/// the log4net framework.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Use the <see cref="T:log4net.LogManager" /> to obtain logger instances
	/// that implement this interface. The <see cref="M:LogManager.GetLogger(Assembly,Type)" />
	/// static method is used to get logger instances.
	/// </para>
	/// <para>
	/// This class contains methods for logging at different levels and also
	/// has properties for determining if those logging levels are
	/// enabled in the current configuration.
	/// </para>
	/// <para>
	/// This interface can be implemented in different ways. This documentation
	/// specifies reasonable behavior that a caller can expect from the actual
	/// implementation, however different implementations reserve the right to
	/// do things differently.
	/// </para>
	/// </remarks>
	/// <example>Simple example of logging messages
	/// <code lang="C#">
	/// ILog log = LogManager.GetLogger("application-log");
	///
	/// log.Info("Application Start");
	/// log.Debug("This is a debug message");
	///
	/// if (log.IsDebugEnabled)
	/// {
	/// 	log.Debug("This is another debug message");
	/// }
	/// </code>
	/// </example>
	/// <seealso cref="T:log4net.LogManager" />
	/// <seealso cref="M:LogManager.GetLogger(Assembly, Type)" />
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x02000071 RID: 113
	public interface ILog : ILoggerWrapper
	{
		/// <overloads>Log a message object with the <see cref="F:log4net.Core.Level.Debug" /> level.</overloads>
		/// <summary>
		/// Log a message object with the <see cref="F:log4net.Core.Level.Debug" /> level.
		/// </summary>
		/// <param name="message">The message object to log.</param>
		/// <remarks>
		/// <para>
		/// This method first checks if this logger is <c>DEBUG</c>
		/// enabled by comparing the level of this logger with the 
		/// <see cref="F:log4net.Core.Level.Debug" /> level. If this logger is
		/// <c>DEBUG</c> enabled, then it converts the message object
		/// (passed as parameter) to a string by invoking the appropriate
		/// <see cref="T:log4net.ObjectRenderer.IObjectRenderer" />. It then 
		/// proceeds to call all the registered appenders in this logger 
		/// and also higher in the hierarchy depending on the value of 
		/// the additivity flag.
		/// </para>
		/// <para><b>WARNING</b> Note that passing an <see cref="T:System.Exception" /> 
		/// to this method will print the name of the <see cref="T:System.Exception" /> 
		/// but no stack trace. To print a stack trace use the 
		/// <see cref="M:Debug(object,Exception)" /> form instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Debug(object,Exception)" />
		/// <seealso cref="P:log4net.ILog.IsDebugEnabled" />
		// Token: 0x060003D9 RID: 985
		void Debug(object message);

		/// <summary>
		/// Log a message object with the <see cref="F:log4net.Core.Level.Debug" /> level including
		/// the stack trace of the <see cref="T:System.Exception" /> passed
		/// as a parameter.
		/// </summary>
		/// <param name="message">The message object to log.</param>
		/// <param name="exception">The exception to log, including its stack trace.</param>
		/// <remarks>
		/// <para>
		/// See the <see cref="M:Debug(object)" /> form for more detailed information.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Debug(object)" />
		/// <seealso cref="P:log4net.ILog.IsDebugEnabled" />
		// Token: 0x060003DA RID: 986
		void Debug(object message, Exception exception);

		/// <overloads>Log a formatted string with the <see cref="F:log4net.Core.Level.Debug" /> level.</overloads>
		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Debug" /> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="args">An Object array containing zero or more objects to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Debug(object,Exception)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Debug(object)" />
		/// <seealso cref="P:log4net.ILog.IsDebugEnabled" />
		// Token: 0x060003DB RID: 987
		void DebugFormat(string format, params object[] args);

		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Debug" /> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Debug(object,Exception)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Debug(object)" />
		/// <seealso cref="P:log4net.ILog.IsDebugEnabled" />
		// Token: 0x060003DC RID: 988
		void DebugFormat(string format, object arg0);

		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Debug" /> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <param name="arg1">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Debug(object,Exception)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Debug(object)" />
		/// <seealso cref="P:log4net.ILog.IsDebugEnabled" />
		// Token: 0x060003DD RID: 989
		void DebugFormat(string format, object arg0, object arg1);

		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Debug" /> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <param name="arg1">An Object to format</param>
		/// <param name="arg2">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Debug(object,Exception)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Debug(object)" />
		/// <seealso cref="P:log4net.ILog.IsDebugEnabled" />
		// Token: 0x060003DE RID: 990
		void DebugFormat(string format, object arg0, object arg1, object arg2);

		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Debug" /> level.
		/// </summary>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> that supplies culture-specific formatting information</param>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="args">An Object array containing zero or more objects to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Debug(object,Exception)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Debug(object)" />
		/// <seealso cref="P:log4net.ILog.IsDebugEnabled" />
		// Token: 0x060003DF RID: 991
		void DebugFormat(IFormatProvider provider, string format, params object[] args);

		/// <overloads>Log a message object with the <see cref="F:log4net.Core.Level.Info" /> level.</overloads>
		/// <summary>
		/// Logs a message object with the <see cref="F:log4net.Core.Level.Info" /> level.
		/// </summary>
		/// <remarks>
		/// <para>
		/// This method first checks if this logger is <c>INFO</c>
		/// enabled by comparing the level of this logger with the 
		/// <see cref="F:log4net.Core.Level.Info" /> level. If this logger is
		/// <c>INFO</c> enabled, then it converts the message object
		/// (passed as parameter) to a string by invoking the appropriate
		/// <see cref="T:log4net.ObjectRenderer.IObjectRenderer" />. It then 
		/// proceeds to call all the registered appenders in this logger 
		/// and also higher in the hierarchy depending on the value of the 
		/// additivity flag.
		/// </para>
		/// <para><b>WARNING</b> Note that passing an <see cref="T:System.Exception" /> 
		/// to this method will print the name of the <see cref="T:System.Exception" /> 
		/// but no stack trace. To print a stack trace use the 
		/// <see cref="M:Info(object,Exception)" /> form instead.
		/// </para>
		/// </remarks>
		/// <param name="message">The message object to log.</param>
		/// <seealso cref="M:Info(object,Exception)" />
		/// <seealso cref="P:log4net.ILog.IsInfoEnabled" />
		// Token: 0x060003E0 RID: 992
		void Info(object message);

		/// <summary>
		/// Logs a message object with the <c>INFO</c> level including
		/// the stack trace of the <see cref="T:System.Exception" /> passed
		/// as a parameter.
		/// </summary>
		/// <param name="message">The message object to log.</param>
		/// <param name="exception">The exception to log, including its stack trace.</param>
		/// <remarks>
		/// <para>
		/// See the <see cref="M:Info(object)" /> form for more detailed information.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Info(object)" />
		/// <seealso cref="P:log4net.ILog.IsInfoEnabled" />
		// Token: 0x060003E1 RID: 993
		void Info(object message, Exception exception);

		/// <overloads>Log a formatted message string with the <see cref="F:log4net.Core.Level.Info" /> level.</overloads>
		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Info" /> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="args">An Object array containing zero or more objects to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Info(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Info(object,Exception)" />
		/// <seealso cref="P:log4net.ILog.IsInfoEnabled" />
		// Token: 0x060003E2 RID: 994
		void InfoFormat(string format, params object[] args);

		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Info" /> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Info(object,Exception)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Info(object)" />
		/// <seealso cref="P:log4net.ILog.IsInfoEnabled" />
		// Token: 0x060003E3 RID: 995
		void InfoFormat(string format, object arg0);

		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Info" /> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <param name="arg1">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Info(object,Exception)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Info(object)" />
		/// <seealso cref="P:log4net.ILog.IsInfoEnabled" />
		// Token: 0x060003E4 RID: 996
		void InfoFormat(string format, object arg0, object arg1);

		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Info" /> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <param name="arg1">An Object to format</param>
		/// <param name="arg2">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Info(object,Exception)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Info(object)" />
		/// <seealso cref="P:log4net.ILog.IsInfoEnabled" />
		// Token: 0x060003E5 RID: 997
		void InfoFormat(string format, object arg0, object arg1, object arg2);

		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Info" /> level.
		/// </summary>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> that supplies culture-specific formatting information</param>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="args">An Object array containing zero or more objects to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Info(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Info(object,Exception)" />
		/// <seealso cref="P:log4net.ILog.IsInfoEnabled" />
		// Token: 0x060003E6 RID: 998
		void InfoFormat(IFormatProvider provider, string format, params object[] args);

		/// <overloads>Log a message object with the <see cref="F:log4net.Core.Level.Warn" /> level.</overloads>
		/// <summary>
		/// Log a message object with the <see cref="F:log4net.Core.Level.Warn" /> level.
		/// </summary>
		/// <remarks>
		/// <para>
		/// This method first checks if this logger is <c>WARN</c>
		/// enabled by comparing the level of this logger with the 
		/// <see cref="F:log4net.Core.Level.Warn" /> level. If this logger is
		/// <c>WARN</c> enabled, then it converts the message object
		/// (passed as parameter) to a string by invoking the appropriate
		/// <see cref="T:log4net.ObjectRenderer.IObjectRenderer" />. It then 
		/// proceeds to call all the registered appenders in this logger 
		/// and also higher in the hierarchy depending on the value of the 
		/// additivity flag.
		/// </para>
		/// <para><b>WARNING</b> Note that passing an <see cref="T:System.Exception" /> 
		/// to this method will print the name of the <see cref="T:System.Exception" /> 
		/// but no stack trace. To print a stack trace use the 
		/// <see cref="M:Warn(object,Exception)" /> form instead.
		/// </para>
		/// </remarks>
		/// <param name="message">The message object to log.</param>
		/// <seealso cref="M:Warn(object,Exception)" />
		/// <seealso cref="P:log4net.ILog.IsWarnEnabled" />
		// Token: 0x060003E7 RID: 999
		void Warn(object message);

		/// <summary>
		/// Log a message object with the <see cref="F:log4net.Core.Level.Warn" /> level including
		/// the stack trace of the <see cref="T:System.Exception" /> passed
		/// as a parameter.
		/// </summary>
		/// <param name="message">The message object to log.</param>
		/// <param name="exception">The exception to log, including its stack trace.</param>
		/// <remarks>
		/// <para>
		/// See the <see cref="M:Warn(object)" /> form for more detailed information.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Warn(object)" />
		/// <seealso cref="P:log4net.ILog.IsWarnEnabled" />
		// Token: 0x060003E8 RID: 1000
		void Warn(object message, Exception exception);

		/// <overloads>Log a formatted message string with the <see cref="F:log4net.Core.Level.Warn" /> level.</overloads>
		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Warn" /> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="args">An Object array containing zero or more objects to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Warn(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Warn(object,Exception)" />
		/// <seealso cref="P:log4net.ILog.IsWarnEnabled" />
		// Token: 0x060003E9 RID: 1001
		void WarnFormat(string format, params object[] args);

		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Warn" /> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Warn(object,Exception)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Warn(object)" />
		/// <seealso cref="P:log4net.ILog.IsWarnEnabled" />
		// Token: 0x060003EA RID: 1002
		void WarnFormat(string format, object arg0);

		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Warn" /> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <param name="arg1">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Warn(object,Exception)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Warn(object)" />
		/// <seealso cref="P:log4net.ILog.IsWarnEnabled" />
		// Token: 0x060003EB RID: 1003
		void WarnFormat(string format, object arg0, object arg1);

		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Warn" /> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <param name="arg1">An Object to format</param>
		/// <param name="arg2">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Warn(object,Exception)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Warn(object)" />
		/// <seealso cref="P:log4net.ILog.IsWarnEnabled" />
		// Token: 0x060003EC RID: 1004
		void WarnFormat(string format, object arg0, object arg1, object arg2);

		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Warn" /> level.
		/// </summary>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> that supplies culture-specific formatting information</param>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="args">An Object array containing zero or more objects to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Warn(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Warn(object,Exception)" />
		/// <seealso cref="P:log4net.ILog.IsWarnEnabled" />
		// Token: 0x060003ED RID: 1005
		void WarnFormat(IFormatProvider provider, string format, params object[] args);

		/// <overloads>Log a message object with the <see cref="F:log4net.Core.Level.Error" /> level.</overloads>
		/// <summary>
		/// Logs a message object with the <see cref="F:log4net.Core.Level.Error" /> level.
		/// </summary>
		/// <param name="message">The message object to log.</param>
		/// <remarks>
		/// <para>
		/// This method first checks if this logger is <c>ERROR</c>
		/// enabled by comparing the level of this logger with the 
		/// <see cref="F:log4net.Core.Level.Error" /> level. If this logger is
		/// <c>ERROR</c> enabled, then it converts the message object
		/// (passed as parameter) to a string by invoking the appropriate
		/// <see cref="T:log4net.ObjectRenderer.IObjectRenderer" />. It then 
		/// proceeds to call all the registered appenders in this logger 
		/// and also higher in the hierarchy depending on the value of the 
		/// additivity flag.
		/// </para>
		/// <para><b>WARNING</b> Note that passing an <see cref="T:System.Exception" /> 
		/// to this method will print the name of the <see cref="T:System.Exception" /> 
		/// but no stack trace. To print a stack trace use the 
		/// <see cref="M:Error(object,Exception)" /> form instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Error(object,Exception)" />
		/// <seealso cref="P:log4net.ILog.IsErrorEnabled" />
		// Token: 0x060003EE RID: 1006
		void Error(object message);

		/// <summary>
		/// Log a message object with the <see cref="F:log4net.Core.Level.Error" /> level including
		/// the stack trace of the <see cref="T:System.Exception" /> passed
		/// as a parameter.
		/// </summary>
		/// <param name="message">The message object to log.</param>
		/// <param name="exception">The exception to log, including its stack trace.</param>
		/// <remarks>
		/// <para>
		/// See the <see cref="M:Error(object)" /> form for more detailed information.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Error(object)" />
		/// <seealso cref="P:log4net.ILog.IsErrorEnabled" />
		// Token: 0x060003EF RID: 1007
		void Error(object message, Exception exception);

		/// <overloads>Log a formatted message string with the <see cref="F:log4net.Core.Level.Error" /> level.</overloads>
		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Error" /> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="args">An Object array containing zero or more objects to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Error(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Error(object,Exception)" />
		/// <seealso cref="P:log4net.ILog.IsErrorEnabled" />
		// Token: 0x060003F0 RID: 1008
		void ErrorFormat(string format, params object[] args);

		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Error" /> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Error(object,Exception)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Error(object)" />
		/// <seealso cref="P:log4net.ILog.IsErrorEnabled" />
		// Token: 0x060003F1 RID: 1009
		void ErrorFormat(string format, object arg0);

		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Error" /> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <param name="arg1">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Error(object,Exception)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Error(object)" />
		/// <seealso cref="P:log4net.ILog.IsErrorEnabled" />
		// Token: 0x060003F2 RID: 1010
		void ErrorFormat(string format, object arg0, object arg1);

		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Error" /> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <param name="arg1">An Object to format</param>
		/// <param name="arg2">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Error(object,Exception)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Error(object)" />
		/// <seealso cref="P:log4net.ILog.IsErrorEnabled" />
		// Token: 0x060003F3 RID: 1011
		void ErrorFormat(string format, object arg0, object arg1, object arg2);

		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Error" /> level.
		/// </summary>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> that supplies culture-specific formatting information</param>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="args">An Object array containing zero or more objects to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Error(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Error(object,Exception)" />
		/// <seealso cref="P:log4net.ILog.IsErrorEnabled" />
		// Token: 0x060003F4 RID: 1012
		void ErrorFormat(IFormatProvider provider, string format, params object[] args);

		/// <overloads>Log a message object with the <see cref="F:log4net.Core.Level.Fatal" /> level.</overloads>
		/// <summary>
		/// Log a message object with the <see cref="F:log4net.Core.Level.Fatal" /> level.
		/// </summary>
		/// <remarks>
		/// <para>
		/// This method first checks if this logger is <c>FATAL</c>
		/// enabled by comparing the level of this logger with the 
		/// <see cref="F:log4net.Core.Level.Fatal" /> level. If this logger is
		/// <c>FATAL</c> enabled, then it converts the message object
		/// (passed as parameter) to a string by invoking the appropriate
		/// <see cref="T:log4net.ObjectRenderer.IObjectRenderer" />. It then 
		/// proceeds to call all the registered appenders in this logger 
		/// and also higher in the hierarchy depending on the value of the 
		/// additivity flag.
		/// </para>
		/// <para><b>WARNING</b> Note that passing an <see cref="T:System.Exception" /> 
		/// to this method will print the name of the <see cref="T:System.Exception" /> 
		/// but no stack trace. To print a stack trace use the 
		/// <see cref="M:Fatal(object,Exception)" /> form instead.
		/// </para>
		/// </remarks>
		/// <param name="message">The message object to log.</param>
		/// <seealso cref="M:Fatal(object,Exception)" />
		/// <seealso cref="P:log4net.ILog.IsFatalEnabled" />
		// Token: 0x060003F5 RID: 1013
		void Fatal(object message);

		/// <summary>
		/// Log a message object with the <see cref="F:log4net.Core.Level.Fatal" /> level including
		/// the stack trace of the <see cref="T:System.Exception" /> passed
		/// as a parameter.
		/// </summary>
		/// <param name="message">The message object to log.</param>
		/// <param name="exception">The exception to log, including its stack trace.</param>
		/// <remarks>
		/// <para>
		/// See the <see cref="M:Fatal(object)" /> form for more detailed information.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Fatal(object)" />
		/// <seealso cref="P:log4net.ILog.IsFatalEnabled" />
		// Token: 0x060003F6 RID: 1014
		void Fatal(object message, Exception exception);

		/// <overloads>Log a formatted message string with the <see cref="F:log4net.Core.Level.Fatal" /> level.</overloads>
		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Fatal" /> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="args">An Object array containing zero or more objects to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Fatal(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Fatal(object,Exception)" />
		/// <seealso cref="P:log4net.ILog.IsFatalEnabled" />
		// Token: 0x060003F7 RID: 1015
		void FatalFormat(string format, params object[] args);

		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Fatal" /> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Fatal(object,Exception)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Fatal(object)" />
		/// <seealso cref="P:log4net.ILog.IsFatalEnabled" />
		// Token: 0x060003F8 RID: 1016
		void FatalFormat(string format, object arg0);

		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Fatal" /> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <param name="arg1">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Fatal(object,Exception)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Fatal(object)" />
		/// <seealso cref="P:log4net.ILog.IsFatalEnabled" />
		// Token: 0x060003F9 RID: 1017
		void FatalFormat(string format, object arg0, object arg1);

		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Fatal" /> level.
		/// </summary>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="arg0">An Object to format</param>
		/// <param name="arg1">An Object to format</param>
		/// <param name="arg2">An Object to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Fatal(object,Exception)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Fatal(object)" />
		/// <seealso cref="P:log4net.ILog.IsFatalEnabled" />
		// Token: 0x060003FA RID: 1018
		void FatalFormat(string format, object arg0, object arg1, object arg2);

		/// <summary>
		/// Logs a formatted message string with the <see cref="F:log4net.Core.Level.Fatal" /> level.
		/// </summary>
		/// <param name="provider">An <see cref="T:System.IFormatProvider" /> that supplies culture-specific formatting information</param>
		/// <param name="format">A String containing zero or more format items</param>
		/// <param name="args">An Object array containing zero or more objects to format</param>
		/// <remarks>
		/// <para>
		/// The message is formatted using the <c>String.Format</c> method. See
		/// <see cref="M:String.Format(string, object[])" /> for details of the syntax of the format string and the behavior
		/// of the formatting.
		/// </para>
		/// <para>
		/// This method does not take an <see cref="T:System.Exception" /> object to include in the
		/// log event. To pass an <see cref="T:System.Exception" /> use one of the <see cref="M:Fatal(object)" />
		/// methods instead.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Fatal(object,Exception)" />
		/// <seealso cref="P:log4net.ILog.IsFatalEnabled" />
		// Token: 0x060003FB RID: 1019
		void FatalFormat(IFormatProvider provider, string format, params object[] args);

		/// <summary>
		/// Checks if this logger is enabled for the <see cref="F:log4net.Core.Level.Debug" /> level.
		/// </summary>
		/// <value>
		/// <c>true</c> if this logger is enabled for <see cref="F:log4net.Core.Level.Debug" /> events, <c>false</c> otherwise.
		/// </value>
		/// <remarks>
		/// <para>
		/// This function is intended to lessen the computational cost of
		/// disabled log debug statements.
		/// </para>
		/// <para> For some ILog interface <c>log</c>, when you write:</para>
		/// <code lang="C#">
		/// log.Debug("This is entry number: " + i );
		/// </code>
		/// <para>
		/// You incur the cost constructing the message, string construction and concatenation in
		/// this case, regardless of whether the message is logged or not.
		/// </para>
		/// <para>
		/// If you are worried about speed (who isn't), then you should write:
		/// </para>
		/// <code lang="C#">
		/// if (log.IsDebugEnabled)
		/// { 
		///     log.Debug("This is entry number: " + i );
		/// }
		/// </code>
		/// <para>
		/// This way you will not incur the cost of parameter
		/// construction if debugging is disabled for <c>log</c>. On
		/// the other hand, if the <c>log</c> is debug enabled, you
		/// will incur the cost of evaluating whether the logger is debug
		/// enabled twice. Once in <see cref="P:log4net.ILog.IsDebugEnabled" /> and once in
		/// the <see cref="M:Debug(object)" />.  This is an insignificant overhead
		/// since evaluating a logger takes about 1% of the time it
		/// takes to actually log. This is the preferred style of logging.
		/// </para>
		/// <para>Alternatively if your logger is available statically then the is debug
		/// enabled state can be stored in a static variable like this:
		/// </para>
		/// <code lang="C#">
		/// private static readonly bool isDebugEnabled = log.IsDebugEnabled;
		/// </code>
		/// <para>
		/// Then when you come to log you can write:
		/// </para>
		/// <code lang="C#">
		/// if (isDebugEnabled)
		/// { 
		///     log.Debug("This is entry number: " + i );
		/// }
		/// </code>
		/// <para>
		/// This way the debug enabled state is only queried once
		/// when the class is loaded. Using a <c>private static readonly</c>
		/// variable is the most efficient because it is a run time constant
		/// and can be heavily optimized by the JIT compiler.
		/// </para>
		/// <para>
		/// Of course if you use a static readonly variable to
		/// hold the enabled state of the logger then you cannot
		/// change the enabled state at runtime to vary the logging
		/// that is produced. You have to decide if you need absolute
		/// speed or runtime flexibility.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Debug(object)" />
		/// <seealso cref="M:DebugFormat(IFormatProvider, string, object[])" />
		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060003FC RID: 1020
		bool IsDebugEnabled { get; }

		/// <summary>
		/// Checks if this logger is enabled for the <see cref="F:log4net.Core.Level.Info" /> level.
		/// </summary>
		/// <value>
		/// <c>true</c> if this logger is enabled for <see cref="F:log4net.Core.Level.Info" /> events, <c>false</c> otherwise.
		/// </value>
		/// <remarks>
		/// For more information see <see cref="P:log4net.ILog.IsDebugEnabled" />.
		/// </remarks>
		/// <seealso cref="M:Info(object)" />
		/// <seealso cref="M:InfoFormat(IFormatProvider, string, object[])" />
		/// <seealso cref="P:log4net.ILog.IsDebugEnabled" />
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060003FD RID: 1021
		bool IsInfoEnabled { get; }

		/// <summary>
		/// Checks if this logger is enabled for the <see cref="F:log4net.Core.Level.Warn" /> level.
		/// </summary>
		/// <value>
		/// <c>true</c> if this logger is enabled for <see cref="F:log4net.Core.Level.Warn" /> events, <c>false</c> otherwise.
		/// </value>
		/// <remarks>
		/// For more information see <see cref="P:log4net.ILog.IsDebugEnabled" />.
		/// </remarks>
		/// <seealso cref="M:Warn(object)" />
		/// <seealso cref="M:WarnFormat(IFormatProvider, string, object[])" />
		/// <seealso cref="P:log4net.ILog.IsDebugEnabled" />
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060003FE RID: 1022
		bool IsWarnEnabled { get; }

		/// <summary>
		/// Checks if this logger is enabled for the <see cref="F:log4net.Core.Level.Error" /> level.
		/// </summary>
		/// <value>
		/// <c>true</c> if this logger is enabled for <see cref="F:log4net.Core.Level.Error" /> events, <c>false</c> otherwise.
		/// </value>
		/// <remarks>
		/// For more information see <see cref="P:log4net.ILog.IsDebugEnabled" />.
		/// </remarks>
		/// <seealso cref="M:Error(object)" />
		/// <seealso cref="M:ErrorFormat(IFormatProvider, string, object[])" />
		/// <seealso cref="P:log4net.ILog.IsDebugEnabled" />
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060003FF RID: 1023
		bool IsErrorEnabled { get; }

		/// <summary>
		/// Checks if this logger is enabled for the <see cref="F:log4net.Core.Level.Fatal" /> level.
		/// </summary>
		/// <value>
		/// <c>true</c> if this logger is enabled for <see cref="F:log4net.Core.Level.Fatal" /> events, <c>false</c> otherwise.
		/// </value>
		/// <remarks>
		/// For more information see <see cref="P:log4net.ILog.IsDebugEnabled" />.
		/// </remarks>
		/// <seealso cref="M:Fatal(object)" />
		/// <seealso cref="M:FatalFormat(IFormatProvider, string, object[])" />
		/// <seealso cref="P:log4net.ILog.IsDebugEnabled" />
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000400 RID: 1024
		bool IsFatalEnabled { get; }
	}
}
