using System;
using System.Reflection;
using System.Security;
using System.Text;
using log4net.Repository;
using log4net.Repository.Hierarchy;
using log4net.Util;

namespace log4net.Core
{
	/// <summary>
	/// Static manager that controls the creation of repositories
	/// </summary>
	/// <remarks>
	/// <para>
	/// Static manager that controls the creation of repositories
	/// </para>
	/// <para>
	/// This class is used by the wrapper managers (e.g. <see cref="T:log4net.LogManager" />)
	/// to provide access to the <see cref="T:log4net.Core.ILogger" /> objects.
	/// </para>
	/// <para>
	/// This manager also holds the <see cref="T:log4net.Core.IRepositorySelector" /> that is used to
	/// lookup and create repositories. The selector can be set either programmatically using
	/// the <see cref="P:log4net.Core.LoggerManager.RepositorySelector" /> property, or by setting the <c>log4net.RepositorySelector</c>
	/// AppSetting in the applications config file to the fully qualified type name of the
	/// selector to use. 
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x0200006C RID: 108
	public sealed class LoggerManager
	{
		/// <summary>
		/// Private constructor to prevent instances. Only static methods should be used.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Private constructor to prevent instances. Only static methods should be used.
		/// </para>
		/// </remarks>
		// Token: 0x0600038F RID: 911 RVA: 0x0000C464 File Offset: 0x0000A664
		private LoggerManager()
		{
		}

		/// <summary>
		/// Hook the shutdown event
		/// </summary>
		/// <remarks>
		/// <para>
		/// On the full .NET runtime, the static constructor hooks up the 
		/// <c>AppDomain.ProcessExit</c> and <c>AppDomain.DomainUnload</c>&gt; events. 
		/// These are used to shutdown the log4net system as the application exits.
		/// </para>
		/// </remarks>
		// Token: 0x06000390 RID: 912 RVA: 0x0000C46C File Offset: 0x0000A66C
		static LoggerManager()
		{
			try
			{
				LoggerManager.RegisterAppDomainEvents();
			}
			catch (SecurityException)
			{
				LogLog.Debug(LoggerManager.declaringType, "Security Exception (ControlAppDomain LinkDemand) while trying to register Shutdown handler with the AppDomain. LoggerManager.Shutdown() will not be called automatically when the AppDomain exits. It must be called programmatically.");
			}
			LogLog.Debug(LoggerManager.declaringType, LoggerManager.GetVersionInfo());
			string appSetting = SystemInfo.GetAppSetting("log4net.RepositorySelector");
			if (appSetting != null && appSetting.Length > 0)
			{
				Type type = null;
				try
				{
					type = SystemInfo.GetTypeFromString(appSetting, false, true);
				}
				catch (Exception ex)
				{
					LogLog.Error(LoggerManager.declaringType, "Exception while resolving RepositorySelector Type [" + appSetting + "]", ex);
				}
				if (type != null)
				{
					object obj = null;
					try
					{
						obj = Activator.CreateInstance(type);
					}
					catch (Exception ex2)
					{
						LogLog.Error(LoggerManager.declaringType, "Exception while creating RepositorySelector [" + type.FullName + "]", ex2);
					}
					if (obj != null && obj is IRepositorySelector)
					{
						LoggerManager.s_repositorySelector = (IRepositorySelector)obj;
					}
					else
					{
						LogLog.Error(LoggerManager.declaringType, "RepositorySelector Type [" + type.FullName + "] is not an IRepositorySelector");
					}
				}
			}
			if (LoggerManager.s_repositorySelector == null)
			{
				LoggerManager.s_repositorySelector = new DefaultRepositorySelector(typeof(Hierarchy));
			}
		}

