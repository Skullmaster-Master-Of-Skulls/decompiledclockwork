using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.Vets;
using TechnoPro.Common.Public;

namespace TechnoPro.ClockWorkServer.Client.Services.Proxies
{
	// Token: 0x02000164 RID: 356
	internal class VetsBenefitApplicationClientBaseProxy : ClientBase<IVetsBenefitApplication>, IVetsBenefitApplication, IService
	{
		// Token: 0x06000DB4 RID: 3508 RVA: 0x00021F67 File Offset: 0x00020167
		public VetsBenefitApplicationClientBaseProxy(string endpoint)
			: base(endpoint)
		{
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x00021F72 File Offset: 0x00020172
		public VetsBenefitApplicationClientBaseProxy(Binding binding, EndpointAddress endpointAddress)
			: base(binding, endpointAddress)
		{
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x00021F80 File Offset: 0x00020180
		public async Task<LoadBenefitApplicationByIdResp> LoadBenefitApplicationByIdAsync(LoadBenefitApplicationByIdReq Request)
		{
			return await base.Channel.LoadBenefitApplicationByIdAsync(Request);
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x00021FCC File Offset: 0x000201CC
		public async Task<LoadBenefitApplicationBaseAndSingleStepDataResp> LoadBenefitApplicationBaseAndSingleStepData(LoadBenefitApplicationBaseAndSingleStepDataReq Request)
		{
			return await base.Channel.LoadBenefitApplicationBaseAndSingleStepData(Request);
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x00022018 File Offset: 0x00020218
		public async Task<SaveVetsChapterResp> SaveVetsChapterAsync(SaveVetsChapterReq Request)
		{
			return await base.Channel.SaveVetsChapterAsync(Request);
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x00022064 File Offset: 0x00020264
		public async Task<SaveVetsRegistrationDataResp> SaveVetsRegistrationDataAsync(SaveVetsRegistrationDataReq Request)
		{
			return await base.Channel.SaveVetsRegistrationDataAsync(Request);
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x000220B0 File Offset: 0x000202B0
		public async Task<SaveVetsBenAppDataResp> SaveVetsBenAppDataAsync(SaveVetsBenAppDataReq Request)
		{
			return await base.Channel.SaveVetsBenAppDataAsync(Request);
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x000220FC File Offset: 0x000202FC
		public async Task<SaveVetsStudentAgreeDataResp> SaveVetsStudentAgreeDataAsync(SaveVetsStudentAgreeDataReq Request)
		{
			return await base.Channel.SaveVetsStudentAgreeDataAsync(Request);
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x00022148 File Offset: 0x00020348
		public async Task<CreateVetsBenefitApplicationResp> CreateVetsBenefitApplicationAsync(CreateVetsBenefitApplicationReq Request)
		{
			return await base.Channel.CreateVetsBenefitApplicationAsync(Request);
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x00022194 File Offset: 0x00020394
		public async Task<CreateVetsBenefitApplicationCurrentSemesterResp> CreateVetsBenefitApplicationCurrentSemesterAsync(CreateVetsBenefitApplicationCurrentSemesterReq Request)
		{
			return await base.Channel.CreateVetsBenefitApplicationCurrentSemesterAsync(Request);
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x000221E0 File Offset: 0x000203E0
		public async Task<CreateVetsBenefitApplicationNextSemesterResp> CreateVetsBenefitApplicationNextSemesterAsync(CreateVetsBenefitApplicationNextSemesterReq Request)
		{
			return await base.Channel.CreateVetsBenefitApplicationNextSemesterAsync(Request);
		}
	}
}
