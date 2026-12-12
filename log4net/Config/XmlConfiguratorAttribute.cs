using System;
using System.Collections;
using System.IO;
using System.Reflection;
using log4net.Repository;
using log4net.Util;

namespace log4net.Config
{
	/// <summary>
	/// Assembly level attribute to configure the <see cref="T:log4net.Config.XmlConfigurator" />.
	/// </summary>
	/// <remarks>
	/// <para>
	/// This attribute may only be used at the assembly scope and can only
	/// be used once per assembly.
	/// </para>
	/// <para>
	/// Use this attribute to configure the <see cref="T:log4net.Config.XmlConfigurator" />
	/// without calling one of the <see cref="M:XmlConfigurator.Configure()" />
	/// methods.
	/// </para>
	/// <para>
	/// If neither of the <see cref="P:log4net.Config.XmlConfiguratorAttribute.ConfigFile" /> or <see cref="P:log4net.Config.XmlConfiguratorAttribute.ConfigFileExtension" />
	/// properties are set the configuration is loaded from the application's .config file.
	/// If set the <see cref="P:log4net.Config.XmlConfiguratorAttribute.ConfigFile" /> property takes priority over the
	/// <see cref="P:log4net.Config.XmlConfiguratorAttribute.ConfigFileExtension" /> property. The <see cref="P:log4net.Config.XmlConfiguratorAttribute.ConfigFile" /> property
	/// specifies a path to a file to load the config from. The path is relative to the
	/// application's base directory; <see cref="P:System.AppDomain.BaseDirectory" />.
	/// The <see cref="P:log4net.Config.XmlConfiguratorAttribute.ConfigFileExtension" /> property is used as a postfix to the assembly file name.
	/// The config file must be located in the  application's base directory; <see cref="P:System.AppDomain.BaseDirectory" />.
	/// For example in a console application setting the <see cref="P:log4net.Config.XmlConfiguratorAttribute.ConfigFileExtension" /> to
	/// <c>config</c> has the same effect as not specifying the <see cref="P:log4net.Config.XmlConfiguratorAttribute.ConfigFile" /> or 
	/// <see cref="P:log4net.Config.XmlConfiguratorAttribute.ConfigFileExtension" /> properties.
	/// </para>
	/// <para>
	/// The <see cref="P:log4net.Config.XmlConfiguratorAttribute.Watch" /> property can be set to cause the <see cref="T:log4net.Config.XmlConfigurator" />
	/// to watch the configuration file for changes.
	/// </para>
	/// <note>
	/// <para>
	/// Log4net will only look for assembly level configuration attributes once.
	/// When using the log4net assembly level attributes to control the configuration 
	/// of log4net you must ensure that the first call to any of the 
	/// <see cref="T:log4net.Core.LoggerManager" /> methods is made from the assembly with the configuration
	/// attributes. 
	/// </para>
	/// <para>
	/// If you cannot guarantee the order in which log4net calls will be made from 
	/// different assemblies you must use programmatic configuration instead, i.e.
	/// call the <see cref="M:XmlConfigurator.Configure()" /> method directly.
	/// </para>
	/// </note>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x0200004F RID: 79
	[AttributeUsage(AttributeTargets.Assembly)]
	[Serializable]
	public class XmlConfiguratorAttribute : ConfiguratorAttribute
	{
		/// <summary>
		/// Default constructor
		/// </summary>
		/// <remarks>
		/// <para>
		/// Default constructor
		/// </para>
		/// </remarks>
		// Token: 0x060002A8 RID: 680 RVA: 0x000090A8 File Offset: 0x000072A8
		public XmlConfiguratorAttribute()
			: base(0)
		{
		}

