using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Client.ServiceFactory;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.Field;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.ListItem;
using TechnoPro.Common.ClientManager.ICore;
using TechnoPro.Common.ClientManager.ICore.CustomForms;
using TechnoPro.Common.Public;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.ClientManager.Core.CustomForms
{
	// Token: 0x02000072 RID: 114
	public class CustomFormListItemClientManager : ICustomFormListItemClientManager, IWebService
	{
		// Token: 0x06000421 RID: 1057 RVA: 0x00012854 File Offset: 0x00010A54
		public async Task<IList<CustomListItemDTO>> LoadListItemsByGroupIdAsync(Guid customListGroupId)
		{
			LoadListItemsByGroupIdReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadListItemsByGroupIdReq>();
			request.CustomListGroupId = customListGroupId;
			LoadListItemsByGroupIdResp loadListItemsByGroupIdResp = await ClientServiceFactory.GetClientInstance<ICustomFormListItem>().LoadListItemsByGroupIdAsync(request).ConfigureAwait(false);
			LoadListItemsByGroupIdResp result = loadListItemsByGroupIdResp;
			loadListItemsByGroupIdResp = null;
			LoadListItemsByGroupIdResp loadListItemsByGroupIdResp2 = result;
			return (loadListItemsByGroupIdResp2 != null) ? loadListItemsByGroupIdResp2.ListItems : null;
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x000128A0 File Offset: 0x00010AA0
		public IList<CustomListItemDTO> LoadListItemsByGroupId(Guid customListGroupId)
		{
			LoadListItemsByGroupIdReq loadListItemsByGroupIdReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadListItemsByGroupIdReq>();
			loadListItemsByGroupIdReq.CustomListGroupId = customListGroupId;
			return ClientServiceFactory.GetClientInstance<ICustomFormListItem>().LoadListItemsByGroupId(loadListItemsByGroupIdReq).ListItems;
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x000128D8 File Offset: 0x00010AD8
		public async Task<CustomListItemDTO> LoadListItemByListItemIdAsync(Guid listItemId)
		{
			LoadListItemByListItemIdReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadListItemByListItemIdReq>();
			request.ListItemId = listItemId;
			LoadListItemByListItemIdResp loadListItemByListItemIdResp = await ClientServiceFactory.GetClientInstance<ICustomFormListItem>().LoadListItemByListItemIdAsync(request).ConfigureAwait(false);
			LoadListItemByListItemIdResp result = loadListItemByListItemIdResp;
			loadListItemByListItemIdResp = null;
			LoadListItemByListItemIdResp loadListItemByListItemIdResp2 = result;
			return (loadListItemByListItemIdResp2 != null) ? loadListItemByListItemIdResp2.ListItem : null;
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00012924 File Offset: 0x00010B24
		public CustomListItemDTO LoadListItemByListItemId(Guid listItemId)
		{
			LoadListItemByListItemIdReq loadListItemByListItemIdReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadListItemByListItemIdReq>();
			loadListItemByListItemIdReq.ListItemId = listItemId;
			return ClientServiceFactory.GetClientInstance<ICustomFormListItem>().LoadListItemByListItemId(loadListItemByListItemIdReq).ListItem;
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0001295C File Offset: 0x00010B5C
		public async Task<Guid> CreateListGroupAsync(CustomListItemGroupDTO group)
		{
			CreateCustomListGroupReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<CreateCustomListGroupReq>();
			request.Group = group;
			CreateCustomListGroupResp createCustomListGroupResp = await ClientServiceFactory.GetClientInstance<ICustomFormListItem>().CreateCustomListGroupAsync(request).ConfigureAwait(false);
			CreateCustomListGroupResp result = createCustomListGroupResp;
			createCustomListGroupResp = null;
			CreateCustomListGroupResp createCustomListGroupResp2 = result;
			return (createCustomListGroupResp2 != null) ? createCustomListGroupResp2.GroupId : Guid.Empty;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x000129A8 File Offset: 0x00010BA8
		public async Task<Guid> CreateListItemAsync(Guid customListItemGroupId, CustomListItemDTO item)
		{
			CreateCustomListItemReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<CreateCustomListItemReq>();
			request.GroupId = customListItemGroupId;
			request.Item = item;
			CreateCustomListItemResp createCustomListItemResp = await ClientServiceFactory.GetClientInstance<ICustomFormListItem>().CreateCustomListItemAsync(request).ConfigureAwait(false);
			CreateCustomListItemResp result = createCustomListItemResp;
			createCustomListItemResp = null;
			CreateCustomListItemResp createCustomListItemResp2 = result;
			return (createCustomListItemResp2 != null) ? createCustomListItemResp2.ItemId : Guid.Empty;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x000129FC File Offset: 0x00010BFC
		public async Task UpdateListItemAsync(CustomListItemDTO item)
		{
			UpdateCustomListItemReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<UpdateCustomListItemReq>();
			request.Item = item;
			await ClientServiceFactory.GetClientInstance<ICustomFormListItem>().UpdateCustomListItemAsync(request).ConfigureAwait(false);
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00012A48 File Offset: 0x00010C48
		public async Task UpdateListItemGroupAsync(CustomListItemGroupDTO group)
		{
			UpdateCustomListItemGroupReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<UpdateCustomListItemGroupReq>();
			request.Group = group;
			await ClientServiceFactory.GetClientInstance<ICustomFormListItem>().UpdateCustomListItemGroupAsync(request).ConfigureAwait(false);
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00012A94 File Offset: 0x00010C94
		public async Task EnableOrDisableListItemAsync(Guid CustomListItemId, bool enable)
		{
			EnableOrDisableCustomListItemReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<EnableOrDisableCustomListItemReq>();
			request.ItemId = CustomListItemId;
			request.Enable = enable;
			await ClientServiceFactory.GetClientInstance<ICustomFormListItem>().EnableOrDisableCustomListItemAsync(request).ConfigureAwait(false);
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00012AE8 File Offset: 0x00010CE8
		public async Task EnableOrDisableListItemGroupAsync(Guid customListItemGroupId, bool enable)
		{
			EnableOrDisableCustomListItemGroupReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<EnableOrDisableCustomListItemGroupReq>();
			request.GroupId = customListItemGroupId;
			request.Enable = enable;
			await ClientServiceFactory.GetClientInstance<ICustomFormListItem>().EnableOrDisableCustomListItemGroupAsync(request).ConfigureAwait(false);
		}
	}
}
