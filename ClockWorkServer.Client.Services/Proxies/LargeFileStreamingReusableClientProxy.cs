using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.FileStorage;
using TechnoPro.Common.Public;

namespace TechnoPro.ClockWorkServer.Client.Services.Proxies
{
	// Token: 0x0200009F RID: 159
	public class LargeFileStreamingReusableClientProxy : WCFReusableClientProxy<ILargeFileStreaming>, ILargeFileStreaming, IService
	{
		// Token: 0x06000661 RID: 1633 RVA: 0x00011406 File Offset: 0x0000F606
		public LargeFileStreamingReusableClientProxy(string endpoint)
			: base(endpoint)
		{
			base.IncludeProxyHeader = false;
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00011419 File Offset: 0x0000F619
		public LargeFileStreamingReusableClientProxy(Binding binding, EndpointAddress endpointAddress)
			: base(binding, endpointAddress)
		{
			base.IncludeProxyHeader = false;
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00011430 File Offset: 0x0000F630
		public StreamingFileDTO DownloadLargeFile(DownloadLargeFileMessageReq request)
		{
			return this.WrapServiceMethod<StreamingFileDTO>(() => this.Proxy.DownloadLargeFile(request));
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x00011468 File Offset: 0x0000F668
		public async Task<StreamingFileDTO> DownloadLargeFileAsync(DownloadLargeFileMessageReq request)
		{
			return await this.WrapServiceMethod<Task<StreamingFileDTO>>(async () => await this.Proxy.DownloadLargeFileAsync(request));
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x000114B4 File Offset: 0x0000F6B4
		public UploadLargeFileResp UploadLargeFile(StreamingFileDTO file)
		{
			return this.WrapServiceMethod<UploadLargeFileResp>(() => this.Proxy.UploadLargeFile(file));
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x000114EC File Offset: 0x0000F6EC
		public async Task<UploadLargeFileResp> UploadLargeFileAsync(StreamingFileDTO file)
		{
			return await this.WrapServiceMethod<Task<UploadLargeFileResp>>(async () => await this.Proxy.UploadLargeFileAsync(file));
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00011538 File Offset: 0x0000F738
		public StreamingFileDTO DownloadLargeTempFile(DownloadLargeFileMessageReq request)
		{
			return this.WrapServiceMethod<StreamingFileDTO>(() => this.Proxy.DownloadLargeTempFile(request));
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00011570 File Offset: 0x0000F770
		public async Task<StreamingFileDTO> DownloadLargeTempFileAsync(DownloadLargeFileMessageReq request)
		{
			return await this.WrapServiceMethod<Task<StreamingFileDTO>>(async () => await this.Proxy.DownloadLargeFileAsync(request));
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x000115BC File Offset: 0x0000F7BC
		public UploadLargeFileResp UploadLargeTempFile(StreamingFileDTO file)
		{
			return this.WrapServiceMethod<UploadLargeFileResp>(() => this.Proxy.UploadLargeTempFile(file));
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x000115F4 File Offset: 0x0000F7F4
		public async Task<UploadLargeFileResp> UploadLargeTempFileAsync(StreamingFileDTO file)
		{
			return await this.WrapServiceMethod<Task<UploadLargeFileResp>>(async () => await this.Proxy.UploadLargeTempFileAsync(file));
		}
	}
}
