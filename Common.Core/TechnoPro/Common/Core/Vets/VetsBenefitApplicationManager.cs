using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ClockWorkLogger;
using TechnoPro.Common.Core.Academic;
using TechnoPro.Common.Core.CustomForms;
using TechnoPro.Common.DAO.Impl.Vets;
using TechnoPro.Common.DAO.Vets;
using TechnoPro.Common.ICore.Academic;
using TechnoPro.Common.ICore.CustomForms;
using TechnoPro.Common.ICore.Vets;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Academic;
using TechnoPro.Common.Public.Entities.CustomForms.Data;
using TechnoPro.Common.Public.Entities.CustomForms.Data.Context;
using TechnoPro.Common.Public.Entities.Vets;

namespace TechnoPro.Common.Core.Vets
{
	// Token: 0x02000026 RID: 38
	public class VetsBenefitApplicationManager : IVetsBenefitApplicationManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x0600013C RID: 316 RVA: 0x00006C8F File Offset: 0x00004E8F
		public VetsBenefitApplicationManager(OperationContext operationContext)
		{
			this.OpContext = operationContext;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00006CA1 File Offset: 0x00004EA1
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00006CA9 File Offset: 0x00004EA9
		public OperationContext OpContext { get; set; }

		// Token: 0x0600013F RID: 319 RVA: 0x00006CB4 File Offset: 0x00004EB4
		private VetsBenefitApplicationRegistration LoadRegistrationStepData(VetsBenefitApplication baseApp)
		{
			return (baseApp != null) ? baseApp.Clone<VetsBenefitApplicationRegistration>() : null;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00006CD4 File Offset: 0x00004ED4
		private VetsBenefitApplicationChapter LoadChapterStepData(VetsBenefitApplication baseApp)
		{
			return (baseApp != null) ? baseApp.Clone<VetsBenefitApplicationChapter>() : null;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00006CF4 File Offset: 0x00004EF4
		private VetsBenefitApplicationBenApp LoadBenAppStepData(VetsBenefitApplication baseApp)
		{
			return (baseApp != null) ? baseApp.Clone<VetsBenefitApplicationBenApp>() : null;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00006D14 File Offset: 0x00004F14
		private VetsBenefitApplicationAgreement LoadAgreementStepData(VetsBenefitApplication baseApp)
		{
			return (baseApp != null) ? baseApp.Clone<VetsBenefitApplicationAgreement>() : null;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00006D34 File Offset: 0x00004F34
		private async Task<VetsBenefitApplicationStatus> LoadStatusStepData(VetsBenefitApplication baseApp, IVetsBenefitApplicationDAO dao)
		{
			VetsBenefitApplicationStatus item = ((baseApp != null) ? baseApp.Clone<VetsBenefitApplicationStatus>() : null);
			bool flag = item == null;
			VetsBenefitApplicationStatus vetsBenefitApplicationStatus;
			if (flag)
			{
				vetsBenefitApplicationStatus = null;
			}
			else
			{
				VetsBenefitApplicationStatus vetsBenefitApplicationStatus2 = await dao.LoadBenefitApplicationStatusByIdAsync(baseApp.Clone<VetsBenefitApplicationStatus>());
				vetsBenefitApplicationStatus = vetsBenefitApplicationStatus2;
			}
			return vetsBenefitApplicationStatus;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00006D88 File Offset: 0x00004F88
		private async Task UpdateBenefitApplicationStudentInfo(Guid BenefitApplicationId, bool? RegistrationCompleted, Guid? ChapterId, bool? BenAppCompleted, bool? StudentAgreeCompleted, eVetsBenefitApplicationStep? PreferredStep)
		{
			IVetsBenefitApplicationDAO dao = new VetsBenefitApplicationDAO(this.OpContext);
			await dao.UpdateBenefitApplicationStudentInfoAsync(BenefitApplicationId, RegistrationCompleted, ChapterId, BenAppCompleted, StudentAgreeCompleted, PreferredStep);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00006DFC File Offset: 0x00004FFC
		private static void AddHistoryItem(OperationContext opContext, Guid BenefitApplicationId, params eVetsBenefitApplicationModificationType[] modTypes)
		{
			IVetsBenefitApplicationDAO vetsBenefitApplicationDAO = new VetsBenefitApplicationDAO(opContext);
			vetsBenefitApplicationDAO.UpdateVetsBenefitApplicationModificationEntryAsync(BenefitApplicationId, modTypes);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00006E1C File Offset: 0x0000501C
		private static void SetVetsBenefitApplicationStatus(VetsBenefitApplication app)
		{
			bool flag = app == null;
			if (!flag)
			{
				bool flag2 = app.Chapter != null;
				bool benAppCompleted = app.BenAppCompleted;
				bool studentAgreed = app.StudentAgreed;
				bool registrationCompleted = app.RegistrationCompleted;
				bool flag3 = app.FinalStatus == eVetsRequestStatus.Approved || app.FinalStatus == eVetsRequestStatus.Denied;
				bool flag4 = flag3 || studentAgreed;
				if (flag4)
				{
					app.MinPageAllow = eVetsBenefitApplicationStep.Status;
					app.MaxPageAllow = eVetsBenefitApplicationStep.Status;
				}
				else
				{
					app.MinPageAllow = eVetsBenefitApplicationStep.Registration;
					bool flag5 = !registrationCompleted;
					if (flag5)
					{
						app.MaxPageAllow = eVetsBenefitApplicationStep.Registration;
					}
					else
					{
						bool flag6 = !flag2;
						if (flag6)
						{
							app.MaxPageAllow = eVetsBenefitApplicationStep.ChapterSelection;
						}
						else
						{
							bool flag7 = !benAppCompleted;
							if (flag7)
							{
								app.MaxPageAllow = eVetsBenefitApplicationStep.Application;
							}
							else
							{
								app.MaxPageAllow = eVetsBenefitApplicationStep.Agreement;
							}
						}
					}
				}
			}
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00006EDC File Offset: 0x000050DC
		private static eVetsBenefitApplicationStep GetActualStepToGoTo(eVetsBenefitApplicationStep? livePreferredStep, VetsBenefitApplication app)
		{
			bool flag = app == null;
			eVetsBenefitApplicationStep eVetsBenefitApplicationStep;
			if (flag)
			{
				eVetsBenefitApplicationStep = eVetsBenefitApplicationStep.Registration;
			}
			else
			{
				int minPageAllow = (int)app.MinPageAllow;
				int maxPageAllow = (int)app.MaxPageAllow;
				eVetsBenefitApplicationStep eVetsBenefitApplicationStep2 = livePreferredStep ?? ((eVetsBenefitApplicationStep)maxPageAllow);
				int num = (int)eVetsBenefitApplicationStep2;
				bool flag2 = num > maxPageAllow;
				if (flag2)
				{
					eVetsBenefitApplicationStep = (eVetsBenefitApplicationStep)maxPageAllow;
				}
				else
				{
					bool flag3 = num < minPageAllow;
					if (flag3)
					{
						eVetsBenefitApplicationStep = (eVetsBenefitApplicationStep)minPageAllow;
					}
					else
					{
						eVetsBenefitApplicationStep = (eVetsBenefitApplicationStep)num;
					}
				}
			}
			return eVetsBenefitApplicationStep;
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00006F48 File Offset: 0x00005148
		public async Task<VetsBenefitApplication> LoadBenefitApplicationByIdAsync(Guid BenefitApplicationId)
		{
			IVetsBenefitApplicationDAO dao = new VetsBenefitApplicationDAO(this.OpContext);
			VetsBenefitApplication vetsBenefitApplication = await dao.LoadBenefitApplicationByIdAsync(BenefitApplicationId);
			VetsBenefitApplication app = vetsBenefitApplication;
			vetsBenefitApplication = null;
			VetsBenefitApplicationManager.SetVetsBenefitApplicationStatus(app);
			return app;
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00006F94 File Offset: 0x00005194
		public async Task<VetsBenefitApplication> LoadBenefitApplicationBaseAndSingleStepData(Guid BenefitApplicationId, eVetsBenefitApplicationStep? preferredStep)
		{
			IVetsBenefitApplicationDAO dao = new VetsBenefitApplicationDAO(this.OpContext);
			VetsBenefitApplication vetsBenefitApplication = await dao.LoadBenefitApplicationByIdAsync(BenefitApplicationId);
			VetsBenefitApplication app = vetsBenefitApplication;
			vetsBenefitApplication = null;
			VetsBenefitApplication vetsBenefitApplication2;
			if (app == null)
			{
				vetsBenefitApplication2 = null;
			}
			else
			{
				VetsBenefitApplicationManager.SetVetsBenefitApplicationStatus(app);
				switch (VetsBenefitApplicationManager.GetActualStepToGoTo(preferredStep, app))
				{
				case eVetsBenefitApplicationStep.Registration:
					vetsBenefitApplication2 = this.LoadRegistrationStepData(app);
					break;
				case eVetsBenefitApplicationStep.ChapterSelection:
					vetsBenefitApplication2 = this.LoadChapterStepData(app);
					break;
				case eVetsBenefitApplicationStep.Application:
					vetsBenefitApplication2 = this.LoadBenAppStepData(app);
					break;
				case eVetsBenefitApplicationStep.Agreement:
					vetsBenefitApplication2 = this.LoadAgreementStepData(app);
					break;
				case eVetsBenefitApplicationStep.Status:
				{
					VetsBenefitApplicationStatus vetsBenefitApplicationStatus = await this.LoadStatusStepData(app, dao);
					vetsBenefitApplication2 = vetsBenefitApplicationStatus;
					break;
				}
				default:
					vetsBenefitApplication2 = app;
					break;
				}
			}
			return vetsBenefitApplication2;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00006FE8 File Offset: 0x000051E8
		public async Task SaveVetsChapterAsync(Guid BenefitApplicationId, Guid ChapterId)
		{
			await this.UpdateBenefitApplicationStudentInfo(BenefitApplicationId, null, new Guid?(ChapterId), null, null, null);
			VetsBenefitApplicationManager.AddHistoryItem(this.OpContext, BenefitApplicationId, new eVetsBenefitApplicationModificationType[] { eVetsBenefitApplicationModificationType.UpdatedChapter });
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000703C File Offset: 0x0000523C
		public async Task SaveVetsRegistrationDataAsync(Guid BenefitApplicationId, bool completedRegistration, int PersonId, IList<CustomDataHolderCollection> Data, params Guid[] dataInstanceIds)
		{
			CustomDataPerStudentContext customDataContext = new CustomDataPerStudentContext
			{
				PersonId = PersonId
			};
			CustomDataSet customDataSet = new CustomDataSet
			{
				Context = customDataContext,
				Data = Data
			};
			ICustomDataManager cdm = new CustomDataManager(this.OpContext);
			await cdm.SaveCustomFormsDataAsync(customDataSet, dataInstanceIds);
			if (completedRegistration)
			{
				await this.UpdateBenefitApplicationStudentInfo(BenefitApplicationId, new bool?(true), null, null, null, null);
			}
			VetsBenefitApplicationManager.AddHistoryItem(this.OpContext, BenefitApplicationId, new eVetsBenefitApplicationModificationType[] { eVetsBenefitApplicationModificationType.UpdatedRegistrationCompleted });
		}

		// Token: 0x0600014C RID: 332 RVA: 0x000070A8 File Offset: 0x000052A8
		public async Task SaveVetsBenAppDataAsync(Guid BenefitApplicationId, bool completedBenApp, int PersonId, int SemesterId, IList<CustomDataHolderCollection> Data, params Guid[] dataInstanceIds)
		{
			CustomDataPerSemesterContext customDataContext = new CustomDataPerSemesterContext
			{
				PersonId = PersonId,
				SemesterId = SemesterId
			};
			CustomDataSet customDataSet = new CustomDataSet
			{
				Context = customDataContext,
				Data = Data
			};
			ICustomDataManager cdm = new CustomDataManager(this.OpContext);
			await cdm.SaveCustomFormsDataAsync(customDataSet, dataInstanceIds);
			if (completedBenApp)
			{
				await this.UpdateBenefitApplicationStudentInfo(BenefitApplicationId, null, null, new bool?(true), null, null);
			}
			VetsBenefitApplicationManager.AddHistoryItem(this.OpContext, BenefitApplicationId, new eVetsBenefitApplicationModificationType[] { eVetsBenefitApplicationModificationType.UpdatedBenAppCompleted });
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000711C File Offset: 0x0000531C
		public async Task SaveVetsStudentAgreeDataAsync(Guid BenefitApplicationId, bool completedStudentAgree, int PersonId, int SemesterId, IList<CustomDataHolderCollection> Data, params Guid[] dataInstanceIds)
		{
			CustomDataPerSemesterContext customDataContext = new CustomDataPerSemesterContext
			{
				PersonId = PersonId,
				SemesterId = SemesterId
			};
			CustomDataSet customDataSet = new CustomDataSet
			{
				Context = customDataContext,
				Data = Data
			};
			ICustomDataManager cdm = new CustomDataManager(this.OpContext);
			await cdm.SaveCustomFormsDataAsync(customDataSet, dataInstanceIds);
			if (completedStudentAgree)
			{
				await this.UpdateBenefitApplicationStudentInfo(BenefitApplicationId, null, null, null, new bool?(true), null);
			}
			VetsBenefitApplicationManager.AddHistoryItem(this.OpContext, BenefitApplicationId, new eVetsBenefitApplicationModificationType[] { eVetsBenefitApplicationModificationType.UpdatedStudentAgreeCompleted });
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00007190 File Offset: 0x00005390
		public async Task<Guid?> CreateVetsBenefitApplicationAsync(int PersonId, int SemesterId)
		{
			bool flag = PersonId < 1;
			Guid? guid;
			if (flag)
			{
				CWLogger.Logger.Error("VetsBenefitApplicationManager:CreateVetsBenefitApplicationAsync:PersonId<0, can't create vets ben app");
				guid = null;
			}
			else
			{
				IVetsBenefitApplicationDAO dao = new VetsBenefitApplicationDAO(this.OpContext);
				Guid? guid2 = await dao.CreateVetsBenefitApplicationAsync(PersonId, SemesterId);
				guid = guid2;
			}
			return guid;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x000071E4 File Offset: 0x000053E4
		public async Task<VetsStudentCardInfo> LoadStudentVeteranCardInfoAsync(int PersonId)
		{
			IVetsBenefitApplicationDAO dao = new VetsBenefitApplicationDAO(this.OpContext);
			return await dao.LoadStudentVeteranCardInfoAsync(PersonId);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00007230 File Offset: 0x00005430
		public async Task<Guid?> CreateVetsBenefitApplicationCurrentSemesterAsync(int PersonId)
		{
			ISemesterManager sm = new SemesterManager(this.OpContext);
			Semester currentSemester = sm.LoadCurrentSemester();
			bool flag = currentSemester == null;
			Guid? guid;
			if (flag)
			{
				CWLogger.Logger.Error("VetsBenefitApplicationManager:CreateVetsBenefitApplicationCurrentSemesterAsync:Current semester is null, can't create vets ben app:PersonId={0}", PersonId.ToString());
				guid = null;
			}
			else
			{
				Guid? guid2 = await this.CreateVetsBenefitApplicationAsync(PersonId, currentSemester.SemesterId);
				guid = guid2;
			}
			return guid;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000727C File Offset: 0x0000547C
		public async Task<Guid?> CreateVetsBenefitApplicationNextSemesterAsync(int PersonId)
		{
			ISemesterManager sm = new SemesterManager(this.OpContext);
			Semester nextSemester = sm.LoadNextSemester();
			bool flag = nextSemester == null;
			Guid? guid;
			if (flag)
			{
				CWLogger.Logger.Error("VetsBenefitApplicationManager:CreateVetsBenefitApplicationNextSemesterAsync:Next semester is null, can't create vets ben app:PersonId={0}", PersonId.ToString());
				guid = null;
			}
			else
			{
				Guid? guid2 = await this.CreateVetsBenefitApplicationAsync(PersonId, nextSemester.SemesterId);
				guid = guid2;
			}
			return guid;
		}
	}
}
