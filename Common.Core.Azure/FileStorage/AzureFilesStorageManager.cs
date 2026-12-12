using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.WindowsAzure.Storage.Blob;
using TechnoPro.Common.ClientManager.ICore.Azure.Storage;
using TechnoPro.Common.Core.Azure.Adapters;
using TechnoPro.Common.Core.Azure.Storage;
using TechnoPro.Common.ICore.Azure.Storage;
using TechnoPro.Common.ICore.FileStorages;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Azure.Storage;
using TechnoPro.Common.Public.Entities.FileStorage;
using TechnoPro.Common.Public.Entities.OperationContexts;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.Core.Azure.FileStorage
{
	// Token: 0x02000004 RID: 4
	public class AzureFilesStorageManager : IFilesStorageManager, IOperationContext, IBaseOperationContext<OperationContext>, IBaseOperationContext<AzureStorageOperationContext>
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002C80 File Offset: 0x00000E80
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002C88 File Offset: 0x00000E88
		public AzureStorageOperationContext OpContext { get; set; }

		// Token: 0x0600002E RID: 46 RVA: 0x00002C91 File Offset: 0x00000E91
		public AzureFilesStorageManager()
		{
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002CA1 File Offset: 0x00000EA1
		public AzureFilesStorageManager(AzureStorageOperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002CB8 File Offset: 0x00000EB8
		public StreamingFile DownloadLargeFile(FileIdentifier fileId)
		{
			IAzureStorageManager azureStorageManager = new AzureStorageManager(this.OpContext);
			Uri filesContainerUri = this.GetFilesContainerUri(AzureSharedAccessBlobPermissions.Read | AzureSharedAccessBlobPermissions.List);
			StreamingCloudBlob streamingCloudBlob = azureStorageManager.DownloadLargeBlob(filesContainerUri, fileId.GetBlobName());
			return new StreamingFile
			{
				FileIdentifier = fileId,
				FileUri = streamingCloudBlob.BlobUri,
				Length = streamingCloudBlob.SizeinBytes,
				FileName = streamingCloudBlob.BlobName,
				FileByteStream = streamingCloudBlob.FileByteStream
			};
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002D24 File Offset: 0x00000F24
		public async Task<StreamingFile> DownloadLargeFileAsync(FileIdentifier fileId)
		{
			IAzureStorageManager azureStorageManager = new AzureStorageManager(this.OpContext);
			Uri filesContainerUri = this.GetFilesContainerUri(AzureSharedAccessBlobPermissions.Read | AzureSharedAccessBlobPermissions.List);
			StreamingCloudBlob streamingCloudBlob = await azureStorageManager.DownloadLargeBlobAsync(filesContainerUri, fileId.GetBlobName());
			return new StreamingFile
			{
				FileIdentifier = fileId,
				FileUri = streamingCloudBlob.BlobUri,
				Length = streamingCloudBlob.SizeinBytes,
				FileName = streamingCloudBlob.BlobName,
				FileByteStream = streamingCloudBlob.FileByteStream
			};
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002D70 File Offset: 0x00000F70
		public BasicFileInfo UploadLargeFile(StreamingFile file)
		{
			IAzureStorageManager azureStorageManager = new AzureStorageManager(this.OpContext);
			Uri filesContainerUri = this.GetFilesContainerUri(this.WritingPermissions);
			if (file.FileIdentifier == null)
			{
				file.FileIdentifier = new FileIdentifier();
			}
			if (file.FileIdentifier.FileUniqueId == null)
			{
				file.FileIdentifier.FileUniqueId = new Guid?(Guid.NewGuid());
			}
			StreamingCloudBlob streamingCloudBlob = new StreamingCloudBlob
			{
				FileByteStream = file.FileByteStream,
				BlobName = file.FileIdentifier.GetBlobName(),
				SizeinBytes = file.Length,
				ContainerUri = filesContainerUri
			};
			CloudBlobInfo cloudBlobInfo = azureStorageManager.UploadLargeBlob(streamingCloudBlob);
			file.FileUri = cloudBlobInfo.BlobUri;
			return file;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002E1C File Offset: 0x0000101C
		public async Task<BasicFileInfo> UploadLargeFileAsync(StreamingFile file)
		{
			IAzureStorageManager azureStorageManager = new AzureStorageManager(this.OpContext);
			Uri filesContainerUri = this.GetFilesContainerUri(this.WritingPermissions);
			if (file.FileIdentifier == null)
			{
				file.FileIdentifier = new FileIdentifier();
			}
			if (file.FileIdentifier.FileUniqueId == null)
			{
				file.FileIdentifier.FileUniqueId = new Guid?(Guid.NewGuid());
			}
			StreamingCloudBlob streamingCloudBlob = new StreamingCloudBlob
			{
				FileByteStream = file.FileByteStream,
				BlobName = file.FileIdentifier.GetBlobName(),
				SizeinBytes = file.Length,
				ContainerUri = filesContainerUri
			};
			CloudBlobInfo cloudBlobInfo = await azureStorageManager.UploadLargeBlobAsync(streamingCloudBlob);
			file.FileUri = cloudBlobInfo.BlobUri;
			return file;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002E68 File Offset: 0x00001068
		public StreamingFile DownloadLargeTempFile(FileIdentifier fileId)
		{
			IAzureStorageManager azureStorageManager = new AzureStorageManager(this.OpContext);
			Uri tempFilesContainerUri = this.GetTempFilesContainerUri(AzureSharedAccessBlobPermissions.Read | AzureSharedAccessBlobPermissions.List);
			StreamingCloudBlob streamingCloudBlob = azureStorageManager.DownloadLargeBlob(tempFilesContainerUri, fileId.GetBlobName());
			return new StreamingFile
			{
				FileIdentifier = fileId,
				FileUri = streamingCloudBlob.BlobUri,
				Length = streamingCloudBlob.SizeinBytes,
				FileName = streamingCloudBlob.BlobName,
				FileByteStream = streamingCloudBlob.FileByteStream
			};
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002ED4 File Offset: 0x000010D4
		public async Task<StreamingFile> DownloadLargeTempFileAsync(FileIdentifier fileId)
		{
			IAzureStorageManager azureStorageManager = new AzureStorageManager(this.OpContext);
			Uri tempFilesContainerUri = this.GetTempFilesContainerUri(AzureSharedAccessBlobPermissions.Read | AzureSharedAccessBlobPermissions.List);
			StreamingCloudBlob streamingCloudBlob = await azureStorageManager.DownloadLargeBlobAsync(tempFilesContainerUri, fileId.GetBlobName());
			return new StreamingFile
			{
				FileIdentifier = fileId,
				FileUri = streamingCloudBlob.BlobUri,
				Length = streamingCloudBlob.SizeinBytes,
				FileName = streamingCloudBlob.BlobName,
				FileByteStream = streamingCloudBlob.FileByteStream
			};
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002F20 File Offset: 0x00001120
		public BasicFileInfo UploadLargeTempFile(StreamingFile file)
		{
			IAzureStorageManager azureStorageManager = new AzureStorageManager(this.OpContext);
			Uri tempFilesContainerUri = this.GetTempFilesContainerUri(this.WritingPermissions);
			if (file.FileIdentifier == null)
			{
				file.FileIdentifier = new FileIdentifier();
			}
			if (file.FileIdentifier.FileUniqueId == null)
			{
				file.FileIdentifier.FileUniqueId = new Guid?(Guid.NewGuid());
			}
			StreamingCloudBlob streamingCloudBlob = new StreamingCloudBlob
			{
				FileByteStream = file.FileByteStream,
				BlobName = file.FileIdentifier.GetBlobName(),
				SizeinBytes = file.Length,
				ContainerUri = tempFilesContainerUri
			};
			CloudBlobInfo cloudBlobInfo = azureStorageManager.UploadLargeBlob(streamingCloudBlob);
			file.FileUri = cloudBlobInfo.BlobUri;
			return file;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002FCC File Offset: 0x000011CC
		public async Task<BasicFileInfo> UploadLargeTempFileAsync(StreamingFile file)
		{
			IAzureStorageManager azureStorageManager = new AzureStorageManager(this.OpContext);
			Uri tempFilesContainerUri = this.GetTempFilesContainerUri(this.WritingPermissions);
			if (file.FileIdentifier == null)
			{
				file.FileIdentifier = new FileIdentifier();
			}
			if (file.FileIdentifier.FileUniqueId == null)
			{
				file.FileIdentifier.FileUniqueId = new Guid?(Guid.NewGuid());
			}
			StreamingCloudBlob streamingCloudBlob = new StreamingCloudBlob
			{
				FileByteStream = file.FileByteStream,
				BlobName = file.FileIdentifier.GetBlobName(),
				SizeinBytes = file.Length,
				ContainerUri = tempFilesContainerUri
			};
			CloudBlobInfo cloudBlobInfo = await azureStorageManager.UploadLargeBlobAsync(streamingCloudBlob);
			file.FileUri = cloudBlobInfo.BlobUri;
			return file;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00003018 File Offset: 0x00001218
		public InMemoryFile DownloadFile(FileIdentifier fileId)
		{
			IAzureStorageManager azureStorageManager = new AzureStorageManager(this.OpContext);
			Uri filesContainerUri = this.GetFilesContainerUri(AzureSharedAccessBlobPermissions.Read | AzureSharedAccessBlobPermissions.List);
			InMemoryCloudBlob inMemoryCloudBlob = azureStorageManager.DownloadBlob(filesContainerUri, fileId.GetBlobName());
			return new InMemoryFile
			{
				FileIdentifier = fileId,
				FileUri = inMemoryCloudBlob.BlobUri,
				Length = inMemoryCloudBlob.SizeinBytes,
				FileName = inMemoryCloudBlob.BlobName,
				FileData = inMemoryCloudBlob.FileBytes
			};
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003084 File Offset: 0x00001284
		public async Task<InMemoryFile> DownloadFileAsync(FileIdentifier fileId)
		{
			IAzureStorageManager azureStorageManager = new AzureStorageManager(this.OpContext);
			Uri filesContainerUri = this.GetFilesContainerUri(AzureSharedAccessBlobPermissions.Read | AzureSharedAccessBlobPermissions.List);
			InMemoryCloudBlob inMemoryCloudBlob = await azureStorageManager.DownloadBlobAsync(filesContainerUri, fileId.GetBlobName());
			return new InMemoryFile
			{
				FileIdentifier = fileId,
				FileUri = inMemoryCloudBlob.BlobUri,
				Length = inMemoryCloudBlob.SizeinBytes,
				FileName = inMemoryCloudBlob.BlobName,
				FileData = inMemoryCloudBlob.FileBytes
			};
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000030D0 File Offset: 0x000012D0
		public BasicFileInfo UploadFile(InMemoryFile file)
		{
			IAzureStorageManager azureStorageManager = new AzureStorageManager(this.OpContext);
			Uri filesContainerUri = this.GetFilesContainerUri(this.WritingPermissions);
			if (file.FileIdentifier == null)
			{
				file.FileIdentifier = new FileIdentifier();
			}
			if (file.FileIdentifier.FileUniqueId == null)
			{
				file.FileIdentifier.FileUniqueId = new Guid?(Guid.NewGuid());
			}
			InMemoryCloudBlob inMemoryCloudBlob = new InMemoryCloudBlob
			{
				FileBytes = file.FileData,
				BlobName = file.FileIdentifier.GetBlobName(),
				SizeinBytes = file.Length,
				ContainerUri = filesContainerUri
			};
			CloudBlobInfo cloudBlobInfo = azureStorageManager.UploadBlob(inMemoryCloudBlob);
			file.FileUri = cloudBlobInfo.BlobUri;
			return file;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x0000317C File Offset: 0x0000137C
		public async Task<BasicFileInfo> UploadFileAsync(InMemoryFile file)
		{
			IAzureStorageManager azureStorageManager = new AzureStorageManager(this.OpContext);
			Uri filesContainerUri = this.GetFilesContainerUri(this.WritingPermissions);
			if (file.FileIdentifier == null)
			{
				file.FileIdentifier = new FileIdentifier();
			}
			if (file.FileIdentifier.FileUniqueId == null)
			{
				file.FileIdentifier.FileUniqueId = new Guid?(Guid.NewGuid());
			}
			InMemoryCloudBlob inMemoryCloudBlob = new InMemoryCloudBlob
			{
				FileBytes = file.FileData,
				BlobName = file.FileIdentifier.GetBlobName(),
				SizeinBytes = file.Length,
				ContainerUri = filesContainerUri
			};
			CloudBlobInfo cloudBlobInfo = await azureStorageManager.UploadBlobAsync(inMemoryCloudBlob);
			file.FileUri = cloudBlobInfo.BlobUri;
			return file;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000031C8 File Offset: 0x000013C8
		public InMemoryFile DownloadTempFile(FileIdentifier fileId)
		{
			IAzureStorageManager azureStorageManager = new AzureStorageManager(this.OpContext);
			Uri tempFilesContainerUri = this.GetTempFilesContainerUri(AzureSharedAccessBlobPermissions.Read | AzureSharedAccessBlobPermissions.List);
			InMemoryCloudBlob inMemoryCloudBlob = azureStorageManager.DownloadBlob(tempFilesContainerUri, fileId.GetBlobName());
			return new InMemoryFile
			{
				FileIdentifier = fileId,
				FileUri = inMemoryCloudBlob.BlobUri,
				Length = inMemoryCloudBlob.SizeinBytes,
				FileName = inMemoryCloudBlob.BlobName,
				FileData = inMemoryCloudBlob.FileBytes
			};
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003234 File Offset: 0x00001434
		public async Task<InMemoryFile> DownloadTempFileAsync(FileIdentifier fileId)
		{
			IAzureStorageManager azureStorageManager = new AzureStorageManager(this.OpContext);
			Uri tempFilesContainerUri = this.GetTempFilesContainerUri(AzureSharedAccessBlobPermissions.Read | AzureSharedAccessBlobPermissions.List);
			InMemoryCloudBlob inMemoryCloudBlob = await azureStorageManager.DownloadBlobAsync(tempFilesContainerUri, fileId.GetBlobName());
			return new InMemoryFile
			{
				FileIdentifier = fileId,
				FileUri = inMemoryCloudBlob.BlobUri,
				Length = inMemoryCloudBlob.SizeinBytes,
				FileName = inMemoryCloudBlob.BlobName,
				FileData = inMemoryCloudBlob.FileBytes
			};
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00003280 File Offset: 0x00001480
		public BasicFileInfo UploadTempFile(InMemoryFile file)
		{
			IAzureStorageManager azureStorageManager = new AzureStorageManager(this.OpContext);
			Uri tempFilesContainerUri = this.GetTempFilesContainerUri(this.WritingPermissions);
			if (file.FileIdentifier == null)
			{
				file.FileIdentifier = new FileIdentifier();
			}
			if (file.FileIdentifier.FileUniqueId == null)
			{
				file.FileIdentifier.FileUniqueId = new Guid?(Guid.NewGuid());
			}
			InMemoryCloudBlob inMemoryCloudBlob = new InMemoryCloudBlob
			{
				FileBytes = file.FileData,
				BlobName = file.FileIdentifier.GetBlobName(),
				SizeinBytes = file.Length,
				ContainerUri = tempFilesContainerUri
			};
			CloudBlobInfo cloudBlobInfo = azureStorageManager.UploadBlob(inMemoryCloudBlob);
			file.FileUri = cloudBlobInfo.BlobUri;
			return file;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000332C File Offset: 0x0000152C
		public async Task<BasicFileInfo> UploadTempFileAsync(InMemoryFile file)
		{
			IAzureStorageManager azureStorageManager = new AzureStorageManager(this.OpContext);
			Uri tempFilesContainerUri = this.GetTempFilesContainerUri(this.WritingPermissions);
			if (file.FileIdentifier == null)
			{
				file.FileIdentifier = new FileIdentifier();
			}
			if (file.FileIdentifier.FileUniqueId == null)
			{
				file.FileIdentifier.FileUniqueId = new Guid?(Guid.NewGuid());
			}
			InMemoryCloudBlob inMemoryCloudBlob = new InMemoryCloudBlob
			{
				FileBytes = file.FileData,
				BlobName = file.FileIdentifier.GetBlobName(),
				SizeinBytes = file.Length,
				ContainerUri = tempFilesContainerUri
			};
			CloudBlobInfo cloudBlobInfo = await azureStorageManager.UploadBlobAsync(inMemoryCloudBlob);
			file.FileUri = cloudBlobInfo.BlobUri;
			return file;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003378 File Offset: 0x00001578
		public void DeleteFile(FileIdentifier fileId)
		{
			IAzureStorageManager azureStorageManager = new AzureStorageManager(this.OpContext);
			Uri filesContainerUri = this.GetFilesContainerUri(AzureSharedAccessBlobPermissions.Read | AzureSharedAccessBlobPermissions.List);
			azureStorageManager.DeleteBlob(filesContainerUri, fileId.GetBlobName());
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000033A8 File Offset: 0x000015A8
		public async Task DeleteFileAsync(FileIdentifier fileId)
		{
			IAzureStorageManager azureStorageManager = new AzureStorageManager(this.OpContext);
			Uri filesContainerUri = this.GetFilesContainerUri(AzureSharedAccessBlobPermissions.Read | AzureSharedAccessBlobPermissions.List);
			await azureStorageManager.DeleteBlobAsync(filesContainerUri, fileId.GetBlobName());
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000033F4 File Offset: 0x000015F4
		public void DeleteTempFile(FileIdentifier fileId)
		{
			IAzureStorageManager azureStorageManager = new AzureStorageManager(this.OpContext);
			Uri tempFilesContainerUri = this.GetTempFilesContainerUri(AzureSharedAccessBlobPermissions.Read | AzureSharedAccessBlobPermissions.List);
			azureStorageManager.DeleteBlob(tempFilesContainerUri, fileId.GetBlobName());
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003424 File Offset: 0x00001624
		public async Task DeleteTempFileAsync(FileIdentifier fileId)
		{
			IAzureStorageManager azureStorageManager = new AzureStorageManager(this.OpContext);
			Uri tempFilesContainerUri = this.GetTempFilesContainerUri(AzureSharedAccessBlobPermissions.Read | AzureSharedAccessBlobPermissions.List);
			await azureStorageManager.DeleteBlobAsync(tempFilesContainerUri, fileId.GetBlobName());
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003470 File Offset: 0x00001670
		public void DeleteTempFilesOlderThan(DateTimeOffset date)
		{
			CloudBlobContainer cloudBlobContainer = new CloudBlobContainer(this.GetTempFilesContainerUri(this.WritingPermissions));
			foreach (CloudBlockBlob cloudBlockBlob in from b in cloudBlobContainer.ListBlobs(null, true, 0, null, null).OfType<CloudBlockBlob>()
				where date > b.Properties.LastModified.Value
				select b)
			{
				cloudBlobContainer.GetBlobReference(cloudBlockBlob.Uri.ToString()).DeleteIfExists(0, null, null, null);
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000350C File Offset: 0x0000170C
		public async Task DeleteTempFilesOlderThanAsync(DateTimeOffset date)
		{
			Uri tempFilesContainerUri = this.GetTempFilesContainerUri(this.WritingPermissions);
			CloudBlobContainer container = new CloudBlobContainer(tempFilesContainerUri);
			await Task.WhenAll((from b in container.ListBlobs(null, true, 0, null, null).OfType<CloudBlockBlob>()
				where date > b.Properties.LastModified.Value
				select b into blob
				select container.GetBlobReference(blob.Uri.ToString()) into cloudBlob
				select cloudBlob.DeleteIfExistsAsync()).Cast<Task>().ToArray<Task>());
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003558 File Offset: 0x00001758
		public void MoveTempFileToPersistentStorage(FileIdentifier fileId)
		{
			Uri filesContainerUri = this.GetFilesContainerUri(this.WritingPermissions);
			Uri tempFilesContainerUri = this.GetTempFilesContainerUri(AzureSharedAccessBlobPermissions.Read | AzureSharedAccessBlobPermissions.List);
			CloudBlobContainer cloudBlobContainer = new CloudBlobContainer(filesContainerUri);
			CloudBlockBlob blockBlobReference = new CloudBlobContainer(tempFilesContainerUri).GetBlockBlobReference(fileId.GetBlobName());
			cloudBlobContainer.GetBlockBlobReference(fileId.GetBlobName()).StartCopy(blockBlobReference, null, null, null, null);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000035AC File Offset: 0x000017AC
		public async Task MoveTempFileToPersistentStorageAsync(FileIdentifier fileId)
		{
			Uri filesContainerUri = this.GetFilesContainerUri(this.WritingPermissions);
			Uri tempFilesContainerUri = this.GetTempFilesContainerUri(AzureSharedAccessBlobPermissions.Read | AzureSharedAccessBlobPermissions.List);
			CloudBlobContainer cloudBlobContainer = new CloudBlobContainer(filesContainerUri);
			CloudBlockBlob blockBlobReference = new CloudBlobContainer(tempFilesContainerUri).GetBlockBlobReference(fileId.GetBlobName());
			await cloudBlobContainer.GetBlockBlobReference(fileId.GetBlobName()).StartCopyAsync(blockBlobReference);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000035F7 File Offset: 0x000017F7
		private Uri GetFilesContainerUri(AzureSharedAccessBlobPermissions permissions = AzureSharedAccessBlobPermissions.Read | AzureSharedAccessBlobPermissions.List)
		{
			return ObjectFactory.Resolve<IClockWorkSasTokenProviderClientManager>().GetContainerSasUri(TokenBasedClientCredentialsFactory.GenerateToken(this.OpContext.TenantId.ToLower(), this.OpContext.StoragePrivateKey), "files", true, permissions);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000362A File Offset: 0x0000182A
		private Uri GetTempFilesContainerUri(AzureSharedAccessBlobPermissions permissions = AzureSharedAccessBlobPermissions.Read | AzureSharedAccessBlobPermissions.List)
		{
			return ObjectFactory.Resolve<IClockWorkSasTokenProviderClientManager>().GetContainerSasUri(TokenBasedClientCredentialsFactory.GenerateToken(this.OpContext.TenantId.ToLower(), this.OpContext.StoragePrivateKey), "tempfiles", true, permissions);
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600004A RID: 74 RVA: 0x0000365D File Offset: 0x0000185D
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00003665 File Offset: 0x00001865
		OperationContext IBaseOperationContext<OperationContext>.OpContext
		{
			get
			{
				return this.OpContext;
			}
			set
			{
				this.OpContext = (AzureStorageOperationContext)value;
			}
		}

		// Token: 0x04000005 RID: 5
		private AzureSharedAccessBlobPermissions WritingPermissions = AzureSharedAccessBlobPermissions.Read | AzureSharedAccessBlobPermissions.Write | AzureSharedAccessBlobPermissions.List | AzureSharedAccessBlobPermissions.Add | AzureSharedAccessBlobPermissions.Create;
	}
}
