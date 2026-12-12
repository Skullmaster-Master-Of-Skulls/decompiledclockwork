using System;
using System.Reflection;
using log4net.Appender;
using log4net.Core;
using log4net.Repository;

namespace log4net
{
	/// <summary>
	/// This class is used by client applications to request logger instances.
	/// </summary>
	/// <remarks>
	/// <para>
	/// This class has static methods that are used by a client to request
	/// a logger instance. The <see cref="M:GetLogger(string)" /> method is 
	/// used to retrieve a logger.
	/// </para>
	/// <para>
	/// See the <see cref="T:log4net.ILog" /> interface for more details.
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
	/// <threadsafety static="true" instance="true" />
	/// <seealso cref="T:log4net.ILog" />
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x02000124 RID: 292
	public sealed class LogManager
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:log4net.LogManager" /> class. 
		/// </summary>
		/// <remarks>
		/// Uses a private access modifier to prevent instantiation of this class.
		/// </remarks>
		// Token: 0x06000877 RID: 2167 RVA: 0x0001A085 File Offset: 0x00018285
		private LogManager()
		{
		}

		/// <overloads>Returns the named logger if it exists.</overloads>
		/// <summary>
		/// Returns the named logger if it exists.
		/// </summary>
		/// <remarks>
		/// <para>
		/// If the named logger exists (in the default repository) then it
		/// returns a reference to the logger, otherwise it returns <c>null</c>.
		/// </para>
		/// </remarks>
		/// <param name="name">The fully qualified logger name to look for.</param>
		/// <returns>The logger found, or <c>null</c> if no logger could be found.</returns>
		// Token: 0x06000878 RID: 2168 RVA: 0x0001A08D File Offset: 0x0001828D
		public static ILog Exists(string name)
		{
			return LogManager.Exists(Assembly.GetCallingAssembly(), name);
		}

		/// <overloads>Get the currently defined loggers.</overloads>
		/// <summary>
		/// Returns all the currently defined loggers in the default repository.
		/// </summary>
		/// <remarks>
		/// <para>The root logger is <b>not</b> included in the returned array.</para>
		/// </remarks>
		/// <returns>All the defined loggers.</returns>
		// Token: 0x06000879 RID: 2169 RVA: 0x0001A09A File Offset: 0x0001829A
		public static ILog[] GetCurrentLoggers()
		{
			return LogManager.GetCurrentLoggers(Assembly.GetCallingAssembly());
		}

		/// <overloads>Get or create a logger.</overloads>
		/// <summary>
		/// Retrieves or creates a named logger.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Retrieves a logger named as the <paramref name="name" />
		/// parameter. If the named logger already exists, then the
		/// existing instance will be returned. Otherwise, a new instance is
		/// created.
		/// </para>
		/// <para>By default, loggers do not have a set level but inherit
		/// it from the hierarchy. This is one of the central features of
		/// log4net.
		/// </para>
		/// </remarks>
		/// <param name="name">The name of the logger to retrieve.</param>
		/// <returns>The logger with the name specified.</returns>
		// Token: 0x0600087A RID: 2170 RVA: 0x0001A0A6 File Offset: 0x000182A6
		public static ILog GetLogger(string name)
		{
			return LogManager.GetLogger(Assembly.GetCallingAssembly(), name);
		}

		/// <summary>
		/// Returns the named logger if it exists.
		/// </summary>
		/// <remarks>
		/// <para>
		/// If the named logger exists (in the specified repository) then it
		/// returns a reference to the logger, otherwise it returns
		/// <c>null</c>.
		/// </para>
		/// </remarks>
		/// <param name="repository">The repository to lookup in.</param>
		/// <param name="name">The fully qualified logger name to look for.</param>
		/// <returns>
		/// The logger found, or <c>null</c> if the logger doesn't exist in the specified 
		/// repository.
		/// </returns>
		// Token: 0x0600087B RID: 2171 RVA: 0x0001A0B3 File Offset: 0x000182B3
		public static ILog Exists(string repository, string name)
		{
			return LogManager.WrapLogger(LoggerManager.Exists(repository, name));
		}

