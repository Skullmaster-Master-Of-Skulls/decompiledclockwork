using System;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Common.Services.Impl.Adapters;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.FileStorage;
using TechnoPro.Common.Core.FileStorages;
using TechnoPro.Common.Core.Mappers.Files;
using TechnoPro.Common.ICore.FileStorages;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.FileStorage;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.ClockWorkServer.Common.Services.Impl
{
	// Token: 0x02000049 RID: 73
	public class InMemoryFilesStorageServiceManager : IInMemoryFilesStorage, IService
	{
		// Token: 0x060002BB RID: 699 RVA: 0x0000DA04 File Offset: 0x0000BC04
		public DownloadFileResp DownloadFile(DownloadFileReq request)
		{
			IFilesStorageManager filesStorageManager = ObjectFactory.Resolve<IFilesStorageManager>();
			filesStorageManager.OpContext = request.GetOperationContext();
			return new DownloadFileResp
			{
				File = filesStorageManager.DownloadFile(request.FileIdentifier.ToDomaintObject()).ToDTO()
			};
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000DA4C File Offset: 0x0000BC4C
		public async Task<DownloadFileResp> DownloadFileAsync(DownloadFileReq request)
		{
			IFilesStorageManager filesStorageManager = new DbFilesStorageManager(request.GetOperationContext());
			DownloadFileResp downloadFileResp = new DownloadFileResp();
			DownloadFileResp downloadFileResp2 = downloadFileResp;
			InMemoryFile inMemoryFile = await filesStorageManager.DownloadFileAsync(request.FileIdentifier.ToDomaintObject());
			downloadFileResp2.File = inMemoryFile.ToDTO();
			return downloadFileResp;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000DA98 File Offset: 0x0000BC98
		public UploadFileResp UploadFile(UploadFileReq request)
		{
			IFilesStorageManager filesStorageManager = ObjectFactory.Resolve<IFilesStorageManager>();
			filesStorageManager.OpContext = request.GetOperationContext();
			return new UploadFileResp
			{
				FileInfo = filesStorageManager.UploadFile(request.File.ToDomainObject()).ToDTO()
			};
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000DAE0 File Offset: 0x0000BCE0
		public async Task<UploadFileResp> UploadFileAsync(UploadFileReq request)
		{
			IFilesStorageManager filesStorageManager = ObjectFactory.Resolve<IFilesStorageManager>();
			filesStorageManager.OpContext = request.GetOperationContext();
			UploadFileResp uploadFileResp = new UploadFileResp();
			UploadFileResp uploadFileResp2 = uploadFileResp;
			BasicFileInfo basicFileInfo = await filesStorageManager.UploadFileAsync(request.File.ToDomainObject());
			uploadFileResp2.FileInfo = basicFileInfo.ToDTO();
			return uploadFileResp;
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000DB2C File Offset: 0x0000BD2C
		public DownloadFileResp DownloadTempFile(DownloadFileReq request)
		{
			IFilesStorageManager filesStorageManager = ObjectFactory.Resolve<IFilesStorageManager>();
			filesStorageManager.OpContext = request.GetOperationContext();
			return new DownloadFileResp
			{
				File = filesStorageManager.DownloadTempFile(request.FileIdentifier.ToDomaintObject()).ToDTO()
			};
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000DB74 File Offset: 0x0000BD74
		public async Task<DownloadFileResp> DownloadTempFileAsync(DownloadFileReq request)
		{
			IFilesStorageManager filesStorageManager = new DbFilesStorageManager(request.GetOperationContext());
			DownloadFileResp downloadFileResp = new DownloadFileResp();
			DownloadFileResp downloadFileResp2 = downloadFileResp;
			InMemoryFile inMemoryFile = await filesStorageManager.DownloadTempFileAsync(request.FileIdentifier.ToDomaintObject());
			downloadFileResp2.File = inMemoryFile.ToDTO();
			return downloadFileResp;
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000DBC0 File Offset: 0x0000BDC0
		public UploadFileResp UploadTempFile(UploadFileReq request)
		{
			IFilesStorageManager filesStorageManager = ObjectFactory.Resolve<IFilesStorageManager>();
			filesStorageManager.OpContext = request.GetOperationContext();
			return new UploadFileResp
			{
				FileInfo = filesStorageManager.UploadTempFile(request.File.ToDomainObject()).ToDTO()
			};
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000DC08 File Offset: 0x0000BE08
		public async Task<UploadFileResp> UploadTempFileAsync(UploadFileReq request)
		{
			IFilesStorageManager filesStorageManager = ObjectFactory.Resolve<IFilesStorageManager>();
			filesStorageManager.OpContext = request.GetOperationContext();
			UploadFileResp uploadFileResp = new UploadFileResp();
			UploadFileResp uploadFileResp2 = uploadFileResp;
			BasicFileInfo basicFileInfo = await filesStorageManager.UploadTempFileAsync(request.File.ToDomainObject());
			uploadFileResp2.FileInfo = basicFileInfo.ToDTO();
			return uploadFileResp;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000DC54 File Offset: 0x0000BE54
		public DeleteFileResp DeleteFile(DeleteFileReq request)
		{
			IFilesStorageManager filesStorageManager = ObjectFactory.Resolve<IFilesStorageManager>();
			filesStorageManager.OpContext = request.GetOperationContext();
			filesStorageManager.DeleteFile(request.FileIdentifier.ToDomaintObject());
			return new DeleteFileResp();
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000DC90 File Offset: 0x0000BE90
		public async Task<DeleteFileResp> DeleteFileAsync(DeleteFileReq request)
		{
			IFilesStorageManager filesStorageManager = ObjectFactory.Resolve<IFilesStorageManager>();
			filesStorageManager.OpContext = request.GetOperationContext();
			await filesStorageManager.DeleteFileAsync(request.FileIdentifier.ToDomaintObject());
			return new DeleteFileResp();
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000DCDC File Offset: 0x0000BEDC
		public DeleteFileResp DeleteTempFile(DeleteFileReq request)
		{
			IFilesStorageManager filesStorageManager = ObjectFactory.Resolve<IFilesStorageManager>();
			filesStorageManager.OpContext = request.GetOperationContext();
			filesStorageManager.DeleteTempFile(request.FileIdentifier.ToDomaintObject());
			return new DeleteFileResp();
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000DD18 File Offset: 0x0000BF18
		public async Task<DeleteFileResp> DeleteTempFileAsync(DeleteFileReq request)
		{
			IFilesStorageManager filesStorageManager = ObjectFactory.Resolve<IFilesStorageManager>();
			filesStorageManager.OpContext = request.GetOperationContext();
			await filesStorageManager.DeleteTempFileAsync(request.FileIdentifier.ToDomaintObject());
			return new DeleteFileResp();
		}
	}
}
