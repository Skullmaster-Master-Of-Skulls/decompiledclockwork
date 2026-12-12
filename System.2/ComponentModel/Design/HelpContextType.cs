using System;

namespace System.ComponentModel.Design
{
	/// <summary>Defines identifiers that indicate information about the context in which a request for Help information originated.</summary>
	// Token: 0x020005DE RID: 1502
	public enum HelpContextType
	{
		/// <summary>A general context.</summary>
		// Token: 0x04002AE7 RID: 10983
		Ambient,
		/// <summary>A window.</summary>
		// Token: 0x04002AE8 RID: 10984
		Window,
		/// <summary>A selection.</summary>
		// Token: 0x04002AE9 RID: 10985
		Selection,
		/// <summary>A tool window selection.</summary>
		// Token: 0x04002AEA RID: 10986
		ToolWindowSelection
	}
}
