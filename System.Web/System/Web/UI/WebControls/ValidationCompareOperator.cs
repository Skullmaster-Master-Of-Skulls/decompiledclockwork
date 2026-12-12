using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Specifies the validation comparison operators used by the <see cref="T:System.Web.UI.WebControls.CompareValidator" /> control.</summary>
	// Token: 0x02000509 RID: 1289
	public enum ValidationCompareOperator
	{
		/// <summary>A comparison for equality.</summary>
		// Token: 0x040024E3 RID: 9443
		Equal,
		/// <summary>A comparison for inequality.</summary>
		// Token: 0x040024E4 RID: 9444
		NotEqual,
		/// <summary>A comparison for greater than.</summary>
		// Token: 0x040024E5 RID: 9445
		GreaterThan,
		/// <summary>A comparison for greater than or equal to.</summary>
		// Token: 0x040024E6 RID: 9446
		GreaterThanEqual,
		/// <summary>A comparison for less than.</summary>
		// Token: 0x040024E7 RID: 9447
		LessThan,
		/// <summary>A comparison for less than or equal to.</summary>
		// Token: 0x040024E8 RID: 9448
		LessThanEqual,
		/// <summary>A comparison for data type only.</summary>
		// Token: 0x040024E9 RID: 9449
		DataTypeCheck
	}
}
