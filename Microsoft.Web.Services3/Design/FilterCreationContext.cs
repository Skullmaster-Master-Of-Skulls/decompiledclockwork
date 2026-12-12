using System;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x0200011D RID: 285
	public class FilterCreationContext
	{
		// Token: 0x17000213 RID: 531
		// (get) Token: 0x0600095B RID: 2395 RVA: 0x0002777B File Offset: 0x0002677B
		public PipelineCreationContext PipelineCreationContext
		{
			get
			{
				return this.pipelineCreationContext;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x0600095C RID: 2396 RVA: 0x00027783 File Offset: 0x00026783
		public Policy Policy
		{
			get
			{
				return this.policy;
			}
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x0002778B File Offset: 0x0002678B
		internal FilterCreationContext(PipelineCreationContext pipelineContext, Policy policy)
		{
			this.pipelineCreationContext = pipelineContext;
			this.policy = policy;
		}

		// Token: 0x0400068E RID: 1678
		private Policy policy;

		// Token: 0x0400068F RID: 1679
		private PipelineCreationContext pipelineCreationContext;
	}
}
