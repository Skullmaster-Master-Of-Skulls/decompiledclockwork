using System;

namespace System.Data.Common
{
	/// <summary>Specifies what types of Transact-SQL join statements are supported by the data source.</summary>
	// Token: 0x02000326 RID: 806
	[Flags]
	public enum SupportedJoinOperators
	{
		/// <summary>The data source does not support join queries.</summary>
		// Token: 0x04001DC4 RID: 7620
		None = 0,
		/// <summary>The data source supports inner joins.</summary>
		// Token: 0x04001DC5 RID: 7621
		Inner = 1,
		/// <summary>The data source supports left outer joins.</summary>
		// Token: 0x04001DC6 RID: 7622
		LeftOuter = 2,
		/// <summary>The data source supports right outer joins.</summary>
		// Token: 0x04001DC7 RID: 7623
		RightOuter = 4,
		/// <summary>The data source supports full outer joins.</summary>
		// Token: 0x04001DC8 RID: 7624
		FullOuter = 8
	}
}
