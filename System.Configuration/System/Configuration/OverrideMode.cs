using System;

namespace System.Configuration
{
	/// <summary>Specifies the override behavior of a configuration element for configuration elements in child directories.</summary>
	// Token: 0x02000073 RID: 115
	public enum OverrideMode
	{
		/// <summary>The configuration setting of the element or group will be overridden by configuration settings that are in child directories if explicitly allowed by a parent element of the current configuration element or group. Permission to override is specified by using the <see langword="OverrideMode" /> attribute.</summary>
		// Token: 0x040002B3 RID: 691
		Inherit,
		/// <summary>The configuration setting of the element or group can be overridden by configuration settings that are in child directories.</summary>
		// Token: 0x040002B4 RID: 692
		Allow,
		/// <summary>The configuration setting of the element or group cannot be overridden by configuration settings that are in child directories.</summary>
		// Token: 0x040002B5 RID: 693
		Deny
	}
}
