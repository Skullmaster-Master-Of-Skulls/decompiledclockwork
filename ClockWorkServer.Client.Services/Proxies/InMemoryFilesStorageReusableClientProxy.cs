using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.FileStorage;
using TechnoPro.Common.Public;

namespace TechnoPro.ClockWorkServer.Client.Services.Proxies
{
	// Token: 0x020000A1 RID: 161
	public class InMemoryFilesStorageReusableClientProxy : WCFTokenBasedReusableClientProxy<IInMemoryFilesStorage>, IInMemoryFilesStorage, IService
	{
		// Token: 0x06000675 RID: 1653 RVA: 0x00011807 File Offset: 0x0000FA07
		public InMemoryFilesStorageReusableClientProxy(string endpoint)
			: base(endpoint)
		{
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x00011812 File Offset: 0x0000FA12
		public InMemoryFilesStorageReusableClientProxy(Binding binding, EndpointAddress endpointAddress)
			: base(binding, endpointAddress)
		{
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x00011820 File Offset: 0x0000FA20
		public DownloadFileResp DownloadFile(DownloadFileReq request)
		{
			return this.WrapServiceMethod<DownloadFileResp>(() => this.Proxy.DownloadFile(request));
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x00011858 File Offset: 0x0000FA58
		public async Task<DownloadFileResp> DownloadFileAsync(DownloadFileReq request)
		{
			return await this.WrapServiceMethod<Task<DownloadFileResp>>(async () => await this.Proxy.DownloadFileAsync(request));
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x000118A4 File Offset: 0x0000FAA4
		public UploadFileResp UploadFile(UploadFileReq request)
		{
			return this.WrapServiceMethod<UploadFileResp>(() => this.Proxy.UploadFile(request));
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x000118DC File Offset: 0x0000FADC
		public async Task<UploadFileResp> UploadFileAsync(UploadFileReq request)
		{
			return await this.WrapServiceMethod<Task<UploadFileResp>>(async () => await this.Proxy.UploadFileAsync(request));
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00011928 File Offset: 0x0000FB28
		public DownloadFileResp DownloadTempFile(DownloadFileReq request)
		{
			return this.WrapServiceMethod<DownloadFileResp>(() => this.Proxy.DownloadTempFile(request));
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x00011960 File Offset: 0x0000FB60
		public async Task<DownloadFileResp> DownloadTempFileAsync(DownloadFileReq request)
		{
			return await this.WrapServiceMethod<Task<DownloadFileResp>>(async () => await this.Proxy.DownloadTempFileAsync(request));
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x000119AC File Offset: 0x0000FBAC
		public UploadFileResp UploadTempFile(UploadFileReq request)
		{
			return this.WrapServiceMethod<UploadFileResp>(() => this.Proxy.UploadTempFile(request));
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x000119E4 File Offset: 0x0000FBE4
		public async Task<UploadFileResp> UploadTempFileAsync(UploadFileReq request)
		{
			return await this.WrapServiceMethod<Task<UploadFileResp>>(async () => await this.Proxy.UploadTempFileAsync(request));
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x00011A30 File Offset: 0x0000FC30
		public DeleteFileResp DeleteFile(DeleteFileReq request)
		{
			return this.WrapServiceMethod<DeleteFileResp>(() => this.Proxy.DeleteFile(request));
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x00011A68 File Offset: 0x0000FC68
		public async Task<DeleteFileResp> DeleteFileAsync(DeleteFileReq request)
		{
			return await this.WrapServiceMethod<Task<DeleteFileResp>>(async () => await this.Proxy.DeleteFileAsync(request));
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x00011AB4 File Offset: 0x0000FCB4
		public DeleteFileResp DeleteTempFile(DeleteFileReq request)
		{
			return this.WrapServiceMethod<DeleteFileResp>(() => this.Proxy.DeleteTempFile(request));
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00011AEC File Offset: 0x0000FCEC
		public async Task<DeleteFileResp> DeleteTempFileAsync(DeleteFileReq request)
		{
			return await this.WrapServiceMethod<Task<DeleteFileResp>>(async () => await this.Proxy.DeleteTempFileAsync(request));
		}
	}
}
