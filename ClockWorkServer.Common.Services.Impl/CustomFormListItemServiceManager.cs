using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Common.Services.Impl.Adapters;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.Field;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.ListItem;
using TechnoPro.Common.Core.CustomForms;
using TechnoPro.Common.Core.Mappers.CustomForms.Field;
using TechnoPro.Common.ICore.CustomForms;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.CustomForms.Field;

namespace TechnoPro.ClockWorkServer.Common.Services.Impl
{
	// Token: 0x02000033 RID: 51
	public class CustomFormListItemServiceManager : ICustomFormListItem, IService
	{
		// Token: 0x06000206 RID: 518 RVA: 0x0000A068 File Offset: 0x00008268
		public async Task<LoadListItemsByGroupIdResp> LoadListItemsByGroupIdAsync(LoadListItemsByGroupIdReq Request)
		{
			ICustomFormListItemManager cfm = new CustomFormListItemManager(Request.GetOperationContext());
			IList<CustomListItem> list = await cfm.LoadListItemsByGroupIdAsync(Request.CustomListGroupId);
			IList<CustomListItem> items = list;
			list = null;
			LoadListItemsByGroupIdResp loadListItemsByGroupIdResp = new LoadListItemsByGroupIdResp();
			IList<CustomListItem> list2 = items;
			List<CustomListItemDTO> list3;
			if (list2 == null)
			{
				list3 = null;
			}
			else
			{
				list3 = list2.Select<CustomListItem, CustomListItemDTO>((CustomListItem g) => g.ToDTO()).ToList<CustomListItemDTO>();
			}
			loadListItemsByGroupIdResp.ListItems = list3;
			return loadListItemsByGroupIdResp;
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000A0B4 File Offset: 0x000082B4
		public LoadListItemsByGroupIdResp LoadListItemsByGroupId(LoadListItemsByGroupIdReq Request)
		{
			ICustomFormListItemManager customFormListItemManager = new CustomFormListItemManager(Request.GetOperationContext());
			IList<CustomListItem> list = customFormListItemManager.LoadListItemsByGroupId(Request.CustomListGroupId);
			LoadListItemsByGroupIdResp loadListItemsByGroupIdResp = new LoadListItemsByGroupIdResp();
			List<CustomListItemDTO> list2;
			if (list == null)
			{
				list2 = null;
			}
			else
			{
				list2 = list.Select<CustomListItem, CustomListItemDTO>((CustomListItem g) => g.ToDTO()).ToList<CustomListItemDTO>();
			}
			loadListItemsByGroupIdResp.ListItems = list2;
			return loadListItemsByGroupIdResp;
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000A11C File Offset: 0x0000831C
		public async Task<LoadListItemByListItemIdResp> LoadListItemByListItemIdAsync(LoadListItemByListItemIdReq Request)
		{
			ICustomFormListItemManager cfm = new CustomFormListItemManager(Request.GetOperationContext());
			CustomListItem customListItem = await cfm.LoadListItemByListItemIdAsync(Request.ListItemId);
			CustomListItem listItem = customListItem;
			customListItem = null;
			LoadListItemByListItemIdResp loadListItemByListItemIdResp = new LoadListItemByListItemIdResp();
			CustomListItem customListItem2 = listItem;
			loadListItemByListItemIdResp.ListItem = ((customListItem2 != null) ? customListItem2.ToDTO() : null);
			return loadListItemByListItemIdResp;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000A168 File Offset: 0x00008368
		public LoadListItemByListItemIdResp LoadListItemByListItemId(LoadListItemByListItemIdReq Request)
		{
			ICustomFormListItemManager customFormListItemManager = new CustomFormListItemManager(Request.GetOperationContext());
			CustomListItem customListItem = customFormListItemManager.LoadListItemByListItemId(Request.ListItemId);
			return new LoadListItemByListItemIdResp
			{
				ListItem = ((customListItem != null) ? customListItem.ToDTO() : null)
			};
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000A1AC File Offset: 0x000083AC
		public async Task<CreateCustomListGroupResp> CreateCustomListGroupAsync(CreateCustomListGroupReq Request)
		{
			ICustomFormListItemManager cfm = new CustomFormListItemManager(Request.GetOperationContext());
			CreateCustomListGroupResp createCustomListGroupResp = new CreateCustomListGroupResp();
			CreateCustomListGroupResp createCustomListGroupResp2 = createCustomListGroupResp;
			Guid guid = await cfm.CreateListGroupAsync(Request.Group.ToDomainObject());
			createCustomListGroupResp2.GroupId = guid;
			return createCustomListGroupResp;
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000A1F8 File Offset: 0x000083F8
		public async Task<CreateCustomListItemResp> CreateCustomListItemAsync(CreateCustomListItemReq Request)
		{
			ICustomFormListItemManager cfm = new CustomFormListItemManager(Request.GetOperationContext());
			CreateCustomListItemResp createCustomListItemResp = new CreateCustomListItemResp();
			CreateCustomListItemResp createCustomListItemResp2 = createCustomListItemResp;
			Guid guid = await cfm.CreateListItemAsync(Request.GroupId, Request.Item.ToDomainObject());
			createCustomListItemResp2.ItemId = guid;
			return createCustomListItemResp;
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000A244 File Offset: 0x00008444
		public async Task<UpdateCustomListItemResp> UpdateCustomListItemAsync(UpdateCustomListItemReq Request)
		{
			ICustomFormListItemManager cfm = new CustomFormListItemManager(Request.GetOperationContext());
			await cfm.UpdateListItemAsync(Request.Item.ToDomainObject());
			return new UpdateCustomListItemResp();
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000A290 File Offset: 0x00008490
		public async Task<UpdateCustomListItemGroupResp> UpdateCustomListItemGroupAsync(UpdateCustomListItemGroupReq Request)
		{
			ICustomFormListItemManager cfm = new CustomFormListItemManager(Request.GetOperationContext());
			await cfm.UpdateListItemGroupAsync(Request.Group.ToDomainObject());
			return new UpdateCustomListItemGroupResp();
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000A2DC File Offset: 0x000084DC
		public async Task<EnableOrDisableCustomListItemResp> EnableOrDisableCustomListItemAsync(EnableOrDisableCustomListItemReq Request)
		{
			ICustomFormListItemManager cfm = new CustomFormListItemManager(Request.GetOperationContext());
			await cfm.EnableOrDisableListItemAsync(Request.ItemId, Request.Enable);
			return new EnableOrDisableCustomListItemResp();
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000A328 File Offset: 0x00008528
		public async Task<EnableOrDisableCustomListItemGroupResp> EnableOrDisableCustomListItemGroupAsync(EnableOrDisableCustomListItemGroupReq Request)
		{
			ICustomFormListItemManager cfm = new CustomFormListItemManager(Request.GetOperationContext());
			await cfm.EnableOrDisableListItemGroupAsync(Request.GroupId, Request.Enable);
			return new EnableOrDisableCustomListItemGroupResp();
		}
	}
}
