using System;
using System.Threading.Tasks;
using TechnoPro.Common.DAO.Impl.FileStorages;
using TechnoPro.Common.ICore.FileStorages;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.FileStorage;

namespace TechnoPro.Common.Core.FileStorages
{
	// Token: 0x020000F1 RID: 241
	public class DbFilesStorageManager : IFilesStorageManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000952 RID: 2386 RVA: 0x0000672B File Offset: 0x0000492B
		public DbFilesStorageManager()
		{
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0003BAE4 File Offset: 0x00039CE4
		public DbFilesStorageManager(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x0003BAF8 File Offset: 0x00039CF8
		public StreamingFile DownloadLargeFile(FileIdentifier fileId)
		{
			return new DbFilesStorageDAO(this.OpContext).DownloadLargeFile(fileId);
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0003BB1C File Offset: 0x00039D1C
		public async Task<StreamingFile> DownloadLargeFileAsync(FileIdentifier fileId)
		{
			return await new DbFilesStorageDAO(this.OpContext).DownloadLargeFileAsync(fileId);
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x0003BB68 File Offset: 0x00039D68
		public BasicFileInfo UploadLargeFile(StreamingFile file)
		{
			return new DbFilesStorageDAO(this.OpContext).UploadLargeFile(file);
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x0003BB8C File Offset: 0x00039D8C
		public async Task<BasicFileInfo> UploadLargeFileAsync(StreamingFile file)
		{
			return await new DbFilesStorageDAO(this.OpContext).UploadLargeFileAsync(file);
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x0003BBD8 File Offset: 0x00039DD8
		public StreamingFile DownloadLargeTempFile(FileIdentifier fileId)
		{
			return new DbFilesStorageDAO(this.OpContext).DownloadLargeTempFile(fileId);
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x0003BBFC File Offset: 0x00039DFC
		public async Task<StreamingFile> DownloadLargeTempFileAsync(FileIdentifier fileId)
		{
			return await new DbFilesStorageDAO(this.OpContext).DownloadLargeTempFileAsync(fileId);
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x0003BC48 File Offset: 0x00039E48
		public BasicFileInfo UploadLargeTempFile(StreamingFile file)
		{
			return new DbFilesStorageDAO(this.OpContext).UploadLargeTempFile(file);
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0003BC6C File Offset: 0x00039E6C
		public async Task<BasicFileInfo> UploadLargeTempFileAsync(StreamingFile file)
		{
			return await new DbFilesStorageDAO(this.OpContext).UploadLargeTempFileAsync(file);
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x0003BCB8 File Offset: 0x00039EB8
		public InMemoryFile DownloadFile(FileIdentifier fileId)
		{
			return new DbFilesStorageDAO(this.OpContext).DownloadFile(fileId);
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x0003BCDC File Offset: 0x00039EDC
		public async Task<InMemoryFile> DownloadFileAsync(FileIdentifier fileId)
		{
			return await new DbFilesStorageDAO(this.OpContext).DownloadFileAsync(fileId);
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x0003BD28 File Offset: 0x00039F28
		public BasicFileInfo UploadFile(InMemoryFile file)
		{
			return new DbFilesStorageDAO(this.OpContext).UploadFile(file);
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x0003BD4C File Offset: 0x00039F4C
		public async Task<BasicFileInfo> UploadFileAsync(InMemoryFile file)
		{
			return await new DbFilesStorageDAO(this.OpContext).UploadFileAsync(file);
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x0003BD98 File Offset: 0x00039F98
		public InMemoryFile DownloadTempFile(FileIdentifier fileId)
		{
			return new DbFilesStorageDAO(this.OpContext).DownloadTempFile(fileId);
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x0003BDBC File Offset: 0x00039FBC
		public async Task<InMemoryFile> DownloadTempFileAsync(FileIdentifier fileId)
		{
			return await new DbFilesStorageDAO(this.OpContext).DownloadTempFileAsync(fileId);
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x0003BE08 File Offset: 0x0003A008
		public BasicFileInfo UploadTempFile(InMemoryFile file)
		{
			return new DbFilesStorageDAO(this.OpContext).UploadTempFile(file);
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x0003BE2C File Offset: 0x0003A02C
		public async Task<BasicFileInfo> UploadTempFileAsync(InMemoryFile file)
		{
			return await new DbFilesStorageDAO(this.OpContext).UploadTempFileAsync(file);
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0003BE77 File Offset: 0x0003A077
		public void DeleteFile(FileIdentifier fileId)
		{
			new DbFilesStorageDAO(this.OpContext).DeleteFile(fileId);
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0003BE8C File Offset: 0x0003A08C
		public async Task DeleteFileAsync(FileIdentifier fileId)
		{
			await new DbFilesStorageDAO(this.OpContext).DeleteFileAsync(fileId);
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0003BED7 File Offset: 0x0003A0D7
		public void DeleteTempFile(FileIdentifier fileId)
		{
			new DbFilesStorageDAO(this.OpContext).DeleteTempFile(fileId);
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x0003BEEC File Offset: 0x0003A0EC
		public async Task DeleteTempFileAsync(FileIdentifier fileId)
		{
			await new DbFilesStorageDAO(this.OpContext).DeleteTempFileAsync(fileId);
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0003BF37 File Offset: 0x0003A137
		public void DeleteTempFilesOlderThan(DateTimeOffset date)
		{
			new DbFilesStorageDAO(this.OpContext).DeleteTempFilesOlderThan(date);
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x0003BF4C File Offset: 0x0003A14C
		public async Task DeleteTempFilesOlderThanAsync(DateTimeOffset date)
		{
			await new DbFilesStorageDAO(this.OpContext).DeleteTempFilesOlderThanAsync(date);
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0003BF97 File Offset: 0x0003A197
		public void MoveTempFileToPersistentStorage(FileIdentifier fileId)
		{
			new DbFilesStorageDAO(this.OpContext).MoveTempFileToPersistentStorage(fileId);
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x0003BFAC File Offset: 0x0003A1AC
		public async Task MoveTempFileToPersistentStorageAsync(FileIdentifier fileId)
		{
			await new DbFilesStorageDAO(this.OpContext).MoveTempFileToPersistentStorageAsync(fileId);
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600096C RID: 2412 RVA: 0x0003BFF7 File Offset: 0x0003A1F7
		// (set) Token: 0x0600096D RID: 2413 RVA: 0x0003BFFF File Offset: 0x0003A1FF
		public OperationContext OpContext { get; set; }
	}
}
