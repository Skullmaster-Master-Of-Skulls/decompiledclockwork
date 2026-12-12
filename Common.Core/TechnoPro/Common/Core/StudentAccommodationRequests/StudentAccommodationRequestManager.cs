using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClockWorkLogger;
using TechnoPro.Common.Core.DynamicForms;
using TechnoPro.Common.DAO.Impl.StudentAccommodationRequests;
using TechnoPro.Common.DAO.StudentAccommodationRequests;
using TechnoPro.Common.DataStructure;
using TechnoPro.Common.ICore.DynamicForms;
using TechnoPro.Common.ICore.StudentAccommodationRequests;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.CourseRegistrations;
using TechnoPro.Common.Public.Entities.StudentAccommodationRequests;

namespace TechnoPro.Common.Core.StudentAccommodationRequests
{
	// Token: 0x0200003F RID: 63
	public class StudentAccommodationRequestManager : IStudentAccommodationRequestManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000291 RID: 657 RVA: 0x0000FAA7 File Offset: 0x0000DCA7
		// (set) Token: 0x06000292 RID: 658 RVA: 0x0000FAAF File Offset: 0x0000DCAF
		private IStudentAccommodationRequestDAO dao { get; set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0000FAB8 File Offset: 0x0000DCB8
		private IAccommodationsManager accommodationsManager
		{
			get
			{
				IAccommodationsManager accommodationsManager;
				if ((accommodationsManager = this._am) == null)
				{
					accommodationsManager = (this._am = new AccommodationsManager(this.OpContext));
				}
				return accommodationsManager;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0000FAE3 File Offset: 0x0000DCE3
		// (set) Token: 0x06000295 RID: 661 RVA: 0x0000FAEB File Offset: 0x0000DCEB
		public OperationContext OpContext { get; set; }

		// Token: 0x06000296 RID: 662 RVA: 0x0000FAF4 File Offset: 0x0000DCF4
		public StudentAccommodationRequestManager(OperationContext opContext)
		{
			this.OpContext = opContext;
			this.dao = new StudentAccommodationRequestDAO(opContext);
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000FB14 File Offset: 0x0000DD14
		private async Task AddArchiveEntryForUpdateAsync(StudentCourseAccommodationRequest updatedRequest)
		{
			try
			{
				await this.dao.AddArchiveEntryForUpdateAsync(updatedRequest, this.OpContext.WhoAmI);
			}
			catch (Exception ex)
			{
				CWLogger.Logger.WarnException(string.Format("StudentAccommodationRequestManager:AddArchiveEntryForUpdateAsync:id={0}", ((updatedRequest != null) ? updatedRequest.StudentCourseAccommodationRequestId.ToString() : null) ?? "NULL"), ex);
			}
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000FB60 File Offset: 0x0000DD60
		private async Task AddArchiveEntryForNewAsync(StudentCourseAccommodationRequest newRequest)
		{
			try
			{
				await this.dao.AddArchiveEntryForNewEntry(newRequest, this.OpContext.WhoAmI);
			}
			catch (Exception ex)
			{
				CWLogger.Logger.WarnException(string.Format("StudentAccommodationRequestManager:AddArchiveEntryForNewEntry:id={0}", ((newRequest != null) ? newRequest.StudentCourseAccommodationRequestId.ToString() : null) ?? "NULL"), ex);
			}
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000FBAC File Offset: 0x0000DDAC
		private async Task AddArchiveEntryForDeleteAsync(StudentCourseAccommodationRequest deletedRequest)
		{
			try
			{
				await this.dao.AddArchiveEntryForDeletedEntry(deletedRequest, this.OpContext.WhoAmI);
			}
			catch (Exception ex)
			{
				CWLogger.Logger.WarnException(string.Format("StudentAccommodationRequestManager:AddArchiveEntryForDeletedEntry:id={0}", ((deletedRequest != null) ? deletedRequest.StudentCourseAccommodationRequestId.ToString() : null) ?? "NULL"), ex);
			}
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000FBF8 File Offset: 0x0000DDF8
		public IList<StudentCourseAccommodationRequest> LoadCourseRegistrationsWithRequestByStatus(eStudentCourseAccommodationRequestStatus statuses, Range<DateTime> RestrictToCourseDates = null)
		{
			return this.dao.LoadCourseRegistrationsWithRequestByStatus(RestrictToCourseDates, statuses);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000FC18 File Offset: 0x0000DE18
		public IList<StudentCourseAccommodationRequest> LoadCourseRegistrationsWithRequestByStatusWithCourseDatesInFuture(eStudentCourseAccommodationRequestStatus statuses)
		{
			return this.dao.LoadCourseRegistrationsWithRequestByStatusWithCourseDatesInFuture(DateTime.Today.AddDays(5.0), statuses);
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000FC4C File Offset: 0x0000DE4C
		public IList<CourseRegistrationWithAccommodationRequest> LoadCourseRegistrationsWithRequestByStudentAndDate(int StudentPersonId, DateTime StartDate, DateTime EndDate, bool LoadAccommodations)
		{
			IAccommodationsManager accommodationsManager = this.accommodationsManager;
			IList<CourseRegistrationWithAccommodations> list = accommodationsManager.LoadStudentsRegisteredCoursesWithAccommodations(StudentPersonId, StartDate, EndDate, LoadAccommodations, false);
			List<CourseRegistrationWithAccommodations> list2 = list.ToList<CourseRegistrationWithAccommodations>();
			IList<StudentCourseAccommodationRequest> requests = this.LoadRequestsByStudentAndDate(StudentPersonId, StartDate, EndDate);
			return (from course in list2
				let found = requests.FirstOrDefault<StudentCourseAccommodationRequest>((StudentCourseAccommodationRequest f) => f.LuCourseId == course.CourseReg.Course.LuCourseId)
				select new CourseRegistrationWithAccommodationRequest
				{
					CourseRegistrationWithAccommodations = course,
					AccommodationRequest = found
				}).ToList<CourseRegistrationWithAccommodationRequest>();
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000FCCC File Offset: 0x0000DECC
		public StudentCourseAccommodationRequest LoadRequestById(int StudentCourseAccommodationRequestId)
		{
			return this.dao.LoadRequestById(StudentCourseAccommodationRequestId);
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000FCEC File Offset: 0x0000DEEC
		public IList<StudentCourseAccommodationRequest> LoadRequestsByStudentAndDate(int StudentPersonId, DateTime StartDate, DateTime EndDate)
		{
			return this.dao.LoadRequestsByStudentAndDate(StudentPersonId, StartDate, EndDate);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000FD0C File Offset: 0x0000DF0C
		public int AddRequest(int StudentPersonId, StudentCourseAccommodationRequest CourseAccommodationRequest)
		{
			bool flag;
			int num = this.dao.AddRequest(StudentPersonId, CourseAccommodationRequest, out flag);
			CourseAccommodationRequest.StudentCourseAccommodationRequestId = num;
			bool flag2 = flag;
			if (flag2)
			{
				Task.Run(async delegate
				{
					await this.AddArchiveEntryForNewAsync(CourseAccommodationRequest);
				});
			}
			else
			{
				Task.Run(async delegate
				{
					await this.AddArchiveEntryForUpdateAsync(CourseAccommodationRequest);
				});
			}
			return num;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000FD84 File Offset: 0x0000DF84
		public StudentCourseAccommodationRequest LoadRequestByStudentAndCourse(int StudentPersonId, int LuCourseId)
		{
			return this.dao.LoadRequestByStudentAndCourse(StudentPersonId, LuCourseId);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000FDA4 File Offset: 0x0000DFA4
		public void UpdateRequest(StudentCourseAccommodationRequest CourseAccommodationRequest)
		{
			this.dao.UpdateRequest(CourseAccommodationRequest);
			Task.Run(async delegate
			{
				await this.AddArchiveEntryForUpdateAsync(CourseAccommodationRequest);
			});
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000FDEC File Offset: 0x0000DFEC
		public void DeleteRequest(int StudentCourseAccommodationRequestId)
		{
			StudentCourseAccommodationRequest existingRequest = this.LoadRequestById(StudentCourseAccommodationRequestId);
			this.dao.DeleteRequest(StudentCourseAccommodationRequestId);
			Task.Run(async delegate
			{
				await this.AddArchiveEntryForDeleteAsync(existingRequest);
			});
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000FE34 File Offset: 0x0000E034
		public void UpdateRequestStatus(int StudentAccommodationRequestId, eStudentCourseAccommodationRequestStatus NewStatus)
		{
			StudentCourseAccommodationRequest existingRequest = this.LoadRequestById(StudentAccommodationRequestId);
			bool flag = existingRequest != null;
			if (flag)
			{
				existingRequest.Status = NewStatus;
			}
			this.dao.UpdateRequestStatus(StudentAccommodationRequestId, NewStatus);
			Task.Run(async delegate
			{
				await this.AddArchiveEntryForUpdateAsync(existingRequest);
			});
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000FE98 File Offset: 0x0000E098
		public StudentCourseAccommodationRequestHistory LoadStudentCourseAccommodationRequestHistory(int PersonId, int LuCourseId)
		{
			return this.dao.LoadStudentCourseAccommodationRequestHistory(PersonId, LuCourseId);
		}

		// Token: 0x0400007E RID: 126
		private IAccommodationsManager _am;
	}
}
