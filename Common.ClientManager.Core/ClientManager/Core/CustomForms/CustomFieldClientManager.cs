using System;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Client.ServiceFactory;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.Field;
using TechnoPro.Common.ClientManager.ICore;
using TechnoPro.Common.ClientManager.ICore.CustomForms;
using TechnoPro.Common.Public;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.ClientManager.Core.CustomForms
{
	// Token: 0x02000070 RID: 112
	public class CustomFieldClientManager : ICustomFieldClientManager, IWebService
	{
		// Token: 0x06000414 RID: 1044 RVA: 0x00012540 File Offset: 0x00010740
		public async Task<Guid> CreateDataInstanceAsync(CustomDataInstanceDTO dataInstance)
		{
			CreateDataInstanceReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<CreateDataInstanceReq>();
			request.DataInstance = dataInstance;
			CreateDataInstanceResp createDataInstanceResp = await ClientServiceFactory.GetClientInstance<ICustomField>().CreateDataInstanceAsync(request).ConfigureAwait(false);
			CreateDataInstanceResp result = createDataInstanceResp;
			createDataInstanceResp = null;
			CreateDataInstanceResp createDataInstanceResp2 = result;
			return (createDataInstanceResp2 != null) ? createDataInstanceResp2.DataInstanceId : Guid.Empty;
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0001258C File Offset: 0x0001078C
		public async Task DeleteDataInstanceAsync(Guid dataInstanceId)
		{
			DeleteDataInstanceReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<DeleteDataInstanceReq>();
			request.DataInstanceId = dataInstanceId;
			await ClientServiceFactory.GetClientInstance<ICustomField>().DeleteDataInstanceAsync(request).ConfigureAwait(false);
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x000125D8 File Offset: 0x000107D8
		public async Task UpdateDataInstanceAsync(CustomDataInstanceDTO dataInstance)
		{
			UpdateDataInstanceReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<UpdateDataInstanceReq>();
			request.DataInstance = dataInstance;
			await ClientServiceFactory.GetClientInstance<ICustomField>().UpdateDataInstanceAsync(request).ConfigureAwait(false);
		}
	}
}
