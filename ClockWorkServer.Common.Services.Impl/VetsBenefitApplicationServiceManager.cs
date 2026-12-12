using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.Data;
using TechnoPro.ClockWorkServer.Contracts.DTO.Vets;
using TechnoPro.Common.Core.Mappers.CustomForms.Data;
using TechnoPro.Common.Core.Mappers.Templates.Vets;
using TechnoPro.Common.Core.Vets;
using TechnoPro.Common.ICore.Vets;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.CustomForms.Data;
using TechnoPro.Common.Public.Entities.Vets;

namespace TechnoPro.ClockWorkServer.Common.Services.Impl
{
	// Token: 0x020000A1 RID: 161
	public class VetsBenefitApplicationServiceManager : IVetsBenefitApplication, IService
	{
		// Token: 0x060005DC RID: 1500 RVA: 0x0001B254 File Offset: 0x00019454
		public async Task<LoadBenefitApplicationByIdResp> LoadBenefitApplicationByIdAsync(LoadBenefitApplicationByIdReq Request)
		{
			IVetsBenefitApplicationManager vm = new VetsBenefitApplicationManager(new OperationContext
			{
				WhoAmI = Request.WhoAmI
			});
			VetsBenefitApplication vetsBenefitApplication = await vm.LoadBenefitApplicationByIdAsync(Request.BenefitApplicationId);
			VetsBenefitApplication app = vetsBenefitApplication;
			vetsBenefitApplication = null;
			LoadBenefitApplicationByIdResp loadBenefitApplicationByIdResp = new LoadBenefitApplicationByIdResp();
			VetsBenefitApplication vetsBenefitApplication2 = app;
			loadBenefitApplicationByIdResp.Application = ((vetsBenefitApplication2 != null) ? vetsBenefitApplication2.ToDTO() : null);
			return loadBenefitApplicationByIdResp;
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0001B2A0 File Offset: 0x000194A0
		public async Task<LoadBenefitApplicationBaseAndSingleStepDataResp> LoadBenefitApplicationBaseAndSingleStepData(LoadBenefitApplicationBaseAndSingleStepDataReq Request)
		{
			IVetsBenefitApplicationManager vm = new VetsBenefitApplicationManager(new OperationContext
			{
				WhoAmI = Request.WhoAmI
			});
			VetsBenefitApplication vetsBenefitApplication = await vm.LoadBenefitApplicationBaseAndSingleStepData(Request.BenefitApplicationId, Request.PreferredStep);
			VetsBenefitApplication app = vetsBenefitApplication;
			vetsBenefitApplication = null;
			LoadBenefitApplicationBaseAndSingleStepDataResp loadBenefitApplicationBaseAndSingleStepDataResp = new LoadBenefitApplicationBaseAndSingleStepDataResp();
			VetsBenefitApplication vetsBenefitApplication2 = app;
			loadBenefitApplicationBaseAndSingleStepDataResp.Application = ((vetsBenefitApplication2 != null) ? vetsBenefitApplication2.ToDTO() : null);
			return loadBenefitApplicationBaseAndSingleStepDataResp;
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x0001B2EC File Offset: 0x000194EC
		public async Task<SaveVetsChapterResp> SaveVetsChapterAsync(SaveVetsChapterReq Request)
		{
			IVetsBenefitApplicationManager vm = new VetsBenefitApplicationManager(new OperationContext
			{
				WhoAmI = Request.WhoAmI
			});
			await vm.SaveVetsChapterAsync(Request.BenefitApplicationId, Request.ChapterId);
			return new SaveVetsChapterResp();
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0001B338 File Offset: 0x00019538
		public async Task<SaveVetsRegistrationDataResp> SaveVetsRegistrationDataAsync(SaveVetsRegistrationDataReq Request)
		{
			IVetsBenefitApplicationManager vm = new VetsBenefitApplicationManager(new OperationContext
			{
				WhoAmI = Request.WhoAmI
			});
			IVetsBenefitApplicationManager vetsBenefitApplicationManager = vm;
			Guid benefitApplicationId = Request.BenefitApplicationId;
			bool completedRegistration = Request.CompletedRegistration;
			int personId = Request.PersonId;
			IList<CustomDataHolderCollectionDTO> data = Request.Data;
			IList<CustomDataHolderCollection> list;
			if (data == null)
			{
				list = null;
			}
			else
			{
				list = data.Select<CustomDataHolderCollectionDTO, CustomDataHolderCollection>((CustomDataHolderCollectionDTO g) => g.ToDomainObject()).ToList<CustomDataHolderCollection>();
			}
			await vetsBenefitApplicationManager.SaveVetsRegistrationDataAsync(benefitApplicationId, completedRegistration, personId, list, Request.DataInstanceIds);
			return new SaveVetsRegistrationDataResp();
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0001B384 File Offset: 0x00019584
		public async Task<SaveVetsBenAppDataResp> SaveVetsBenAppDataAsync(SaveVetsBenAppDataReq Request)
		{
			IVetsBenefitApplicationManager vm = new VetsBenefitApplicationManager(new OperationContext
			{
				WhoAmI = Request.WhoAmI
			});
			IVetsBenefitApplicationManager vetsBenefitApplicationManager = vm;
			Guid benefitApplicationId = Request.BenefitApplicationId;
			bool completedBenApp = Request.CompletedBenApp;
			int personId = Request.PersonId;
			int semesterId = Request.SemesterId;
			IList<CustomDataHolderCollectionDTO> data = Request.Data;
			IList<CustomDataHolderCollection> list;
			if (data == null)
			{
				list = null;
			}
			else
			{
				list = data.Select<CustomDataHolderCollectionDTO, CustomDataHolderCollection>((CustomDataHolderCollectionDTO g) => g.ToDomainObject()).ToList<CustomDataHolderCollection>();
			}
			await vetsBenefitApplicationManager.SaveVetsBenAppDataAsync(benefitApplicationId, completedBenApp, personId, semesterId, list, Request.DataInstanceIds);
			return new SaveVetsBenAppDataResp();
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0001B3D0 File Offset: 0x000195D0
		public async Task<SaveVetsStudentAgreeDataResp> SaveVetsStudentAgreeDataAsync(SaveVetsStudentAgreeDataReq Request)
		{
			IVetsBenefitApplicationManager vm = new VetsBenefitApplicationManager(new OperationContext
			{
				WhoAmI = Request.WhoAmI
			});
			IVetsBenefitApplicationManager vetsBenefitApplicationManager = vm;
			Guid benefitApplicationId = Request.BenefitApplicationId;
			bool completedStudentAgree = Request.CompletedStudentAgree;
			int personId = Request.PersonId;
			int semesterId = Request.SemesterId;
			IList<CustomDataHolderCollectionDTO> data = Request.Data;
			IList<CustomDataHolderCollection> list;
			if (data == null)
			{
				list = null;
			}
			else
			{
				list = data.Select<CustomDataHolderCollectionDTO, CustomDataHolderCollection>((CustomDataHolderCollectionDTO g) => g.ToDomainObject()).ToList<CustomDataHolderCollection>();
			}
			await vetsBenefitApplicationManager.SaveVetsStudentAgreeDataAsync(benefitApplicationId, completedStudentAgree, personId, semesterId, list, Request.DataInstanceIds);
			return new SaveVetsStudentAgreeDataResp();
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0001B41C File Offset: 0x0001961C
		public async Task<CreateVetsBenefitApplicationResp> CreateVetsBenefitApplicationAsync(CreateVetsBenefitApplicationReq Request)
		{
			IVetsBenefitApplicationManager vm = new VetsBenefitApplicationManager(new OperationContext
			{
				WhoAmI = Request.WhoAmI
			});
			Guid? guid = await vm.CreateVetsBenefitApplicationAsync(Request.PersonId, Request.SemesterId);
			Guid? id = guid;
			guid = null;
			return new CreateVetsBenefitApplicationResp
			{
				NewBenefitApplicationId = id
			};
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0001B468 File Offset: 0x00019668
		public async Task<CreateVetsBenefitApplicationCurrentSemesterResp> CreateVetsBenefitApplicationCurrentSemesterAsync(CreateVetsBenefitApplicationCurrentSemesterReq Request)
		{
			IVetsBenefitApplicationManager vm = new VetsBenefitApplicationManager(new OperationContext
			{
				WhoAmI = Request.WhoAmI
			});
			Guid? guid = await vm.CreateVetsBenefitApplicationCurrentSemesterAsync(Request.PersonId);
			Guid? id = guid;
			guid = null;
			return new CreateVetsBenefitApplicationCurrentSemesterResp
			{
				NewBenefitApplicationId = id
			};
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0001B4B4 File Offset: 0x000196B4
		public async Task<CreateVetsBenefitApplicationNextSemesterResp> CreateVetsBenefitApplicationNextSemesterAsync(CreateVetsBenefitApplicationNextSemesterReq Request)
		{
			IVetsBenefitApplicationManager vm = new VetsBenefitApplicationManager(new OperationContext
			{
				WhoAmI = Request.WhoAmI
			});
			Guid? guid = await vm.CreateVetsBenefitApplicationNextSemesterAsync(Request.PersonId);
			Guid? id = guid;
			guid = null;
			return new CreateVetsBenefitApplicationNextSemesterResp
			{
				NewBenefitApplicationId = id
			};
		}
	}
}
