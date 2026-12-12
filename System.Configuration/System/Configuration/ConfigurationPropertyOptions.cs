using System;

namespace System.Configuration
{
	/// <summary>Specifies the options to apply to a property.</summary>
	// Token: 0x02000035 RID: 53
	[Flags]
	public enum ConfigurationPropertyOptions
	{
		/// <summary>Indicates that no option applies to the property.</summary>
		// Token: 0x040001F7 RID: 503
		None = 0,
		/// <summary>Indicates that the property is a default collection.</summary>
		// Token: 0x040001F8 RID: 504
		IsDefaultCollection = 1,
		/// <summary>Indicates that the property is required.</summary>
		// Token: 0x040001F9 RID: 505
		IsRequired = 2,
		/// <summary>Indicates that the property is a collection key.</summary>
		// Token: 0x040001FA RID: 506
		IsKey = 4,
		/// <summary>Indicates whether the type name for the configuration property requires transformation when it is serialized for an earlier version of the .NET Framework.</summary>
		// Token: 0x040001FB RID: 507
		IsTypeStringTransformationRequired = 8,
		/// <summary>Indicates whether the assembly name for the configuration property requires transformation when it is serialized for an earlier version of the .NET Framework.</summary>
		// Token: 0x040001FC RID: 508
		IsAssemblyStringTransformationRequired = 16,
		/// <summary>Indicates whether the configuration property's parent configuration section should be queried at serialization time to determine whether the configuration property should be serialized into XML.</summary>
		// Token: 0x040001FD RID: 509
		IsVersionCheckRequired = 32
	}
}
