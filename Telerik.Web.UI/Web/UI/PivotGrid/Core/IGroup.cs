using System;
using System.Collections.Generic;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// A pivot group abstraction.
	/// </summary>
	// Token: 0x02000D36 RID: 3382
	public interface IGroup
	{
		/// <summary>
		/// Gets the name of this group.
		/// </summary>
		// Token: 0x17002816 RID: 10262
		// (get) Token: 0x06007DB3 RID: 32179
		object Name { get; }

		/// <summary>
		/// <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroup" />s contained within this <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroup" />.
		/// </summary>
		// Token: 0x17002817 RID: 10263
		// (get) Token: 0x06007DB4 RID: 32180
		IReadOnlyList<IGroup> Groups { get; }

		/// <summary>
		/// Gets a value that indicates if the <see cref="P:Telerik.Web.UI.PivotGrid.Core.IGroup.Groups" /> is empty.
		/// </summary>
		// Token: 0x17002818 RID: 10264
		// (get) Token: 0x06007DB5 RID: 32181
		bool HasGroups { get; }

		/// <summary>
		/// Gets the parent <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroup" />. This instance would be in its parent's <see cref="P:Telerik.Web.UI.PivotGrid.Core.IGroup.Groups" /> list.
		/// </summary>
		// Token: 0x17002819 RID: 10265
		// (get) Token: 0x06007DB6 RID: 32182
		IGroup Parent { get; }

		/// <summary>
		/// Gets the type of the group.
		/// </summary>
		// Token: 0x1700281A RID: 10266
		// (get) Token: 0x06007DB7 RID: 32183
		GroupType Type { get; }

		/// <summary>
		/// Gets the level of the <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroup" />.
		/// </summary>
		// Token: 0x1700281B RID: 10267
		// (get) Token: 0x06007DB8 RID: 32184
		int Level { get; }
	}
}
