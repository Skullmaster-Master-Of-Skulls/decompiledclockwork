using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.FileStorage;
using TechnoPro.Common.Public;

namespace TechnoPro.ClockWorkServer.Client.Services.Proxies
{
	// Token: 0x020000A2 RID: 162
	internal class InMemoryFilesStorageClientBaseProxy : ClientBase<IInMemoryFilesStorage>, IInMemoryFilesStorage, IService
	{
		// Token: 0x06000683 RID: 1667 RVA: 0x00011B37 File Offset: 0x0000FD37
		public InMemoryFilesStorageClientBaseProxy(string endpoint)
			: base(endpoint)
		{
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00011B42 File Offset: 0x0000FD42
		public InMemoryFilesStorageClientBaseProxy(Binding binding, EndpointAddress endpointAddress)
			: base(binding, endpointAddress)
		{
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x00011B50 File Offset: 0x0000FD50
		public DownloadFileResp DownloadFile(DownloadFileReq request)
		{
			return base.Channel.DownloadFile(request);
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x00011B70 File Offset: 0x0000FD70
		public async Task<DownloadFileResp> DownloadFileAsync(DownloadFileReq request)
		{
			return await base.Channel.DownloadFileAsync(request);
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x00011BBC File Offset: 0x0000FDBC
		public UploadFileResp UploadFile(UploadFileReq request)
		{
			return base.Channel.UploadFile(request);
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00011BDC File Offset: 0x0000FDDC
		public async Task<UploadFileResp> UploadFileAsync(UploadFileReq request)
		{
			return await base.Channel.UploadFileAsync(request);
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x00011C28 File Offset: 0x0000FE28
		public DownloadFileResp DownloadTempFile(DownloadFileReq request)
		{
			return base.Channel.DownloadTempFile(request);
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x00011C48 File Offset: 0x0000FE48
		public async Task<DownloadFileResp> DownloadTempFileAsync(DownloadFileReq request)
		{
			return await base.Channel.DownloadTempFileAsync(request);
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x00011C94 File Offset: 0x0000FE94
		public UploadFileResp UploadTempFile(UploadFileReq request)
		{
			return base.Channel.UploadTempFile(request);
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00011CB4 File Offset: 0x0000FEB4
		public async Task<UploadFileResp> UploadTempFileAsync(UploadFileReq request)
		{
			return await base.Channel.UploadFileAsync(request);
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x00011D00 File Offset: 0x0000FF00
		public DeleteFileResp DeleteFile(DeleteFileReq request)
		{
			return base.Channel.DeleteFile(request);
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x00011D20 File Offset: 0x0000FF20
		public async Task<DeleteFileResp> DeleteFileAsync(DeleteFileReq request)
		{
			return await base.Channel.DeleteFileAsync(request);
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00011D6C File Offset: 0x0000FF6C
		public DeleteFileResp DeleteTempFile(DeleteFileReq request)
		{
			return base.Channel.DeleteFile(request);
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x00011D8C File Offset: 0x0000FF8C
		public async Task<DeleteFileResp> DeleteTempFileAsync(DeleteFileReq request)
		{
			return await base.Channel.DeleteTempFileAsync(request);
		}
	}
}
