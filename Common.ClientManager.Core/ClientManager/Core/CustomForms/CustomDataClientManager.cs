using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Client.ServiceFactory;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.Data;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.Data.Context;
using TechnoPro.Common.ClientManager.ICore;
using TechnoPro.Common.ClientManager.ICore.CustomForms;
using TechnoPro.Common.Public;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.ClientManager.Core.CustomForms
{
	// Token: 0x0200006F RID: 111
	public class CustomDataClientManager : ICustomDataClientManager, IWebService
	{
		// Token: 0x06000410 RID: 1040 RVA: 0x00012450 File Offset: 0x00010650
		public async Task<CustomDataSetDTO> LoadDataAsync(CustomDataContextDTO context, IList<Guid> dataInstanceIds)
		{
			LoadCustomDataReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadCustomDataReq>();
			request.Context = context;
			request.DataInstanceIds = ((dataInstanceIds != null) ? dataInstanceIds.ToArray<Guid>() : null);
			LoadCustomDataResp loadCustomDataResp = await ClientServiceFactory.GetClientInstance<ICustomData>().LoadCustomDataAsync(request).ConfigureAwait(false);
			LoadCustomDataResp result = loadCustomDataResp;
			loadCustomDataResp = null;
			return result.DataSet;
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x000124A4 File Offset: 0x000106A4
		public CustomDataSetDTO LoadData(CustomDataContextDTO context, IList<Guid> dataInstanceIds)
		{
			LoadCustomDataReq loadCustomDataReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadCustomDataReq>();
			loadCustomDataReq.Context = context;
			loadCustomDataReq.DataInstanceIds = ((dataInstanceIds != null) ? dataInstanceIds.ToArray<Guid>() : null);
			return ClientServiceFactory.GetClientInstance<ICustomData>().LoadCustomData(loadCustomDataReq).DataSet;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x000124EC File Offset: 0x000106EC
		public async Task SaveCustomFormsDataAsync(CustomDataSetDTO dataSet, IList<Guid> dataInstanceIds)
		{
			SaveCustomFormsDataReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<SaveCustomFormsDataReq>();
			request.DataSet = dataSet;
			request.DataInstanceIds = dataInstanceIds;
			await ClientServiceFactory.GetClientInstance<ICustomData>().SaveCustomFormsDataAsync(request).ConfigureAwait(false);
		}
	}
}
