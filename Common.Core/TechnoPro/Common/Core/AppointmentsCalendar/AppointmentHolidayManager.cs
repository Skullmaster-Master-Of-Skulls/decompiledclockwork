using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ClockWorkLogger;
using TechnoPro.Common.Core.UserSettingsPermissions;
using TechnoPro.Common.DAO.AppointmentsCalendar;
using TechnoPro.Common.DAO.Impl.AppointmentsCalendar;
using TechnoPro.Common.ICore.AppointmentsCalendar;
using TechnoPro.Common.ICore.UserSettingsPermissions;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.Appointments;
using TechnoPro.Common.Public.Entities.UserSettingsPermissions;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.Core.AppointmentsCalendar
{
	// Token: 0x0200014A RID: 330
	public class AppointmentHolidayManager : IAppointmentHolidayManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000ED0 RID: 3792 RVA: 0x0006F8F4 File Offset: 0x0006DAF4
		public AppointmentHolidayManager(OperationContext opContext)
		{
			this.OpContext = opContext;
			this.dao = new AppointmentHolidayDAO(opContext);
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000ED1 RID: 3793 RVA: 0x0006F912 File Offset: 0x0006DB12
		// (set) Token: 0x06000ED2 RID: 3794 RVA: 0x0006F91A File Offset: 0x0006DB1A
		public OperationContext OpContext { get; set; }

		// Token: 0x06000ED3 RID: 3795 RVA: 0x0006F924 File Offset: 0x0006DB24
		private void ConvertOldRecurringScheduleToHoliday()
		{
			try
			{
				IAppointmentHolidayDAO appointmentHolidayDAO = new AppointmentHolidayDAO(this.OpContext);
				IList<OldRecurringSchedule> list = appointmentHolidayDAO.LoadOldRecurringSchedule();
				List<Holiday> list2 = new List<Holiday>();
				foreach (OldRecurringSchedule oldRecurringSchedule in list)
				{
					bool flag = oldRecurringSchedule.ActiveStartDate != null && oldRecurringSchedule.ActiveEndDate != null;
					DateTime date;
					DateTime dateTime;
					if (flag)
					{
						date = oldRecurringSchedule.ActiveStartDate.Value.Date;
						dateTime = oldRecurringSchedule.ActiveEndDate.Value.Date.AddDays(1.0).AddMinutes(-1.0);
					}
					else
					{
						date = new DateTime(DateTime.Now.Year - 5, 1, 1);
						dateTime = new DateTime(DateTime.Now.Year + 2, 12, 31, 23, 59, 0);
					}
					DateTime dateTime2 = date;
					switch (oldRecurringSchedule.EveryTypeCode)
					{
					case 2:
					{
						DayOfWeek dayOfWeek = oldRecurringSchedule.StartDateTime.DayOfWeek;
						while (dateTime2.DayOfWeek != dayOfWeek)
						{
							dateTime2 = dateTime2.AddDays(1.0);
						}
						break;
					}
					case 3:
						try
						{
							DateTime dateTime3 = new DateTime(dateTime2.Year, dateTime2.Month, oldRecurringSchedule.StartDateTime.Day);
							dateTime2 = dateTime3;
						}
						catch
						{
							dateTime2 = new DateTime(dateTime2.Year, dateTime2.Month, 1).AddMonths(1).AddDays(-1.0);
						}
						break;
					case 4:
						dateTime2 = new DateTime(dateTime2.Year, oldRecurringSchedule.StartDateTime.Month, oldRecurringSchedule.StartDateTime.Day);
						break;
					}
					List<DateTime> list3 = new List<DateTime>();
					int num = 0;
					while (dateTime2 <= dateTime)
					{
						num++;
						list3.Add(dateTime2.Date);
						switch (oldRecurringSchedule.EveryTypeCode)
						{
						case 1:
							dateTime2 = dateTime2.AddDays((double)oldRecurringSchedule.MultiplyBy);
							break;
						case 2:
							dateTime2 = dateTime2.AddDays((double)(oldRecurringSchedule.MultiplyBy * 7));
							break;
						case 3:
							dateTime2 = dateTime2.AddMonths(oldRecurringSchedule.MultiplyBy);
							break;
						case 4:
							dateTime2 = dateTime2.AddYears(oldRecurringSchedule.MultiplyBy);
							break;
						default:
							dateTime2 = dateTime2.AddYears(100);
							break;
						}
					}
					string text = "Auto-converted from old format: " + DateTime.Now.ToString("yyyy-MM-dd");
					foreach (DateTime dateTime4 in list3)
					{
						list2.Add(new Holiday
						{
							Title = (oldRecurringSchedule.Description ?? ""),
							Description = text,
							Date = dateTime4.Date
						});
					}
					foreach (Holiday holiday in list2)
					{
						appointmentHolidayDAO.CreateHoliday(holiday);
					}
				}
				IMiscCodeManager miscCodeManager = new MiscCodeManager(this.OpContext);
				miscCodeManager.SaveMiscCodeValue(eMiscCode.FinishedConvertingOldRecurringScheduleToHolidays, DateTime.Now.ToString("yyyy-MM-dd"));
			}
			catch (Exception ex)
			{
				CWLogger.Logger.Error("ConvertOldRecurringScheduleToHoliday: {0}", ex.ToString());
			}
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x0006FD88 File Offset: 0x0006DF88
		private async Task ConvertOldRecurringScheduleToHolidayAsync()
		{
			try
			{
				IAppointmentHolidayDAO holidayDao = new AppointmentHolidayDAO(this.OpContext);
				IList<OldRecurringSchedule> list = await holidayDao.LoadOldRecurringScheduleAsync();
				IList<OldRecurringSchedule> oldItems = list;
				list = null;
				List<Holiday> newItems = new List<Holiday>();
				foreach (OldRecurringSchedule oldItem in oldItems)
				{
					DateTime begin;
					DateTime end;
					if (oldItem.ActiveStartDate != null && oldItem.ActiveEndDate != null)
					{
						begin = oldItem.ActiveStartDate.Value.Date;
						end = oldItem.ActiveEndDate.Value.Date.AddDays(1.0).AddMinutes(-1.0);
					}
					else
					{
						begin = new DateTime(DateTime.Now.Year - 5, 1, 1);
						end = new DateTime(DateTime.Now.Year + 2, 12, 31, 23, 59, 0);
					}
					DateTime cdate = begin;
					switch (oldItem.EveryTypeCode)
					{
					case 2:
					{
						DayOfWeek targetDayOfWeek = oldItem.StartDateTime.DayOfWeek;
						while (cdate.DayOfWeek != targetDayOfWeek)
						{
							cdate = cdate.AddDays(1.0);
						}
						break;
					}
					case 3:
						try
						{
							DateTime dt = new DateTime(cdate.Year, cdate.Month, oldItem.StartDateTime.Day);
							cdate = dt;
						}
						catch
						{
							cdate = new DateTime(cdate.Year, cdate.Month, 1).AddMonths(1).AddDays(-1.0);
						}
						break;
					case 4:
						cdate = new DateTime(cdate.Year, oldItem.StartDateTime.Month, oldItem.StartDateTime.Day);
						break;
					}
					List<DateTime> dates = new List<DateTime>();
					int ctr = 0;
					while (cdate <= end)
					{
						ctr++;
						dates.Add(cdate.Date);
						switch (oldItem.EveryTypeCode)
						{
						case 1:
							cdate = cdate.AddDays((double)oldItem.MultiplyBy);
							break;
						case 2:
							cdate = cdate.AddDays((double)(oldItem.MultiplyBy * 7));
							break;
						case 3:
							cdate = cdate.AddMonths(oldItem.MultiplyBy);
							break;
						case 4:
							cdate = cdate.AddYears(oldItem.MultiplyBy);
							break;
						default:
							cdate = cdate.AddYears(100);
							break;
						}
					}
					string msg = "Auto-converted from old format: " + DateTime.Now.ToString("yyyy-MM-dd");
					foreach (DateTime dt2 in dates)
					{
						newItems.Add(new Holiday
						{
							Title = (oldItem.Description ?? ""),
							Description = msg,
							Date = dt2.Date
						});
					}
					List<DateTime>.Enumerator enumerator2 = default(List<DateTime>.Enumerator);
					foreach (Holiday holiday in newItems)
					{
						await holidayDao.CreateHolidayAsync(holiday);
						holiday = null;
					}
					List<Holiday>.Enumerator enumerator3 = default(List<Holiday>.Enumerator);
					dates = null;
					msg = null;
					oldItem = null;
				}
				IEnumerator<OldRecurringSchedule> enumerator = null;
				IMiscCodeManager mm = new MiscCodeManager(this.OpContext);
				await mm.SaveMiscCodeValueAsync(eMiscCode.FinishedConvertingOldRecurringScheduleToHolidays, DateTime.Now.ToString("yyyy-MM-dd"));
				holidayDao = null;
				oldItems = null;
				newItems = null;
				mm = null;
			}
			catch (Exception ex)
			{
				CWLogger.Logger.Error("ConvertOldRecurringScheduleToHoliday: {0}", ex.ToString());
			}
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x0006FDCC File Offset: 0x0006DFCC
		private void ClearAllHolidaysInCache()
		{
			string text = "holidays";
			ICacheStorageManager cacheStorageManager = ObjectFactory.Resolve<ICacheStorageManager>();
			cacheStorageManager.Remove(text);
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x0006FDF0 File Offset: 0x0006DFF0
		public IList<Holiday> LoadHolidays(DateTime StartDate, DateTime EndDate)
		{
			IAppointmentHolidayDAO appointmentHolidayDAO = new AppointmentHolidayDAO(this.OpContext);
			string text = "holidays";
			ICacheStorageManager cacheStorageManager = ObjectFactory.Resolve<ICacheStorageManager>();
			IList<Holiday> list = (IList<Holiday>)cacheStorageManager[text];
			bool flag = list == null;
			if (flag)
			{
				list = appointmentHolidayDAO.LoadAllHolidays();
				bool flag2 = list != null;
				if (flag2)
				{
					cacheStorageManager.Insert(text, list, TimeSpan.FromHours(1.0));
				}
			}
			bool flag3 = list != null && list.Count < 1;
			if (flag3)
			{
				IMiscCodeManager miscCodeManager = new MiscCodeManager(this.OpContext);
				string text2 = miscCodeManager.LoadMiscCodeValue(eMiscCode.FinishedConvertingOldRecurringScheduleToHolidays);
				bool flag4 = string.IsNullOrEmpty(text2);
				if (flag4)
				{
					this.ConvertOldRecurringScheduleToHoliday();
				}
				list = appointmentHolidayDAO.LoadAllHolidays();
				bool flag5 = list != null;
				if (flag5)
				{
					cacheStorageManager.Insert(text, list, TimeSpan.FromHours(1.0));
				}
			}
			bool flag6 = list == null;
			IList<Holiday> list2;
			if (flag6)
			{
				list2 = new List<Holiday>();
			}
			else
			{
				list2 = list.Where<Holiday>((Holiday g) => g.Date >= StartDate.Date && g.Date < EndDate.Date.AddDays(1.0)).ToList<Holiday>();
			}
			return list2;
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x0006FF18 File Offset: 0x0006E118
		public async Task<IList<Holiday>> LoadHolidaysAsync(DateTime StartDate, DateTime EndDate)
		{
			IAppointmentHolidayDAO holidayDao = new AppointmentHolidayDAO(this.OpContext);
			string key = "holidays";
			ICacheStorageManager cache = ObjectFactory.Resolve<ICacheStorageManager>();
			IList<Holiday> allHolidays = (IList<Holiday>)cache[key];
			bool flag = allHolidays == null;
			if (flag)
			{
				IList<Holiday> list = await holidayDao.LoadAllHolidaysAsync();
				allHolidays = list;
				list = null;
				if (allHolidays != null)
				{
					cache.Insert(key, allHolidays, TimeSpan.FromHours(1.0));
				}
			}
			if (allHolidays != null && allHolidays.Count < 1)
			{
				IMiscCodeManager mm = new MiscCodeManager(this.OpContext);
				string text = await mm.LoadMiscCodeValueAsync(eMiscCode.FinishedConvertingOldRecurringScheduleToHolidays);
				string alreadyDone = text;
				text = null;
				if (string.IsNullOrEmpty(alreadyDone))
				{
					await this.ConvertOldRecurringScheduleToHolidayAsync();
				}
				IList<Holiday> list2 = await holidayDao.LoadAllHolidaysAsync();
				allHolidays = list2;
				list2 = null;
				if (allHolidays != null)
				{
					cache.Insert(key, allHolidays, TimeSpan.FromHours(1.0));
				}
				mm = null;
				alreadyDone = null;
			}
			IList<Holiday> list3;
			if (allHolidays == null)
			{
				list3 = new List<Holiday>();
			}
			else
			{
				list3 = allHolidays.Where<Holiday>((Holiday g) => g.Date >= StartDate.Date && g.Date < EndDate.Date.AddDays(1.0)).ToList<Holiday>();
			}
			return list3;
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x0006FF6C File Offset: 0x0006E16C
		public int CreateHoliday(Holiday holiday)
		{
			int num = this.dao.CreateHoliday(holiday);
			bool flag = num > 0;
			if (flag)
			{
				this.ClearAllHolidaysInCache();
			}
			return num;
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x0006FF9B File Offset: 0x0006E19B
		public void DeleteHoliday(int HolidayId)
		{
			this.dao.DeleteHoliday(HolidayId);
			this.ClearAllHolidaysInCache();
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x0006FFB2 File Offset: 0x0006E1B2
		public void UpdateHoliday(Holiday Holiday)
		{
			this.dao.UpdateHoliday(Holiday);
			this.ClearAllHolidaysInCache();
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x0006FFCC File Offset: 0x0006E1CC
		public IList<DateTime> LoadHolidayDatesOrDaysWithNoRoomAvailability(DateTime StartDate, DateTime EndDate, params int[] RoomPids)
		{
			IList<Holiday> list = this.LoadHolidays(StartDate, EndDate);
			List<DateTime> list2 = list.Select<Holiday, DateTime>((Holiday g) => g.Date).ToList<DateTime>();
			List<DateTime> list3 = this.LoadDaysWithNoRoomAvailability(StartDate, EndDate, list2, RoomPids).ToList<DateTime>();
			return (from g in list2.Union<DateTime>(list3)
				select g.Date).Distinct<DateTime>().ToList<DateTime>();
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x00070058 File Offset: 0x0006E258
		private IList<DateTime> LoadDaysWithNoRoomAvailability(DateTime StartDate, DateTime EndDate, IList<DateTime> datesToSkip, params int[] RoomPids)
		{
			return this.dao.LoadDaysWithNoRoomAvailability(StartDate, EndDate, datesToSkip, RoomPids);
		}

		// Token: 0x040002B3 RID: 691
		private IAppointmentHolidayDAO dao;
	}
}
