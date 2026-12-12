using System;
using System.Collections.Generic;
using System.Linq;
using TechnoPro.ClockWorkServer.Common.Services.Impl.Adapters;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.DataSync;
using TechnoPro.Common.Core.DataSync;
using TechnoPro.Common.Core.Mappers.DataSync;
using TechnoPro.Common.ICore.DataSync;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.DataSync;
using TechnoPro.Common.Public.Entities.OperationContexts;

namespace TechnoPro.ClockWorkServer.Common.Services.Impl
{
	// Token: 0x02000036 RID: 54
	public class DataSyncCourseServiceManager : IDataSyncCourse, IService
	{
		// Token: 0x0600021E RID: 542 RVA: 0x0000A97C File Offset: 0x00008B7C
		public ParseExternalCourseRowPartsResp ParseExternalCourseRowParts(ParseExternalCourseRowPartsReq Request)
		{
			IDataSyncCourseManager dataSyncCourseManager = new DataSyncCourseManager(Request.GetOperationContext<DataSyncOperationContext>());
			List<DataSyncExternalCourse> list = dataSyncCourseManager.ParseExternalCourseRowParts(Request.ExternalCourseRowParts.ConvertAll<DataSyncExternalCourseRowPart>((DataSyncExternalCourseRowPartDTO f) => f.ToDomainObject()));
			List<DataSyncExternalCourseDTO> list2;
			if (list != null)
			{
				list2 = list.Select<DataSyncExternalCourse, DataSyncExternalCourseDTO>((DataSyncExternalCourse f) => f.ToDTO()).ToList<DataSyncExternalCourseDTO>();
			}
			else
			{
				list2 = null;
			}
			List<DataSyncExternalCourseDTO> list3 = list2;
			return new ParseExternalCourseRowPartsResp
			{
				ExternalCourses = list3
			};
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000AA0C File Offset: 0x00008C0C
		public DataSyncCoursesResp DataSyncCourses(DataSyncCoursesReq Request)
		{
			IDataSyncCourseManager dataSyncCourseManager = new DataSyncCourseManager(Request.GetOperationContext<DataSyncOperationContext>());
			IDataSyncCourseManager dataSyncCourseManager2 = dataSyncCourseManager;
			string studentNumber = Request.StudentNumber;
			List<DataSyncExternalCourseDTO> externalCourses = Request.ExternalCourses;
			List<DataSyncExternalCourse> list;
			if (externalCourses == null)
			{
				list = null;
			}
			else
			{
				list = externalCourses.ConvertAll<DataSyncExternalCourse>((DataSyncExternalCourseDTO f) => (f != null) ? f.ToDomainObject() : null);
			}
			List<DataSyncExternalCourseSyncResult> list2 = dataSyncCourseManager2.DataSyncCourses(studentNumber, list);
			DataSyncCoursesResp dataSyncCoursesResp = new DataSyncCoursesResp();
			IList<DataSyncExternalCourseSyncResultDTO> list3;
			if (list2 == null)
			{
				list3 = null;
			}
			else
			{
				list3 = list2.Select<DataSyncExternalCourseSyncResult, DataSyncExternalCourseSyncResultDTO>((DataSyncExternalCourseSyncResult f) => (f != null) ? f.ToDTO() : null).ToList<DataSyncExternalCourseSyncResultDTO>();
			}
			dataSyncCoursesResp.Results = list3;
			return dataSyncCoursesResp;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000AAA4 File Offset: 0x00008CA4
		public DataSyncLookupCoursesByTableResp DataSyncLookupCoursesByTable(DataSyncLookupCoursesByTableReq request)
		{
			IDataSyncCourseManager dataSyncCourseManager = new DataSyncCourseManager(request.GetOperationContext<DataSyncOperationContext>());
			IList<DataSyncExternalCourseSyncResult> list = dataSyncCourseManager.DataSyncLookupCourses(request.Table);
			DataSyncLookupCoursesByTableResp dataSyncLookupCoursesByTableResp = new DataSyncLookupCoursesByTableResp();
			IList<DataSyncExternalCourseSyncResultDTO> list2;
			if (list == null)
			{
				list2 = null;
			}
			else
			{
				list2 = list.Select<DataSyncExternalCourseSyncResult, DataSyncExternalCourseSyncResultDTO>((DataSyncExternalCourseSyncResult f) => (f != null) ? f.ToDTO() : null).ToList<DataSyncExternalCourseSyncResultDTO>();
			}
			dataSyncLookupCoursesByTableResp.Results = list2;
			return dataSyncLookupCoursesByTableResp;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000AB0C File Offset: 0x00008D0C
		public DataSyncLookupCoursesResp DataSyncLookupCourses(DataSyncLookupCoursesReq request)
		{
			IDataSyncCourseManager dataSyncCourseManager = new DataSyncCourseManager(request.GetOperationContext<DataSyncOperationContext>());
			IDataSyncCourseManager dataSyncCourseManager2 = dataSyncCourseManager;
			IList<DataSyncExternalCourseDTO> allExternalCourses = request.AllExternalCourses;
			IList<DataSyncExternalCourse> list;
			if (allExternalCourses == null)
			{
				list = null;
			}
			else
			{
				list = allExternalCourses.Select<DataSyncExternalCourseDTO, DataSyncExternalCourse>((DataSyncExternalCourseDTO f) => (f != null) ? f.ToDomainObject() : null).ToList<DataSyncExternalCourse>();
			}
			IList<DataSyncExternalCourseSyncResult> list2 = dataSyncCourseManager2.DataSyncLookupCourses(list);
			DataSyncLookupCoursesResp dataSyncLookupCoursesResp = new DataSyncLookupCoursesResp();
			IList<DataSyncExternalCourseSyncResultDTO> list3;
			if (list2 == null)
			{
				list3 = null;
			}
			else
			{
				list3 = list2.Select<DataSyncExternalCourseSyncResult, DataSyncExternalCourseSyncResultDTO>((DataSyncExternalCourseSyncResult f) => (f != null) ? f.ToDTO() : null).ToList<DataSyncExternalCourseSyncResultDTO>();
			}
			dataSyncLookupCoursesResp.Results = list3;
			return dataSyncLookupCoursesResp;
		}
	}
}
