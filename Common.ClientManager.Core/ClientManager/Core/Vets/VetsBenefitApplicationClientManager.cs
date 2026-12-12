using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Client.ServiceFactory;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.Data;
using TechnoPro.ClockWorkServer.Contracts.DTO.Vets;
using TechnoPro.Common.ClientManager.ICore;
using TechnoPro.Common.ClientManager.ICore.Vets;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.Vets;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.ClientManager.Core.Vets
{
	// Token: 0x02000006 RID: 6
	public class VetsBenefitApplicationClientManager : IVetsBenefitApplicationClientManager, IWebService
	{
		// Token: 0x06000028 RID: 40 RVA: 0x00002A64 File Offset: 0x00000C64
		public async Task<VetsBenefitApplicationDTO> LoadBenefitApplicationByIdAsync(Guid BenefitApplicationId)
		{
			LoadBenefitApplicationByIdReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadBenefitApplicationByIdReq>();
			request.BenefitApplicationId = BenefitApplicationId;
			IVetsBenefitApplication item = ClientServiceFactory.GetClientInstance<IVetsBenefitApplication>();
			LoadBenefitApplicationByIdResp loadBenefitApplicationByIdResp = await item.LoadBenefitApplicationByIdAsync(request).ConfigureAwait(false);
			LoadBenefitApplicationByIdResp result = loadBenefitApplicationByIdResp;
			loadBenefitApplicationByIdResp = null;
			return result.Application;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002AB0 File Offset: 0x00000CB0
		public async Task<VetsBenefitApplicationDTO> LoadBenefitApplicationBaseAndSingleStepDataAsync(Guid BenefitApplicationId, eVetsBenefitApplicationStep? preferredStep)
		{
			LoadBenefitApplicationBaseAndSingleStepDataReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadBenefitApplicationBaseAndSingleStepDataReq>();
			request.BenefitApplicationId = BenefitApplicationId;
			request.PreferredStep = preferredStep;
			IVetsBenefitApplication item = ClientServiceFactory.GetClientInstance<IVetsBenefitApplication>();
			LoadBenefitApplicationBaseAndSingleStepDataResp loadBenefitApplicationBaseAndSingleStepDataResp = await item.LoadBenefitApplicationBaseAndSingleStepData(request).ConfigureAwait(false);
			LoadBenefitApplicationBaseAndSingleStepDataResp result = loadBenefitApplicationBaseAndSingleStepDataResp;
			loadBenefitApplicationBaseAndSingleStepDataResp = null;
			return result.Application;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002B04 File Offset: 0x00000D04
		public async Task SaveVetsChapterAsync(Guid benefitApplicationId, Guid chapterId)
		{
			SaveVetsChapterReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<SaveVetsChapterReq>();
			request.BenefitApplicationId = benefitApplicationId;
			request.ChapterId = chapterId;
			IVetsBenefitApplication item = ClientServiceFactory.GetClientInstance<IVetsBenefitApplication>();
			await item.SaveVetsChapterAsync(request).ConfigureAwait(false);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002B58 File Offset: 0x00000D58
		public async Task SaveVetsRegistrationDataAsync(Guid benefitApplicationId, bool completedRegistration, int personId, IList<CustomDataHolderCollectionDTO> data, params Guid[] dataInstanceIds)
		{
			SaveVetsRegistrationDataReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<SaveVetsRegistrationDataReq>();
			request.BenefitApplicationId = benefitApplicationId;
			request.CompletedRegistration = completedRegistration;
			request.PersonId = personId;
			request.Data = data;
			request.DataInstanceIds = dataInstanceIds;
			IVetsBenefitApplication item = ClientServiceFactory.GetClientInstance<IVetsBenefitApplication>();
			await item.SaveVetsRegistrationDataAsync(request).ConfigureAwait(false);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002BC4 File Offset: 0x00000DC4
		public async Task SaveVetsBenAppDataAsync(Guid benefitApplicationId, bool completedBenApp, int personId, int semesterId, IList<CustomDataHolderCollectionDTO> data, params Guid[] dataInstanceIds)
		{
			SaveVetsBenAppDataReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<SaveVetsBenAppDataReq>();
			request.BenefitApplicationId = benefitApplicationId;
			request.CompletedBenApp = completedBenApp;
			request.PersonId = personId;
			request.SemesterId = semesterId;
			request.Data = data;
			request.DataInstanceIds = dataInstanceIds;
			IVetsBenefitApplication item = ClientServiceFactory.GetClientInstance<IVetsBenefitApplication>();
			await item.SaveVetsBenAppDataAsync(request).ConfigureAwait(false);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002C38 File Offset: 0x00000E38
		public async Task SaveVetsStudentAgreeDataAsync(Guid benefitApplicationId, bool completedStudentAgree, int personId, int semesterId, IList<CustomDataHolderCollectionDTO> data, params Guid[] dataInstanceIds)
		{
			SaveVetsStudentAgreeDataReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<SaveVetsStudentAgreeDataReq>();
			request.BenefitApplicationId = benefitApplicationId;
			request.CompletedStudentAgree = completedStudentAgree;
			request.PersonId = personId;
			request.SemesterId = semesterId;
			request.Data = data;
			request.DataInstanceIds = dataInstanceIds;
			IVetsBenefitApplication item = ClientServiceFactory.GetClientInstance<IVetsBenefitApplication>();
			await item.SaveVetsStudentAgreeDataAsync(request).ConfigureAwait(false);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002CAC File Offset: 0x00000EAC
		public async Task<Guid?> CreateVetsBenefitApplicationAsync(int personId, int semesterId)
		{
			CreateVetsBenefitApplicationReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<CreateVetsBenefitApplicationReq>();
			request.PersonId = personId;
			request.SemesterId = semesterId;
			IVetsBenefitApplication item = ClientServiceFactory.GetClientInstance<IVetsBenefitApplication>();
			CreateVetsBenefitApplicationResp createVetsBenefitApplicationResp = await item.CreateVetsBenefitApplicationAsync(request).ConfigureAwait(false);
			CreateVetsBenefitApplicationResp result = createVetsBenefitApplicationResp;
			createVetsBenefitApplicationResp = null;
			return result.NewBenefitApplicationId;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002D00 File Offset: 0x00000F00
		public async Task<Guid?> CreateVetsBenefitApplicationCurrentSemesterAsync(int personId)
		{
			CreateVetsBenefitApplicationCurrentSemesterReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<CreateVetsBenefitApplicationCurrentSemesterReq>();
			request.PersonId = personId;
			IVetsBenefitApplication item = ClientServiceFactory.GetClientInstance<IVetsBenefitApplication>();
			CreateVetsBenefitApplicationCurrentSemesterResp createVetsBenefitApplicationCurrentSemesterResp = await item.CreateVetsBenefitApplicationCurrentSemesterAsync(request).ConfigureAwait(false);
			CreateVetsBenefitApplicationCurrentSemesterResp result = createVetsBenefitApplicationCurrentSemesterResp;
			createVetsBenefitApplicationCurrentSemesterResp = null;
			return result.NewBenefitApplicationId;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002D4C File Offset: 0x00000F4C
		public async Task<Guid?> CreateVetsBenefitApplicationNextSemesterAsync(int personId)
		{
			CreateVetsBenefitApplicationNextSemesterReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<CreateVetsBenefitApplicationNextSemesterReq>();
			request.PersonId = personId;
			IVetsBenefitApplication item = ClientServiceFactory.GetClientInstance<IVetsBenefitApplication>();
			CreateVetsBenefitApplicationNextSemesterResp createVetsBenefitApplicationNextSemesterResp = await item.CreateVetsBenefitApplicationNextSemesterAsync(request).ConfigureAwait(false);
			CreateVetsBenefitApplicationNextSemesterResp result = createVetsBenefitApplicationNextSemesterResp;
			createVetsBenefitApplicationNextSemesterResp = null;
			return result.NewBenefitApplicationId;
		}
	}
}
