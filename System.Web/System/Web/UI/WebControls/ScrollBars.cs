using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Specifies the visibility and position of scroll bars in a <see cref="T:System.Web.UI.WebControls.Panel" /> control.</summary>
	// Token: 0x020004BE RID: 1214
	[Flags]
	public enum ScrollBars
	{
		/// <summary>Displays no scroll bars.</summary>
		// Token: 0x04002385 RID: 9093
		None = 0,
		/// <summary>Displays only a horizontal scroll bar.</summary>
		// Token: 0x04002386 RID: 9094
		Horizontal = 1,
		/// <summary>Displays only a vertical scroll bar.</summary>
		// Token: 0x04002387 RID: 9095
		Vertical = 2,
		/// <summary>Displays both a horizontal and a vertical scroll bar.</summary>
		// Token: 0x04002388 RID: 9096
		Both = 3,
		/// <summary>Displays, horizontal, vertical, or both scroll bars as necessary. Otherwise, no scroll bars are shown.</summary>
		// Token: 0x04002389 RID: 9097
		Auto = 4
	}
}
