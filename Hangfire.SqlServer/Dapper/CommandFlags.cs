using System;

namespace Dapper
{
	// Token: 0x0200003A RID: 58
	[Flags]
	internal enum CommandFlags
	{
		// Token: 0x040000C0 RID: 192
		None = 0,
		// Token: 0x040000C1 RID: 193
		Buffered = 1,
		// Token: 0x040000C2 RID: 194
		Pipelined = 2,
		// Token: 0x040000C3 RID: 195
		NoCache = 4
	}
}
