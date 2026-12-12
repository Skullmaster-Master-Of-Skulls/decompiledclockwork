using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an event as exposed by push and pull notifications. 
	/// </summary>
	// Token: 0x020002B3 RID: 691
	public abstract class NotificationEvent
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.NotificationEvent" /> class.
		/// </summary>
		/// <param name="eventType">Type of the event.</param>
		/// <param name="timestamp">The event timestamp.</param>
		// Token: 0x060018B2 RID: 6322 RVA: 0x000435AE File Offset: 0x000425AE
		internal NotificationEvent(EventType eventType, DateTime timestamp)
		{
			this.eventType = eventType;
			this.timestamp = timestamp;
		}

		/// <summary>
		/// Load from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		// Token: 0x060018B3 RID: 6323 RVA: 0x000435C4 File Offset: 0x000425C4
		internal virtual void InternalLoadFromXml(EwsServiceXmlReader reader)
		{
		}

		/// <summary>
		/// Loads this NotificationEvent from XML.
		/// </summary>
		/// <param name="reader">The reader from which to read the notification event.</param>
		/// <param name="xmlElementName">The start XML element name of this notification event.</param>
		// Token: 0x060018B4 RID: 6324 RVA: 0x000435C6 File Offset: 0x000425C6
		internal void LoadFromXml(EwsServiceXmlReader reader, string xmlElementName)
		{
			this.InternalLoadFromXml(reader);
			reader.ReadEndElementIfNecessary(XmlNamespace.Types, xmlElementName);
		}

		/// <summary>
		/// Loads from json.
		/// </summary>
		/// <param name="jsonEvent">The json event.</param>
		/// <param name="service">The service.</param>
		// Token: 0x060018B5 RID: 6325
		internal abstract void LoadFromJson(JsonObject jsonEvent, ExchangeService service);

		/// <summary>
		/// Gets the type of this event.
		/// </summary>
		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x060018B6 RID: 6326 RVA: 0x000435D7 File Offset: 0x000425D7
		public EventType EventType
		{
			get
			{
				return this.eventType;
			}
		}

		/// <summary>
		/// Gets the date and time when the event occurred.
		/// </summary>
		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x060018B7 RID: 6327 RVA: 0x000435DF File Offset: 0x000425DF
		public DateTime TimeStamp
		{
			get
			{
				return this.timestamp;
			}
		}

		/// <summary>
		/// Gets the Id of the parent folder of the item or folder this event applie to.
		/// </summary>
		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x060018B8 RID: 6328 RVA: 0x000435E7 File Offset: 0x000425E7
		// (set) Token: 0x060018B9 RID: 6329 RVA: 0x000435EF File Offset: 0x000425EF
		public FolderId ParentFolderId
		{
			get
			{
				return this.parentFolderId;
			}
			internal set
			{
				this.parentFolderId = value;
			}
		}

		/// <summary>
		/// Gets the Id of the old parent folder of the item or folder this event applies to.
		/// OldParentFolderId is only meaningful when EventType is equal to either EventType.Moved or
		/// EventType.Copied. For all other event types, OldParentFolderId is null.
		/// </summary>
		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x060018BA RID: 6330 RVA: 0x000435F8 File Offset: 0x000425F8
		// (set) Token: 0x060018BB RID: 6331 RVA: 0x00043600 File Offset: 0x00042600
		public FolderId OldParentFolderId
		{
			get
			{
				return this.oldParentFolderId;
			}
			internal set
			{
				this.oldParentFolderId = value;
			}
		}

		/// <summary>
		/// Type of this event.
		/// </summary>
		// Token: 0x040013C9 RID: 5065
		private EventType eventType;

		/// <summary>
		/// Date and time when the event occurred.
		/// </summary>
		// Token: 0x040013CA RID: 5066
		private DateTime timestamp;

		/// <summary>
		/// Id of parent folder of the item or folder this event applies to.
		/// </summary>
		// Token: 0x040013CB RID: 5067
		private FolderId parentFolderId;

		/// <summary>
		/// Id of the old prarent foldero of the item or folder this event applies to.
		/// This property is only meaningful when EventType is equal to either EventType.Moved 
		/// or EventType.Copied. For all other event types, oldParentFolderId will be null.
		/// </summary>
		// Token: 0x040013CC RID: 5068
		private FolderId oldParentFolderId;
	}
}
