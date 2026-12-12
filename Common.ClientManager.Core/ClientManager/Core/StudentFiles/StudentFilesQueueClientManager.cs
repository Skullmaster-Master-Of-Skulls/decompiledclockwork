using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Client.ServiceFactory;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.StudentFiles;
using TechnoPro.Common.ClientManager.ICore;
using TechnoPro.Common.ClientManager.ICore.StudentFiles;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.ClientManager.Core.StudentFiles
{
	// Token: 0x02000016 RID: 22
	public class StudentFilesQueueClientManager : IStudentFilesQueueClientManager, IWebService
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00004B8A File Offset: 0x00002D8A
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00004B8A File Offset: 0x00002D8A
		public OperationContext OpContext
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00004B94 File Offset: 0x00002D94
		public async Task<IList<StudentFilesQueueFileItemDTO>> LoadStudentFilesQueueFileItemsByStudentAsync(int pid)
		{
			LoadStudentFilesQueueFileItemsByStudentReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadStudentFilesQueueFileItemsByStudentReq>();
			request.PersonId = pid;
			IStudentFilesQueue item = ClientServiceFactory.GetClientInstance<IStudentFilesQueue>();
			LoadStudentFilesQueueFileItemsByStudentResp loadStudentFilesQueueFileItemsByStudentResp = item.LoadStudentFilesQueueFileItemsByStudent(request);
			return (loadStudentFilesQueueFileItemsByStudentResp != null) ? loadStudentFilesQueueFileItemsByStudentResp.Items : null;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00004BE0 File Offset: 0x00002DE0
		public async Task<StudentFilesQueueItemsDTO> LoadStudentFilesQueueItemsAsync(StudentFilesQueueLoadParametersDTO loadParameters)
		{
			LoadStudentFilesQueueItemsReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadStudentFilesQueueItemsReq>();
			request.LoadParameters = loadParameters;
			IStudentFilesQueue item = ClientServiceFactory.GetClientInstance<IStudentFilesQueue>();
			LoadStudentFilesQueueItemsResp loadStudentFilesQueueItemsResp = item.LoadStudentFilesQueueItems(request);
			return (loadStudentFilesQueueItemsResp != null) ? loadStudentFilesQueueItemsResp.QueueItems : null;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00004C2C File Offset: 0x00002E2C
		public async Task<IList<StudentFilesQueueFileItemDTO>> UpdateStudentFilesQueueStudentItemAsync(int pid, IList<StudentFilesQueueFileItemDTO> allUpdatedFileItemsForStudent)
		{
			UpdateStudentFilesQueueStudentItemReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<UpdateStudentFilesQueueStudentItemReq>();
			request.PersonId = pid;
			request.AllUpdatedFileItemsForStudent = allUpdatedFileItemsForStudent;
			IStudentFilesQueue item = ClientServiceFactory.GetClientInstance<IStudentFilesQueue>();
			UpdateStudentFilesQueueStudentItemResp updateStudentFilesQueueStudentItemResp = item.UpdateStudentFilesQueueStudentItem(request);
			return (updateStudentFilesQueueStudentItemResp != null) ? updateStudentFilesQueueStudentItemResp.ReloadedFilesItems : null;
		}
	}
}
