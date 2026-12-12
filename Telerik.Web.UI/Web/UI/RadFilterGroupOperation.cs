using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// An enumeration representing the options for grouping expressions in <see cref="T:Telerik.Web.UI.RadFilter" />.
	/// </summary>
	// Token: 0x020018C9 RID: 6345
	public enum RadFilterGroupOperation
	{
		/// <summary>All expressions in the group will be aggregate with AND logical opeartion.</summary>
		/// <example>(Expression1 AND Expression2...)</example>
		// Token: 0x04004664 RID: 18020
		And,
		/// <summary>All expressions in the group will be aggregate with OR logical opeartion.</summary>
		/// /// <example>(Expression1 OR Expression2...)</example>
		// Token: 0x04004665 RID: 18021
		Or,
		/// <summary>All expressions in the group will be aggregate with NOT AND logical opeartion.</summary>
		/// /// <example>NOT(Expression1 AND Expression2...)</example>
		// Token: 0x04004666 RID: 18022
		NotAnd,
		/// <summary>All expressions in the group will be aggregate with NOT OR logical opeartion.</summary>
		/// <example>NOT(Expression1 OR Expression2...)</example>
		// Token: 0x04004667 RID: 18023
		NotOr
	}
}