		/// <summary>
		/// Returns the named logger if it exists.
		/// </summary>
		/// <remarks>
		/// <para>
		/// If the named logger exists (in the repository for the specified assembly) then it
		/// returns a reference to the logger, otherwise it returns
		/// <c>null</c>.
		/// </para>
		/// </remarks>
		/// <param name="repositoryAssembly">The assembly to use to lookup the repository.</param>
		/// <param name="name">The fully qualified logger name to look for.</param>
		/// <returns>
		/// The logger, or <c>null</c> if the logger doesn't exist in the specified
		/// assembly's repository.
		/// </returns>
		// Token: 0x0600087C RID: 2172 RVA: 0x0001A0C1 File Offset: 0x000182C1
		public static ILog Exists(Assembly repositoryAssembly, string name)
		{
			return LogManager.WrapLogger(LoggerManager.Exists(repositoryAssembly, name));
		}

		/// <summary>
		/// Returns all the currently defined loggers in the specified repository.
		/// </summary>
		/// <param name="repository">The repository to lookup in.</param>
		/// <remarks>
		/// The root logger is <b>not</b> included in the returned array.
		/// </remarks>
		/// <returns>All the defined loggers.</returns>
		// Token: 0x0600087D RID: 2173 RVA: 0x0001A0CF File Offset: 0x000182CF
		public static ILog[] GetCurrentLoggers(string repository)
		{
			return LogManager.WrapLoggers(LoggerManager.GetCurrentLoggers(repository));
		}

		/// <summary>
		/// Returns all the currently defined loggers in the specified assembly's repository.
		/// </summary>
		/// <param name="repositoryAssembly">The assembly to use to lookup the repository.</param>
		/// <remarks>
		/// The root logger is <b>not</b> included in the returned array.
		/// </remarks>
		/// <returns>All the defined loggers.</returns>
		// Token: 0x0600087E RID: 2174 RVA: 0x0001A0DC File Offset: 0x000182DC
		public static ILog[] GetCurrentLoggers(Assembly repositoryAssembly)
		{
			return LogManager.WrapLoggers(LoggerManager.GetCurrentLoggers(repositoryAssembly));
		}

		/// <summary>
		/// Retrieves or creates a named logger.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Retrieve a logger named as the <paramref name="name" />
		/// parameter. If the named logger already exists, then the
		/// existing instance will be returned. Otherwise, a new instance is
		/// created.
		/// </para>
		/// <para>
		/// By default, loggers do not have a set level but inherit
		/// it from the hierarchy. This is one of the central features of
		/// log4net.
		/// </para>
		/// </remarks>
		/// <param name="repository">The repository to lookup in.</param>
		/// <param name="name">The name of the logger to retrieve.</param>
		/// <returns>The logger with the name specified.</returns>
		// Token: 0x0600087F RID: 2175 RVA: 0x0001A0E9 File Offset: 0x000182E9
		public static ILog GetLogger(string repository, string name)
		{
			return LogManager.WrapLogger(LoggerManager.GetLogger(repository, name));
		}

		/// <summary>
		/// Retrieves or creates a named logger.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Retrieve a logger named as the <paramref name="name" />
		/// parameter. If the named logger already exists, then the
		/// existing instance will be returned. Otherwise, a new instance is
		/// created.
		/// </para>
		/// <para>
		/// By default, loggers do not have a set level but inherit
		/// it from the hierarchy. This is one of the central features of
		/// log4net.
		/// </para>
		/// </remarks>
		/// <param name="repositoryAssembly">The assembly to use to lookup the repository.</param>
		/// <param name="name">The name of the logger to retrieve.</param>
		/// <returns>The logger with the name specified.</returns>
		// Token: 0x06000880 RID: 2176 RVA: 0x0001A0F7 File Offset: 0x000182F7
		public static ILog GetLogger(Assembly repositoryAssembly, string name)
		{
			return LogManager.WrapLogger(LoggerManager.GetLogger(repositoryAssembly, name));
		}

