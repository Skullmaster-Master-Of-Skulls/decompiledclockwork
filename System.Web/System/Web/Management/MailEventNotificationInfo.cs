using System;
using System.Net.Mail;

namespace System.Web.Management
{
	/// <summary>Provides information to the <see cref="T:System.Web.Management.TemplatedMailWebEventProvider" /> object about the current event notification.</summary>
	// Token: 0x0200017C RID: 380
	public sealed class MailEventNotificationInfo
	{
		// Token: 0x060014E4 RID: 5348 RVA: 0x0003FD2C File Offset: 0x0003DF2C
		internal MailEventNotificationInfo(MailMessage msg, WebBaseEventCollection events, DateTime lastNotificationUtc, int discardedSinceLastNotification, int eventsInBuffer, int notificationSequence, EventNotificationType notificationType, int eventsInNotification, int eventsRemaining, int messagesInNotification, int eventsLostDueToMessageLimit, int messageSequence)
		{
			this._events = events;
			this._lastNotificationUtc = lastNotificationUtc;
			this._discardedSinceLastNotification = discardedSinceLastNotification;
			this._eventsInBuffer = eventsInBuffer;
			this._notificationSequence = notificationSequence;
			this._notificationType = notificationType;
			this._eventsInNotification = eventsInNotification;
			this._eventsRemaining = eventsRemaining;
			this._messagesInNotification = messagesInNotification;
			this._eventsLostDueToMessageLimit = eventsLostDueToMessageLimit;
			this._messageSequence = messageSequence;
			this._msg = msg;
		}

		/// <summary>Gets a collection of events for the current message.</summary>
		/// <returns>A <see cref="T:System.Web.Management.WebBaseEventCollection" /> of events for the current message.</returns>
		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x060014E5 RID: 5349 RVA: 0x0003FD9C File Offset: 0x0003DF9C
		public WebBaseEventCollection Events
		{
			get
			{
				return this._events;
			}
		}

		/// <summary>Gets the type of the current notification.</summary>
		/// <returns>The <see cref="T:System.Web.Management.EventNotificationType" /> for the current notification.</returns>
		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x060014E6 RID: 5350 RVA: 0x0003FDA4 File Offset: 0x0003DFA4
		public EventNotificationType NotificationType
		{
			get
			{
				return this._notificationType;
			}
		}

		/// <summary>Gets the number of events being processed for the current notification.</summary>
		/// <returns>The number of events being processed for the current notification.</returns>
		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x060014E7 RID: 5351 RVA: 0x0003FDAC File Offset: 0x0003DFAC
		public int EventsInNotification
		{
			get
			{
				return this._eventsInNotification;
			}
		}

		/// <summary>Gets the number of events remaining in the buffer after the current notification.</summary>
		/// <returns>The number of events remaining in the buffer after the current notification.</returns>
		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x060014E8 RID: 5352 RVA: 0x0003FDB4 File Offset: 0x0003DFB4
		public int EventsRemaining
		{
			get
			{
				return this._eventsRemaining;
			}
		}

		/// <summary>Gets the total number of messages in the current notification.</summary>
		/// <returns>The total number of messages in the current notification.</returns>
		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x060014E9 RID: 5353 RVA: 0x0003FDBC File Offset: 0x0003DFBC
		public int MessagesInNotification
		{
			get
			{
				return this._messagesInNotification;
			}
		}

		/// <summary>Gets the number of events remaining in the buffer after the current notification.</summary>
		/// <returns>The number of events remaining in the buffer after the current notification.</returns>
		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x060014EA RID: 5354 RVA: 0x0003FDC4 File Offset: 0x0003DFC4
		public int EventsInBuffer
		{
			get
			{
				return this._eventsInBuffer;
			}
		}

		/// <summary>Gets the number of events discarded by the buffer since the last notification.</summary>
		/// <returns>The number of events discarded by the buffer since the last notification.</returns>
		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x060014EB RID: 5355 RVA: 0x0003FDCC File Offset: 0x0003DFCC
		public int EventsDiscardedByBuffer
		{
			get
			{
				return this._discardedSinceLastNotification;
			}
		}

		/// <summary>Gets the number of events that are discarded by the buffer because the buffer has exceeded the message limit for the current notification.</summary>
		/// <returns>The number of events discarded by the buffer because the buffer has exceeded the message limit for the current notification.</returns>
		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x060014EC RID: 5356 RVA: 0x0003FDD4 File Offset: 0x0003DFD4
		public int EventsDiscardedDueToMessageLimit
		{
			get
			{
				return this._eventsLostDueToMessageLimit;
			}
		}

		/// <summary>Gets the position of this notification within the total number of notifications made to date.</summary>
		/// <returns>The position of this notification within the total number of notifications made to date.</returns>
		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x060014ED RID: 5357 RVA: 0x0003FDDC File Offset: 0x0003DFDC
		public int NotificationSequence
		{
			get
			{
				return this._notificationSequence;
			}
		}

		/// <summary>Gets the position of this message in the sequence for the current notification.</summary>
		/// <returns>The position of this message in the sequence for the current notification.</returns>
		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x060014EE RID: 5358 RVA: 0x0003FDE4 File Offset: 0x0003DFE4
		public int MessageSequence
		{
			get
			{
				return this._messageSequence;
			}
		}

		/// <summary>Gets the time of the previous notification.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> object that specifies the time of the previous notification.</returns>
		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x060014EF RID: 5359 RVA: 0x0003FDEC File Offset: 0x0003DFEC
		public DateTime LastNotificationUtc
		{
			get
			{
				return this._lastNotificationUtc;
			}
		}

		/// <summary>Gets the e-mail message that will be sent as the current message.</summary>
		/// <returns>A <see cref="T:System.Web.Mail.MailMessage" /> that specifies the e-mail message to send.</returns>
		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x060014F0 RID: 5360 RVA: 0x0003FDF4 File Offset: 0x0003DFF4
		public MailMessage Message
		{
			get
			{
				return this._msg;
			}
		}

		// Token: 0x04001595 RID: 5525
		private WebBaseEventCollection _events;

		// Token: 0x04001596 RID: 5526
		private DateTime _lastNotificationUtc;

		// Token: 0x04001597 RID: 5527
		private int _discardedSinceLastNotification;

		// Token: 0x04001598 RID: 5528
		private int _eventsInBuffer;

		// Token: 0x04001599 RID: 5529
		private int _notificationSequence;

		// Token: 0x0400159A RID: 5530
		private EventNotificationType _notificationType;

		// Token: 0x0400159B RID: 5531
		private int _eventsInNotification;

		// Token: 0x0400159C RID: 5532
		private int _eventsRemaining;

		// Token: 0x0400159D RID: 5533
		private int _messagesInNotification;

		// Token: 0x0400159E RID: 5534
		private int _eventsLostDueToMessageLimit;

		// Token: 0x0400159F RID: 5535
		private int _messageSequence;

		// Token: 0x040015A0 RID: 5536
		private MailMessage _msg;
	}
}
