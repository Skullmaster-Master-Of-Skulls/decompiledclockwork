using System;
using System.Collections;
using System.Configuration;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security;
using System.Threading;
using System.Xml;
using log4net.Repository;
using log4net.Util;

namespace log4net.Config
{
	/// <summary>
	/// Use this class to initialize the log4net environment using an Xml tree.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Configures a <see cref="T:log4net.Repository.ILoggerRepository" /> using an Xml tree.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x02000055 RID: 85
	public sealed class XmlConfigurator
	{
		/// <summary>
		/// Private constructor
		/// </summary>
		// Token: 0x060002C5 RID: 709 RVA: 0x0000966F File Offset: 0x0000786F
		private XmlConfigurator()
		{
		}

		/// <summary>
		/// Automatically configures the <see cref="T:log4net.Repository.ILoggerRepository" /> using settings
		/// stored in the application's configuration file.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Each application has a configuration file. This has the
		/// same name as the application with '.config' appended.
		/// This file is XML and calling this function prompts the
		/// configurator to look in that file for a section called
		/// <c>log4net</c> that contains the configuration data.
		/// </para>
		/// <para>
		/// To use this method to configure log4net you must specify 
		/// the <see cref="T:log4net.Config.Log4NetConfigurationSectionHandler" /> section
		/// handler for the <c>log4net</c> configuration section. See the
		/// <see cref="T:log4net.Config.Log4NetConfigurationSectionHandler" /> for an example.
		/// </para>
		/// </remarks>
		/// <param name="repository">The repository to configure.</param>
		// Token: 0x060002C6 RID: 710 RVA: 0x00009678 File Offset: 0x00007878
		public static ICollection Configure(ILoggerRepository repository)
		{
			ArrayList arrayList = new ArrayList();
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlConfigurator.InternalConfigure(repository);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x000096BC File Offset: 0x000078BC
		private static void InternalConfigure(ILoggerRepository repository)
		{
			LogLog.Debug(XmlConfigurator.declaringType, "configuring repository [" + repository.Name + "] using .config file section");
			try
			{
				LogLog.Debug(XmlConfigurator.declaringType, "Application config file is [" + SystemInfo.ConfigurationFileLocation + "]");
			}
			catch
			{
				LogLog.Debug(XmlConfigurator.declaringType, "Application config file location unknown");
			}
			try
			{
				XmlElement xmlElement = ConfigurationManager.GetSection("log4net") as XmlElement;
				if (xmlElement == null)
				{
					LogLog.Error(XmlConfigurator.declaringType, "Failed to find configuration section 'log4net' in the application's .config file. Check your .config file for the <log4net> and <configSections> elements. The configuration section should look like: <section name=\"log4net\" type=\"log4net.Config.Log4NetConfigurationSectionHandler,log4net\" />");
				}
				else
				{
					XmlConfigurator.InternalConfigureFromXml(repository, xmlElement);
				}
			}
			catch (ConfigurationException ex)
			{
				if (ex.BareMessage.IndexOf("Unrecognized element") >= 0)
				{
					LogLog.Error(XmlConfigurator.declaringType, "Failed to parse config file. Check your .config file is well formed XML.", ex);
				}
				else
				{
					string text = "<section name=\"log4net\" type=\"log4net.Config.Log4NetConfigurationSectionHandler," + Assembly.GetExecutingAssembly().FullName + "\" />";
					LogLog.Error(XmlConfigurator.declaringType, "Failed to parse config file. Is the <configSections> specified as: " + text, ex);
				}
			}
		}

		/// <summary>
		/// Automatically configures the log4net system based on the 
		/// application's configuration settings.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Each application has a configuration file. This has the
		/// same name as the application with '.config' appended.
		/// This file is XML and calling this function prompts the
		/// configurator to look in that file for a section called
		/// <c>log4net</c> that contains the configuration data.
		/// </para>
		/// <para>
		/// To use this method to configure log4net you must specify 
		/// the <see cref="T:log4net.Config.Log4NetConfigurationSectionHandler" /> section
		/// handler for the <c>log4net</c> configuration section. See the
		/// <see cref="T:log4net.Config.Log4NetConfigurationSectionHandler" /> for an example.
		/// </para>
		/// </remarks>
		/// <seealso cref="T:log4net.Config.Log4NetConfigurationSectionHandler" />
		// Token: 0x060002C8 RID: 712 RVA: 0x000097C0 File Offset: 0x000079C0
		public static ICollection Configure()
		{
			return XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetCallingAssembly()));
		}

