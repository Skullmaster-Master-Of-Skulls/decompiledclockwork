using System;

namespace System.Configuration
{
	/// <summary>Determines which properties are written out to a configuration file.</summary>
	// Token: 0x02000036 RID: 54
	public enum ConfigurationSaveMode
	{
		/// <summary>Causes only modified properties to be written to the configuration file, even when the value is the same as the inherited value.</summary>
		// Token: 0x040001FF RID: 511
		Modified,
		/// <summary>Causes only properties that differ from inherited values to be written to the configuration file.</summary>
		// Token: 0x04000200 RID: 512
		Minimal,
		/// <summary>Causes all properties to be written to the configuration file. This is useful mostly for creating information configuration files or moving configuration values from one machine to another.</summary>
		// Token: 0x04000201 RID: 513
		Full
	}
}
