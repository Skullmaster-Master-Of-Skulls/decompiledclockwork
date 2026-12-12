using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.Vets;
using TechnoPro.Common.Public;

namespace TechnoPro.ClockWorkServer.Client.Services.Proxies
{
	// Token: 0x02000163 RID: 355
	public class VetsBenefitApplicationReusableClientProxy : WCFTokenBasedReusableClientProxy<IVetsBenefitApplication>, IVetsBenefitApplication, IService
	{
		// Token: 0x06000DA9 RID: 3497 RVA: 0x00021CA2 File Offset: 0x0001FEA2
		public VetsBenefitApplicationReusableClientProxy(string endpoint)
			: base(endpoint)
		{
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x00021CAD File Offset: 0x0001FEAD
		public VetsBenefitApplicationReusableClientProxy(Binding binding, EndpointAddress endpointAddress)
			: base(binding, endpointAddress)
		{
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x00021CBC File Offset: 0x0001FEBC
		public async Task<LoadBenefitApplicationByIdResp> LoadBenefitApplicationByIdAsync(LoadBenefitApplicationByIdReq Request)
		{
			return await this.WrapServiceMethod<Task<LoadBenefitApplicationByIdResp>>(async () => await this.Proxy.LoadBenefitApplicationByIdAsync(Request));
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x00021D08 File Offset: 0x0001FF08
		public async Task<LoadBenefitApplicationBaseAndSingleStepDataResp> LoadBenefitApplicationBaseAndSingleStepData(LoadBenefitApplicationBaseAndSingleStepDataReq Request)
		{
			return await this.WrapServiceMethod<Task<LoadBenefitApplicationBaseAndSingleStepDataResp>>(async () => await this.Proxy.LoadBenefitApplicationBaseAndSingleStepData(Request));
		}

		// Token: 0x06000DAD RID: 3501 RVA: 0x00021D54 File Offset: 0x0001FF54
		public async Task<SaveVetsChapterResp> SaveVetsChapterAsync(SaveVetsChapterReq Request)
		{
			return await this.WrapServiceMethod<Task<SaveVetsChapterResp>>(async () => await this.Proxy.SaveVetsChapterAsync(Request));
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x00021DA0 File Offset: 0x0001FFA0
		public async Task<SaveVetsRegistrationDataResp> SaveVetsRegistrationDataAsync(SaveVetsRegistrationDataReq Request)
		{
			return await this.WrapServiceMethod<Task<SaveVetsRegistrationDataResp>>(async () => await this.Proxy.SaveVetsRegistrationDataAsync(Request));
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x00021DEC File Offset: 0x0001FFEC
		public async Task<SaveVetsBenAppDataResp> SaveVetsBenAppDataAsync(SaveVetsBenAppDataReq Request)
		{
			return await this.WrapServiceMethod<Task<SaveVetsBenAppDataResp>>(async () => await this.Proxy.SaveVetsBenAppDataAsync(Request));
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x00021E38 File Offset: 0x00020038
		public async Task<SaveVetsStudentAgreeDataResp> SaveVetsStudentAgreeDataAsync(SaveVetsStudentAgreeDataReq Request)
		{
			return await this.WrapServiceMethod<Task<SaveVetsStudentAgreeDataResp>>(async () => await this.Proxy.SaveVetsStudentAgreeDataAsync(Request));
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x00021E84 File Offset: 0x00020084
		public async Task<CreateVetsBenefitApplicationResp> CreateVetsBenefitApplicationAsync(CreateVetsBenefitApplicationReq Request)
		{
			return await this.WrapServiceMethod<Task<CreateVetsBenefitApplicationResp>>(async () => await this.Proxy.CreateVetsBenefitApplicationAsync(Request));
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x00021ED0 File Offset: 0x000200D0
		public async Task<CreateVetsBenefitApplicationCurrentSemesterResp> CreateVetsBenefitApplicationCurrentSemesterAsync(CreateVetsBenefitApplicationCurrentSemesterReq Request)
		{
			return await this.WrapServiceMethod<Task<CreateVetsBenefitApplicationCurrentSemesterResp>>(async () => await this.Proxy.CreateVetsBenefitApplicationCurrentSemesterAsync(Request));
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x00021F1C File Offset: 0x0002011C
		public async Task<CreateVetsBenefitApplicationNextSemesterResp> CreateVetsBenefitApplicationNextSemesterAsync(CreateVetsBenefitApplicationNextSemesterReq Request)
		{
			return await this.WrapServiceMethod<Task<CreateVetsBenefitApplicationNextSemesterResp>>(async () => await this.Proxy.CreateVetsBenefitApplicationNextSemesterAsync(Request));
		}
	}
}
