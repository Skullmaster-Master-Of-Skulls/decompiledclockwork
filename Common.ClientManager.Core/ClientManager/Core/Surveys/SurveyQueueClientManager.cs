using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Client.ServiceFactory;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.DynamicForms;
using TechnoPro.ClockWorkServer.Contracts.DTO.Surveys;
using TechnoPro.Common.ClientManager.ICore;
using TechnoPro.Common.ClientManager.ICore.Surveys;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.Surveys;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.ClientManager.Core.Surveys
{
	// Token: 0x02000014 RID: 20
	public class SurveyQueueClientManager : ISurveyQueueClientManager, IWebService
	{
		// Token: 0x060000A0 RID: 160 RVA: 0x00004744 File Offset: 0x00002944
		public async Task<bool> DeleteSurveyQueueItemAsync(int peopleSurveyId)
		{
			DeleteSurveyQueueItemReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<DeleteSurveyQueueItemReq>();
			request.PeopleSurveyId = peopleSurveyId;
			DeleteSurveyQueueItemResp deleteSurveyQueueItemResp = await ClientServiceFactory.GetClientInstance<ISurveyQueue>().DeleteSurveyQueueItemAsync(request);
			DeleteSurveyQueueItemResp deleteSurveyQueueItemResp2 = deleteSurveyQueueItemResp;
			return deleteSurveyQueueItemResp2 != null && deleteSurveyQueueItemResp2.CompletedSuccessfully;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00004790 File Offset: 0x00002990
		public async Task<IList<SurveyStatusDTO>> LoadLookupSurveyStatusesAsync()
		{
			LoadLookupSurveyStatusesReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadLookupSurveyStatusesReq>();
			LoadLookupSurveyStatusesResp loadLookupSurveyStatusesResp = await ClientServiceFactory.GetClientInstance<ISurveyQueue>().LoadLookupSurveyStatusesAsync(request);
			LoadLookupSurveyStatusesResp loadLookupSurveyStatusesResp2 = loadLookupSurveyStatusesResp;
			return (loadLookupSurveyStatusesResp2 != null) ? loadLookupSurveyStatusesResp2.Statuses : null;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000047D4 File Offset: 0x000029D4
		public async Task<SurveyQueueItemDTO> LoadSurveyQueueItemAsync(int peopleSurveyId)
		{
			LoadSurveyQueueItemReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadSurveyQueueItemReq>();
			request.PeopleSurveyId = peopleSurveyId;
			LoadSurveyQueueItemResp loadSurveyQueueItemResp = await ClientServiceFactory.GetClientInstance<ISurveyQueue>().LoadSurveyQueueItemAsync(request);
			LoadSurveyQueueItemResp loadSurveyQueueItemResp2 = loadSurveyQueueItemResp;
			return (loadSurveyQueueItemResp2 != null) ? loadSurveyQueueItemResp2.Item : null;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004820 File Offset: 0x00002A20
		public async Task<IList<DynamicDataDTO>> LoadSurveyQueueItemFormDataItemsAsync(int peopleSurveyId)
		{
			LoadSurveyQueueItemFormDataItemsReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadSurveyQueueItemFormDataItemsReq>();
			request.PeopleSurveyId = peopleSurveyId;
			LoadSurveyQueueItemFormDataItemsResp loadSurveyQueueItemFormDataItemsResp = await ClientServiceFactory.GetClientInstance<ISurveyQueue>().LoadSurveyQueueItemFormDataItemsAsync(request);
			LoadSurveyQueueItemFormDataItemsResp loadSurveyQueueItemFormDataItemsResp2 = loadSurveyQueueItemFormDataItemsResp;
			return (loadSurveyQueueItemFormDataItemsResp2 != null) ? loadSurveyQueueItemFormDataItemsResp2.DataItems : null;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000486C File Offset: 0x00002A6C
		public async Task<IList<SurveyQueueItemDTO>> LoadSurveyQueueItemsAsync(int surveyId, DateTime startDate, DateTime? endDate, int filterByAssignedCounsellorPid, params eSurveyStatusType[] surveyTypesToExclude)
		{
			LoadSurveyQueueItemsReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadSurveyQueueItemsReq>();
			request.SurveyId = surveyId;
			request.StartDate = startDate;
			request.EndDate = endDate;
			request.FilterByAssignedCounsellorPid = filterByAssignedCounsellorPid;
			request.SurveyTypesToExclude = surveyTypesToExclude;
			LoadSurveyQueueItemsResp loadSurveyQueueItemsResp = await ClientServiceFactory.GetClientInstance<ISurveyQueue>().LoadSurveyQueueItemsAsync(request);
			LoadSurveyQueueItemsResp loadSurveyQueueItemsResp2 = loadSurveyQueueItemsResp;
			return (loadSurveyQueueItemsResp2 != null) ? loadSurveyQueueItemsResp2.Items : null;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000048D8 File Offset: 0x00002AD8
		public async Task<SurveyQueueItemDTO> UpdateSurveyQueueItemStaffNoteAndStatusAsync(int peopleSurveyId, int? newPeopleSurveyStatusId, string newStaffNote)
		{
			UpdateSurveyQueueItemStaffNoteAndStatusReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<UpdateSurveyQueueItemStaffNoteAndStatusReq>();
			request.PeopleSurveyId = peopleSurveyId;
			request.NewPeopleSurveyStatusId = newPeopleSurveyStatusId;
			request.NewStaffNote = newStaffNote;
			UpdateSurveyQueueItemStaffNoteAndStatusResp updateSurveyQueueItemStaffNoteAndStatusResp = await ClientServiceFactory.GetClientInstance<ISurveyQueue>().UpdateSurveyQueueItemStaffNoteAndStatusAsync(request);
			UpdateSurveyQueueItemStaffNoteAndStatusResp updateSurveyQueueItemStaffNoteAndStatusResp2 = updateSurveyQueueItemStaffNoteAndStatusResp;
			return (updateSurveyQueueItemStaffNoteAndStatusResp2 != null) ? updateSurveyQueueItemStaffNoteAndStatusResp2.RefreshedItem : null;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00004934 File Offset: 0x00002B34
		public async Task<SurveyQueueItemDTO> UpdateSurveyQueueItemStaffNoteAsync(int peopleSurveyId, string newStaffNote)
		{
			UpdateSurveyQueueItemStaffNoteReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<UpdateSurveyQueueItemStaffNoteReq>();
			request.PeopleSurveyId = peopleSurveyId;
			request.NewStaffNote = newStaffNote;
			UpdateSurveyQueueItemStaffNoteResp updateSurveyQueueItemStaffNoteResp = await ClientServiceFactory.GetClientInstance<ISurveyQueue>().UpdateSurveyQueueItemStaffNoteAsync(request);
			UpdateSurveyQueueItemStaffNoteResp updateSurveyQueueItemStaffNoteResp2 = updateSurveyQueueItemStaffNoteResp;
			return (updateSurveyQueueItemStaffNoteResp2 != null) ? updateSurveyQueueItemStaffNoteResp2.RefreshedItem : null;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00004988 File Offset: 0x00002B88
		public async Task<SurveyQueueItemDTO> UpdateSurveyQueueItemStatusAsync(int peopleSurveyId, int? newPeopleSurveyStatusId)
		{
			UpdateSurveyQueueItemStatusReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<UpdateSurveyQueueItemStatusReq>();
			request.PeopleSurveyId = peopleSurveyId;
			request.NewPeopleSurveyStatusId = newPeopleSurveyStatusId;
			UpdateSurveyQueueItemStatusResp updateSurveyQueueItemStatusResp = await ClientServiceFactory.GetClientInstance<ISurveyQueue>().UpdateSurveyQueueItemStatusAsync(request);
			UpdateSurveyQueueItemStatusResp updateSurveyQueueItemStatusResp2 = updateSurveyQueueItemStatusResp;
			return (updateSurveyQueueItemStatusResp2 != null) ? updateSurveyQueueItemStatusResp2.RefreshedItem : null;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000049DC File Offset: 0x00002BDC
		public async Task<IList<SurveyDTO>> LoadAllowedSurveysAsync()
		{
			LoadAllowedSurveysReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadAllowedSurveysReq>();
			LoadAllowedSurveysResp loadAllowedSurveysResp = await ClientServiceFactory.GetClientInstance<ISurveyQueue>().LoadAllowedSurveysAsync(request);
			LoadAllowedSurveysResp loadAllowedSurveysResp2 = loadAllowedSurveysResp;
			return (loadAllowedSurveysResp2 != null) ? loadAllowedSurveysResp2.AllowedSurveys : null;
		}
	}
}
