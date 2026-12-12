using System;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000036 RID: 54
	public class PipelineCreationContext
	{
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x000080F0 File Offset: 0x000070F0
		public Type Handler
		{
			get
			{
				return this.handler;
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x000080F8 File Offset: 0x000070F8
		internal PipelineCreationContext(Type handler)
		{
			this.handler = handler;
		}

		// Token: 0x04000369 RID: 873
		private Type handler;
	}
}
