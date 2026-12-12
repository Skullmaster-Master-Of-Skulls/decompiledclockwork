using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.Vets;
using TechnoPro.Common.Core.Mappers.Templates.Vets;
using TechnoPro.Common.Core.Vets;
using TechnoPro.Common.ICore.Vets;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Vets;

namespace TechnoPro.ClockWorkServer.Common.Services.Impl
{
	// Token: 0x020000A2 RID: 162
	public class VetsChapterServiceManager : IVetsChapter, IService
	{
		// Token: 0x060005E6 RID: 1510 RVA: 0x0001B500 File Offset: 0x00019700
		public async Task<GetChaptersResp> GetChaptersAsync(GetChaptersReq Request)
		{
			IVetsChapterManager vm = new VetsChapterManager(new OperationContext
			{
				WhoAmI = Request.WhoAmI
			});
			IList<VetsChapter> list = await vm.GetChaptersAsync();
			IList<VetsChapter> chapters = list;
			list = null;
			GetChaptersResp getChaptersResp = new GetChaptersResp();
			IList<VetsChapter> list2 = chapters;
			IList<VetsChapterDTO> list3;
			if (list2 == null)
			{
				list3 = null;
			}
			else
			{
				list3 = list2.Select<VetsChapter, VetsChapterDTO>((VetsChapter g) => g.ToDTO()).ToList<VetsChapterDTO>();
			}
			getChaptersResp.Chapters = list3;
			return getChaptersResp;
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0001B54C File Offset: 0x0001974C
		public GetChaptersResp GetChapters(GetChaptersReq Request)
		{
			IVetsChapterManager vetsChapterManager = new VetsChapterManager(new OperationContext
			{
				WhoAmI = Request.WhoAmI
			});
			IList<VetsChapter> chapters = vetsChapterManager.GetChapters();
			GetChaptersResp getChaptersResp = new GetChaptersResp();
			IList<VetsChapterDTO> list;
			if (chapters == null)
			{
				list = null;
			}
			else
			{
				list = chapters.Select<VetsChapter, VetsChapterDTO>((VetsChapter g) => g.ToDTO()).ToList<VetsChapterDTO>();
			}
			getChaptersResp.Chapters = list;
			return getChaptersResp;
		}
	}
}
