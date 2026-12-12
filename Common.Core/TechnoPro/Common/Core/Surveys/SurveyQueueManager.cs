using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechnoPro.Common.Core.DynamicForms;
using TechnoPro.Common.Core.UserSettingsPermissions;
using TechnoPro.Common.DAO.Impl.Surveys;
using TechnoPro.Common.DAO.Surveys;
using TechnoPro.Common.ICore.DynamicForms;
using TechnoPro.Common.ICore.Surveys;
using TechnoPro.Common.ICore.UserSettingsPermissions;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.DynamicForms;
using TechnoPro.Common.Public.Entities.Surveys;
using TechnoPro.Common.Public.Entities.UserSettingsPermissions.OldUserSettings;
using TechnoPro.Common.Public.Exceptions.PermissionDenied;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.Core.Surveys
{
	// Token: 0x02000039 RID: 57
	public class SurveyQueueManager : ISurveyQueueManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0000C36E File Offset: 0x0000A56E
		// (set) Token: 0x0600024B RID: 587 RVA: 0x0000C376 File Offset: 0x0000A576
		public OperationContext OpContext { get; set; }

		// Token: 0x0600024C RID: 588 RVA: 0x0000C37F File Offset: 0x0000A57F
		public SurveyQueueManager(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000C394 File Offset: 0x0000A594
		public async Task<IList<SurveyStatus>> LoadLookupSurveyStatusesAsync()
		{
			ICacheStorageManager cache = ObjectFactory.Resolve<ICacheStorageManager>();
			IList<SurveyStatus> statuses = cache["SurveyLookupStatuses"] as IList<SurveyStatus>;
			bool flag = statuses == null;
			if (flag)
			{
				ISurveyQueueDAO dao = new SurveyQueueDAO(this.OpContext);
				IList<SurveyStatus> list = await dao.LoadLookupSurveyStatusesAsync();
				statuses = list;
				list = null;
				cache.Insert("SurveyLookupStatuses", statuses, TimeSpan.FromHours(24.0));
				dao = null;
			}
			return statuses;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000C3D8 File Offset: 0x0000A5D8
		public async Task<IList<SurveyQueueItem>> LoadSurveyQueueItemsAsync(int surveyId, DateTime startDate, DateTime? endDate, int filterByAssignedCounsellorPid, params eSurveyStatusType[] surveyTypesToExclude)
		{
			bool flag = surveyTypesToExclude != null && surveyTypesToExclude.Length != 0;
			int[] statusIdsToExclude;
			if (flag)
			{
				IList<SurveyStatus> list = await this.LoadLookupSurveyStatusesAsync();
				IList<SurveyStatus> lookupStatuses = list;
				list = null;
				statusIdsToExclude = (from g in lookupStatuses
					where surveyTypesToExclude.Contains(g.StatusType)
					select g into m
					select m.PeopleSurveyStatusId).ToArray<int>();
				lookupStatuses = null;
			}
			else
			{
				statusIdsToExclude = null;
			}
			IOldUserSettingManager sm = new OldUserSettingManager(this.OpContext);
			List<int> list2 = await sm.GetSettingValue_ConcatenatedIntListAsync(this.OpContext.WhoAmI, eSettingCode.SETTING_Survey_AllowedSurveysInOnlineSurveyQueue);
			List<int> allowedSurveyIds = list2;
			list2 = null;
			if (surveyId < 1 || !allowedSurveyIds.Contains(surveyId))
			{
				throw new PermissionDeniedException("SurveyID not allowed (" + surveyId.ToString() + ")");
			}
			ISurveyQueueDAO dao = new SurveyQueueDAO(this.OpContext);
			return await dao.LoadSurveyQueueItemsAsync(surveyId, startDate, endDate, filterByAssignedCounsellorPid, statusIdsToExclude);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000C444 File Offset: 0x0000A644
		public async Task<bool> DeleteSurveyQueueItemAsync(int peopleSurveyId)
		{
			ISurveyQueueDAO dao = new SurveyQueueDAO(this.OpContext);
			int? num = await dao.LoadSurveyIdByPeopleSurveyId(peopleSurveyId);
			int? surveyId = num;
			num = null;
			bool flag;
			if (surveyId != null)
			{
				int? num2 = surveyId;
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
				List<int> list = await sm.GetSettingValue_ConcatenatedIntListAsync(this.OpContext.WhoAmI, eSettingCode.SETTING_Survey_AllowedSurveysInOnlineSurveyQueue);
				List<int> allowedSurveyIds = list;
				list = null;
				int? num2 = surveyId;
				int num3 = 1;
				if (((num2.GetValueOrDefault() < num3) & (num2 != null)) || !allowedSurveyIds.Contains(surveyId.Value))
				{
					throw new PermissionDeniedException("SurveyID not allowed (" + surveyId.ToString() + ")");
				}
				bool flag3 = await dao.DeleteSurveyQueueItemAsync(peopleSurveyId);
				flag2 = flag3;
			}
			return flag2;
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000C490 File Offset: 0x0000A690
		public async Task<IList<DynamicData>> LoadSurveyQueueItemFormDataItemsAsync(int peopleSurveyId)
		{
			SurveyQueueItem surveyQueueItem = await this.LoadSurveyQueueItemAsync(peopleSurveyId);
			SurveyQueueItem surveyItem = surveyQueueItem;
			surveyQueueItem = null;
			IList<DynamicData> list;
			if (surveyItem == null)
			{
				list = null;
			}
			else
			{
				IDynamicDataManager ddm = new DynamicDataManager(this.OpContext);
				List<DynamicData> list2 = await ddm.LoadDataAsync(new DynamicDataContext
				{
					PrimaryId = surveyItem.Student.PersonId,
					SecondaryId = surveyItem.PeopleSurveyId
				}, surveyItem.Survey.ScreenNum, eDynamicFormType.Survey);
				list = list2;
			}
			return list;
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000C4DC File Offset: 0x0000A6DC
		public async Task<SurveyQueueItem> LoadSurveyQueueItemAsync(int peopleSurveyId)
		{
			ISurveyQueueDAO dao = new SurveyQueueDAO(this.OpContext);
			SurveyQueueItem surveyQueueItem = await dao.LoadSurveyQueueItemAsync(peopleSurveyId);
			SurveyQueueItem item = surveyQueueItem;
			surveyQueueItem = null;
			SurveyQueueItem surveyQueueItem2;
			if (item == null)
			{
				surveyQueueItem2 = item;
			}
			else
			{
				IOldUserSettingManager sm = new OldUserSettingManager(this.OpContext);
				List<int> list = await sm.GetSettingValue_ConcatenatedIntListAsync(this.OpContext.WhoAmI, eSettingCode.SETTING_Survey_AllowedSurveysInOnlineSurveyQueue);
				List<int> allowedSurveyIds = list;
				list = null;
				int surveyId = item.Survey.SurveyId;
				if (surveyId < 1 || !allowedSurveyIds.Contains(surveyId))
				{
					throw new PermissionDeniedException("SurveyID not allowed (" + surveyId.ToString() + ")");
				}
				surveyQueueItem2 = item;
			}
			return surveyQueueItem2;
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000C528 File Offset: 0x0000A728
		public async Task<IList<Survey>> LoadAllowedSurveysAsync()
		{
			ISurveyManager surveyManager = new SurveyManager(this.OpContext);
			List<Survey> activeSurveys = surveyManager.GetAllSurveys();
			IOldUserSettingManager sm = new OldUserSettingManager(this.OpContext);
			List<int> list = await sm.GetSettingValue_ConcatenatedIntListAsync(this.OpContext.WhoAmI, eSettingCode.SETTING_Survey_AllowedSurveysInOnlineSurveyQueue);
			List<int> allowedSurveyIds = list;
			list = null;
			List<Survey> list2 = activeSurveys;
			return (list2 != null) ? list2.Where<Survey>((Survey g) => allowedSurveyIds.Contains(g.SurveyId)).ToList<Survey>() : null;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000C56C File Offset: 0x0000A76C
		public async Task<SurveyQueueItem> UpdateSurveyQueueItemStaffNoteAndStatusAsync(int peopleSurveyId, int? newPeopleSurveyStatusId, string newStaffNote)
		{
			ISurveyQueueDAO dao = new SurveyQueueDAO(this.OpContext);
			return await this.UpdateSurveyQueueItemAsync(peopleSurveyId, async () => await dao.UpdateSurveyQueueItemStaffNoteAndStatusAsync(peopleSurveyId, newPeopleSurveyStatusId, newStaffNote));
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000C5C8 File Offset: 0x0000A7C8
		public async Task<SurveyQueueItem> UpdateSurveyQueueItemStaffNoteAsync(int peopleSurveyId, string newStaffNote)
		{
			ISurveyQueueDAO dao = new SurveyQueueDAO(this.OpContext);
			return await this.UpdateSurveyQueueItemAsync(peopleSurveyId, async () => await dao.UpdateSurveyQueueItemStaffNoteAsync(peopleSurveyId, newStaffNote));
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000C61C File Offset: 0x0000A81C
		public async Task<SurveyQueueItem> UpdateSurveyQueueItemStatusAsync(int peopleSurveyId, int? newPeopleSurveyStatusId)
		{
			ISurveyQueueDAO dao = new SurveyQueueDAO(this.OpContext);
			return await this.UpdateSurveyQueueItemAsync(peopleSurveyId, async () => await dao.UpdateSurveyQueueItemStatusAsync(peopleSurveyId, newPeopleSurveyStatusId));
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000C670 File Offset: 0x0000A870
		private async Task<SurveyQueueItem> UpdateSurveyQueueItemAsync(int peopleSurveyId, Func<Task<SurveyQueueItem>> updateItem)
		{
			bool flag = peopleSurveyId < 1;
			SurveyQueueItem surveyQueueItem;
			if (flag)
			{
				surveyQueueItem = null;
			}
			else
			{
				ISurveyQueueDAO dao = new SurveyQueueDAO(this.OpContext);
				int? num = await dao.LoadSurveyIdByPeopleSurveyId(peopleSurveyId);
				int? surveyId = num;
				num = null;
				bool flag2;
				if (surveyId != null)
				{
					int? num2 = surveyId;
					int num3 = 1;
					flag2 = (num2.GetValueOrDefault() < num3) & (num2 != null);
				}
				else
				{
					flag2 = true;
				}
				if (flag2)
				{
					surveyQueueItem = null;
				}
				else
				{
					IOldUserSettingManager sm = new OldUserSettingManager(this.OpContext);
					List<int> list = await sm.GetSettingValue_ConcatenatedIntListAsync(this.OpContext.WhoAmI, eSettingCode.SETTING_Survey_AllowedSurveysInOnlineSurveyQueue);
					List<int> allowedSurveyIds = list;
					list = null;
					if (!allowedSurveyIds.Contains(surveyId.Value))
					{
						throw new PermissionDeniedException("SurveyID not allowed (" + surveyId.ToString() + ")");
					}
					SurveyQueueItem surveyQueueItem2 = await updateItem();
					surveyQueueItem = surveyQueueItem2;
				}
			}
			return surveyQueueItem;
		}
	}
}
