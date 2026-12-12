using System;
using System.IO;
using System.Threading.Tasks;

namespace Hangfire.Dashboard
{
	// Token: 0x020000A5 RID: 165
	public abstract class DashboardResponse
	{
		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600048C RID: 1164
		// (set) Token: 0x0600048D RID: 1165
		public abstract string ContentType { get; set; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600048E RID: 1166
		// (set) Token: 0x0600048F RID: 1167
		public abstract int StatusCode { get; set; }

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000490 RID: 1168
		public abstract Stream Body { get; }

		// Token: 0x06000491 RID: 1169
		public abstract void SetExpire(DateTimeOffset? value);

		// Token: 0x06000492 RID: 1170
		public abstract Task WriteAsync(string text);
	}
}
