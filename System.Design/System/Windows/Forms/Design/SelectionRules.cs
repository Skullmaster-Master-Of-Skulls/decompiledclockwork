using System;

namespace System.Windows.Forms.Design
{
	/// <summary>Defines identifiers that are used to indicate selection rules for a component.</summary>
	// Token: 0x0200032B RID: 811
	[Flags]
	public enum SelectionRules
	{
		/// <summary>Indicates no special selection attributes.</summary>
		// Token: 0x0400189B RID: 6299
		None = 0,
		/// <summary>Indicates the component supports a location property that allows it to be moved on the screen.</summary>
		// Token: 0x0400189C RID: 6300
		Moveable = 268435456,
		/// <summary>Indicates the component has some form of visible user interface and the selection service is drawing a selection border around this user interface. If a selected component has this rule set, you can assume that the component implements <see cref="T:System.ComponentModel.IComponent" /> and that it is associated with a corresponding designer instance.</summary>
		// Token: 0x0400189D RID: 6301
		Visible = 1073741824,
		/// <summary>Indicates the component is locked to its container. Overrides the <see cref="F:System.Windows.Forms.Design.SelectionRules.Moveable" />, <see cref="F:System.Windows.Forms.Design.SelectionRules.AllSizeable" />, <see cref="F:System.Windows.Forms.Design.SelectionRules.BottomSizeable" />, <see cref="F:System.Windows.Forms.Design.SelectionRules.LeftSizeable" />, <see cref="F:System.Windows.Forms.Design.SelectionRules.RightSizeable" />, and <see cref="F:System.Windows.Forms.Design.SelectionRules.TopSizeable" /> bit flags of this enumeration.</summary>
		// Token: 0x0400189E RID: 6302
		Locked = -2147483648,
		/// <summary>Indicates the component supports resize from the top.</summary>
		// Token: 0x0400189F RID: 6303
		TopSizeable = 1,
		/// <summary>Indicates the component supports resize from the bottom.</summary>
		// Token: 0x040018A0 RID: 6304
		BottomSizeable = 2,
		/// <summary>Indicates the component supports resize from the left.</summary>
		// Token: 0x040018A1 RID: 6305
		LeftSizeable = 4,
		/// <summary>Indicates the component supports resize from the right.</summary>
		// Token: 0x040018A2 RID: 6306
		RightSizeable = 8,
		/// <summary>Indicates the component supports sizing in all directions.</summary>
		// Token: 0x040018A3 RID: 6307
		AllSizeable = 15
	}
}
