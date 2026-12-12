using System;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Common.Services.Impl.Adapters;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.FileStorage;
using TechnoPro.Common.Core.Mappers.Files;
using TechnoPro.Common.ICore.FileStorages;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.FileStorage;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.ClockWorkServer.Common.Services.Impl
{
	// Token: 0x02000048 RID: 72
	public class LargeFileStreamingServiceManager : ILargeFileStreaming, IService
	{
		// Token: 0x060002B2 RID: 690 RVA: 0x0000D7D4 File Offset: 0x0000B9D4
		public StreamingFileDTO DownloadLargeFile(DownloadLargeFileMessageReq request)
		{
			IFilesStorageManager filesStorageManager = ObjectFactory.Resolve<IFilesStorageManager>();
			filesStorageManager.OpContext = request.GetOperationContext();
			return filesStorageManager.DownloadLargeFile(request.FileIdentifier.ToDomaintObject()).ToDTO();
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000D810 File Offset: 0x0000BA10
		public async Task<StreamingFileDTO> DownloadLargeFileAsync(DownloadLargeFileMessageReq request)
		{
			IFilesStorageManager filesStorageManager = ObjectFactory.Resolve<IFilesStorageManager>();
			filesStorageManager.OpContext = request.GetOperationContext();
			StreamingFile streamingFile = await filesStorageManager.DownloadLargeFileAsync(request.FileIdentifier.ToDomaintObject());
			return streamingFile.ToDTO();
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000D85C File Offset: 0x0000BA5C
		public UploadLargeFileResp UploadLargeFile(StreamingFileDTO request)
		{
			IFilesStorageManager filesStorageManager = ObjectFactory.Resolve<IFilesStorageManager>();
			filesStorageManager.OpContext = request.GetOperationContext();
			return new UploadLargeFileResp
			{
				FileInfo = filesStorageManager.UploadLargeFile(request.ToDomainObject()).ToDTO()
			};
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000D8A0 File Offset: 0x0000BAA0
		public async Task<UploadLargeFileResp> UploadLargeFileAsync(StreamingFileDTO request)
		{
			IFilesStorageManager filesStorageManager = ObjectFactory.Resolve<IFilesStorageManager>();
			filesStorageManager.OpContext = request.GetOperationContext();
			UploadLargeFileResp uploadLargeFileResp = new UploadLargeFileResp();
			UploadLargeFileResp uploadLargeFileResp2 = uploadLargeFileResp;
			BasicFileInfo basicFileInfo = await filesStorageManager.UploadLargeFileAsync(request.ToDomainObject());
			uploadLargeFileResp2.FileInfo = basicFileInfo.ToDTO();
			return uploadLargeFileResp;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000D8EC File Offset: 0x0000BAEC
		public StreamingFileDTO DownloadLargeTempFile(DownloadLargeFileMessageReq request)
		{
			IFilesStorageManager filesStorageManager = ObjectFactory.Resolve<IFilesStorageManager>();
			filesStorageManager.OpContext = request.GetOperationContext();
			return filesStorageManager.DownloadLargeTempFile(request.FileIdentifier.ToDomaintObject()).ToDTO();
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000D928 File Offset: 0x0000BB28
		public async Task<StreamingFileDTO> DownloadLargeTempFileAsync(DownloadLargeFileMessageReq request)
		{
			IFilesStorageManager filesStorageManager = ObjectFactory.Resolve<IFilesStorageManager>();
			filesStorageManager.OpContext = request.GetOperationContext();
			StreamingFile streamingFile = await filesStorageManager.DownloadLargeTempFileAsync(request.FileIdentifier.ToDomaintObject());
			return streamingFile.ToDTO();
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000D974 File Offset: 0x0000BB74
		public UploadLargeFileResp UploadLargeTempFile(StreamingFileDTO request)
		{
			IFilesStorageManager filesStorageManager = ObjectFactory.Resolve<IFilesStorageManager>();
			filesStorageManager.OpContext = request.GetOperationContext();
			return new UploadLargeFileResp
			{
				FileInfo = filesStorageManager.UploadLargeTempFile(request.ToDomainObject()).ToDTO()
			};
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000D9B8 File Offset: 0x0000BBB8
		public async Task<UploadLargeFileResp> UploadLargeTempFileAsync(StreamingFileDTO request)
		{
			IFilesStorageManager filesStorageManager = ObjectFactory.Resolve<IFilesStorageManager>();
			filesStorageManager.OpContext = request.GetOperationContext();
			UploadLargeFileResp uploadLargeFileResp = new UploadLargeFileResp();
			UploadLargeFileResp uploadLargeFileResp2 = uploadLargeFileResp;
			BasicFileInfo basicFileInfo = await filesStorageManager.UploadLargeTempFileAsync(request.ToDomainObject());
			uploadLargeFileResp2.FileInfo = basicFileInfo.ToDTO();
			return uploadLargeFileResp;
		}
	}
}
