using System;
using System.Collections.Generic;
using System.Linq;
using TechnoPro.ClockWorkServer.Contracts.DTO.Appointments;
using TechnoPro.ClockWorkServer.Contracts.DTO.AppointmentsCalendar;
using TechnoPro.ClockWorkServer.Contracts.DTO.AvailabilitySchedule;
using TechnoPro.Common.ClientManager.Core.AppointmentsCalendar;
using TechnoPro.Common.ClientManager.Core.AvailabilitySchedule;
using TechnoPro.Common.ClientManager.ICore.AppointmentsCalendar;
using TechnoPro.Common.ClientManager.ICore.AvailabilitySchedule;
using TechnoPro.Common.DataStructure;
using TechnoPro.Common.Public.Entities.AppointmentBookingStudent;
using TechnoPro.Common.UI.ClientManager.Web.Core.AppointmentsCalendar;
using TechnoPro.Common.UI.Web.Entity.appt;

namespace TechnoPro.Common.UI.ClientManager.Web.Core.Impl.Local.AppointmentsCalendar
{
	// Token: 0x02000023 RID: 35
	public class AppointmentClientCalendarWebClientManager : IAppointmentClientCalendarWebClientManager
	{
		// Token: 0x060000CD RID: 205 RVA: 0x000082F4 File Offset: 0x000064F4
		private IList<AppointmentDTO> FixAppsForMultiplePersonIdsBehindOneUser(IList<AttendeeView> users, IList<AppointmentDTO> apps)
		{
			bool flag = apps == null;
			IList<AppointmentDTO> list;
			if (flag)
			{
				list = new List<AppointmentDTO>();
			}
			else
			{
				foreach (AppointmentDTO appointmentDTO in apps)
				{
					bool flag2 = appointmentDTO.Attendees != null;
					if (flag2)
					{
						using (IEnumerator<AttendeeView> enumerator2 = users.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								AttendeeView user = enumerator2.Current;
								bool flag3 = user.PersonIds != null && user.PersonIds.Count > 0;
								if (flag3)
								{
									List<AttendeeDTO> list2 = appointmentDTO.Attendees.Where<AttendeeDTO>((AttendeeDTO g) => user.PersonIds.Contains(g.Person.PersonId)).ToList<AttendeeDTO>();
									foreach (AttendeeDTO attendeeDTO in list2)
									{
										attendeeDTO.Person.PersonId = user.PersonId;
										attendeeDTO.Person.FirstName = user.Name;
										attendeeDTO.Person.LastName = "";
										attendeeDTO.Person.MiddleName = "";
										attendeeDTO.Person.Student_no = "";
									}
								}
							}
						}
					}
				}
				list = apps;
			}
			return list;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x000084D0 File Offset: 0x000066D0
		private IDictionary<int, IList<AvailabilityScheduleItemDTO>> FixAvailabilityForMultiplePersonIdsBehindOneuser(IList<AttendeeView> users, IDictionary<int, IList<AvailabilityScheduleItemDTO>> availabilityItems)
		{
			bool flag = availabilityItems == null;
			IDictionary<int, IList<AvailabilityScheduleItemDTO>> dictionary;
			if (flag)
			{
				dictionary = new Dictionary<int, IList<AvailabilityScheduleItemDTO>>();
			}
			else
			{
				foreach (int num in availabilityItems.Keys)
				{
					using (IEnumerator<AvailabilityScheduleItemDTO> enumerator2 = availabilityItems[num].GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							AvailabilityScheduleItemDTO av = enumerator2.Current;
							AttendeeView attendeeView = users.FirstOrDefault<AttendeeView>((AttendeeView g) => av.Context != null && g.PersonIds.Contains(av.Context.PersonId));
							bool flag2 = attendeeView != null;
							if (flag2)
							{
								av.Context.PersonId = attendeeView.PersonId;
							}
						}
					}
				}
				dictionary = availabilityItems;
			}
			return dictionary;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000085C0 File Offset: 0x000067C0
		private void FixAvailabilityForMultiplePersonIdsBehindOneuser(ref IDictionary<int, IList<AvailabilityScheduleItemDTO>> availability)
		{
			foreach (KeyValuePair<int, IList<AvailabilityScheduleItemDTO>> keyValuePair in availability)
			{
				foreach (AvailabilityScheduleItemDTO availabilityScheduleItemDTO in keyValuePair.Value)
				{
					this.FixAvailabilityForMultiplePersonIdsBehindOneuser(availabilityScheduleItemDTO);
				}
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00008648 File Offset: 0x00006848
		private void FixAvailabilityForMultiplePersonIdsBehindOneuser(AvailabilityScheduleItemDTO item)
		{
			TimeSpan timeOfDay = item.StartDateTime.TimeOfDay;
			TimeSpan timeOfDay2 = item.EndDateTime.TimeOfDay;
			TimeSpan timeSpan = this.RoundMinutes(timeOfDay);
			TimeSpan timeSpan2 = this.RoundMinutes(timeOfDay2);
			bool flag = timeSpan != timeOfDay;
			if (flag)
			{
				item.StartDateTime = item.StartDateTime.Date.Add(timeSpan);
			}
			bool flag2 = timeSpan2 != timeOfDay2;
			if (flag2)
			{
				item.EndDateTime = item.EndDateTime.Date.Add(timeSpan2);
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000086E0 File Offset: 0x000068E0
		private TimeSpan RoundMinutes(TimeSpan ts)
		{
			int minutes = ts.Minutes;
			bool flag = this.IsInRange(minutes, 1, 7);
			TimeSpan timeSpan;
			if (flag)
			{
				timeSpan = new TimeSpan(ts.Hours, 0, 0);
			}
			else
			{
				bool flag2 = this.IsInRange(minutes, 8, 14);
				if (flag2)
				{
					timeSpan = new TimeSpan(ts.Hours, 15, 0);
				}
				else
				{
					bool flag3 = this.IsInRange(minutes, 16, 22);
					if (flag3)
					{
						timeSpan = new TimeSpan(ts.Hours, 15, 0);
					}
					else
					{
						bool flag4 = this.IsInRange(minutes, 23, 29);
						if (flag4)
						{
							timeSpan = new TimeSpan(ts.Hours, 30, 0);
						}
						else
						{
							bool flag5 = this.IsInRange(minutes, 31, 37);
							if (flag5)
							{
								timeSpan = new TimeSpan(ts.Hours, 30, 0);
							}
							else
							{
								bool flag6 = this.IsInRange(minutes, 38, 44);
								if (flag6)
								{
									timeSpan = new TimeSpan(ts.Hours, 45, 0);
								}
								else
								{
									bool flag7 = this.IsInRange(minutes, 46, 52);
									if (flag7)
									{
										timeSpan = new TimeSpan(ts.Hours, 45, 0);
									}
									else
									{
										bool flag8 = this.IsInRange(minutes, 53, 59);
										if (flag8)
										{
											timeSpan = new TimeSpan(ts.Hours + 1, 0, 0);
										}
										else
										{
											timeSpan = ts;
										}
									}
								}
							}
						}
					}
				}
			}
			return timeSpan;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00008818 File Offset: 0x00006A18
		private bool IsInRange(int minute, int min, int max)
		{
			return minute >= min && minute <= max;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00008838 File Offset: 0x00006A38
		public IList<AppointmentView> LoadAvailabilityForAppointmentBookingModule(int studentPid, IList<AttendeeView> users, Channel activeChannel, DateTime StartDate, DateTime EndDate)
		{
			bool flag = users == null;
			if (flag)
			{
				users = new List<AttendeeView>();
			}
			List<AppointmentView> list = new List<AppointmentView>();
			int num = 1;
			List<int> list2 = new List<int>();
			Dictionary<int, IList<int>> dictionary = new Dictionary<int, IList<int>>();
			foreach (AttendeeView attendeeView in users)
			{
				using (IEnumerator<int> enumerator2 = attendeeView.PersonIds.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						int pid = enumerator2.Current;
						bool flag2 = !list2.Contains(pid);
						if (flag2)
						{
							list2.Add(pid);
							List<int> list3 = new List<int>();
							Func<ChannelUnderlyingPerson, bool> <>9__1;
							Func<ChannelPersonCollection, bool> <>9__0;
							foreach (ChannelAvailability channelAvailability in activeChannel.Availabilities)
							{
								IEnumerable<ChannelPersonCollection> personCollection = channelAvailability.PersonCollection;
								Func<ChannelPersonCollection, bool> func;
								if ((func = <>9__0) == null)
								{
									func = (<>9__0 = delegate(ChannelPersonCollection g)
									{
										IEnumerable<ChannelUnderlyingPerson> underlyingPeople = g.UnderlyingPeople;
										Func<ChannelUnderlyingPerson, bool> func3;
										if ((func3 = <>9__1) == null)
										{
											func3 = (<>9__1 = (ChannelUnderlyingPerson h) => h.PersonId == pid);
										}
										return underlyingPeople.FirstOrDefault<ChannelUnderlyingPerson>(func3) != null;
									});
								}
								List<ChannelPersonCollection> list4 = personCollection.Where<ChannelPersonCollection>(func).ToList<ChannelPersonCollection>();
								bool flag3 = list4.Count > 0;
								if (flag3)
								{
									bool flag4 = !list3.Contains(channelAvailability.AvailabilityGroupId);
									if (flag4)
									{
										list3.Add(channelAvailability.AvailabilityGroupId);
									}
								}
							}
							dictionary.Add(pid, list3);
						}
					}
				}
			}
			IAppointmentClientManager appointmentClientManager = new AppointmentClientManager();
			AppointmentsWithAvailabilityAndTimetableDTO appointmentsWithAvailabilityAndTimetableDTO = appointmentClientManager.LoadAppointmentsAndAvailability(new AppointmentLoadOptionsDTO
			{
				StartDateTime = StartDate,
				EndDateTime = EndDate,
				HideCancelledAppointments = true,
				PersonIds = list2,
				LoadRecurringSchedule = true,
				DontLoadHolidays = true,
				AvailabilityGroupIdsByPersonId = dictionary
			});
			IAvailabilityScheduleClientManager availabilityScheduleClientManager = new AvailabilityScheduleClientManager();
			IList<AvailabilityGroupDTO> list5 = availabilityScheduleClientManager.LoadAllAvailabilityGroups();
			IDictionary<int, IList<AvailabilityScheduleItemDTO>> dictionary2 = new Dictionary<int, IList<AvailabilityScheduleItemDTO>>();
			int num2 = 0;
			foreach (AvailabilityScheduleItemsForContextDTO availabilityScheduleItemsForContextDTO in appointmentsWithAvailabilityAndTimetableDTO.AvailabilitySchedules)
			{
				int personId = availabilityScheduleItemsForContextDTO.Context.PersonId;
				int avGid = availabilityScheduleItemsForContextDTO.Context.AvailabilityGroupId;
				AvailabilityGroupDTO availabilityGroupDTO;
				if ((availabilityGroupDTO = list5.FirstOrDefault<AvailabilityGroupDTO>((AvailabilityGroupDTO g) => g.AvailabilityGroupId == avGid)) == null)
				{
					AvailabilityGroupDTO availabilityGroupDTO2 = new AvailabilityGroupDTO();
					availabilityGroupDTO2.AvailabilityGroupId = avGid;
					availabilityGroupDTO2.Description = "_";
					availabilityGroupDTO = availabilityGroupDTO2;
					availabilityGroupDTO2.Title = ".";
				}
				AvailabilityGroupDTO availabilityGroupDTO3 = availabilityGroupDTO;
				bool flag5 = !dictionary2.ContainsKey(personId);
				if (flag5)
				{
					dictionary2.Add(personId, new List<AvailabilityScheduleItemDTO>());
				}
				IList<AvailabilityScheduleItemDTO> list6 = dictionary2[personId];
				foreach (AvailabilityScheduleItemInfoDTO availabilityScheduleItemInfoDTO in availabilityScheduleItemsForContextDTO.AvailabilityScheduleItems)
				{
					list6.Add(new AvailabilityScheduleItemDTO
					{
						AvailabilityGroup = availabilityGroupDTO3,
						AvailabilityScheduleId = num2++,
						Context = availabilityScheduleItemsForContextDTO.Context,
						StartDateTime = availabilityScheduleItemInfoDTO.DayAndTime.Date.Date.Add(availabilityScheduleItemInfoDTO.DayAndTime.Time.StartTime),
						EndDateTime = availabilityScheduleItemInfoDTO.DayAndTime.Date.Date.Add(availabilityScheduleItemInfoDTO.DayAndTime.Time.EndTime)
					});
				}
			}
			foreach (HolidayDTO holidayDTO in appointmentsWithAvailabilityAndTimetableDTO.Holidays)
			{
				AvailabilityScheduleItemDTO availabilityScheduleItemDTO = new AvailabilityScheduleItemDTO
				{
					AvailabilityGroup = new AvailabilityGroupDTO
					{
						Title = holidayDTO.Title,
						Description = holidayDTO.Description
					},
					StartDateTime = holidayDTO.Date,
					EndDateTime = holidayDTO.Date.AddDays(1.0).AddMinutes(-1.0)
				};
				foreach (KeyValuePair<int, IList<AvailabilityScheduleItemDTO>> keyValuePair in dictionary2)
				{
					availabilityScheduleItemDTO.Context = new AvailabilityScheduleContextDTO
					{
						PersonId = keyValuePair.Key
					};
					IList<AvailabilityScheduleItemDTO> value = keyValuePair.Value;
					value.Add(availabilityScheduleItemDTO);
				}
			}
			IList<AppointmentDTO> appointments = appointmentsWithAvailabilityAndTimetableDTO.Appointments;
			IList<AppointmentDTO> list7 = this.FixAppsForMultiplePersonIdsBehindOneUser(users, appointments);
			IDictionary<int, IList<AvailabilityScheduleItemDTO>> dictionary3 = this.FixAvailabilityForMultiplePersonIdsBehindOneuser(users, dictionary2);
			this.FixAvailabilityForMultiplePersonIdsBehindOneuser(ref dictionary3);
			foreach (int num3 in dictionary3.Keys)
			{
				int currUserPid = num3;
				IList<AvailabilityScheduleItemDTO> list8 = dictionary3[num3];
				using (IEnumerator<AvailabilityScheduleItemDTO> enumerator9 = list8.GetEnumerator())
				{
					Func<AttendeeDTO, bool> <>9__7;
					Func<AppointmentDTO, bool> <>9__4;
					while (enumerator9.MoveNext())
					{
						AvailabilityScheduleItemDTO availabilityItem = enumerator9.Current;
						bool flag6 = availabilityItem.Context != null;
						if (flag6)
						{
							Func<ChannelUnderlyingPerson, bool> <>9__6;
							Func<ChannelPersonCollection, bool> <>9__5;
							ChannelAvailability channelAvailability2 = activeChannel.Availabilities.FirstOrDefault<ChannelAvailability>(delegate(ChannelAvailability g)
							{
								bool flag12;
								if (g.AvailabilityGroupId == availabilityItem.Context.AvailabilityGroupId)
								{
									IEnumerable<ChannelPersonCollection> enumerable2 = g.PersonCollection ?? new List<ChannelPersonCollection>();
									Func<ChannelPersonCollection, bool> func4;
									if ((func4 = <>9__5) == null)
									{
										func4 = (<>9__5 = delegate(ChannelPersonCollection m)
										{
											bool flag13;
											if (m.IsActive && m.UnderlyingPeople != null)
											{
												IEnumerable<ChannelUnderlyingPerson> underlyingPeople2 = m.UnderlyingPeople;
												Func<ChannelUnderlyingPerson, bool> func5;
												if ((func5 = <>9__6) == null)
												{
													func5 = (<>9__6 = (ChannelUnderlyingPerson n) => n.PersonId == availabilityItem.Context.PersonId);
												}
												flag13 = underlyingPeople2.Any<ChannelUnderlyingPerson>(func5);
											}
											else
											{
												flag13 = false;
											}
											return flag13;
										});
									}
									flag12 = enumerable2.Any<ChannelPersonCollection>(func4);
								}
								else
								{
									flag12 = false;
								}
								return flag12;
							});
							int num4 = ((channelAvailability2 != null) ? channelAvailability2.SlotSizeInMinutes : 60);
							string text = ((channelAvailability2 == null) ? (activeChannel.Title ?? "") : (channelAvailability2.Title ?? ""));
							IEnumerable<AppointmentDTO> enumerable = list7;
							Func<AppointmentDTO, bool> func2;
							if ((func2 = <>9__4) == null)
							{
								func2 = (<>9__4 = delegate(AppointmentDTO g)
								{
									bool flag14;
									if (g.Attendees != null)
									{
										IEnumerable<AttendeeDTO> attendees = g.Attendees;
										Func<AttendeeDTO, bool> func6;
										if ((func6 = <>9__7) == null)
										{
											func6 = (<>9__7 = (AttendeeDTO h) => h.Person.PersonId == currUserPid);
										}
										flag14 = attendees.FirstOrDefault<AttendeeDTO>(func6) != null;
									}
									else
									{
										flag14 = false;
									}
									return flag14;
								});
							}
							List<AppointmentDTO> list9 = enumerable.Where<AppointmentDTO>(func2).ToList<AppointmentDTO>();
							DateTime dateTime = availabilityItem.StartDateTime;
							while (dateTime < availabilityItem.EndDateTime)
							{
								Range<DateTime> proposedNewTime = new Range<DateTime>
								{
									Start = dateTime,
									End = dateTime.AddMinutes((double)num4)
								};
								bool flag7 = proposedNewTime.End > availabilityItem.EndDateTime;
								if (flag7)
								{
									break;
								}
								List<AppointmentDTO> list10 = list9.Where<AppointmentDTO>((AppointmentDTO g) => !(proposedNewTime.End <= g.StartDateTime) && !(proposedNewTime.Start >= g.EndDateTime)).ToList<AppointmentDTO>();
								bool flag8 = list10.Count > 0;
								if (flag8)
								{
									list10.Sort((AppointmentDTO g1, AppointmentDTO g2) => g1.StartDateTime.CompareTo(g2.StartDateTime));
									DateTime endDateTime = list10[list10.Count - 1].EndDateTime;
									dateTime = ((endDateTime == dateTime) ? dateTime.AddMinutes((double)num4) : endDateTime);
								}
								else
								{
									AppointmentView av2 = new AppointmentView(availabilityItem, users);
									av2.Title = text;
									av2.StartDateTime = proposedNewTime.Start;
									av2.EndDateTime = proposedNewTime.End;
									av2.ID = ((channelAvailability2 == null || string.IsNullOrEmpty(channelAvailability2.Title)) ? num++.ToString() : (num++.ToString() + ":" + channelAvailability2.Title));
									bool flag9 = list.FirstOrDefault<AppointmentView>((AppointmentView g) => g.PrimaryAttendeeID == av2.PrimaryAttendeeID && g.StartDateTime == av2.StartDateTime && g.EndDateTime == av2.EndDateTime) == null;
									if (flag9)
									{
										av2.AppointmentId = num++;
										list.Add(av2);
									}
									dateTime = proposedNewTime.End;
								}
							}
						}
					}
				}
			}
			bool flag10 = studentPid > 0;
			if (flag10)
			{
				Func<AttendeeDTO, bool> <>9__12;
				List<AppointmentDTO> list11 = list7.Where<AppointmentDTO>(delegate(AppointmentDTO g)
				{
					bool flag15;
					if (g.Attendees != null)
					{
						IEnumerable<AttendeeDTO> attendees2 = g.Attendees;
						Func<AttendeeDTO, bool> func7;
						if ((func7 = <>9__12) == null)
						{
							func7 = (<>9__12 = (AttendeeDTO h) => h.Person.PersonId == studentPid);
						}
						flag15 = attendees2.FirstOrDefault<AttendeeDTO>(func7) != null;
					}
					else
					{
						flag15 = false;
					}
					return flag15;
				}).ToList<AppointmentDTO>();
				using (List<AppointmentDTO>.Enumerator enumerator10 = list11.GetEnumerator())
				{
					while (enumerator10.MoveNext())
					{
						AppointmentDTO wapp = enumerator10.Current;
						AppointmentView appointmentView = new AppointmentView(wapp);
						AttendeeView attendeeView2 = users.FirstOrDefault<AttendeeView>((AttendeeView h) => wapp.Attendees != null && wapp.Attendees.FirstOrDefault<AttendeeDTO>((AttendeeDTO q) => q.Person.PersonId == h.PersonId) != null);
						bool flag11 = attendeeView2 != null;
						if (flag11)
						{
							appointmentView.PrimaryAttendeeID = attendeeView2.PersonId.ToString();
						}
						appointmentView.Title = "Booked (you)";
						list.Add(appointmentView);
					}
				}
			}
			return list;
		}
	}
}