		/// <summary>
		/// Configures log4net using a <c>log4net</c> element
		/// </summary>
		/// <remarks>
		/// <para>
		/// Loads the log4net configuration from the XML element
		/// supplied as <paramref name="element" />.
		/// </para>
		/// </remarks>
		/// <param name="element">The element to parse.</param>
		// Token: 0x060002C9 RID: 713 RVA: 0x000097D4 File Offset: 0x000079D4
		public static ICollection Configure(XmlElement element)
		{
			ArrayList arrayList = new ArrayList();
			ILoggerRepository repository = LogManager.GetRepository(Assembly.GetCallingAssembly());
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlConfigurator.InternalConfigureFromXml(repository, element);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		/// <summary>
		/// Configures log4net using the specified configuration file.
		/// </summary>
		/// <param name="configFile">The XML file to load the configuration from.</param>
		/// <remarks>
		/// <para>
		/// The configuration file must be valid XML. It must contain
		/// at least one element called <c>log4net</c> that holds
		/// the log4net configuration data.
		/// </para>
		/// <para>
		/// The log4net configuration file can possible be specified in the application's
		/// configuration file (either <c>MyAppName.exe.config</c> for a
		/// normal application on <c>Web.config</c> for an ASP.NET application).
		/// </para>
		/// <para>
		/// The first element matching <c>&lt;configuration&gt;</c> will be read as the 
		/// configuration. If this file is also a .NET .config file then you must specify 
		/// a configuration section for the <c>log4net</c> element otherwise .NET will 
		/// complain. Set the type for the section handler to <see cref="T:System.Configuration.IgnoreSectionHandler" />, for example:
		/// <code lang="XML" escaped="true">
		/// <configSections>
		/// 	<section name="log4net" type="System.Configuration.IgnoreSectionHandler" />
		/// </configSections>
		/// </code>
		/// </para>
		/// <example>
		/// The following example configures log4net using a configuration file, of which the 
		/// location is stored in the application's configuration file :
		/// </example>
		/// <code lang="C#">
		/// using log4net.Config;
		/// using System.IO;
		/// using System.Configuration;
		///
		/// ...
		///
		/// XmlConfigurator.Configure(new FileInfo(ConfigurationSettings.AppSettings["log4net-config-file"]));
		/// </code>
		/// <para>
		/// In the <c>.config</c> file, the path to the log4net can be specified like this :
		/// </para>
		/// <code lang="XML" escaped="true">
		/// <configuration>
		/// 	<appSettings>
		/// 		<add key="log4net-config-file" value="log.config" />
		/// 	</appSettings>
		/// </configuration>
		/// </code>
		/// </remarks>
		// Token: 0x060002CA RID: 714 RVA: 0x00009824 File Offset: 0x00007A24
		public static ICollection Configure(FileInfo configFile)
		{
			ArrayList arrayList = new ArrayList();
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlConfigurator.InternalConfigure(LogManager.GetRepository(Assembly.GetCallingAssembly()), configFile);
			}
			return arrayList;
		}

