using System;

namespace Hangfire.SqlServer
{
	// Token: 0x02000029 RID: 41
	public class SqlServerDistributedLockException : Exception
	{
		// Token: 0x060000EB RID: 235 RVA: 0x00005E68 File Offset: 0x00004068
		public SqlServerDistributedLockException(string message)
			: base(message)
		{
		}
	}
}
