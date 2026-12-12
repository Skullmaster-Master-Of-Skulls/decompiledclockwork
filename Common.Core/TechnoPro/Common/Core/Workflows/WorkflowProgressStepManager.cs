using System;
using System.Threading.Tasks;
using TechnoPro.Common.DAO.Impl.Workflows;
using TechnoPro.Common.DAO.Workflows;
using TechnoPro.Common.ICore.Workflows;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Workflows;

namespace TechnoPro.Common.Core.Workflows
{
	// Token: 0x02000025 RID: 37
	public class WorkflowProgressStepManager : IWorkflowProgressStepManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000138 RID: 312 RVA: 0x00006C1F File Offset: 0x00004E1F
		public WorkflowProgressStepManager(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00006C31 File Offset: 0x00004E31
		// (set) Token: 0x0600013A RID: 314 RVA: 0x00006C39 File Offset: 0x00004E39
		public OperationContext OpContext { get; set; }

		// Token: 0x0600013B RID: 315 RVA: 0x00006C44 File Offset: 0x00004E44
		public async Task<ProgressStep> LoadProgressStepByIdAsync(Guid progressStepId)
		{
			IWorkflowProgressStepDAO dao = new WorkflowProgressStepDAO(this.OpContext);
			return await dao.LoadProgressStepByIdAsync(progressStepId);
		}
	}
}
