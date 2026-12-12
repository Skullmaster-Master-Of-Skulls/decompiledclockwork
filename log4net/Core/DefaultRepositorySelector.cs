using System;
using System.Collections;
using System.IO;
using System.Reflection;
using log4net.Config;
using log4net.Plugin;
using log4net.Repository;
using log4net.Util;

namespace log4net.Core
{
	/// <summary>
	/// The default implementation of the <see cref="T:log4net.Core.IRepositorySelector" /> interface.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Uses attributes defined on the calling assembly to determine how to
	/// configure the hierarchy for the repository.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x02000059 RID: 89
	public class DefaultRepositorySelector : IRepositorySelector
	{
		/// <summary>
		/// Event to notify that a logger repository has been created.
		/// </summary>
		/// <value>
		/// Event to notify that a logger repository has been created.
		/// </value>
		/// <remarks>
		/// <para>
		/// Event raised when a new repository is created.
		/// The event source will be this selector. The event args will
		/// be a <see cref="T:log4net.Core.LoggerRepositoryCreationEventArgs" /> which
		/// holds the newly created <see cref="T:log4net.Repository.ILoggerRepository" />.
		/// </para>
		/// </remarks>
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060002F3 RID: 755 RVA: 0x0000A5B1 File Offset: 0x000087B1
		// (remove) Token: 0x060002F4 RID: 756 RVA: 0x0000A5BA File Offset: 0x000087BA
		public event LoggerRepositoryCreationEventHandler LoggerRepositoryCreatedEvent
		{
			add
			{
				this.m_loggerRepositoryCreatedEvent += value;
			}
			remove
			{
				this.m_loggerRepositoryCreatedEvent -= value;
			}
		}

		/// <summary>
		/// Creates a new repository selector.
		/// </summary>
		/// <param name="defaultRepositoryType">The type of the repositories to create, must implement <see cref="T:log4net.Repository.ILoggerRepository" /></param>
		/// <remarks>
		/// <para>
		/// Create an new repository selector.
		/// The default type for repositories must be specified,
		/// an appropriate value would be <see cref="T:log4net.Repository.Hierarchy.Hierarchy" />.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="defaultRepositoryType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException"><paramref name="defaultRepositoryType" /> does not implement <see cref="T:log4net.Repository.ILoggerRepository" />.</exception>
		// Token: 0x060002F5 RID: 757 RVA: 0x0000A5C4 File Offset: 0x000087C4
		public DefaultRepositorySelector(Type defaultRepositoryType)
		{
			if (defaultRepositoryType == null)
			{
				throw new ArgumentNullException("defaultRepositoryType");
			}
			if (!typeof(ILoggerRepository).IsAssignableFrom(defaultRepositoryType))
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("defaultRepositoryType", defaultRepositoryType, "Parameter: defaultRepositoryType, Value: [" + defaultRepositoryType + "] out of range. Argument must implement the ILoggerRepository interface");
			}
			this.m_defaultRepositoryType = defaultRepositoryType;
			LogLog.Debug(DefaultRepositorySelector.declaringType, "defaultRepositoryType [" + this.m_defaultRepositoryType + "]");
		}

