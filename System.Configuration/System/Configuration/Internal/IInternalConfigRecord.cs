using System;
using System.Runtime.InteropServices;

namespace System.Configuration.Internal
{
	/// <summary>Defines interfaces used by internal .NET structures to support creation of new configuration records.</summary>
	// Token: 0x020000B4 RID: 180
	[ComVisible(false)]
	public interface IInternalConfigRecord
	{
		/// <summary>Gets a string representing a configuration file path.</summary>
		/// <returns>A string representing a configuration file path.</returns>
		// Token: 0x17000228 RID: 552
		// (get) Token: 0x0600072B RID: 1835
		string ConfigPath { get; }

		/// <summary>Returns the name of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on the configuration file.</summary>
		/// <returns>A string representing the name of a <see cref="T:System.IO.Stream" /> object performing I/O tasks on the configuration file.</returns>
		// Token: 0x17000229 RID: 553
		// (get) Token: 0x0600072C RID: 1836
		string StreamName { get; }

		/// <summary>Returns a value indicating whether an error occurred during initialization of a configuration object.</summary>
		/// <returns>
		///   <see langword="true" /> if an error occurred during initialization of a configuration object; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600072D RID: 1837
		bool HasInitErrors { get; }

		/// <summary>Grants the configuration object the permission to throw an exception if an error occurs during initialization.</summary>
		// Token: 0x0600072E RID: 1838
		void ThrowIfInitErrors();

		/// <summary>Returns an <see cref="T:System.Object" /> instance representing a section of a configuration file.</summary>
		/// <param name="configKey">A string representing a key to a configuration section.</param>
		/// <returns>An <see cref="T:System.Object" /> instance representing a section of a configuration file.</returns>
		// Token: 0x0600072F RID: 1839
		object GetSection(string configKey);

		/// <summary>Returns an object representing a section of a configuration from the last-known-good (LKG) configuration.</summary>
		/// <param name="configKey">A string representing a key to a configuration section.</param>
		/// <returns>An <see cref="T:System.Object" /> instance representing the section of the last-known-good configuration specified by <paramref name="configKey" />.</returns>
		// Token: 0x06000730 RID: 1840
		object GetLkgSection(string configKey);

		/// <summary>Causes a specified section of the configuration object to be reinitialized.</summary>
		/// <param name="configKey">A string representing a key to a configuration section that is to be refreshed.</param>
		// Token: 0x06000731 RID: 1841
		void RefreshSection(string configKey);

		/// <summary>Removes a configuration record.</summary>
		// Token: 0x06000732 RID: 1842
		void Remove();
	}
}
