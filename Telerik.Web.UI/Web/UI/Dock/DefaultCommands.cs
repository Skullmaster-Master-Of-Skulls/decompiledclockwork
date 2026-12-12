using System;

namespace Telerik.Web.UI.Dock
{
	/// <summary>
	/// Defines the commands which should appear in the RadDock control
	/// titlebar when its Commands property is not set.
	/// </summary>
	// Token: 0x02001045 RID: 4165
	[Flags]
	public enum DefaultCommands
	{
		/// <summary>
		/// No commands will appear
		/// </summary>
		// Token: 0x04002D97 RID: 11671
		None = 0,
		/// <summary>
		/// Close command
		/// </summary>
		// Token: 0x04002D98 RID: 11672
		Close = 1,
		/// <summary>
		/// ExpandCollapse command
		/// </summary>
		// Token: 0x04002D99 RID: 11673
		ExpandCollapse = 2,
		/// <summary>
		/// PinUnpin command
		/// </summary>
		// Token: 0x04002D9A RID: 11674
		PinUnpin = 4,
		/// <summary>
		/// All commands
		/// </summary>
		// Token: 0x04002D9B RID: 11675
		All = 7
	}
}
