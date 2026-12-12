using System;
using System.Collections.Generic;
using System.Linq;
using TechnoPro.ClockWorkServer.Common.Services.Impl.Adapters;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.DataMigration;
using TechnoPro.Common.Core.DataMigration;
using TechnoPro.Common.Core.Mappers.DataMigration;
using TechnoPro.Common.ICore.DataMigration;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.DataMigration;
using TechnoPro.Common.Public.Entities.DataMigration.Results;

namespace TechnoPro.ClockWorkServer.Common.Services.Impl
{
	// Token: 0x02000035 RID: 53
	public class DataMigrationServiceManager : IDataMigration, IService
	{
		// Token: 0x06000218 RID: 536 RVA: 0x0000A534 File Offset: 0x00008734
		public CreateStudentsResp CreateStudents(CreateStudentsReq Request)
		{
			IDataMigrationManager dataMigrationManager = new DataMigrationManager(Request.GetOperationContext());
			IDataMigrationManager dataMigrationManager2 = dataMigrationManager;
			bool previewMode = Request.PreviewMode;
			IList<MigrationStudent> list;
			if (Request.MigrationStudents != null)
			{
				list = Request.MigrationStudents.Select<MigrationStudentDTO, MigrationStudent>((MigrationStudentDTO g) => g.ToDomainObject()).ToList<MigrationStudent>();
			}
			else
			{
				list = null;
			}
			IList<MigrationCreateStudentResult> list2 = dataMigrationManager2.CreateStudents(previewMode, list);
			CreateStudentsResp createStudentsResp = new CreateStudentsResp();
			IList<MigrationCreateStudentResultDTO> list3;
			if (list2 != null)
			{
				list3 = list2.Select<MigrationCreateStudentResult, MigrationCreateStudentResultDTO>((MigrationCreateStudentResult g) => g.ToDTO()).ToList<MigrationCreateStudentResultDTO>();
			}
			else
			{
				list3 = null;
			}
			createStudentsResp.Results = list3;
			return createStudentsResp;
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000A5D8 File Offset: 0x000087D8
		public MigrateStudentDataResp MigrateStudentData(MigrateStudentDataReq Request)
		{
			IDataMigrationManager dataMigrationManager = new DataMigrationManager(Request.GetOperationContext());
			IDataMigrationManager dataMigrationManager2 = dataMigrationManager;
			bool previewMode = Request.PreviewMode;
			IList<MigrationMapperDataItem> list;
			if (Request.DataMappers != null)
			{
				list = Request.DataMappers.Select<MigrationMapperDataItemDTO, MigrationMapperDataItem>((MigrationMapperDataItemDTO g) => g.ToDomainObject()).ToList<MigrationMapperDataItem>();
			}
			else
			{
				list = null;
			}
			IList<MigrationStudentWithData> list2;
			if (Request.StudentsWithPerStudentData != null)
			{
				list2 = Request.StudentsWithPerStudentData.Select<MigrationStudentWithDataDTO, MigrationStudentWithData>((MigrationStudentWithDataDTO h) => h.ToDomainObject()).ToList<MigrationStudentWithData>();
			}
			else
			{
				list2 = null;
			}
			IList<MigrationDataItemResult> list3 = dataMigrationManager2.MigrateStudentData(previewMode, list, list2, Request.ClearExistingDataWhenMigrationDataIsEmpty);
			MigrateStudentDataResp migrateStudentDataResp = new MigrateStudentDataResp();
			IList<MigrationDataItemResultDTO> list4;
			if (list3 != null)
			{
				list4 = list3.Select<MigrationDataItemResult, MigrationDataItemResultDTO>((MigrationDataItemResult g) => g.ToDTO()).ToList<MigrationDataItemResultDTO>();
			}
			else
			{
				list4 = null;
			}
			migrateStudentDataResp.Results = list4;
			return migrateStudentDataResp;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000A6BC File Offset: 0x000088BC
		public MigrateStudentPerDateDataResp MigrateStudentPerDateData(MigrateStudentPerDateDataReq Request)
		{
			IDataMigrationManager dataMigrationManager = new DataMigrationManager(Request.GetOperationContext());
			IDataMigrationManager dataMigrationManager2 = dataMigrationManager;
			bool previewMode = Request.PreviewMode;
			int perDateScreenNum = Request.PerDateScreenNum;
			string titleKeyName = Request.TitleKeyName;
			IList<MigrationMapperDataItem> list;
			if (Request.DataMappers != null)
			{
				list = Request.DataMappers.Select<MigrationMapperDataItemDTO, MigrationMapperDataItem>((MigrationMapperDataItemDTO g) => g.ToDomainObject()).ToList<MigrationMapperDataItem>();
			}
			else
			{
				list = null;
			}
			IList<MigrationStudentWithPerDateData> list2;
			if (Request.StudentsWithPerDateData != null)
			{
				list2 = Request.StudentsWithPerDateData.Select<MigrationStudentWithPerDateDataDTO, MigrationStudentWithPerDateData>((MigrationStudentWithPerDateDataDTO h) => h.ToDomainObject()).ToList<MigrationStudentWithPerDateData>();
			}
			else
			{
				list2 = null;
			}
			IList<MigrationDataItemResult> list3 = dataMigrationManager2.MigrateStudentPerDateData(previewMode, perDateScreenNum, titleKeyName, list, list2, Request.ClearExistingDataWhenMigrationDataIsEmpty);
			MigrateStudentPerDateDataResp migrateStudentPerDateDataResp = new MigrateStudentPerDateDataResp();
			IList<MigrationDataItemResultDTO> list4;
			if (list3 != null)
			{
				list4 = list3.Select<MigrationDataItemResult, MigrationDataItemResultDTO>((MigrationDataItemResult g) => g.ToDTO()).ToList<MigrationDataItemResultDTO>();
			}
			else
			{
				list4 = null;
			}
			migrateStudentPerDateDataResp.Results = list4;
			return migrateStudentPerDateDataResp;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000A7AC File Offset: 0x000089AC
		public MigrateAppointmentsResp MigrateAppointments(MigrateAppointmentsReq Request)
		{
			IDataMigrationManager dataMigrationManager = new DataMigrationManager(Request.GetOperationContext());
			IDataMigrationManager dataMigrationManager2 = dataMigrationManager;
			bool previewMode = Request.PreviewMode;
			IList<MigrationMapperDataItem> list;
			if (Request.DataMappers != null)
			{
				list = Request.DataMappers.Select<MigrationMapperDataItemDTO, MigrationMapperDataItem>((MigrationMapperDataItemDTO g) => g.ToDomainObject()).ToList<MigrationMapperDataItem>();
			}
			else
			{
				list = null;
			}
			IList<MigrationAppointment> list2;
			if (Request.AppointmentsWithPerAppData != null)
			{
				list2 = Request.AppointmentsWithPerAppData.Select<MigrationAppointmentDTO, MigrationAppointment>((MigrationAppointmentDTO h) => h.ToDomainObject()).ToList<MigrationAppointment>();
			}
			else
			{
				list2 = null;
			}
			IList<MigrationAppointmentItemResult> list3 = dataMigrationManager2.MigrateAppointments(previewMode, list, list2, Request.ClearExistingDataWhenMigrationDataIsEmpty, !Request.AllowDuplicateAppointmentsToBeCreated);
			MigrateAppointmentsResp migrateAppointmentsResp = new MigrateAppointmentsResp();
			IList<MigrationAppointmentItemResultDTO> list4;
			if (list3 != null)
			{
				list4 = list3.Select<MigrationAppointmentItemResult, MigrationAppointmentItemResultDTO>((MigrationAppointmentItemResult g) => g.ToDTO()).ToList<MigrationAppointmentItemResultDTO>();
			}
			else
			{
				list4 = null;
			}
			migrateAppointmentsResp.Results = list4;
			return migrateAppointmentsResp;
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000A898 File Offset: 0x00008A98
		public MigrateAccommodationsResp MigrateAccommodations(MigrateAccommodationsReq Request)
		{
			IDataMigrationManager dataMigrationManager = new DataMigrationManager(Request.GetOperationContext());
			IDataMigrationManager dataMigrationManager2 = dataMigrationManager;
			bool previewMode = Request.PreviewMode;
			IList<MigrationMapperDataItem> list;
			if (Request.DataMappers != null)
			{
				list = Request.DataMappers.Select<MigrationMapperDataItemDTO, MigrationMapperDataItem>((MigrationMapperDataItemDTO g) => g.ToDomainObject()).ToList<MigrationMapperDataItem>();
			}
			else
			{
				list = null;
			}
			IList<MigrationStudentWithData> list2;
			if (Request.StudentsWithAccommodationData != null)
			{
				list2 = Request.StudentsWithAccommodationData.Select<MigrationStudentWithDataDTO, MigrationStudentWithData>((MigrationStudentWithDataDTO h) => h.ToDomainObject()).ToList<MigrationStudentWithData>();
			}
			else
			{
				list2 = null;
			}
			IList<MigrationDataItemResult> list3 = dataMigrationManager2.MigrateAccommodations(previewMode, list, list2, Request.ClearExistingDataWhenMigrationDataIsEmpty);
			MigrateAccommodationsResp migrateAccommodationsResp = new MigrateAccommodationsResp();
			IList<MigrationDataItemResultDTO> list4;
			if (list3 != null)
			{
				list4 = list3.Select<MigrationDataItemResult, MigrationDataItemResultDTO>((MigrationDataItemResult g) => g.ToDTO()).ToList<MigrationDataItemResultDTO>();
			}
			else
			{
				list4 = null;
			}
			migrateAccommodationsResp.Results = list4;
			return migrateAccommodationsResp;
		}
	}
}
