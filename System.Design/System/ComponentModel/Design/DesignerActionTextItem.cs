using System;

namespace System.ComponentModel.Design
{
	/// <summary>Represents a static text item on a smart tag panel.</summary>
	// Token: 0x020001A7 RID: 423
	public class DesignerActionTextItem : DesignerActionItem
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignerActionTextItem" /> class.</summary>
		/// <param name="displayName">The panel text for this item.</param>
		/// <param name="category">The category used to group similar items on the panel.</param>
		// Token: 0x06000FAA RID: 4010 RVA: 0x00059A9A File Offset: 0x00057C9A
		public DesignerActionTextItem(string displayName, string category)
			: base(displayName, category, null)
		{
		}
	}
}
