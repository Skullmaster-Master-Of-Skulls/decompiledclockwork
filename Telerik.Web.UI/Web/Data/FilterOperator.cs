using System;

namespace Telerik.Web.Data
{
	/// <summary>
	/// Operator used in <see cref="T:Telerik.Web.Data.FilterDescription" />
	/// </summary>
	// Token: 0x02001B98 RID: 7064
	public enum FilterOperator
	{
		/// <summary>
		/// Left operand must be smaller than the right one.
		/// </summary>
		// Token: 0x04004C88 RID: 19592
		IsLessThan,
		/// <summary>
		/// Left operand must be smaller than or equal to the right one.
		/// </summary>
		// Token: 0x04004C89 RID: 19593
		IsLessThanOrEqualTo,
		/// <summary>
		/// Left operand must be equal to the right one.
		/// </summary>
		// Token: 0x04004C8A RID: 19594
		IsEqualTo,
		/// <summary>
		/// Left operand must be different from the right one.
		/// </summary>
		// Token: 0x04004C8B RID: 19595
		IsNotEqualTo,
		/// <summary>
		/// Left operand must be larger than the right one.
		/// </summary>
		// Token: 0x04004C8C RID: 19596
		IsGreaterThanOrEqualTo,
		/// <summary>
		/// Left operand must be larger than or equal to the right one.
		/// </summary>
		// Token: 0x04004C8D RID: 19597
		IsGreaterThan,
		/// <summary>
		/// Left operand must start with the right one.
		/// </summary>
		// Token: 0x04004C8E RID: 19598
		StartsWith,
		/// <summary>
		/// Left operand must end with the right one.
		/// </summary>
		// Token: 0x04004C8F RID: 19599
		EndsWith,
		/// <summary>
		/// Left operand must contain the right one.
		/// </summary>
		// Token: 0x04004C90 RID: 19600
		Contains,
		/// <summary>
		/// Left operand must be contained in the right one.
		/// </summary>
		// Token: 0x04004C91 RID: 19601
		IsContainedIn
	}
}
