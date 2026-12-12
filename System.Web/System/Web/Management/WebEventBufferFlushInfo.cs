using System;

namespace System.Web.Management
{
	/// <summary>Contains the parameters defining the flush buffer characteristics.</summary>
	// Token: 0x02000181 RID: 385
	public sealed class WebEventBufferFlushInfo
	{
		// Token: 0x060014FF RID: 5375 RVA: 0x0003FF6D File Offset: 0x0003E16D
		internal WebEventBufferFlushInfo(WebBaseEventCollection events, EventNotificationType notificationType, int notificationSequence, DateTime lastNotification, int eventsDiscardedSinceLastNotification, int eventsInBuffer)
		{
			this._events = events;
			this._notificationType = notificationType;
			this._notificationSequence = notificationSequence;
			this._lastNotification = lastNotification;
			this._eventsDiscardedSinceLastNotification = eventsDiscardedSinceLastNotification;
			this._eventsInBuffer = eventsInBuffer;
		}

		/// <summary>Gets the events collection in the current message.</summary>
		/// <returns>The <see cref="T:System.Web.Management.WebBaseEventCollection" /> events contained in the current message.</returns>
		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06001500 RID: 5376 RVA: 0x0003FFA2 File Offset: 0x0003E1A2
		public WebBaseEventCollection Events
		{
			get
			{
				return this._events;
			}
		}

		/// <summary>Gets the date and the time of the last notification.</summary>
		/// <returns>The date and the time of the last notification.</returns>
		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06001501 RID: 5377 RVA: 0x0003FFAA File Offset: 0x0003E1AA
		public DateTime LastNotificationUtc
		{
			get
			{
				return this._lastNotification;
			}
		}

		/// <summary>Gets the number of events dropped since the last notification.</summary>
		/// <returns>The number of events dropped by the buffering mechanism since the last notification.</returns>
		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06001502 RID: 5378 RVA: 0x0003FFB2 File Offset: 0x0003E1B2
		public int EventsDiscardedSinceLastNotification
		{
			get
			{
				return this._eventsDiscardedSinceLastNotification;
			}
		}

		/// <summary>Gets the number of events in the buffer.</summary>
		/// <returns>The number of events in the buffer. </returns>
		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06001503 RID: 5379 RVA: 0x0003FFBA File Offset: 0x0003E1BA
		public int EventsInBuffer
		{
			get
			{
				return this._eventsInBuffer;
			}
		}

		/// <summary>Gets the message sequence in the current notification.</summary>
		/// <returns>The number indicating the message sequence order in the current notification, beginning with an index of zero.</returns>
		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06001504 RID: 5380 RVA: 0x0003FFC2 File Offset: 0x0003E1C2
		public int NotificationSequence
		{
			get
			{
				return this._notificationSequence;
			}
		}

		/// <summary>Gets the current notification type.</summary>
		/// <returns>One of the <see cref="T:System.Web.Management.EventNotificationType" /> values.</returns>
		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06001505 RID: 5381 RVA: 0x0003FFCA File Offset: 0x0003E1CA
		public EventNotificationType NotificationType
		{
			get
			{
				return this._notificationType;
			}
		}

		// Token: 0x040015AE RID: 5550
		private WebBaseEventCollection _events;

		// Token: 0x040015AF RID: 5551
		private DateTime _lastNotification;

		// Token: 0x040015B0 RID: 5552
		private int _eventsDiscardedSinceLastNotification;

		// Token: 0x040015B1 RID: 5553
		private int _eventsInBuffer;

		// Token: 0x040015B2 RID: 5554
		private int _notificationSequence;

		// Token: 0x040015B3 RID: 5555
		private EventNotificationType _notificationType;
	}
}
