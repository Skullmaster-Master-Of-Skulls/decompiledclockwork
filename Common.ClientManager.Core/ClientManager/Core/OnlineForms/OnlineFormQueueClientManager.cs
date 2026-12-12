using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Client.ServiceFactory;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.DynamicForms;
using TechnoPro.ClockWorkServer.Contracts.DTO.OnlineForms;
using TechnoPro.Common.ClientManager.ICore;
using TechnoPro.Common.ClientManager.ICore.OnlineForms;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.OnlineForms;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.ClientManager.Core.OnlineForms
{
	// Token: 0x02000035 RID: 53
	public class OnlineFormQueueClientManager : IOnlineFormQueueClientManager, IWebService
	{
		// Token: 0x060001DA RID: 474 RVA: 0x00009094 File Offset: 0x00007294
		public async Task<bool> DeleteOnlineFormQueueItemAsync(int peopleOnlineFormId)
		{
			DeleteOnlineFormQueueItemReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<DeleteOnlineFormQueueItemReq>();
			request.PeopleOnlineFormId = peopleOnlineFormId;
			DeleteOnlineFormQueueItemResp deleteOnlineFormQueueItemResp = ClientServiceFactory.GetClientInstance<IOnlineFormQueue>().DeleteOnlineFormQueueItem(request);
			return deleteOnlineFormQueueItemResp != null && deleteOnlineFormQueueItemResp.CompletedSuccessfully;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x000090E0 File Offset: 0x000072E0
		public async Task<IList<OnlineFormStatusDTO>> LoadLookupOnlineFormStatusesAsync()
		{
			LoadLookupOnlineFormStatusesReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadLookupOnlineFormStatusesReq>();
			LoadLookupOnlineFormStatusesResp loadLookupOnlineFormStatusesResp = ClientServiceFactory.GetClientInstance<IOnlineFormQueue>().LoadLookupOnlineFormStatuses(request);
			return (loadLookupOnlineFormStatusesResp != null) ? loadLookupOnlineFormStatusesResp.OnlineFormStatuses : null;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00009124 File Offset: 0x00007324
		public async Task<OnlineFormQueueItemDTO> LoadOnlineFormQueueItemAsync(int peopleOnlineFormId)
		{
			LoadOnlineFormQueueItemReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadOnlineFormQueueItemReq>();
			request.PeopleOnlineFormId = peopleOnlineFormId;
			LoadOnlineFormQueueItemResp loadOnlineFormQueueItemResp = ClientServiceFactory.GetClientInstance<IOnlineFormQueue>().LoadOnlineFormQueueItem(request);
			return (loadOnlineFormQueueItemResp != null) ? loadOnlineFormQueueItemResp.Item : null;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00009170 File Offset: 0x00007370
		public async Task<IList<DynamicDataDTO>> LoadOnlineFormQueueItemFormDataItemsAsync(int peopleOnlineFormId)
		{
			LoadOnlineFormQueueItemFormDataItemsReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadOnlineFormQueueItemFormDataItemsReq>();
			request.PeopleOnlineFormId = peopleOnlineFormId;
			LoadOnlineFormQueueItemFormDataItemsResp loadOnlineFormQueueItemFormDataItemsResp = ClientServiceFactory.GetClientInstance<IOnlineFormQueue>().LoadOnlineFormQueueItemFormDataItems(request);
			return (loadOnlineFormQueueItemFormDataItemsResp != null) ? loadOnlineFormQueueItemFormDataItemsResp.DataItems : null;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x000091BC File Offset: 0x000073BC
		public async Task<IList<OnlineFormQueueItemDTO>> LoadOnlineFormQueueItemsAsync(int surveyId, DateTime startDate, DateTime? endDate, int filterByAssignedCounsellorPid, params eOnlineFormStatusType[] surveyTypesToExclude)
		{
			LoadOnlineFormQueueItemsReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadOnlineFormQueueItemsReq>();
			request.OnlineFormId = surveyId;
			request.StartDate = startDate;
			request.EndDate = endDate;
			request.FilterByAssignedCounsellorPid = filterByAssignedCounsellorPid;
			request.OnlineFormTypesToExclude = surveyTypesToExclude;
			LoadOnlineFormQueueItemsResp loadOnlineFormQueueItemsResp = ClientServiceFactory.GetClientInstance<IOnlineFormQueue>().LoadOnlineFormQueueItems(request);
			return (loadOnlineFormQueueItemsResp != null) ? loadOnlineFormQueueItemsResp.Items : null;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00009228 File Offset: 0x00007428
		public async Task<OnlineFormQueueItemDTO> UpdateOnlineFormQueueItemStaffNoteAndStatusAsync(int peopleOnlineFormId, int? newPeopleOnlineFormStatusId, string newStaffNote)
		{
			UpdateOnlineFormQueueItemStaffNoteAndStatusReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<UpdateOnlineFormQueueItemStaffNoteAndStatusReq>();
			request.PeopleOnlineFormId = peopleOnlineFormId;
			request.NewPeopleOnlineFormStatusId = newPeopleOnlineFormStatusId;
			request.NewStaffNote = newStaffNote;
			UpdateOnlineFormQueueItemStaffNoteAndStatusResp updateOnlineFormQueueItemStaffNoteAndStatusResp = ClientServiceFactory.GetClientInstance<IOnlineFormQueue>().UpdateOnlineFormQueueItemStaffNoteAndStatus(request);
			return (updateOnlineFormQueueItemStaffNoteAndStatusResp != null) ? updateOnlineFormQueueItemStaffNoteAndStatusResp.RefreshedItem : null;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00009284 File Offset: 0x00007484
		public async Task<OnlineFormQueueItemDTO> UpdateOnlineFormQueueItemStaffNoteAsync(int peopleOnlineFormId, string newStaffNote)
		{
			UpdateOnlineFormQueueItemStaffNoteReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<UpdateOnlineFormQueueItemStaffNoteReq>();
			request.PeopleOnlineFormId = peopleOnlineFormId;
			request.NewStaffNote = newStaffNote;
			UpdateOnlineFormQueueItemStaffNoteResp updateOnlineFormQueueItemStaffNoteResp = ClientServiceFactory.GetClientInstance<IOnlineFormQueue>().UpdateOnlineFormQueueItemStaffNote(request);
			return (updateOnlineFormQueueItemStaffNoteResp != null) ? updateOnlineFormQueueItemStaffNoteResp.RefreshedItem : null;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x000092D8 File Offset: 0x000074D8
		public async Task<OnlineFormQueueItemDTO> UpdateOnlineFormQueueItemStatusAsync(int peopleOnlineFormId, int? newPeopleOnlineFormStatusId)
		{
			UpdateOnlineFormQueueItemStatusReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<UpdateOnlineFormQueueItemStatusReq>();
			request.PeopleOnlineFormId = peopleOnlineFormId;
			request.NewPeopleOnlineFormStatusId = newPeopleOnlineFormStatusId;
			UpdateOnlineFormQueueItemStatusResp updateOnlineFormQueueItemStatusResp = ClientServiceFactory.GetClientInstance<IOnlineFormQueue>().UpdateOnlineFormQueueItemStatus(request);
			return (updateOnlineFormQueueItemStatusResp != null) ? updateOnlineFormQueueItemStatusResp.RefreshedItem : null;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000932C File Offset: 0x0000752C
		public async Task<IList<OnlineFormDTO>> LoadAllowedOnlineFormsAsync()
		{
			LoadAllowedOnlineFormsReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadAllowedOnlineFormsReq>();
			LoadAllowedOnlineFormsResp loadAllowedOnlineFormsResp = ClientServiceFactory.GetClientInstance<IOnlineFormQueue>().LoadAllowedOnlineForms(request);
			return (loadAllowedOnlineFormsResp != null) ? loadAllowedOnlineFormsResp.AllowedOnlineForms : null;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00009370 File Offset: 0x00007570
		public async Task<IList<OnlineFormQueueItemDTO>> LoadAllStudentOnlineFormsAsync(int studentPersonId)
		{
			LoadAllStudentOnlineFormsReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadAllStudentOnlineFormsReq>();
			request.StudentPersonId = studentPersonId;
			LoadAllStudentOnlineFormsResp loadAllStudentOnlineFormsResp = ClientServiceFactory.GetClientInstance<IOnlineFormQueue>().LoadAllStudentOnlineForms(request);
			return (loadAllStudentOnlineFormsResp != null) ? loadAllStudentOnlineFormsResp.Items : null;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x000093BC File Offset: 0x000075BC
		public async Task<IList<OnlineFormIdWithOpenItemsCountDTO>> LoadOnlineFormQueueFormsWithOpenItemsCountAsync(DateTime startDate, DateTime? endDate, int filterByAssignedCounsellorPid)
		{
			LoadOnlineFormQueueFormsWithOpenItemsCountReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadOnlineFormQueueFormsWithOpenItemsCountReq>();
			request.StartDate = startDate;
			request.EndDate = endDate;
			request.FilterByAssignedCounsellorPid = filterByAssignedCounsellorPid;
			LoadOnlineFormQueueFormsWithOpenItemsCountResp loadOnlineFormQueueFormsWithOpenItemsCountResp = ClientServiceFactory.GetClientInstance<IOnlineFormQueue>().LoadOnlineFormQueueFormsWithOpenItemsCount(request);
			return (loadOnlineFormQueueFormsWithOpenItemsCountResp != null) ? loadOnlineFormQueueFormsWithOpenItemsCountResp.Items : null;
		}
	}
}
