using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechnoPro.Common.Core.DynamicForms;
using TechnoPro.Common.Core.UserSettingsPermissions;
using TechnoPro.Common.DAO.Impl.OnlineForms;
using TechnoPro.Common.DAO.OnlineForms;
using TechnoPro.Common.ICore.DynamicForms;
using TechnoPro.Common.ICore.OnlineForms;
using TechnoPro.Common.ICore.UserSettingsPermissions;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.DynamicForms;
using TechnoPro.Common.Public.Entities.OnlineForms;
using TechnoPro.Common.Public.Entities.UserSettingsPermissions.OldUserSettings;
using TechnoPro.Common.Public.Exceptions.PermissionDenied;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.Core.OnlineForms
{
	// Token: 0x020000AC RID: 172
	public class OnlineFormQueueManager : IOnlineFormQueueManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x00024D82 File Offset: 0x00022F82
		// (set) Token: 0x0600064F RID: 1615 RVA: 0x00024D8A File Offset: 0x00022F8A
		public OperationContext OpContext { get; set; }

		// Token: 0x06000650 RID: 1616 RVA: 0x00024D93 File Offset: 0x00022F93
		public OnlineFormQueueManager(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00024DA8 File Offset: 0x00022FA8
		public async Task<IList<OnlineFormStatus>> LoadLookupOnlineFormStatusesAsync()
		{
			ICacheStorageManager cache = ObjectFactory.Resolve<ICacheStorageManager>();
			IList<OnlineFormStatus> statuses = cache["OnlineFormLookupStatuses"] as IList<OnlineFormStatus>;
			bool flag = statuses == null;
			if (flag)
			{
				IOnlineFormQueueDAO dao = new OnlineFormQueueDAO(this.OpContext);
				IList<OnlineFormStatus> list = await dao.LoadLookupOnlineFormStatusesAsync();
				statuses = list;
				list = null;
				cache.Insert("OnlineFormLookupStatuses", statuses, TimeSpan.FromHours(24.0));
				dao = null;
			}
			return statuses;
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00024DEC File Offset: 0x00022FEC
		public IList<OnlineFormStatus> LoadLookupOnlineFormStatuses()
		{
			ICacheStorageManager cacheStorageManager = ObjectFactory.Resolve<ICacheStorageManager>();
			IList<OnlineFormStatus> list = cacheStorageManager["OnlineFormLookupStatuses"] as IList<OnlineFormStatus>;
			bool flag = list == null;
			if (flag)
			{
				IOnlineFormQueueDAO onlineFormQueueDAO = new OnlineFormQueueDAO(this.OpContext);
				list = onlineFormQueueDAO.LoadLookupOnlineFormStatuses();
				cacheStorageManager.Insert("OnlineFormLookupStatuses", list, TimeSpan.FromHours(24.0));
			}
			return list;
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00024E50 File Offset: 0x00023050
		public async Task<IList<OnlineFormQueueItem>> LoadOnlineFormQueueItemsAsync(int onlineFormId, DateTime startDate, DateTime? endDate, int filterByAssignedCounsellorPid, params eOnlineFormStatusType[] onlineFormTypesToExclude)
		{
			bool flag = onlineFormTypesToExclude != null && onlineFormTypesToExclude.Length != 0;
			int[] statusIdsToExclude;
			if (flag)
			{
				IList<OnlineFormStatus> list = await this.LoadLookupOnlineFormStatusesAsync();
				IList<OnlineFormStatus> lookupStatuses = list;
				list = null;
				statusIdsToExclude = (from g in lookupStatuses
					where onlineFormTypesToExclude.Contains(g.StatusType)
					select g into m
					select m.PeopleOnlineFormStatusId).ToArray<int>();
				lookupStatuses = null;
			}
			else
			{
				statusIdsToExclude = null;
			}
			IOldUserSettingManager sm = new OldUserSettingManager(this.OpContext);
			List<int> list2 = await sm.GetSettingValue_ConcatenatedIntListAsync(this.OpContext.WhoAmI, eSettingCode.SETTING_OnlineForms_AllowedOnlineFormsInOnlineFormsQueue);
			List<int> allowedOnlineFormIds = list2;
			list2 = null;
			if (onlineFormId < 1 || !allowedOnlineFormIds.Contains(onlineFormId))
			{
				throw new PermissionDeniedException("OnlineFormID not allowed (" + onlineFormId.ToString() + ")");
			}
			IOnlineFormQueueDAO dao = new OnlineFormQueueDAO(this.OpContext);
			return await dao.LoadOnlineFormQueueItemsAsync(onlineFormId, startDate, endDate, filterByAssignedCounsellorPid, statusIdsToExclude);
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00024EBC File Offset: 0x000230BC
		public IList<OnlineFormQueueItem> LoadOnlineFormQueueItems(int onlineFormId, DateTime startDate, DateTime? endDate, int filterByAssignedCounsellorPid, params eOnlineFormStatusType[] onlineFormTypesToExclude)
		{
			bool flag = onlineFormTypesToExclude != null && onlineFormTypesToExclude.Length != 0;
			int[] array;
			if (flag)
			{
				IList<OnlineFormStatus> list = this.LoadLookupOnlineFormStatuses();
				array = (from g in list
					where onlineFormTypesToExclude.Contains(g.StatusType)
					select g into m
					select m.PeopleOnlineFormStatusId).ToArray<int>();
			}
			else
			{
				array = null;
			}
			IOldUserSettingManager oldUserSettingManager = new OldUserSettingManager(this.OpContext);
			List<int> settingValue_ConcatenatedIntList = oldUserSettingManager.GetSettingValue_ConcatenatedIntList(this.OpContext.WhoAmI, eSettingCode.SETTING_OnlineForms_AllowedOnlineFormsInOnlineFormsQueue);
			bool flag2 = onlineFormId < 1 || !settingValue_ConcatenatedIntList.Contains(onlineFormId);
			if (flag2)
			{
				throw new PermissionDeniedException("OnlineFormID not allowed (" + onlineFormId.ToString() + ")");
			}
			IOnlineFormQueueDAO onlineFormQueueDAO = new OnlineFormQueueDAO(this.OpContext);
			return onlineFormQueueDAO.LoadOnlineFormQueueItems(onlineFormId, startDate, endDate, filterByAssignedCounsellorPid, array);
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00024FB8 File Offset: 0x000231B8
		public async Task<IList<OnlineFormIdWithOpenItemsCount>> LoadOnlineFormQueueFormsWithOpenItemsCountAsync(DateTime startDate, DateTime? endDate, int filterByAssignedCounsellorPid)
		{
			IList<OnlineFormStatus> list = await this.LoadLookupOnlineFormStatusesAsync();
			IList<OnlineFormStatus> lookupStatuses = list;
			list = null;
			int[] statusIdsToExclude = (from g in lookupStatuses
				where g.StatusType == eOnlineFormStatusType.ClosedComplete || g.StatusType == eOnlineFormStatusType.ClosedIncomplete
				select g into m
				select m.PeopleOnlineFormStatusId).ToArray<int>();
			IOldUserSettingManager sm = new OldUserSettingManager(this.OpContext);
			List<int> list2 = await sm.GetSettingValue_ConcatenatedIntListAsync(this.OpContext.WhoAmI, eSettingCode.SETTING_OnlineForms_AllowedOnlineFormsInOnlineFormsQueue);
			List<int> allowedOnlineFormIds = list2;
			list2 = null;
			IOnlineFormQueueDAO dao = new OnlineFormQueueDAO(this.OpContext);
			return await dao.LoadOnlineFormQueueFormsWithOpenItemsCountAsync(allowedOnlineFormIds, startDate, endDate, filterByAssignedCounsellorPid, statusIdsToExclude);
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00025014 File Offset: 0x00023214
		public IList<OnlineFormIdWithOpenItemsCount> LoadOnlineFormQueueFormsWithOpenItemsCount(DateTime startDate, DateTime? endDate, int filterByAssignedCounsellorPid)
		{
			IList<OnlineFormStatus> list = this.LoadLookupOnlineFormStatuses();
			int[] array = (from g in list
				where g.StatusType == eOnlineFormStatusType.ClosedComplete || g.StatusType == eOnlineFormStatusType.ClosedIncomplete
				select g into m
				select m.PeopleOnlineFormStatusId).ToArray<int>();
			IOldUserSettingManager oldUserSettingManager = new OldUserSettingManager(this.OpContext);
			List<int> settingValue_ConcatenatedIntList = oldUserSettingManager.GetSettingValue_ConcatenatedIntList(this.OpContext.WhoAmI, eSettingCode.SETTING_OnlineForms_AllowedOnlineFormsInOnlineFormsQueue);
			IOnlineFormQueueDAO onlineFormQueueDAO = new OnlineFormQueueDAO(this.OpContext);
			return onlineFormQueueDAO.LoadOnlineFormQueueFormsWithOpenItemsCount(settingValue_ConcatenatedIntList, startDate, endDate, filterByAssignedCounsellorPid, array);
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x000250BC File Offset: 0x000232BC
		public async Task<bool> DeleteOnlineFormQueueItemAsync(int peopleOnlineFormId)
		{
			IOnlineFormQueueDAO dao = new OnlineFormQueueDAO(this.OpContext);
			int? num = await dao.LoadOnlineFormIdByPeopleOnlineFormIdAsync(peopleOnlineFormId);
			int? onlineFormId = num;
			num = null;
			bool flag;
			if (onlineFormId != null)
			{
				int? num2 = onlineFormId;
				int num3 = 1;
				flag = (num2.GetValueOrDefault() < num3) & (num2 != null);
			}
			else
			{
				flag = true;
			}
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				IOldUserSettingManager sm = new OldUserSettingManager(this.OpContext);
				List<int> list = await sm.GetSettingValue_ConcatenatedIntListAsync(this.OpContext.WhoAmI, eSettingCode.SETTING_OnlineForms_AllowedOnlineFormsInOnlineFormsQueue);
				List<int> allowedOnlineFormIds = list;
				list = null;
				int? num2 = onlineFormId;
				int num3 = 1;
				if (((num2.GetValueOrDefault() < num3) & (num2 != null)) || !allowedOnlineFormIds.Contains(onlineFormId.Value))
				{
					throw new PermissionDeniedException("OnlineFormID not allowed (" + onlineFormId.ToString() + ")");
				}
				bool flag3 = await dao.DeleteOnlineFormQueueItemAsync(peopleOnlineFormId);
				flag2 = flag3;
			}
			return flag2;
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00025108 File Offset: 0x00023308
		public bool DeleteOnlineFormQueueItem(int peopleOnlineFormId)
		{
			IOnlineFormQueueDAO onlineFormQueueDAO = new OnlineFormQueueDAO(this.OpContext);
			int? num = onlineFormQueueDAO.LoadOnlineFormIdByPeopleOnlineFormId(peopleOnlineFormId);
			bool flag;
			if (num != null)
			{
				int? num2 = num;
				int num3 = 1;
				flag = (num2.GetValueOrDefault() < num3) & (num2 != null);
			}
			else
			{
				flag = true;
			}
			bool flag2 = flag;
			bool flag3;
			if (flag2)
			{
				flag3 = false;
			}
			else
			{
				IOldUserSettingManager oldUserSettingManager = new OldUserSettingManager(this.OpContext);
				List<int> settingValue_ConcatenatedIntList = oldUserSettingManager.GetSettingValue_ConcatenatedIntList(this.OpContext.WhoAmI, eSettingCode.SETTING_OnlineForms_AllowedOnlineFormsInOnlineFormsQueue);
				int? num2 = num;
				int num3 = 1;
				bool flag4 = ((num2.GetValueOrDefault() < num3) & (num2 != null)) || !settingValue_ConcatenatedIntList.Contains(num.Value);
				if (flag4)
				{
					throw new PermissionDeniedException("OnlineFormID not allowed (" + num.ToString() + ")");
				}
				flag3 = onlineFormQueueDAO.DeleteOnlineFormQueueItem(peopleOnlineFormId);
			}
			return flag3;
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x000251E4 File Offset: 0x000233E4
		public async Task<IList<DynamicData>> LoadOnlineFormQueueItemFormDataItemsAsync(int peopleOnlineFormId)
		{
			OnlineFormQueueItem onlineFormQueueItem = await this.LoadOnlineFormQueueItemAsync(peopleOnlineFormId);
			OnlineFormQueueItem onlineFormItem = onlineFormQueueItem;
			onlineFormQueueItem = null;
			IList<DynamicData> list;
			if (onlineFormItem == null)
			{
				list = null;
			}
			else
			{
				IDynamicDataManager ddm = new DynamicDataManager(this.OpContext);
				List<DynamicData> list2 = await ddm.LoadDataAsync(new DynamicDataContext
				{
					PrimaryId = onlineFormItem.Student.PersonId,
					SecondaryId = onlineFormItem.PeopleOnlineFormId
				}, onlineFormItem.OnlineForm.ScreenNum, eDynamicFormType.OnlineForm);
				list = list2;
			}
			return list;
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x00025230 File Offset: 0x00023430
		public IList<DynamicData> LoadOnlineFormQueueItemFormDataItems(int peopleOnlineFormId)
		{
			OnlineFormQueueItem onlineFormQueueItem = this.LoadOnlineFormQueueItem(peopleOnlineFormId);
			bool flag = onlineFormQueueItem == null;
			IList<DynamicData> list;
			if (flag)
			{
				list = null;
			}
			else
			{
				IDynamicDataManager dynamicDataManager = new DynamicDataManager(this.OpContext);
				list = dynamicDataManager.LoadData(new DynamicDataContext
				{
					PrimaryId = onlineFormQueueItem.Student.PersonId,
					SecondaryId = onlineFormQueueItem.PeopleOnlineFormId
				}, onlineFormQueueItem.OnlineForm.ScreenNum, eDynamicFormType.OnlineForm);
			}
			return list;
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x0002529C File Offset: 0x0002349C
		public OnlineFormQueueItem LoadOnlineFormQueueItem(int peopleOnlineFormId)
		{
			IOnlineFormQueueDAO onlineFormQueueDAO = new OnlineFormQueueDAO(this.OpContext);
			OnlineFormQueueItem onlineFormQueueItem = onlineFormQueueDAO.LoadOnlineFormQueueItem(peopleOnlineFormId);
			bool flag = onlineFormQueueItem == null;
			OnlineFormQueueItem onlineFormQueueItem2;
			if (flag)
			{
				onlineFormQueueItem2 = onlineFormQueueItem;
			}
			else
			{
				IOldUserSettingManager oldUserSettingManager = new OldUserSettingManager(this.OpContext);
				List<int> settingValue_ConcatenatedIntList = oldUserSettingManager.GetSettingValue_ConcatenatedIntList(this.OpContext.WhoAmI, eSettingCode.SETTING_OnlineForms_AllowedOnlineFormsInOnlineFormsQueue);
				int onlineFormId = onlineFormQueueItem.OnlineForm.OnlineFormId;
				bool flag2 = onlineFormId < 1 || !settingValue_ConcatenatedIntList.Contains(onlineFormId);
				if (flag2)
				{
					throw new PermissionDeniedException("OnlineFormID not allowed (" + onlineFormId.ToString() + ")");
				}
				onlineFormQueueItem2 = onlineFormQueueItem;
			}
			return onlineFormQueueItem2;
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0002533C File Offset: 0x0002353C
		public async Task<OnlineFormQueueItem> LoadOnlineFormQueueItemAsync(int peopleOnlineFormId)
		{
			IOnlineFormQueueDAO dao = new OnlineFormQueueDAO(this.OpContext);
			OnlineFormQueueItem onlineFormQueueItem = await dao.LoadOnlineFormQueueItemAsync(peopleOnlineFormId);
			OnlineFormQueueItem item = onlineFormQueueItem;
			onlineFormQueueItem = null;
			OnlineFormQueueItem onlineFormQueueItem2;
			if (item == null)
			{
				onlineFormQueueItem2 = item;
			}
			else
			{
				IOldUserSettingManager sm = new OldUserSettingManager(this.OpContext);
				List<int> list = await sm.GetSettingValue_ConcatenatedIntListAsync(this.OpContext.WhoAmI, eSettingCode.SETTING_OnlineForms_AllowedOnlineFormsInOnlineFormsQueue);
				List<int> allowedOnlineFormIds = list;
				list = null;
				int onlineFormId = item.OnlineForm.OnlineFormId;
				if (onlineFormId < 1 || !allowedOnlineFormIds.Contains(onlineFormId))
				{
					throw new PermissionDeniedException("OnlineFormID not allowed (" + onlineFormId.ToString() + ")");
				}
				onlineFormQueueItem2 = item;
			}
			return onlineFormQueueItem2;
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00025388 File Offset: 0x00023588
		public async Task<IList<OnlineForm>> LoadAllowedOnlineFormsAsync()
		{
			IOnlineFormManager onlineFormManager = new OnlineFormManager(this.OpContext);
			List<OnlineForm> activeOnlineForms = onlineFormManager.GetAllOnlineForms();
			IOldUserSettingManager sm = new OldUserSettingManager(this.OpContext);
			List<int> list = await sm.GetSettingValue_ConcatenatedIntListAsync(this.OpContext.WhoAmI, eSettingCode.SETTING_OnlineForms_AllowedOnlineFormsInOnlineFormsQueue);
			List<int> allowedOnlineFormIds = list;
			list = null;
			List<OnlineForm> list2 = activeOnlineForms;
			return (list2 != null) ? list2.Where<OnlineForm>((OnlineForm g) => allowedOnlineFormIds.Contains(g.OnlineFormId)).ToList<OnlineForm>() : null;
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x000253CC File Offset: 0x000235CC
		public IList<OnlineForm> LoadAllowedOnlineForms()
		{
			IOnlineFormManager onlineFormManager = new OnlineFormManager(this.OpContext);
			List<OnlineForm> allOnlineForms = onlineFormManager.GetAllOnlineForms();
			IOldUserSettingManager oldUserSettingManager = new OldUserSettingManager(this.OpContext);
			List<int> allowedOnlineFormIds = oldUserSettingManager.GetSettingValue_ConcatenatedIntList(this.OpContext.WhoAmI, eSettingCode.SETTING_OnlineForms_AllowedOnlineFormsInOnlineFormsQueue);
			return (allOnlineForms != null) ? allOnlineForms.Where<OnlineForm>((OnlineForm g) => allowedOnlineFormIds.Contains(g.OnlineFormId)).ToList<OnlineForm>() : null;
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00025440 File Offset: 0x00023640
		public async Task<OnlineFormQueueItem> UpdateOnlineFormQueueItemStaffNoteAndStatusAsync(int peopleOnlineFormId, int? newPeopleOnlineFormStatusId, string newStaffNote)
		{
			IOnlineFormQueueDAO dao = new OnlineFormQueueDAO(this.OpContext);
			return await this.UpdateOnlineFormQueueItemAsync(peopleOnlineFormId, async () => await dao.UpdateOnlineFormQueueItemStaffNoteAndStatusAsync(peopleOnlineFormId, newPeopleOnlineFormStatusId, newStaffNote));
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0002549C File Offset: 0x0002369C
		public OnlineFormQueueItem UpdateOnlineFormQueueItemStaffNoteAndStatus(int peopleOnlineFormId, int? newPeopleOnlineFormStatusId, string newStaffNote)
		{
			IOnlineFormQueueDAO dao = new OnlineFormQueueDAO(this.OpContext);
			return this.UpdateOnlineFormQueueItem(peopleOnlineFormId, () => dao.UpdateOnlineFormQueueItemStaffNoteAndStatus(peopleOnlineFormId, newPeopleOnlineFormStatusId, newStaffNote));
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x000254F4 File Offset: 0x000236F4
		public async Task<OnlineFormQueueItem> UpdateOnlineFormQueueItemStaffNoteAsync(int peopleOnlineFormId, string newStaffNote)
		{
			IOnlineFormQueueDAO dao = new OnlineFormQueueDAO(this.OpContext);
			return await this.UpdateOnlineFormQueueItemAsync(peopleOnlineFormId, async () => await dao.UpdateOnlineFormQueueItemStaffNoteAsync(peopleOnlineFormId, newStaffNote));
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00025548 File Offset: 0x00023748
		public OnlineFormQueueItem UpdateOnlineFormQueueItemStaffNote(int peopleOnlineFormId, string newStaffNote)
		{
			IOnlineFormQueueDAO dao = new OnlineFormQueueDAO(this.OpContext);
			return this.UpdateOnlineFormQueueItem(peopleOnlineFormId, () => dao.UpdateOnlineFormQueueItemStaffNote(peopleOnlineFormId, newStaffNote));
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00025598 File Offset: 0x00023798
		public async Task<OnlineFormQueueItem> UpdateOnlineFormQueueItemStatusAsync(int peopleOnlineFormId, int? newPeopleOnlineFormStatusId)
		{
			IOnlineFormQueueDAO dao = new OnlineFormQueueDAO(this.OpContext);
			return await this.UpdateOnlineFormQueueItemAsync(peopleOnlineFormId, async () => await dao.UpdateOnlineFormQueueItemStatusAsync(peopleOnlineFormId, newPeopleOnlineFormStatusId));
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x000255EC File Offset: 0x000237EC
		public OnlineFormQueueItem UpdateOnlineFormQueueItemStatus(int peopleOnlineFormId, int? newPeopleOnlineFormStatusId)
		{
			IOnlineFormQueueDAO dao = new OnlineFormQueueDAO(this.OpContext);
			return this.UpdateOnlineFormQueueItem(peopleOnlineFormId, () => dao.UpdateOnlineFormQueueItemStatus(peopleOnlineFormId, newPeopleOnlineFormStatusId));
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x0002563C File Offset: 0x0002383C
		private async Task<OnlineFormQueueItem> UpdateOnlineFormQueueItemAsync(int peopleOnlineFormId, Func<Task<OnlineFormQueueItem>> updateItem)
		{
			bool flag = peopleOnlineFormId < 1;
			OnlineFormQueueItem onlineFormQueueItem;
			if (flag)
			{
				onlineFormQueueItem = null;
			}
			else
			{
				IOnlineFormQueueDAO dao = new OnlineFormQueueDAO(this.OpContext);
				int? num = await dao.LoadOnlineFormIdByPeopleOnlineFormIdAsync(peopleOnlineFormId);
				int? onlineFormId = num;
				num = null;
				bool flag2;
				if (onlineFormId != null)
				{
					int? num2 = onlineFormId;
					int num3 = 1;
					flag2 = (num2.GetValueOrDefault() < num3) & (num2 != null);
				}
				else
				{
					flag2 = true;
				}
				if (flag2)
				{
					onlineFormQueueItem = null;
				}
				else
				{
					IOldUserSettingManager sm = new OldUserSettingManager(this.OpContext);
					List<int> list = await sm.GetSettingValue_ConcatenatedIntListAsync(this.OpContext.WhoAmI, eSettingCode.SETTING_OnlineForms_AllowedOnlineFormsInOnlineFormsQueue);
					List<int> allowedOnlineFormIds = list;
					list = null;
					if (!allowedOnlineFormIds.Contains(onlineFormId.Value))
					{
						throw new PermissionDeniedException("OnlineFormID not allowed (" + onlineFormId.ToString() + ")");
					}
					OnlineFormQueueItem onlineFormQueueItem2 = await updateItem();
					onlineFormQueueItem = onlineFormQueueItem2;
				}
			}
			return onlineFormQueueItem;
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x00025690 File Offset: 0x00023890
		private OnlineFormQueueItem UpdateOnlineFormQueueItem(int peopleOnlineFormId, Func<OnlineFormQueueItem> updateItem)
		{
			bool flag = peopleOnlineFormId < 1;
			OnlineFormQueueItem onlineFormQueueItem;
			if (flag)
			{
				onlineFormQueueItem = null;
			}
			else
			{
				IOnlineFormQueueDAO onlineFormQueueDAO = new OnlineFormQueueDAO(this.OpContext);
				int? num = onlineFormQueueDAO.LoadOnlineFormIdByPeopleOnlineFormId(peopleOnlineFormId);
				bool flag2;
				if (num != null)
				{
					int? num2 = num;
					int num3 = 1;
					flag2 = (num2.GetValueOrDefault() < num3) & (num2 != null);
				}
				else
				{
					flag2 = true;
				}
				bool flag3 = flag2;
				if (flag3)
				{
					onlineFormQueueItem = null;
				}
				else
				{
					IOldUserSettingManager oldUserSettingManager = new OldUserSettingManager(this.OpContext);
					List<int> settingValue_ConcatenatedIntList = oldUserSettingManager.GetSettingValue_ConcatenatedIntList(this.OpContext.WhoAmI, eSettingCode.SETTING_OnlineForms_AllowedOnlineFormsInOnlineFormsQueue);
					bool flag4 = !settingValue_ConcatenatedIntList.Contains(num.Value);
					if (flag4)
					{
						throw new PermissionDeniedException("OnlineFormID not allowed (" + num.ToString() + ")");
					}
					onlineFormQueueItem = updateItem();
				}
			}
			return onlineFormQueueItem;
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x0002575C File Offset: 0x0002395C
		public async Task<IList<OnlineFormQueueItem>> LoadAllStudentOnlineFormsAsync(int studentPersonId)
		{
			IOnlineFormQueueDAO dao = new OnlineFormQueueDAO(this.OpContext);
			IList<OnlineFormQueueItem> list = await dao.LoadAllStudentOnlineFormsAsync(studentPersonId);
			IList<OnlineFormQueueItem> studentForms = list;
			list = null;
			IOldUserSettingManager sm = new OldUserSettingManager(this.OpContext);
			List<int> list2 = await sm.GetSettingValue_ConcatenatedIntListAsync(this.OpContext.WhoAmI, eSettingCode.SETTING_OnlineForms_AllowedOnlineFormsInOnlineFormsQueue);
			List<int> allowedOnlineFormIds = list2;
			list2 = null;
			IList<OnlineFormQueueItem> list3 = studentForms;
			return (list3 != null) ? list3.Where<OnlineFormQueueItem>((OnlineFormQueueItem g) => allowedOnlineFormIds.Contains(g.OnlineForm.OnlineFormId)).ToList<OnlineFormQueueItem>() : null;
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x000257A8 File Offset: 0x000239A8
		public IList<OnlineFormQueueItem> LoadAllStudentOnlineForms(int studentPersonId)
		{
			IOnlineFormQueueDAO onlineFormQueueDAO = new OnlineFormQueueDAO(this.OpContext);
			IList<OnlineFormQueueItem> list = onlineFormQueueDAO.LoadAllStudentOnlineForms(studentPersonId);
			IOldUserSettingManager oldUserSettingManager = new OldUserSettingManager(this.OpContext);
			List<int> allowedOnlineFormIds = oldUserSettingManager.GetSettingValue_ConcatenatedIntList(this.OpContext.WhoAmI, eSettingCode.SETTING_OnlineForms_AllowedOnlineFormsInOnlineFormsQueue);
			return (list != null) ? list.Where<OnlineFormQueueItem>((OnlineFormQueueItem g) => allowedOnlineFormIds.Contains(g.OnlineForm.OnlineFormId)).ToList<OnlineFormQueueItem>() : null;
		}
	}
}
