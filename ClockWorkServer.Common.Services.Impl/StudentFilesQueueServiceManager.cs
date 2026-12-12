using System;
using System.Collections.Generic;
using System.Linq;
using TechnoPro.ClockWorkServer.Common.Services.Impl.Adapters;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.StudentFiles;
using TechnoPro.Common.Core.Mappers.StudentFiles;
using TechnoPro.Common.Core.StudentFiles;
using TechnoPro.Common.ICore.StudentFiles;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.StudentFiles;

namespace TechnoPro.ClockWorkServer.Common.Services.Impl
{
	// Token: 0x02000090 RID: 144
	public class StudentFilesQueueServiceManager : IStudentFilesQueue, IService
	{
		// Token: 0x06000524 RID: 1316 RVA: 0x00018058 File Offset: 0x00016258
		public LoadStudentFilesQueueFileItemsByStudentResp LoadStudentFilesQueueFileItemsByStudent(LoadStudentFilesQueueFileItemsByStudentReq Request)
		{
			IStudentFilesQueueManager studentFilesQueueManager = new StudentFilesQueueManager(Request.GetOperationContext());
			LoadStudentFilesQueueFileItemsByStudentResp loadStudentFilesQueueFileItemsByStudentResp = new LoadStudentFilesQueueFileItemsByStudentResp();
			IList<StudentFilesQueueFileItem> list = studentFilesQueueManager.LoadStudentFilesQueueFileItemsByStudent(Request.PersonId);
			IList<StudentFilesQueueFileItemDTO> list2;
			if (list == null)
			{
				list2 = null;
			}
			else
			{
				list2 = list.Select<StudentFilesQueueFileItem, StudentFilesQueueFileItemDTO>((StudentFilesQueueFileItem g) => g.ToDTO()).ToList<StudentFilesQueueFileItemDTO>();
			}
			loadStudentFilesQueueFileItemsByStudentResp.Items = list2;
			return loadStudentFilesQueueFileItemsByStudentResp;
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x000180C0 File Offset: 0x000162C0
		public LoadStudentFilesQueueItemsResp LoadStudentFilesQueueItems(LoadStudentFilesQueueItemsReq Request)
		{
			IStudentFilesQueueManager studentFilesQueueManager = new StudentFilesQueueManager(Request.GetOperationContext());
			LoadStudentFilesQueueItemsResp loadStudentFilesQueueItemsResp = new LoadStudentFilesQueueItemsResp();
			IStudentFilesQueueManager studentFilesQueueManager2 = studentFilesQueueManager;
			StudentFilesQueueLoadParametersDTO loadParameters = Request.LoadParameters;
			StudentFilesQueueItems studentFilesQueueItems = studentFilesQueueManager2.LoadStudentFilesQueueItems((loadParameters != null) ? loadParameters.ToDomainObject() : null);
			loadStudentFilesQueueItemsResp.QueueItems = ((studentFilesQueueItems != null) ? studentFilesQueueItems.ToDTO() : null);
			return loadStudentFilesQueueItemsResp;
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00018110 File Offset: 0x00016310
		public UpdateStudentFilesQueueStudentItemResp UpdateStudentFilesQueueStudentItem(UpdateStudentFilesQueueStudentItemReq Request)
		{
			IStudentFilesQueueManager studentFilesQueueManager = new StudentFilesQueueManager(Request.GetOperationContext());
			UpdateStudentFilesQueueStudentItemResp updateStudentFilesQueueStudentItemResp = new UpdateStudentFilesQueueStudentItemResp();
			IStudentFilesQueueManager studentFilesQueueManager2 = studentFilesQueueManager;
			int personId = Request.PersonId;
			IList<StudentFilesQueueFileItemDTO> allUpdatedFileItemsForStudent = Request.AllUpdatedFileItemsForStudent;
			IList<StudentFilesQueueFileItem> list;
			if (allUpdatedFileItemsForStudent == null)
			{
				list = null;
			}
			else
			{
				list = allUpdatedFileItemsForStudent.Select<StudentFilesQueueFileItemDTO, StudentFilesQueueFileItem>((StudentFilesQueueFileItemDTO g) => g.ToDomainObject()).ToList<StudentFilesQueueFileItem>();
			}
			IList<StudentFilesQueueFileItem> list2 = studentFilesQueueManager2.UpdateStudentFilesQueueStudentItem(personId, list);
			IList<StudentFilesQueueFileItemDTO> list3;
			if (list2 == null)
			{
				list3 = null;
			}
			else
			{
				list3 = list2.Select<StudentFilesQueueFileItem, StudentFilesQueueFileItemDTO>((StudentFilesQueueFileItem g) => g.ToDTO()).ToList<StudentFilesQueueFileItemDTO>();
			}
			updateStudentFilesQueueStudentItemResp.ReloadedFilesItems = list3;
			return updateStudentFilesQueueStudentItemResp;
		}
	}
}
