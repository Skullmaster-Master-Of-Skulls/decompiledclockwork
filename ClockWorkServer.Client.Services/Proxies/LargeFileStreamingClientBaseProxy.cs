using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.FileStorage;
using TechnoPro.Common.Public;

namespace TechnoPro.ClockWorkServer.Client.Services.Proxies
{
	// Token: 0x020000A0 RID: 160
	internal class LargeFileStreamingClientBaseProxy : ClientBase<ILargeFileStreaming>, ILargeFileStreaming, IService
	{
		// Token: 0x0600066B RID: 1643 RVA: 0x0001163F File Offset: 0x0000F83F
		public LargeFileStreamingClientBaseProxy(string endpoint)
			: base(endpoint)
		{
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0001164A File Offset: 0x0000F84A
		public LargeFileStreamingClientBaseProxy(Binding binding, EndpointAddress endpointAddress)
			: base(binding, endpointAddress)
		{
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00011658 File Offset: 0x0000F858
		public StreamingFileDTO DownloadLargeFile(DownloadLargeFileMessageReq request)
		{
			return base.Channel.DownloadLargeFile(request);
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x00011678 File Offset: 0x0000F878
		public async Task<StreamingFileDTO> DownloadLargeFileAsync(DownloadLargeFileMessageReq request)
		{
			return await base.Channel.DownloadLargeFileAsync(request);
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x000116C4 File Offset: 0x0000F8C4
		public UploadLargeFileResp UploadLargeFile(StreamingFileDTO file)
		{
			return base.Channel.UploadLargeFile(file);
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x000116E4 File Offset: 0x0000F8E4
		public async Task<UploadLargeFileResp> UploadLargeFileAsync(StreamingFileDTO file)
		{
			return await base.Channel.UploadLargeFileAsync(file);
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00011730 File Offset: 0x0000F930
		public StreamingFileDTO DownloadLargeTempFile(DownloadLargeFileMessageReq request)
		{
			return base.Channel.DownloadLargeTempFile(request);
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x00011750 File Offset: 0x0000F950
		public async Task<StreamingFileDTO> DownloadLargeTempFileAsync(DownloadLargeFileMessageReq request)
		{
			return await base.Channel.DownloadLargeTempFileAsync(request);
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0001179C File Offset: 0x0000F99C
		public UploadLargeFileResp UploadLargeTempFile(StreamingFileDTO file)
		{
			return base.Channel.UploadLargeTempFile(file);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x000117BC File Offset: 0x0000F9BC
		public async Task<UploadLargeFileResp> UploadLargeTempFileAsync(StreamingFileDTO file)
		{
			return await base.Channel.UploadLargeTempFileAsync(file);
		}
	}
}
