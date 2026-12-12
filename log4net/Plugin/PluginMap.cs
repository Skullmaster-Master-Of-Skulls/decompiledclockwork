using System;
using System.Collections;
using log4net.Repository;

namespace log4net.Plugin
{
	/// <summary>
	/// Map of repository plugins.
	/// </summary>
	/// <remarks>
	/// <para>
	/// This class is a name keyed map of the plugins that are
	/// attached to a repository.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x020000BF RID: 191
	public sealed class PluginMap
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="repository">The repository that the plugins should be attached to.</param>
		/// <remarks>
		/// <para>
		/// Initialize a new instance of the <see cref="T:log4net.Plugin.PluginMap" /> class with a 
		/// repository that the plugins should be attached to.
		/// </para>
		/// </remarks>
		// Token: 0x0600058C RID: 1420 RVA: 0x0001157F File Offset: 0x0000F77F
		public PluginMap(ILoggerRepository repository)
		{
			this.m_repository = repository;
		}

		/// <summary>
		/// Gets a <see cref="T:log4net.Plugin.IPlugin" /> by name.
		/// </summary>
		/// <param name="name">The name of the <see cref="T:log4net.Plugin.IPlugin" /> to lookup.</param>
		/// <returns>
		/// The <see cref="T:log4net.Plugin.IPlugin" /> from the map with the name specified, or 
		/// <c>null</c> if no plugin is found.
		/// </returns>
		/// <remarks>
		/// <para>
		/// Lookup a plugin by name. If the plugin is not found <c>null</c>
		/// will be returned.
		/// </para>
		/// </remarks>
		// Token: 0x17000133 RID: 307
		public IPlugin this[string name]
		{
			get
			{
				if (name == null)
				{
					throw new ArgumentNullException("name");
				}
				IPlugin plugin;
				lock (this)
				{
					plugin = (IPlugin)this.m_mapName2Plugin[name];
				}
				return plugin;
			}
		}

		/// <summary>
		/// Gets all possible plugins as a list of <see cref="T:log4net.Plugin.IPlugin" /> objects.
		/// </summary>
		/// <value>All possible plugins as a list of <see cref="T:log4net.Plugin.IPlugin" /> objects.</value>
		/// <remarks>
		/// <para>
		/// Get a collection of all the plugins defined in this map.
		/// </para>
		/// </remarks>
		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x000115F4 File Offset: 0x0000F7F4
		public PluginCollection AllPlugins
		{
			get
			{
				PluginCollection pluginCollection;
				lock (this)
				{
					pluginCollection = new PluginCollection(this.m_mapName2Plugin.Values);
				}
				return pluginCollection;
			}
		}

		/// <summary>
		/// Adds a <see cref="T:log4net.Plugin.IPlugin" /> to the map.
		/// </summary>
		/// <param name="plugin">The <see cref="T:log4net.Plugin.IPlugin" /> to add to the map.</param>
		/// <remarks>
		/// <para>
		/// The <see cref="T:log4net.Plugin.IPlugin" /> will be attached to the repository when added.
		/// </para>
		/// <para>
		/// If there already exists a plugin with the same name 
		/// attached to the repository then the old plugin will
		/// be <see cref="M:log4net.Plugin.IPlugin.Shutdown" /> and replaced with
		/// the new plugin.
		/// </para>
		/// </remarks>
		// Token: 0x0600058F RID: 1423 RVA: 0x0001163C File Offset: 0x0000F83C
		public void Add(IPlugin plugin)
		{
			if (plugin == null)
			{
				throw new ArgumentNullException("plugin");
			}
			IPlugin plugin2 = null;
			lock (this)
			{
				plugin2 = this.m_mapName2Plugin[plugin.Name] as IPlugin;
				this.m_mapName2Plugin[plugin.Name] = plugin;
			}
			if (plugin2 != null)
			{
				plugin2.Shutdown();
			}
			plugin.Attach(this.m_repository);
		}

		/// <summary>
		/// Removes a <see cref="T:log4net.Plugin.IPlugin" /> from the map.
		/// </summary>
		/// <param name="plugin">The <see cref="T:log4net.Plugin.IPlugin" /> to remove from the map.</param>
		/// <remarks>
		/// <para>
		/// Remove a specific plugin from this map.
		/// </para>
		/// </remarks>
		// Token: 0x06000590 RID: 1424 RVA: 0x000116C0 File Offset: 0x0000F8C0
		public void Remove(IPlugin plugin)
		{
			if (plugin == null)
			{
				throw new ArgumentNullException("plugin");
			}
			lock (this)
			{
				this.m_mapName2Plugin.Remove(plugin.Name);
			}
		}

		// Token: 0x04000243 RID: 579
		private readonly Hashtable m_mapName2Plugin = new Hashtable();

		// Token: 0x04000244 RID: 580
		private readonly ILoggerRepository m_repository;
	}
}