		/// <summary>
		/// Register for ProcessExit and DomainUnload events on the AppDomain
		/// </summary>
		/// <remarks>
		/// <para>
		/// This needs to be in a separate method because the events make
		/// a LinkDemand for the ControlAppDomain SecurityPermission. Because
		/// this is a LinkDemand it is demanded at JIT time. Therefore we cannot
		/// catch the exception in the method itself, we have to catch it in the
		/// caller.
		/// </para>
		/// </remarks>
		// Token: 0x06000391 RID: 913 RVA: 0x0000C5AC File Offset: 0x0000A7AC
		private static void RegisterAppDomainEvents()
		{
			AppDomain.CurrentDomain.ProcessExit += LoggerManager.OnProcessExit;
			AppDomain.CurrentDomain.DomainUnload += LoggerManager.OnDomainUnload;
		}

		/// <summary>
		/// Return the default <see cref="T:log4net.Repository.ILoggerRepository" /> instance.
		/// </summary>
		/// <param name="repository">the repository to lookup in</param>
		/// <returns>Return the default <see cref="T:log4net.Repository.ILoggerRepository" /> instance</returns>
		/// <remarks>
		/// <para>
		/// Gets the <see cref="T:log4net.Repository.ILoggerRepository" /> for the repository specified
		/// by the <paramref name="repository" /> argument.
		/// </para>
		/// </remarks>
		// Token: 0x06000392 RID: 914 RVA: 0x0000C5DA File Offset: 0x0000A7DA
		[Obsolete("Use GetRepository instead of GetLoggerRepository")]
		public static ILoggerRepository GetLoggerRepository(string repository)
		{
			return LoggerManager.GetRepository(repository);
		}

		/// <summary>
		/// Returns the default <see cref="T:log4net.Repository.ILoggerRepository" /> instance.
		/// </summary>
		/// <param name="repositoryAssembly">The assembly to use to lookup the repository.</param>
		/// <returns>The default <see cref="T:log4net.Repository.ILoggerRepository" /> instance.</returns>
		// Token: 0x06000393 RID: 915 RVA: 0x0000C5E2 File Offset: 0x0000A7E2
		[Obsolete("Use GetRepository instead of GetLoggerRepository")]
		public static ILoggerRepository GetLoggerRepository(Assembly repositoryAssembly)
		{
			return LoggerManager.GetRepository(repositoryAssembly);
		}

		/// <summary>
		/// Return the default <see cref="T:log4net.Repository.ILoggerRepository" /> instance.
		/// </summary>
		/// <param name="repository">the repository to lookup in</param>
		/// <returns>Return the default <see cref="T:log4net.Repository.ILoggerRepository" /> instance</returns>
		/// <remarks>
		/// <para>
		/// Gets the <see cref="T:log4net.Repository.ILoggerRepository" /> for the repository specified
		/// by the <paramref name="repository" /> argument.
		/// </para>
		/// </remarks>
		// Token: 0x06000394 RID: 916 RVA: 0x0000C5EA File Offset: 0x0000A7EA
		public static ILoggerRepository GetRepository(string repository)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			return LoggerManager.RepositorySelector.GetRepository(repository);
		}

