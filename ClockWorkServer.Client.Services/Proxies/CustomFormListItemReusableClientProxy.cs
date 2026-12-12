using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.ListItem;
using TechnoPro.Common.Public;

namespace TechnoPro.ClockWorkServer.Client.Services.Proxies
{
	// Token: 0x02000073 RID: 115
	public class CustomFormListItemReusableClientProxy : WCFTokenBasedReusableClientProxy<ICustomFormListItem>, ICustomFormListItem, IService
	{
		// Token: 0x060004DC RID: 1244 RVA: 0x0000DAD7 File Offset: 0x0000BCD7
		public CustomFormListItemReusableClientProxy(string endpoint)
			: base(endpoint)
		{
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x0000DAE2 File Offset: 0x0000BCE2
		public CustomFormListItemReusableClientProxy(Binding binding, EndpointAddress endpointAddress)
			: base(binding, endpointAddress)
		{
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0000DAF0 File Offset: 0x0000BCF0
		public async Task<LoadListItemsByGroupIdResp> LoadListItemsByGroupIdAsync(LoadListItemsByGroupIdReq Request)
		{
			return await this.WrapServiceMethod<Task<LoadListItemsByGroupIdResp>>(async () => await this.Proxy.LoadListItemsByGroupIdAsync(Request));
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x0000DB3C File Offset: 0x0000BD3C
		public LoadListItemsByGroupIdResp LoadListItemsByGroupId(LoadListItemsByGroupIdReq Request)
		{
			return this.WrapServiceMethod<LoadListItemsByGroupIdResp>(() => this.Proxy.LoadListItemsByGroupId(Request));
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x0000DB74 File Offset: 0x0000BD74
		public async Task<LoadListItemByListItemIdResp> LoadListItemByListItemIdAsync(LoadListItemByListItemIdReq Request)
		{
			return await this.WrapServiceMethod<Task<LoadListItemByListItemIdResp>>(async () => await this.Proxy.LoadListItemByListItemIdAsync(Request));
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0000DBC0 File Offset: 0x0000BDC0
		public LoadListItemByListItemIdResp LoadListItemByListItemId(LoadListItemByListItemIdReq Request)
		{
			return this.WrapServiceMethod<LoadListItemByListItemIdResp>(() => this.Proxy.LoadListItemByListItemId(Request));
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x0000DBF8 File Offset: 0x0000BDF8
		public async Task<CreateCustomListGroupResp> CreateCustomListGroupAsync(CreateCustomListGroupReq Request)
		{
			return await this.WrapServiceMethod<Task<CreateCustomListGroupResp>>(async () => await this.Proxy.CreateCustomListGroupAsync(Request));
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0000DC44 File Offset: 0x0000BE44
		public async Task<CreateCustomListItemResp> CreateCustomListItemAsync(CreateCustomListItemReq Request)
		{
			return await this.WrapServiceMethod<Task<CreateCustomListItemResp>>(async () => await this.Proxy.CreateCustomListItemAsync(Request));
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0000DC90 File Offset: 0x0000BE90
		public async Task<UpdateCustomListItemResp> UpdateCustomListItemAsync(UpdateCustomListItemReq Request)
		{
			return await this.WrapServiceMethod<Task<UpdateCustomListItemResp>>(async () => await this.Proxy.UpdateCustomListItemAsync(Request));
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0000DCDC File Offset: 0x0000BEDC
		public async Task<UpdateCustomListItemGroupResp> UpdateCustomListItemGroupAsync(UpdateCustomListItemGroupReq Request)
		{
			return await this.WrapServiceMethod<Task<UpdateCustomListItemGroupResp>>(async () => await this.Proxy.UpdateCustomListItemGroupAsync(Request));
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0000DD28 File Offset: 0x0000BF28
		public async Task<EnableOrDisableCustomListItemResp> EnableOrDisableCustomListItemAsync(EnableOrDisableCustomListItemReq Request)
		{
			return await this.WrapServiceMethod<Task<EnableOrDisableCustomListItemResp>>(async () => await this.Proxy.EnableOrDisableCustomListItemAsync(Request));
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0000DD74 File Offset: 0x0000BF74
		public async Task<EnableOrDisableCustomListItemGroupResp> EnableOrDisableCustomListItemGroupAsync(EnableOrDisableCustomListItemGroupReq Request)
		{
			return await this.WrapServiceMethod<Task<EnableOrDisableCustomListItemGroupResp>>(async () => await this.Proxy.EnableOrDisableCustomListItemGroupAsync(Request));
		}
	}
}
