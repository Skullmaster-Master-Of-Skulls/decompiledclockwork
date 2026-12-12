using System;

namespace System.ComponentModel
{
	/// <summary>Defines identifiers used to indicate the type of filter that a <see cref="T:System.ComponentModel.ToolboxItemFilterAttribute" /> uses.</summary>
	// Token: 0x020005AF RID: 1455
	public enum ToolboxItemFilterType
	{
		/// <summary>Indicates that a toolbox item filter string is allowed, but not required.</summary>
		// Token: 0x04002A81 RID: 10881
		Allow,
		/// <summary>Indicates that custom processing is required to determine whether to use a toolbox item filter string.</summary>
		// Token: 0x04002A82 RID: 10882
		Custom,
		/// <summary>Indicates that a toolbox item filter string is not allowed.</summary>
		// Token: 0x04002A83 RID: 10883
		Prevent,
		/// <summary>Indicates that a toolbox item filter string must be present for a toolbox item to be enabled.</summary>
		// Token: 0x04002A84 RID: 10884
		Require
	}
}
