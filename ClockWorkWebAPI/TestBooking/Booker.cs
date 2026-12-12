using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using ClockWorkLogger;
using ClockWorkWebAPI.ClockWorkAPIReplacement;
using ClockWorkWebAPI.Settings;
using Databases;
using EncryptionClassLibrary;
using TechnoPro.Common.ClientManager.Core.Settings;
using TechnoPro.Common.ClientManager.ICore.Settings;
using TechnoPro.Common.Public.Entities.Settings;

namespace ClockWorkWebAPI.TestBooking
{
	// Token: 0x0200003B RID: 59
	public class Booker
	{
		// Token: 0x06000306 RID: 774 RVA: 0x00012CBC File Offset: 0x00010EBC
		public static CustomTestBookingRulesClass GetCustomRules(string binPath, string code_FindPotentialBookingsStart, string code_FindPotentialBookingsEnd, string code_FindPotentialBookingsMid)
		{
			CustomTestBookingRulesClass customTestBookingRulesClass;
			try
			{
				customTestBookingRulesClass = CustomTestBookingRulesClass.GetCustomRules();
				bool flag = customTestBookingRulesClass != null && customTestBookingRulesClass.NeedsRecompile(code_FindPotentialBookingsStart, code_FindPotentialBookingsEnd, code_FindPotentialBookingsMid);
				if (flag)
				{
					customTestBookingRulesClass = null;
				}
				bool flag2 = customTestBookingRulesClass == null && (!string.IsNullOrEmpty(code_FindPotentialBookingsStart) || !string.IsNullOrEmpty(code_FindPotentialBookingsMid) || !string.IsNullOrEmpty(code_FindPotentialBookingsEnd));
				if (flag2)
				{
					customTestBookingRulesClass = CustomTestBookingRulesClass.GetCustomRules(binPath, code_FindPotentialBookingsStart, code_FindPotentialBookingsEnd, code_FindPotentialBookingsMid);
				}
				return customTestBookingRulesClass;
			}
			catch
			{
				customTestBookingRulesClass = null;
			}
			return customTestBookingRulesClass;
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00012D38 File Offset: 0x00010F38
		public static List<PotentialTest> FindPotentialTestBookings(string binPath, int pid, int lucid, Test classTest, List<Accommodation> accommodations, out List<int> iconIdsToBookWith, out string emailBody, out List<PrivateNote> privateNotes, FindPotentialBookingsInfo findPotentialBookingsInfo)
		{
			IWebSettingsClientManager webSettingsClientManager = new WebSettingsClientManager();
			string settingValue = webSettingsClientManager.GetSettingValue<string>(Setting.TESTBOOKING_Assets);
			List<Asset> list = Asset.LoadAssets(settingValue);
			string settingValue2 = webSettingsClientManager.GetSettingValue<string>(Setting.TESTBOOKING_Rooms);
			List<Room> list2 = Room.LoadRooms(settingValue2, list);
			string settingValue3 = webSettingsClientManager.GetSettingValue<string>(Setting.TESTBOOKING_SpecialAccommodations);
			List<SpecialAccommodation> list3 = SpecialAccommodation.LoadSpecialAccommodations(settingValue3);
			string settingValue4 = webSettingsClientManager.GetSettingValue<string>(Setting.TESTBOOKING_Rules);
			List<Rule> list4 = Rule.FromXml(settingValue4);
			int settingValue5 = webSettingsClientManager.GetSettingValue<int>(Setting.TESTBOOKING_OverrideRoomPidForAvailability);
			string settingValue6 = webSettingsClientManager.GetSettingValue<string>(Setting.TESTBOOKING_code_FindPotentialBookingsStart);
			string settingValue7 = webSettingsClientManager.GetSettingValue<string>(Setting.TESTBOOKING_code_FindPotentialBookingsEnd);
			string settingValue8 = webSettingsClientManager.GetSettingValue<string>(Setting.TESTBOOKING_code_FindPotentialBookingsMid);
			findPotentialBookingsInfo.BufferMinutesPre = webSettingsClientManager.GetSettingValue<int>(Setting.TESTBOOKING_BufferMinutesPre);
			findPotentialBookingsInfo.BufferMinutesPost = webSettingsClientManager.GetSettingValue<int>(Setting.TESTBOOKING_BufferMinutesPost);
			return Booker.FindPotentialTestBookings(binPath, false, null, pid, lucid, classTest.StartDate.Date, classTest, accommodations, list, list2, list3, out emailBody, out iconIdsToBookWith, list4, settingValue5, settingValue6, settingValue7, settingValue8, out privateNotes, findPotentialBookingsInfo);
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00012E34 File Offset: 0x00011034
		public static List<PotentialTest> FindPotentialTestBookings(string binPath, bool debugMode, Page page, int pid, int lucid, DateTime dayToLookIn, Test classTest, List<Accommodation> accommodations, List<Asset> availableAssets, List<Room> availableRooms, List<SpecialAccommodation> specialAccommodations, out string emailBody, out List<int> iconIds, List<Rule> rules, int overrideRoomAvailabilityPid, string code_FindPotentialBookingsStart, string code_FindPotentialBookingsEnd, string code_FindPotentialBookingsMid, out List<PrivateNote> privateNotes, FindPotentialBookingsInfo findPotentialBookingsInfo)
		{
			return Booker.FindPotentialTestBookings(binPath, debugMode, page, pid, lucid, dayToLookIn, classTest, accommodations, availableAssets, availableRooms, specialAccommodations, out emailBody, out iconIds, rules, overrideRoomAvailabilityPid, code_FindPotentialBookingsStart, code_FindPotentialBookingsEnd, code_FindPotentialBookingsMid, out privateNotes, null, true, true, 0, findPotentialBookingsInfo);
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00012E74 File Offset: 0x00011074
		private static string LoadCampus(int lucid)
		{
			DatabaseLayer clockWork = DatabaseLayerFactory.ClockWork;
			string text = "SELECT campus FROM lucourses WHERE lucourseid=@lucid";
			DataTable dataTable = clockWork.ExecuteQuery(text, new DbParameter[] { clockWork.GetParameter("@lucid", DbType.Int32, lucid) });
			return (dataTable.Rows.Count > 0) ? dataTable.Rows[0][0].ToString().Trim() : "";
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00012EEC File Offset: 0x000110EC
		public static List<PotentialTest> FindPotentialTestBookings(string binPath, bool debugMode, Page page, int pid, int lucid, DateTime dayToLookIn, Test classTest, List<Accommodation> accommodations, List<Asset> availableAssets, List<Room> availableRooms0, List<SpecialAccommodation> specialAccommodations, out string emailBody, out List<int> iconIds, List<Rule> rules, int overrideRoomAvailabilityPid, string code_FindPotentialBookingsStart, string code_FindPotentialBookingsEnd, string code_FindPotentialBookingsMid, out List<PrivateNote> privateNotes, List<Booking> unavailableRoomBookings, bool loadRoomSchedules, bool applySpecialAccommodationRules, int appIdToIgnoreWhenCheckingStudentsSchedule, FindPotentialBookingsInfo findPotentialBookingsInfo)
		{
			BookingResults bookingResults;
			return Booker.FindPotentialTestBookings(binPath, debugMode, page, pid, lucid, dayToLookIn, classTest, accommodations, availableAssets, availableRooms0, specialAccommodations, out emailBody, out iconIds, rules, overrideRoomAvailabilityPid, code_FindPotentialBookingsStart, code_FindPotentialBookingsEnd, code_FindPotentialBookingsMid, out privateNotes, unavailableRoomBookings, loadRoomSchedules, applySpecialAccommodationRules, appIdToIgnoreWhenCheckingStudentsSchedule, findPotentialBookingsInfo, out bookingResults);
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00012F34 File Offset: 0x00011134
		public static List<PotentialTest> FindPotentialTestBookings(string binPath, bool debugMode, Page page, int pid, int lucid, DateTime dayToLookIn, Test classTest, List<Accommodation> accommodations, List<Asset> availableAssets, List<Room> availableRooms0, List<SpecialAccommodation> specialAccommodations, out string emailBody, out List<int> iconIds, List<Rule> rules, int overrideRoomAvailabilityPid, string code_FindPotentialBookingsStart, string code_FindPotentialBookingsEnd, string code_FindPotentialBookingsMid, out List<PrivateNote> privateNotes, List<Booking> unavailableRoomBookings, bool loadRoomSchedules, bool applySpecialAccommodationRules, int appIdToIgnoreWhenCheckingStudentsSchedule, FindPotentialBookingsInfo findPotentialBookingsInfo, out BookingResults bookingResults)
		{
			IWebSettingsClientManager webSettingsClientManager = new WebSettingsClientManager();
			int bufferMinutesPre = findPotentialBookingsInfo.BufferMinutesPre;
			int bufferMinutesPost = findPotentialBookingsInfo.BufferMinutesPost;
			string campus = Booker.LoadCampus(lucid);
			bookingResults = new BookingResults();
			bool flag = string.IsNullOrEmpty(campus) || !findPotentialBookingsInfo.RestrictByCampus;
			List<Room> list;
			if (flag)
			{
				list = new List<Room>(availableRooms0.Count);
				list.AddRange(availableRooms0);
			}
			else
			{
				list = availableRooms0.FindAll((Room eg) => eg.SupportsCampus(campus));
			}
			FindPotentialBookingInfo findPotentialBookingInfo = new FindPotentialBookingInfo(debugMode, pid, lucid, dayToLookIn, classTest, accommodations, availableAssets, list, specialAccommodations);
			CustomTestBookingRulesClass customRules = Booker.GetCustomRules(binPath, code_FindPotentialBookingsStart, code_FindPotentialBookingsEnd, code_FindPotentialBookingsMid);
			int num = 0;
			List<PotentialTest> list2 = new List<PotentialTest>();
			int num2 = 2;
			int num3 = 1;
			List<int> list3 = new List<int>();
			StringBuilder stringBuilder = new StringBuilder();
			int num4 = 0;
			Test test;
			if (applySpecialAccommodationRules)
			{
				test = Booker.ApplySpecialAccommodationRules(debugMode, pid, lucid, specialAccommodations, classTest, accommodations, out privateNotes, out stringBuilder, out list3);
				bool flag2 = test != null && test.BreakTime > 0;
				if (flag2)
				{
					test.EndDate = test.EndDate.AddMinutes((double)test.BreakTime);
				}
			}
			else
			{
				test = classTest;
				privateNotes = new List<PrivateNote>();
			}
			int duration = test.Duration;
			num4 = test.BreakTime;
			DateTime dateTime = new DateTime(test.StartDate.Year, test.StartDate.Month, test.StartDate.Day);
			bool settingValue = webSettingsClientManager.GetSettingValue<bool>(Setting.TESTBOOKING_IgnoreStudentTimetable);
			bool flag3 = settingValue;
			List<TimeTableItem> list4;
			if (flag3)
			{
				list4 = new List<TimeTableItem>();
			}
			else
			{
				list4 = Course.LoadTimetable(pid, lucid, classTest.StartDate.Date);
			}
			bool ignoreStudentsSchedule = findPotentialBookingsInfo.IgnoreStudentsSchedule;
			DataTable dataTable;
			if (ignoreStudentsSchedule)
			{
				dataTable = new DataTable();
			}
			else
			{
				dataTable = Booker.LoadStudentSchedule(pid, dateTime, appIdToIgnoreWhenCheckingStudentsSchedule);
			}
			bool flag4 = findPotentialBookingsInfo.IgnoreStudentAppointmentIds != null && findPotentialBookingsInfo.IgnoreStudentAppointmentIds.Count > 0;
			if (flag4)
			{
				List<DataRow> list5 = new List<DataRow>();
				foreach (int num5 in findPotentialBookingsInfo.IgnoreStudentAppointmentIds)
				{
					DataRow[] array = dataTable.Select("appointmentid=" + num5.ToString());
					foreach (DataRow dataRow in array)
					{
						list5.Add(dataRow);
					}
				}
				StringBuilder stringBuilder2 = new StringBuilder();
				foreach (DataRow dataRow2 in list5)
				{
					stringBuilder2.AppendFormat("{0},", dataRow2["appointmentid"].ToString());
					dataTable.Rows.Remove(dataRow2);
				}
				bool flag5 = list5.Count > 0;
				if (flag5)
				{
					CWLogger.Logger.Debug("TESTBOOK:FindPotentials:RemoveAppointmentsFromStudentsSchedule:pid={0}:lucid={1}:appidsRemoved={2}", pid.ToString(), lucid.ToString(), stringBuilder2.ToString());
				}
			}
			List<DateRange> list6 = DateRange.FromTable(dataTable);
			bool flag6 = list4.Count < 1;
			if (flag6)
			{
				CWLogger.Logger.Debug("TESTBOOK:FindPotentials:MissingTimetables:pid={0}:lucid={1}", pid.ToString(), lucid.ToString());
			}
			int num6 = Asset.GetMaxAccommodationLevel(availableAssets, accommodations);
			bool flag7 = num6 < 1;
			if (flag7)
			{
				num6 = 1;
			}
			iconIds = new List<int>();
			emailBody = "";
			StringBuilder stringBuilder3 = new StringBuilder();
			DateTime baseDate = new DateTime(2000, 1, 1);
			CWLogger.Logger.Debug("TESTBOOK:FindPotentials:Entry:pid={0}:lucid={1}:studentschedule={2}:othercoursestimetable={3}", new object[]
			{
				pid.ToString(),
				lucid.ToString(),
				stringBuilder3.ToString(),
				string.Join(", ", list4.ConvertAll<string>((TimeTableItem tti) => string.Format("{0}-{1} [{2} to {3}]", new object[]
				{
					tti.LuCourseId.ToString(),
					tti.DayOfWeek.ToString(),
					baseDate.AddMinutes((double)tti.StartMinutes).ToString("H:mm"),
					baseDate.AddMinutes((double)tti.EndMinutes).ToString("H:mm")
				})).ToArray())
			});
			List<Accommodation>[] array3 = new List<Accommodation>[num6];
			int i;
			int i2;
			for (i = num6 - 1; i >= 0; i = i2 - 1)
			{
				array3[i] = new List<Accommodation>();
				using (List<Accommodation>.Enumerator enumerator3 = accommodations.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						Accommodation acc = enumerator3.Current;
						Predicate<Accommodation> <>9__6;
						bool flag8 = i == 0 || availableAssets.Find(delegate(Asset aa)
						{
							List<Accommodation> accommodationsSupported = aa.AccommodationsSupported;
							Predicate<Accommodation> predicate2;
							if ((predicate2 = <>9__6) == null)
							{
								predicate2 = (<>9__6 = (Accommodation accs) => accs.Controlid == acc.Controlid && accs.Level == i + 1);
							}
							return accommodationsSupported.Find(predicate2) != null;
						}) != null;
						if (flag8)
						{
							array3[i].Add(new Accommodation(acc.Controlid, acc.Title, acc.LookupText, i + 1));
						}
					}
				}
				i2 = i;
			}
			List<List<Accommodation>> list7 = new List<List<Accommodation>>();
			for (int j = 0; j < array3.Length; j++)
			{
				bool flag9 = j == 0;
				if (flag9)
				{
					List<Accommodation> list8 = new List<Accommodation>();
					foreach (Accommodation accommodation in array3[j])
					{
						Accommodation accommodation2 = new Accommodation(accommodation.Controlid, accommodation.Title, accommodation.LookupText, accommodation.SubText, 1);
						list8.Add(accommodation2);
					}
					list7.Add(list8);
				}
				else
				{
					for (int k = 0; k < array3[j].Count; k++)
					{
						List<List<Accommodation>> list9 = new List<List<Accommodation>>();
						foreach (List<Accommodation> list10 in list7)
						{
							list9.Add(list10);
						}
						Accommodation accommodation3 = array3[j][k];
						foreach (List<Accommodation> list11 in list9)
						{
							List<Accommodation> list12 = new List<Accommodation>();
							foreach (Accommodation accommodation4 in list11)
							{
								Accommodation accommodation5 = new Accommodation(accommodation4.Controlid, accommodation4.Title, accommodation4.LookupText, accommodation4.SubText, accommodation4.Level);
								bool flag10 = accommodation5.Controlid == accommodation3.Controlid;
								if (flag10)
								{
									accommodation5.Level = j + 1;
								}
								list12.Add(accommodation5);
							}
							list7.Add(list12);
						}
					}
				}
			}
			try
			{
				CWLogger.Logger.Trace("FindPotentialTestBookings:LogAccommodationCombos:combos={0}", string.Join("\r\n • ", list7.ConvertAll<string>((List<Accommodation> a2) => string.Join(", ", a2.ConvertAll<string>((Accommodation attt) => string.Format("cid={0}; level={1}", attt.Controlid.ToString(), attt.Level.ToString())).ToArray())).ToArray()));
			}
			catch
			{
			}
			List<List<Asset>> list13 = new List<List<Asset>>();
			foreach (List<Accommodation> list14 in list7)
			{
				bool flag11 = list14.Count > 0;
				if (flag11)
				{
					List<Asset> list15 = Booker.FigureOutRequiredAssets(pid, lucid, availableAssets, list14);
					list13.Add(list15);
				}
			}
			bool flag12 = list13.Count < 1;
			if (flag12)
			{
				list13.Add(new List<Asset>());
			}
			CWLogger.Logger.Trace("FindPotentialTestBookings:LogAssetLevelsList:assetlevels={0}", string.Join("\r\n • ", list13.ConvertAll<string>((List<Asset> a2) => string.Join(", ", a2.ConvertAll<string>((Asset attt) => attt.AssetId).ToArray())).ToArray()));
			int count = list13.Count;
			for (int l = 0; l < count; l++)
			{
				List<Asset> list16 = list13[l];
				List<PotentialRoom> list17 = Booker.FigureOutRequiredRoomsInOrder(pid, lucid, list16, list, accommodations);
				bool flag13 = count > 0 && l < count - 1;
				if (flag13)
				{
					List<PotentialRoom> list18 = list17.FindAll((PotentialRoom rr) => rr.Room.RoomType == RoomType.RegularRoom);
					list17 = list18;
				}
				bool flag14 = overrideRoomAvailabilityPid > 0;
				AvailabilitySchedule availabilitySchedule;
				if (flag14)
				{
					availabilitySchedule = new AvailabilitySchedule(overrideRoomAvailabilityPid, PotentialRoom.GetRoomPids(list17), new List<int> { num2 }, dateTime, dateTime.AddDays(1.0).AddMinutes(-1.0));
				}
				else
				{
					availabilitySchedule = new AvailabilitySchedule(PotentialRoom.GetRoomPids(list17), new List<int> { num2 }, dateTime, dateTime.AddDays(1.0).AddMinutes(-1.0));
				}
				CWLogger.Logger.Trace("TESTBOOK:FindPotentials:LoadRoomAvailability:RoomsWithAvailability={0}", string.Join(", ", availabilitySchedule.Ranges.ConvertAll<string>((AvailabilityScheduleRange r) => r.ToStringDebug()).ToArray()));
				foreach (AvailabilityScheduleRange availabilityScheduleRange in availabilitySchedule.Ranges)
				{
					foreach (PotentialRoom potentialRoom in list17)
					{
						bool flag15 = potentialRoom.Room.RoomId == availabilityScheduleRange.Pid;
						if (flag15)
						{
							bool flag16 = potentialRoom.AvailabilityStartTimeForTheDay == DateTime.MinValue || availabilityScheduleRange.Start < potentialRoom.AvailabilityStartTimeForTheDay;
							if (flag16)
							{
								potentialRoom.AvailabilityStartTimeForTheDay = availabilityScheduleRange.Start;
							}
							bool flag17 = potentialRoom.AvailabilityEndTimeForTheDay == DateTime.MinValue || availabilityScheduleRange.End > potentialRoom.AvailabilityEndTimeForTheDay;
							if (flag17)
							{
								potentialRoom.AvailabilityEndTimeForTheDay = availabilityScheduleRange.End;
							}
						}
					}
				}
				DataTable dataTable2;
				if (loadRoomSchedules)
				{
					dataTable2 = Booker.LoadRoomSchedules(list17, dateTime);
				}
				else
				{
					dataTable2 = new DataTable();
				}
				List<DateRange> list19 = DateRange.FromTable(dataTable2);
				DataTable dataTable3 = Booker.LoadStudentTimetable(pid, lucid);
				bool flag18 = unavailableRoomBookings != null;
				if (flag18)
				{
					using (List<PotentialRoom>.Enumerator enumerator11 = list17.GetEnumerator())
					{
						while (enumerator11.MoveNext())
						{
							PotentialRoom proom = enumerator11.Current;
							List<Booking> list20 = unavailableRoomBookings.FindAll((Booking e) => e.Pid == proom.Room.RoomId);
							foreach (Booking booking in list20)
							{
								list19.Add(new DateRange(booking.Pid, booking.StartDateTime, booking.EndDateTime));
							}
						}
					}
				}
				CWLogger logger = CWLogger.Logger;
				string text = "TESTBOOK:FindPotentials:PreCheck:pid={0}:lucid={1}:AssetsReqd={2}:RoomsMatchingAssets:{3}";
				object[] array4 = new object[4];
				array4[0] = pid.ToString();
				array4[1] = lucid.ToString();
				array4[2] = string.Join(", ", list16.ConvertAll<string>((Asset asst) => asst.ToStringDebug()).ToArray());
				array4[3] = string.Join(", ", list17.ConvertAll<string>((PotentialRoom rm) => (rm.Room == null) ? "NULL" : rm.Room.ToStringDebug()).ToArray());
				logger.Debug(text, array4);
				emailBody = stringBuilder.ToString();
				iconIds = list3;
				bool flag19 = customRules != null;
				if (flag19)
				{
					Exception ex;
					object obj = customRules.FindPotentialBookingsStart(code_FindPotentialBookingsStart, code_FindPotentialBookingsEnd, code_FindPotentialBookingsMid, ref list2, ref rules, ref list16, ref list17, findPotentialBookingInfo, out ex, Array.Empty<object>());
				}
				int num7 = 0;
				foreach (Rule rule in rules)
				{
					num7++;
					DateTime dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, test.StartDate.Hour, test.StartDate.Minute, 0);
					DateTime dateTime3 = dateTime2.AddMinutes((double)duration);
					List<DateRange> list21 = new List<DateRange>();
					int num8 = 15;
					int num9 = 1;
					bool enforceOverlapWithClassTime = rule.EnforceOverlapWithClassTime;
					if (enforceOverlapWithClassTime)
					{
						num9 = 5;
					}
					bool flag20 = num9 > num3;
					if (flag20)
					{
						num3 = num9;
					}
					bool enforceOverlapWithClassTime2 = rule.EnforceOverlapWithClassTime;
					if (enforceOverlapWithClassTime2)
					{
						DateTime dateTime4 = classTest.StartDate;
						DateTime dateTime5 = dateTime4.AddMinutes((double)duration);
						while (dateTime5 >= classTest.EndDate)
						{
							list21.Add(new DateRange(dateTime4, dateTime5));
							dateTime4 = dateTime4.AddMinutes((double)(-(double)num8));
							dateTime5 = dateTime5.AddMinutes((double)(-(double)num8));
						}
					}
					else
					{
						for (int m = 0; m <= rule.MinutesPost; m += num8)
						{
							list21.Add(new DateRange(dateTime2.AddMinutes((double)m), dateTime3.AddMinutes((double)m)));
						}
						for (int n = 0; n <= rule.MinutesPre; n += num8)
						{
							list21.Add(new DateRange(dateTime2.AddMinutes((double)(-(double)n)), dateTime3.AddMinutes((double)(-(double)n))));
						}
						bool flag21 = rule.MinutesPost > 0 && rule.MinutesPre > 0 && num3 <= 1;
						if (flag21)
						{
							num3 = 10;
						}
						else
						{
							bool flag22 = (rule.MinutesPost > 0 || rule.MinutesPre > 0) && num3 <= 1;
							if (flag22)
							{
								num3 = 5;
							}
						}
					}
					List<PotentialTest> list22 = new List<PotentialTest>();
					List<PotentialTest> list23 = null;
					bool flag23 = customRules != null;
					if (flag23)
					{
						Exception ex;
						object obj = customRules.FindPotentialBookingsMid(code_FindPotentialBookingsStart, code_FindPotentialBookingsEnd, code_FindPotentialBookingsMid, 'a', ref list21, rule, ref list23, ref list2, ref rules, ref list16, ref list17, findPotentialBookingInfo, out ex, Array.Empty<object>());
					}
					List<PotentialRoom> list24 = new List<PotentialRoom>();
					foreach (PotentialRoom potentialRoom2 in list17)
					{
						Room room2 = potentialRoom2.Room;
						bool flag24 = potentialRoom2.Room.RoomType == RoomType.VirtualRoom || potentialRoom2.Room.RoomType == RoomType.SuperVirtualRoom;
						bool flag25 = rule.IncludeNonVirtualRooms && !flag24;
						PotentialRoom potentialRoom3;
						if (flag25)
						{
							potentialRoom3 = potentialRoom2;
						}
						else
						{
							bool flag26 = rule.IncludeVirtualRooms && flag24;
							if (flag26)
							{
								potentialRoom3 = potentialRoom2;
							}
							else
							{
								potentialRoom3 = null;
							}
						}
						bool flag27 = potentialRoom3 != null && !rule.RoomIdsToExclud.Contains(potentialRoom3.Room.RoomId);
						if (flag27)
						{
							list24.Add(potentialRoom3);
						}
					}
					CWLogger logger2 = CWLogger.Logger;
					string text2 = "TESTBOOK:FindPotentials:EvaluateRule:RuleCounter={0}:pid={1}:lucid={2}:overlapclasstime={3}:NonVirtualRooms={4}:VirtualRooms={5}:TimesToInvestigate={6}:Rooms={7}:currentlevel={8}";
					object[] array5 = new object[9];
					array5[0] = num7.ToString();
					array5[1] = pid.ToString();
					array5[2] = lucid.ToString();
					array5[3] = rule.EnforceOverlapWithClassTime.ToString();
					array5[4] = rule.IncludeNonVirtualRooms.ToString();
					array5[5] = rule.IncludeVirtualRooms.ToString();
					array5[6] = string.Join(", ", list21.ConvertAll<string>((DateRange dr) => string.Format("{0} to {1}", dr.StartDate.ToString("yyyy-MM-dd H:mm"), dr.EndDate.ToString("H:mm"))).ToArray());
					array5[7] = string.Join(", ", list24.ConvertAll<string>((PotentialRoom rm) => string.Format("{0}-{1} . AvailabilityMinMax={2} to {3}", new object[]
					{
						(rm.Room == null) ? "NULL" : rm.Room.Title,
						(rm.Room == null) ? "NULL" : rm.Room.RoomId.ToString(),
						rm.AvailabilityStartTimeForTheDay.ToString("H:mm"),
						rm.AvailabilityEndTimeForTheDay.ToString("H:mm")
					})).ToArray());
					array5[8] = l.ToString();
					logger2.Debug(text2, array5);
					foreach (PotentialRoom potentialRoom4 in list24)
					{
						Room room = potentialRoom4.Room;
						bool isVirtualRoom = potentialRoom4.Room.IsVirtualRoom;
						List<PotentialTest> list25 = new List<PotentialTest>();
						bool flag28 = isVirtualRoom;
						if (flag28)
						{
							foreach (DateRange dateRange in list21)
							{
								DateTime sd2 = dateRange.StartDate;
								DateTime ed2 = dateRange.EndDate;
								bool flag29 = potentialRoom4.IsAvailableByStartAndEndofDayAvailabilityTimes(sd2, ed2);
								bool flag30 = !TimeTableItem.Overlaps(list4, sd2, ed2);
								bool flag31 = flag30;
								if (flag31)
								{
									bookingResults.FailedTimetableCheck = new bool?(false);
								}
								else
								{
									bool flag32 = bookingResults.FailedTimetableCheck == null;
									if (flag32)
									{
										bookingResults.FailedTimetableCheck = new bool?(true);
									}
								}
								bool flag33 = list6.Exists((DateRange ss) => ss.Intersects(sd2, ed2));
								bool flag34 = !flag33;
								if (flag34)
								{
									bookingResults.StudentIsDoubleBooked = new bool?(false);
								}
								else
								{
									bool flag35 = bookingResults.StudentIsDoubleBooked == null;
									if (flag35)
									{
										bookingResults.StudentIsDoubleBooked = new bool?(true);
									}
								}
								bool flag36 = flag30 && !flag33;
								if (flag36)
								{
									bool flag37 = flag29;
									if (flag37)
									{
										PotentialTest potentialTest = new PotentialTest(num++, sd2, ed2, room, true);
										potentialTest.AddMethodFoundNote("Virtual room - ok to double book");
										potentialTest.AddMethodFoundNote("Passed room availability & timetable checks");
										potentialTest.AddMethodFoundNote("Rule #{0} of {1} [{2}]", new string[]
										{
											num7.ToString(),
											rules.Count.ToString(),
											rule.ToString()
										});
										list25.Add(potentialTest);
									}
									else
									{
										bool shiftTimeToMatchEndOfDay = rule.ShiftTimeToMatchEndOfDay;
										if (shiftTimeToMatchEndOfDay)
										{
											bool flag38 = potentialRoom4.AvailabilityEndTimeForTheDay != DateTime.MinValue && potentialRoom4.AvailabilityEndTimeForTheDay < ed2;
											if (flag38)
											{
												DateTime[] array6 = new DateTime[] { potentialRoom4.AvailabilityEndTimeForTheDay, ed2 };
												TimeSpan timeSpan = array6[1] - array6[0];
												DateTime dateTime6 = sd2.AddMinutes(-timeSpan.TotalMinutes);
												DateTime dateTime7 = ed2.AddMinutes(-timeSpan.TotalMinutes);
												bool flag39 = potentialRoom4.IsAvailableByStartAndEndofDayAvailabilityTimes(dateTime6, dateTime7);
												if (flag39)
												{
													PotentialTest potentialTest2 = new PotentialTest(num++, dateTime6, dateTime7, room, true);
													potentialTest2.AddMethodFoundNote("Virtual room - ok to double book");
													potentialTest2.AddMethodFoundNote("Passed room availability & timetable checks");
													potentialTest2.AddMethodFoundNote("Rule #{0} of {1} [{2}]", new string[]
													{
														num7.ToString(),
														rules.Count.ToString(),
														rule.ToString()
													});
													potentialTest2.AddMethodFoundNote("Shift back end of day time availability (room end time={0})", new string[] { potentialRoom4.AvailabilityEndTimeForTheDay.ToString("yyyy-MM-dd h:mm tt") });
													list25.Add(potentialTest2);
													privateNotes.Add(new PrivateNote(string.Format("Moved from {0} to {1} due to end of day.", classTest.StartDate.ToString("h:mm tt"), dateTime6.ToString("h:mm tt"))));
												}
											}
										}
										else
										{
											bool flag40 = potentialRoom4.AvailabilityStartTimeForTheDay != DateTime.MinValue && potentialRoom4.AvailabilityStartTimeForTheDay > sd2;
											if (flag40)
											{
												DateTime[] array7 = new DateTime[] { potentialRoom4.AvailabilityStartTimeForTheDay, sd2 };
												TimeSpan timeSpan2 = array7[0] - array7[1];
												DateTime dateTime8 = sd2.AddMinutes(timeSpan2.TotalMinutes);
												DateTime dateTime9 = ed2.AddMinutes(timeSpan2.TotalMinutes);
												bool flag41 = potentialRoom4.IsAvailableByStartAndEndofDayAvailabilityTimes(dateTime8, dateTime9);
												if (flag41)
												{
													PotentialTest potentialTest3 = new PotentialTest(num++, dateTime8, dateTime9, room, true);
													potentialTest3.AddMethodFoundNote("Virtual room - ok to double book");
													potentialTest3.AddMethodFoundNote("Passed room availability & timetable checks");
													potentialTest3.AddMethodFoundNote("Rule #{0} of {1} [{2}]", new string[]
													{
														num7.ToString(),
														rules.Count.ToString(),
														rule.ToString()
													});
													potentialTest3.AddMethodFoundNote("Shift forward start of day time availability (room start time={0})", new string[] { potentialRoom4.AvailabilityStartTimeForTheDay.ToString("yyyy-MM-dd h:mm tt") });
													list25.Add(potentialTest3);
													privateNotes.Add(new PrivateNote(string.Format("Moved from {0} to {1} due to start of day.", classTest.StartDate.ToString("h:mm tt"), dateTime8.ToString("h:mm tt"))));
												}
											}
										}
									}
								}
							}
						}
						else
						{
							foreach (DateRange dateRange2 in list21)
							{
								DateTime sd = dateRange2.StartDate;
								DateTime ed = dateRange2.EndDate;
								bool flag42 = !TimeTableItem.Overlaps(list4, sd, ed);
								bool flag43 = flag42;
								if (flag43)
								{
									bookingResults.FailedTimetableCheck = new bool?(false);
								}
								else
								{
									bool flag44 = bookingResults.FailedTimetableCheck == null;
									if (flag44)
									{
										bookingResults.FailedTimetableCheck = new bool?(true);
									}
								}
								List<List<DateRange>> list26 = new List<List<DateRange>>();
								List<DateRange> list27 = new List<DateRange>();
								list26.Add(list27);
								bool flag45 = flag42 || !rule.ShiftTimeAroundTimetable;
								if (flag45)
								{
									list27.Add(dateRange2);
								}
								else
								{
									int num10 = Convert.ToInt32((ed - sd).TotalMinutes);
									DateTime dateTime10 = sd;
									while (dateTime10 <= sd.Date.AddHours(23.0))
									{
										list27.Add(new DateRange(dateTime10, dateTime10.AddMinutes((double)num10)));
										dateTime10 = dateTime10.AddMinutes(15.0);
									}
									List<DateRange> list28 = new List<DateRange>();
									dateTime10 = sd;
									while (dateTime10 >= sd.Date.AddHours(7.0))
									{
										list28.Add(new DateRange(dateTime10, dateTime10.AddMinutes((double)num10)));
										dateTime10 = dateTime10.AddMinutes(-15.0);
									}
									bool flag46 = list28.Count > 0;
									if (flag46)
									{
										list26.Add(list28);
									}
								}
								Predicate<DateRange> <>9__17;
								foreach (List<DateRange> list29 in list26)
								{
									bool flag47 = false;
									foreach (DateRange dateRange3 in list29)
									{
										bool flag48 = rule.ShiftTimeToMatchStartOfDay && dateRange3.StartDate < potentialRoom4.AvailabilityStartTimeForTheDay;
										if (flag48)
										{
											TimeSpan timeSpan3 = dateRange3.EndDate - dateRange3.StartDate;
											dateRange3.StartDate = new DateTime(dateRange3.StartDate.Year, dateRange3.StartDate.Month, dateRange3.StartDate.Day, potentialRoom4.AvailabilityStartTimeForTheDay.Hour, potentialRoom4.AvailabilityStartTimeForTheDay.Minute, 0);
											dateRange3.EndDate = dateRange3.StartDate.AddMinutes(timeSpan3.TotalMinutes);
										}
										else
										{
											bool flag49 = rule.ShiftTimeToMatchEndOfDay && dateRange3.EndDate > potentialRoom4.AvailabilityEndTimeForTheDay;
											if (flag49)
											{
												TimeSpan timeSpan4 = dateRange3.EndDate - dateRange3.StartDate;
												dateRange3.EndDate = new DateTime(dateRange3.EndDate.Year, dateRange3.EndDate.Month, dateRange3.EndDate.Day, potentialRoom4.AvailabilityEndTimeForTheDay.Hour, potentialRoom4.AvailabilityEndTimeForTheDay.Minute, 0);
												dateRange3.StartDate = dateRange3.EndDate.AddMinutes(-timeSpan4.TotalMinutes);
											}
										}
										sd = dateRange3.StartDate;
										ed = dateRange3.EndDate;
										flag42 = !TimeTableItem.Overlaps(list4, sd, ed);
										bool flag50 = flag42;
										if (flag50)
										{
											bookingResults.FailedTimetableCheck = new bool?(false);
										}
										else
										{
											bool flag51 = bookingResults.FailedTimetableCheck == null;
											if (flag51)
											{
												bookingResults.FailedTimetableCheck = new bool?(true);
											}
										}
										List<DateRange> list30 = list6;
										Predicate<DateRange> predicate;
										if ((predicate = <>9__17) == null)
										{
											predicate = (<>9__17 = (DateRange ss) => ss.Intersects(sd, ed));
										}
										bool flag52 = list30.Exists(predicate);
										bool flag53 = !flag52;
										if (flag53)
										{
											bookingResults.StudentIsDoubleBooked = new bool?(false);
										}
										else
										{
											bool flag54 = bookingResults.StudentIsDoubleBooked == null;
											if (flag54)
											{
												bookingResults.StudentIsDoubleBooked = new bool?(true);
											}
										}
										DateTime sdWithBuffer = sd.AddMinutes((double)(-(double)bufferMinutesPre));
										DateTime edWithBuffer = ed.AddMinutes((double)bufferMinutesPost);
										bool flag55 = list19.Exists((DateRange rs) => rs.Scope == room.RoomId && rs.Intersects(sdWithBuffer, edWithBuffer));
										bool flag56 = !flag55;
										if (flag56)
										{
											bookingResults.RoomIsDoubleBooked = new bool?(false);
										}
										else
										{
											bool flag57 = bookingResults.RoomIsDoubleBooked == null;
											if (flag57)
											{
												bookingResults.RoomIsDoubleBooked = new bool?(true);
											}
										}
										CWLogger.Logger.Debug("TESTBOOK:FindPotentials:EvaluateNonVirtualRoom_TimeToInvestigate:pid={0}:lucid={1}:time={2} to {3}:passedtimetablecheck={4}:studentdoublebooked={5},roomdoublebooked={6}", new object[]
										{
											pid.ToString(),
											lucid.ToString(),
											sd.ToString("yyyy-MM-dd H:mm"),
											ed.ToString("H:mm"),
											flag42.ToString(),
											flag52.ToString(),
											flag55.ToString()
										});
										bool flag58 = flag42 && !flag52 && !flag55;
										if (flag58)
										{
											foreach (AvailabilityScheduleRange availabilityScheduleRange2 in availabilitySchedule.Ranges)
											{
												bool flag59 = availabilityScheduleRange2.Pid == room.RoomId;
												if (flag59)
												{
													bool flag60 = availabilityScheduleRange2.Start <= sd && availabilityScheduleRange2.End >= ed;
													if (flag60)
													{
														PotentialTest potentialTest4 = new PotentialTest(num++, sd, ed, room, false);
														potentialTest4.AddMethodFoundNote("NON virtual room - NOT ok to double book");
														potentialTest4.AddMethodFoundNote("Passed student schedule & timetable & room availability checks");
														potentialTest4.AddMethodFoundNote("Rule #{0} of {1} [{2}]", new string[]
														{
															num7.ToString(),
															rules.Count.ToString(),
															rule.ToString()
														});
														list25.Add(potentialTest4);
														bookingResults.NoRoomAvailability = new bool?(false);
														flag47 = true;
													}
												}
												bool flag61 = num9 > 0 && list25.Count > num9;
												if (flag61)
												{
													break;
												}
											}
											bool flag62 = bookingResults.NoRoomAvailability == null;
											if (flag62)
											{
												bookingResults.NoRoomAvailability = new bool?(true);
											}
											bool flag63 = num9 > 0 && list25.Count > num9;
											if (flag63)
											{
												break;
											}
										}
										bool flag64 = num9 > 0 && list25.Count > num9;
										if (flag64)
										{
											break;
										}
									}
									bool flag65 = flag47;
									if (flag65)
									{
										break;
									}
								}
							}
						}
						bool flag66 = customRules != null;
						if (flag66)
						{
							Exception ex;
							object obj = customRules.FindPotentialBookingsMid(code_FindPotentialBookingsStart, code_FindPotentialBookingsEnd, code_FindPotentialBookingsMid, 'd', ref list21, rule, ref list25, ref list2, ref rules, ref list16, ref list17, findPotentialBookingInfo, out ex, Array.Empty<object>());
						}
						foreach (PotentialTest potentialTest5 in list25)
						{
							list22.Add(potentialTest5);
						}
						bool flag67 = num9 > 0 && list22.Count > num9;
						if (flag67)
						{
							break;
						}
					}
					foreach (PotentialTest potentialTest6 in list22)
					{
						list2.Add(potentialTest6);
					}
					bool flag68 = num9 > 0 && list2.Count > num9;
					if (flag68)
					{
						break;
					}
				}
				bool flag69 = customRules != null;
				if (flag69)
				{
					Exception ex;
					object obj = customRules.FindPotentialBookingsEnd(code_FindPotentialBookingsStart, code_FindPotentialBookingsEnd, code_FindPotentialBookingsMid, ref list2, ref rules, ref list16, ref list17, findPotentialBookingInfo, out ex, Array.Empty<object>());
				}
				bool flag70 = list2.Count > 0;
				if (flag70)
				{
					break;
				}
			}
			int num11 = list2.Count - num3;
			bool flag71 = num11 > 0;
			if (flag71)
			{
				for (int num12 = 0; num12 < num11; num12++)
				{
					bool flag72 = list2.Count > 0;
					if (flag72)
					{
						list2.RemoveAt(list2.Count - 1);
					}
				}
			}
			bool flag73 = num4 > 0;
			if (flag73)
			{
				foreach (PotentialTest potentialTest7 in list2)
				{
					potentialTest7.Test.BreakTime = num4;
				}
			}
			CWLogger logger3 = CWLogger.Logger;
			string text3 = "TESTBOOK:FindPotentials:ReturnPotentialTests:pid={0}:lucid={1}:bookingresults.noroomavailability={2}:PotentialTests={3}";
			object[] array8 = new object[4];
			array8[0] = pid.ToString();
			array8[1] = lucid.ToString();
			array8[2] = ((bookingResults == null || bookingResults.NoRoomAvailability == null) ? "NULL" : bookingResults.NoRoomAvailability.ToString());
			array8[3] = string.Join(", ", list2.ConvertAll<string>((PotentialTest pt) => pt.ToStringDebug()).ToArray());
			logger3.Debug(text3, array8);
			return list2;
		}

		// Token: 0x0600030C RID: 780 RVA: 0x000151C0 File Offset: 0x000133C0
		public static Test ApplySpecialAccommodationRules(bool debugMode, int pid, int lucid, List<SpecialAccommodation> specialAccommodations, Test classTest, List<Accommodation> accommodationsToUse, out List<PrivateNote> privateNotes, out StringBuilder emailBodySb, out List<int> iconsToBookWith)
		{
			privateNotes = new List<PrivateNote>();
			iconsToBookWith = new List<int>();
			emailBodySb = new StringBuilder();
			int num = classTest.Duration;
			Test test = new Test(classTest.StartDate, classTest.EndDate, classTest.Room);
			int num2 = num;
			specialAccommodations.Sort((SpecialAccommodation s1, SpecialAccommodation s2) => s1.SpecialAccommodationTypeOrder.CompareTo(s2.SpecialAccommodationTypeOrder));
			foreach (SpecialAccommodation specialAccommodation in specialAccommodations)
			{
				bool flag = specialAccommodation.SpecialAccommodationType == SpecialAccommodationType.SnapTime;
				if (flag)
				{
					string arg = specialAccommodation.GetArg("rules", "");
					bool flag2 = !string.IsNullOrEmpty(arg);
					if (flag2)
					{
						string text = "2000-01-01 ";
						string[] array = arg.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
						foreach (string text2 in array)
						{
							int num3 = text2.LastIndexOf('=');
							bool flag3 = num3 > 0;
							if (flag3)
							{
								string text3 = text2.Substring(0, num3);
								string text4 = text2.Substring(num3 + 1).Trim();
								int num4 = 0;
								bool flag4 = text4.StartsWith("n", StringComparison.OrdinalIgnoreCase);
								if (flag4)
								{
									text4 = text4.Substring(1);
									num4 = 1;
								}
								else
								{
									bool flag5 = text4.StartsWith("p", StringComparison.OrdinalIgnoreCase);
									if (flag5)
									{
										text4 = text4.Substring(1);
										num4 = -1;
									}
								}
								bool flag6 = text4.Length <= 2;
								if (flag6)
								{
									text4 += ":00";
								}
								string text5 = text + text4;
								DateTime dateTime = new DateTime(2000, 1, 1, test.StartDate.Hour, test.StartDate.Minute, 0);
								DateTime dateTime2;
								bool flag7 = DateTime.TryParse(text5, out dateTime2);
								if (flag7)
								{
									bool flag8 = text3.StartsWith("<=");
									if (flag8)
									{
										string text6 = text3.Substring(2).Trim();
										bool flag9 = text6.Length <= 2;
										if (flag9)
										{
											text6 += ":00";
										}
										text6 = text + text6;
										DateTime dateTime3;
										bool flag10 = DateTime.TryParse(text6, out dateTime3);
										if (flag10)
										{
											bool flag11 = dateTime <= dateTime3;
											if (flag11)
											{
												test.ShiftToStartAt(num4, dateTime2.Hour, dateTime2.Minute);
												break;
											}
										}
									}
									else
									{
										bool flag12 = text3.StartsWith("<");
										if (flag12)
										{
											string text6 = text3.Substring(1).Trim();
											bool flag13 = text6.Length <= 2;
											if (flag13)
											{
												text6 += ":00";
											}
											text6 = text + text6;
											DateTime dateTime3;
											bool flag14 = DateTime.TryParse(text6, out dateTime3);
											if (flag14)
											{
												bool flag15 = dateTime < dateTime3;
												if (flag15)
												{
													test.ShiftToStartAt(num4, dateTime2.Hour, dateTime2.Minute);
													break;
												}
											}
										}
										else
										{
											bool flag16 = text3.StartsWith(">=");
											if (flag16)
											{
												string text6 = text3.Substring(2).Trim();
												bool flag17 = text6.Length <= 2;
												if (flag17)
												{
													text6 += ":00";
												}
												text6 = text + text6;
												DateTime dateTime3;
												bool flag18 = DateTime.TryParse(text6, out dateTime3);
												if (flag18)
												{
													bool flag19 = dateTime >= dateTime3;
													if (flag19)
													{
														test.ShiftToStartAt(num4, dateTime2.Hour, dateTime2.Minute);
														break;
													}
												}
											}
											else
											{
												bool flag20 = text3.StartsWith(">");
												if (flag20)
												{
													string text6 = text3.Substring(1).Trim();
													bool flag21 = text6.Length <= 2;
													if (flag21)
													{
														text6 += ":00";
													}
													text6 = text + text6;
													DateTime dateTime3;
													bool flag22 = DateTime.TryParse(text6, out dateTime3);
													if (flag22)
													{
														bool flag23 = dateTime > dateTime3;
														if (flag23)
														{
															test.ShiftToStartAt(num4, dateTime2.Hour, dateTime2.Minute);
															break;
														}
													}
												}
												else
												{
													bool flag24 = text3.StartsWith("=");
													if (flag24)
													{
														string text6 = text3.Substring(1).Trim();
														bool flag25 = text6.Length <= 2;
														if (flag25)
														{
															text6 += ":00";
														}
														text6 = text + text6;
														DateTime dateTime3;
														bool flag26 = DateTime.TryParse(text6, out dateTime3);
														if (flag26)
														{
															bool flag27 = dateTime == dateTime3;
															if (flag27)
															{
																test.ShiftToStartAt(num4, dateTime2.Hour, dateTime2.Minute);
																break;
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
				else
				{
					int cid = specialAccommodation.ControlId;
					Accommodation accommodation = accommodationsToUse.Find((Accommodation e) => e.Controlid == cid);
					bool flag28 = accommodation != null && !string.IsNullOrEmpty(specialAccommodation.ControlIdSpecificValue);
					if (flag28)
					{
						bool flag29 = string.IsNullOrEmpty(accommodation.LookupText) || accommodation.LookupText.IndexOf(specialAccommodation.ControlIdSpecificValue, StringComparison.OrdinalIgnoreCase) < 0 || (!string.IsNullOrEmpty(accommodation.SubText) && accommodation.SubText.IndexOf(specialAccommodation.ControlIdSpecificValue, StringComparison.OrdinalIgnoreCase) >= 0);
						if (flag29)
						{
							accommodation = null;
						}
					}
					bool flag30 = accommodation == null && specialAccommodation.SpecialAccommodationType == SpecialAccommodationType.Breaks;
					if (flag30)
					{
						int secondCid = specialAccommodation.GetArgInt("secondcid", 0);
						bool flag31 = secondCid > 0;
						if (flag31)
						{
							accommodation = accommodationsToUse.Find((Accommodation e) => e.Controlid == secondCid);
							bool flag32 = accommodation != null;
							if (flag32)
							{
								accommodation.LookupText = "";
								accommodation.Title = "";
							}
						}
					}
					bool flag33 = accommodation != null || specialAccommodation.SpecialAccommodationType == SpecialAccommodationType.StartEndOfDaySlide;
					if (flag33)
					{
						bool flag34 = accommodation != null;
						double num5;
						if (flag34)
						{
							num5 = Accommodation.ExtractNumber(accommodation.Title);
							bool flag35 = num5 <= 0.0;
							if (flag35)
							{
								num5 = Accommodation.ExtractNumber(accommodation.LookupText);
							}
						}
						else
						{
							num5 = 0.0;
						}
						bool flag36 = specialAccommodation.SpecialAccommodationType == SpecialAccommodationType.Extra_Time;
						if (flag36)
						{
							int num6 = Booker.CalculateExtraTime(classTest, test, accommodationsToUse, specialAccommodation, num5, accommodation);
							bool flag37 = num6 > 0;
							if (flag37)
							{
								int num7 = num6;
								string text7 = specialAccommodation.GetArg("overridebookingnote", "Added extra time ({0})");
								bool flag38 = num7 > num2;
								if (flag38)
								{
									DateTime dateTime4 = test.StartDate.AddMinutes((double)num7);
									num = num7;
									num2 = num;
									test.EndDate = dateTime4;
									string durationDescription = Booker.GetDurationDescription(num6 - classTest.Duration);
									privateNotes.Add(new PrivateNote(string.Format(text7, durationDescription)));
									CWLogger.Logger.Trace("TESTBOOK:FindPotentials:ApplySpecialAccommodationRules:ExtraTime:pid={0}:lucid={1}:extra time amount={2}:extratimeminutes:{3}", new object[]
									{
										pid.ToString(),
										lucid.ToString(),
										num5.ToString(),
										num6.ToString()
									});
								}
							}
						}
						else
						{
							bool flag39 = specialAccommodation.SpecialAccommodationType == SpecialAccommodationType.Breaks;
							if (flag39)
							{
								int num8 = Booker.CalculateBreakTime(test, accommodationsToUse, test.Duration, specialAccommodation, num5, accommodation);
								bool flag40 = num8 > 0 && num8 > test.BreakTime;
								if (flag40)
								{
									string text7 = specialAccommodation.GetArg("overridebookingnote", "Applied break time of {0} minutes");
									test.BreakTime = num8;
									privateNotes.Add(new PrivateNote(string.Format("Applied break time of {0} minutes", num8.ToString())));
								}
								if (debugMode)
								{
								}
							}
							else
							{
								bool flag41 = specialAccommodation.SpecialAccommodationType == SpecialAccommodationType.AddIcon;
								if (flag41)
								{
									int argInt = specialAccommodation.GetArgInt("iconnum", 0);
									bool flag42 = argInt > 0;
									if (flag42)
									{
										iconsToBookWith.Add(argInt);
									}
									if (debugMode)
									{
									}
								}
								else
								{
									bool flag43 = specialAccommodation.SpecialAccommodationType == SpecialAccommodationType.DaysRest;
									if (flag43)
									{
										Test test2 = Booker.CalculateDaysRest(pid, specialAccommodation, num5, test);
										bool flag44 = test2 != null && (test.StartDate != test2.StartDate || test.EndDate != test2.EndDate);
										if (flag44)
										{
											string text7 = specialAccommodation.GetArg("overridebookingnote", "Changed day from {0} at {1} to {2} at {3} due to days-rest");
											privateNotes.Add(new PrivateNote(string.Format(text7, new object[]
											{
												test.StartDate.ToString("yyyy-MM-dd"),
												test.StartDate.ToString("h:mm tt"),
												test2.StartDate.ToString("yyyy-MM-dd"),
												test2.StartDate.ToString("h:mm tt")
											})));
											test = test2;
										}
									}
									else
									{
										bool flag45 = specialAccommodation.SpecialAccommodationType == SpecialAccommodationType.MaxPerDay;
										if (flag45)
										{
											Test test3 = Booker.CalculateMaxPerDay(pid, specialAccommodation, num5, test);
											bool flag46 = test3 != null && (test.StartDate != test3.StartDate || test.EndDate != test3.EndDate);
											if (flag46)
											{
												string text7 = specialAccommodation.GetArg("overridebookingnote", "Changed day from {0} at {1} to {2} at {3} due to max per day");
												privateNotes.Add(new PrivateNote(string.Format(text7, new object[]
												{
													test.StartDate.ToString("yyyy-MM-dd"),
													test.StartDate.ToString("h:mm tt"),
													test3.StartDate.ToString("yyyy-MM-dd"),
													test3.StartDate.ToString("h:mm tt")
												})));
												test = test3;
											}
										}
										else
										{
											bool flag47 = specialAccommodation.SpecialAccommodationType == SpecialAccommodationType.CantBookOnline;
											if (flag47)
											{
												return null;
											}
											bool flag48 = specialAccommodation.SpecialAccommodationType == SpecialAccommodationType.EmailCoordinator;
											if (flag48)
											{
												bool flag49 = emailBodySb.Length > 0;
												if (flag49)
												{
													emailBodySb.Append(Environment.NewLine);
												}
												emailBodySb.Append("• ");
												emailBodySb.Append(accommodation.Title);
											}
											else
											{
												bool flag50 = specialAccommodation.SpecialAccommodationType == SpecialAccommodationType.TimeOfDay;
												if (flag50)
												{
													Test test4 = Booker.CalculateTimeOfDay(specialAccommodation, num5, test);
													bool flag51 = test4 != null && (test.StartDate != test4.StartDate || test.EndDate != test4.EndDate);
													if (flag51)
													{
														string text7 = specialAccommodation.GetArg("overridebookingnote", "Moved from {0} at {1} to {2} at {3} due to time-of-day accommodation");
														bool flag52 = test.StartDate.Date != test4.StartDate.Date;
														if (flag52)
														{
															privateNotes.Add(new PrivateNote(string.Format(text7, new object[]
															{
																test.StartDate.ToString("MMM d"),
																test.StartDate.ToString("h:mm tt"),
																test4.StartDate.ToString("MMM d"),
																test4.StartDate.ToString("h:mm tt")
															})));
														}
														else
														{
															privateNotes.Add(new PrivateNote(string.Format(text7, new object[]
															{
																test.StartDate.ToString("MMM d"),
																test.StartDate.ToString("h:mm tt"),
																test4.StartDate.ToString("MMM d"),
																test4.StartDate.ToString("h:mm tt")
															})));
														}
														test = test4;
													}
												}
												else
												{
													bool flag53 = specialAccommodation.SpecialAccommodationType == SpecialAccommodationType.StartEndOfDaySlide;
													if (flag53)
													{
														int num9;
														Test test5 = Booker.CalculateStartOfDayOrEndOfDaySlide(specialAccommodation, test, classTest, out num9);
														bool flag54 = num9 < 0;
														if (flag54)
														{
															string text7 = specialAccommodation.GetArg("overridebookingnotemoveforward", "Moved from {0} to {1} due to end of day.");
															privateNotes.Add(new PrivateNote(string.Format(text7, test.StartDate.ToString("h:mm tt"), test5.StartDate.ToString("h:mm tt"))));
														}
														else
														{
															bool flag55 = num9 > 0;
															if (flag55)
															{
																string text7 = specialAccommodation.GetArg("overridebookingnotemovebackward", "Moved from {0} to {1} due to start of day.");
																privateNotes.Add(new PrivateNote(string.Format(text7, test.StartDate.ToString("h:mm tt"), test5.StartDate.ToString("h:mm tt"))));
															}
														}
														test = test5;
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			return test;
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00015F24 File Offset: 0x00014124
		public static string GetDurationDescription(int tmins)
		{
			int num = (int)(Convert.ToDouble(tmins) / 60.0);
			int num2 = tmins - num * 60;
			string text = "";
			bool flag = num == 1;
			if (flag)
			{
				text = "1 hour";
				bool flag2 = num2 > 0;
				if (flag2)
				{
					text += "; ";
				}
			}
			else
			{
				bool flag3 = num > 1;
				if (flag3)
				{
					text = num.ToString() + " hours";
					bool flag4 = num2 > 0;
					if (flag4)
					{
						text += "; ";
					}
				}
			}
			bool flag5 = num2 == 1;
			if (flag5)
			{
				text += "1 minute";
			}
			else
			{
				bool flag6 = num2 > 1;
				if (flag6)
				{
					text = text + num2.ToString() + " minutes";
				}
			}
			return text;
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00015FF0 File Offset: 0x000141F0
		public static Test CalculateStartOfDayOrEndOfDaySlide(SpecialAccommodation acc, Test targetTest, Test classTest, out int shiftedResult)
		{
			string arg = acc.GetArg("starttime", "");
			string arg2 = acc.GetArg("endtime", "");
			DateTime startDate = targetTest.StartDate;
			DateTime dateTime = targetTest.EndDate;
			bool flag = targetTest.BreakTime > 0;
			if (flag)
			{
				dateTime = dateTime.AddMinutes((double)targetTest.BreakTime);
			}
			shiftedResult = 0;
			bool flag2 = !string.IsNullOrEmpty(arg);
			if (flag2)
			{
				DateTime dateTime2;
				bool flag3 = DateTime.TryParse(string.Format("{0} {1}", targetTest.StartDate.ToString("yyyy-MM-dd"), arg), out dateTime2);
				if (flag3)
				{
					bool flag4 = startDate < dateTime2;
					if (flag4)
					{
						int duration = targetTest.Duration;
						Test test = new Test(dateTime2, targetTest.EndDate, targetTest.Room);
						test.BreakTime = targetTest.BreakTime;
						test.EndDate = test.StartDate.AddMinutes((double)duration);
						shiftedResult = 1;
						CWLogger.Logger.Trace("Moved test forward to bring to start of day:newstart={0}:newend={1}", targetTest.StartDate.ToString("yyyy-MM-dd h:mm tt"), targetTest.EndDate.ToString("yyyy-MM-dd h:mm tt"));
						return test;
					}
				}
			}
			bool flag5 = !string.IsNullOrEmpty(arg2);
			if (flag5)
			{
				DateTime dateTime3;
				bool flag6 = DateTime.TryParse(string.Format("{0} {1}", targetTest.StartDate.ToString("yyyy-MM-dd"), arg2), out dateTime3);
				if (flag6)
				{
					bool flag7 = dateTime > dateTime3;
					if (flag7)
					{
						int duration2 = targetTest.Duration;
						Test test2 = new Test(targetTest.StartDate, dateTime3, targetTest.Room);
						test2.BreakTime = targetTest.BreakTime;
						bool flag8 = test2.BreakTime > 0;
						if (flag8)
						{
							test2.EndDate = test2.EndDate.AddMinutes((double)(-(double)targetTest.BreakTime));
						}
						test2.StartDate = test2.EndDate.AddMinutes((double)(-(double)duration2));
						shiftedResult = -1;
						CWLogger.Logger.Trace("Moved test backward to bring to end of day:newstart={0}:newend={1}", targetTest.StartDate.ToString("yyyy-MM-dd h:mm tt"), targetTest.EndDate.ToString("yyyy-MM-dd h:mm tt"));
						return test2;
					}
				}
			}
			return targetTest;
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00016248 File Offset: 0x00014448
		public static Test CalculateTimeOfDay(SpecialAccommodation acc, double num, Test targetTest)
		{
			string text = acc.GetArg("starttime", "");
			string text2 = acc.GetArg("endtime", "");
			string arg = acc.GetArg("pushtotomorrowtime", "");
			bool flag = !string.IsNullOrEmpty(arg);
			DateTime? dateTime2;
			if (flag)
			{
				DateTime dateTime;
				bool flag2 = !DateTime.TryParse(string.Format("{0} {1}", targetTest.StartDate.ToString("yyyy-MM-dd"), arg), out dateTime);
				if (flag2)
				{
					dateTime2 = null;
				}
				else
				{
					dateTime2 = new DateTime?(dateTime);
				}
			}
			else
			{
				dateTime2 = null;
			}
			string arg2 = acc.GetArg("pushtotomorrowtimeoverridestart", "");
			DateTime? dateTime3 = null;
			bool flag3 = !string.IsNullOrEmpty(arg2);
			if (flag3)
			{
				DateTime dateTime4;
				bool flag4 = DateTime.TryParse(arg2, out dateTime4);
				if (flag4)
				{
					dateTime3 = new DateTime?(dateTime4);
				}
			}
			CWLogger.Logger.Trace("TESTBOOK:Booker:CalculateTimeOfDay:Info1:targetTest={0}:st={1}:et={2}:pushtotomorrow={3}:pushtotomorrowoverride={4}", new object[]
			{
				targetTest.ToStringDebug(),
				text,
				text2,
				arg,
				(dateTime3 == null) ? "NULL" : dateTime3.Value.ToString("yyyy-MM-dd")
			});
			bool flag5 = !string.IsNullOrEmpty(text);
			Test test2;
			if (flag5)
			{
				DateTime minValue = DateTime.MinValue;
				text = string.Format("{0} {1}", targetTest.StartDate.ToString("yyyy-MM-dd"), text);
				text2 = ((!string.IsNullOrEmpty(text2)) ? string.Format("{0} {1}", targetTest.EndDate.ToString("yyyy-MM-dd"), text2) : "");
				DateTime dateTime5;
				bool flag6 = DateTime.TryParse(text, out dateTime5) && (string.IsNullOrEmpty(text2) || DateTime.TryParse(text2, out minValue));
				if (flag6)
				{
					bool flag7 = !string.IsNullOrEmpty(text2);
					bool flag8;
					if (flag7)
					{
						flag8 = targetTest.StartDate < dateTime5 || targetTest.StartDate >= minValue;
					}
					else
					{
						flag8 = targetTest.StartDate.Hour != dateTime5.Hour || targetTest.StartDate.Minute != dateTime5.Minute;
					}
					bool flag9 = flag8;
					if (flag9)
					{
						Test test = new Test(dateTime5, dateTime5.AddMinutes((double)targetTest.Duration), targetTest.Room);
						test.BreakTime = targetTest.BreakTime;
						bool flag10 = dateTime2 != null && targetTest.StartDate >= dateTime2;
						if (flag10)
						{
							test.MoveToAnotherDay(1);
							bool flag11 = dateTime3 != null;
							if (flag11)
							{
								DateTime value = dateTime3.Value;
								int duration = test.Duration;
								test.StartDate = new DateTime(test.StartDate.Year, test.StartDate.Month, test.StartDate.Day, value.Hour, value.Minute, 0);
								test.EndDate = test.StartDate.AddMinutes((double)duration);
							}
						}
						else
						{
							bool flag12 = dateTime3 != null;
							if (flag12)
							{
								DateTime value2 = dateTime3.Value;
								int duration2 = test.Duration;
								test.StartDate = new DateTime(test.StartDate.Year, test.StartDate.Month, test.StartDate.Day, value2.Hour, value2.Minute, 0);
								test.EndDate = test.StartDate.AddMinutes((double)duration2);
							}
						}
						CWLogger.Logger.Debug("TESTBOOK:Booker:CalculateTimeOfDay:OutsideOfSpecifiedTimeRange=true:targetTest={0}:newTest={1}:st={2}:et={3}:pushtotomorrow={4}", new object[]
						{
							targetTest.ToStringDebug(),
							test.ToStringDebug(),
							text,
							text2,
							arg
						});
						test2 = test;
					}
					else
					{
						CWLogger.Logger.Debug("TESTBOOK:Booker:CalculateTimeOfDay:OutsideOfSpecifiedTimeRange=false:targetTest={0}:newTest={1}:st={2}:et={3}:pushtotomorrow={4}", new object[]
						{
							targetTest.ToStringDebug(),
							targetTest.ToStringDebug(),
							text,
							text2,
							arg
						});
						test2 = targetTest;
					}
				}
				else
				{
					test2 = targetTest;
				}
			}
			else
			{
				test2 = targetTest;
			}
			return test2;
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00016690 File Offset: 0x00014890
		public static Test CalculateDaysRest(int pid, SpecialAccommodation acc, double num, Test targetTest)
		{
			IWebSettingsClientManager webSettingsClientManager = new WebSettingsClientManager();
			string text = acc.GetArg("defaultfuturestarttime", "");
			int argInt = acc.GetArgInt("daysbetween", 0);
			DatabaseLayer clockWork = DatabaseLayerFactory.ClockWork;
			Test test;
			try
			{
				bool flag = argInt <= 0;
				int num2;
				if (flag)
				{
					num2 = Convert.ToInt32(num);
					bool flag2 = num2 < 1;
					if (flag2)
					{
						return targetTest;
					}
				}
				else
				{
					num2 = argInt;
				}
				int num3 = num2 * 2 + 1;
				DateTime dateTime = targetTest.StartDate.Date.AddDays((double)(-(double)num2));
				DateTime dateTime2 = dateTime.AddDays(30.0);
				DbParameter[] array = new DbParameter[]
				{
					clockWork.GetParameter("@startdate", DbType.DateTime, dateTime),
					clockWork.GetParameter("@enddate", DbType.DateTime, dateTime2),
					clockWork.GetParameter("@pid", DbType.Int32, pid)
				};
				string text2 = "SELECT DISTINCT a.appointmentid,a.startdate \r\nFROM    apps a \r\nWHERE   a.personid=@pid AND a.startdate>=@startdate \r\n        AND a.startdate<@enddate AND NOT a.examid IS NULL \r\n        AND a.cancelled=0 \r\nORDER BY a.startdate";
				DataTable dataTable = clockWork.ExecuteQuery(text2, array);
				DateTime? dateTime3 = null;
				bool flag3 = dataTable.Rows.Count > 0;
				if (flag3)
				{
					int settingValue = webSettingsClientManager.GetSettingValue<int>(Setting.TESTBOOKING_OverrideRoomPidForAvailability);
					bool flag4 = settingValue < 1;
					string text3;
					if (flag4)
					{
						string settingValue2 = webSettingsClientManager.GetSettingValue<string>(Setting.TESTBOOKING_Assets);
						List<Asset> list = Asset.LoadAssets(settingValue2);
						string settingValue3 = webSettingsClientManager.GetSettingValue<string>(Setting.TESTBOOKING_Rooms);
						List<Room> list2 = Room.LoadRooms(settingValue3, list);
						text3 = string.Join(",", list2.ConvertAll<string>((Room rm) => rm.RoomId.ToString()).ToArray());
					}
					else
					{
						text3 = settingValue.ToString();
					}
					int num4 = 2;
					DateTime dateTime4 = targetTest.StartDate.Date;
					int i = 0;
					while (i < 30)
					{
						bool flag5 = true;
						for (int j = -num2; j <= num2; j++)
						{
							DateTime dateTime5 = dateTime4.AddDays((double)j);
							bool flag6 = j < 0;
							if (!flag6)
							{
								bool flag7 = j > 0;
								if (flag7)
								{
									bool flag8 = dateTime5.DayOfWeek == DayOfWeek.Saturday;
									if (flag8)
									{
										dateTime5 = dateTime5.AddDays(1.0);
									}
									else
									{
										bool flag9 = dateTime5.DayOfWeek == DayOfWeek.Sunday;
										if (flag9)
										{
											dateTime5 = dateTime5.AddDays(2.0);
										}
									}
								}
							}
							DataRow[] array2 = dataTable.Select(string.Concat(new string[]
							{
								"startdate>='",
								dateTime5.ToString("yyyy-MM-dd"),
								"' AND startdate<'",
								dateTime5.AddDays(1.0).ToString("yyyy-MM-dd"),
								"'"
							}));
							bool flag10 = array2.Length != 0;
							if (flag10)
							{
								flag5 = false;
								break;
							}
						}
						bool flag11 = flag5 && !Test.IsHoliday(num4, text3, dateTime4.Date);
						if (flag11)
						{
							dateTime3 = new DateTime?(dateTime4);
							break;
						}
						dateTime4 = dateTime4.AddDays(1.0);
						i++;
						bool flag12 = dateTime4.DayOfWeek == DayOfWeek.Saturday;
						if (flag12)
						{
							dateTime4 = dateTime4.AddDays(2.0);
						}
						else
						{
							bool flag13 = dateTime4.DayOfWeek == DayOfWeek.Sunday;
							if (flag13)
							{
								dateTime4 = dateTime4.AddDays(1.0);
							}
						}
					}
				}
				else
				{
					dateTime3 = new DateTime?(targetTest.StartDate.Date);
				}
				bool flag14 = dateTime3 == null;
				if (flag14)
				{
					test = null;
				}
				else
				{
					bool flag15 = dateTime3.Value.Date.Equals(targetTest.StartDate.Date);
					if (flag15)
					{
						test = targetTest;
					}
					else
					{
						DateTime dateTime6 = new DateTime(dateTime3.Value.Year, dateTime3.Value.Month, dateTime3.Value.Day, targetTest.StartDate.Hour, targetTest.StartDate.Minute, 0);
						bool flag16 = !string.IsNullOrEmpty(text);
						if (flag16)
						{
							text = string.Format("{0} {1}", "2001-01-01 ", text);
							DateTime dateTime7;
							bool flag17 = DateTime.TryParse(text, out dateTime7);
							if (flag17)
							{
								dateTime6 = new DateTime(dateTime6.Year, dateTime6.Month, dateTime6.Day, dateTime7.Hour, dateTime7.Minute, 0);
							}
						}
						DateTime dateTime8 = dateTime6.AddMinutes((targetTest.EndDate - targetTest.StartDate).TotalMinutes);
						test = new Test(dateTime6, dateTime8, targetTest.Room)
						{
							BreakTime = targetTest.BreakTime
						};
					}
				}
			}
			catch (Exception ex)
			{
				test = targetTest;
			}
			return test;
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00016B88 File Offset: 0x00014D88
		public static Test CalculateMaxPerDay(int pid, SpecialAccommodation acc, double num, Test targetTest)
		{
			IWebSettingsClientManager webSettingsClientManager = new WebSettingsClientManager();
			DatabaseLayer clockWork = DatabaseLayerFactory.ClockWork;
			IEncryption encryption = clockWork.Encryption;
			int num2 = acc.GetArgInt("max", 0);
			string text = acc.GetArg("defaultfuturestarttime", "");
			bool flag = true;
			bool flag2 = num > 0.0;
			if (flag2)
			{
				num2 = Convert.ToInt32(num);
			}
			bool flag3 = num2 < 1;
			Test test;
			if (flag3)
			{
				test = targetTest;
			}
			else
			{
				DateTime dateTime = targetTest.StartDate.Date.AddDays(-1.0);
				DateTime dateTime2 = dateTime.AddDays(30.0);
				DbParameter[] array = new DbParameter[]
				{
					clockWork.GetParameter("@startdate", DbType.DateTime, dateTime),
					clockWork.GetParameter("@enddate", DbType.DateTime, dateTime2),
					clockWork.GetParameter("@pid", DbType.Int32, pid)
				};
				string text2 = "SELECT DISTINCT a.appointmentid,a.startdate \r\nFROM    apps a \r\nWHERE   a.personid=@pid AND a.startdate>=@startdate \r\n        AND a.startdate<@enddate AND NOT a.examid IS NULL \r\n        AND a.cancelled=0 \r\nORDER BY a.startdate";
				DataTable dataTable = clockWork.ExecuteQuery(text2, array);
				DateTime? dateTime3 = null;
				bool flag4 = dataTable.Rows.Count > 0;
				if (flag4)
				{
					int settingValue = webSettingsClientManager.GetSettingValue<int>(Setting.TESTBOOKING_OverrideRoomPidForAvailability);
					bool flag5 = settingValue < 1;
					string text3;
					if (flag5)
					{
						string settingValue2 = webSettingsClientManager.GetSettingValue<string>(Setting.TESTBOOKING_Assets);
						List<Asset> list = Asset.LoadAssets(settingValue2);
						string settingValue3 = webSettingsClientManager.GetSettingValue<string>(Setting.TESTBOOKING_Rooms);
						List<Room> list2 = Room.LoadRooms(settingValue3, list);
						text3 = string.Join(",", list2.ConvertAll<string>((Room rm) => rm.RoomId.ToString()).ToArray());
					}
					else
					{
						text3 = settingValue.ToString();
					}
					int num3 = 2;
					for (int i = 0; i < 30; i++)
					{
						DateTime dateTime4 = targetTest.StartDate.AddDays((double)i);
						bool flag6 = dateTime4.DayOfWeek != DayOfWeek.Saturday && dateTime4.DayOfWeek > DayOfWeek.Sunday;
						if (flag6)
						{
							DataRow[] array2 = dataTable.Select(string.Concat(new string[]
							{
								"startdate>='",
								dateTime4.ToString("yyyy-MM-dd"),
								"' AND startdate<'",
								dateTime4.AddDays(1.0).ToString("yyyy-MM-dd"),
								"'"
							}));
							bool flag7 = array2.Length < num2 && !Test.IsHoliday(num3, text3, dateTime4.Date);
							if (flag7)
							{
								dateTime3 = new DateTime?(dateTime4);
								break;
							}
							bool flag8 = i == 0 && flag && array2.Length == 1;
							if (flag8)
							{
								DataRow dataRow = array2[0];
								DateTime dateTime5 = (DateTime)dataRow["startdate"];
								bool flag9 = dateTime5.Hour > 12 && targetTest.StartDate.Hour < 12;
								if (flag9)
								{
									CWLogger.Logger.Debug("TESTBOOK:Booker:CalculateMaxPerDay:SWAPTESTS:number={0}:defaultFutureStartTime={1}:targetTest={2}:founddate={3}:rowcount={4}:existingstartdatetime:{5}", new object[]
									{
										num2.ToString(),
										text,
										targetTest.ToStringDebug(),
										(dateTime3 == null) ? "NULL" : dateTime3.Value.ToString("yyyy-MM-dd H:mm"),
										dataTable.Rows.Count.ToString(),
										dateTime5.ToString("yyyy-MM-dd H:mm")
									});
									break;
								}
							}
						}
					}
					CWLogger.Logger.Debug("TESTBOOK:Booker:CalculateMaxPerDay:number={0}:defaultFutureStartTime={1}:targetTest={2}:founddate={3}:rowcount={4}", new object[]
					{
						num2.ToString(),
						text,
						targetTest.ToStringDebug(),
						(dateTime3 == null) ? "NULL" : dateTime3.Value.ToString("yyyy-MM-dd H:mm"),
						dataTable.Rows.Count.ToString()
					});
				}
				else
				{
					dateTime3 = new DateTime?(targetTest.StartDate.Date);
					CWLogger.Logger.Debug("TESTBOOK:Booker:CalculateMaxPerDay:StudentHadNoExistingTestBookings:number={0}:defaultFutureStartTime={1}:targetTest={2}:founddate={3}", new object[]
					{
						num2.ToString(),
						text,
						targetTest.ToStringDebug(),
						(dateTime3 == null) ? "NULL" : dateTime3.Value.ToString("yyyy-MM-dd H:mm")
					});
				}
				bool flag10 = dateTime3 == null;
				if (flag10)
				{
					test = null;
				}
				else
				{
					DateTime dateTime6 = new DateTime(dateTime3.Value.Year, dateTime3.Value.Month, dateTime3.Value.Day, targetTest.StartDate.Hour, targetTest.StartDate.Minute, 0);
					bool flag11 = dateTime6.Date != targetTest.StartDate.Date && !string.IsNullOrEmpty(text);
					if (flag11)
					{
						text = string.Format("{0} {1}", "2001-01-01 ", text);
						DateTime dateTime7;
						bool flag12 = DateTime.TryParse(text, out dateTime7);
						if (flag12)
						{
							dateTime6 = new DateTime(dateTime6.Year, dateTime6.Month, dateTime6.Day, dateTime7.Hour, dateTime7.Minute, 0);
							CWLogger.Logger.Debug("TESTBOOK:Booker:CalculateMaxPerDay:MoveToFutureStartTime:number={0}:defaultFutureStartTime={1}:targetTest={2}:founddate={3}", new object[]
							{
								num2.ToString(),
								text,
								targetTest.ToStringDebug(),
								dateTime6.ToString("yyyy-MM-dd H:mm")
							});
						}
					}
					DateTime dateTime8 = dateTime6.AddMinutes((targetTest.EndDate - targetTest.StartDate).TotalMinutes);
					test = new Test(dateTime6, dateTime8, targetTest.Room)
					{
						BreakTime = targetTest.BreakTime
					};
				}
			}
			return test;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0001715C File Offset: 0x0001535C
		public static int CalculateExtraTime(Test classTest, Test targetTest, List<Accommodation> accommodationsToUse, SpecialAccommodation acc, double num, Accommodation studentAccommodation)
		{
			int duration = classTest.Duration;
			string arg = acc.GetArg("flattimetext", "");
			bool flag = false;
			bool flag2 = !string.IsNullOrEmpty(arg);
			if (flag2)
			{
				string text = studentAccommodation.Title + " * " + studentAccommodation.LookupText;
				bool flag3 = text.ToLower().IndexOf(arg.ToLower()) >= 0;
				if (flag3)
				{
					flag = true;
				}
			}
			bool flag4 = flag;
			int num2;
			if (flag4)
			{
				num2 = classTest.Duration + Convert.ToInt32(num);
			}
			else
			{
				string arg2 = acc.GetArg("type", "0");
				double extraTimePercent = Accommodation.GetExtraTimePercent(num, arg2);
				bool flag5 = extraTimePercent > 0.0;
				if (flag5)
				{
					num2 = Accommodation.ApplyExtraTime(classTest.Duration, extraTimePercent);
				}
				else
				{
					num2 = 0;
				}
			}
			return num2;
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00017244 File Offset: 0x00015444
		public static int CalculateBreakTime(Test targetTest, List<Accommodation> accommodationsToUse, int classDurationInMinutes, SpecialAccommodation acc, double num, Accommodation studentAcc)
		{
			string arg = acc.GetArg("ignoreifcheckedcontrolid", "");
			int ignoreIfCheckedCid;
			bool flag = !string.IsNullOrEmpty(arg) && int.TryParse(arg, out ignoreIfCheckedCid);
			if (flag)
			{
				Accommodation accommodation = accommodationsToUse.Find((Accommodation atu) => atu.Controlid == ignoreIfCheckedCid);
				bool flag2 = accommodation != null;
				if (flag2)
				{
					string arg2 = acc.GetArg("ignoreifcheckedvalue", "");
					bool flag3 = string.IsNullOrEmpty(arg2);
					if (flag3)
					{
						return 0;
					}
					bool flag4 = accommodation.Title.ToLower().IndexOf(arg2.ToLower()) >= 0;
					if (flag4)
					{
						return 0;
					}
				}
			}
			int num2 = Convert.ToInt32(num);
			int argInt = acc.GetArgInt("mintesttime", 0);
			int argInt2 = acc.GetArgInt("max", 0);
			int argInt3 = acc.GetArgInt("type", 0);
			int secondCid = acc.GetArgInt("secondcid", 0);
			string text = acc.GetArg("flattimetext", "").ToLower();
			int argInt4 = acc.GetArgInt("flattimeamount", 0);
			bool flag5 = classDurationInMinutes < argInt;
			int num3;
			if (flag5)
			{
				num3 = 0;
			}
			else
			{
				Accommodation.CalculateExtraTimeMethod calculateExtraTimeMethod = Accommodation.ParseExtraTimeMethod(argInt3.ToString());
				bool flag6 = calculateExtraTimeMethod == Accommodation.CalculateExtraTimeMethod.Guess;
				if (flag6)
				{
					calculateExtraTimeMethod = Accommodation.CalculateExtraTimeMethod.MinPerHour;
				}
				CWLogger.Logger.Trace("TESTBOOK:Booker:CalculateBreakTime:number={0}:mintesttime={1}:maxbreakminutes={2}:calcmethodstr={3}:flattimestring={4}:flattimeamount={5}:secondcid={6}", new object[]
				{
					num2.ToString(),
					argInt.ToString(),
					argInt2.ToString(),
					argInt3,
					text,
					argInt4.ToString(),
					secondCid.ToString()
				});
				int num4 = 0;
				switch (calculateExtraTimeMethod)
				{
				case Accommodation.CalculateExtraTimeMethod.MinPerHour:
				{
					double num5 = (double)num2 / 60.0;
					num4 = Convert.ToInt32((double)classDurationInMinutes * num5);
					break;
				}
				case Accommodation.CalculateExtraTimeMethod.Percentage_1_33:
				{
					double num5 = (double)num2 / 60.0;
					num4 = Convert.ToInt32((double)classDurationInMinutes * num5);
					break;
				}
				case Accommodation.CalculateExtraTimeMethod.Percentage_0_33:
				{
					double num5 = (double)num2 / 60.0;
					num4 = Convert.ToInt32((double)classDurationInMinutes * num5);
					break;
				}
				case Accommodation.CalculateExtraTimeMethod.Percentage_33_0:
				{
					double num5 = (double)num2 / 60.0;
					num4 = Convert.ToInt32((double)classDurationInMinutes * num5);
					break;
				}
				case Accommodation.CalculateExtraTimeMethod.FlatRate:
					num4 = num2;
					break;
				case Accommodation.CalculateExtraTimeMethod.MinPerHourInTwoControls:
				{
					bool flag7 = secondCid > 0;
					if (flag7)
					{
						Accommodation accommodation2 = accommodationsToUse.Find((Accommodation e) => e.Controlid == secondCid);
						bool flag8 = accommodation2 != null;
						if (flag8)
						{
							string text2 = accommodation2.Title + accommodation2.LookupText;
							int num6 = (string.IsNullOrEmpty(text) ? (-1) : text2.ToLower().IndexOf(text));
							bool flag9 = num6 >= 0;
							if (flag9)
							{
								num4 = argInt4;
								CWLogger.Logger.Trace("TESTBOOK:Booker:CalculateBreakTime:MinPerHourInTwoControls:FLATTIMEAMT:breaktimeminutes={0}", num4.ToString());
							}
							else
							{
								string value = Regex.Match(text2, "[0-9]+").Value;
								int num7;
								bool flag10 = int.TryParse(value, out num7);
								if (flag10)
								{
									bool flag11 = num2 > 0 && num7 > 0;
									if (flag11)
									{
										double num5 = Convert.ToDouble(num2) / Convert.ToDouble(num7);
										num4 = Convert.ToInt32((double)classDurationInMinutes * num5);
									}
								}
								else
								{
									CWLogger.Logger.Trace("TESTBOOK:Booker:CalculateBreakTime:MinPerHourInTwoControls:NotFlatTime:breaktimeminutes={0}:secondnumber={1}:number={2}", num4.ToString());
								}
							}
						}
						else
						{
							CWLogger.Logger.Trace("TESTBOOK:Booker:CalculateBreakTime:MinPerHourInTwoControls:secondcidnotfound:secondcid={0}", secondCid.ToString());
						}
					}
					break;
				}
				default:
					num4 = 0;
					break;
				}
				bool flag12 = argInt2 > 0 && num4 > argInt2;
				if (flag12)
				{
					num4 = argInt2;
				}
				DateTime dateTime = targetTest.StartDate.AddMinutes((double)num4);
				num3 = num4;
			}
			return num3;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x000175F8 File Offset: 0x000157F8
		private static DataTable LoadStudentTimetable(int pid, int lucid)
		{
			return new DataTable();
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00017610 File Offset: 0x00015810
		private static DataTable LoadRoomSchedules(List<PotentialRoom> rooms, DateTime day)
		{
			DatabaseLayer clockWork = DatabaseLayerFactory.ClockWork;
			DbParameter[] array = new DbParameter[]
			{
				clockWork.GetParameter("@pids", DbType.String, AppSettingsV2.IntListToString(PotentialRoom.GetRoomPids(rooms))),
				clockWork.GetParameter("@sdate", DbType.DateTime, day),
				clockWork.GetParameter("@edate", DbType.DateTime, day.AddDays(1.0).AddMinutes(-1.0))
			};
			return clockWork.ExecuteQuery(QueryStorage.QS_Select_RoomSchedules, array);
		}

		// Token: 0x06000316 RID: 790 RVA: 0x000176A4 File Offset: 0x000158A4
		private static List<PotentialRoom> FigureOutRequiredRoomsInOrder(int pid, int lucid, List<Asset> assets, List<Room> availableRooms, List<Accommodation> accommodations)
		{
			List<PotentialRoom> list = new List<PotentialRoom>();
			foreach (Room room in availableRooms)
			{
				int num;
				bool flag = room.SupportsRequiredAssets(assets, out num);
				bool flag2 = flag;
				if (flag2)
				{
					list.Add(new PotentialRoom(room, num));
				}
				bool flag3 = flag;
				if (flag3)
				{
					CWLogger logger = CWLogger.Logger;
					string text = "Booker:FindPotentialBookings:FigureOutRequiredRooms:RoomAdded:room={0}:score={1}:requiredassets={2}";
					object obj = room.ToStringDebug();
					object obj2 = num.ToString();
					object obj3;
					if (assets != null)
					{
						obj3 = string.Join(" ** ", assets.ConvertAll<string>((Asset asset) => asset.ToStringDebug()).ToArray());
					}
					else
					{
						obj3 = "NULL";
					}
					logger.Trace(text, obj, obj2, obj3);
				}
				else
				{
					CWLogger logger2 = CWLogger.Logger;
					string text2 = "Booker:FindPotentialBookings:FigureOutRequiredRooms:RoomNOTAdded:room={0}:score={1}:requiredassets={2}";
					object obj4 = room.ToStringDebug();
					object obj5 = num.ToString();
					object obj6;
					if (assets != null)
					{
						obj6 = string.Join(" ** ", assets.ConvertAll<string>((Asset asset) => asset.ToStringDebug()).ToArray());
					}
					else
					{
						obj6 = "NULL";
					}
					logger2.Trace(text2, obj4, obj5, obj6);
				}
			}
			list.Sort(new Comparison<PotentialRoom>(Booker.SortPotentialRoomFunction));
			return list;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0001780C File Offset: 0x00015A0C
		private static int SortPotentialRoomFunction(PotentialRoom pr1, PotentialRoom pr2)
		{
			bool flag = pr1.Score == pr2.Score && pr1.Room.PriorityNumber == pr2.Room.PriorityNumber;
			int num;
			if (flag)
			{
				num = 0;
			}
			else
			{
				bool flag2 = pr1.Score < pr2.Score || pr1.Room.PriorityNumber < pr2.Room.PriorityNumber;
				if (flag2)
				{
					num = -1;
				}
				else
				{
					num = 1;
				}
			}
			return num;
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00017884 File Offset: 0x00015A84
		private static List<Asset> FigureOutRequiredAssets(int pid, int lucid, List<Asset> availableAssets, List<Accommodation> accommodations)
		{
			List<Asset> list = new List<Asset>();
			using (List<Accommodation>.Enumerator enumerator = accommodations.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Booker.<>c__DisplayClass18_0 CS$<>8__locals1 = new Booker.<>c__DisplayClass18_0();
					CS$<>8__locals1.acc = enumerator.Current;
					bool flag = false;
					int cLevel = CS$<>8__locals1.acc.Level;
					while (!flag && cLevel > 0)
					{
						foreach (Asset asset in availableAssets)
						{
							string accTitle = CS$<>8__locals1.acc.Title + ((CS$<>8__locals1.acc.SubText == null) ? "" : CS$<>8__locals1.acc.SubText);
							Accommodation accommodation = asset.AccommodationsSupported.Find((Accommodation am) => am.Controlid == CS$<>8__locals1.acc.Controlid && (string.IsNullOrEmpty(am.SubText) || (!string.IsNullOrEmpty(am.SubText) && accTitle.IndexOf(am.SubText, StringComparison.OrdinalIgnoreCase) >= 0)) && am.Level == cLevel);
							bool flag2 = accommodation != null;
							if (flag2)
							{
								flag = true;
								list.Add(asset);
							}
						}
						int cLevel2 = cLevel;
						cLevel = cLevel2 - 1;
					}
				}
			}
			return list;
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00017A3C File Offset: 0x00015C3C
		private static DataTable LoadStudentSchedule(int pid, DateTime day)
		{
			return Booker.LoadStudentSchedule(pid, day, 0);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00017A58 File Offset: 0x00015C58
		private static DataTable LoadStudentSchedule(int pid, DateTime day, int appIdToIgnoreWhenCheckingStudentsSchedule)
		{
			DatabaseLayer clockWork = DatabaseLayerFactory.ClockWork;
			DbParameter[] array = new DbParameter[]
			{
				clockWork.GetParameter("@pids", DbType.String, pid.ToString()),
				clockWork.GetParameter("@sdate", DbType.DateTime, day),
				clockWork.GetParameter("@edate", DbType.DateTime, day.AddDays(1.0).AddMinutes(-1.0)),
				clockWork.GetParameter("@appid", DbType.Int32, appIdToIgnoreWhenCheckingStudentsSchedule)
			};
			return clockWork.ExecuteQuery(QueryStorage.QS_Select_StudentScheduleExceptAppointment, array);
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00017B00 File Offset: 0x00015D00
		public static List<PotentialTest> ExtractBookingsToPresentToStudent(List<PotentialTest> bookings)
		{
			bookings.Sort();
			List<PotentialTest> list = new List<PotentialTest>(bookings.Count);
			PotentialTest potentialTest = null;
			foreach (PotentialTest potentialTest2 in bookings)
			{
				bool flag = potentialTest == null || !potentialTest.Test.SameTime(potentialTest2.Test);
				if (flag)
				{
					list.Add(potentialTest2);
					potentialTest = potentialTest2;
				}
			}
			return list;
		}
	}
}
