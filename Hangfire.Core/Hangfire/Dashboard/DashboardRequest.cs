using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hangfire.Dashboard
{
	// Token: 0x020000A4 RID: 164
	public abstract class DashboardRequest
	{
		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000484 RID: 1156
		public abstract string Method { get; }

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000485 RID: 1157
		public abstract string Path { get; }

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000486 RID: 1158
		public abstract string PathBase { get; }

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000487 RID: 1159
		public abstract string LocalIpAddress { get; }

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000488 RID: 1160
		public abstract string RemoteIpAddress { get; }

		// Token: 0x06000489 RID: 1161
		public abstract string GetQuery(string key);

		// Token: 0x0600048A RID: 1162
		public abstract Task<IList<string>> GetFormValuesAsync(string key);
	}
}