		/// <summary>
		/// Gets the <see cref="T:log4net.Repository.ILoggerRepository" /> for the specified assembly.
		/// </summary>
		/// <param name="repositoryAssembly">The assembly use to lookup the <see cref="T:log4net.Repository.ILoggerRepository" />.</param>
		/// <remarks>
		/// <para>
		/// The type of the <see cref="T:log4net.Repository.ILoggerRepository" /> created and the repository 
		/// to create can be overridden by specifying the <see cref="T:log4net.Config.RepositoryAttribute" /> 
		/// attribute on the <paramref name="repositoryAssembly" />.
		/// </para>
		/// <para>
		/// The default values are to use the <see cref="T:log4net.Repository.Hierarchy.Hierarchy" /> 
		/// implementation of the <see cref="T:log4net.Repository.ILoggerRepository" /> interface and to use the
		/// <see cref="P:System.Reflection.AssemblyName.Name" /> as the name of the repository.
		/// </para>
		/// <para>
		/// The <see cref="T:log4net.Repository.ILoggerRepository" /> created will be automatically configured using 
		/// any <see cref="T:log4net.Config.ConfiguratorAttribute" /> attributes defined on
		/// the <paramref name="repositoryAssembly" />.
		/// </para>
		/// </remarks>
		/// <returns>The <see cref="T:log4net.Repository.ILoggerRepository" /> for the assembly</returns>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="repositoryAssembly" /> is <see langword="null" />.</exception>
		// Token: 0x060002F6 RID: 758 RVA: 0x0000A660 File Offset: 0x00008860
		public ILoggerRepository GetRepository(Assembly repositoryAssembly)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			return this.CreateRepository(repositoryAssembly, this.m_defaultRepositoryType);
		}

		/// <summary>
		/// Gets the <see cref="T:log4net.Repository.ILoggerRepository" /> for the specified repository.
		/// </summary>
		/// <param name="repositoryName">The repository to use to lookup the <see cref="T:log4net.Repository.ILoggerRepository" />.</param>
		/// <returns>The <see cref="T:log4net.Repository.ILoggerRepository" /> for the specified repository.</returns>
		/// <remarks>
		/// <para>
		/// Returns the named repository. If <paramref name="repositoryName" /> is <c>null</c>
		/// a <see cref="T:System.ArgumentNullException" /> is thrown. If the repository 
		/// does not exist a <see cref="T:log4net.Core.LogException" /> is thrown.
		/// </para>
		/// <para>
		/// Use <see cref="M:CreateRepository(string, Type)" /> to create a repository.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="repositoryName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:log4net.Core.LogException"><paramref name="repositoryName" /> does not exist.</exception>
		// Token: 0x060002F7 RID: 759 RVA: 0x0000A684 File Offset: 0x00008884
		public ILoggerRepository GetRepository(string repositoryName)
		{
			if (repositoryName == null)
			{
				throw new ArgumentNullException("repositoryName");
			}
			ILoggerRepository loggerRepository2;
			lock (this)
			{
				ILoggerRepository loggerRepository = this.m_name2repositoryMap[repositoryName] as ILoggerRepository;
				if (loggerRepository == null)
				{
					throw new LogException("Repository [" + repositoryName + "] is NOT defined.");
				}
				loggerRepository2 = loggerRepository;
			}
			return loggerRepository2;
		}

		/// <summary>
		/// Create a new repository for the assembly specified 
		/// </summary>
		/// <param name="repositoryAssembly">the assembly to use to create the repository to associate with the <see cref="T:log4net.Repository.ILoggerRepository" />.</param>
		/// <param name="repositoryType">The type of repository to create, must implement <see cref="T:log4net.Repository.ILoggerRepository" />.</param>
		/// <returns>The repository created.</returns>
		/// <remarks>
		/// <para>
		/// The <see cref="T:log4net.Repository.ILoggerRepository" /> created will be associated with the repository
		/// specified such that a call to <see cref="M:GetRepository(Assembly)" /> with the
		/// same assembly specified will return the same repository instance.
		/// </para>
		/// <para>
		/// The type of the <see cref="T:log4net.Repository.ILoggerRepository" /> created and
		/// the repository to create can be overridden by specifying the
		/// <see cref="T:log4net.Config.RepositoryAttribute" /> attribute on the 
		/// <paramref name="repositoryAssembly" />.  The default values are to use the 
		/// <paramref name="repositoryType" /> implementation of the 
		/// <see cref="T:log4net.Repository.ILoggerRepository" /> interface and to use the
		/// <see cref="P:System.Reflection.AssemblyName.Name" /> as the name of the repository.
		/// </para>
		/// <para>
		/// The <see cref="T:log4net.Repository.ILoggerRepository" /> created will be automatically
		/// configured using any <see cref="T:log4net.Config.ConfiguratorAttribute" /> 
		/// attributes defined on the <paramref name="repositoryAssembly" />.
		/// </para>
		/// <para>
		/// If a repository for the <paramref name="repositoryAssembly" /> already exists
		/// that repository will be returned. An error will not be raised and that 
		/// repository may be of a different type to that specified in <paramref name="repositoryType" />.
		/// Also the <see cref="T:log4net.Config.RepositoryAttribute" /> attribute on the
		/// assembly may be used to override the repository type specified in 
		/// <paramref name="repositoryType" />.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="repositoryAssembly" /> is <see langword="null" />.</exception>
		// Token: 0x060002F8 RID: 760 RVA: 0x0000A6F8 File Offset: 0x000088F8
		public ILoggerRepository CreateRepository(Assembly repositoryAssembly, Type repositoryType)
		{
			return this.CreateRepository(repositoryAssembly, repositoryType, "log4net-default-repository", true);
		}

		/// <summary>
		/// Creates a new repository for the assembly specified.
		/// </summary>
		/// <param name="repositoryAssembly">the assembly to use to create the repository to associate with the <see cref="T:log4net.Repository.ILoggerRepository" />.</param>
		/// <param name="repositoryType">The type of repository to create, must implement <see cref="T:log4net.Repository.ILoggerRepository" />.</param>
		/// <param name="repositoryName">The name to assign to the created repository</param>
		/// <param name="readAssemblyAttributes">Set to <c>true</c> to read and apply the assembly attributes</param>
		/// <returns>The repository created.</returns>
		/// <remarks>
		/// <para>
		/// The <see cref="T:log4net.Repository.ILoggerRepository" /> created will be associated with the repository
		/// specified such that a call to <see cref="M:GetRepository(Assembly)" /> with the
		/// same assembly specified will return the same repository instance.
		/// </para>
		/// <para>
		/// The type of the <see cref="T:log4net.Repository.ILoggerRepository" /> created and
		/// the repository to create can be overridden by specifying the
		/// <see cref="T:log4net.Config.RepositoryAttribute" /> attribute on the 
		/// <paramref name="repositoryAssembly" />.  The default values are to use the 
		/// <paramref name="repositoryType" /> implementation of the 
		/// <see cref="T:log4net.Repository.ILoggerRepository" /> interface and to use the
		/// <see cref="P:System.Reflection.AssemblyName.Name" /> as the name of the repository.
		/// </para>
		/// <para>
		/// The <see cref="T:log4net.Repository.ILoggerRepository" /> created will be automatically
		/// configured using any <see cref="T:log4net.Config.ConfiguratorAttribute" /> 
		/// attributes defined on the <paramref name="repositoryAssembly" />.
		/// </para>
		/// <para>
		/// If a repository for the <paramref name="repositoryAssembly" /> already exists
		/// that repository will be returned. An error will not be raised and that 
		/// repository may be of a different type to that specified in <paramref name="repositoryType" />.
		/// Also the <see cref="T:log4net.Config.RepositoryAttribute" /> attribute on the
		/// assembly may be used to override the repository type specified in 
		/// <paramref name="repositoryType" />.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="repositoryAssembly" /> is <see langword="null" />.</exception>
		// Token: 0x060002F9 RID: 761 RVA: 0x0000A708 File Offset: 0x00008908
		public ILoggerRepository CreateRepository(Assembly repositoryAssembly, Type repositoryType, string repositoryName, bool readAssemblyAttributes)
		{
			if (repositoryAssembly == null)
			{
				throw new ArgumentNullException("repositoryAssembly");
			}
			if (repositoryType == null)
			{
				repositoryType = this.m_defaultRepositoryType;
			}
			ILoggerRepository loggerRepository2;
			lock (this)
			{
				ILoggerRepository loggerRepository = this.m_assembly2repositoryMap[repositoryAssembly] as ILoggerRepository;
				if (loggerRepository == null)
				{
					LogLog.Debug(DefaultRepositorySelector.declaringType, "Creating repository for assembly [" + repositoryAssembly + "]");
					string text = repositoryName;
					Type type = repositoryType;
					if (readAssemblyAttributes)
					{
						this.GetInfoForAssembly(repositoryAssembly, ref text, ref type);
					}
					LogLog.Debug(DefaultRepositorySelector.declaringType, string.Concat(new object[] { "Assembly [", repositoryAssembly, "] using repository [", text, "] and repository type [", type, "]" }));
					loggerRepository = this.m_name2repositoryMap[text] as ILoggerRepository;
					if (loggerRepository == null)
					{
						loggerRepository = this.CreateRepository(text, type);
						if (!readAssemblyAttributes)
						{
							goto IL_019A;
						}
						try
						{
							this.LoadAliases(repositoryAssembly, loggerRepository);
							this.LoadPlugins(repositoryAssembly, loggerRepository);
							this.ConfigureRepository(repositoryAssembly, loggerRepository);
							goto IL_019A;
						}
						catch (Exception ex)
						{
							LogLog.Error(DefaultRepositorySelector.declaringType, "Failed to configure repository [" + text + "] from assembly attributes.", ex);
							goto IL_019A;
						}
					}
					LogLog.Debug(DefaultRepositorySelector.declaringType, string.Concat(new string[]
					{
						"repository [",
						text,
						"] already exists, using repository type [",
						loggerRepository.GetType().FullName,
						"]"
					}));
					if (readAssemblyAttributes)
					{
						try
						{
							this.LoadPlugins(repositoryAssembly, loggerRepository);
						}
						catch (Exception ex2)
						{
							LogLog.Error(DefaultRepositorySelector.declaringType, "Failed to configure repository [" + text + "] from assembly attributes.", ex2);
						}
					}
					IL_019A:
					this.m_assembly2repositoryMap[repositoryAssembly] = loggerRepository;
				}
				loggerRepository2 = loggerRepository;
			}
			return loggerRepository2;
		}

		/// <summary>
		/// Creates a new repository for the specified repository.
		/// </summary>
		/// <param name="repositoryName">The repository to associate with the <see cref="T:log4net.Repository.ILoggerRepository" />.</param>
		/// <param name="repositoryType">The type of repository to create, must implement <see cref="T:log4net.Repository.ILoggerRepository" />.
		/// If this param is <see langword="null" /> then the default repository type is used.</param>
		/// <returns>The new repository.</returns>
		/// <remarks>
		/// <para>
		/// The <see cref="T:log4net.Repository.ILoggerRepository" /> created will be associated with the repository
		/// specified such that a call to <see cref="M:GetRepository(string)" /> with the
		/// same repository specified will return the same repository instance.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="repositoryName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:log4net.Core.LogException"><paramref name="repositoryName" /> already exists.</exception>
		// Token: 0x060002FA RID: 762 RVA: 0x0000A91C File Offset: 0x00008B1C
		public ILoggerRepository CreateRepository(string repositoryName, Type repositoryType)
		{
			if (repositoryName == null)
			{
				throw new ArgumentNullException("repositoryName");
			}
			if (repositoryType == null)
			{
				repositoryType = this.m_defaultRepositoryType;
			}
			ILoggerRepository loggerRepository3;
			lock (this)
			{
				ILoggerRepository loggerRepository = this.m_name2repositoryMap[repositoryName] as ILoggerRepository;
				if (loggerRepository != null)
				{
					throw new LogException("Repository [" + repositoryName + "] is already defined. Repositories cannot be redefined.");
				}
				ILoggerRepository loggerRepository2 = this.m_alias2repositoryMap[repositoryName] as ILoggerRepository;
				if (loggerRepository2 != null)
				{
					if (loggerRepository2.GetType() == repositoryType)
					{
						LogLog.Debug(DefaultRepositorySelector.declaringType, string.Concat(new string[] { "Aliasing repository [", repositoryName, "] to existing repository [", loggerRepository2.Name, "]" }));
						loggerRepository = loggerRepository2;
						this.m_name2repositoryMap[repositoryName] = loggerRepository;
					}
					else
					{
						LogLog.Error(DefaultRepositorySelector.declaringType, string.Concat(new string[]
						{
							"Failed to alias repository [",
							repositoryName,
							"] to existing repository [",
							loggerRepository2.Name,
							"]. Requested repository type [",
							repositoryType.FullName,
							"] is not compatible with existing type [",
							loggerRepository2.GetType().FullName,
							"]"
						}));
					}
				}
				if (loggerRepository == null)
				{
					LogLog.Debug(DefaultRepositorySelector.declaringType, string.Concat(new object[] { "Creating repository [", repositoryName, "] using type [", repositoryType, "]" }));
					loggerRepository = (ILoggerRepository)Activator.CreateInstance(repositoryType);
					loggerRepository.Name = repositoryName;
					this.m_name2repositoryMap[repositoryName] = loggerRepository;
					this.OnLoggerRepositoryCreatedEvent(loggerRepository);
				}
				loggerRepository3 = loggerRepository;
			}
			return loggerRepository3;
		}

		/// <summary>
		/// Test if a named repository exists
		/// </summary>
		/// <param name="repositoryName">the named repository to check</param>
		/// <returns><c>true</c> if the repository exists</returns>
		/// <remarks>
		/// <para>
		/// Test if a named repository exists. Use <see cref="M:CreateRepository(string, Type)" />
		/// to create a new repository and <see cref="M:GetRepository(string)" /> to retrieve 
		/// a repository.
		/// </para>
		/// </remarks>
		// Token: 0x060002FB RID: 763 RVA: 0x0000AB00 File Offset: 0x00008D00
		public bool ExistsRepository(string repositoryName)
		{
			bool flag2;
			lock (this)
			{
				flag2 = this.m_name2repositoryMap.ContainsKey(repositoryName);
			}
			return flag2;
		}

		/// <summary>
		/// Gets a list of <see cref="T:log4net.Repository.ILoggerRepository" /> objects
		/// </summary>
		/// <returns>an array of all known <see cref="T:log4net.Repository.ILoggerRepository" /> objects</returns>
		/// <remarks>
		/// <para>
		/// Gets an array of all of the repositories created by this selector.
		/// </para>
		/// </remarks>
		// Token: 0x060002FC RID: 764 RVA: 0x0000AB44 File Offset: 0x00008D44
		public ILoggerRepository[] GetAllRepositories()
		{
			ILoggerRepository[] array2;
			lock (this)
			{
				ICollection values = this.m_name2repositoryMap.Values;
				ILoggerRepository[] array = new ILoggerRepository[values.Count];
				values.CopyTo(array, 0);
				array2 = array;
			}
			return array2;
		}

		/// <summary>
		/// Aliases a repository to an existing repository.
		/// </summary>
		/// <param name="repositoryAlias">The repository to alias.</param>
		/// <param name="repositoryTarget">The repository that the repository is aliased to.</param>
		/// <remarks>
		/// <para>
		/// The repository specified will be aliased to the repository when created. 
		/// The repository must not already exist.
		/// </para>
		/// <para>
		/// When the repository is created it must utilize the same repository type as 
		/// the repository it is aliased to, otherwise the aliasing will fail.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.ArgumentNullException">
		/// <para><paramref name="repositoryAlias" /> is <see langword="null" />.</para>
		/// <para>-or-</para>
		/// <para><paramref name="repositoryTarget" /> is <see langword="null" />.</para>
		/// </exception>
		// Token: 0x060002FD RID: 765 RVA: 0x0000ABA0 File Offset: 0x00008DA0
		public void AliasRepository(string repositoryAlias, ILoggerRepository repositoryTarget)
		{
			if (repositoryAlias == null)
			{
				throw new ArgumentNullException("repositoryAlias");
			}
			if (repositoryTarget == null)
			{
				throw new ArgumentNullException("repositoryTarget");
			}
			lock (this)
			{
				if (this.m_alias2repositoryMap.Contains(repositoryAlias))
				{
					if (repositoryTarget != (ILoggerRepository)this.m_alias2repositoryMap[repositoryAlias])
					{
						throw new InvalidOperationException(string.Concat(new string[]
						{
							"Repository [",
							repositoryAlias,
							"] is already aliased to repository [",
							((ILoggerRepository)this.m_alias2repositoryMap[repositoryAlias]).Name,
							"]. Aliases cannot be redefined."
						}));
					}
				}
				else if (this.m_name2repositoryMap.Contains(repositoryAlias))
				{
					if (repositoryTarget != (ILoggerRepository)this.m_name2repositoryMap[repositoryAlias])
					{
						throw new InvalidOperationException(string.Concat(new string[] { "Repository [", repositoryAlias, "] already exists and cannot be aliased to repository [", repositoryTarget.Name, "]." }));
					}
				}
				else
				{
					this.m_alias2repositoryMap[repositoryAlias] = repositoryTarget;
				}
			}
		}

		/// <summary>
		/// Notifies the registered listeners that the repository has been created.
		/// </summary>
		/// <param name="repository">The repository that has been created.</param>
		/// <remarks>
		/// <para>
		/// Raises the <see cref="E:log4net.Core.DefaultRepositorySelector.LoggerRepositoryCreatedEvent" /> event.
		/// </para>
		/// </remarks>
		// Token: 0x060002FE RID: 766 RVA: 0x0000ACC8 File Offset: 0x00008EC8
		protected virtual void OnLoggerRepositoryCreatedEvent(ILoggerRepository repository)
		{
			LoggerRepositoryCreationEventHandler loggerRepositoryCreatedEvent = this.m_loggerRepositoryCreatedEvent;
			if (loggerRepositoryCreatedEvent != null)
			{
				loggerRepositoryCreatedEvent(this, new LoggerRepositoryCreationEventArgs(repository));
			}
		}

		/// <summary>
		/// Gets the repository name and repository type for the specified assembly.
		/// </summary>
		/// <param name="assembly">The assembly that has a <see cref="T:log4net.Config.RepositoryAttribute" />.</param>
		/// <param name="repositoryName">in/out param to hold the repository name to use for the assembly, caller should set this to the default value before calling.</param>
		/// <param name="repositoryType">in/out param to hold the type of the repository to create for the assembly, caller should set this to the default value before calling.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="assembly" /> is <see langword="null" />.</exception>
		// Token: 0x060002FF RID: 767 RVA: 0x0000ACEC File Offset: 0x00008EEC
		private void GetInfoForAssembly(Assembly assembly, ref string repositoryName, ref Type repositoryType)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			try
			{
				LogLog.Debug(DefaultRepositorySelector.declaringType, string.Concat(new string[]
				{
					"Assembly [",
					assembly.FullName,
					"] Loaded From [",
					SystemInfo.AssemblyLocationInfo(assembly),
					"]"
				}));
			}
			catch
			{
			}
			try
			{
				object[] customAttributes = Attribute.GetCustomAttributes(assembly, typeof(RepositoryAttribute), false);
				if (customAttributes == null || customAttributes.Length == 0)
				{
					LogLog.Debug(DefaultRepositorySelector.declaringType, "Assembly [" + assembly + "] does not have a RepositoryAttribute specified.");
				}
				else
				{
					if (customAttributes.Length > 1)
					{
						LogLog.Error(DefaultRepositorySelector.declaringType, "Assembly [" + assembly + "] has multiple log4net.Config.RepositoryAttribute assembly attributes. Only using first occurrence.");
					}
					RepositoryAttribute repositoryAttribute = customAttributes[0] as RepositoryAttribute;
					if (repositoryAttribute == null)
					{
						LogLog.Error(DefaultRepositorySelector.declaringType, "Assembly [" + assembly + "] has a RepositoryAttribute but it does not!.");
					}
					else
					{
						if (repositoryAttribute.Name != null)
						{
							repositoryName = repositoryAttribute.Name;
						}
						if (repositoryAttribute.RepositoryType != null)
						{
							if (typeof(ILoggerRepository).IsAssignableFrom(repositoryAttribute.RepositoryType))
							{
								repositoryType = repositoryAttribute.RepositoryType;
							}
							else
							{
								LogLog.Error(DefaultRepositorySelector.declaringType, "DefaultRepositorySelector: Repository Type [" + repositoryAttribute.RepositoryType + "] must implement the ILoggerRepository interface.");
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				LogLog.Error(DefaultRepositorySelector.declaringType, "Unhandled exception in GetInfoForAssembly", ex);
			}
		}

		/// <summary>
		/// Configures the repository using information from the assembly.
		/// </summary>
		/// <param name="assembly">The assembly containing <see cref="T:log4net.Config.ConfiguratorAttribute" />
		/// attributes which define the configuration for the repository.</param>
		/// <param name="repository">The repository to configure.</param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <para><paramref name="assembly" /> is <see langword="null" />.</para>
		/// <para>-or-</para>
		/// <para><paramref name="repository" /> is <see langword="null" />.</para>
		/// </exception>
		// Token: 0x06000300 RID: 768 RVA: 0x0000AE64 File Offset: 0x00009064
		private void ConfigureRepository(Assembly assembly, ILoggerRepository repository)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			object[] customAttributes = Attribute.GetCustomAttributes(assembly, typeof(ConfiguratorAttribute), false);
			if (customAttributes != null && customAttributes.Length > 0)
			{
				Array.Sort<object>(customAttributes);
				foreach (ConfiguratorAttribute configuratorAttribute in customAttributes)
				{
					if (configuratorAttribute != null)
					{
						try
						{
							configuratorAttribute.Configure(assembly, repository);
						}
						catch (Exception ex)
						{
							LogLog.Error(DefaultRepositorySelector.declaringType, "Exception calling [" + configuratorAttribute.GetType().FullName + "] .Configure method.", ex);
						}
					}
				}
			}
			if (repository.Name == "log4net-default-repository")
			{
				string appSetting = SystemInfo.GetAppSetting("log4net.Config");
				if (appSetting != null && appSetting.Length > 0)
				{
					string text = null;
					try
					{
						text = SystemInfo.ApplicationBaseDirectory;
					}
					catch (Exception ex2)
					{
						LogLog.Warn(DefaultRepositorySelector.declaringType, "Exception getting ApplicationBaseDirectory. appSettings log4net.Config path [" + appSetting + "] will be treated as an absolute URI", ex2);
					}
					string text2 = appSetting;
					if (text != null)
					{
						text2 = Path.Combine(text, appSetting);
					}
					bool flag = false;
					bool.TryParse(SystemInfo.GetAppSetting("log4net.Config.Watch"), out flag);
					if (flag)
					{
						FileInfo fileInfo = null;
						try
						{
							fileInfo = new FileInfo(text2);
						}
						catch (Exception ex3)
						{
							LogLog.Error(DefaultRepositorySelector.declaringType, "DefaultRepositorySelector: Exception while parsing log4net.Config file physical path [" + text2 + "]", ex3);
						}
						try
						{
							LogLog.Debug(DefaultRepositorySelector.declaringType, "Loading and watching configuration for default repository from AppSettings specified Config path [" + text2 + "]");
							XmlConfigurator.ConfigureAndWatch(repository, fileInfo);
							return;
						}
						catch (Exception ex4)
						{
							LogLog.Error(DefaultRepositorySelector.declaringType, "DefaultRepositorySelector: Exception calling XmlConfigurator.ConfigureAndWatch method with ConfigFilePath [" + text2 + "]", ex4);
							return;
						}
					}
					Uri uri = null;
					try
					{
						uri = new Uri(text2);
					}
					catch (Exception ex5)
					{
						LogLog.Error(DefaultRepositorySelector.declaringType, "Exception while parsing log4net.Config file path [" + appSetting + "]", ex5);
					}
					if (uri != null)
					{
						LogLog.Debug(DefaultRepositorySelector.declaringType, "Loading configuration for default repository from AppSettings specified Config URI [" + uri.ToString() + "]");
						try
						{
							XmlConfigurator.Configure(repository, uri);
						}
						catch (Exception ex6)
						{
							LogLog.Error(DefaultRepositorySelector.declaringType, "Exception calling XmlConfigurator.Configure method with ConfigUri [" + uri + "]", ex6);
						}
					}
				}
			}
		}

		/// <summary>
		/// Loads the attribute defined plugins on the assembly.
		/// </summary>
		/// <param name="assembly">The assembly that contains the attributes.</param>
		/// <param name="repository">The repository to add the plugins to.</param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <para><paramref name="assembly" /> is <see langword="null" />.</para>
		/// <para>-or-</para>
		/// <para><paramref name="repository" /> is <see langword="null" />.</para>
		/// </exception>
		// Token: 0x06000301 RID: 769 RVA: 0x0000B0E0 File Offset: 0x000092E0
		private void LoadPlugins(Assembly assembly, ILoggerRepository repository)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			object[] customAttributes = Attribute.GetCustomAttributes(assembly, typeof(PluginAttribute), false);
			if (customAttributes != null && customAttributes.Length > 0)
			{
				foreach (IPluginFactory pluginFactory in customAttributes)
				{
					try
					{
						repository.PluginMap.Add(pluginFactory.CreatePlugin());
					}
					catch (Exception ex)
					{
						LogLog.Error(DefaultRepositorySelector.declaringType, "Failed to create plugin. Attribute [" + pluginFactory.ToString() + "]", ex);
					}
				}
			}
		}

		/// <summary>
		/// Loads the attribute defined aliases on the assembly.
		/// </summary>
		/// <param name="assembly">The assembly that contains the attributes.</param>
		/// <param name="repository">The repository to alias to.</param>
		/// <exception cref="T:System.ArgumentNullException">
		/// <para><paramref name="assembly" /> is <see langword="null" />.</para>
		/// <para>-or-</para>
		/// <para><paramref name="repository" /> is <see langword="null" />.</para>
		/// </exception>
		// Token: 0x06000302 RID: 770 RVA: 0x0000B190 File Offset: 0x00009390
		private void LoadAliases(Assembly assembly, ILoggerRepository repository)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			if (repository == null)
			{
				throw new ArgumentNullException("repository");
			}
			object[] customAttributes = Attribute.GetCustomAttributes(assembly, typeof(AliasRepositoryAttribute), false);
			if (customAttributes != null && customAttributes.Length > 0)
			{
				foreach (AliasRepositoryAttribute aliasRepositoryAttribute in customAttributes)
				{
					try
					{
						this.AliasRepository(aliasRepositoryAttribute.Name, repository);
					}
					catch (Exception ex)
					{
						LogLog.Error(DefaultRepositorySelector.declaringType, "Failed to alias repository [" + aliasRepositoryAttribute.Name + "]", ex);
					}
				}
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000303 RID: 771 RVA: 0x0000B23C File Offset: 0x0000943C
		// (remove) Token: 0x06000304 RID: 772 RVA: 0x0000B274 File Offset: 0x00009474
		private event LoggerRepositoryCreationEventHandler m_loggerRepositoryCreatedEvent;

		// Token: 0x0400015D RID: 349
		private const string DefaultRepositoryName = "log4net-default-repository";

		/// <summary>
		/// The fully qualified type of the DefaultRepositorySelector class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x0400015E RID: 350
		private static readonly Type declaringType = typeof(DefaultRepositorySelector);

		// Token: 0x0400015F RID: 351
		private readonly Hashtable m_name2repositoryMap = new Hashtable();

		// Token: 0x04000160 RID: 352
		private readonly Hashtable m_assembly2repositoryMap = new Hashtable();

		// Token: 0x04000161 RID: 353
		private readonly Hashtable m_alias2repositoryMap = new Hashtable();

		// Token: 0x04000162 RID: 354
		private readonly Type m_defaultRepositoryType;
	}
}
