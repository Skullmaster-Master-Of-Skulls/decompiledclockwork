using System;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Client.ServiceFactory;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.DynamicForms;
using TechnoPro.ClockWorkServer.Contracts.DTO.Files;
using TechnoPro.ClockWorkServer.Contracts.DTO.StudentFiles;
using TechnoPro.Common.ClientManager.ICore;
using TechnoPro.Common.ClientManager.ICore.StudentFiles;
using TechnoPro.Common.Public;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.ClientManager.Core.StudentFiles
{
	// Token: 0x02000015 RID: 21
	public class StudentFileClientManager : IStudentFileClientManager, IWebService
	{
		// Token: 0x060000AA RID: 170 RVA: 0x00004A20 File Offset: 0x00002C20
		public BinaryFileDTO LoadFileFromDynamicFileDescription(int studentPersonId, DynamicFileDescriptionDTO fileDescription)
		{
			LoadFileFromDynamicFileDescriptionReq loadFileFromDynamicFileDescriptionReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadFileFromDynamicFileDescriptionReq>();
			loadFileFromDynamicFileDescriptionReq.StudentPersonId = studentPersonId;
			loadFileFromDynamicFileDescriptionReq.DynamicFileDescription = fileDescription;
			return ClientServiceFactory.GetClientInstance<IStudentFile>().LoadFileFromDynamicFileDescription(loadFileFromDynamicFileDescriptionReq).File;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00004A60 File Offset: 0x00002C60
		public async Task<BinaryFileDTO> LoadFileFromDynamicFileDescriptionAsync(int studentPersonId, DynamicFileDescriptionDTO fileDescription)
		{
			LoadFileFromDynamicFileDescriptionReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadFileFromDynamicFileDescriptionReq>();
			request.StudentPersonId = studentPersonId;
			request.DynamicFileDescription = fileDescription;
			IStudentFile item = ClientServiceFactory.GetClientInstance<IStudentFile>();
			LoadFileFromDynamicFileDescriptionResp result = item.LoadFileFromDynamicFileDescription(request);
			return result.File;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00004AB4 File Offset: 0x00002CB4
		public StudentFileCategoryFileDescriptionsWithColDataDTO[] LoadStudentFileDescriptions(int studentPesonId)
		{
			LoadStudentFileDescriptionsReq loadStudentFileDescriptionsReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadStudentFileDescriptionsReq>();
			loadStudentFileDescriptionsReq.StudentPersonId = studentPesonId;
			return ClientServiceFactory.GetClientInstance<IStudentFile>().LoadStudentFileDescriptions(loadStudentFileDescriptionsReq).StudentFileCategoriesWithFileDescriptions;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00004AEC File Offset: 0x00002CEC
		public async Task<StudentFileCategoryFileDescriptionsWithColDataDTO[]> LoadStudentFileDescriptionsAsync(int studentPersonId)
		{
			LoadStudentFileDescriptionsReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadStudentFileDescriptionsReq>();
			request.StudentPersonId = studentPersonId;
			IStudentFile item = ClientServiceFactory.GetClientInstance<IStudentFile>();
			LoadStudentFileDescriptionsResp result = item.LoadStudentFileDescriptions(request);
			return result.StudentFileCategoriesWithFileDescriptions;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00004B38 File Offset: 0x00002D38
		public async Task<int> UploadStudentFileAsync(string StudentComment, BinaryFileDTO File)
		{
			UploadStudentFileReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<UploadStudentFileReq>();
			request.StudentComment = StudentComment;
			request.File = File;
			IStudentFile item = ClientServiceFactory.GetClientInstance<IStudentFile>();
			return item.UploadStudentFile(request).FileId;
		}
	}
}
