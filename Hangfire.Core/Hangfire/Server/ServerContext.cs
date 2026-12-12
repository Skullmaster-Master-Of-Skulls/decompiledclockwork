using System;

namespace Hangfire.Server
{
	// Token: 0x0200008B RID: 139
	public class ServerContext
	{
		// Token: 0x06000427 RID: 1063 RVA: 0x0000A958 File Offset: 0x00008B58
		public ServerContext()
		{
			this.Queues = new string[0];
			this.WorkerCount = -1;
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x0000A974 File Offset: 0x00008B74
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x0000A97C File Offset: 0x00008B7C
		public int WorkerCount { get; set; }

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x0000A988 File Offset: 0x00008B88
		// (set) Token: 0x0600042B RID: 1067 RVA: 0x0000A990 File Offset: 0x00008B90
		public string[] Queues { get; set; }
	}
}
