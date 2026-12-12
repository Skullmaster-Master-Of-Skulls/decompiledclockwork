using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.Form;
using TechnoPro.Common.Public;

namespace TechnoPro.ClockWorkServer.Client.Services.Proxies
{
	// Token: 0x02000071 RID: 113
	public class CustomFormReusableClientProxy : WCFTokenBasedReusableClientProxy<ICustomForm>, ICustomForm, IService
	{
		// Token: 0x060004CC RID: 1228 RVA: 0x0000D757 File Offset: 0x0000B957
		public CustomFormReusableClientProxy(string endpoint)
			: base(endpoint)
		{
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0000D762 File Offset: 0x0000B962
		public CustomFormReusableClientProxy(Binding binding, EndpointAddress endpointAddress)
			: base(binding, endpointAddress)
		{
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x0000D770 File Offset: 0x0000B970
		public async Task<LoadFormByIdResp> LoadFormByIdAsync(LoadFormByIdReq Request)
		{
			return await this.WrapServiceMethod<Task<LoadFormByIdResp>>(async () => await this.Proxy.LoadFormByIdAsync(Request));
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0000D7BC File Offset: 0x0000B9BC
		public LoadFormByIdResp LoadFormById(LoadFormByIdReq Request)
		{
			return this.WrapServiceMethod<LoadFormByIdResp>(() => this.Proxy.LoadFormById(Request));
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0000D7F4 File Offset: 0x0000B9F4
		public async Task<CreateCustomFormResp> CreateCustomFormAsync(CreateCustomFormReq Request)
		{
			return await this.WrapServiceMethod<Task<CreateCustomFormResp>>(async () => await this.Proxy.CreateCustomFormAsync(Request));
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0000D840 File Offset: 0x0000BA40
		public async Task<DeleteCustomFormResp> DeleteCustomFormAsync(DeleteCustomFormReq Request)
		{
			return await this.WrapServiceMethod<Task<DeleteCustomFormResp>>(async () => await this.Proxy.DeleteCustomFormAsync(Request));
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0000D88C File Offset: 0x0000BA8C
		public async Task<UpdateCustomFormResp> UpdateCustomFormAsync(UpdateCustomFormReq Request)
		{
			return await this.WrapServiceMethod<Task<UpdateCustomFormResp>>(async () => await this.Proxy.UpdateCustomFormAsync(Request));
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0000D8D8 File Offset: 0x0000BAD8
		public async Task<LoadAllCustomFormsResp> LoadAllCustomFormsAsync(LoadAllCustomFormsReq Request)
		{
			return await this.WrapServiceMethod<Task<LoadAllCustomFormsResp>>(async () => await this.Proxy.LoadAllCustomFormsAsync(Request));
		}
	}
}
