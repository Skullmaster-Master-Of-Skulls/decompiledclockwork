using System;

namespace System.ComponentModel.Design
{
	/// <summary>Represents a static header item on a smart tag panel. This class cannot be inherited.</summary>
	// Token: 0x0200019B RID: 411
	public sealed class DesignerActionHeaderItem : DesignerActionTextItem
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignerActionHeaderItem" /> class using the provided name string.</summary>
		/// <param name="displayName">The text to be displayed in the header.</param>
		// Token: 0x06000F26 RID: 3878 RVA: 0x0005761C File Offset: 0x0005581C
		public DesignerActionHeaderItem(string displayName)
			: base(displayName, displayName)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignerActionHeaderItem" /> class using the provided name and category strings.</summary>
		/// <param name="displayName">The text to be displayed in the header.</param>
		/// <param name="category">The case-sensitive <see cref="T:System.String" /> that defines the groupings of panel entries.</param>
		// Token: 0x06000F27 RID: 3879 RVA: 0x00057626 File Offset: 0x00055826
		public DesignerActionHeaderItem(string displayName, string category)
			: base(displayName, category)
		{
		}
	}
}
