using System;
using System.IO;
using System.IO.Compression;
using System.Threading;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Client.ServiceFactory;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.FileStorage;
using TechnoPro.Common.ClientManager.ICore;
using TechnoPro.Common.ClientManager.ICore.FileStorage;
using TechnoPro.Common.Core.Mappers.Files;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.FileStorage;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.ClientManager.Core.FileStorage
{
	// Token: 0x0200005B RID: 91
	public class FilesStorageClientManager : IFilesStorageClientManager, IWebService
	{
		// Token: 0x06000336 RID: 822 RVA: 0x0000DF8C File Offset: 0x0000C18C
		public StreamingFileDTO DownloadLargeFile(FileIdentifier fileId)
		{
			DownloadLargeFileMessageReq downloadLargeFileMessageReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateMessageRequest<DownloadLargeFileMessageReq>();
			downloadLargeFileMessageReq.FileIdentifier = fileId.ToMessageDTO();
			return ClientServiceFactory.GetClientInstance<ILargeFileStreaming>().DownloadLargeFile(downloadLargeFileMessageReq);
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000DFC4 File Offset: 0x0000C1C4
		public async Task<StreamingFileDTO> DownloadLargeFileAsync(FileIdentifier fileId)
		{
			DownloadLargeFileMessageReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateMessageRequest<DownloadLargeFileMessageReq>();
			request.FileIdentifier = fileId.ToMessageDTO();
			return await ClientServiceFactory.GetClientInstance<ILargeFileStreaming>().DownloadLargeFileAsync(request).ConfigureAwait(false);
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0000E010 File Offset: 0x0000C210
		public BasicFileInfoDTO UploadLargeFile(StreamingFileDTO file)
		{
			StreamingFileDTO streamingFileDTO = ObjectFactory.Resolve<IRequestBuilderClientManager>().UpdateMessageRequest<StreamingFileDTO>(file);
			return ClientServiceFactory.GetClientInstance<ILargeFileStreaming>().UploadLargeFile(streamingFileDTO).FileInfo;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0000E040 File Offset: 0x0000C240
		public async Task<BasicFileInfoDTO> UploadLargeFileAsync(StreamingFileDTO file)
		{
			StreamingFileDTO request = ObjectFactory.Resolve<IRequestBuilderClientManager>().UpdateMessageRequest<StreamingFileDTO>(file);
			UploadLargeFileResp uploadLargeFileResp = await ClientServiceFactory.GetClientInstance<ILargeFileStreaming>().UploadLargeFileAsync(request).ConfigureAwait(false);
			return uploadLargeFileResp.FileInfo;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0000E08C File Offset: 0x0000C28C
		public StreamingFileDTO DownloadLargeTempFile(FileIdentifier fileId)
		{
			DownloadLargeFileMessageReq downloadLargeFileMessageReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateMessageRequest<DownloadLargeFileMessageReq>();
			downloadLargeFileMessageReq.FileIdentifier = fileId.ToMessageDTO();
			return ClientServiceFactory.GetClientInstance<ILargeFileStreaming>().DownloadLargeTempFile(downloadLargeFileMessageReq);
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000E0C4 File Offset: 0x0000C2C4
		public async Task<StreamingFileDTO> DownloadLargeTempFileAsync(FileIdentifier fileId)
		{
			DownloadLargeFileMessageReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateMessageRequest<DownloadLargeFileMessageReq>();
			request.FileIdentifier = fileId.ToMessageDTO();
			return await ClientServiceFactory.GetClientInstance<ILargeFileStreaming>().DownloadLargeTempFileAsync(request).ConfigureAwait(false);
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0000E110 File Offset: 0x0000C310
		public BasicFileInfoDTO UploadLargeTempFile(StreamingFileDTO file)
		{
			StreamingFileDTO streamingFileDTO = ObjectFactory.Resolve<IRequestBuilderClientManager>().UpdateMessageRequest<StreamingFileDTO>(file);
			return ClientServiceFactory.GetClientInstance<ILargeFileStreaming>().UploadLargeTempFile(streamingFileDTO).FileInfo;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0000E140 File Offset: 0x0000C340
		public async Task<BasicFileInfoDTO> UploadLargeTempFileAsync(StreamingFileDTO file)
		{
			StreamingFileDTO request = ObjectFactory.Resolve<IRequestBuilderClientManager>().UpdateMessageRequest<StreamingFileDTO>(file);
			UploadLargeFileResp uploadLargeFileResp = await ClientServiceFactory.GetClientInstance<ILargeFileStreaming>().UploadLargeFileAsync(request).ConfigureAwait(false);
			return uploadLargeFileResp.FileInfo;
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000E18C File Offset: 0x0000C38C
		public InMemoryFileDTO DownloadFile(FileIdentifier fileId)
		{
			DownloadFileReq downloadFileReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<DownloadFileReq>();
			downloadFileReq.FileIdentifier = fileId.ToDTO();
			return ClientServiceFactory.GetClientInstance<IInMemoryFilesStorage>().DownloadFile(downloadFileReq).File;
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000E1C8 File Offset: 0x0000C3C8
		public async Task<InMemoryFileDTO> DownloadFileAsync(FileIdentifier fileId)
		{
			DownloadFileReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<DownloadFileReq>();
			request.FileIdentifier = fileId.ToDTO();
			DownloadFileResp downloadFileResp = await ClientServiceFactory.GetClientInstance<IInMemoryFilesStorage>().DownloadFileAsync(request).ConfigureAwait(false);
			DownloadFileResp resp = downloadFileResp;
			downloadFileResp = null;
			return resp.File;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000E214 File Offset: 0x0000C414
		public BasicFileInfoDTO UploadFile(InMemoryFileDTO file)
		{
			UploadFileReq uploadFileReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<UploadFileReq>();
			uploadFileReq.File = file;
			return ClientServiceFactory.GetClientInstance<IInMemoryFilesStorage>().UploadFile(uploadFileReq).FileInfo;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000E24C File Offset: 0x0000C44C
		public async Task<BasicFileInfoDTO> UploadFileAsync(InMemoryFileDTO file)
		{
			UploadFileReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<UploadFileReq>();
			request.File = file;
			UploadFileResp uploadFileResp = await ClientServiceFactory.GetClientInstance<IInMemoryFilesStorage>().UploadFileAsync(request).ConfigureAwait(false);
			return uploadFileResp.FileInfo;
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0000E298 File Offset: 0x0000C498
		public InMemoryFileDTO DownloadTempFile(FileIdentifier fileId)
		{
			DownloadFileReq downloadFileReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<DownloadFileReq>();
			downloadFileReq.FileIdentifier = fileId.ToDTO();
			return ClientServiceFactory.GetClientInstance<IInMemoryFilesStorage>().DownloadTempFile(downloadFileReq).File;
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000E2D4 File Offset: 0x0000C4D4
		public async Task<InMemoryFileDTO> DownloadTempFileAsync(FileIdentifier fileId)
		{
			DownloadFileReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<DownloadFileReq>();
			request.FileIdentifier = fileId.ToDTO();
			DownloadFileResp downloadFileResp = await ClientServiceFactory.GetClientInstance<IInMemoryFilesStorage>().DownloadTempFileAsync(request).ConfigureAwait(false);
			DownloadFileResp resp = downloadFileResp;
			downloadFileResp = null;
			return resp.File;
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000E320 File Offset: 0x0000C520
		public BasicFileInfoDTO UploadTempFile(InMemoryFileDTO file)
		{
			UploadFileReq uploadFileReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<UploadFileReq>();
			uploadFileReq.File = file;
			return ClientServiceFactory.GetClientInstance<IInMemoryFilesStorage>().UploadTempFile(uploadFileReq).FileInfo;
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000E358 File Offset: 0x0000C558
		public async Task<BasicFileInfoDTO> UploadTempFileAsync(InMemoryFileDTO file)
		{
			UploadFileReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<UploadFileReq>();
			request.File = file;
			UploadFileResp uploadFileResp = await ClientServiceFactory.GetClientInstance<IInMemoryFilesStorage>().UploadTempFileAsync(request).ConfigureAwait(false);
			return uploadFileResp.FileInfo;
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0000E3A4 File Offset: 0x0000C5A4
		public void ZipFiles(Stream zipStream, params FileIdentifier[] fileIds)
		{
			using (ZipArchive zipArchive = new ZipArchive(zipStream, ZipArchiveMode.Create, true))
			{
				foreach (FileIdentifier fileIdentifier in fileIds)
				{
					StreamingFileDTO streamingFileDTO = this.DownloadLargeFile(fileIdentifier);
					ZipArchiveEntry zipArchiveEntry = zipArchive.CreateEntry(streamingFileDTO.FileName);
					using (Stream stream = zipArchiveEntry.Open())
					{
						streamingFileDTO.FileByteStream.CopyTo(stream);
					}
				}
			}
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0000E440 File Offset: 0x0000C640
		public async Task ZipFilesAsync(Stream zipStream, params FileIdentifier[] fileIds)
		{
			using (ZipArchive zip = new ZipArchive(zipStream, ZipArchiveMode.Create, true))
			{
				foreach (FileIdentifier fileId in fileIds)
				{
					StreamingFileDTO streamingFileDTO = await this.DownloadLargeFileAsync(fileId);
					StreamingFileDTO fileInfo = streamingFileDTO;
					streamingFileDTO = null;
					ZipArchiveEntry entry = zip.CreateEntry(fileInfo.FileName);
					using (Stream zipEntryStream = entry.Open())
					{
						await fileInfo.FileByteStream.CopyToAsync(zipEntryStream);
					}
					Stream zipEntryStream = null;
					fileInfo = null;
					entry = null;
					fileId = null;
				}
				FileIdentifier[] array = null;
			}
			ZipArchive zip = null;
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0000E494 File Offset: 0x0000C694
		public async Task<Stream> ZipFilesAsync(params FileIdentifier[] fileIds)
		{
			MemoryStream ms = new MemoryStream();
			Stream stream;
			using (ZipArchive zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
			{
				foreach (FileIdentifier fileId in fileIds)
				{
					StreamingFileDTO streamingFileDTO = await this.DownloadLargeFileAsync(fileId);
					StreamingFileDTO fileInfo = streamingFileDTO;
					streamingFileDTO = null;
					ZipArchiveEntry entry = zip.CreateEntry(fileInfo.FileName);
					using (Stream zipEntryStream = entry.Open())
					{
						await fileInfo.FileByteStream.CopyToAsync(zipEntryStream);
					}
					Stream zipEntryStream = null;
					fileInfo = null;
					entry = null;
					fileId = null;
				}
				FileIdentifier[] array = null;
				ms.Position = 0L;
				stream = ms;
			}
			return stream;
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0000E4E0 File Offset: 0x0000C6E0
		public async Task ZipFilesAsync(Stream zipStream, CancellationToken cancellationToken, params FileIdentifier[] fileIds)
		{
			using (ZipArchive zip = new ZipArchive(zipStream, ZipArchiveMode.Create, true))
			{
				foreach (FileIdentifier fileId in fileIds)
				{
					cancellationToken.ThrowIfCancellationRequested();
					StreamingFileDTO streamingFileDTO = await this.DownloadLargeFileAsync(fileId);
					StreamingFileDTO fileInfo = streamingFileDTO;
					streamingFileDTO = null;
					cancellationToken.ThrowIfCancellationRequested();
					ZipArchiveEntry entry = zip.CreateEntry(fileInfo.FileName);
					using (Stream zipEntryStream = entry.Open())
					{
						await fileInfo.FileByteStream.CopyToAsync(zipEntryStream, 81920, cancellationToken);
					}
					Stream zipEntryStream = null;
					fileInfo = null;
					entry = null;
					fileId = null;
				}
				FileIdentifier[] array = null;
			}
			ZipArchive zip = null;
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0000E53C File Offset: 0x0000C73C
		public void DownloadFileTo(FileIdentifier fileId, string filename, long size)
		{
			Stream stream = null;
			bool flag = size <= 1048576L;
			if (flag)
			{
				InMemoryFileDTO inMemoryFileDTO = this.DownloadFile(fileId);
				stream = new MemoryStream(inMemoryFileDTO.FileData);
			}
			else
			{
				StreamingFileDTO streamingFileDTO = this.DownloadLargeFile(fileId);
				stream = streamingFileDTO.FileByteStream;
			}
			try
			{
				using (FileStream fileStream = new FileStream(filename, FileMode.Create, FileAccess.Write))
				{
					stream.CopyTo(fileStream);
				}
			}
			finally
			{
				bool flag2 = stream != null;
				if (flag2)
				{
					stream.Close();
					stream.Dispose();
					stream = null;
				}
			}
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0000E5EC File Offset: 0x0000C7EC
		public async Task DownloadFileToAsync(FileIdentifier fileId, string filename, long size)
		{
			Stream oStream = null;
			bool flag = size <= 1048576L;
			if (flag)
			{
				InMemoryFileDTO inMemoryFileDTO = await this.DownloadFileAsync(fileId);
				InMemoryFileDTO resp = inMemoryFileDTO;
				inMemoryFileDTO = null;
				oStream = new MemoryStream(resp.FileData);
				resp = null;
			}
			else
			{
				StreamingFileDTO streamingFileDTO = await this.DownloadLargeFileAsync(fileId);
				StreamingFileDTO resp2 = streamingFileDTO;
				streamingFileDTO = null;
				oStream = resp2.FileByteStream;
				resp2 = null;
			}
			try
			{
				using (FileStream fs = new FileStream(filename, FileMode.Create, FileAccess.Write))
				{
					await oStream.CopyToAsync(fs);
				}
				FileStream fs = null;
			}
			finally
			{
				if (oStream != null)
				{
					oStream.Close();
					oStream.Dispose();
					oStream = null;
				}
			}
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0000E648 File Offset: 0x0000C848
		public async Task DownloadLargeFileToAsync(FileIdentifier fileId, string filename)
		{
			StreamingFileDTO streamingFileDTO = await this.DownloadLargeFileAsync(fileId);
			StreamingFileDTO resp = streamingFileDTO;
			streamingFileDTO = null;
			Stream oStream = resp.FileByteStream;
			try
			{
				using (FileStream fs = new FileStream(filename, FileMode.Create, FileAccess.Write))
				{
					await oStream.CopyToAsync(fs);
				}
				FileStream fs = null;
			}
			finally
			{
				if (oStream != null)
				{
					oStream.Close();
					oStream.Dispose();
				}
			}
		}

		// Token: 0x0600034D RID: 845 RVA: 0x0000E69C File Offset: 0x0000C89C
		public async Task DownloadLargeTempFileToAsync(FileIdentifier fileId, string filename)
		{
			StreamingFileDTO streamingFileDTO = await this.DownloadLargeTempFileAsync(fileId);
			StreamingFileDTO resp = streamingFileDTO;
			streamingFileDTO = null;
			Stream oStream = resp.FileByteStream;
			try
			{
				using (FileStream fs = new FileStream(filename, FileMode.Create, FileAccess.Write))
				{
					await oStream.CopyToAsync(fs);
				}
				FileStream fs = null;
			}
			finally
			{
				if (oStream != null)
				{
					oStream.Close();
					oStream.Dispose();
				}
			}
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0000E6F0 File Offset: 0x0000C8F0
		public async Task DownloadFileToAsync(FileIdentifier fileId, string filename, long size, CancellationToken cancellationToken)
		{
			Stream oStream = null;
			bool flag = size <= 1048576L;
			if (flag)
			{
				InMemoryFileDTO inMemoryFileDTO = await this.DownloadFileAsync(fileId);
				InMemoryFileDTO resp = inMemoryFileDTO;
				inMemoryFileDTO = null;
				cancellationToken.ThrowIfCancellationRequested();
				oStream = new MemoryStream(resp.FileData);
				resp = null;
			}
			else
			{
				StreamingFileDTO streamingFileDTO = await this.DownloadLargeFileAsync(fileId);
				StreamingFileDTO resp2 = streamingFileDTO;
				streamingFileDTO = null;
				cancellationToken.ThrowIfCancellationRequested();
				oStream = resp2.FileByteStream;
				resp2 = null;
			}
			try
			{
				using (FileStream fs = new FileStream(filename, FileMode.Create, FileAccess.Write))
				{
					await oStream.CopyToAsync(fs, 81920, cancellationToken);
				}
				FileStream fs = null;
			}
			finally
			{
				if (oStream != null)
				{
					oStream.Close();
					oStream.Dispose();
					oStream = null;
				}
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0000E754 File Offset: 0x0000C954
		public BasicFileInfoDTO UploadFileFrom(string filename, eFileSource source)
		{
			FileInfo fileInfo = new FileInfo(filename);
			bool flag = !fileInfo.Exists;
			BasicFileInfoDTO basicFileInfoDTO;
			if (flag)
			{
				basicFileInfoDTO = null;
			}
			else
			{
				bool flag2 = fileInfo.Length >= 1048576L;
				if (flag2)
				{
					StreamingFileDTO streamingFileDTO = new StreamingFileDTO
					{
						FileName = Path.GetFileName(filename),
						Length = fileInfo.Length,
						FileByteStream = fileInfo.Open(FileMode.Open, FileAccess.Read),
						FileIdentifier = new FileIdentifierMessageDTO
						{
							Source = source
						}
					};
					basicFileInfoDTO = this.UploadLargeFile(streamingFileDTO);
				}
				else
				{
					InMemoryFileDTO inMemoryFileDTO = new InMemoryFileDTO
					{
						FileName = Path.GetFileName(filename),
						Length = fileInfo.Length,
						FileData = File.ReadAllBytes(filename),
						FileIdentifier = new FileIdentifierDTO
						{
							Source = source
						}
					};
					basicFileInfoDTO = this.UploadFile(inMemoryFileDTO);
				}
			}
			return basicFileInfoDTO;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0000E834 File Offset: 0x0000CA34
		public async Task<BasicFileInfoDTO> UploadFileFromAsync(string filename, eFileSource source)
		{
			FileInfo fileInfo = new FileInfo(filename);
			bool flag = !fileInfo.Exists;
			BasicFileInfoDTO basicFileInfoDTO;
			if (flag)
			{
				basicFileInfoDTO = null;
			}
			else
			{
				bool flag2 = fileInfo.Length >= 1048576L;
				if (flag2)
				{
					StreamingFileDTO largeFileInfo = new StreamingFileDTO
					{
						FileName = Path.GetFileName(filename),
						Length = fileInfo.Length,
						FileByteStream = fileInfo.Open(FileMode.Open, FileAccess.Read),
						FileIdentifier = new FileIdentifierMessageDTO
						{
							Source = source
						}
					};
					BasicFileInfoDTO basicFileInfoDTO2 = await this.UploadLargeFileAsync(largeFileInfo);
					basicFileInfoDTO = basicFileInfoDTO2;
				}
				else
				{
					InMemoryFileDTO inMemoryFile = new InMemoryFileDTO
					{
						FileName = Path.GetFileName(filename),
						Length = fileInfo.Length,
						FileData = File.ReadAllBytes(filename),
						FileIdentifier = new FileIdentifierDTO
						{
							Source = source
						}
					};
					BasicFileInfoDTO basicFileInfoDTO3 = await this.UploadFileAsync(inMemoryFile);
					basicFileInfoDTO = basicFileInfoDTO3;
				}
			}
			return basicFileInfoDTO;
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0000E888 File Offset: 0x0000CA88
		public async Task<BasicFileInfoDTO> UploadFileFromAsync(Stream stream, string filename, long fileSize, eFileSource source)
		{
			bool flag = fileSize > 1048576L;
			BasicFileInfoDTO basicFileInfoDTO2;
			if (flag)
			{
				BasicFileInfoDTO basicFileInfoDTO = await this.UploadLargeFileAsync(new StreamingFileDTO
				{
					Length = fileSize,
					FileName = filename,
					FileByteStream = stream,
					FileIdentifier = new FileIdentifierMessageDTO
					{
						Source = source
					}
				});
				basicFileInfoDTO2 = basicFileInfoDTO;
			}
			else
			{
				using (MemoryStream ms = new MemoryStream())
				{
					await stream.CopyToAsync(ms);
					byte[] fileData = ms.ToArray();
					BasicFileInfoDTO basicFileInfoDTO3 = await this.UploadFileAsync(new InMemoryFileDTO
					{
						Length = fileSize,
						FileName = filename,
						FileData = fileData,
						FileIdentifier = new FileIdentifierDTO
						{
							Source = source
						}
					});
					basicFileInfoDTO2 = basicFileInfoDTO3;
				}
			}
			return basicFileInfoDTO2;
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0000E8EC File Offset: 0x0000CAEC
		public void DeleteFile(FileIdentifier fileIdentifier)
		{
			DeleteFileReq deleteFileReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<DeleteFileReq>();
			deleteFileReq.FileIdentifier = fileIdentifier.ToDTO();
			ClientServiceFactory.GetClientInstance<IInMemoryFilesStorage>().DeleteFile(deleteFileReq);
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0000E920 File Offset: 0x0000CB20
		public async Task DeleteFileAsync(FileIdentifier fileIdentifier)
		{
			DeleteFileReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<DeleteFileReq>();
			request.FileIdentifier = fileIdentifier.ToDTO();
			await ClientServiceFactory.GetClientInstance<IInMemoryFilesStorage>().DeleteFileAsync(request);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000E96C File Offset: 0x0000CB6C
		public void DeleteTempFile(FileIdentifier fileId)
		{
			DeleteFileReq deleteFileReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<DeleteFileReq>();
			deleteFileReq.FileIdentifier = fileId.ToDTO();
			ClientServiceFactory.GetClientInstance<IInMemoryFilesStorage>().DeleteTempFile(deleteFileReq);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0000E9A0 File Offset: 0x0000CBA0
		public async Task DeleteTempFileAsync(FileIdentifier fileId)
		{
			DeleteFileReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<DeleteFileReq>();
			request.FileIdentifier = fileId.ToDTO();
			await ClientServiceFactory.GetClientInstance<IInMemoryFilesStorage>().DeleteTempFileAsync(request);
		}

		// Token: 0x04000010 RID: 16
		public const long MAXIMUM_FILE_SIZE_IN_MEMORY = 1048576L;
	}
}
