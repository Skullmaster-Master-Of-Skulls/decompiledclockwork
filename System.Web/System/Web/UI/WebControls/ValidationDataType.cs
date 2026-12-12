using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Specifies the validation data types used by the <see cref="T:System.Web.UI.WebControls.CompareValidator" /> and <see cref="T:System.Web.UI.WebControls.RangeValidator" /> controls.</summary>
	// Token: 0x0200050A RID: 1290
	public enum ValidationDataType
	{
		/// <summary>A string data type. The value is treated as a <see cref="T:System.String" />.</summary>
		// Token: 0x040024EB RID: 9451
		String,
		/// <summary>A 32-bit signed integer data type. The value is treated as a <see cref="T:System.Int32" />.</summary>
		// Token: 0x040024EC RID: 9452
		Integer,
		/// <summary>A double precision floating point number data type. The value is treated as a <see cref="T:System.Double" />.</summary>
		// Token: 0x040024ED RID: 9453
		Double,
		/// <summary>A date data type. Only numeric dates are allowed. The time portion cannot be specified.</summary>
		// Token: 0x040024EE RID: 9454
		Date,
		/// <summary>A monetary data type. The value is treated as a <see cref="T:System.Decimal" />. However, currency and grouping symbols are still allowed.</summary>
		// Token: 0x040024EF RID: 9455
		Currency
	}
}
