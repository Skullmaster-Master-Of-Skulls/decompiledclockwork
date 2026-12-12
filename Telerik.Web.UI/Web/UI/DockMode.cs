using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Defines the docking behavior of a RadDock control.
	/// </summary>
	// Token: 0x02001043 RID: 4163
	[Flags]
	public enum DockMode
	{
		/// <summary>
		/// The RadDock control is able to float (to be undocked).
		/// </summary>
		// Token: 0x04002D92 RID: 11666
		Floating = 1,
		/// <summary>
		/// The RadDock control is able to dock into zones.
		/// </summary>
		// Token: 0x04002D93 RID: 11667
		Docked = 2,
		/// <summary>
		/// The RadDock control is able to be both docked and undocked.
		/// </summary>
		// Token: 0x04002D94 RID: 11668
		Default = 3
	}
}
