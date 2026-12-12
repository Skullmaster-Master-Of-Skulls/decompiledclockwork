using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.ListItem;
using TechnoPro.Common.Public;

namespace TechnoPro.ClockWorkServer.Client.Services.Proxies
{
	// Token: 0x02000074 RID: 116
	internal class CustomFormListItemClientBaseProxy : ClientBase<ICustomFormListItem>, ICustomFormListItem, IService
	{
		// Token: 0x060004E8 RID: 1256 RVA: 0x0000DDBF File Offset: 0x0000BFBF
		public CustomFormListItemClientBaseProxy(string endpoint)
			: base(endpoint)
		{
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0000DDCA File Offset: 0x0000BFCA
		public CustomFormListItemClientBaseProxy(Binding binding, EndpointAddress endpointAddress)
			: base(binding, endpointAddress)
		{
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0000DDD8 File Offset: 0x0000BFD8
		public async Task<LoadListItemsByGroupIdResp> LoadListItemsByGroupIdAsync(LoadListItemsByGroupIdReq Request)
		{
			return await base.Channel.LoadListItemsByGroupIdAsync(Request);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0000DE24 File Offset: 0x0000C024
		public LoadListItemsByGroupIdResp LoadListItemsByGroupId(LoadListItemsByGroupIdReq Request)
		{
			return base.Channel.LoadListItemsByGroupId(Request);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0000DE44 File Offset: 0x0000C044
		public async Task<LoadListItemByListItemIdResp> LoadListItemByListItemIdAsync(LoadListItemByListItemIdReq Request)
		{
			return await base.Channel.LoadListItemByListItemIdAsync(Request);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0000DE90 File Offset: 0x0000C090
		public LoadListItemByListItemIdResp LoadListItemByListItemId(LoadListItemByListItemIdReq Request)
		{
			return base.Channel.LoadListItemByListItemId(Request);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0000DEB0 File Offset: 0x0000C0B0
		public async Task<CreateCustomListGroupResp> CreateCustomListGroupAsync(CreateCustomListGroupReq Request)
		{
			return await base.Channel.CreateCustomListGroupAsync(Request);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0000DEFC File Offset: 0x0000C0FC
		public async Task<CreateCustomListItemResp> CreateCustomListItemAsync(CreateCustomListItemReq Request)
		{
			return await base.Channel.CreateCustomListItemAsync(Request);
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0000DF48 File Offset: 0x0000C148
		public async Task<UpdateCustomListItemResp> UpdateCustomListItemAsync(UpdateCustomListItemReq Request)
		{
			return await base.Channel.UpdateCustomListItemAsync(Request);
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0000DF94 File Offset: 0x0000C194
		public async Task<UpdateCustomListItemGroupResp> UpdateCustomListItemGroupAsync(UpdateCustomListItemGroupReq Request)
		{
			return await base.Channel.UpdateCustomListItemGroupAsync(Request);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0000DFE0 File Offset: 0x0000C1E0
		public async Task<EnableOrDisableCustomListItemResp> EnableOrDisableCustomListItemAsync(EnableOrDisableCustomListItemReq Request)
		{
			return await base.Channel.EnableOrDisableCustomListItemAsync(Request);
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0000E02C File Offset: 0x0000C22C
		public async Task<EnableOrDisableCustomListItemGroupResp> EnableOrDisableCustomListItemGroupAsync(EnableOrDisableCustomListItemGroupReq Request)
		{
			return await base.Channel.EnableOrDisableCustomListItemGroupAsync(Request);
		}
	}
}
