using System;
using System.Collections.Generic;
using System.Linq;
using TechnoPro.ClockWorkServer.Common.Services.Impl.Adapters;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.AvailabilitySchedule;
using TechnoPro.Common.Core.AvailabilitySchedule;
using TechnoPro.Common.Core.Mappers.AvailabilitySchedule;
using TechnoPro.Common.ICore.AvailabilitySchedule;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.AvailabilitySchedule;

namespace TechnoPro.ClockWorkServer.Common.Services.Impl
{
	// Token: 0x02000026 RID: 38
	public class AvailabilityScheduleServiceManager : IAvailabilitySchedule, IService
	{
		// Token: 0x060001AB RID: 427 RVA: 0x00008750 File Offset: 0x00006950
		public LoadAvailabilityItemsByContextAndDateRangeResp LoadAvailabilityItemsByContextAndDateRange(LoadAvailabilityItemsByContextAndDateRangeReq Request)
		{
			IAvailabilityScheduleManager availabilityScheduleManager = new AvailabilityScheduleManager(Request.GetOperationContext());
			IAvailabilityScheduleManager availabilityScheduleManager2 = availabilityScheduleManager;
			AvailabilityScheduleContextDTO context = Request.Context;
			AvailabilityScheduleItemsForContext availabilityScheduleItemsForContext = availabilityScheduleManager2.LoadAvailabilityItemsByContextAndDateRange((context != null) ? context.ToDomainObject() : null, Request.StartDate, Request.NumDays);
			return new LoadAvailabilityItemsByContextAndDateRangeResp
			{
				Result = ((availabilityScheduleItemsForContext != null) ? availabilityScheduleItemsForContext.ToDTO() : null)
			};
		}