		/// <summary>
		/// Shorthand for <see cref="M:LogManager.GetLogger(string)" />.
		/// </summary>
		/// <remarks>
		/// Get the logger for the fully qualified name of the type specified.
		/// </remarks>
		/// <param name="type">The full name of <paramref name="type" /> will be used as the name of the logger to retrieve.</param>
		/// <returns>The logger with the name specified.</returns>
		// Token: 0x06000881 RID: 2177 RVA: 0x0001A105 File Offset: 0x00018305
		public static ILog GetLogger(Type type)
		{
			return LogManager.GetLogger(Assembly.GetCallingAssembly(), type.FullName);
		}

		/// <summary>
		/// Shorthand for <see cref="M:LogManager.GetLogger(string)" />.
		/// </summary>
		/// <remarks>
		/// Gets the logger for the fully qualified name of the type specified.
		/// </remarks>
		/// <param name="repository">The repository to lookup in.</param>
		/// <param name="type">The full name of <paramref name="type" /> will be used as the name of the logger to retrieve.</param>
		/// <returns>The logger with the name specified.</returns>
		// Token: 0x06000882 RID: 2178 RVA: 0x0001A117 File Offset: 0x00018317
		public static ILog GetLogger(string repository, Type type)
		{
			return LogManager.WrapLogger(LoggerManager.GetLogger(repository, type));
		}

		/// <summary>
		/// Shorthand for <see cref="M:LogManager.GetLogger(string)" />.
		/// </summary>
		/// <remarks>
		/// Gets the logger for the fully qualified name of the type specified.
		/// </remarks>
		/// <param name="repositoryAssembly">The assembly to use to lookup the repository.</param>
		/// <param name="type">The full name of <paramref name="type" /> will be used as the name of the logger to retrieve.</param>
		/// <returns>The logger with the name specified.</returns>
		// Token: 0x06000883 RID: 2179 RVA: 0x0001A125 File Offset: 0x00018325
		public static ILog GetLogger(Assembly repositoryAssembly, Type type)
		{
			return LogManager.WrapLogger(LoggerManager.GetLogger(repositoryAssembly, type));
		}

		/// <summary>
		/// Shuts down the log4net system.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Calling this method will <b>safely</b> close and remove all
		/// appenders in all the loggers including root contained in all the
		/// default repositories.
		/// </para>
		/// <para>
		/// Some appenders need to be closed before the application exists. 
		/// Otherwise, pending logging events might be lost.
		/// </para>
		/// <para>The <c>shutdown</c> method is careful to close nested
		/// appenders before closing regular appenders. This is allows
		/// configurations where a regular appender is attached to a logger
		/// and again to a nested appender.
		/// </para>
		/// </remarks>
		// Token: 0x06000884 RID: 2180 RVA: 0x0001A133 File Offset: 0x00018333
		public static void Shutdown()
		{
			LoggerManager.Shutdown();
		}

		/// <overloads>Shutdown a logger repository.</overloads>
		/// <summary>
		/// Shuts down the default repository.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Calling this method will <b>safely</b> close and remove all
		/// appenders in all the loggers including root contained in the
		/// default repository.
		/// </para>
		/// <para>Some appenders need to be closed before the application exists. 
		/// Otherwise, pending logging events might be lost.
		/// </para>
		/// <para>The <c>shutdown</c> method is careful to close nested
		/// appenders before closing regular appenders. This is allows
		/// configurations where a regular appender is attached to a logger
		/// and again to a nested appender.
		/// </para>
		/// </remarks>
		// Token: 0x06000885 RID: 2181 RVA: 0x0001A13A File Offset: 0x0001833A
		public static void ShutdownRepository()
		{
			LogManager.ShutdownRepository(Assembly.GetCallingAssembly());
		}

		/// <summary>
		/// Shuts down the repository for the repository specified.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Calling this method will <b>safely</b> close and remove all
		/// appenders in all the loggers including root contained in the
		/// <paramref name="repository" /> specified.
		/// </para>
		/// <para>
		/// Some appenders need to be closed before the application exists. 
		/// Otherwise, pending logging events might be lost.
		/// </para>
		/// <para>The <c>shutdown</c> method is careful to close nested
		/// appenders before closing regular appenders. This is allows
		/// configurations where a regular appender is attached to a logger
		/// and again to a nested appender.
		/// </para>
		/// </remarks>
		/// <param name="repository">The repository to shutdown.</param>
		// Token: 0x06000886 RID: 2182 RVA: 0x0001A146 File Offset: 0x00018346
		public static void ShutdownRepository(string repository)
		{
			LoggerManager.ShutdownRepository(repository);
		}

