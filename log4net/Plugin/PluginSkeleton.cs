using System;
using log4net.Repository;

namespace log4net.Plugin
{
	/// <summary>
	/// Base implementation of <see cref="T:log4net.Plugin.IPlugin" />
	/// </summary>
	/// <remarks>
	/// <para>
	/// Default abstract implementation of the <see cref="T:log4net.Plugin.IPlugin" />
	/// interface. This base class can be used by implementors
	/// of the <see cref="T:log4net.Plugin.IPlugin" /> interface.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x020000C0 RID: 192
	public abstract class PluginSkeleton : IPlugin
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="name">the name of the plugin</param>
		/// <remarks>
		/// Initializes a new Plugin with the specified name.
		/// </remarks>
		// Token: 0x06000591 RID: 1425 RVA: 0x00011714 File Offset: 0x0000F914
		protected PluginSkeleton(string name)
		{
			this.m_name = name;
		}

		/// <summary>
		/// Gets or sets the name of the plugin.
		/// </summary>
		/// <value>
		/// The name of the plugin.
		/// </value>
		/// <remarks>
		/// <para>
		/// Plugins are stored in the <see cref="T:log4net.Plugin.PluginMap" />
		/// keyed by name. Each plugin instance attached to a
		/// repository must be a unique name.
		/// </para>
		/// <para>
		/// The name of the plugin must not change one the 
		/// plugin has been attached to a repository.
		/// </para>
		/// </remarks>
		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x00011723 File Offset: 0x0000F923
		// (set) Token: 0x06000593 RID: 1427 RVA: 0x0001172B File Offset: 0x0000F92B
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
		/// Attaches this plugin to a <see cref="T:log4net.Repository.ILoggerRepository" />.
		/// </summary>
		/// <param name="repository">The <see cref="T:log4net.Repository.ILoggerRepository" /> that this plugin should be attached to.</param>
		/// <remarks>
		/// <para>
		/// A plugin may only be attached to a single repository.
		/// </para>
		/// <para>
		/// This method is called when the plugin is attached to the repository.
		/// </para>
		/// </remarks>
		// Token: 0x06000594 RID: 1428 RVA: 0x00011734 File Offset: 0x0000F934
		public virtual void Attach(ILoggerRepository repository)
		{
			this.m_repository = repository;
		}

		/// <summary>
		/// Is called when the plugin is to shutdown.
		/// </summary>
		/// <remarks>
		/// <para>
		/// This method is called to notify the plugin that 
		/// it should stop operating and should detach from
		/// the repository.
		/// </para>
		/// </remarks>
		// Token: 0x06000595 RID: 1429 RVA: 0x0001173D File Offset: 0x0000F93D
		public virtual void Shutdown()
		{
		}

		/// <summary>
		/// The repository for this plugin
		/// </summary>
		/// <value>
		/// The <see cref="T:log4net.Repository.ILoggerRepository" /> that this plugin is attached to.
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets or sets the <see cref="T:log4net.Repository.ILoggerRepository" /> that this plugin is 
		/// attached to.
		/// </para>
		/// </remarks>
		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x0001173F File Offset: 0x0000F93F
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x00011747 File Offset: 0x0000F947
		protected virtual ILoggerRepository LoggerRepository
		{
			get
			{
				return this.m_repository;
			}
			set
			{
				this.m_repository = value;
			}
		}

		/// <summary>
		/// The name of this plugin.
		/// </summary>
		// Token: 0x04000245 RID: 581
		private string m_name;

		/// <summary>
		/// The repository this plugin is attached to.
		/// </summary>
		// Token: 0x04000246 RID: 582
		private ILoggerRepository m_repository;
	}
}
