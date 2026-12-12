using System;

namespace System.Data.SqlClient
{
	/// <summary>Specifies a value for <see cref="P:System.Data.SqlClient.SqlConnectionStringBuilder.ApplicationIntent" />. Possible values are <see langword="ReadWrite" /> and <see langword="ReadOnly" />.</summary>
	// Token: 0x0200019D RID: 413
	[Serializable]
	public enum ApplicationIntent
	{
		/// <summary>The application workload type when connecting to a server is read write.</summary>
		// Token: 0x04000EA0 RID: 3744
		ReadWrite,
		/// <summary>The application workload type when connecting to a server is read only.</summary>
		// Token: 0x04000EA1 RID: 3745
		ReadOnly
	}
}