		/// <summary>
		/// Configures log4net using the specified configuration URI.
		/// </summary>
		/// <param name="configUri">A URI to load the XML configuration from.</param>
		/// <remarks>
		/// <para>
		/// The configuration data must be valid XML. It must contain
		/// at least one element called <c>log4net</c> that holds
		/// the log4net configuration data.
		/// </para>
		/// <para>
		/// The <see cref="T:System.Net.WebRequest" /> must support the URI scheme specified.
		/// </para>
		/// </remarks>
		// Token: 0x060002CB RID: 715 RVA: 0x0000986C File Offset: 0x00007A6C
		public static ICollection Configure(Uri configUri)
		{
			ArrayList arrayList = new ArrayList();
			ILoggerRepository repository = LogManager.GetRepository(Assembly.GetCallingAssembly());
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlConfigurator.InternalConfigure(repository, configUri);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		/// <summary>
		/// Configures log4net using the specified configuration data stream.
		/// </summary>
		/// <param name="configStream">A stream to load the XML configuration from.</param>
		/// <remarks>
		/// <para>
		/// The configuration data must be valid XML. It must contain
		/// at least one element called <c>log4net</c> that holds
		/// the log4net configuration data.
		/// </para>
		/// <para>
		/// Note that this method will NOT close the stream parameter.
		/// </para>
		/// </remarks>
		// Token: 0x060002CC RID: 716 RVA: 0x000098BC File Offset: 0x00007ABC
		public static ICollection Configure(Stream configStream)
		{
			ArrayList arrayList = new ArrayList();
			ILoggerRepository repository = LogManager.GetRepository(Assembly.GetCallingAssembly());
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlConfigurator.InternalConfigure(repository, configStream);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		/// <summary>
		/// Configures the <see cref="T:log4net.Repository.ILoggerRepository" /> using the specified XML 
		/// element.
		/// </summary>
		/// <remarks>
		/// Loads the log4net configuration from the XML element
		/// supplied as <paramref name="element" />.
		/// </remarks>
		/// <param name="repository">The repository to configure.</param>
		/// <param name="element">The element to parse.</param>
		// Token: 0x060002CD RID: 717 RVA: 0x0000990C File Offset: 0x00007B0C
		public static ICollection Configure(ILoggerRepository repository, XmlElement element)
		{
			ArrayList arrayList = new ArrayList();
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				LogLog.Debug(XmlConfigurator.declaringType, "configuring repository [" + repository.Name + "] using XML element");
				XmlConfigurator.InternalConfigureFromXml(repository, element);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		/// <summary>
		/// Configures the <see cref="T:log4net.Repository.ILoggerRepository" /> using the specified configuration 
		/// file.
		/// </summary>
		/// <param name="repository">The repository to configure.</param>
		/// <param name="configFile">The XML file to load the configuration from.</param>
		/// <remarks>
		/// <para>
		/// The configuration file must be valid XML. It must contain
		/// at least one element called <c>log4net</c> that holds
		/// the configuration data.
		/// </para>
		/// <para>
		/// The log4net configuration file can possible be specified in the application's
		/// configuration file (either <c>MyAppName.exe.config</c> for a
		/// normal application on <c>Web.config</c> for an ASP.NET application).
		/// </para>
		/// <para>
		/// The first element matching <c>&lt;configuration&gt;</c> will be read as the 
		/// configuration. If this file is also a .NET .config file then you must specify 
		/// a configuration section for the <c>log4net</c> element otherwise .NET will 
		/// complain. Set the type for the section handler to <see cref="T:System.Configuration.IgnoreSectionHandler" />, for example:
		/// <code lang="XML" escaped="true">
		/// <configSections>
		/// 	<section name="log4net" type="System.Configuration.IgnoreSectionHandler" />
		/// </configSections>
		/// </code>
		/// </para>
		/// <example>
		/// The following example configures log4net using a configuration file, of which the 
		/// location is stored in the application's configuration file :
		/// </example>
		/// <code lang="C#">
		/// using log4net.Config;
		/// using System.IO;
		/// using System.Configuration;
		///
		/// ...
		///
		/// XmlConfigurator.Configure(new FileInfo(ConfigurationSettings.AppSettings["log4net-config-file"]));
		/// </code>
		/// <para>
		/// In the <c>.config</c> file, the path to the log4net can be specified like this :
		/// </para>
		/// <code lang="XML" escaped="true">
		/// <configuration>
		/// 	<appSettings>
		/// 		<add key="log4net-config-file" value="log.config" />
		/// 	</appSettings>
		/// </configuration>
		/// </code>
		/// </remarks>
		// Token: 0x060002CE RID: 718 RVA: 0x00009970 File Offset: 0x00007B70
		public static ICollection Configure(ILoggerRepository repository, FileInfo configFile)
		{
			ArrayList arrayList = new ArrayList();
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlConfigurator.InternalConfigure(repository, configFile);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x000099B8 File Offset: 0x00007BB8
		private static void InternalConfigure(ILoggerRepository repository, FileInfo configFile)
		{
			LogLog.Debug(XmlConfigurator.declaringType, string.Concat(new object[] { "configuring repository [", repository.Name, "] using file [", configFile, "]" }));
			if (configFile == null)
			{
				LogLog.Error(XmlConfigurator.declaringType, "Configure called with null 'configFile' parameter");
				return;
			}
			if (File.Exists(configFile.FullName))
			{
				FileStream fileStream = null;
				int num = 5;
				while (--num >= 0)
				{
					try
					{
						fileStream = configFile.Open(FileMode.Open, FileAccess.Read, FileShare.Read);
						break;
					}
					catch (IOException ex)
					{
						if (num == 0)
						{
							LogLog.Error(XmlConfigurator.declaringType, "Failed to open XML config file [" + configFile.Name + "]", ex);
							fileStream = null;
						}
						Thread.Sleep(250);
					}
				}
				if (fileStream == null)
				{
					return;
				}
				try
				{
					XmlConfigurator.InternalConfigure(repository, fileStream);
					return;
				}
				finally
				{
					fileStream.Close();
				}
			}
			LogLog.Debug(XmlConfigurator.declaringType, "config file [" + configFile.FullName + "] not found. Configuration unchanged.");
		}

		/// <summary>
		/// Configures the <see cref="T:log4net.Repository.ILoggerRepository" /> using the specified configuration 
		/// URI.
		/// </summary>
		/// <param name="repository">The repository to configure.</param>
		/// <param name="configUri">A URI to load the XML configuration from.</param>
		/// <remarks>
		/// <para>
		/// The configuration data must be valid XML. It must contain
		/// at least one element called <c>log4net</c> that holds
		/// the configuration data.
		/// </para>
		/// <para>
		/// The <see cref="T:System.Net.WebRequest" /> must support the URI scheme specified.
		/// </para>
		/// </remarks>
		// Token: 0x060002D0 RID: 720 RVA: 0x00009ABC File Offset: 0x00007CBC
		public static ICollection Configure(ILoggerRepository repository, Uri configUri)
		{
			ArrayList arrayList = new ArrayList();
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlConfigurator.InternalConfigure(repository, configUri);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00009B04 File Offset: 0x00007D04
		private static void InternalConfigure(ILoggerRepository repository, Uri configUri)
		{
			LogLog.Debug(XmlConfigurator.declaringType, string.Concat(new object[] { "configuring repository [", repository.Name, "] using URI [", configUri, "]" }));
			if (configUri == null)
			{
				LogLog.Error(XmlConfigurator.declaringType, "Configure called with null 'configUri' parameter");
				return;
			}
			if (configUri.IsFile)
			{
				XmlConfigurator.InternalConfigure(repository, new FileInfo(configUri.LocalPath));
				return;
			}
			WebRequest webRequest = null;
			try
			{
				webRequest = WebRequest.Create(configUri);
			}
			catch (Exception ex)
			{
				LogLog.Error(XmlConfigurator.declaringType, "Failed to create WebRequest for URI [" + configUri + "]", ex);
			}
			if (webRequest != null)
			{
				try
				{
					webRequest.Credentials = CredentialCache.DefaultCredentials;
				}
				catch
				{
				}
				try
				{
					WebResponse response = webRequest.GetResponse();
					if (response != null)
					{
						try
						{
							using (Stream responseStream = response.GetResponseStream())
							{
								XmlConfigurator.InternalConfigure(repository, responseStream);
							}
						}
						finally
						{
							response.Close();
						}
					}
				}
				catch (Exception ex2)
				{
					LogLog.Error(XmlConfigurator.declaringType, "Failed to request config from URI [" + configUri + "]", ex2);
				}
			}
		}

		/// <summary>
		/// Configures the <see cref="T:log4net.Repository.ILoggerRepository" /> using the specified configuration 
		/// file.
		/// </summary>
		/// <param name="repository">The repository to configure.</param>
		/// <param name="configStream">The stream to load the XML configuration from.</param>
		/// <remarks>
		/// <para>
		/// The configuration data must be valid XML. It must contain
		/// at least one element called <c>log4net</c> that holds
		/// the configuration data.
		/// </para>
		/// <para>
		/// Note that this method will NOT close the stream parameter.
		/// </para>
		/// </remarks>
		// Token: 0x060002D2 RID: 722 RVA: 0x00009C54 File Offset: 0x00007E54
		public static ICollection Configure(ILoggerRepository repository, Stream configStream)
		{
			ArrayList arrayList = new ArrayList();
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlConfigurator.InternalConfigure(repository, configStream);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00009C9C File Offset: 0x00007E9C
		private static void InternalConfigure(ILoggerRepository repository, Stream configStream)
		{
			LogLog.Debug(XmlConfigurator.declaringType, "configuring repository [" + repository.Name + "] using stream");
			if (configStream == null)
			{
				LogLog.Error(XmlConfigurator.declaringType, "Configure called with null 'configStream' parameter");
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			try
			{
				XmlReader xmlReader = XmlReader.Create(configStream, new XmlReaderSettings
				{
					DtdProcessing = DtdProcessing.Parse
				});
				xmlDocument.Load(xmlReader);
			}
			catch (Exception ex)
			{
				LogLog.Error(XmlConfigurator.declaringType, "Error while loading XML configuration", ex);
				xmlDocument = null;
			}
			if (xmlDocument != null)
			{
				LogLog.Debug(XmlConfigurator.declaringType, "loading XML configuration");
				XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("log4net");
				if (elementsByTagName.Count == 0)
				{
					LogLog.Debug(XmlConfigurator.declaringType, "XML configuration does not contain a <log4net> element. Configuration Aborted.");
					return;
				}
				if (elementsByTagName.Count > 1)
				{
					LogLog.Error(XmlConfigurator.declaringType, "XML configuration contains [" + elementsByTagName.Count + "] <log4net> elements. Only one is allowed. Configuration Aborted.");
					return;
				}
				XmlConfigurator.InternalConfigureFromXml(repository, elementsByTagName[0] as XmlElement);
			}
		}

		/// <summary>
		/// Configures log4net using the file specified, monitors the file for changes 
		/// and reloads the configuration if a change is detected.
		/// </summary>
		/// <param name="configFile">The XML file to load the configuration from.</param>
		/// <remarks>
		/// <para>
		/// The configuration file must be valid XML. It must contain
		/// at least one element called <c>log4net</c> that holds
		/// the configuration data.
		/// </para>
		/// <para>
		/// The configuration file will be monitored using a <see cref="T:System.IO.FileSystemWatcher" />
		/// and depends on the behavior of that class.
		/// </para>
		/// <para>
		/// For more information on how to configure log4net using
		/// a separate configuration file, see <see cref="M:Configure(FileInfo)" />.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Configure(FileInfo)" />
		// Token: 0x060002D4 RID: 724 RVA: 0x00009DA0 File Offset: 0x00007FA0
		public static ICollection ConfigureAndWatch(FileInfo configFile)
		{
			ArrayList arrayList = new ArrayList();
			ILoggerRepository repository = LogManager.GetRepository(Assembly.GetCallingAssembly());
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlConfigurator.InternalConfigureAndWatch(repository, configFile);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		/// <summary>
		/// Configures the <see cref="T:log4net.Repository.ILoggerRepository" /> using the file specified, 
		/// monitors the file for changes and reloads the configuration if a change 
		/// is detected.
		/// </summary>
		/// <param name="repository">The repository to configure.</param>
		/// <param name="configFile">The XML file to load the configuration from.</param>
		/// <remarks>
		/// <para>
		/// The configuration file must be valid XML. It must contain
		/// at least one element called <c>log4net</c> that holds
		/// the configuration data.
		/// </para>
		/// <para>
		/// The configuration file will be monitored using a <see cref="T:System.IO.FileSystemWatcher" />
		/// and depends on the behavior of that class.
		/// </para>
		/// <para>
		/// For more information on how to configure log4net using
		/// a separate configuration file, see <see cref="M:Configure(FileInfo)" />.
		/// </para>
		/// </remarks>
		/// <seealso cref="M:Configure(FileInfo)" />
		// Token: 0x060002D5 RID: 725 RVA: 0x00009DF0 File Offset: 0x00007FF0
		public static ICollection ConfigureAndWatch(ILoggerRepository repository, FileInfo configFile)
		{
			ArrayList arrayList = new ArrayList();
			using (new LogLog.LogReceivedAdapter(arrayList))
			{
				XmlConfigurator.InternalConfigureAndWatch(repository, configFile);
			}
			repository.ConfigurationMessages = arrayList;
			return arrayList;
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00009E38 File Offset: 0x00008038
		private static void InternalConfigureAndWatch(ILoggerRepository repository, FileInfo configFile)
		{
			LogLog.Debug(XmlConfigurator.declaringType, string.Concat(new object[] { "configuring repository [", repository.Name, "] using file [", configFile, "] watching for file updates" }));
			if (configFile == null)
			{
				LogLog.Error(XmlConfigurator.declaringType, "ConfigureAndWatch called with null 'configFile' parameter");
				return;
			}
			XmlConfigurator.InternalConfigure(repository, configFile);
			try
			{
				lock (XmlConfigurator.m_repositoryName2ConfigAndWatchHandler)
				{
					XmlConfigurator.ConfigureAndWatchHandler configureAndWatchHandler = (XmlConfigurator.ConfigureAndWatchHandler)XmlConfigurator.m_repositoryName2ConfigAndWatchHandler[configFile.FullName];
					if (configureAndWatchHandler != null)
					{
						XmlConfigurator.m_repositoryName2ConfigAndWatchHandler.Remove(configFile.FullName);
						configureAndWatchHandler.Dispose();
					}
					configureAndWatchHandler = new XmlConfigurator.ConfigureAndWatchHandler(repository, configFile);
					XmlConfigurator.m_repositoryName2ConfigAndWatchHandler[configFile.FullName] = configureAndWatchHandler;
				}
			}
			catch (Exception ex)
			{
				LogLog.Error(XmlConfigurator.declaringType, "Failed to initialize configuration file watcher for file [" + configFile.FullName + "]", ex);
			}
		}

		/// <summary>
		/// Configures the specified repository using a <c>log4net</c> element.
		/// </summary>
		/// <param name="repository">The hierarchy to configure.</param>
		/// <param name="element">The element to parse.</param>
		/// <remarks>
		/// <para>
		/// Loads the log4net configuration from the XML element
		/// supplied as <paramref name="element" />.
		/// </para>
		/// <para>
		/// This method is ultimately called by one of the Configure methods 
		/// to load the configuration from an <see cref="T:System.Xml.XmlElement" />.
		/// </para>
		/// </remarks>
		// Token: 0x060002D7 RID: 727 RVA: 0x00009F44 File Offset: 0x00008144
		private static void InternalConfigureFromXml(ILoggerRepository repository, XmlElement element)
		{
			if (element == null)
			{
				LogLog.Error(XmlConfigurator.declaringType, "ConfigureFromXml called with null 'element' parameter");
				return;
			}
			if (repository == null)
			{
				LogLog.Error(XmlConfigurator.declaringType, "ConfigureFromXml called with null 'repository' parameter");
				return;
			}
			LogLog.Debug(XmlConfigurator.declaringType, "Configuring Repository [" + repository.Name + "]");
			IXmlRepositoryConfigurator xmlRepositoryConfigurator = repository as IXmlRepositoryConfigurator;
			if (xmlRepositoryConfigurator == null)
			{
				LogLog.Warn(XmlConfigurator.declaringType, "Repository [" + repository + "] does not support the XmlConfigurator");
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			XmlElement xmlElement = (XmlElement)xmlDocument.AppendChild(xmlDocument.ImportNode(element, true));
			xmlRepositoryConfigurator.Configure(xmlElement);
		}

		/// <summary>
		/// Maps repository names to ConfigAndWatchHandler instances to allow a particular
		/// ConfigAndWatchHandler to dispose of its FileSystemWatcher when a repository is 
		/// reconfigured.
		/// </summary>
		// Token: 0x04000151 RID: 337
		private static readonly Hashtable m_repositoryName2ConfigAndWatchHandler = new Hashtable();

		/// <summary>
		/// The fully qualified type of the XmlConfigurator class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x04000152 RID: 338
		private static readonly Type declaringType = typeof(XmlConfigurator);

		/// <summary>
		/// Class used to watch config files.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Uses the <see cref="T:System.IO.FileSystemWatcher" /> to monitor
		/// changes to a specified file. Because multiple change notifications
		/// may be raised when the file is modified, a timer is used to
		/// compress the notifications into a single event. The timer
		/// waits for <see cref="F:log4net.Config.XmlConfigurator.ConfigureAndWatchHandler.TimeoutMillis" /> time before delivering
		/// the event notification. If any further <see cref="T:System.IO.FileSystemWatcher" />
		/// change notifications arrive while the timer is waiting it
		/// is reset and waits again for <see cref="F:log4net.Config.XmlConfigurator.ConfigureAndWatchHandler.TimeoutMillis" /> to
		/// elapse.
		/// </para>
		/// </remarks>
		// Token: 0x02000056 RID: 86
		private sealed class ConfigureAndWatchHandler : IDisposable
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:log4net.Config.XmlConfigurator.ConfigureAndWatchHandler" /> class to
			/// watch a specified config file used to configure a repository.
			/// </summary>
			/// <param name="repository">The repository to configure.</param>
			/// <param name="configFile">The configuration file to watch.</param>
			/// <remarks>
			/// <para>
			/// Initializes a new instance of the <see cref="T:log4net.Config.XmlConfigurator.ConfigureAndWatchHandler" /> class.
			/// </para>
			/// </remarks>
			// Token: 0x060002D9 RID: 729 RVA: 0x00009FF8 File Offset: 0x000081F8
			[SecuritySafeCritical]
			public ConfigureAndWatchHandler(ILoggerRepository repository, FileInfo configFile)
			{
				this.m_repository = repository;
				this.m_configFile = configFile;
				this.m_watcher = new FileSystemWatcher();
				this.m_watcher.Path = this.m_configFile.DirectoryName;
				this.m_watcher.Filter = this.m_configFile.Name;
				this.m_watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.CreationTime;
				this.m_watcher.Changed += this.ConfigureAndWatchHandler_OnChanged;
				this.m_watcher.Created += this.ConfigureAndWatchHandler_OnChanged;
				this.m_watcher.Deleted += this.ConfigureAndWatchHandler_OnChanged;
				this.m_watcher.Renamed += this.ConfigureAndWatchHandler_OnRenamed;
				this.m_watcher.EnableRaisingEvents = true;
				this.m_timer = new Timer(new TimerCallback(this.OnWatchedFileChange), null, -1, -1);
			}

			/// <summary>
			/// Event handler used by <see cref="T:log4net.Config.XmlConfigurator.ConfigureAndWatchHandler" />.
			/// </summary>
			/// <param name="source">The <see cref="T:System.IO.FileSystemWatcher" /> firing the event.</param>
			/// <param name="e">The argument indicates the file that caused the event to be fired.</param>
			/// <remarks>
			/// <para>
			/// This handler reloads the configuration from the file when the event is fired.
			/// </para>
			/// </remarks>
			// Token: 0x060002DA RID: 730 RVA: 0x0000A0E0 File Offset: 0x000082E0
			private void ConfigureAndWatchHandler_OnChanged(object source, FileSystemEventArgs e)
			{
				LogLog.Debug(XmlConfigurator.declaringType, string.Concat(new object[]
				{
					"ConfigureAndWatchHandler: ",
					e.ChangeType,
					" [",
					this.m_configFile.FullName,
					"]"
				}));
				this.m_timer.Change(500, -1);
			}

			/// <summary>
			/// Event handler used by <see cref="T:log4net.Config.XmlConfigurator.ConfigureAndWatchHandler" />.
			/// </summary>
			/// <param name="source">The <see cref="T:System.IO.FileSystemWatcher" /> firing the event.</param>
			/// <param name="e">The argument indicates the file that caused the event to be fired.</param>
			/// <remarks>
			/// <para>
			/// This handler reloads the configuration from the file when the event is fired.
			/// </para>
			/// </remarks>
			// Token: 0x060002DB RID: 731 RVA: 0x0000A14C File Offset: 0x0000834C
			private void ConfigureAndWatchHandler_OnRenamed(object source, RenamedEventArgs e)
			{
				LogLog.Debug(XmlConfigurator.declaringType, string.Concat(new object[]
				{
					"ConfigureAndWatchHandler: ",
					e.ChangeType,
					" [",
					this.m_configFile.FullName,
					"]"
				}));
				this.m_timer.Change(500, -1);
			}

			/// <summary>
			/// Called by the timer when the configuration has been updated.
			/// </summary>
			/// <param name="state">null</param>
			// Token: 0x060002DC RID: 732 RVA: 0x0000A1B6 File Offset: 0x000083B6
			private void OnWatchedFileChange(object state)
			{
				XmlConfigurator.InternalConfigure(this.m_repository, this.m_configFile);
			}

			/// <summary>
			/// Release the handles held by the watcher and timer.
			/// </summary>
			// Token: 0x060002DD RID: 733 RVA: 0x0000A1C9 File Offset: 0x000083C9
			[SecuritySafeCritical]
			public void Dispose()
			{
				this.m_watcher.EnableRaisingEvents = false;
				this.m_watcher.Dispose();
				this.m_timer.Dispose();
			}

			/// <summary>
			/// The default amount of time to wait after receiving notification
			/// before reloading the config file.
			/// </summary>
			// Token: 0x04000153 RID: 339
			private const int TimeoutMillis = 500;

			/// <summary>
			/// Holds the FileInfo used to configure the XmlConfigurator
			/// </summary>
			// Token: 0x04000154 RID: 340
			private FileInfo m_configFile;

			/// <summary>
			/// Holds the repository being configured.
			/// </summary>
			// Token: 0x04000155 RID: 341
			private ILoggerRepository m_repository;

			/// <summary>
			/// The timer used to compress the notification events.
			/// </summary>
			// Token: 0x04000156 RID: 342
			private Timer m_timer;

			/// <summary>
			/// Watches file for changes. This object should be disposed when no longer
			/// needed to free system handles on the watched resources.
			/// </summary>
			// Token: 0x04000157 RID: 343
			private FileSystemWatcher m_watcher;
		}
	}
}
