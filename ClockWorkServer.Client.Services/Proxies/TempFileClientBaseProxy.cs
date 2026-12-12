using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.TempFiles;
using TechnoPro.Common.Public;

namespace TechnoPro.ClockWorkServer.Client.Services.Proxies
{
	// Token: 0x02000150 RID: 336
	internal class TempFileClientBaseProxy : ClientBase<ITempFile>, ITempFile, IService
	{
		// Token: 0x06000CD9 RID: 3289 RVA: 0x0001FF88 File Offset: 0x0001E188
		public TempFileClientBaseProxy(string endpoint)
			: base(endpoint)
		{
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x0001FF93 File Offset: 0x0001E193
		public TempFileClientBaseProxy(Binding binding, EndpointAddress endpointAddress)
			: base(binding, endpointAddress)
		{
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x0001FF9F File Offset: 0x0001E19F
		public void DeleteOldTempFiles(DeleteOldTempFilesReq Request)
		{
			base.Channel.DeleteOldTempFiles(Request);
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x0001FFB0 File Offset: 0x0001E1B0
		public AddNewTempFileResp AddNewTempFile(AddNewTempFileReq Request)
		{
			return base.Channel.AddNewTempFile(Request);
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x0001FFD0 File Offset: 0x0001E1D0
		public async Task<AddNewTempFileResp> AddNewTempFileAsync(AddNewTempFileReq Request)
		{
			return await base.Channel.AddNewTempFileAsync(Request);
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x0002001C File Offset: 0x0001E21C
		public DownloadTempFileResp DownloadTempFile(DownloadTempFileReq Request)
		{
			return base.Channel.DownloadTempFile(Request);
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x0002003C File Offset: 0x0001E23C
		public async Task<DownloadTempFileResp> DownloadTempFileAsync(DownloadTempFileReq Request)
		{
			return await base.Channel.DownloadTempFileAsync(Request);
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x00020087 File Offset: 0x0001E287
		public void DeleteTempFiles(DeleteTempFilesReq Request)
		{
			base.Channel.DeleteTempFiles(Request);
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x00020097 File Offset: 0x0001E297
		public void DeleteTempFile(DeleteTempFileReq Request)
		{
			base.Channel.DeleteTempFile(Request);
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x000200A8 File Offset: 0x0001E2A8
		public async Task DeleteTempFileAsync(DeleteTempFileReq Request)
		{
			await base.Channel.DeleteTempFileAsync(Request);
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x000200F4 File Offset: 0x0001E2F4
		public CopyTempFilesToInstructorExamUploadAndDeleteTempFileResp CopyTempFilesToInstructorExamUploadAndDeleteTempFile(CopyTempFilesToInstructorExamUploadAndDeleteTempFileReq Request)
		{
			return base.Channel.CopyTempFilesToInstructorExamUploadAndDeleteTempFile(Request);
		}
	}
}
