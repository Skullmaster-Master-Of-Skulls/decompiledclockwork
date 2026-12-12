using System;

namespace log4net.Plugin
{
	/// <summary>
	/// Interface used to create plugins.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Interface used to create  a plugin.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x02000052 RID: 82
	public interface IPluginFactory
	{
		/// <summary>
		/// Creates the plugin object.
		/// </summary>
		/// <returns>the new plugin instance</returns>
		/// <remarks>
		/// <para>
		/// Create and return a new plugin instance.
		/// </para>
		/// </remarks>
		// Token: 0x060002B7 RID: 695
		IPlugin CreatePlugin();
	}
}
