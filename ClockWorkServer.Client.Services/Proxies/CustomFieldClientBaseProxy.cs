using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.Field;
using TechnoPro.Common.Public;

namespace TechnoPro.ClockWorkServer.Client.Services.Proxies
{
	// Token: 0x02000070 RID: 112
	internal class CustomFieldClientBaseProxy : ClientBase<ICustomField>, ICustomField, IService
	{
		// Token: 0x060004C7 RID: 1223 RVA: 0x0000D65B File Offset: 0x0000B85B
		public CustomFieldClientBaseProxy(string endpoint)
			: base(endpoint)
		{
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0000D666 File Offset: 0x0000B866
		public CustomFieldClientBaseProxy(Binding binding, EndpointAddress endpointAddress)
			: base(binding, endpointAddress)
		{
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0000D674 File Offset: 0x0000B874
		public async Task<CreateDataInstanceResp> CreateDataInstanceAsync(CreateDataInstanceReq Request)
		{
			return await base.Channel.CreateDataInstanceAsync(Request);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0000D6C0 File Offset: 0x0000B8C0
		public async Task<DeleteDataInstanceResp> DeleteDataInstanceAsync(DeleteDataInstanceReq Request)
		{
			return await base.Channel.DeleteDataInstanceAsync(Request);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x0000D70C File Offset: 0x0000B90C
		public async Task<UpdateDataInstanceResp> UpdateDataInstanceAsync(UpdateDataInstanceReq Request)
		{
			return await base.Channel.UpdateDataInstanceAsync(Request);
		}
	}
}
