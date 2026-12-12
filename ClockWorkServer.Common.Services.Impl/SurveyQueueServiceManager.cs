using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Common.Services.Impl.Adapters;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.DynamicForms;
using TechnoPro.ClockWorkServer.Contracts.DTO.Surveys;
using TechnoPro.Common.Core.Mappers.DynamicForms;
using TechnoPro.Common.Core.Mappers.Surveys;
using TechnoPro.Common.Core.Surveys;
using TechnoPro.Common.ICore.Surveys;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.DynamicForms;
using TechnoPro.Common.Public.Entities.Surveys;

namespace TechnoPro.ClockWorkServer.Common.Services.Impl
{
	// Token: 0x02000091 RID: 145
	public class SurveyQueueServiceManager : ISurveyQueue, IService
	{
		// Token: 0x06000528 RID: 1320 RVA: 0x000181AC File Offset: 0x000163AC
		public async Task<DeleteSurveyQueueItemResp> DeleteSurveyQueueItemAsync(DeleteSurveyQueueItemReq request)
		{
			ISurveyQueueManager dm = new SurveyQueueManager(request.GetOperationContext());
			DeleteSurveyQueueItemResp deleteSurveyQueueItemResp = new DeleteSurveyQueueItemResp();
			DeleteSurveyQueueItemResp deleteSurveyQueueItemResp2 = deleteSurveyQueueItemResp;
			bool flag = await dm.DeleteSurveyQueueItemAsync(request.PeopleSurveyId);
			deleteSurveyQueueItemResp2.CompletedSuccessfully = flag;
			return deleteSurveyQueueItemResp;
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x000181F8 File Offset: 0x000163F8
		public async Task<LoadLookupSurveyStatusesResp> LoadLookupSurveyStatusesAsync(LoadLookupSurveyStatusesReq request)
		{
			ISurveyQueueManager dm = new SurveyQueueManager(request.GetOperationContext());
			LoadLookupSurveyStatusesResp loadLookupSurveyStatusesResp = new LoadLookupSurveyStatusesResp();
			LoadLookupSurveyStatusesResp loadLookupSurveyStatusesResp2 = loadLookupSurveyStatusesResp;
			IList<SurveyStatus> list = await dm.LoadLookupSurveyStatusesAsync();
			LoadLookupSurveyStatusesResp loadLookupSurveyStatusesResp3 = loadLookupSurveyStatusesResp2;
			IList<SurveyStatus> list2 = list;
			IList<SurveyStatusDTO> list3;
			if (list2 == null)
			{
				list3 = null;
			}
			else
			{
				list3 = list2.Select<SurveyStatus, SurveyStatusDTO>((SurveyStatus g) => g.ToDTO()).ToList<SurveyStatusDTO>();
			}
			loadLookupSurveyStatusesResp3.Statuses = list3;
			return loadLookupSurveyStatusesResp;
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00018244 File Offset: 0x00016444
		public async Task<LoadSurveyQueueItemResp> LoadSurveyQueueItemAsync(LoadSurveyQueueItemReq request)
		{
			ISurveyQueueManager dm = new SurveyQueueManager(request.GetOperationContext());
			LoadSurveyQueueItemResp loadSurveyQueueItemResp = new LoadSurveyQueueItemResp();
			LoadSurveyQueueItemResp loadSurveyQueueItemResp2 = loadSurveyQueueItemResp;
			SurveyQueueItem surveyQueueItem = await dm.LoadSurveyQueueItemAsync(request.PeopleSurveyId);
			LoadSurveyQueueItemResp loadSurveyQueueItemResp3 = loadSurveyQueueItemResp2;
			SurveyQueueItem surveyQueueItem2 = surveyQueueItem;
			loadSurveyQueueItemResp3.Item = ((surveyQueueItem2 != null) ? surveyQueueItem2.ToDTO() : null);
			return loadSurveyQueueItemResp;
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00018290 File Offset: 0x00016490
		public async Task<LoadSurveyQueueItemFormDataItemsResp> LoadSurveyQueueItemFormDataItemsAsync(LoadSurveyQueueItemFormDataItemsReq request)
		{
			ISurveyQueueManager dm = new SurveyQueueManager(request.GetOperationContext());
			LoadSurveyQueueItemFormDataItemsResp loadSurveyQueueItemFormDataItemsResp = new LoadSurveyQueueItemFormDataItemsResp();
			LoadSurveyQueueItemFormDataItemsResp loadSurveyQueueItemFormDataItemsResp2 = loadSurveyQueueItemFormDataItemsResp;
			IList<DynamicData> list = await dm.LoadSurveyQueueItemFormDataItemsAsync(request.PeopleSurveyId);
			LoadSurveyQueueItemFormDataItemsResp loadSurveyQueueItemFormDataItemsResp3 = loadSurveyQueueItemFormDataItemsResp2;
			IList<DynamicData> list2 = list;
			IList<DynamicDataDTO> list3;
			if (list2 == null)
			{
				list3 = null;
			}
			else
			{
				list3 = list2.Select<DynamicData, DynamicDataDTO>((DynamicData g) => g.ToDTO()).ToList<DynamicDataDTO>();
			}
			loadSurveyQueueItemFormDataItemsResp3.DataItems = list3;
			return loadSurveyQueueItemFormDataItemsResp;
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x000182DC File Offset: 0x000164DC
		public async Task<LoadSurveyQueueItemsResp> LoadSurveyQueueItemsAsync(LoadSurveyQueueItemsReq request)
		{
			ISurveyQueueManager dm = new SurveyQueueManager(request.GetOperationContext());
			LoadSurveyQueueItemsResp loadSurveyQueueItemsResp = new LoadSurveyQueueItemsResp();
			LoadSurveyQueueItemsResp loadSurveyQueueItemsResp2 = loadSurveyQueueItemsResp;
			IList<SurveyQueueItem> list = await dm.LoadSurveyQueueItemsAsync(request.SurveyId, request.StartDate, request.EndDate, request.FilterByAssignedCounsellorPid, request.SurveyTypesToExclude);
			LoadSurveyQueueItemsResp loadSurveyQueueItemsResp3 = loadSurveyQueueItemsResp2;
			IList<SurveyQueueItem> list2 = list;
			IList<SurveyQueueItemDTO> list3;
			if (list2 == null)
			{
				list3 = null;
			}
			else
			{
				list3 = list2.Select<SurveyQueueItem, SurveyQueueItemDTO>((SurveyQueueItem g) => g.ToDTO()).ToList<SurveyQueueItemDTO>();
			}
			loadSurveyQueueItemsResp3.Items = list3;
			return loadSurveyQueueItemsResp;
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00018328 File Offset: 0x00016528
		public async Task<UpdateSurveyQueueItemStaffNoteAndStatusResp> UpdateSurveyQueueItemStaffNoteAndStatusAsync(UpdateSurveyQueueItemStaffNoteAndStatusReq request)
		{
			ISurveyQueueManager dm = new SurveyQueueManager(request.GetOperationContext());
			UpdateSurveyQueueItemStaffNoteAndStatusResp updateSurveyQueueItemStaffNoteAndStatusResp = new UpdateSurveyQueueItemStaffNoteAndStatusResp();
			UpdateSurveyQueueItemStaffNoteAndStatusResp updateSurveyQueueItemStaffNoteAndStatusResp2 = updateSurveyQueueItemStaffNoteAndStatusResp;
			SurveyQueueItem surveyQueueItem = await dm.UpdateSurveyQueueItemStaffNoteAndStatusAsync(request.PeopleSurveyId, request.NewPeopleSurveyStatusId, request.NewStaffNote);
			UpdateSurveyQueueItemStaffNoteAndStatusResp updateSurveyQueueItemStaffNoteAndStatusResp3 = updateSurveyQueueItemStaffNoteAndStatusResp2;
			SurveyQueueItem surveyQueueItem2 = surveyQueueItem;
			updateSurveyQueueItemStaffNoteAndStatusResp3.RefreshedItem = ((surveyQueueItem2 != null) ? surveyQueueItem2.ToDTO() : null);
			return updateSurveyQueueItemStaffNoteAndStatusResp;
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x00018374 File Offset: 0x00016574
		public async Task<UpdateSurveyQueueItemStaffNoteResp> UpdateSurveyQueueItemStaffNoteAsync(UpdateSurveyQueueItemStaffNoteReq request)
		{
			ISurveyQueueManager dm = new SurveyQueueManager(request.GetOperationContext());
			UpdateSurveyQueueItemStaffNoteResp updateSurveyQueueItemStaffNoteResp = new UpdateSurveyQueueItemStaffNoteResp();
			UpdateSurveyQueueItemStaffNoteResp updateSurveyQueueItemStaffNoteResp2 = updateSurveyQueueItemStaffNoteResp;
			SurveyQueueItem surveyQueueItem = await dm.UpdateSurveyQueueItemStaffNoteAsync(request.PeopleSurveyId, request.NewStaffNote);
			UpdateSurveyQueueItemStaffNoteResp updateSurveyQueueItemStaffNoteResp3 = updateSurveyQueueItemStaffNoteResp2;
			SurveyQueueItem surveyQueueItem2 = surveyQueueItem;
			updateSurveyQueueItemStaffNoteResp3.RefreshedItem = ((surveyQueueItem2 != null) ? surveyQueueItem2.ToDTO() : null);
			return updateSurveyQueueItemStaffNoteResp;
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x000183C0 File Offset: 0x000165C0
		public async Task<UpdateSurveyQueueItemStatusResp> UpdateSurveyQueueItemStatusAsync(UpdateSurveyQueueItemStatusReq request)
		{
			ISurveyQueueManager dm = new SurveyQueueManager(request.GetOperationContext());
			UpdateSurveyQueueItemStatusResp updateSurveyQueueItemStatusResp = new UpdateSurveyQueueItemStatusResp();
			UpdateSurveyQueueItemStatusResp updateSurveyQueueItemStatusResp2 = updateSurveyQueueItemStatusResp;
			SurveyQueueItem surveyQueueItem = await dm.UpdateSurveyQueueItemStatusAsync(request.PeopleSurveyId, request.NewPeopleSurveyStatusId);
			UpdateSurveyQueueItemStatusResp updateSurveyQueueItemStatusResp3 = updateSurveyQueueItemStatusResp2;
			SurveyQueueItem surveyQueueItem2 = surveyQueueItem;
			updateSurveyQueueItemStatusResp3.RefreshedItem = ((surveyQueueItem2 != null) ? surveyQueueItem2.ToDTO() : null);
			return updateSurveyQueueItemStatusResp;
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0001840C File Offset: 0x0001660C
		public async Task<LoadAllowedSurveysResp> LoadAllowedSurveysAsync(LoadAllowedSurveysReq request)
		{
			ISurveyQueueManager dm = new SurveyQueueManager(request.GetOperationContext());
			LoadAllowedSurveysResp loadAllowedSurveysResp = new LoadAllowedSurveysResp();
			LoadAllowedSurveysResp loadAllowedSurveysResp2 = loadAllowedSurveysResp;
			IList<Survey> list = await dm.LoadAllowedSurveysAsync();
			LoadAllowedSurveysResp loadAllowedSurveysResp3 = loadAllowedSurveysResp2;
			IList<Survey> list2 = list;
			IList<SurveyDTO> list3;
			if (list2 == null)
			{
				list3 = null;
			}
			else
			{
				list3 = list2.Select<Survey, SurveyDTO>((Survey g) => g.ToDTO()).ToList<SurveyDTO>();
			}
			loadAllowedSurveysResp3.AllowedSurveys = list3;
			return loadAllowedSurveysResp;
		}
	}
}
