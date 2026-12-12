using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.Appointments;
using TechnoPro.ClockWorkServer.Contracts.DTO.AppointmentsCalendar;
using TechnoPro.ClockWorkServer.Contracts.DTO.People;
using TechnoPro.Common.ClientManager.Notifications.Entities;

namespace TechnoPro.Common.ClientManager.Notifications.AppointmentNotifications
{
	// Token: 0x0200001D RID: 29
	public class AppointmentNotificationManager
	{
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00003886 File Offset: 0x00001A86
		public static AppointmentNotificationManager CurrentInstance
		{
			get
			{
				if (AppointmentNotificationManager._currentInstance == null)
				{
					AppointmentNotificationManager._currentInstance = new AppointmentNotificationManager();
				}
				return AppointmentNotificationManager._currentInstance;
			}
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x060000D1 RID: 209 RVA: 0x000038A0 File Offset: 0x00001AA0
		// (remove) Token: 0x060000D2 RID: 210 RVA: 0x000038D8 File Offset: 0x00001AD8
		public event EventHandler<CalendarRefreshRequiredEventArgs> OnCalendarRefreshRequired;

		// Token: 0x060000D3 RID: 211 RVA: 0x0000390D File Offset: 0x00001B0D
		private void FireOnCalendarRefreshRequired(CalendarRefreshRequiredEventArgs e)
		{
			EventHandler<CalendarRefreshRequiredEventArgs> onCalendarRefreshRequired = this.OnCalendarRefreshRequired;
			if (onCalendarRefreshRequired == null)
			{
				return;
			}
			onCalendarRefreshRequired(this, e);
		}

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x060000D4 RID: 212 RVA: 0x00003924 File Offset: 0x00001B24
		// (remove) Token: 0x060000D5 RID: 213 RVA: 0x0000395C File Offset: 0x00001B5C
		public event EventHandler<AppointmentDoubleBookingEventArgs> OnCheckIfAlreadyBookingNewAppointmentSlot;

		// Token: 0x060000D6 RID: 214 RVA: 0x00003994 File Offset: 0x00001B94
		private void FireOnCheckIfAlreadyBookingNewAppointmentSlot(BasicAppointmentInfo appInfo, string guid)
		{
			EventHandler<AppointmentDoubleBookingEventArgs> onCheckIfAlreadyBookingNewAppointmentSlot = this.OnCheckIfAlreadyBookingNewAppointmentSlot;
			if (onCheckIfAlreadyBookingNewAppointmentSlot == null)
			{
				return;
			}
			onCheckIfAlreadyBookingNewAppointmentSlot(this, new AppointmentDoubleBookingEventArgs
			{
				PersonId = ((appInfo.AttendeePersonIds != null && appInfo.AttendeePersonIds.Count > 0) ? appInfo.AttendeePersonIds[0] : 0),
				StartDateTime = appInfo.StartDateTime,
				EndDateTime = appInfo.EndDateTime,
				Guid = guid
			});
		}

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x060000D7 RID: 215 RVA: 0x00003A04 File Offset: 0x00001C04
		// (remove) Token: 0x060000D8 RID: 216 RVA: 0x00003A3C File Offset: 0x00001C3C
		public event EventHandler<AppointmentDoubleBookingWarningEventArgs> OnSomeoneElseIsAlreadyBookingThisAppointment;

		// Token: 0x060000D9 RID: 217 RVA: 0x00003A71 File Offset: 0x00001C71
		private void FireOnSomeoneElseIsAlreadyBookingThisAppointment(string guid)
		{
			EventHandler<AppointmentDoubleBookingWarningEventArgs> onSomeoneElseIsAlreadyBookingThisAppointment = this.OnSomeoneElseIsAlreadyBookingThisAppointment;
			if (onSomeoneElseIsAlreadyBookingThisAppointment == null)
			{
				return;
			}
			onSomeoneElseIsAlreadyBookingThisAppointment(this, new AppointmentDoubleBookingWarningEventArgs
			{
				Guid = guid
			});
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00003A90 File Offset: 0x00001C90
		public async Task NotifyOthersAppointmentChangedOrDeletedAsync(params AppointmentForNotificationDTO[] appointmentsForNotification)
		{
			AppNotificationMessage appNotificationMessage = new AppNotificationMessage();
			appNotificationMessage.Code = eAppNotificationMessageCode.AppointmentCreateEnded;
			appNotificationMessage.AppInfos = appointmentsForNotification.Select<AppointmentForNotificationDTO, BasicAppointmentInfo>((AppointmentForNotificationDTO g) => new BasicAppointmentInfo
			{
				AppointmentId = g.AppointmentId,
				StartDateTime = g.StartDateTime,
				EndDateTime = g.EndDateTime,
				AttendeePersonIds = g.AttendeePersonIds
			}).ToList<BasicAppointmentInfo>();
			await this.NotifyAsync(appNotificationMessage, null);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00003ADC File Offset: 0x00001CDC
		public async Task NotifyOthersAppointmentChangedOrDeletedAsync(AppointmentDTO Appointment)
		{
			List<int> list = new List<int>();
			if (Appointment.Room != null)
			{
				list.Add(Appointment.Room.RoomId);
			}
			if (Appointment.Attendees != null)
			{
				list.AddRange(Appointment.Attendees.Select<AttendeeDTO, int>((AttendeeDTO a) => a.Person.PersonId));
			}
			await this.NotifyAsync(new AppNotificationMessage
			{
				Code = eAppNotificationMessageCode.AppointmentCreateEnded,
				AppInfos = new List<BasicAppointmentInfo>
				{
					new BasicAppointmentInfo
					{
						AttendeePersonIds = list,
						AppointmentId = Appointment.AppointmentId,
						StartDateTime = Appointment.StartDateTime,
						EndDateTime = Appointment.EndDateTime
					}
				}
			}, null);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00003B28 File Offset: 0x00001D28
		public async Task NotifyOthersAppointmentWasCreatedAsync(AppointmentDTO Appointment)
		{
			List<int> list = new List<int>();
			if (Appointment.Room != null)
			{
				list.Add(Appointment.Room.RoomId);
			}
			if (Appointment.Attendees != null)
			{
				list.AddRange(Appointment.Attendees.Select<AttendeeDTO, int>((AttendeeDTO a) => a.Person.PersonId));
			}
			await this.NotifyAsync(new AppNotificationMessage
			{
				Code = eAppNotificationMessageCode.AppointmentCreateEnded,
				AppInfos = new List<BasicAppointmentInfo>
				{
					new BasicAppointmentInfo
					{
						AttendeePersonIds = list,
						AppointmentId = Appointment.AppointmentId,
						StartDateTime = Appointment.StartDateTime,
						EndDateTime = Appointment.EndDateTime
					}
				}
			}, null);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00003B74 File Offset: 0x00001D74
		public async Task NotifyAsync(AppNotificationMessage msg, string Guid = null)
		{
			BasicAppointmentInfo basicAppointmentInfo = ((msg.AppInfos != null && msg.AppInfos.Count > 0) ? msg.AppInfos[0] : null);
			switch (msg.Code)
			{
			case eAppNotificationMessageCode.AppointmentCreateStarted:
				await this.NotifyAppointmentCreateStartedAsync(basicAppointmentInfo, Guid);
				break;
			case eAppNotificationMessageCode.AppointmentCreateEnded:
				this.NotifyAppointmentCreateEnded(msg.AppInfos, Guid);
				await this.NotifyOtherClockWorksRegardingAppointmentCreationModificationOrDeletionAsync(basicAppointmentInfo);
				break;
			case eAppNotificationMessageCode.AppointmentModifyStarted:
				this.NotifyAppointmentUpdateStarted(basicAppointmentInfo, Guid);
				break;
			case eAppNotificationMessageCode.AppointmentModifyEnded:
				this.NotifyAppointmentUpdateEnded(basicAppointmentInfo, Guid);
				await this.NotifyOtherClockWorksRegardingAppointmentCreationModificationOrDeletionAsync(basicAppointmentInfo);
				break;
			case eAppNotificationMessageCode.AppointmentDeleted:
				this.NotifyAppointmentDeleted(basicAppointmentInfo);
				await this.NotifyOtherClockWorksRegardingAppointmentCreationModificationOrDeletionAsync(basicAppointmentInfo);
				break;
			case eAppNotificationMessageCode.CalendarRefreshRequired:
				this.FireOnCalendarRefreshRequired(new CalendarRefreshRequiredEventArgs
				{
					AppointmentInfos = msg.AppInfos
				});
				break;
			case eAppNotificationMessageCode.CheckIfAlreadyBookingNewAppSlotRequested:
				if (basicAppointmentInfo != null)
				{
					this.FireOnCheckIfAlreadyBookingNewAppointmentSlot(msg.AppInfos[0], Guid);
				}
				break;
			case eAppNotificationMessageCode.ImAlreadyBookingNewAppSlotNotify_TellOtherClockWorks:
				if (!string.IsNullOrEmpty(Guid))
				{
					await this.NotifyOtherClockWorksThatImAlreadyEditingThisAppointmentAsync(Guid);
				}
				break;
			case eAppNotificationMessageCode.ImAlreadyBookingNewAppSlotNotify_NotifyInternal:
				if (!string.IsNullOrEmpty(Guid))
				{
					this.FireOnSomeoneElseIsAlreadyBookingThisAppointment(Guid);
				}
				break;
			case eAppNotificationMessageCode.NotifyStudentIsWaiting:
				this.NotifyAppointmentUpdateEnded(basicAppointmentInfo, Guid);
				if (!string.IsNullOrEmpty(Guid))
				{
					await ClientNotificationManager.CurrentInstance.SendPrivateMessageAsync(Guid, MessageCode.STUDENT_WAITING, new MessageParameters());
				}
				break;
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00003BC8 File Offset: 0x00001DC8
		private async Task NotifyOtherClockWorksThatImAlreadyEditingThisAppointmentAsync(string guid)
		{
			MessageParameters messageParameters = new MessageParameters
			{
				{ "guid", guid },
				{
					"code",
					1008.ToString()
				}
			};
			InstantMessage instantMessage = new InstantMessage
			{
				Code = MessageCode.SYSTEM_MESSAGE,
				Message = "",
				Parameters = messageParameters
			};
			await ClientNotificationManager.CurrentInstance.SendMessageToEveryoneAsync(new MessageContent
			{
				Message = instantMessage
			});
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00003C0C File Offset: 0x00001E0C
		private async Task NotifyOtherClockWorksRegardingAppointmentCreationModificationOrDeletionAsync(BasicAppointmentInfo Appointment)
		{
			if (Appointment != null)
			{
				List<int> list = ((Appointment.AttendeePersonIds != null) ? Appointment.AttendeePersonIds.ToList<int>() : new List<int>());
				BaseBasicAppointmentDTO baseBasicAppointmentDTO = new BaseBasicAppointmentDTO();
				baseBasicAppointmentDTO.AppointmentId = Appointment.AppointmentId;
				baseBasicAppointmentDTO.StartDateTime = Appointment.StartDateTime;
				baseBasicAppointmentDTO.EndDateTime = Appointment.EndDateTime;
				baseBasicAppointmentDTO.Attendees = list.ConvertAll<AttendeeDTO>((int f) => new AttendeeDTO
				{
					Person = new PersonBaseDTO
					{
						PersonId = f
					}
				});
				MessageAppointmentsParameter messageAppointmentsParameterFromAppointment = baseBasicAppointmentDTO.GetMessageAppointmentsParameterFromAppointment();
				MessageParameters messageParameters = new MessageParameters();
				List<MessageAppointmentsParameter> list2 = new List<MessageAppointmentsParameter> { messageAppointmentsParameterFromAppointment };
				messageParameters.Add("apps", list2.GetXmlFromMessageAppointmentsParameters());
				messageParameters.Add("code", 1001.ToString());
				InstantMessage instantMessage = new InstantMessage
				{
					Code = MessageCode.SYSTEM_MESSAGE,
					Message = "",
					Parameters = messageParameters
				};
				await ClientNotificationManager.CurrentInstance.SendMessageToEveryoneAsync(new MessageContent
				{
					Message = instantMessage
				});
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00003C50 File Offset: 0x00001E50
		private async Task NotifyAppointmentCreateStartedAsync(BasicAppointmentInfo appInfo, string Guid)
		{
			MessageParameters messageParameters = new MessageParameters
			{
				{ "guid", Guid },
				{
					"code",
					1007.ToString()
				},
				{
					"pid",
					(appInfo.AttendeePersonIds == null || appInfo.AttendeePersonIds.Count < 1) ? "0" : appInfo.AttendeePersonIds[0].ToString()
				},
				{
					"startdate",
					appInfo.StartDateTime.ToString("yyyy-MM-dd H:mm")
				},
				{
					"enddate",
					appInfo.EndDateTime.ToString("yyyy-MM-dd H:mm")
				}
			};
			await ClientNotificationManager.CurrentInstance.SendMessageToEveryoneAsync(new MessageContent
			{
				Message = new InstantMessage
				{
					Code = MessageCode.SYSTEM_MESSAGE,
					From = ClientNotificationManager.CurrentInstance.CurrentUser,
					Parameters = messageParameters
				}
			});
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00003C9B File Offset: 0x00001E9B
		private void NotifyAppointmentCreateEnded(IList<BasicAppointmentInfo> appInfos, string Guid)
		{
			this.FireOnCalendarRefreshRequired(new CalendarRefreshRequiredEventArgs
			{
				AppointmentInfos = appInfos
			});
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00003CAF File Offset: 0x00001EAF
		private void NotifyAppointmentDeleted(BasicAppointmentInfo appInfo)
		{
			this.FireOnCalendarRefreshRequired(new CalendarRefreshRequiredEventArgs
			{
				AppointmentInfos = new List<BasicAppointmentInfo> { appInfo }
			});
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00002946 File Offset: 0x00000B46
		private void NotifyAppointmentUpdateStarted(BasicAppointmentInfo appinfo, string Guid)
		{
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00003CAF File Offset: 0x00001EAF
		private void NotifyAppointmentUpdateEnded(BasicAppointmentInfo appInfo, string Guid)
		{
			this.FireOnCalendarRefreshRequired(new CalendarRefreshRequiredEventArgs
			{
				AppointmentInfos = new List<BasicAppointmentInfo> { appInfo }
			});
		}

		// Token: 0x04000053 RID: 83
		private static AppointmentNotificationManager _currentInstance;
	}
}
