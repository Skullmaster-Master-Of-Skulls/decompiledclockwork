using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This enum specifies the ClientDataSourceFilterOperator functionality.
	/// </summary>
	// Token: 0x0200010C RID: 268
	public enum ClientDataSourceFilterOperator
	{
		/// <summary>
		/// ClientDataSourceFilterOperator is set to "EqualTo".
		///             </summary>
		///             <value>  EqualTo = 1</value>
		// Token: 0x040002BE RID: 702
		EqualTo = 1,
		/// <summary>
		/// ClientDataSourceFilterOperator is set to "NotEqualTo".
		///             </summary>
		///             <value> NotEqualTo = 2</value>
		// Token: 0x040002BF RID: 703
		NotEqualTo,
		/// <summary>
		/// ClientDataSourceFilterOperator is set to "GreaterThan".
		///             </summary>
		///             <value> GreaterThan = 3</value>
		// Token: 0x040002C0 RID: 704
		GreaterThan,
		/// <summary>
		/// ClientDataSourceFilterOperator is set to "GreaterThanOrEqualTo".
		///             </summary>
		///             <value>  GreaterThanOrEqualTo = 4</value>
		// Token: 0x040002C1 RID: 705
		GreaterThanOrEqualTo,
		/// <summary>
		/// ClientDataSourceFilterOperator is set to "LessThan".
		///             </summary>
		///             <value> LessThan = 5</value>
		// Token: 0x040002C2 RID: 706
		LessThan,
		/// <summary>
		/// ClientDataSourceFilterOperator is set to "LessThanOrEqualTo".
		///             </summary>
		///             <value> LessThanOrEqualTo = 6</value>
		// Token: 0x040002C3 RID: 707
		LessThanOrEqualTo,
		/// <summary>
		/// ClientDataSourceFilterOperator is set to Contains filtering mode.
		///             </summary>
		///             <value> Contains = 7</value>
		// Token: 0x040002C4 RID: 708
		Contains,
		/// <summary>
		/// ClientDataSourceFilterOperator is set to EndsWith filtering mode.
		///             </summary>
		///             <value> EndsWith = 8</value>
		// Token: 0x040002C5 RID: 709
		EndsWith,
		/// <summary>
		/// ClientDataSourceFilterOperator is set to StartsWith filtering mode.
		///             </summary>
		///             <value> StartsWith = 9</value>
		// Token: 0x040002C6 RID: 710
		StartsWith
	}
}
