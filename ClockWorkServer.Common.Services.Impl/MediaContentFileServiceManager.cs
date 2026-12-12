using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Common.Services.Impl.Adapters;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.AlternativeFormat;
using TechnoPro.Common.Core.AlternativeFormat;
using TechnoPro.Common.Core.Mappers.AlternativeFormat;
using TechnoPro.Common.Core.Mappers.Files;
using TechnoPro.Common.ICore.AlternativeFormat;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.AlternativeFormat;

namespace TechnoPro.ClockWorkServer.Common.Services.Impl
{
	// Token: 0x02000004 RID: 4
	public class MediaContentFileServiceManager : IMediaContentFile, IService
	{
		// Token: 0x0600000B RID: 11 RVA: 0x00002280 File Offset: 0x00000480
		public int CheckConnectivity()
		{
			return 1;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002294 File Offset: 0x00000494
		public CreateMediaContentFileInfoResp CreateMediaContentFileInfo(CreateMediaContentFileInfoReq request)
		{
			IMediaContentFileManager mediaContentFileManager = new MediaContentFileManager(request.GetOperationContext());
			return new CreateMediaContentFileInfoResp
			{
				MediaContentFile = mediaContentFileManager.CreateMediaContentFileInfo(request.MediaContentFile.ToDomainObject()).ToDTO()
			};
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000022D4 File Offset: 0x000004D4
		public async Task<CreateMediaContentFileInfoResp> CreateMediaContentFileInfoAsync(CreateMediaContentFileInfoReq request)
		{
			IMediaContentFileManager mediaContentFileManager = new MediaContentFileManager(request.GetOperationContext());
			CreateMediaContentFileInfoResp createMediaContentFileInfoResp = new CreateMediaContentFileInfoResp();
			CreateMediaContentFileInfoResp createMediaContentFileInfoResp2 = createMediaContentFileInfoResp;
			MediaContentFileWithoutData mediaContentFileWithoutData = await mediaContentFileManager.CreateMediaContentFileInfoAsync(request.MediaContentFile.ToDomainObject());
			createMediaContentFileInfoResp2.MediaContentFile = mediaContentFileWithoutData.ToDTO();
			return createMediaContentFileInfoResp;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002320 File Offset: 0x00000520
		public LoadMediaContentFileByContentResp LoadMediaContentFileByContent(LoadMediaContentFileByContentReq request)
		{
			IMediaContentFileManager mediaContentFileManager = new MediaContentFileManager(request.GetOperationContext());
			return new LoadMediaContentFileByContentResp
			{
				MediaContentFiles = mediaContentFileManager.LoadMediaContentFileByContent(request.MediaContentID, request.StudentId).ToDTO()
			};
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002364 File Offset: 0x00000564
		public async Task<LoadAvailableMediaContentFileByStudentIdResp> LoadAvailableMediaContentFileByStudentIdAsync(LoadAvailableMediaContentFileByStudentIdReq request)
		{
			IMediaContentFileManager mediaContentFileManager = new MediaContentFileManager(request.GetOperationContext());
			LoadAvailableMediaContentFileByStudentIdResp loadAvailableMediaContentFileByStudentIdResp = new LoadAvailableMediaContentFileByStudentIdResp();
			LoadAvailableMediaContentFileByStudentIdResp loadAvailableMediaContentFileByStudentIdResp2 = loadAvailableMediaContentFileByStudentIdResp;
			IList<StudentMediaContentFileWithProofOfPurchaseInfo> list = await mediaContentFileManager.LoadAvailableMediaContentFileByStudentIdAsync(request.StudentId, request.StartDate, request.EndDate);
			loadAvailableMediaContentFileByStudentIdResp2.MediaContentFiles = list.ToDTO();
			return loadAvailableMediaContentFileByStudentIdResp;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000023B0 File Offset: 0x000005B0
		public UpdateMediaContentFileWithoutDataResp UpdateMediaContentFileWithoutData(UpdateMediaContentFileWithoutDataReq request)
		{
			IMediaContentFileManager mediaContentFileManager = new MediaContentFileManager(request.GetOperationContext());
			mediaContentFileManager.UpdateMediaContentFileWithoutData(request.MediaContentFile.ToDomainObject());
			return new UpdateMediaContentFileWithoutDataResp();
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000023E8 File Offset: 0x000005E8
		public LoadMediaContentFileByStudentIdResp LoadMediaContentFileByStudentId(LoadMediaContentFileByStudentIdReq request)
		{
			IMediaContentFileManager mediaContentFileManager = new MediaContentFileManager(request.GetOperationContext());
			return new LoadMediaContentFileByStudentIdResp
			{
				MediaContentFiles = mediaContentFileManager.LoadMediaContentFileByStudentId(request.StudentId).ToDTO()
			};
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002424 File Offset: 0x00000624
		public async Task<DeleteMediaContentFileResp> DeleteMediaContentFileAsync(DeleteMediaContentFileReq request)
		{
			IMediaContentFileManager mediaContentFileManager = new MediaContentFileManager(request.GetOperationContext());
			await mediaContentFileManager.DeleteMediaContentFileAsync(request.FileId.ToDomaintObject());
			return new DeleteMediaContentFileResp();
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002470 File Offset: 0x00000670
		public GetMediaContentFileMatchingResp GetMediaContentFileMatching(GetMediaContentFileMatchingReq request)
		{
			IMediaContentFileManager mediaContentFileManager = new MediaContentFileManager(request.GetOperationContext());
			return new GetMediaContentFileMatchingResp
			{
				MediaContentFileList = mediaContentFileManager.GetMediaContentFileMatching(request.SearchText, request.LuCourseid).ToDTO()
			};
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000024B4 File Offset: 0x000006B4
		public LoadMediaContentFileByMediaContentPerFormatIdResp LoadMediaContentFileByMediaContentPerFormatId(LoadMediaContentFileByMediaContentPerFormatIdReq request)
		{
			IMediaContentFileManager mediaContentFileManager = new MediaContentFileManager(request.GetOperationContext());
			return new LoadMediaContentFileByMediaContentPerFormatIdResp
			{
				MediaContentFileList = mediaContentFileManager.LoadMediaContentFileByMediaContentPerFormatId(request.MediaContentPerFormatId, request.StudentId).ToDTO()
			};
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000024F8 File Offset: 0x000006F8
		public async Task<LoadMediaContentFileByMediaContentPerFormatIdResp> LoadMediaContentFileByMediaContentPerFormatIdAsync(LoadMediaContentFileByMediaContentPerFormatIdReq request)
		{
			IMediaContentFileManager mediaContentFileManager = new MediaContentFileManager(request.GetOperationContext());
			LoadMediaContentFileByMediaContentPerFormatIdResp loadMediaContentFileByMediaContentPerFormatIdResp = new LoadMediaContentFileByMediaContentPerFormatIdResp();
			LoadMediaContentFileByMediaContentPerFormatIdResp loadMediaContentFileByMediaContentPerFormatIdResp2 = loadMediaContentFileByMediaContentPerFormatIdResp;
			IList<MediaContentFileWithoutData> list = await mediaContentFileManager.LoadMediaContentFileByMediaContentPerFormatIdAsync(request.MediaContentPerFormatId, request.StudentId);
			loadMediaContentFileByMediaContentPerFormatIdResp2.MediaContentFileList = list.ToDTO();
			return loadMediaContentFileByMediaContentPerFormatIdResp;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002544 File Offset: 0x00000744
		public LoadMediaContentFileByMediaContentAndFormatResp LoadMediaContentFileByMediaContentAndFormat(LoadMediaContentFileByMediaContentAndFormatReq request)
		{
			IMediaContentFileManager mediaContentFileManager = new MediaContentFileManager(request.GetOperationContext());
			return new LoadMediaContentFileByMediaContentAndFormatResp
			{
				MediaContentFileList = mediaContentFileManager.LoadMediaContentFileByMediaContentPerFormatId(request.MediaContentId, request.MediaContentFormat, request.StudentId).ToDTO()
			};
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000258C File Offset: 0x0000078C
		public async Task<LoadAvailableMediaContentFileByStudentAndMediaContentResp> LoadAvailableMediaContentFileByStudentAndMediaContentAsync(LoadAvailableMediaContentFileByStudentAndMediaContentReq request)
		{
			IMediaContentFileManager mediaContentFileManager = new MediaContentFileManager(request.GetOperationContext());
			LoadAvailableMediaContentFileByStudentAndMediaContentResp loadAvailableMediaContentFileByStudentAndMediaContentResp = new LoadAvailableMediaContentFileByStudentAndMediaContentResp();
			LoadAvailableMediaContentFileByStudentAndMediaContentResp loadAvailableMediaContentFileByStudentAndMediaContentResp2 = loadAvailableMediaContentFileByStudentAndMediaContentResp;
			IList<StudentMediaContentFileWithProofOfPurchaseInfo> list = await mediaContentFileManager.LoadAvailableMediaContentFileByStudentAndMediaContentAsync(request.StudentId, request.MediaContentId, request.StartDate, request.EndDate);
			loadAvailableMediaContentFileByStudentAndMediaContentResp2.MediaContentFilesResult = list.ToDTO();
			return loadAvailableMediaContentFileByStudentAndMediaContentResp;
		}
	}
}
