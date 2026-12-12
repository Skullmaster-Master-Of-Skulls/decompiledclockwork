using System;
using System.Linq;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Common.Services.Impl.Adapters;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.Data;
using TechnoPro.Common.Core.CustomForms;
using TechnoPro.Common.Core.Mappers.CustomForms.Data;
using TechnoPro.Common.Core.Mappers.CustomForms.Data.Context;
using TechnoPro.Common.ICore.CustomForms;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.CustomForms.Data;

namespace TechnoPro.ClockWorkServer.Common.Services.Impl
{
	// Token: 0x02000031 RID: 49
	public class CustomDataServiceManager : ICustomData, IService
	{
		// Token: 0x060001FE RID: 510 RVA: 0x00009E98 File Offset: 0x00008098
		public async Task<LoadCustomDataResp> LoadCustomDataAsync(LoadCustomDataReq Request)
		{
			ICustomDataManager cdm = new CustomDataManager(Request.GetOperationContext());
			CustomDataSet customDataSet = await cdm.LoadDataAsync(Request.Context.ToDomainObject(), Request.DataInstanceIds.ToArray<Guid>());
			CustomDataSet dataSet = customDataSet;
			customDataSet = null;
			LoadCustomDataResp loadCustomDataResp = new LoadCustomDataResp();
			CustomDataSet customDataSet2 = dataSet;
			loadCustomDataResp.DataSet = ((customDataSet2 != null) ? customDataSet2.ToDTO() : null);
			return loadCustomDataResp;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00009EE4 File Offset: 0x000080E4
		public LoadCustomDataResp LoadCustomData(LoadCustomDataReq Request)
		{
			ICustomDataManager customDataManager = new CustomDataManager(Request.GetOperationContext());
			CustomDataSet customDataSet = customDataManager.LoadData(Request.Context.ToDomainObject(), Request.DataInstanceIds.ToArray<Guid>());
			return new LoadCustomDataResp
			{
				DataSet = ((customDataSet != null) ? customDataSet.ToDTO() : null)
			};
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00009F38 File Offset: 0x00008138
		public async Task<SaveCustomFormsDataResp> SaveCustomFormsDataAsync(SaveCustomFormsDataReq Request)
		{
			ICustomDataManager cdm = new CustomDataManager(Request.GetOperationContext());
			await cdm.SaveCustomFormsDataAsync(Request.DataSet.ToDomainObject(), Request.DataInstanceIds.ToArray<Guid>());
			return new SaveCustomFormsDataResp();
		}
	}
}