		/// <summary>
		/// Shuts down the repository specified.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Calling this method will <b>safely</b> close and remove all
		/// appenders in all the loggers including root contained in the
		/// repository. The repository is looked up using
		/// the <paramref name="repositoryAssembly" /> specified.
		/// </para>
		/// <para>
		/// Some appenders need to be closed before the application exists. 
		/// Otherwise, pending logging events might be lost.
		/// </para>
		/// <para>
		/// The <c>shutdown</c> method is careful to close nested
		/// appenders before closing regular appenders. This is allows
		/// configurations where a regular appender is attached to a logger
		/// and again to a nested appender.
		/// </para>
		/// </remarks>
		/// <param name="repositoryAssembly">The assembly to use to lookup the repository.</param>
		// Token: 0x06000887 RID: 2183 RVA: 0x0001A14E File Offset: 0x0001834E
		public static void ShutdownRepository(Assembly repositoryAssembly)
		{
			LoggerManager.ShutdownRepository(repositoryAssembly);
		}

		/// <overloads>Reset the configuration of a repository</overloads>
		/// <summary>
		/// Resets all values contained in this repository instance to their defaults.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Resets all values contained in the repository instance to their
		/// defaults.  This removes all appenders from all loggers, sets
		/// the level of all non-root loggers to <c>null</c>,
		/// sets their additivity flag to <c>true</c> and sets the level
		/// of the root logger to <see cref="F:log4net.Core.Level.Debug" />. Moreover,
		/// message disabling is set to its default "off" value.
		/// </para>		
		/// </remarks>
		// Token: 0x06000888 RID: 2184 RVA: 0x0001A156 File Offset: 0x00018356
		public static void ResetConfiguration()
		{
			LogManager.ResetConfiguration(Assembly.GetCallingAssembly());
		}

		/// <summary>
		/// Resets all values contained in this repository instance to their defaults.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Reset all values contained in the repository instance to their
		/// defaults.  This removes all appenders from all loggers, sets
		/// the level of all non-root loggers to <c>null</c>,
		/// sets their additivity flag to <c>true</c> and sets the level
		/// of the root logger to <see cref="F:log4net.Core.Level.Debug" />. Moreover,
		/// message disabling is set to its default "off" value.
		/// </para>		
		/// </remarks>
		/// <param name="repository">The repository to reset.</param>
		// Token: 0x06000889 RID: 2185 RVA: 0x0001A162 File Offset: 0x00018362
		public static void ResetConfiguration(string repository)
		{
			LoggerManager.ResetConfiguration(repository);
		}

		/// <summary>
		/// Resets all values contained in this repository instance to their defaults.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Reset all values contained in the repository instance to their
		/// defaults.  This removes all appenders from all loggers, sets
		/// the level of all non-root loggers to <c>null</c>,
		/// sets their additivity flag to <c>true</c> and sets the level
		/// of the root logger to <see cref="F:log4net.Core.Level.Debug" />. Moreover,
		/// message disabling is set to its default "off" value.
		/// </para>		
		/// </remarks>
		/// <param name="repositoryAssembly">The assembly to use to lookup the repository to reset.</param>
		// Token: 0x0600088A RID: 2186 RVA: 0x0001A16A File Offset: 0x0001836A
		public static void ResetConfiguration(Assembly repositoryAssembly)
		{
			LoggerManager.ResetConfiguration(repositoryAssembly);
		}

		/// <overloads>Get the logger repository.</overloads>
		/// <summary>
		/// Returns the default <see cref="T:log4net.Repository.ILoggerRepository" /> instance.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Gets the <see cref="T:log4net.Repository.ILoggerRepository" /> for the repository specified
		/// by the callers assembly (<see cref="M:Assembly.GetCallingAssembly()" />).
		/// </para>
		/// </remarks>
		/// <returns>The <see cref="T:log4net.Repository.ILoggerRepository" /> instance for the default repository.</returns>
		// Token: 0x0600088B RID: 2187 RVA: 0x0001A172 File Offset: 0x00018372
		[Obsolete("Use GetRepository instead of GetLoggerRepository")]
		public static ILoggerRepository GetLoggerRepository()
		{
			return LogManager.GetRepository(Assembly.GetCallingAssembly());
		}