		/// <summary>
		/// Returns the default <see cref="T:log4net.Repository.ILoggerRepository" /> instance.
		/// </summary>
		/// <param name="repositoryAssembly">The assembly to use to lookup the repository.</param>
		/// <returns>The default <see cref="T:log4net.Repository.ILoggerRepository" /> instance.</returns>
		/// <remarks>
		/// <para>
		/// Returns the default <see cref="T:log4net.Repository.ILoggerRepository" /> instance.
		/// </para>
		/// </remarks>
		// Token: 0x06000395 RID: 917 RVA: 0x0000C605 File Offset: 0x0000A805
		public static ILoggerRepository GetRepository(Assembly repositoryAssembly)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			return LoggerManager.RepositorySelector.GetRepository(repositoryAssembly);
		}

		/// <summary>
		/// Returns the named logger if it exists.
		/// </summary>
		/// <param name="repository">The repository to lookup in.</param>
		/// <param name="name">The fully qualified logger name to look for.</param>
		/// <returns>
		/// The logger found, or <c>null</c> if the named logger does not exist in the
		/// specified repository.
		/// </returns>
		/// <remarks>
		/// <para>
		/// If the named logger exists (in the specified repository) then it
		/// returns a reference to the logger, otherwise it returns
		/// <c>null</c>.
		/// </para>
		/// </remarks>
		// Token: 0x06000396 RID: 918 RVA: 0x0000C626 File Offset: 0x0000A826
		public static ILogger Exists(string repository, string name)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return LoggerManager.RepositorySelector.GetRepository(repository).Exists(name);
		}

		/// <summary>
		/// Returns the named logger if it exists.
		/// </summary>
		/// <param name="repositoryAssembly">The assembly to use to lookup the repository.</param>
		/// <param name="name">The fully qualified logger name to look for.</param>
		/// <returns>
		/// The logger found, or <c>null</c> if the named logger does not exist in the
		/// specified assembly's repository.
		/// </returns>
		/// <remarks>
		/// <para>
		/// If the named logger exists (in the specified assembly's repository) then it
		/// returns a reference to the logger, otherwise it returns
		/// <c>null</c>.
		/// </para>
		/// </remarks>
		// Token: 0x06000397 RID: 919 RVA: 0x0000C655 File Offset: 0x0000A855
		public static ILogger Exists(Assembly repositoryAssembly, string name)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return LoggerManager.RepositorySelector.GetRepository(repositoryAssembly).Exists(name);
		}

		/// <summary>
		/// Returns all the currently defined loggers in the specified repository.
		/// </summary>
		/// <param name="repository">The repository to lookup in.</param>
		/// <returns>All the defined loggers.</returns>
		/// <remarks>
		/// <para>
		/// The root logger is <b>not</b> included in the returned array.
		/// </para>
		/// </remarks>
		// Token: 0x06000398 RID: 920 RVA: 0x0000C68A File Offset: 0x0000A88A
		public static ILogger[] GetCurrentLoggers(string repository)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			return LoggerManager.RepositorySelector.GetRepository(repository).GetCurrentLoggers();
		}

		/// <summary>
		/// Returns all the currently defined loggers in the specified assembly's repository.
		/// </summary>
		/// <param name="repositoryAssembly">The assembly to use to lookup the repository.</param>
		/// <returns>All the defined loggers.</returns>
		/// <remarks>
		/// <para>
		/// The root logger is <b>not</b> included in the returned array.
		/// </para>
		/// </remarks>
		// Token: 0x06000399 RID: 921 RVA: 0x0000C6AA File Offset: 0x0000A8AA
		public static ILogger[] GetCurrentLoggers(Assembly repositoryAssembly)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			return LoggerManager.RepositorySelector.GetRepository(repositoryAssembly).GetCurrentLoggers();
		}

		/// <summary>
		/// Retrieves or creates a named logger.
		/// </summary>
		/// <param name="repository">The repository to lookup in.</param>
		/// <param name="name">The name of the logger to retrieve.</param>
		/// <returns>The logger with the name specified.</returns>
		/// <remarks>
		/// <para>
		/// Retrieves a logger named as the <paramref name="name" />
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
		// Token: 0x0600039A RID: 922 RVA: 0x0000C6D0 File Offset: 0x0000A8D0
		public static ILogger GetLogger(string repository, string name)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return LoggerManager.RepositorySelector.GetRepository(repository).GetLogger(name);
		}

		/// <summary>
		/// Retrieves or creates a named logger.
		/// </summary>
		/// <param name="repositoryAssembly">The assembly to use to lookup the repository.</param>
		/// <param name="name">The name of the logger to retrieve.</param>
		/// <returns>The logger with the name specified.</returns>
		/// <remarks>
		/// <para>
		/// Retrieves a logger named as the <paramref name="name" />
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
		// Token: 0x0600039B RID: 923 RVA: 0x0000C6FF File Offset: 0x0000A8FF
		public static ILogger GetLogger(Assembly repositoryAssembly, string name)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return LoggerManager.RepositorySelector.GetRepository(repositoryAssembly).GetLogger(name);
		}

		/// <summary>
		/// Shorthand for <see cref="M:LogManager.GetLogger(string)" />.
		/// </summary>
		/// <param name="repository">The repository to lookup in.</param>
		/// <param name="type">The <paramref name="type" /> of which the fullname will be used as the name of the logger to retrieve.</param>
		/// <returns>The logger with the name specified.</returns>
		/// <remarks>
		/// <para>
		/// Gets the logger for the fully qualified name of the type specified.
		/// </para>
		/// </remarks>
		// Token: 0x0600039C RID: 924 RVA: 0x0000C734 File Offset: 0x0000A934
		public static ILogger GetLogger(string repository, Type type)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return LoggerManager.RepositorySelector.GetRepository(repository).GetLogger(type.FullName);
		}

		/// <summary>
		/// Shorthand for <see cref="M:LogManager.GetLogger(string)" />.
		/// </summary>
		/// <param name="repositoryAssembly">the assembly to use to lookup the repository</param>
		/// <param name="type">The <paramref name="type" /> of which the fullname will be used as the name of the logger to retrieve.</param>
		/// <returns>The logger with the name specified.</returns>
		/// <remarks>
		/// <para>
		/// Gets the logger for the fully qualified name of the type specified.
		/// </para>
		/// </remarks>
		// Token: 0x0600039D RID: 925 RVA: 0x0000C76E File Offset: 0x0000A96E
		public static ILogger GetLogger(Assembly repositoryAssembly, Type type)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return LoggerManager.RepositorySelector.GetRepository(repositoryAssembly).GetLogger(type.FullName);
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
		/// <para>
		/// The <c>shutdown</c> method is careful to close nested
		/// appenders before closing regular appenders. This is allows
		/// configurations where a regular appender is attached to a logger
		/// and again to a nested appender.
		/// </para>
		/// </remarks>
		// Token: 0x0600039E RID: 926 RVA: 0x0000C7B0 File Offset: 0x0000A9B0
		public static void Shutdown()
		{
			foreach (ILoggerRepository loggerRepository in LoggerManager.GetAllRepositories())
			{
				loggerRepository.Shutdown();
			}
		}

		/// <summary>
		/// Shuts down the repository for the repository specified.
		/// </summary>
		/// <param name="repository">The repository to shutdown.</param>
		/// <remarks>
		/// <para>
		/// Calling this method will <b>safely</b> close and remove all
		/// appenders in all the loggers including root contained in the
		/// repository for the <paramref name="repository" /> specified.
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
		// Token: 0x0600039F RID: 927 RVA: 0x0000C7DB File Offset: 0x0000A9DB
		public static void ShutdownRepository(string repository)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			LoggerManager.RepositorySelector.GetRepository(repository).Shutdown();
		}

		/// <summary>
		/// Shuts down the repository for the repository specified.
		/// </summary>
		/// <param name="repositoryAssembly">The assembly to use to lookup the repository.</param>
		/// <remarks>
		/// <para>
		/// Calling this method will <b>safely</b> close and remove all
		/// appenders in all the loggers including root contained in the
		/// repository for the repository. The repository is looked up using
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
		// Token: 0x060003A0 RID: 928 RVA: 0x0000C7FB File Offset: 0x0000A9FB
		public static void ShutdownRepository(Assembly repositoryAssembly)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			LoggerManager.RepositorySelector.GetRepository(repositoryAssembly).Shutdown();
		}

		/// <summary>
		/// Resets all values contained in this repository instance to their defaults.
		/// </summary>
		/// <param name="repository">The repository to reset.</param>
		/// <remarks>
		/// <para>
		/// Resets all values contained in the repository instance to their
		/// defaults.  This removes all appenders from all loggers, sets
		/// the level of all non-root loggers to <c>null</c>,
		/// sets their additivity flag to <c>true</c> and sets the level
		/// of the root logger to <see cref="F:log4net.Core.Level.Debug" />. Moreover,
		/// message disabling is set its default "off" value.
		/// </para>		
		/// </remarks>
		// Token: 0x060003A1 RID: 929 RVA: 0x0000C821 File Offset: 0x0000AA21
		public static void ResetConfiguration(string repository)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			LoggerManager.RepositorySelector.GetRepository(repository).ResetConfiguration();
		}

		/// <summary>
		/// Resets all values contained in this repository instance to their defaults.
		/// </summary>
		/// <param name="repositoryAssembly">The assembly to use to lookup the repository to reset.</param>
		/// <remarks>
		/// <para>
		/// Resets all values contained in the repository instance to their
		/// defaults.  This removes all appenders from all loggers, sets
		/// the level of all non-root loggers to <c>null</c>,
		/// sets their additivity flag to <c>true</c> and sets the level
		/// of the root logger to <see cref="F:log4net.Core.Level.Debug" />. Moreover,
		/// message disabling is set its default "off" value.
		/// </para>		
		/// </remarks>
		// Token: 0x060003A2 RID: 930 RVA: 0x0000C841 File Offset: 0x0000AA41
		public static void ResetConfiguration(Assembly repositoryAssembly)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			LoggerManager.RepositorySelector.GetRepository(repositoryAssembly).ResetConfiguration();
		}

		/// <summary>
		/// Creates a repository with the specified name.
		/// </summary>
		/// <param name="repository">The name of the repository, this must be unique amongst repositories.</param>
		/// <returns>The <see cref="T:log4net.Repository.ILoggerRepository" /> created for the repository.</returns>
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
		/// <exception cref="T:log4net.Core.LogException">The specified repository already exists.</exception>
		// Token: 0x060003A3 RID: 931 RVA: 0x0000C867 File Offset: 0x0000AA67
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(string repository)
		{
			return LoggerManager.CreateRepository(repository);
		}

		/// <summary>
		/// Creates a repository with the specified name.
		/// </summary>
		/// <param name="repository">The name of the repository, this must be unique amongst repositories.</param>
		/// <returns>The <see cref="T:log4net.Repository.ILoggerRepository" /> created for the repository.</returns>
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
		/// <exception cref="T:log4net.Core.LogException">The specified repository already exists.</exception>
		// Token: 0x060003A4 RID: 932 RVA: 0x0000C86F File Offset: 0x0000AA6F
		public static ILoggerRepository CreateRepository(string repository)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			return LoggerManager.RepositorySelector.CreateRepository(repository, null);
		}

		/// <summary>
		/// Creates a repository with the specified name and repository type.
		/// </summary>
		/// <param name="repository">The name of the repository, this must be unique to the repository.</param>
		/// <param name="repositoryType">A <see cref="T:System.Type" /> that implements <see cref="T:log4net.Repository.ILoggerRepository" />
		/// and has a no arg constructor. An instance of this type will be created to act
		/// as the <see cref="T:log4net.Repository.ILoggerRepository" /> for the repository specified.</param>
		/// <returns>The <see cref="T:log4net.Repository.ILoggerRepository" /> created for the repository.</returns>
		/// <remarks>
		/// <para>
		/// <b>CreateDomain is obsolete. Use CreateRepository instead of CreateDomain.</b>
		/// </para>
		/// <para>
		/// The <paramref name="repository" /> name must be unique. Repositories cannot be redefined.
		/// An Exception will be thrown if the repository already exists.
		/// </para>
		/// </remarks>
		/// <exception cref="T:log4net.Core.LogException">The specified repository already exists.</exception>
		// Token: 0x060003A5 RID: 933 RVA: 0x0000C88B File Offset: 0x0000AA8B
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(string repository, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repository, repositoryType);
		}

		/// <summary>
		/// Creates a repository with the specified name and repository type.
		/// </summary>
		/// <param name="repository">The name of the repository, this must be unique to the repository.</param>
		/// <param name="repositoryType">A <see cref="T:System.Type" /> that implements <see cref="T:log4net.Repository.ILoggerRepository" />
		/// and has a no arg constructor. An instance of this type will be created to act
		/// as the <see cref="T:log4net.Repository.ILoggerRepository" /> for the repository specified.</param>
		/// <returns>The <see cref="T:log4net.Repository.ILoggerRepository" /> created for the repository.</returns>
		/// <remarks>
		/// <para>
		/// The <paramref name="repository" /> name must be unique. Repositories cannot be redefined.
		/// An Exception will be thrown if the repository already exists.
		/// </para>
		/// </remarks>
		/// <exception cref="T:log4net.Core.LogException">The specified repository already exists.</exception>
		// Token: 0x060003A6 RID: 934 RVA: 0x0000C894 File Offset: 0x0000AA94
		public static ILoggerRepository CreateRepository(string repository, Type repositoryType)
		{
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			if (repositoryType == null)
			{
				throw new ArgumentNullException("repositoryType");
			}
			return LoggerManager.RepositorySelector.CreateRepository(repository, repositoryType);
		}

		/// <summary>
		/// Creates a repository for the specified assembly and repository type.
		/// </summary>
		/// <param name="repositoryAssembly">The assembly to use to get the name of the repository.</param>
		/// <param name="repositoryType">A <see cref="T:System.Type" /> that implements <see cref="T:log4net.Repository.ILoggerRepository" />
		/// and has a no arg constructor. An instance of this type will be created to act
		/// as the <see cref="T:log4net.Repository.ILoggerRepository" /> for the repository specified.</param>
		/// <returns>The <see cref="T:log4net.Repository.ILoggerRepository" /> created for the repository.</returns>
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
		// Token: 0x060003A7 RID: 935 RVA: 0x0000C8C4 File Offset: 0x0000AAC4
		[Obsolete("Use CreateRepository instead of CreateDomain")]
		public static ILoggerRepository CreateDomain(Assembly repositoryAssembly, Type repositoryType)
		{
			return LoggerManager.CreateRepository(repositoryAssembly, repositoryType);
		}

		/// <summary>
		/// Creates a repository for the specified assembly and repository type.
		/// </summary>
		/// <param name="repositoryAssembly">The assembly to use to get the name of the repository.</param>
		/// <param name="repositoryType">A <see cref="T:System.Type" /> that implements <see cref="T:log4net.Repository.ILoggerRepository" />
		/// and has a no arg constructor. An instance of this type will be created to act
		/// as the <see cref="T:log4net.Repository.ILoggerRepository" /> for the repository specified.</param>
		/// <returns>The <see cref="T:log4net.Repository.ILoggerRepository" /> created for the repository.</returns>
		/// <remarks>
		/// <para>
		/// The <see cref="T:log4net.Repository.ILoggerRepository" /> created will be associated with the repository
		/// specified such that a call to <see cref="M:GetRepository(Assembly)" /> with the
		/// same assembly specified will return the same repository instance.
		/// </para>
		/// </remarks>
		// Token: 0x060003A8 RID: 936 RVA: 0x0000C8CD File Offset: 0x0000AACD
		public static ILoggerRepository CreateRepository(Assembly repositoryAssembly, Type repositoryType)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			if (repositoryType == null)
			{
				throw new ArgumentNullException("repositoryType");
			}
			return LoggerManager.RepositorySelector.CreateRepository(repositoryAssembly, repositoryType);
		}

		/// <summary>
		/// Gets an array of all currently defined repositories.
		/// </summary>
		/// <returns>An array of all the known <see cref="T:log4net.Repository.ILoggerRepository" /> objects.</returns>
		/// <remarks>
		/// <para>
		/// Gets an array of all currently defined repositories.
		/// </para>
		/// </remarks>
		// Token: 0x060003A9 RID: 937 RVA: 0x0000C903 File Offset: 0x0000AB03
		public static ILoggerRepository[] GetAllRepositories()
		{
			return LoggerManager.RepositorySelector.GetAllRepositories();
		}

		/// <summary>
		/// Gets or sets the repository selector used by the <see cref="T:log4net.LogManager" />.
		/// </summary>
		/// <value>
		/// The repository selector used by the <see cref="T:log4net.LogManager" />.
		/// </value>
		/// <remarks>
		/// <para>
		/// The repository selector (<see cref="T:log4net.Core.IRepositorySelector" />) is used by 
		/// the <see cref="T:log4net.LogManager" /> to create and select repositories 
		/// (<see cref="T:log4net.Repository.ILoggerRepository" />).
		/// </para>
		/// <para>
		/// The caller to <see cref="T:log4net.LogManager" /> supplies either a string name 
		/// or an assembly (if not supplied the assembly is inferred using 
		/// <see cref="M:Assembly.GetCallingAssembly()" />).
		/// </para>
		/// <para>
		/// This context is used by the selector to lookup a specific repository.
		/// </para>
		/// <para>
		/// For the full .NET Framework, the default repository is <c>DefaultRepositorySelector</c>;
		/// for the .NET Compact Framework <c>CompactRepositorySelector</c> is the default
		/// repository.
		/// </para>
		/// </remarks>
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060003AA RID: 938 RVA: 0x0000C90F File Offset: 0x0000AB0F
		// (set) Token: 0x060003AB RID: 939 RVA: 0x0000C916 File Offset: 0x0000AB16
		public static IRepositorySelector RepositorySelector
		{
			get
			{
				return LoggerManager.s_repositorySelector;
			}
			set
			{
				LoggerManager.s_repositorySelector = value;
			}
		}

		/// <summary>
		/// Internal method to get pertinent version info.
		/// </summary>
		/// <returns>A string of version info.</returns>
		// Token: 0x060003AC RID: 940 RVA: 0x0000C920 File Offset: 0x0000AB20
		private static string GetVersionInfo()
		{
			StringBuilder stringBuilder = new StringBuilder();
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			stringBuilder.Append("log4net assembly [").Append(executingAssembly.FullName).Append("]. ");
			stringBuilder.Append("Loaded from [").Append(SystemInfo.AssemblyLocationInfo(executingAssembly)).Append("]. ");
			stringBuilder.Append("(.NET Runtime [").Append(Environment.Version.ToString()).Append("]");
			stringBuilder.Append(" on ").Append(Environment.OSVersion.ToString());
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Called when the <see cref="E:System.AppDomain.DomainUnload" /> event fires
		/// </summary>
		/// <param name="sender">the <see cref="T:System.AppDomain" /> that is exiting</param>
		/// <param name="e">null</param>
		/// <remarks>
		/// <para>
		/// Called when the <see cref="E:System.AppDomain.DomainUnload" /> event fires.
		/// </para>
		/// <para>
		/// When the event is triggered the log4net system is <see cref="M:Shutdown()" />.
		/// </para>
		/// </remarks>
		// Token: 0x060003AD RID: 941 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		private static void OnDomainUnload(object sender, EventArgs e)
		{
			LoggerManager.Shutdown();
		}

		/// <summary>
		/// Called when the <see cref="E:System.AppDomain.ProcessExit" /> event fires
		/// </summary>
		/// <param name="sender">the <see cref="T:System.AppDomain" /> that is exiting</param>
		/// <param name="e">null</param>
		/// <remarks>
		/// <para>
		/// Called when the <see cref="E:System.AppDomain.ProcessExit" /> event fires.
		/// </para>
		/// <para>
		/// When the event is triggered the log4net system is <see cref="M:Shutdown()" />.
		/// </para>
		/// </remarks>
		// Token: 0x060003AE RID: 942 RVA: 0x0000C9D4 File Offset: 0x0000ABD4
		private static void OnProcessExit(object sender, EventArgs e)
		{
			LoggerManager.Shutdown();
		}

		/// <summary>
		/// The fully qualified type of the LoggerManager class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x04000198 RID: 408
		private static readonly Type declaringType = typeof(LoggerManager);

		/// <summary>
		/// Initialize the default repository selector
		/// </summary>
		// Token: 0x04000199 RID: 409
		private static IRepositorySelector s_repositorySelector;
	}
}
