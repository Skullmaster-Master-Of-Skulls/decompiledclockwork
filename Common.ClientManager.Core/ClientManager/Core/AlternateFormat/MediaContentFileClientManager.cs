using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Client.ServiceFactory;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.AlternativeFormat;
using TechnoPro.ClockWorkServer.Contracts.DTO.FileStorage;
using TechnoPro.Common.ClientManager.ICore;
using TechnoPro.Common.ClientManager.ICore.AlternateFormat;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.AlternativeFormat;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.ClientManager.Core.AlternateFormat
{
	// Token: 0x0200009E RID: 158
	public class MediaContentFileClientManager : IMediaContentFileClientManager, IWebService
	{
		// Token: 0x060005EA RID: 1514 RVA: 0x0001A308 File Offset: 0x00018508
		public MediaContentFileWithoutDataDTO CreateMediaContentFileInfo(MediaContentFileWithoutDataDTO fileInfo)
		{
			CreateMediaContentFileInfoReq createMediaContentFileInfoReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<CreateMediaContentFileInfoReq>();
			createMediaContentFileInfoReq.MediaContentFile = fileInfo;
			return ClientServiceFactory.GetClientInstance<IMediaContentFile>().CreateMediaContentFileInfo(createMediaContentFileInfoReq).MediaContentFile;
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0001A340 File Offset: 0x00018540
		public async Task<MediaContentFileWithoutDataDTO> CreateMediaContentFileInfoAsync(MediaContentFileWithoutDataDTO fileInfo)
		{
			CreateMediaContentFileInfoReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<CreateMediaContentFileInfoReq>();
			request.MediaContentFile = fileInfo;
			CreateMediaContentFileInfoResp createMediaContentFileInfoResp = await ClientServiceFactory.GetClientInstance<IMediaContentFile>().CreateMediaContentFileInfoAsync(request).ConfigureAwait(false);
			CreateMediaContentFileInfoResp resp = createMediaContentFileInfoResp;
			createMediaContentFileInfoResp = null;
			return resp.MediaContentFile;
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0001A38C File Offset: 0x0001858C
		public IList<MediaContentFileWithoutDataDTO> LoadMediaContentFileByContent(Guid mediaContentId, int studentId = 0)
		{
			LoadMediaContentFileByContentReq loadMediaContentFileByContentReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadMediaContentFileByContentReq>();
			loadMediaContentFileByContentReq.MediaContentID = mediaContentId;
			loadMediaContentFileByContentReq.StudentId = studentId;
			return ClientServiceFactory.GetClientInstance<IMediaContentFile>().LoadMediaContentFileByContent(loadMediaContentFileByContentReq).MediaContentFiles;
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0001A3CC File Offset: 0x000185CC
		public IList<StudentMediaContentFileWithProofOfPurchaseInfoDTO> LoadMediaContentFileByStudentId(int studentId)
		{
			LoadMediaContentFileByStudentIdReq loadMediaContentFileByStudentIdReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadMediaContentFileByStudentIdReq>();
			loadMediaContentFileByStudentIdReq.StudentId = studentId;
			return ClientServiceFactory.GetClientInstance<IMediaContentFile>().LoadMediaContentFileByStudentId(loadMediaContentFileByStudentIdReq).MediaContentFiles;
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0001A404 File Offset: 0x00018604
		public void UpdateMediaContentFileWithoutData(MediaContentFileWithoutDataDTO mediaContentFile)
		{
			UpdateMediaContentFileWithoutDataReq updateMediaContentFileWithoutDataReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<UpdateMediaContentFileWithoutDataReq>();
			updateMediaContentFileWithoutDataReq.MediaContentFile = mediaContentFile;
			ClientServiceFactory.GetClientInstance<IMediaContentFile>().UpdateMediaContentFileWithoutData(updateMediaContentFileWithoutDataReq);
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0001A434 File Offset: 0x00018634
		public async Task DeleteMediaContentFileAsync(FileIdentifierDTO mediaContentFileId)
		{
			DeleteMediaContentFileReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<DeleteMediaContentFileReq>();
			request.FileId = mediaContentFileId;
			await ClientServiceFactory.GetClientInstance<IMediaContentFile>().DeleteMediaContentFileAsync(request).ConfigureAwait(false);
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0001A480 File Offset: 0x00018680
		public IList<MediaContentFileWithoutDataDTO> GetMediaContentFileMatching(string searchText, int lucourseid = 0)
		{
			GetMediaContentFileMatchingReq getMediaContentFileMatchingReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<GetMediaContentFileMatchingReq>();
			getMediaContentFileMatchingReq.SearchText = searchText;
			getMediaContentFileMatchingReq.LuCourseid = lucourseid;
			return ClientServiceFactory.GetClientInstance<IMediaContentFile>().GetMediaContentFileMatching(getMediaContentFileMatchingReq).MediaContentFileList;
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0001A4C0 File Offset: 0x000186C0
		public IList<MediaContentFileWithoutDataDTO> LoadMediaContentFileByMediaContentPerFormatId(int mediaContentPerFormatId, int studentId = 0)
		{
			LoadMediaContentFileByMediaContentPerFormatIdReq loadMediaContentFileByMediaContentPerFormatIdReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadMediaContentFileByMediaContentPerFormatIdReq>();
			loadMediaContentFileByMediaContentPerFormatIdReq.MediaContentPerFormatId = mediaContentPerFormatId;
			loadMediaContentFileByMediaContentPerFormatIdReq.StudentId = studentId;
			return ClientServiceFactory.GetClientInstance<IMediaContentFile>().LoadMediaContentFileByMediaContentPerFormatId(loadMediaContentFileByMediaContentPerFormatIdReq).MediaContentFileList;
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0001A500 File Offset: 0x00018700
		public async Task<IList<MediaContentFileWithoutDataDTO>> LoadMediaContentFileByMediaContentPerFormatIdAsync(int mediaContentPerFormatId, int studentId = 0)
		{
			LoadMediaContentFileByMediaContentPerFormatIdReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadMediaContentFileByMediaContentPerFormatIdReq>();
			request.MediaContentPerFormatId = mediaContentPerFormatId;
			request.StudentId = studentId;
			LoadMediaContentFileByMediaContentPerFormatIdResp loadMediaContentFileByMediaContentPerFormatIdResp = await ClientServiceFactory.GetClientInstance<IMediaContentFile>().LoadMediaContentFileByMediaContentPerFormatIdAsync(request).ConfigureAwait(false);
			LoadMediaContentFileByMediaContentPerFormatIdResp resp = loadMediaContentFileByMediaContentPerFormatIdResp;
			loadMediaContentFileByMediaContentPerFormatIdResp = null;
			return resp.MediaContentFileList;
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0001A554 File Offset: 0x00018754
		public IList<MediaContentFileWithoutDataDTO> LoadMediaContentFileByMediaContentPerFormatId(Guid mediaContentId, MediaContentFormat mediaContentFormat, int studentId = 0)
		{
			LoadMediaContentFileByMediaContentAndFormatReq loadMediaContentFileByMediaContentAndFormatReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadMediaContentFileByMediaContentAndFormatReq>();
			loadMediaContentFileByMediaContentAndFormatReq.MediaContentId = mediaContentId;
			loadMediaContentFileByMediaContentAndFormatReq.MediaContentFormat = mediaContentFormat;
			loadMediaContentFileByMediaContentAndFormatReq.StudentId = studentId;
			return ClientServiceFactory.GetClientInstance<IMediaContentFile>().LoadMediaContentFileByMediaContentAndFormat(loadMediaContentFileByMediaContentAndFormatReq).MediaContentFileList;
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0001A59C File Offset: 0x0001879C
		public async Task<IList<StudentMediaContentFileWithProofOfPurchaseInfoDTO>> LoadAvailableMediaContentFileByStudentIdAsync(int studentId, DateTime startDate, DateTime endDate)
		{
			LoadAvailableMediaContentFileByStudentIdReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadAvailableMediaContentFileByStudentIdReq>();
			request.StudentId = studentId;
			request.StartDate = startDate;
			request.EndDate = endDate;
			LoadAvailableMediaContentFileByStudentIdResp loadAvailableMediaContentFileByStudentIdResp = await ClientServiceFactory.GetClientInstance<IMediaContentFile>().LoadAvailableMediaContentFileByStudentIdAsync(request).ConfigureAwait(false);
			LoadAvailableMediaContentFileByStudentIdResp resp = loadAvailableMediaContentFileByStudentIdResp;
			loadAvailableMediaContentFileByStudentIdResp = null;
			return resp.MediaContentFiles;
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0001A5F8 File Offset: 0x000187F8
		public async Task<IList<StudentMediaContentFileWithProofOfPurchaseInfoDTO>> LoadAvailableMediaContentFileByStudentAndMediaContentAsync(int studentId, Guid mediaContentId, DateTime startDate, DateTime endDate)
		{
			LoadAvailableMediaContentFileByStudentAndMediaContentReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadAvailableMediaContentFileByStudentAndMediaContentReq>();
			request.StudentId = studentId;
			request.MediaContentId = mediaContentId;
			request.StartDate = startDate;
			request.EndDate = endDate;
			LoadAvailableMediaContentFileByStudentAndMediaContentResp loadAvailableMediaContentFileByStudentAndMediaContentResp = await ClientServiceFactory.GetClientInstance<IMediaContentFile>().LoadAvailableMediaContentFileByStudentAndMediaContentAsync(request).ConfigureAwait(false);
			LoadAvailableMediaContentFileByStudentAndMediaContentResp resp = loadAvailableMediaContentFileByStudentAndMediaContentResp;
			loadAvailableMediaContentFileByStudentAndMediaContentResp = null;
			return resp.MediaContentFilesResult;
		}
	}
}
