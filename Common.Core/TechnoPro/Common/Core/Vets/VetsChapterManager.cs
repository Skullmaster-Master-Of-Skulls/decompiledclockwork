using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TechnoPro.Common.DAO.Impl.Vets;
using TechnoPro.Common.DAO.Vets;
using TechnoPro.Common.ICore.Vets;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Vets;

namespace TechnoPro.Common.Core.Vets
{
	// Token: 0x02000028 RID: 40
	public class VetsChapterManager : IVetsChapterManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000158 RID: 344 RVA: 0x000072F2 File Offset: 0x000054F2
		public VetsChapterManager(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00007304 File Offset: 0x00005504
		// (set) Token: 0x0600015A RID: 346 RVA: 0x0000730C File Offset: 0x0000550C
		public OperationContext OpContext { get; set; }

		// Token: 0x0600015B RID: 347 RVA: 0x00007318 File Offset: 0x00005518
		public async Task<IList<VetsChapter>> GetChaptersAsync()
		{
			IVetsChapterDAO dao = new VetsChapterDAO(this.OpContext);
			return await dao.GetChaptersAsync();
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000735C File Offset: 0x0000555C
		public IList<VetsChapter> GetChapters()
		{
			IVetsChapterDAO vetsChapterDAO = new VetsChapterDAO(this.OpContext);
			return vetsChapterDAO.GetChapters();
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00007380 File Offset: 0x00005580
		public async Task<bool> DeleteChapterAsync(Guid chapterId)
		{
			IVetsChapterDAO dao = new VetsChapterDAO(this.OpContext);
			return await dao.DeleteChapterAsync(chapterId);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x000073CC File Offset: 0x000055CC
		public async Task ChangeChapterDisabled(Guid ChapterId, bool newIsDisabled)
		{
			IVetsChapterDAO dao = new VetsChapterDAO(this.OpContext);
			await dao.ChangeChapterDisabled(ChapterId, newIsDisabled);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00007420 File Offset: 0x00005620
		public async Task UpdateChapterAsync(VetsChapter chapter)
		{
			IVetsChapterDAO dao = new VetsChapterDAO(this.OpContext);
			await dao.UpdateChapterAsync(chapter);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000746C File Offset: 0x0000566C
		public async Task<Guid> CreateChapterAsync(VetsChapter chapter)
		{
			IVetsChapterDAO dao = new VetsChapterDAO(this.OpContext);
			return await dao.CreateChapterAsync(chapter);
		}
	}
}