		/// <summary>
		/// Gets or sets the filename of the configuration file.
		/// </summary>
		/// <value>
		/// The filename of the configuration file.
		/// </value>
		/// <remarks>
		/// <para>
		/// If specified, this is the name of the configuration file to use with
		/// the <see cref="T:log4net.Config.XmlConfigurator" />. This file path is relative to the
		/// <b>application base</b> directory (<see cref="P:System.AppDomain.BaseDirectory" />).
		/// </para>
		/// <para>
		/// The <see cref="P:log4net.Config.XmlConfiguratorAttribute.ConfigFile" /> takes priority over the <see cref="P:log4net.Config.XmlConfiguratorAttribute.ConfigFileExtension" />.
		/// </para>
		/// </remarks>
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x000090B1 File Offset: 0x000072B1
		// (set) Token: 0x060002AA RID: 682 RVA: 0x000090B9 File Offset: 0x000072B9
		public string ConfigFile
		{
			get
			{
				return this.m_configFile;
			}
			set
			{
				this.m_configFile = value;
			}
		}

		/// <summary>
		/// Gets or sets the extension of the configuration file.
		/// </summary>
		/// <value>
		/// The extension of the configuration file.
		/// </value>
		/// <remarks>
		/// <para>
		/// If specified this is the extension for the configuration file.
		/// The path to the config file is built by using the <b>application 
		/// base</b> directory (<see cref="P:System.AppDomain.BaseDirectory" />),
		/// the <b>assembly file name</b> and the config file extension.
		/// </para>
		/// <para>
		/// If the <see cref="P:log4net.Config.XmlConfiguratorAttribute.ConfigFileExtension" /> is set to <c>MyExt</c> then
		/// possible config file names would be: <c>MyConsoleApp.exe.MyExt</c> or
		/// <c>MyClassLibrary.dll.MyExt</c>.
		/// </para>
		/// <para>
		/// The <see cref="P:log4net.Config.XmlConfiguratorAttribute.ConfigFile" /> takes priority over the <see cref="P:log4net.Config.XmlConfiguratorAttribute.ConfigFileExtension" />.
		/// </para>
		/// </remarks>
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002AB RID: 683 RVA: 0x000090C2 File Offset: 0x000072C2
		// (set) Token: 0x060002AC RID: 684 RVA: 0x000090CA File Offset: 0x000072CA
		public string ConfigFileExtension
		{
			get
			{
				return this.m_configFileExtension;
			}
			set
			{
				this.m_configFileExtension = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to watch the configuration file.
		/// </summary>
		/// <value>
		/// <c>true</c> if the configuration should be watched, <c>false</c> otherwise.
		/// </value>
		/// <remarks>
		/// <para>
		/// If this flag is specified and set to <c>true</c> then the framework
		/// will watch the configuration file and will reload the config each time 
		/// the file is modified.
		/// </para>
		/// <para>
		/// The config file can only be watched if it is loaded from local disk.
		/// In a No-Touch (Smart Client) deployment where the application is downloaded
		/// from a web server the config file may not reside on the local disk
		/// and therefore it may not be able to watch it.
		/// </para>
		/// <note>
		/// Watching configuration is not supported on the SSCLI.
		/// </note>
		/// </remarks>
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002AD RID: 685 RVA: 0x000090D3 File Offset: 0x000072D3
		// (set) Token: 0x060002AE RID: 686 RVA: 0x000090DB File Offset: 0x000072DB
		public bool Watch
		{
			get
			{
				return this.m_configureAndWatch;
			}
			set
			{
				this.m_configureAndWatch = value;
			}
		}

		/// <summary>
		/// Configures the <see cref="T:log4net.Repository.ILoggerRepository" /> for the specified assembly.
		/// </summary>
		/// <param name="sourceAssembly">The assembly that this attribute was defined on.</param>
		/// <param name="targetRepository">The repository to configure.</param>
		/// <remarks>
		/// <para>
		/// Configure the repository using the <see cref="T:log4net.Config.XmlConfigurator" />.
		/// The <paramref name="targetRepository" /> specified must extend the <see cref="T:log4net.Repository.Hierarchy.Hierarchy" />
		/// class otherwise the <see cref="T:log4net.Config.XmlConfigurator" /> will not be able to
		/// configure it.
		/// </para>
		/// </remarks>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="targetRepository" /> does not extend <see cref="T:log4net.Repository.Hierarchy.Hierarchy" />.</exception>
		// Token: 0x060002AF RID: 687 RVA: 0x000090E4 File Offset: 0x000072E4
		public override void Configure(Assembly sourceAssembly, ILoggerRepository targetRepository)
		{
			IList list = new ArrayList();
			using (new LogLog.LogReceivedAdapter(list))
			{
				string text = null;
				try
				{
					text = SystemInfo.ApplicationBaseDirectory;
				}
				catch
				{
				}
				if (text == null || new Uri(text).IsFile)
				{
					this.ConfigureFromFile(sourceAssembly, targetRepository);
				}
				else
				{
					this.ConfigureFromUri(sourceAssembly, targetRepository);
				}
			}
			targetRepository.ConfigurationMessages = list;
		}

		/// <summary>
		/// Attempt to load configuration from the local file system
		/// </summary>
		/// <param name="sourceAssembly">The assembly that this attribute was defined on.</param>
		/// <param name="targetRepository">The repository to configure.</param>
		// Token: 0x060002B0 RID: 688 RVA: 0x0000915C File Offset: 0x0000735C
		private void ConfigureFromFile(Assembly sourceAssembly, ILoggerRepository targetRepository)
		{
			string text = null;
			if (this.m_configFile == null || this.m_configFile.Length == 0)
			{
				if (this.m_configFileExtension != null)
				{
					if (this.m_configFileExtension.Length != 0)
					{
						goto IL_0050;
					}
				}
				try
				{
					text = SystemInfo.ConfigurationFileLocation;
					goto IL_00FC;
				}
				catch (Exception ex)
				{
					LogLog.Error(XmlConfiguratorAttribute.declaringType, "XmlConfiguratorAttribute: Exception getting ConfigurationFileLocation. Must be able to resolve ConfigurationFileLocation when ConfigFile and ConfigFileExtension properties are not set.", ex);
					goto IL_00FC;
				}
				IL_0050:
				if (this.m_configFileExtension[0] != '.')
				{
					this.m_configFileExtension = "." + this.m_configFileExtension;
				}
				string text2 = null;
				try
				{
					text2 = SystemInfo.ApplicationBaseDirectory;
				}
				catch (Exception ex2)
				{
					LogLog.Error(XmlConfiguratorAttribute.declaringType, "Exception getting ApplicationBaseDirectory. Must be able to resolve ApplicationBaseDirectory and AssemblyFileName when ConfigFileExtension property is set.", ex2);
				}
				if (text2 != null)
				{
					text = Path.Combine(text2, SystemInfo.AssemblyFileName(sourceAssembly) + this.m_configFileExtension);
				}
			}
			else
			{
				string text3 = null;
				try
				{
					text3 = SystemInfo.ApplicationBaseDirectory;
				}
				catch (Exception ex3)
				{
					LogLog.Warn(XmlConfiguratorAttribute.declaringType, "Exception getting ApplicationBaseDirectory. ConfigFile property path [" + this.m_configFile + "] will be treated as an absolute path.", ex3);
				}
				if (text3 != null)
				{
					text = Path.Combine(text3, this.m_configFile);
				}
				else
				{
					text = this.m_configFile;
				}
			}
			IL_00FC:
			if (text != null)
			{
				this.ConfigureFromFile(targetRepository, new FileInfo(text));
			}
		}

		/// <summary>
		/// Configure the specified repository using a <see cref="T:System.IO.FileInfo" />
		/// </summary>
		/// <param name="targetRepository">The repository to configure.</param>
		/// <param name="configFile">the FileInfo pointing to the config file</param>
		// Token: 0x060002B1 RID: 689 RVA: 0x000092A0 File Offset: 0x000074A0
		private void ConfigureFromFile(ILoggerRepository targetRepository, FileInfo configFile)
		{
			if (this.m_configureAndWatch)
			{
				XmlConfigurator.ConfigureAndWatch(targetRepository, configFile);
				return;
			}
			XmlConfigurator.Configure(targetRepository, configFile);
		}

		/// <summary>
		/// Attempt to load configuration from a URI
		/// </summary>
		/// <param name="sourceAssembly">The assembly that this attribute was defined on.</param>
		/// <param name="targetRepository">The repository to configure.</param>
		// Token: 0x060002B2 RID: 690 RVA: 0x000092BC File Offset: 0x000074BC
		private void ConfigureFromUri(Assembly sourceAssembly, ILoggerRepository targetRepository)
		{
			Uri uri = null;
			if (this.m_configFile == null || this.m_configFile.Length == 0)
			{
				if (this.m_configFileExtension == null || this.m_configFileExtension.Length == 0)
				{
					string text = null;
					try
					{
						text = SystemInfo.ConfigurationFileLocation;
					}
					catch (Exception ex)
					{
						LogLog.Error(XmlConfiguratorAttribute.declaringType, "XmlConfiguratorAttribute: Exception getting ConfigurationFileLocation. Must be able to resolve ConfigurationFileLocation when ConfigFile and ConfigFileExtension properties are not set.", ex);
					}
					if (text != null)
					{
						Uri uri2 = new Uri(text);
						uri = uri2;
					}
				}
				else
				{
					if (this.m_configFileExtension[0] != '.')
					{
						this.m_configFileExtension = "." + this.m_configFileExtension;
					}
					string text2 = null;
					try
					{
						text2 = SystemInfo.ConfigurationFileLocation;
					}
					catch (Exception ex2)
					{
						LogLog.Error(XmlConfiguratorAttribute.declaringType, "XmlConfiguratorAttribute: Exception getting ConfigurationFileLocation. Must be able to resolve ConfigurationFileLocation when the ConfigFile property are not set.", ex2);
					}
					if (text2 != null)
					{
						UriBuilder uriBuilder = new UriBuilder(new Uri(text2));
						string text3 = uriBuilder.Path;
						int num = text3.LastIndexOf(".");
						if (num >= 0)
						{
							text3 = text3.Substring(0, num);
						}
						text3 += this.m_configFileExtension;
						uriBuilder.Path = text3;
						uri = uriBuilder.Uri;
					}
				}
			}
			else
			{
				string text4 = null;
				try
				{
					text4 = SystemInfo.ApplicationBaseDirectory;
				}
				catch (Exception ex3)
				{
					LogLog.Warn(XmlConfiguratorAttribute.declaringType, "Exception getting ApplicationBaseDirectory. ConfigFile property path [" + this.m_configFile + "] will be treated as an absolute URI.", ex3);
				}
				if (text4 != null)
				{
					uri = new Uri(new Uri(text4), this.m_configFile);
				}
				else
				{
					uri = new Uri(this.m_configFile);
				}
			}
			if (uri != null)
			{
				if (uri.IsFile)
				{
					this.ConfigureFromFile(targetRepository, new FileInfo(uri.LocalPath));
					return;
				}
				if (this.m_configureAndWatch)
				{
					LogLog.Warn(XmlConfiguratorAttribute.declaringType, "XmlConfiguratorAttribute: Unable to watch config file loaded from a URI");
				}
				XmlConfigurator.Configure(targetRepository, uri);
			}
		}

		// Token: 0x04000149 RID: 329
		private string m_configFile;

		// Token: 0x0400014A RID: 330
		private string m_configFileExtension;

		// Token: 0x0400014B RID: 331
		private bool m_configureAndWatch;

		/// <summary>
		/// The fully qualified type of the XmlConfiguratorAttribute class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x0400014C RID: 332
		private static readonly Type declaringType = typeof(XmlConfiguratorAttribute);
	}
}