		/// <summary>
		/// Returns the default <see cref="T:log4net.Repository.ILoggerRepository" /> instance.
		/// </summary>
		/// <returns>The default <see cref="T:log4net.Repository.ILoggerRepository" /> instance.</returns>
		/// <remarks>
		/// <para>
		/// Gets the <see cref="T:log4net.Repository.ILoggerRepository" /> for the repository specified
		/// by the <paramref name="repository" /> argument.
		/// </para>
		/// </remarks>
		/// <param name="repository">The repository to lookup in.</param>
		// Token: 0x0600088C RID: 2188 RVA: 0x0001A17E File Offset: 0x0001837E
		[Obsolete("Use GetRepository instead of GetLoggerRepository")]
		public static ILoggerRepository GetLoggerRepository(string repository)
		{
			return LogManager.GetRepository(repository);
		}

		/// <summary>
		/// Returns the default <see cref="T:log4net.Repository.ILoggerRepository" /> instance.
		/// </summary>
		/// <returns>The default <see cref="T:log4net.Repository.ILoggerRepository" /> instance.</returns>
		/// <remarks>
		/// <para>
		/// Gets the <see cref="T:log4net.Repository.ILoggerRepository" /> for the repository specified
		/// by the <paramref name="repositoryAssembly" /> argument.
		/// </para>
		/// </remarks>
		/// <param name="repositoryAssembly">The assembly to use to lookup the repository.</param>
		// Token: 0x0600088D RID: 2189 RVA: 0x0001A186 File Offset: 0x00018386
		[Obsolete("Use GetRepository instead of GetLoggerRepository")]
		public static ILoggerRepository GetLoggerRepository(Assembly repositoryAssembly)
		{
			return LogManager.GetRepository(repositoryAssembly);
		}

		/// <overloads>Get a logger repository.</overloads>
		/// <summary>
		/// Returns the default <see cref="T:log4net.Repository.ILoggerRepository" /> instance.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Gets the <see cref="T:log4net.Repository.ILoggerRepository" /> for the repository specified
		/// by the callers assembly (<see cref="M:Assembly.GetCallingAssembly()" />).
		/// </para>
		/// </remarks>
		/// <returns>The <see cref="T:log4net.Repository.ILoggerRepository" /> instance for the default repository.</returns>
		// Token: 0x0600088E RID: 2190 RVA: 0x0001A18E File Offset: 0x0001838E
		public static ILoggerRepository GetRepository()
		{
			return LogManager.GetRepository(Assembly.GetCallingAssembly());
		}

		/// <summary>
		/// Returns the default <see cref="T:log4net.Repository.ILoggerRepository" /> instance.
		/// </summary>
		/// <returns>The default <see cref="T:log4net.Repository.ILoggerRepository" /> instance.</returns>
		/// <remarks>
		/// <para>
		/// Gets the <see cref="T:log4net.Repository.ILoggerRepository" /> for the repository specified
		/// by the <paramref name="repository" /> argument.
		/// </para>
		/// </remarks>
		/// <param name="repository">The repository to lookup in.</param>
		// Token: 0x0600088F RID: 2191 RVA: 0x0001A19A File Offset: 0x0001839A
		public static ILoggerRepository GetRepository(string repository)
		{
			return LoggerManager.GetRepository(repository);
		}

		/// <summary>
		/// Returns the default <see cref="T:log4net.Repository.ILoggerRepository" /> instance.
		/// </summary>
		/// <returns>The default <see cref="T:log4net.Repository.ILoggerRepository" /> instance.</returns>
		/// <remarks>
		/// <para>
		/// Gets the <see cref="T:log4net.Repository.ILoggerRepository" /> for the repository specified
		/// by the <paramref name="repositoryAssembly" /> argument.
		/// </para>
		/// </remarks>
		/// <param name="repositoryAssembly">The assembly to use to lookup the repository.</param>
		// Token: 0x06000890 RID: 2192 RVA: 0x0001A1A2 File Offset: 0x000183A2
		public static ILoggerRepository GetRepository(Assembly repositoryAssembly)
		{
			return LoggerManager.GetRepository(repositoryAssembly);
		}

