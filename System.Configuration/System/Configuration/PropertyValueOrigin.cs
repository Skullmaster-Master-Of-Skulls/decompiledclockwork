using System;

namespace System.Configuration
{
	/// <summary>Specifies the level in the configuration hierarchy where a configuration property value originated.</summary>
	// Token: 0x0200007A RID: 122
	public enum PropertyValueOrigin
	{
		/// <summary>The configuration property value originates from the <see cref="P:System.Configuration.ConfigurationProperty.DefaultValue" /> property.</summary>
		// Token: 0x040002C8 RID: 712
		Default,
		/// <summary>The configuration property value is inherited from a parent level in the configuration.</summary>
		// Token: 0x040002C9 RID: 713
		Inherited,
		/// <summary>The configuration property value is defined at the current level of the hierarchy.</summary>
		// Token: 0x040002CA RID: 714
		SetHere
	}
}
