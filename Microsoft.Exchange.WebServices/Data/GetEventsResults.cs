using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of notification events.
	/// </summary>
	// Token: 0x020002B5 RID: 693
	public sealed class GetEventsResults
	{
		/// <summary>
		/// Gets the XML element name to event type mapping.
		/// </summary>
		/// <value>The XML element name to event type mapping.</value>
		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x060018C2 RID: 6338 RVA: 0x000437E9 File Offset: 0x000427E9
		internal static Dictionary<string, EventType> XmlElementNameToEventTypeMap
		{
			get
			{
				return GetEventsResults.xmlElementNameToEventTypeMap.Member;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.GetEventsResults" /> class.
		/// </summary>
		// Token: 0x060018C3 RID: 6339 RVA: 0x000437F5 File Offset: 0x000427F5
		internal GetEventsResults()
		{
		}

		/// <summary>
		/// Loads from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		// Token: 0x060018C4 RID: 6340 RVA: 0x00043808 File Offset: 0x00042808
		internal void LoadFromXml(EwsServiceXmlReader reader)
		{
			reader.ReadStartElement(XmlNamespace.Messages, "Notification");
			this.subscriptionId = reader.ReadElementValue(XmlNamespace.Types, "SubscriptionId");
			this.previousWatermark = reader.ReadElementValue(XmlNamespace.Types, "PreviousWatermark");
			this.moreEventsAvailable = reader.ReadElementValue<bool>(XmlNamespace.Types, "MoreEvents");
			do
			{
				reader.Read();
				if (reader.IsStartElement())
				{
					string localName = reader.LocalName;
					EventType eventType;
					if (GetEventsResults.xmlElementNameToEventTypeMap.Member.TryGetValue(localName, out eventType))
					{
						this.newWatermark = reader.ReadElementValue(XmlNamespace.Types, "Watermark");
						if (eventType == EventType.Status)
						{
							reader.ReadEndElementIfNecessary(XmlNamespace.Types, localName);
						}
						else
						{
							this.LoadNotificationEventFromXml(reader, localName, eventType);
						}
					}
					else
					{
						reader.SkipCurrentElement();
					}
				}
			}
			while (!reader.IsEndElement(XmlNamespace.Messages, "Notification"));
		}

		/// <summary>
		/// Loads from json.
		/// </summary>
		/// <param name="eventsResponse">The events response.</param>
		/// <param name="service">The service.</param>
		// Token: 0x060018C5 RID: 6341 RVA: 0x000438C0 File Offset: 0x000428C0
		internal void LoadFromJson(JsonObject eventsResponse, ExchangeService service)
		{
			foreach (string text in eventsResponse.Keys)
			{
				string text2;
				if ((text2 = text) != null)
				{
					if (!(text2 == "SubscriptionId"))
					{
						if (!(text2 == "PreviousWatermark"))
						{
							if (!(text2 == "MoreEvents"))
							{
								if (text2 == "Events")
								{
									this.LoadEventsFromJson(eventsResponse.ReadAsArray(text), service);
								}
							}
							else
							{
								this.moreEventsAvailable = eventsResponse.ReadAsBool(text);
							}
						}
						else
						{
							this.previousWatermark = eventsResponse.ReadAsString(text);
						}
					}
					else
					{
						this.subscriptionId = eventsResponse.ReadAsString(text);
					}
				}
			}
		}

		/// <summary>
		/// Loads the events from json.
		/// </summary>
		/// <param name="jsonEventsArray">The json events array.</param>
		/// <param name="service">The service.</param>
		// Token: 0x060018C6 RID: 6342 RVA: 0x00043988 File Offset: 0x00042988
		private void LoadEventsFromJson(object[] jsonEventsArray, ExchangeService service)
		{
			foreach (JsonObject jsonObject in jsonEventsArray)
			{
				this.newWatermark = jsonObject.ReadAsString("Watermark");
				EventType eventType = jsonObject.ReadEnumValue<EventType>("NotificationType");
				if (eventType != EventType.Status)
				{
					NotificationEvent notificationEvent;
					if (jsonObject.ContainsKey("FolderId"))
					{
						notificationEvent = new FolderEvent(eventType, service.ConvertUniversalDateTimeStringToLocalDateTime(jsonObject.ReadAsString("TimeStamp")).Value);
					}
					else
					{
						notificationEvent = new ItemEvent(eventType, service.ConvertUniversalDateTimeStringToLocalDateTime(jsonObject.ReadAsString("TimeStamp")).Value);
					}
					notificationEvent.LoadFromJson(jsonObject, service);
					this.events.Add(notificationEvent);
				}
			}
		}

		/// <summary>
		/// Loads a notification event from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <param name="eventElementName">Name of the event XML element.</param>
		/// <param name="eventType">Type of the event.</param>
		// Token: 0x060018C7 RID: 6343 RVA: 0x00043A40 File Offset: 0x00042A40
		private void LoadNotificationEventFromXml(EwsServiceXmlReader reader, string eventElementName, EventType eventType)
		{
			DateTime dateTime = reader.ReadElementValue<DateTime>(XmlNamespace.Types, "TimeStamp");
			reader.Read();
			NotificationEvent notificationEvent;
			if (reader.LocalName == "FolderId")
			{
				notificationEvent = new FolderEvent(eventType, dateTime);
			}
			else
			{
				notificationEvent = new ItemEvent(eventType, dateTime);
			}
			notificationEvent.LoadFromXml(reader, eventElementName);
			this.events.Add(notificationEvent);
		}

		/// <summary>
		/// Gets the Id of the subscription the collection is associated with.
		/// </summary>
		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x060018C8 RID: 6344 RVA: 0x00043A98 File Offset: 0x00042A98
		internal string SubscriptionId
		{
			get
			{
				return this.subscriptionId;
			}
		}

		/// <summary>
		/// Gets the subscription's previous watermark.
		/// </summary>
		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x060018C9 RID: 6345 RVA: 0x00043AA0 File Offset: 0x00042AA0
		internal string PreviousWatermark
		{
			get
			{
				return this.previousWatermark;
			}
		}

		/// <summary>
		/// Gets the subscription's new watermark.
		/// </summary>
		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x060018CA RID: 6346 RVA: 0x00043AA8 File Offset: 0x00042AA8
		internal string NewWatermark
		{
			get
			{
				return this.newWatermark;
			}
		}

		/// <summary>
		/// Gets a value indicating whether more events are available on the Exchange server.
		/// </summary>
		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x060018CB RID: 6347 RVA: 0x00043AB0 File Offset: 0x00042AB0
		internal bool MoreEventsAvailable
		{
			get
			{
				return this.moreEventsAvailable;
			}
		}

		/// <summary>
		/// Gets the collection of folder events.
		/// </summary>
		/// <value>The folder events.</value>
		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x060018CC RID: 6348 RVA: 0x00043AB8 File Offset: 0x00042AB8
		public IEnumerable<FolderEvent> FolderEvents
		{
			get
			{
				return this.events.OfType<FolderEvent>();
			}
		}

		/// <summary>
		/// Gets the collection of item events.
		/// </summary>
		/// <value>The item events.</value>
		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x060018CD RID: 6349 RVA: 0x00043AC5 File Offset: 0x00042AC5
		public IEnumerable<ItemEvent> ItemEvents
		{
			get
			{
				return this.events.OfType<ItemEvent>();
			}
		}

		/// <summary>
		/// Gets the collection of all events.
		/// </summary>
		/// <value>The events.</value>
		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x060018CE RID: 6350 RVA: 0x00043AD2 File Offset: 0x00042AD2
		public Collection<NotificationEvent> AllEvents
		{
			get
			{
				return this.events;
			}
		}

		/// <summary>
		/// Map XML element name to notification event type.
		/// </summary>
		/// <remarks>
		/// If you add a new notification event type, you'll need to add a new entry to the dictionary here.
		/// </remarks>
		// Token: 0x040013D0 RID: 5072
		private static LazyMember<Dictionary<string, EventType>> xmlElementNameToEventTypeMap = new LazyMember<Dictionary<string, EventType>>(() => new Dictionary<string, EventType>
		{
			{
				"CopiedEvent",
				EventType.Copied
			},
			{
				"CreatedEvent",
				EventType.Created
			},
			{
				"DeletedEvent",
				EventType.Deleted
			},
			{
				"ModifiedEvent",
				EventType.Modified
			},
			{
				"MovedEvent",
				EventType.Moved
			},
			{
				"NewMailEvent",
				EventType.NewMail
			},
			{
				"StatusEvent",
				EventType.Status
			},
			{
				"FreeBusyChangedEvent",
				EventType.FreeBusyChanged
			}
		});

		/// <summary>
		/// Watermark in event.
		/// </summary>
		// Token: 0x040013D1 RID: 5073
		private string newWatermark;

		/// <summary>
		/// Subscription id.
		/// </summary>
		// Token: 0x040013D2 RID: 5074
		private string subscriptionId;

		/// <summary>
		/// Previous watermark.
		/// </summary>
		// Token: 0x040013D3 RID: 5075
		private string previousWatermark;

		/// <summary>
		/// True if more events available for this subscription.
		/// </summary>
		// Token: 0x040013D4 RID: 5076
		private bool moreEventsAvailable;

		/// <summary>
		/// Collection of notification events.
		/// </summary>
		// Token: 0x040013D5 RID: 5077
		private Collection<NotificationEvent> events = new Collection<NotificationEvent>();
	}
}