		/// <overloads>Create a domain</overloads>
		/// <summary>
		/// Creates a repository with the specified repository type.
		/// </summary>
		/// <remarks>
		/// <para>
		/// <b>CreateDomain is obsolete. Use CreateRepository instead of CreateDomain.</b>
		/// </para>
		/// <para>
		/// The <see cref="T:log4net.Repository.ILoggerRepository" /> created will be associated with the repository
		/// specified such that a call to <see cref="M:GetRepository()" /> will return 
		/// the same repository instance.
		/// </para>
		/// </remarks>
		/// <param name="repositoryType">A <see cref="T:System.Type" /> that implements <see cref="T:log4net.Repository.ILoggerRepository" />
		/// and has a no arg constructor. An instance of this type will be created to act
		/// as the <see cref="T:log4net.Repository.ILoggerRepository" /> for the repository specified.</param>
		/// <returns>The <see cref="T:log4net.Repository.ILoggerRepository" /> created for the repository.</returns>
		// Token: 0x06000891 RID: 2193 RVA: 0x0001A1AA File Offset: 0x000183AA
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(Type repositoryType)
		{
			return LogManager.CreateRepository(Assembly.GetCallingAssembly(), repositoryType);
		}

		/// <overloads>Create a logger repository.</overloads>
		/// <summary>
		/// Creates a repository with the specified repository type.
		/// </summary>
		/// <param name="repositoryType">A <see cref="T:System.Type" /> that implements <see cref="T:log4net.Repository.ILoggerRepository" />
		/// and has a no arg constructor. An instance of this type will be created to act
		/// as the <see cref="T:log4net.Repository.ILoggerRepository" /> for the repository specified.</param>
		/// <returns>The <see cref="T:log4net.Repository.ILoggerRepository" /> created for the repository.</returns>
		/// <remarks>
		/// <para>
		/// The <see cref="T:log4net.Repository.ILoggerRepository" /> created will be associated with the repository
		/// specified such that a call to <see cref="M:GetRepository()" /> will return 
		/// the same repository instance.
		/// </para>
		/// </remarks>
		// Token: 0x06000892 RID: 2194 RVA: 0x0001A1B7 File Offset: 0x000183B7
		public static ILoggerRepository CreateRepository(Type repositoryType)
		{
			return LogManager.CreateRepository(Assembly.GetCallingAssembly(), repositoryType);
		}

		/// <summary>
		/// Creates a repository with the specified name.
		/// </summary>
		/// <remarks>
		/// <para>
		/// <b>CreateDomain is obsolete. Use CreateRepository instead of CreateDomain.</b>
		/// </para>
		/// <para>
		/// Creates the default type of <see cref="T:log4net.Repository.ILoggerRepository" /> which is a
		/// <see cref="T:log4net.Repository.Hierarchy.Hierarchy" /> object.
		/// </para>
		/// <para>
		/// The <paramref name="repository" /> name must be unique. Repositories cannot be redefined.
		/// An <see cref="T:System.Exception" /> will be thrown if the repository already exists.
		/// </para>
		/// </remarks>
		/// <param name="repository">The name of the repository, this must be unique amongst repositories.</param>
		/// <returns>The <see cref="T:log4net.Repository.ILoggerRepository" /> created for the repository.</returns>
		/// <exception cref="T:log4net.Core.LogException">The specified repository already exists.</exception>
		// Token: 0x06000893 RID: 2195 RVA: 0x0001A1C4 File Offset: 0x000183C4
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(string repository)
		{
			return LoggerManager.CreateRepository(repository);
		}

		/// <summary>
		/// Creates a repository with the specified name.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Creates the default type of <see cref="T:log4net.Repository.ILoggerRepository" /> which is a
		/// <see cref="T:log4net.Repository.Hierarchy.Hierarchy" /> object.
		/// </para>
		/// <para>
		/// The <paramref name="repository" /> name must be unique. Repositories cannot be redefined.
		/// An <see cref="T:System.Exception" /> will be thrown if the repository already exists.
		/// </para>
		/// </remarks>
		/// <param name="repository">The name of the repository, this must be unique amongst repositories.</param>
		/// <returns>The <see cref="T:log4net.Repository.ILoggerRepository" /> created for the repository.</returns>
		/// <exception cref="T:log4net.Core.LogException">The specified repository already exists.</exception>
		// Token: 0x06000894 RID: 2196 RVA: 0x0001A1CC File Offset: 0x000183CC
		public static ILoggerRepository CreateRepository(string repository)
		{
			return LoggerManager.CreateRepository(repository);
		}

