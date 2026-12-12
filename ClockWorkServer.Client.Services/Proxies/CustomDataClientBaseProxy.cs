using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.Data;
using TechnoPro.Common.Public;

namespace TechnoPro.ClockWorkServer.Client.Services.Proxies
{
	// Token: 0x0200006E RID: 110
	internal class CustomDataClientBaseProxy : ClientBase<ICustomData>, ICustomData, IService
	{
		// Token: 0x060004BD RID: 1213 RVA: 0x0000D48F File Offset: 0x0000B68F
		public CustomDataClientBaseProxy(string endpoint)
			: base(endpoint)
		{
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0000D49A File Offset: 0x0000B69A
		public CustomDataClientBaseProxy(Binding binding, EndpointAddress endpointAddress)
			: base(binding, endpointAddress)
		{
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0000D4A8 File Offset: 0x0000B6A8
		public async Task<LoadCustomDataResp> LoadCustomDataAsync(LoadCustomDataReq Request)
		{
			return await base.Channel.LoadCustomDataAsync(Request);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0000D4F4 File Offset: 0x0000B6F4
		public LoadCustomDataResp LoadCustomData(LoadCustomDataReq Request)
		{
			return base.Channel.LoadCustomData(Request);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0000D514 File Offset: 0x0000B714
		public async Task<SaveCustomFormsDataResp> SaveCustomFormsDataAsync(SaveCustomFormsDataReq Request)
		{
			return await base.Channel.SaveCustomFormsDataAsync(Request);
		}
	}
}
