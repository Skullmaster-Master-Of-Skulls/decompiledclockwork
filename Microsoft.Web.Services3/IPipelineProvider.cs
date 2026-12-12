using System;

namespace Microsoft.Web.Services3
{
	// Token: 0x0200002D RID: 45
	public interface IPipelineProvider
	{
		// Token: 0x0600018E RID: 398
		Pipeline CreateClientPipeline(PipelineCreationContext context);

		// Token: 0x0600018F RID: 399
		Pipeline CreateServicePipeline(PipelineCreationContext context);
	}
}
