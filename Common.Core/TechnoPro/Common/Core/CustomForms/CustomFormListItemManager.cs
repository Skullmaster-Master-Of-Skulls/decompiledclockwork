using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TechnoPro.Common.DAO.CustomForms;
using TechnoPro.Common.DAO.Impl.CustomForms;
using TechnoPro.Common.ICore.CustomForms;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.CustomForms.Field;

namespace TechnoPro.Common.Core.CustomForms
{
	// Token: 0x02000116 RID: 278
	public class CustomFormListItemManager : ICustomFormListItemManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000BAE RID: 2990 RVA: 0x0000672B File Offset: 0x0000492B
		public CustomFormListItemManager()
		{
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x00052FEB File Offset: 0x000511EB
		public CustomFormListItemManager(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000BB0 RID: 2992 RVA: 0x00052FFD File Offset: 0x000511FD
		// (set) Token: 0x06000BB1 RID: 2993 RVA: 0x00053005 File Offset: 0x00051205
		public OperationContext OpContext { get; set; }

		// Token: 0x06000BB2 RID: 2994 RVA: 0x00053010 File Offset: 0x00051210
		public async Task<CustomListItem> LoadListItemByListItemIdAsync(Guid listItemId)
		{
			ICustomFormListItemDAO dao = new CustomFormListItemDAO(this.OpContext);
			return await dao.LoadListItemByListItemIdAsync(listItemId);
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0005305C File Offset: 0x0005125C
		public CustomListItem LoadListItemByListItemId(Guid listItemId)
		{
			ICustomFormListItemDAO customFormListItemDAO = new CustomFormListItemDAO(this.OpContext);
			return customFormListItemDAO.LoadListItemByListItemId(listItemId);
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x00053084 File Offset: 0x00051284
		public async Task<IList<CustomListItem>> LoadListItemsByGroupIdAsync(Guid customListItemGroupId)
		{
			ICustomFormListItemDAO dao = new CustomFormListItemDAO(this.OpContext);
			return await dao.LoadListItemsByGroupIdAsync(customListItemGroupId);
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x000530D0 File Offset: 0x000512D0
		public IList<CustomListItem> LoadListItemsByGroupId(Guid customListItemGroupId)
		{
			ICustomFormListItemDAO customFormListItemDAO = new CustomFormListItemDAO(this.OpContext);
			return customFormListItemDAO.LoadListItemsByGroupId(customListItemGroupId);
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x000530F8 File Offset: 0x000512F8
		public async Task<Guid> CreateListGroupAsync(CustomListItemGroup group)
		{
			ICustomFormListItemDAO dao = new CustomFormListItemDAO(this.OpContext);
			return await dao.CreateListGroupAsync(group);
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x00053144 File Offset: 0x00051344
		public async Task<Guid> CreateListItemAsync(Guid customListItemGroupId, CustomListItem item)
		{
			ICustomFormListItemDAO dao = new CustomFormListItemDAO(this.OpContext);
			return await dao.CreateListItemAsync(customListItemGroupId, item);
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x00053198 File Offset: 0x00051398
		public async Task UpdateListItemAsync(CustomListItem item)
		{
			ICustomFormListItemDAO dao = new CustomFormListItemDAO(this.OpContext);
			await dao.UpdateListItemAsync(item);
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x000531E4 File Offset: 0x000513E4
		public async Task UpdateListItemGroupAsync(CustomListItemGroup group)
		{
			ICustomFormListItemDAO dao = new CustomFormListItemDAO(this.OpContext);
			await dao.UpdateListItemGroupAsync(group);
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x00053230 File Offset: 0x00051430
		public async Task EnableOrDisableListItemAsync(Guid CustomListItemId, bool enable)
		{
			ICustomFormListItemDAO dao = new CustomFormListItemDAO(this.OpContext);
			await dao.EnableOrDisableListItemAsync(CustomListItemId, enable);
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x00053284 File Offset: 0x00051484
		public async Task EnableOrDisableListItemGroupAsync(Guid customListItemGroupId, bool enable)
		{
			ICustomFormListItemDAO dao = new CustomFormListItemDAO(this.OpContext);
			await dao.EnableOrDisableListItemGroupAsync(customListItemGroupId, enable);
		}
	}
}
