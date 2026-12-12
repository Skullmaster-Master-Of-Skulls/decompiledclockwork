using System;

namespace System.Configuration
{
	/// <summary>Used to specify which configuration file is to be represented by the Configuration object.</summary>
	// Token: 0x0200003C RID: 60
	public enum ConfigurationUserLevel
	{
		/// <summary>Gets the <see cref="T:System.Configuration.Configuration" /> that applies to all users.</summary>
		// Token: 0x04000215 RID: 533
		None,
		/// <summary>Gets the roaming <see cref="T:System.Configuration.Configuration" /> that applies to the current user.</summary>
		// Token: 0x04000216 RID: 534
		PerUserRoaming = 10,
		/// <summary>Gets the local <see cref="T:System.Configuration.Configuration" /> that applies to the current user.</summary>
		// Token: 0x04000217 RID: 535
		PerUserRoamingAndLocal = 20
	}
}
