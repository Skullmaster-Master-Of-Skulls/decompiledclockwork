using System;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Common.Services.Impl.Adapters;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.Field;
using TechnoPro.Common.Core.CustomForms;
using TechnoPro.Common.Core.Mappers.CustomForms.Field;
using TechnoPro.Common.ICore.CustomForms;
using TechnoPro.Common.Public;

namespace TechnoPro.ClockWorkServer.Common.Services.Impl
{
	// Token: 0x02000032 RID: 50
	public class CustomFieldServiceManager : ICustomField, IService
	{
		// Token: 0x06000202 RID: 514 RVA: 0x00009F84 File Offset: 0x00008184
		public async Task<CreateDataInstanceResp> CreateDataInstanceAsync(CreateDataInstanceReq Request)
		{
			ICustomFieldManager cfm = new CustomFieldManager(Request.GetOperationContext());
			CreateDataInstanceResp createDataInstanceResp = new CreateDataInstanceResp();
			CreateDataInstanceResp createDataInstanceResp2 = createDataInstanceResp;
			Guid guid = await cfm.CreateDataInstanceAsync(Request.DataInstance.ToDomainObject());
			createDataInstanceResp2.DataInstanceId = guid;
			return createDataInstanceResp;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00009FD0 File Offset: 0x000081D0
		public async Task<DeleteDataInstanceResp> DeleteDataInstanceAsync(DeleteDataInstanceReq Request)
		{
			ICustomFieldManager cfm = new CustomFieldManager(Request.GetOperationContext());
			await cfm.DeleteDataInstanceAsync(Request.DataInstanceId);
			return new DeleteDataInstanceResp();
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000A01C File Offset: 0x0000821C
		public async Task<UpdateDataInstanceResp> UpdateDataInstanceAsync(UpdateDataInstanceReq Request)
		{
			ICustomFieldManager cfm = new CustomFieldManager(Request.GetOperationContext());
			await cfm.UpdateDataInstanceAsync(Request.DataInstance.ToDomainObject());
			return new UpdateDataInstanceResp();
		}
	}
}
