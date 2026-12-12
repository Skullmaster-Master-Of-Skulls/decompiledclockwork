using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ClockWorkLogger;
using TechnoPro.ClockWorkServer.Client.CallbackContracts;
using TechnoPro.ClockWorkServer.Client.Messaging.Core;
using TechnoPro.ClockWorkServer.Client.Services.Exceptions;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.Common.ClientManager.ClientCaching;
using TechnoPro.Common.ClientManager.Notifications.AlternateFormatNotifications;
using TechnoPro.Common.ClientManager.Notifications.AppointmentNotifications;
using TechnoPro.Common.ClientManager.Notifications.AppointmentsReminder;
using TechnoPro.Common.ClientManager.Notifications.Entities;
using TechnoPro.Common.ClientManager.Notifications.MultiUserSimultaneousAccess;
using TechnoPro.Common.Public.Adapters;
using TechnoPro.Common.Public.Entities.AppointmentsReminder;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.ClientManager.Notifications
{
	// Token: 0x02000002 RID: 2
	public class ClientNotificationManager
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static ClientNotificationManager CurrentInstance
		{
			get
			{
				if (ClientNotificationManager._currentInstance == null)
				{
					ClientNotificationManager._currentInstance = new ClientNotificationManager();
				}
				return ClientNotificationManager._currentInstance;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002068 File Offset: 0x00000268
		public IM_User CurrentUser
		{
			get
			{
				if (!ObjectFactory.Resolve<ClientCache>().IsClockWorkServerEnable)
				{
					return null;
				}
				return MessagingManager.CurrentInstance.MessagingClient.CurrentUser;
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002087 File Offset: 0x00000287
		public ClientNotificationManager()
		{
			if (ObjectFactory.Resolve<ClientCache>().IsClockWorkServerEnable)
			{
				MessagingManager.CurrentInstance.OnMessageDelivery += async delegate(InstantMessage msg)
				{
					await this.CurrentInstance_OnMessageDelivery(msg);
				};
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000004 RID: 4 RVA: 0x000020B4 File Offset: 0x000002B4
		// (remove) Token: 0x06000005 RID: 5 RVA: 0x000020EC File Offset: 0x000002EC
		public event UserMessageReceivedHandler OnUserMessageReceived;

		// Token: 0x06000006 RID: 6 RVA: 0x00002124 File Offset: 0x00000324
		private void FireOnUserMessageReceived(InstantMessage msg)
		{
			UserMessageReceivedHandler onUserMessageReceived = this.OnUserMessageReceived;
			if (onUserMessageReceived != null)
			{
				onUserMessageReceived(new MessageEventArgs
				{
					InstantMessage = msg
				});
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000007 RID: 7 RVA: 0x00002150 File Offset: 0x00000350
		// (remove) Token: 0x06000008 RID: 8 RVA: 0x00002188 File Offset: 0x00000388
		public event OnMessageDeliveryEventHandler OnInstantMessageDelivered;

		// Token: 0x06000009 RID: 9 RVA: 0x000021C0 File Offset: 0x000003C0
		private void FireOnInstantMessageDelivered(InstantMessage msg)
		{
			OnMessageDeliveryEventHandler onInstantMessageDelivered = this.OnInstantMessageDelivered;
			if (onInstantMessageDelivered != null)
			{
				onInstantMessageDelivered(msg);
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000021E0 File Offset: 0x000003E0
		private async Task CurrentInstance_OnMessageDelivery(InstantMessage msg)
		{
			CWLogger.Logger.Trace("ClientNotificationManager.CurrentInstance_OnMessageDelivery:msc.Code={0}", msg.Code.ToString());
			MessageCode code = msg.Code;
			if (code != MessageCode.SYSTEM_MESSAGE)
			{
				if (code != MessageCode.APPOINTMENTS_REMINDER)
				{
					this.FireOnUserMessageReceived(msg);
				}
				else
				{
					List<AppointmentReminder> list = msg.Message.Deserialize<List<AppointmentReminder>>();
					AppointmentsReminderNotificationManager.CurrentInstance.NotifyAppointmentsReminder(list);
				}
			}
			else
			{
				string text = (msg.Parameters.ContainsKey("code") ? msg.Parameters["code"].ToLower() : "");
				int num;
				if (text.Length > 0 && int.TryParse(text, out num) && Enum.IsDefined(typeof(eMessageTypeCode), num))
				{
					eMessageTypeCode eMessageTypeCode = (eMessageTypeCode)num;
					if (eMessageTypeCode <= eMessageTypeCode.AlternateFormat_CancelledMediaJobListChanged)
					{
						switch (eMessageTypeCode)
						{
						case eMessageTypeCode.AppointmentCreated:
						{
							List<MessageAppointmentsParameter> list2 = msg.Parameters["apps"].GetMessageAppointmentsParametersFromXml();
							AppointmentNotificationManager currentInstance = AppointmentNotificationManager.CurrentInstance;
							AppNotificationMessage appNotificationMessage = new AppNotificationMessage();
							appNotificationMessage.Code = eAppNotificationMessageCode.CalendarRefreshRequired;
							appNotificationMessage.AppInfos = list2.ConvertAll<BasicAppointmentInfo>((MessageAppointmentsParameter f) => new BasicAppointmentInfo
							{
								StartDateTime = f.StartDate,
								EndDateTime = f.EndDate,
								AppointmentId = f.AppointmentId,
								AttendeePersonIds = f.PersonIds
							});
							await currentInstance.NotifyAsync(appNotificationMessage, null);
							goto IL_0639;
						}
						case eMessageTypeCode.AppointmentModified:
						{
							List<MessageAppointmentsParameter> list2 = msg.Parameters["apps"].GetMessageAppointmentsParametersFromXml();
							AppointmentNotificationManager currentInstance2 = AppointmentNotificationManager.CurrentInstance;
							AppNotificationMessage appNotificationMessage2 = new AppNotificationMessage();
							appNotificationMessage2.Code = eAppNotificationMessageCode.CalendarRefreshRequired;
							appNotificationMessage2.AppInfos = list2.ConvertAll<BasicAppointmentInfo>((MessageAppointmentsParameter f) => new BasicAppointmentInfo
							{
								StartDateTime = f.StartDate,
								EndDateTime = f.EndDate,
								AppointmentId = f.AppointmentId,
								AttendeePersonIds = f.PersonIds
							});
							await currentInstance2.NotifyAsync(appNotificationMessage2, null);
							goto IL_0639;
						}
						case eMessageTypeCode.AppointmentDeleted:
						{
							List<MessageAppointmentsParameter> list2 = msg.Parameters["apps"].GetMessageAppointmentsParametersFromXml();
							AppointmentNotificationManager currentInstance3 = AppointmentNotificationManager.CurrentInstance;
							AppNotificationMessage appNotificationMessage3 = new AppNotificationMessage();
							appNotificationMessage3.Code = eAppNotificationMessageCode.CalendarRefreshRequired;
							appNotificationMessage3.AppInfos = list2.ConvertAll<BasicAppointmentInfo>((MessageAppointmentsParameter f) => new BasicAppointmentInfo
							{
								StartDateTime = f.StartDate,
								EndDateTime = f.EndDate,
								AppointmentId = f.AppointmentId,
								AttendeePersonIds = f.PersonIds
							});
							await currentInstance3.NotifyAsync(appNotificationMessage3, null);
							goto IL_0639;
						}
						case eMessageTypeCode.StudentCreated:
						case eMessageTypeCode.StudentModified:
						case eMessageTypeCode.StudentDeleted:
							goto IL_0639;
						case eMessageTypeCode.AskIfAnyoneCreatingNewAppointment:
							try
							{
								int num2 = int.Parse(msg.Parameters["pid"]);
								DateTime dateTime = DateTime.Parse(msg.Parameters["startdate"]);
								DateTime dateTime2 = DateTime.Parse(msg.Parameters["enddate"]);
								string text2 = msg.Parameters["guid"];
								await AppointmentNotificationManager.CurrentInstance.NotifyAsync(new AppNotificationMessage
								{
									Code = eAppNotificationMessageCode.CheckIfAlreadyBookingNewAppSlotRequested,
									AppInfos = new List<BasicAppointmentInfo>
									{
										new BasicAppointmentInfo
										{
											AttendeePersonIds = new List<int> { num2 },
											StartDateTime = dateTime,
											EndDateTime = dateTime2
										}
									}
								}, text2);
								goto IL_0639;
							}
							catch
							{
								goto IL_0639;
							}
							break;
						case eMessageTypeCode.RespondToAskIfAnyoneCreatingNewAppointment:
							break;
						default:
							switch (eMessageTypeCode)
							{
							case eMessageTypeCode.AlternateFormat_ToBeApprovedStudentMediaRequestListChanged:
								StudentMediaRequestNotificationManager.Current.FireOnToBeApprovedStudentMediaRequestListChanged();
								goto IL_0639;
							case eMessageTypeCode.AlternateFormat_InProgressStudentMediaRequestListChanged:
								StudentMediaRequestNotificationManager.Current.FireOnInProgressStudentMediaRequestListChanged();
								goto IL_0639;
							case eMessageTypeCode.AlternateFormat_CompletedStudentMediaRequestListChanged:
								StudentMediaRequestNotificationManager.Current.FireOnCompletedStudentMediaRequestListChanged();
								goto IL_0639;
							case eMessageTypeCode.AlternateFormat_InProgressMediaJobListChanged:
								MediaJobsNotificationManager.Current.FireOnInProgressMediaJobListChanged();
								goto IL_0639;
							case eMessageTypeCode.AlternateFormat_CompletedMediaJobListChanged:
								MediaJobsNotificationManager.Current.FireOnCompletedMediaJobListChanged();
								goto IL_0639;
							case eMessageTypeCode.AlternateFormat_CancelledMediaJobListChanged:
								MediaJobsNotificationManager.Current.FireOnCancelledMediaJobListChanged();
								goto IL_0639;
							default:
								goto IL_0639;
							}
							break;
						}
						string text3 = msg.Parameters["guid"];
						await AppointmentNotificationManager.CurrentInstance.NotifyAsync(new AppNotificationMessage
						{
							Code = eAppNotificationMessageCode.ImAlreadyBookingNewAppSlotNotify_NotifyInternal
						}, text3);
					}
					else if (eMessageTypeCode != eMessageTypeCode.MultiAccess_UserIsBroadcastingThatHeJustEnteredData)
					{
						if (eMessageTypeCode == eMessageTypeCode.MultiAccess_UserIsRespondingThatHeIsAlreadyEditingThisData)
						{
							MultiUserSimultaneousAccessNotificationManager.CurrentInstance.MessageReceived_UserIsRespondingThatHeIsAlreadyEditingThisData(msg);
						}
					}
					else
					{
						await MultiUserSimultaneousAccessNotificationManager.CurrentInstance.MessageReceived_UserIsBroadcastingThatHeJustEnteredDataAsync(msg);
					}
				}
			}
			IL_0639:
			this.FireOnInstantMessageDelivered(msg);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000222C File Offset: 0x0000042C
		private async Task SendPrivateMessageAsync(ClientNotificationManager.PrivateMessage privateMessage)
		{
			if (ObjectFactory.Resolve<ClientCache>().IsClockWorkServerEnable)
			{
				InstantMessage instantMessage = new InstantMessage
				{
					Parameters = privateMessage.MessageParameters,
					To = (privateMessage.ToUsername ?? ""),
					Code = privateMessage.Code,
					From = this.CurrentUser,
					Type = MessageType.Private,
					RequiredReceivingConfirmation = false,
					IssuedOn = DateTime.Now
				};
				await this.SendMessageAsync(instantMessage);
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002278 File Offset: 0x00000478
		internal async Task SendMessageToEveryoneAsync(MessageContent content)
		{
			if (ObjectFactory.Resolve<ClientCache>().IsClockWorkServerEnable)
			{
				InstantMessage message = content.Message;
				message.To = "";
				message.From = ClientNotificationManager.CurrentInstance.CurrentUser;
				message.Type = MessageType.Public;
				message.RequiredReceivingConfirmation = false;
				message.IssuedOn = DateTime.Now;
				await this.SendMessageAsync(message);
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000022C4 File Offset: 0x000004C4
		private async Task SendMessageToEveryoneAsync(MessageParameters parameters, string messageText = "")
		{
			InstantMessage instantMessage = new InstantMessage
			{
				Code = MessageCode.SYSTEM_MESSAGE,
				Message = messageText,
				Parameters = parameters
			};
			await this.SendMessageToEveryoneAsync(new MessageContent
			{
				Message = instantMessage
			});
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002318 File Offset: 0x00000518
		public bool IsMessageFromMyself(InstantMessage msg)
		{
			string text = ((msg == null || msg.From == null || msg.From.Username == null) ? "" : msg.From.Username);
			IM_User currentUser = ClientNotificationManager.CurrentInstance.CurrentUser;
			return currentUser != null && text == currentUser.Username;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000236C File Offset: 0x0000056C
		public async Task SendPrivateMessageAsync(string toUsername, MessageCode code, MessageParameters messageParameters = null)
		{
			if (ObjectFactory.Resolve<ClientCache>().IsClockWorkServerEnable)
			{
				ClientNotificationManager.PrivateMessage privateMessage = new ClientNotificationManager.PrivateMessage
				{
					MessageParameters = messageParameters,
					ToUsername = toUsername,
					Code = code
				};
				await this.SendPrivateMessageAsync(privateMessage);
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000023C8 File Offset: 0x000005C8
		public void SendMessage(InstantMessage msg)
		{
			if (!ObjectFactory.Resolve<ClientCache>().IsClockWorkServerEnable)
			{
				return;
			}
			try
			{
				MessagingManager.CurrentInstance.MessagingClient.SendMessage(msg);
			}
			catch (ConnectionFailedException)
			{
				MessagingManager.CurrentInstance.MessagingClient.SendMessage(msg);
			}
			catch
			{
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002428 File Offset: 0x00000628
		public async Task SendMessageAsync(InstantMessage msg)
		{
			if (ObjectFactory.Resolve<ClientCache>().IsClockWorkServerEnable)
			{
				try
				{
					await Task.Run(delegate
					{
						MessagingManager.CurrentInstance.MessagingClient.SendMessage(msg);
					}).ConfigureAwait(false);
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000246C File Offset: 0x0000066C
		internal async Task SendMessageToEveryoneAsync(eMessageTypeCode msgCode, string messageText = "")
		{
			if (ObjectFactory.Resolve<ClientCache>().IsClockWorkServerEnable)
			{
				MessageParameters messageParameters = new MessageParameters();
				string text = "code";
				int num = (int)msgCode;
				messageParameters.Add(text, num.ToString());
				MessageParameters messageParameters2 = messageParameters;
				await this.SendMessageToEveryoneAsync(messageParameters2, messageText);
			}
		}

		// Token: 0x04000001 RID: 1
		public static ClientNotificationManager _currentInstance;

		// Token: 0x02000029 RID: 41
		internal class PrivateMessage
		{
			// Token: 0x17000038 RID: 56
			// (get) Token: 0x0600012D RID: 301 RVA: 0x00004521 File Offset: 0x00002721
			// (set) Token: 0x0600012E RID: 302 RVA: 0x00004529 File Offset: 0x00002729
			public MessageParameters MessageParameters { get; set; }

			// Token: 0x17000039 RID: 57
			// (get) Token: 0x0600012F RID: 303 RVA: 0x00004532 File Offset: 0x00002732
			// (set) Token: 0x06000130 RID: 304 RVA: 0x0000453A File Offset: 0x0000273A
			public string ToUsername { get; set; }

			// Token: 0x1700003A RID: 58
			// (get) Token: 0x06000131 RID: 305 RVA: 0x00004543 File Offset: 0x00002743
			// (set) Token: 0x06000132 RID: 306 RVA: 0x0000454B File Offset: 0x0000274B
			public MessageCode Code { get; set; }
		}
	}
}
