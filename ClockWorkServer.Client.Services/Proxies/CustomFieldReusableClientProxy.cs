using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.Field;
using TechnoPro.Common.Public;

namespace TechnoPro.ClockWorkServer.Client.Services.Proxies
{
	// Token: 0x0200006F RID: 111
	public class CustomFieldReusableClientProxy : WCFTokenBasedReusableClientProxy<ICustomField>, ICustomField, IService
	{
		// Token: 0x060004C2 RID: 1218 RVA: 0x0000D55F File Offset: 0x0000B75F
		public CustomFieldReusableClientProxy(string endpoint)
			: base(endpoint)
		{
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0000D56A File Offset: 0x0000B76A
		public CustomFieldReusableClientProxy(Binding binding, EndpointAddress endpointAddress)
			: base(binding, endpointAddress)
		{
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0000D578 File Offset: 0x0000B778
		public async Task<CreateDataInstanceResp> CreateDataInstanceAsync(CreateDataInstanceReq Request)
		{
			return await this.WrapServiceMethod<Task<CreateDataInstanceResp>>(async () => await this.Proxy.CreateDataInstanceAsync(Request));
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0000D5C4 File Offset: 0x0000B7C4
		public async Task<DeleteDataInstanceResp> DeleteDataInstanceAsync(DeleteDataInstanceReq Request)
		{
			return await this.WrapServiceMethod<Task<DeleteDataInstanceResp>>(async () => await this.Proxy.DeleteDataInstanceAsync(Request));
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0000D610 File Offset: 0x0000B810
		public async Task<UpdateDataInstanceResp> UpdateDataInstanceAsync(UpdateDataInstanceReq Request)
		{
			return await this.WrapServiceMethod<Task<UpdateDataInstanceResp>>(async () => await this.Proxy.UpdateDataInstanceAsync(Request));
		}
	}
}
