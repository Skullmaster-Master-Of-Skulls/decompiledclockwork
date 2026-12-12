using System;
using System.Threading.Tasks;
using TechnoPro.Common.DAO.CustomForms;
using TechnoPro.Common.DAO.Impl.CustomForms;
using TechnoPro.Common.ICore.CustomForms;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.CustomForms.Field;

namespace TechnoPro.Common.Core.CustomForms
{
	// Token: 0x02000115 RID: 277
	public class CustomFieldManager : ICustomFieldManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000BA8 RID: 2984 RVA: 0x00052EE2 File Offset: 0x000510E2
		public CustomFieldManager(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x00052EF4 File Offset: 0x000510F4
		// (set) Token: 0x06000BAA RID: 2986 RVA: 0x00052EFC File Offset: 0x000510FC
		public OperationContext OpContext { get; set; }

		// Token: 0x06000BAB RID: 2987 RVA: 0x00052F08 File Offset: 0x00051108
		public async Task<Guid> CreateDataInstanceAsync(CustomDataInstance dataInstance)
		{
			ICustomFieldDAO dao = new CustomFieldDAO(this.OpContext);
			return await dao.CreateDataInstanceAsync(dataInstance);
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x00052F54 File Offset: 0x00051154
		public async Task DeleteDataInstanceAsync(Guid dataInstanceId)
		{
			ICustomFieldDAO dao = new CustomFieldDAO(this.OpContext);
			await dao.DeleteDataInstanceAsync(dataInstanceId);
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x00052FA0 File Offset: 0x000511A0
		public async Task UpdateDataInstanceAsync(CustomDataInstance dataInstance)
		{
			ICustomFieldDAO dao = new CustomFieldDAO(this.OpContext);
			await dao.UpdateDataInstanceAsync(dataInstance);
		}
	}
}
