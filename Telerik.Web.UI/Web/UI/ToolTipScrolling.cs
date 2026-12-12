using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Controls the overflow of the tooltip content.
	/// </summary>
	// Token: 0x02001338 RID: 4920
	public enum ToolTipScrolling
	{
		/// <summary>
		/// Overflow is set to auto.
		/// </summary>
		/// <value>The numeric value is 0</value>
		// Token: 0x040036BD RID: 14013
		Auto,
		/// <summary>
		/// Overflow is set to hidden.
		/// </summary>
		/// <value>The numeric value is 1</value>
		// Token: 0x040036BE RID: 14014
		None,
		/// <summary>
		/// Overflow is set to empty string, overflow-x is set to scroll, overflow-y is set to none.
		/// </summary>
		/// <value>The numeric value is 2</value>
		// Token: 0x040036BF RID: 14015
		X,
		/// <summary>
		/// Overflow is set to empty string, overflow-x is set to none, overflow-y is set to scroll.
		/// </summary>
		/// <value>The numeric value is 3</value>
		// Token: 0x040036C0 RID: 14016
		Y,
		/// <summary>
		/// Overflow is set to scroll.
		/// </summary>
		/// <value>The numeric value is 0</value>
		// Token: 0x040036C1 RID: 14017
		Both,
		/// <summary>
		/// Nothing is set explicitly, leaves the default browser behavior.
		/// </summary>
		/// <value>The numeric value is 0</value>
		// Token: 0x040036C2 RID: 14018
		Default
	}
}