		// Token: 0x060001AC RID: 428 RVA: 0x000087AC File Offset: 0x000069AC
		public LoadAvailabilityItemsByMultipleContextsAndDateRangeResp LoadAvailabilityItemsByMultipleContextsAndDateRange(LoadAvailabilityItemsByMultipleContextsAndDateRangeReq Request)
		{
			IAvailabilityScheduleManager availabilityScheduleManager = new AvailabilityScheduleManager(Request.GetOperationContext());
			IAvailabilityScheduleManager availabilityScheduleManager2 = availabilityScheduleManager;
			IList<AvailabilityScheduleContextDTO> contexts = Request.Contexts;
			IList<AvailabilityScheduleContext> list;
			if (contexts == null)
			{
				list = null;
			}
			else
			{
				list = contexts.Select<AvailabilityScheduleContextDTO, AvailabilityScheduleContext>((AvailabilityScheduleContextDTO g) => g.ToDomainObject()).ToList<AvailabilityScheduleContext>();
			}
			IList<AvailabilityScheduleItemsForContext> list2 = availabilityScheduleManager2.LoadAvailabilityItemsByMultipleContextsAndDateRange(list, Request.StartDate, Request.NumDays);
			LoadAvailabilityItemsByMultipleContextsAndDateRangeResp loadAvailabilityItemsByMultipleContextsAndDateRangeResp = new LoadAvailabilityItemsByMultipleContextsAndDateRangeResp();
			IList<AvailabilityScheduleItemsForContextDTO> list3;
			if (list2 == null)
			{
				list3 = null;
			}
			else
			{
				list3 = list2.Select<AvailabilityScheduleItemsForContext, AvailabilityScheduleItemsForContextDTO>((AvailabilityScheduleItemsForContext g) => g.ToDTO()).ToList<AvailabilityScheduleItemsForContextDTO>();
			}
			loadAvailabilityItemsByMultipleContextsAndDateRangeResp.Result = list3;
			return loadAvailabilityItemsByMultipleContextsAndDateRangeResp;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00008850 File Offset: 0x00006A50
		public LoadAvailabilityItemsByContextAndDatesResp LoadAvailabilityItemsByContextAndDates(LoadAvailabilityItemsByContextAndDatesReq Request)
		{
			IAvailabilityScheduleManager availabilityScheduleManager = new AvailabilityScheduleManager(Request.GetOperationContext());
			IAvailabilityScheduleManager availabilityScheduleManager2 = availabilityScheduleManager;
			AvailabilityScheduleContextDTO context = Request.Context;
			AvailabilityScheduleItemsForContext availabilityScheduleItemsForContext = availabilityScheduleManager2.LoadAvailabilityItemsByContextAndDates((context != null) ? context.ToDomainObject() : null, Request.Days);
			return new LoadAvailabilityItemsByContextAndDatesResp
			{
				Result = ((availabilityScheduleItemsForContext != null) ? availabilityScheduleItemsForContext.ToDTO() : null)
			};
		}

		// Token: 0x060001AE RID: 430 RVA: 0x000088A8 File Offset: 0x00006AA8
		public AddAvailabilityTimesByContextAndDateResp AddAvailabilityTimesByContextAndDate(AddAvailabilityTimesByContextAndDateReq Request)
		{
			IAvailabilityScheduleManager availabilityScheduleManager = new AvailabilityScheduleManager(Request.GetOperationContext());
			IAvailabilityScheduleManager availabilityScheduleManager2 = availabilityScheduleManager;
			AvailabilityScheduleContextDTO context = Request.Context;
			AvailabilityScheduleContext availabilityScheduleContext = ((context != null) ? context.ToDomainObject() : null);
			DateTime date = Request.Date;
			IList<AvailabilityScheduleTimeDTO> times = Request.Times;
			IList<AvailabilityScheduleTime> list;
			if (times == null)
			{
				list = null;
			}
			else
			{
				list = times.Select<AvailabilityScheduleTimeDTO, AvailabilityScheduleTime>((AvailabilityScheduleTimeDTO g) => g.ToDomainObject()).ToList<AvailabilityScheduleTime>();
			}
			AddAvailabilitiesActionResult addAvailabilitiesActionResult = availabilityScheduleManager2.AddAvailabilityTimesByContextAndDate(availabilityScheduleContext, date, list, Request.AbortIfAnyProblems);
			return new AddAvailabilityTimesByContextAndDateResp
			{
				Result = ((addAvailabilitiesActionResult != null) ? addAvailabilitiesActionResult.ToDTO() : null)
			};
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000893C File Offset: 0x00006B3C
		public AddAvailabilityDatesAndTimesByContextResp AddAvailabilityDatesAndTimesByContext(AddAvailabilityDatesAndTimesByContextReq Request)
		{
			IAvailabilityScheduleManager availabilityScheduleManager = new AvailabilityScheduleManager(Request.GetOperationContext());
			IAvailabilityScheduleManager availabilityScheduleManager2 = availabilityScheduleManager;
			AvailabilityScheduleContextDTO context = Request.Context;
			AvailabilityScheduleContext availabilityScheduleContext = ((context != null) ? context.ToDomainObject() : null);
			IList<DateTime> dates = Request.Dates;
			IList<AvailabilityScheduleTimeDTO> times = Request.Times;
			IList<AvailabilityScheduleTime> list;
			if (times == null)
			{
				list = null;
			}
			else
			{
				list = times.Select<AvailabilityScheduleTimeDTO, AvailabilityScheduleTime>((AvailabilityScheduleTimeDTO g) => g.ToDomainObject()).ToList<AvailabilityScheduleTime>();
			}
			AddAvailabilitiesActionResult addAvailabilitiesActionResult = availabilityScheduleManager2.AddAvailabilityDatesAndTimesByContext(availabilityScheduleContext, dates, list, Request.AbortIfAnyProblems);
			return new AddAvailabilityDatesAndTimesByContextResp
			{
				Result = ((addAvailabilitiesActionResult != null) ? addAvailabilitiesActionResult.ToDTO() : null)
			};
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x000089D0 File Offset: 0x00006BD0
		public DeleteAvailabilityTimeByContextResp DeleteAvailabilityTimeByContext(DeleteAvailabilityTimeByContextReq Request)
		{
			IAvailabilityScheduleManager availabilityScheduleManager = new AvailabilityScheduleManager(Request.GetOperationContext());
			IAvailabilityScheduleManager availabilityScheduleManager2 = availabilityScheduleManager;
			AvailabilityScheduleContextDTO context = Request.Context;
			AvailabilityScheduleContext availabilityScheduleContext = ((context != null) ? context.ToDomainObject() : null);
			AvailabilityScheduleDateAndTimeDTO dayAndTime = Request.DayAndTime;
			DeleteAvailabilityActionResult deleteAvailabilityActionResult = availabilityScheduleManager2.DeleteAvailabilityTimeByContext(availabilityScheduleContext, (dayAndTime != null) ? dayAndTime.ToDomainObject() : null);
			return new DeleteAvailabilityTimeByContextResp
			{
				Result = ((deleteAvailabilityActionResult != null) ? deleteAvailabilityActionResult.ToDTO() : null)
			};
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00008A34 File Offset: 0x00006C34
		public DeleteAvailabilityDatesAndTimesByContextResp DeleteAvailabilityDatesAndTimesByContext(DeleteAvailabilityDatesAndTimesByContextReq Request)
		{
			IAvailabilityScheduleManager availabilityScheduleManager = new AvailabilityScheduleManager(Request.GetOperationContext());
			IAvailabilityScheduleManager availabilityScheduleManager2 = availabilityScheduleManager;
			AvailabilityScheduleContextDTO context = Request.Context;
			AvailabilityScheduleContext availabilityScheduleContext = ((context != null) ? context.ToDomainObject() : null);
			IList<AvailabilityScheduleDateAndTimeDTO> dayAndTimes = Request.DayAndTimes;
			IList<AvailabilityScheduleDateAndTime> list;
			if (dayAndTimes == null)
			{
				list = null;
			}
			else
			{
				list = dayAndTimes.Select<AvailabilityScheduleDateAndTimeDTO, AvailabilityScheduleDateAndTime>((AvailabilityScheduleDateAndTimeDTO g) => g.ToDomainObject()).ToList<AvailabilityScheduleDateAndTime>();
			}
			IList<DeleteAvailabilityActionResult> list2 = availabilityScheduleManager2.DeleteAvailabilityDatesAndTimesByContext(availabilityScheduleContext, list);
			DeleteAvailabilityDatesAndTimesByContextResp deleteAvailabilityDatesAndTimesByContextResp = new DeleteAvailabilityDatesAndTimesByContextResp();
			IList<DeleteAvailabilityActionResultDTO> list3;
			if (list2 == null)
			{
				list3 = null;
			}
			else
			{
				list3 = list2.Select<DeleteAvailabilityActionResult, DeleteAvailabilityActionResultDTO>((DeleteAvailabilityActionResult g) => g.ToDTO()).ToList<DeleteAvailabilityActionResultDTO>();
			}
			deleteAvailabilityDatesAndTimesByContextResp.Result = list3;
			return deleteAvailabilityDatesAndTimesByContextResp;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00008AE0 File Offset: 0x00006CE0
		public ClearAvailabilityForTheDayResp ClearAvailabilityForTheDay(ClearAvailabilityForTheDayReq Request)
		{
			IAvailabilityScheduleManager availabilityScheduleManager = new AvailabilityScheduleManager(Request.GetOperationContext());
			IAvailabilityScheduleManager availabilityScheduleManager2 = availabilityScheduleManager;
			AvailabilityScheduleContextDTO context = Request.Context;
			availabilityScheduleManager2.ClearAvailabilityForTheDay((context != null) ? context.ToDomainObject() : null, Request.Days);
			return new ClearAvailabilityForTheDayResp();
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00008B24 File Offset: 0x00006D24
		public LoadDaysWithAvailabilityResp LoadDaysWithAvailability(LoadDaysWithAvailabilityReq Request)
		{
			IAvailabilityScheduleManager availabilityScheduleManager = new AvailabilityScheduleManager(Request.GetOperationContext());
			IList<DateTime> list = availabilityScheduleManager.LoadDaysWithAvailability(Request.PersonId, Request.AvailabilityGroupIds, Request.StartDate, Request.EndDate);
			return new LoadDaysWithAvailabilityResp
			{
				DaysWithAvailability = list
			};
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00008B70 File Offset: 0x00006D70
		public LoadAllAvailabilityGroupsResp LoadAllAvailabilityGroups(LoadAllAvailabilityGroupsReq Request)
		{
			IAvailabilityScheduleManager availabilityScheduleManager = new AvailabilityScheduleManager(Request.GetOperationContext());
			IList<AvailabilityGroup> list = availabilityScheduleManager.LoadAllAvailabilityGroups();
			LoadAllAvailabilityGroupsResp loadAllAvailabilityGroupsResp = new LoadAllAvailabilityGroupsResp();
			IList<AvailabilityGroupDTO> list2;
			if (list == null)
			{
				list2 = null;
			}
			else
			{
				list2 = list.Select<AvailabilityGroup, AvailabilityGroupDTO>((AvailabilityGroup g) => g.ToDTO()).ToList<AvailabilityGroupDTO>();
			}
			loadAllAvailabilityGroupsResp.AvailabilityGroups = list2;
			return loadAllAvailabilityGroupsResp;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00008BD4 File Offset: 0x00006DD4
		public LoadUnbookedAvailabilityItemsByMultipleContextsAndDateRangeResp LoadUnbookedAvailabilityItemsByMultipleContextsAndDateRange(LoadUnbookedAvailabilityItemsByMultipleContextsAndDateRangeReq Request)
		{
			IAvailabilityScheduleManager availabilityScheduleManager = new AvailabilityScheduleManager(Request.GetOperationContext());
			IAvailabilityScheduleManager availabilityScheduleManager2 = availabilityScheduleManager;
			IList<AvailabilityScheduleContextDTO> contexts = Request.Contexts;
			IList<AvailabilityScheduleContext> list;
			if (contexts == null)
			{
				list = null;
			}
			else
			{
				list = contexts.Select<AvailabilityScheduleContextDTO, AvailabilityScheduleContext>((AvailabilityScheduleContextDTO g) => g.ToDomainObject()).ToList<AvailabilityScheduleContext>();
			}
			IList<AvailabilityScheduleItemsForContext> list2 = availabilityScheduleManager2.LoadUnbookedAvailabilityItemsByMultipleContextsAndDateRange(list, Request.StartDate, Request.NumDays);
			LoadUnbookedAvailabilityItemsByMultipleContextsAndDateRangeResp loadUnbookedAvailabilityItemsByMultipleContextsAndDateRangeResp = new LoadUnbookedAvailabilityItemsByMultipleContextsAndDateRangeResp();
			IList<AvailabilityScheduleItemsForContextDTO> list3;
			if (list2 == null)
			{
				list3 = null;
			}
			else
			{
				list3 = list2.Select<AvailabilityScheduleItemsForContext, AvailabilityScheduleItemsForContextDTO>((AvailabilityScheduleItemsForContext g) => g.ToDTO()).ToList<AvailabilityScheduleItemsForContextDTO>();
			}
			loadUnbookedAvailabilityItemsByMultipleContextsAndDateRangeResp.Result = list3;
			return loadUnbookedAvailabilityItemsByMultipleContextsAndDateRangeResp;
		}
	}
}
