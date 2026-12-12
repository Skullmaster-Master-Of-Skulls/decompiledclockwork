using System;

namespace System.Data.SqlClient
{
	/// <summary>Specifies a value for the <see cref="P:System.Data.SqlClient.SqlConnectionStringBuilder.PoolBlockingPeriod" /> property.</summary>
	// Token: 0x02000236 RID: 566
	[Serializable]
	public enum PoolBlockingPeriod
	{
		/// <summary>Blocking period OFF for Azure SQL servers, but ON for all other SQL servers.</summary>
		// Token: 0x0400153C RID: 5436
		Auto,
		/// <summary>Blocking period ON for all SQL servers including Azure SQL servers.</summary>
		// Token: 0x0400153D RID: 5437
		AlwaysBlock,
		/// <summary>Blocking period OFF for all SQL servers including Azure SQL servers.</summary>
		// Token: 0x0400153E RID: 5438
		NeverBlock
	}
}
