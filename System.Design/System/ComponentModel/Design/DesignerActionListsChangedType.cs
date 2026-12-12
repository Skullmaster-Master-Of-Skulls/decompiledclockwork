using System;
using System.Runtime.InteropServices;

namespace System.ComponentModel.Design
{
	/// <summary>Specifies the type of change occurring in a collection of <see cref="T:System.ComponentModel.Design.DesignerActionList" /> objects.</summary>
	// Token: 0x020001A1 RID: 417
	[ComVisible(true)]
	public enum DesignerActionListsChangedType
	{
		/// <summary>One or more <see cref="T:System.ComponentModel.Design.DesignerActionList" /> objects have been added to the collection.</summary>
		// Token: 0x040008EF RID: 2287
		ActionListsAdded,
		/// <summary>One or more <see cref="T:System.ComponentModel.Design.DesignerActionList" /> objects have been removed from the collection.</summary>
		// Token: 0x040008F0 RID: 2288
		ActionListsRemoved
	}
}
