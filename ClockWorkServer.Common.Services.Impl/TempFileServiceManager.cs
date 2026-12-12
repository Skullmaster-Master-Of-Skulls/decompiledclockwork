using System;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.TempFiles;
using TechnoPro.Common.Core.Mappers.Files;
using TechnoPro.Common.Core.Mappers.Files.FileUpload;
using TechnoPro.Common.Core.TempFiles;
using TechnoPro.Common.ICore.TempFiles;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Files;

namespace TechnoPro.ClockWorkServer.Common.Services.Impl
{
	// Token: 0x02000095 RID: 149
	public class TempFileServiceManager : ITempFile, IService
	{
		// Token: 0x0600054F RID: 1359 RVA: 0x00018B5C File Offset: 0x00016D5C
		public void DeleteOldTempFiles(DeleteOldTempFilesReq Request)
		{
			ITempFileManager tempFileManager = new TempFileManager(new OperationContext
			{
				WhoAmI = Request.WhoAmI
			});
			tempFileManager.DeleteOldTempFiles();
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00018B8C File Offset: 0x00016D8C
		public AddNewTempFileResp AddNewTempFile(AddNewTempFileReq Request)
		{
			ITempFileManager tempFileManager = new TempFileManager(new OperationContext
			{
				WhoAmI = Request.WhoAmI
			});
			int num = tempFileManager.AddNewTempFile(Request.Context.ToDomainObject(), Request.FileToUpload.ToDomainObject());
			return new AddNewTempFileResp
			{
				NewTempFileId = num
			};
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00018BE0 File Offset: 0x00016DE0
		public async Task<AddNewTempFileResp> AddNewTempFileAsync(AddNewTempFileReq Request)
		{
			ITempFileManager tm = new TempFileManager(new OperationContext
			{
				WhoAmI = Request.WhoAmI
			});
			int num = await tm.AddNewTempFileAsync(Request.Context.ToDomainObject(), Request.FileToUpload.ToDomainObject());
			int tempFileId = num;
			return new AddNewTempFileResp
			{
				NewTempFileId = tempFileId
			};
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00018C2C File Offset: 0x00016E2C
		public DownloadTempFileResp DownloadTempFile(DownloadTempFileReq Request)
		{
			ITempFileManager tempFileManager = new TempFileManager(new OperationContext
			{
				WhoAmI = Request.WhoAmI
			});
			BinaryFile binaryFile = tempFileManager.DownloadTempFile(Request.Context.ToDomainObject(), Request.TempFileId);
			return new DownloadTempFileResp
			{
				TempFile = ((binaryFile == null) ? null : binaryFile.ToDTO())
			};
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00018C88 File Offset: 0x00016E88
		public async Task<DownloadTempFileResp> DownloadTempFileAsync(DownloadTempFileReq Request)
		{
			ITempFileManager tm = new TempFileManager(new OperationContext
			{
				WhoAmI = Request.WhoAmI
			});
			BinaryFile binaryFile = await tm.DownloadTempFileAsync(Request.Context.ToDomainObject(), Request.TempFileId);
			BinaryFile resp = binaryFile;
			binaryFile = null;
			return new DownloadTempFileResp
			{
				TempFile = ((resp == null) ? null : resp.ToDTO())
			};
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00018CD4 File Offset: 0x00016ED4
		public void DeleteTempFiles(DeleteTempFilesReq Request)
		{
			ITempFileManager tempFileManager = new TempFileManager(new OperationContext
			{
				WhoAmI = Request.WhoAmI
			});
			tempFileManager.DeleteTempFiles(Request.Context.ToDomainObject());
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00018D0C File Offset: 0x00016F0C
		public void DeleteTempFile(DeleteTempFileReq Request)
		{
			ITempFileManager tempFileManager = new TempFileManager(new OperationContext
			{
				WhoAmI = Request.WhoAmI
			});
			tempFileManager.DeleteTempFile(Request.Context.ToDomainObject(), Request.TempFileId);
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x00018D4C File Offset: 0x00016F4C
		public async Task DeleteTempFileAsync(DeleteTempFileReq Request)
		{
			ITempFileManager tm = new TempFileManager(new OperationContext
			{
				WhoAmI = Request.WhoAmI
			});
			await tm.DeleteTempFileAsync(Request.Context.ToDomainObject(), Request.TempFileId);
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00018D98 File Offset: 0x00016F98
		public CopyTempFilesToInstructorExamUploadAndDeleteTempFileResp CopyTempFilesToInstructorExamUploadAndDeleteTempFile(CopyTempFilesToInstructorExamUploadAndDeleteTempFileReq Request)
		{
			ITempFileManager tempFileManager = new TempFileManager(new OperationContext
			{
				WhoAmI = Request.WhoAmI
			});
			int[] array = tempFileManager.CopyTempFilesToInstructorExamUploadAndDeleteTempFile(Request.Context.ToDomainObject(), Request.ExamId, (Request.WhoEnteredPersonId < 1) ? Request.WhoAmI : Request.WhoEnteredPersonId, Request.Description);
			return new CopyTempFilesToInstructorExamUploadAndDeleteTempFileResp
			{
				NewExamFileIds = array
			};
		}
	}
}
