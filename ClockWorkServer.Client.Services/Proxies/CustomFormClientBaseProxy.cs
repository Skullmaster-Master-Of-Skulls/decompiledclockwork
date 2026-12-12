using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.Form;
using TechnoPro.Common.Public;

namespace TechnoPro.ClockWorkServer.Client.Services.Proxies
{
	// Token: 0x02000072 RID: 114
	internal class CustomFormClientBaseProxy : ClientBase<ICustomForm>, ICustomForm, IService
	{
		// Token: 0x060004D4 RID: 1236 RVA: 0x0000D923 File Offset: 0x0000BB23
		public CustomFormClientBaseProxy(string endpoint)
			: base(endpoint)
		{
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x0000D92E File Offset: 0x0000BB2E
		public CustomFormClientBaseProxy(Binding binding, EndpointAddress endpointAddress)
			: base(binding, endpointAddress)
		{
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x0000D93C File Offset: 0x0000BB3C
		public async Task<LoadFormByIdResp> LoadFormByIdAsync(LoadFormByIdReq Request)
		{
			return await base.Channel.LoadFormByIdAsync(Request);
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x0000D988 File Offset: 0x0000BB88
		public LoadFormByIdResp LoadFormById(LoadFormByIdReq Request)
		{
			return base.Channel.LoadFormById(Request);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0000D9A8 File Offset: 0x0000BBA8
		public async Task<CreateCustomFormResp> CreateCustomFormAsync(CreateCustomFormReq Request)
		{
			return await base.Channel.CreateCustomFormAsync(Request);
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x0000D9F4 File Offset: 0x0000BBF4
		public async Task<DeleteCustomFormResp> DeleteCustomFormAsync(DeleteCustomFormReq Request)
		{
			return await base.Channel.DeleteCustomFormAsync(Request);
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0000DA40 File Offset: 0x0000BC40
		public async Task<UpdateCustomFormResp> UpdateCustomFormAsync(UpdateCustomFormReq Request)
		{
			return await base.Channel.UpdateCustomFormAsync(Request);
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x0000DA8C File Offset: 0x0000BC8C
		public async Task<LoadAllCustomFormsResp> LoadAllCustomFormsAsync(LoadAllCustomFormsReq Request)
		{
			return await base.Channel.LoadAllCustomFormsAsync(Request);
		}
	}
}
