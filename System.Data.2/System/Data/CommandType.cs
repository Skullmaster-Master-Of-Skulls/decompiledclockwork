using System;

namespace System.Data
{
	/// <summary>Specifies how a command string is interpreted.</summary>
	// Token: 0x02000096 RID: 150
	public enum CommandType
	{
		/// <summary>An SQL text command. (Default.)</summary>
		// Token: 0x040002C9 RID: 713
		Text = 1,
		/// <summary>The name of a stored procedure.</summary>
		// Token: 0x040002CA RID: 714
		StoredProcedure = 4,
		/// <summary>The name of a table.</summary>
		// Token: 0x040002CB RID: 715
		TableDirect = 512
	}
}
