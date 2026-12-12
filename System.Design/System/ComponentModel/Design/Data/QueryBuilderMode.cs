using System;

namespace System.ComponentModel.Design.Data
{
	/// <summary>Specifies the type of data-store query the design environment should construct.</summary>
	// Token: 0x02000206 RID: 518
	public enum QueryBuilderMode
	{
		/// <summary>The query being built is a Select query.</summary>
		// Token: 0x04000A76 RID: 2678
		Select,
		/// <summary>The query being built is an Update query.</summary>
		// Token: 0x04000A77 RID: 2679
		Update,
		/// <summary>The query being built is an Insert query.</summary>
		// Token: 0x04000A78 RID: 2680
		Insert,
		/// <summary>The query being built is a Delete query.</summary>
		// Token: 0x04000A79 RID: 2681
		Delete
	}
}
