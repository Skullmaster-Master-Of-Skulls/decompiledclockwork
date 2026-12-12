using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Client.ServiceFactory;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.Vets;
using TechnoPro.Common.ClientManager.ICore;
using TechnoPro.Common.ClientManager.ICore.Vets;
using TechnoPro.Common.Public;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.ClientManager.Core.Vets
{
	// Token: 0x02000007 RID: 7
	public class VetsChapterClientManager : IVetsChapterClientManager, IWebService
	{
		// Token: 0x06000032 RID: 50 RVA: 0x00002D98 File Offset: 0x00000F98
		public async Task<IList<VetsChapterDTO>> GetChaptersAsync()
		{
			GetChaptersReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<GetChaptersReq>();
			IVetsChapter item = ClientServiceFactory.GetClientInstance<IVetsChapter>();
			GetChaptersResp getChaptersResp = await item.GetChaptersAsync(request).ConfigureAwait(false);
			GetChaptersResp result = getChaptersResp;
			getChaptersResp = null;
			return result.Chapters;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002DDC File Offset: 0x00000FDC
		public IList<VetsChapterDTO> GetChapters()
		{
			GetChaptersReq getChaptersReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<GetChaptersReq>();
			IVetsChapter clientInstance = ClientServiceFactory.GetClientInstance<IVetsChapter>();
			return clientInstance.GetChapters(getChaptersReq).Chapters;
		}
	}
}