		/// <summary>
		/// Creates a repository with the specified name and repository type.
		/// </summary>
		/// <remarks>
		/// <para>
		/// <b>CreateDomain is obsolete. Use CreateRepository instead of CreateDomain.</b>
		/// </para>
		/// <para>
		/// The <paramref name="repository" /> name must be unique. Repositories cannot be redefined.
		/// An <see cref="T:System.Exception" /> will be thrown if the repository already exists.
		/// </para>
		/// </remarks>
		/// <param name="repository">The name of the repository, this must be unique to the repository.</param>
		/// <param name="repositoryType">A <see cref="T:System.Type" /> that implements <see cref="T:log4net.Repository.ILoggerRepository" />
		/// and has a no arg constructor. An instance of this type will be created to act
		/// as the <see cref="T:log4net.Repository.ILoggerRepository" /> for the repository specified.</param>
		/// <returns>The <see cref="T:log4net.Repository.ILoggerRepository" /> created for the repository.</returns>
		/// <exception cref="T:log4net.Core.LogException">The specified repository already exists.</exception>
		// Token: 0x06000895 RID: 2197 RVA: 0x0001A1D4 File Offset: 0x000183D4
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(string repository, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repository, repositoryType);
		}

		/// <summary>
		/// Creates a repository with the specified name and repository type.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The <paramref name="repository" /> name must be unique. Repositories cannot be redefined.
		/// An <see cref="T:System.Exception" /> will be thrown if the repository already exists.
		/// </para>
		/// </remarks>
		/// <param name="repository">The name of the repository, this must be unique to the repository.</param>
		/// <param name="repositoryType">A <see cref="T:System.Type" /> that implements <see cref="T:log4net.Repository.ILoggerRepository" />
		/// and has a no arg constructor. An instance of this type will be created to act
		/// as the <see cref="T:log4net.Repository.ILoggerRepository" /> for the repository specified.</param>
		/// <returns>The <see cref="T:log4net.Repository.ILoggerRepository" /> created for the repository.</returns>
		/// <exception cref="T:log4net.Core.LogException">The specified repository already exists.</exception>
		// Token: 0x06000896 RID: 2198 RVA: 0x0001A1DD File Offset: 0x000183DD
		public static ILoggerRepository CreateRepository(string repository, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repository, repositoryType);
		}

		/// <summary>
		/// Creates a repository for the specified assembly and repository type.
		/// </summary>
		/// <remarks>
		/// <para>
		/// <b>CreateDomain is obsolete. Use CreateRepository instead of CreateDomain.</b>
		/// </para>
		/// <para>
		/// The <see cref="T:log4net.Repository.ILoggerRepository" /> created will be associated with the repository
		/// specified such that a call to <see cref="M:GetRepository(Assembly)" /> with the
		/// same assembly specified will return the same repository instance.
		/// </para>
		/// </remarks>
		/// <param name="repositoryAssembly">The assembly to use to get the name of the repository.</param>
		/// <param name="repositoryType">A <see cref="T:System.Type" /> that implements <see cref="T:log4net.Repository.ILoggerRepository" />
		/// and has a no arg constructor. An instance of this type will be created to act
		/// as the <see cref="T:log4net.Repository.ILoggerRepository" /> for the repository specified.</param>
		/// <returns>The <see cref="T:log4net.Repository.ILoggerRepository" /> created for the repository.</returns>
		// Token: 0x06000897 RID: 2199 RVA: 0x0001A1E6 File Offset: 0x000183E6
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(Assembly repositoryAssembly, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repositoryAssembly, repositoryType);
		}

		/// <summary>
		/// Creates a repository for the specified assembly and repository type.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The <see cref="T:log4net.Repository.ILoggerRepository" /> created will be associated with the repository
		/// specified such that a call to <see cref="M:GetRepository(Assembly)" /> with the
		/// same assembly specified will return the same repository instance.
		/// </para>
		/// </remarks>
		/// <param name="repositoryAssembly">The assembly to use to get the name of the repository.</param>
		/// <param name="repositoryType">A <see cref="T:System.Type" /> that implements <see cref="T:log4net.Repository.ILoggerRepository" />
		/// and has a no arg constructor. An instance of this type will be created to act
		/// as the <see cref="T:log4net.Repository.ILoggerRepository" /> for the repository specified.</param>
		/// <returns>The <see cref="T:log4net.Repository.ILoggerRepository" /> created for the repository.</returns>
		// Token: 0x06000898 RID: 2200 RVA: 0x0001A1EF File Offset: 0x000183EF
		public static ILoggerRepository CreateRepository(Assembly repositoryAssembly, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repositoryAssembly, repositoryType);
		}

		/// <summary>
		/// Gets the list of currently defined repositories.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Get an array of all the <see cref="T:log4net.Repository.ILoggerRepository" /> objects that have been created.
		/// </para>
		/// </remarks>
		/// <returns>An array of all the known <see cref="T:log4net.Repository.ILoggerRepository" /> objects.</returns>
		// Token: 0x06000899 RID: 2201 RVA: 0x0001A1F8 File Offset: 0x000183F8
		public static ILoggerRepository[] GetAllRepositories()
		{
			return LoggerManager.GetAllRepositories();
		}

		/// <summary>
		/// Flushes logging events buffered in all configured appenders in the default repository.
		/// </summary>
		/// <param name="millisecondsTimeout">The maximum time in milliseconds to wait for logging events from asycnhronous appenders to be flushed.</param>
		/// <returns><c>True</c> if all logging events were flushed successfully, else <c>false</c>.</returns>
		// Token: 0x0600089A RID: 2202 RVA: 0x0001A200 File Offset: 0x00018400
		public static bool Flush(int millisecondsTimeout)
		{
			IFlushable flushable = LoggerManager.GetRepository(Assembly.GetCallingAssembly()) as IFlushable;
			return flushable != null && flushable.Flush(millisecondsTimeout);
		}

		/// <summary>
		/// Looks up the wrapper object for the logger specified.
		/// </summary>
		/// <param name="logger">The logger to get the wrapper for.</param>
		/// <returns>The wrapper for the logger specified.</returns>
		// Token: 0x0600089B RID: 2203 RVA: 0x0001A229 File Offset: 0x00018429
		private static ILog WrapLogger(ILogger logger)
		{
			return (ILog)LogManager.s_wrapperMap.GetWrapper(logger);
		}

		/// <summary>
		/// Looks up the wrapper objects for the loggers specified.
		/// </summary>
		/// <param name="loggers">The loggers to get the wrappers for.</param>
		/// <returns>The wrapper objects for the loggers specified.</returns>
		// Token: 0x0600089C RID: 2204 RVA: 0x0001A23C File Offset: 0x0001843C
		private static ILog[] WrapLoggers(ILogger[] loggers)
		{
			ILog[] array = new ILog[loggers.Length];
			for (int i = 0; i < loggers.Length; i++)
			{
				array[i] = LogManager.WrapLogger(loggers[i]);
			}
			return array;
		}

		/// <summary>
		/// Create the <see cref="T:log4net.Core.ILoggerWrapper" /> objects used by
		/// this manager.
		/// </summary>
		/// <param name="logger">The logger to wrap.</param>
		/// <returns>The wrapper for the logger specified.</returns>
		// Token: 0x0600089D RID: 2205 RVA: 0x0001A26C File Offset: 0x0001846C
		private static ILoggerWrapper WrapperCreationHandler(ILogger logger)
		{
			return new LogImpl(logger);
		}

		/// <summary>
		/// The wrapper map to use to hold the <see cref="T:log4net.Core.LogImpl" /> objects.
		/// </summary>
		// Token: 0x0400031A RID: 794
		private static readonly WrapperMap s_wrapperMap = new WrapperMap(new WrapperCreationHandler(LogManager.WrapperCreationHandler));
	}
}
