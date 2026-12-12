using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200019F RID: 415
	internal class RecursionLimiter
	{
		// Token: 0x06001B58 RID: 7000 RVA: 0x0007C239 File Offset: 0x0007A439
		internal RecursionLimiter()
		{
			this.depth = 0;
			this.maxDepth = (DiagnosticsSwitches.NonRecursiveTypeLoading.Enabled ? 1 : int.MaxValue);
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06001B59 RID: 7001 RVA: 0x0007C262 File Offset: 0x0007A462
		internal bool IsExceededLimit
		{
			get
			{
				return this.depth > this.maxDepth;
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06001B5A RID: 7002 RVA: 0x0007C272 File Offset: 0x0007A472
		// (set) Token: 0x06001B5B RID: 7003 RVA: 0x0007C27A File Offset: 0x0007A47A
		internal int Depth
		{
			get
			{
				return this.depth;
			}
			set
			{
				this.depth = value;
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06001B5C RID: 7004 RVA: 0x0007C283 File Offset: 0x0007A483
		internal WorkItems DeferredWorkItems
		{
			get
			{
				if (this.deferredWorkItems == null)
				{
					this.deferredWorkItems = new WorkItems();
				}
				return this.deferredWorkItems;
			}
		}

		// Token: 0x04000C17 RID: 3095
		private int maxDepth;

		// Token: 0x04000C18 RID: 3096
		private int depth;

		// Token: 0x04000C19 RID: 3097
		private WorkItems deferredWorkItems;
	}
}
