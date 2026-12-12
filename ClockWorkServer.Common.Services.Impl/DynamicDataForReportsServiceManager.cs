using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Common.Services.Impl.Adapters;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.DynamicForms;
using TechnoPro.ClockWorkServer.Contracts.DTO.DynamicForms.DynamicDataForReports.StudentReportInfo;
using TechnoPro.Common.Core.DynamicForms;
using TechnoPro.Common.Core.Mappers.DynamicForms.DynamicDataForReports.StudentReportInfo;
using TechnoPro.Common.ICore.DynamicForms;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.DynamicForms;
using TechnoPro.Common.Public.Entities.DynamicForms.DynamicDataForReports.StudentReportInfo;

namespace TechnoPro.ClockWorkServer.Common.Services.Impl
{
	// Token: 0x0200003C RID: 60
	public class DynamicDataForReportsServiceManager : IDynamicDataForReports, IService
	{
		// Token: 0x06000248 RID: 584 RVA: 0x0000B6BC File Offset: 0x000098BC
		public CrossReferenceDataIntoSingleTableResp CrossReferenceDataIntoSingleTable(CrossReferenceDataIntoSingleTableReq Request)
		{
			IDynamicDataForReportsManager dynamicDataForReportsManager = new DynamicDataForReportsManager(Request.GetOperationContext());
			DataTable dataTable = dynamicDataForReportsManager.CrossReferenceDataIntoSingleTable(Request.TableWithData, Request.ControlIds);
			return new CrossReferenceDataIntoSingleTableResp
			{
				Table = dataTable
			};
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000B6FC File Offset: 0x000098FC
		public CrossReferencePerStudentDataResp CrossReferencePerStudentData(CrossReferencePerStudentDataReq Request)
		{
			IDynamicDataForReportsManager dynamicDataForReportsManager = new DynamicDataForReportsManager(Request.GetOperationContext());
			DataTable dataTable = dynamicDataForReportsManager.CrossReferencePerStudentData(Request.TableWithData, Request.ControlIds);
			return new CrossReferencePerStudentDataResp
			{
				Table = dataTable
			};
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000B73C File Offset: 0x0000993C
		public CrossReferencePerAppointmentDataResp CrossReferencePerAppointmentData(CrossReferencePerAppointmentDataReq Request)
		{
			IDynamicDataForReportsManager dynamicDataForReportsManager = new DynamicDataForReportsManager(Request.GetOperationContext());
			DataTable dataTable = dynamicDataForReportsManager.CrossReferencePerAppointmentData(Request.TableWithData, Request.ControlIds);
			return new CrossReferencePerAppointmentDataResp
			{
				Table = dataTable
			};
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000B77C File Offset: 0x0000997C
		public CrossReferenceAccommodationDataTemplateOnlyResp CrossReferenceAccommodationDataTemplateOnly(CrossReferenceAccommodationDataTemplateOnlyReq Request)
		{
			IDynamicDataForReportsManager dynamicDataForReportsManager = new DynamicDataForReportsManager(Request.GetOperationContext());
			DataTable dataTable = dynamicDataForReportsManager.CrossReferenceAccommodationDataTemplateOnly(Request.TableWithData, Request.ControlIds);
			return new CrossReferenceAccommodationDataTemplateOnlyResp
			{
				Table = dataTable
			};
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000B7BC File Offset: 0x000099BC
		public CrossReferenceAccommodationDataTemplateOrCourseSpecificResp CrossReferenceAccommodationDataTemplateOrCourseSpecific(CrossReferenceAccommodationDataTemplateOrCourseSpecificReq Request)
		{
			IDynamicDataForReportsManager dynamicDataForReportsManager = new DynamicDataForReportsManager(Request.GetOperationContext());
			DataTable dataTable = dynamicDataForReportsManager.CrossReferenceAccommodationDataTemplateOrCourseSpecific(Request.TableWithData, Request.ControlIds);
			return new CrossReferenceAccommodationDataTemplateOrCourseSpecificResp
			{
				Table = dataTable
			};
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000B7FC File Offset: 0x000099FC
		public LoadStudentReportInfoResp LoadStudentReportInfo(LoadStudentReportInfoReq Request)
		{
			eDynamicStudentReportInfoType[] typesToLoad = Request.TypesToLoad;
			IDynamicDataForReportsManager dynamicDataForReportsManager = new DynamicDataForReportsManager(Request.GetOperationContext());
			IList<StudentInfoItemBase>[] array = dynamicDataForReportsManager.LoadStudentReportInfo(Request.StudentPersonIds, Request.TypesToLoad, Request.ControlIds);
			LoadStudentReportInfoResp loadStudentReportInfoResp = new LoadStudentReportInfoResp();
			List<StudentInfoItemBaseDTO>[] array2;
			if (array == null)
			{
				array2 = null;
			}
			else
			{
				array2 = array.Select<IList<StudentInfoItemBase>, List<StudentInfoItemBaseDTO>>((IList<StudentInfoItemBase> g) => g.Select<StudentInfoItemBase, StudentInfoItemBaseDTO>((StudentInfoItemBase h) => h.ToDTO()).ToList<StudentInfoItemBaseDTO>()).ToArray<List<StudentInfoItemBaseDTO>>();
			}
			loadStudentReportInfoResp.Items = array2;
			return loadStudentReportInfoResp;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000B878 File Offset: 0x00009A78
		public async Task<LoadStudentReportInfoResp> LoadStudentReportInfoAsync(LoadStudentReportInfoReq Request)
		{
			IDynamicDataForReportsManager df = new DynamicDataForReportsManager(Request.GetOperationContext());
			IList<StudentInfoItemBase>[] array = await df.LoadStudentReportInfoAsync(Request.StudentPersonIds, Request.TypesToLoad, Request.ControlIds);
			IList<StudentInfoItemBase>[] items = array;
			array = null;
			LoadStudentReportInfoResp loadStudentReportInfoResp = new LoadStudentReportInfoResp();
			IList<StudentInfoItemBase>[] array2 = items;
			List<StudentInfoItemBaseDTO>[] array3;
			if (array2 == null)
			{
				array3 = null;
			}
			else
			{
				array3 = array2.Select<IList<StudentInfoItemBase>, List<StudentInfoItemBaseDTO>>((IList<StudentInfoItemBase> g) => g.Select<StudentInfoItemBase, StudentInfoItemBaseDTO>((StudentInfoItemBase h) => h.ToDTO()).ToList<StudentInfoItemBaseDTO>()).ToArray<List<StudentInfoItemBaseDTO>>();
			}
			loadStudentReportInfoResp.Items = array3;
			return loadStudentReportInfoResp;
		}
	}
}
