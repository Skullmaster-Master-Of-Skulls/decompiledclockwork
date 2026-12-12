using System;
using System.Threading.Tasks;
using ClockWorkLogger;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.Adapters;
using TechnoPro.ClockWorkServer.Contracts.DTO.Notifications.MultiUserSimulatenousAccess;
using TechnoPro.ClockWorkServer.Contracts.DTO.People;
using TechnoPro.Common.ClientManager.Notifications.Entities;
using TechnoPro.Common.Public;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.ClientManager.Notifications.MultiUserSimultaneousAccess
{
	// Token: 0x02000003 RID: 3
	public class MultiUserSimultaneousAccessNotificationManager : IDisposable
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000024FF File Offset: 0x000006FF
		public static MultiUserSimultaneousAccessNotificationManager CurrentInstance
		{
			get
			{
				MultiUserSimultaneousAccessNotificationManager multiUserSimultaneousAccessNotificationManager;
				if ((multiUserSimultaneousAccessNotificationManager = MultiUserSimultaneousAccessNotificationManager._currentInstance) == null)
				{
					multiUserSimultaneousAccessNotificationManager = (MultiUserSimultaneousAccessNotificationManager._currentInstance = new MultiUserSimultaneousAccessNotificationManager());
				}
				return multiUserSimultaneousAccessNotificationManager;
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000015 RID: 21 RVA: 0x00002518 File Offset: 0x00000718
		// (remove) Token: 0x06000016 RID: 22 RVA: 0x00002550 File Offset: 0x00000750
		public event EventHandler<MultiUserSimultaneousAccessArgs> OnQueryAreYouEditingThisData;

		// Token: 0x06000017 RID: 23 RVA: 0x00002588 File Offset: 0x00000788
		private bool FireOnQueryAreYouEditingThisData(MultiAccessInfo multiAccessInfo)
		{
			MultiUserSimultaneousAccessArgs multiUserSimultaneousAccessArgs = new MultiUserSimultaneousAccessArgs
			{
				MultiAccessInfo = multiAccessInfo
			};
			EventHandler<MultiUserSimultaneousAccessArgs> onQueryAreYouEditingThisData = this.OnQueryAreYouEditingThisData;
			if (onQueryAreYouEditingThisData != null)
			{
				onQueryAreYouEditingThisData(this, multiUserSimultaneousAccessArgs);
			}
			return multiUserSimultaneousAccessArgs.AlreadyEditing;
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000018 RID: 24 RVA: 0x000025BC File Offset: 0x000007BC
		// (remove) Token: 0x06000019 RID: 25 RVA: 0x000025F4 File Offset: 0x000007F4
		public event EventHandler<MultiUserSimultaneousAccessArgs> OnAnotherUserIsAlreadyEditingMessageReceived;

		// Token: 0x0600001A RID: 26 RVA: 0x0000262C File Offset: 0x0000082C
		private void FireOnAnotherUserIsAlreadyEditingMessageReceived(MultiAccessInfo multiAccessInfo)
		{
			EventHandler<MultiUserSimultaneousAccessArgs> onAnotherUserIsAlreadyEditingMessageReceived = this.OnAnotherUserIsAlreadyEditingMessageReceived;
			if (onAnotherUserIsAlreadyEditingMessageReceived != null)
			{
				onAnotherUserIsAlreadyEditingMessageReceived(this, new MultiUserSimultaneousAccessArgs
				{
					MultiAccessInfo = multiAccessInfo
				});
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002658 File Offset: 0x00000858
		public async Task MessageReceived_UserIsBroadcastingThatHeJustEnteredDataAsync(InstantMessage msg)
		{
			if (!ClientNotificationManager.CurrentInstance.IsMessageFromMyself(msg))
			{
				MultiAccessInfo multiAccessInfoFromString = (msg.Parameters["info"] ?? "").GetMultiAccessInfoFromString();
				if (multiAccessInfoFromString != null && multiAccessInfoFromString.AccessType != eMultiAccessType.Unknown)
				{
					if (this.FireOnQueryAreYouEditingThisData(multiAccessInfoFromString))
					{
						MessageParameters messageParameters = new MessageParameters();
						messageParameters.Add("code", 5501.ToString());
						messageParameters.Add("info", multiAccessInfoFromString.GetStringFromMultiAccessInfo());
						await ClientNotificationManager.CurrentInstance.SendMessageToEveryoneAsync(new MessageContent
						{
							Message = new InstantMessage
							{
								Code = MessageCode.SYSTEM_MESSAGE,
								Parameters = messageParameters,
								From = ClientNotificationManager.CurrentInstance.CurrentUser
							}
						});
					}
				}
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000026A4 File Offset: 0x000008A4
		public void MessageReceived_UserIsRespondingThatHeIsAlreadyEditingThisData(InstantMessage msg)
		{
			if (ClientNotificationManager.CurrentInstance.IsMessageFromMyself(msg))
			{
				return;
			}
			MultiAccessInfo multiAccessInfoFromString = (msg.Parameters["info"] ?? "").GetMultiAccessInfoFromString();
			this.FireOnAnotherUserIsAlreadyEditingMessageReceived(multiAccessInfoFromString);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000026E8 File Offset: 0x000008E8
		private MultiAccessInfo GetNewMultiAccessInfo()
		{
			PersonBaseDTO personBaseDTO = (PersonBaseDTO)ObjectFactory.Resolve<ICacheStorageManager>()["cWhoAmI"];
			return new MultiAccessInfo
			{
				WhoIsAccessingPersonId = ((personBaseDTO != null) ? personBaseDTO.PersonId : 0),
				WhoIsAccessingDisplayName = ((personBaseDTO != null) ? personBaseDTO.GetName() : string.Empty)
			};
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002738 File Offset: 0x00000938
		public async Task NotifyEveryoneThatIJustStartedEditingAnAppointmentAsync(int appId)
		{
			MultiAccessInfo newMultiAccessInfo = this.GetNewMultiAccessInfo();
			newMultiAccessInfo.AccessType = eMultiAccessType.Appointment;
			newMultiAccessInfo.Context = new MultiAccessContext
			{
				AppointmentId = appId
			};
			await this.NotifyEveryoneThatIJustStartedEditingSomethingAsync(newMultiAccessInfo);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002784 File Offset: 0x00000984
		public async Task NotifyEveryoneThatIJustStartedEditingAccommodationsForAStudentAsync(int studentPersonId, int courseId)
		{
			MultiAccessInfo newMultiAccessInfo = this.GetNewMultiAccessInfo();
			newMultiAccessInfo.AccessType = eMultiAccessType.Accommodations;
			newMultiAccessInfo.Context = new MultiAccessContext
			{
				StudentPersonId = studentPersonId,
				AppointmentId = courseId
			};
			await this.NotifyEveryoneThatIJustStartedEditingSomethingAsync(newMultiAccessInfo);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000027D8 File Offset: 0x000009D8
		public async Task NotifyEveryoneThatIJustStartedEditingPerStudentDataForAStudentAsync(int studentPersonId, int screenNum)
		{
			MultiAccessInfo newMultiAccessInfo = this.GetNewMultiAccessInfo();
			newMultiAccessInfo.AccessType = eMultiAccessType.PerStudentForm;
			newMultiAccessInfo.Context = new MultiAccessContext
			{
				StudentPersonId = studentPersonId,
				ScreenNum = screenNum
			};
			await this.NotifyEveryoneThatIJustStartedEditingSomethingAsync(newMultiAccessInfo);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x0000282C File Offset: 0x00000A2C
		public async Task NotifyEveryoneThatIJustStartedEditingPerDateDataForAStudentAsync(int studentPersonId, int appointmentId, int screenNum)
		{
			MultiAccessInfo newMultiAccessInfo = this.GetNewMultiAccessInfo();
			newMultiAccessInfo.AccessType = eMultiAccessType.PerDateForm;
			newMultiAccessInfo.Context = new MultiAccessContext
			{
				StudentPersonId = studentPersonId,
				AppointmentId = appointmentId,
				ScreenNum = screenNum
			};
			await this.NotifyEveryoneThatIJustStartedEditingSomethingAsync(newMultiAccessInfo);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002888 File Offset: 0x00000A88
		public async Task NotifyEveryoneThatIJustStartedEditingSomethingAsync(MultiAccessInfo info)
		{
			try
			{
				MessageParameters messageParameters = new MessageParameters();
				messageParameters.Add("code", 5500.ToString());
				messageParameters.Add("info", info.GetStringFromMultiAccessInfo());
				await ClientNotificationManager.CurrentInstance.SendMessageToEveryoneAsync(new MessageContent
				{
					Message = new InstantMessage
					{
						Code = MessageCode.SYSTEM_MESSAGE,
						Parameters = messageParameters,
						From = ClientNotificationManager.CurrentInstance.CurrentUser
					}
				});
			}
			catch (Exception ex)
			{
				CWLogger.Logger.Error("Common.UI.ClientManager.Notifications.MultiUserSimultaneousAccess.MultiUserSimiltaneousAccessNotificationManager:NotifyEveryoneThatIJustStartedEditingSomethingAsync:err={0}", ex.ToString());
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000028CB File Offset: 0x00000ACB
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000028DA File Offset: 0x00000ADA
		private void Dispose(bool disposing)
		{
			if (!this.disposed)
			{
				this.disposed = true;
				CWLogger.Logger.Debug("MultiUserSimultaneousAccessNotificationManager::Dispose::It has been disposed.");
			}
		}

		// Token: 0x04000004 RID: 4
		private static MultiUserSimultaneousAccessNotificationManager _currentInstance;

		// Token: 0x04000007 RID: 7
		protected bool disposed;
	}
}
