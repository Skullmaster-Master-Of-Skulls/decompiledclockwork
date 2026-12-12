using System;
using System.Runtime.InteropServices;

namespace System.Configuration.Internal
{
	/// <summary>Defines interfaces used by internal .NET structures to support a configuration root object.</summary>
	// Token: 0x020000B5 RID: 181
	[ComVisible(false)]
	public interface IInternalConfigRoot
	{
		/// <summary>Initializes a configuration object.</summary>
		/// <param name="host">An <see cref="T:System.Configuration.Internal.IInternalConfigHost" /> object.</param>
		/// <param name="isDesignTime">
		///   <see langword="true" /> if design time; <see langword="false" /> if run time.</param>
		// Token: 0x06000733 RID: 1843
		void Init(IInternalConfigHost host, bool isDesignTime);

		/// <summary>Returns a value indicating whether the configuration is a design-time configuration.</summary>
		/// <returns>
		///   <see langword="true" /> if the configuration is a design-time configuration; <see langword="false" /> if the configuration is not a design-time configuration.</returns>
		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000734 RID: 1844
		bool IsDesignTime { get; }

		/// <summary>Represents the method that handles the <see cref="E:System.Configuration.Internal.IInternalConfigRoot.ConfigChanged" /> event of an <see cref="T:System.Configuration.Internal.IInternalConfigRoot" /> object.</summary>
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000735 RID: 1845
		// (remove) Token: 0x06000736 RID: 1846
		event InternalConfigEventHandler ConfigChanged;

		/// <summary>Represents the method that handles the <see cref="E:System.Configuration.Internal.IInternalConfigRoot.ConfigRemoved" /> event of a <see cref="T:System.Configuration.Internal.IInternalConfigRoot" /> object.</summary>
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000737 RID: 1847
		// (remove) Token: 0x06000738 RID: 1848
		event InternalConfigEventHandler ConfigRemoved;

		/// <summary>Returns an <see cref="T:System.Object" /> representing the data in a section of a configuration file.</summary>
		/// <param name="section">A string representing a section of a configuration file.</param>
		/// <param name="configPath">A string representing the path to a configuration file.</param>
		/// <returns>An <see cref="T:System.Object" /> representing the data in a section of a configuration file.</returns>
		// Token: 0x06000739 RID: 1849
		object GetSection(string section, string configPath);

		/// <summary>Returns a value representing the file path of the nearest configuration ancestor that has configuration data.</summary>
		/// <param name="configPath">The path of configuration file.</param>
		/// <returns>A string representing the file path of the nearest configuration ancestor that has configuration data.</returns>
		// Token: 0x0600073A RID: 1850
		string GetUniqueConfigPath(string configPath);

		/// <summary>Returns an <see cref="T:System.Configuration.Internal.IInternalConfigRecord" /> object representing a unique configuration record for given configuration path.</summary>
		/// <param name="configPath">The path of the configuration file.</param>
		/// <returns>An <see cref="T:System.Configuration.Internal.IInternalConfigRecord" /> object representing a unique configuration record for a given configuration path.</returns>
		// Token: 0x0600073B RID: 1851
		IInternalConfigRecord GetUniqueConfigRecord(string configPath);

		/// <summary>Returns an <see cref="T:System.Configuration.Internal.IInternalConfigRecord" /> object representing a configuration specified by a configuration path.</summary>
		/// <param name="configPath">A string representing the path to a configuration file.</param>
		/// <returns>An <see cref="T:System.Configuration.Internal.IInternalConfigRecord" /> object representing a configuration specified by <paramref name="configPath" />.</returns>
		// Token: 0x0600073C RID: 1852
		IInternalConfigRecord GetConfigRecord(string configPath);

		/// <summary>Finds and removes a configuration record and all its children for a given configuration path.</summary>
		/// <param name="configPath">The path of the configuration file.</param>
		// Token: 0x0600073D RID: 1853
		void RemoveConfig(string configPath);
	}
}
