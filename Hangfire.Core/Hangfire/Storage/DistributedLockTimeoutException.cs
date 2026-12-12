using System;

namespace Hangfire.Storage
{
	// Token: 0x0200003D RID: 61
	public class DistributedLockTimeoutException : TimeoutException
	{
		// Token: 0x060001D4 RID: 468 RVA: 0x00006CDC File Offset: 0x00004EDC
		public DistributedLockTimeoutException(string resource)
			: base(string.Format("Timeout expired. The timeout elapsed prior to obtaining a distributed lock on the '{0}' resource.", resource))
		{
			this.Resource = resource;
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x00006CF8 File Offset: 0x00004EF8
		public string Resource { get; }
	}
}
