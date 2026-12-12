using System;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a meeting-related message. Properties available on meeting messages are defined in the MeetingMessageSchema class.
	/// </summary>
	// Token: 0x0200019B RID: 411
	[ServiceObjectDefinition("MeetingMessage")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class MeetingMessage : EmailMessage
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.MeetingMessage" /> class.
		/// </summary>
		/// <param name="parentAttachment">The parent attachment.</param>
		// Token: 0x0600137A RID: 4986 RVA: 0x000362BF File Offset: 0x000352BF
		internal MeetingMessage(ItemAttachment parentAttachment)
			: base(parentAttachment)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.MeetingMessage" /> class.
		/// </summary>
		/// <param name="service">EWS service to which this object belongs.</param>
		// Token: 0x0600137B RID: 4987 RVA: 0x000362C8 File Offset: 0x000352C8
		internal MeetingMessage(ExchangeService service)
			: base(service)
		{
		}

		/// <summary>
		/// Binds to an existing meeting message and loads the specified set of properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the meeting message.</param>
		/// <param name="id">The Id of the meeting message to bind to.</param>
		/// <param name="propertySet">The set of properties to load.</param>
		/// <returns>A MeetingMessage instance representing the meeting message corresponding to the specified Id.</returns>
		// Token: 0x0600137C RID: 4988 RVA: 0x000362D1 File Offset: 0x000352D1
		public new static MeetingMessage Bind(ExchangeService service, ItemId id, PropertySet propertySet)
		{
			return service.BindToItem<MeetingMessage>(id, propertySet);
		}

		/// <summary>
		/// Binds to an existing meeting message and loads its first class properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the meeting message.</param>
		/// <param name="id">The Id of the meeting message to bind to.</param>
		/// <returns>A MeetingMessage instance representing the meeting message corresponding to the specified Id.</returns>
		// Token: 0x0600137D RID: 4989 RVA: 0x000362DB File Offset: 0x000352DB
		public new static MeetingMessage Bind(ExchangeService service, ItemId id)
		{
			return MeetingMessage.Bind(service, id, PropertySet.FirstClassProperties);
		}

		/// <summary>
		/// Internal method to return the schema associated with this type of object.
		/// </summary>
		/// <returns>The schema associated with this type of object.</returns>
		// Token: 0x0600137E RID: 4990 RVA: 0x000362E9 File Offset: 0x000352E9
		internal override ServiceObjectSchema GetSchema()
		{
			return MeetingMessageSchema.Instance;
		}

		/// <summary>
		/// Gets the minimum required server version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this service object type is supported.</returns>
		// Token: 0x0600137F RID: 4991 RVA: 0x000362F0 File Offset: 0x000352F0
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}

		/// <summary>
		/// Gets the Id of the appointment associated with the meeting message.
		/// </summary>
		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06001380 RID: 4992 RVA: 0x000362F3 File Offset: 0x000352F3
		public ItemId AssociatedAppointmentId
		{
			get
			{
				return (ItemId)base.PropertyBag[MeetingMessageSchema.AssociatedAppointmentId];
			}
		}

		/// <summary>
		/// Gets a value indicating whether the meeting message is delegated.
		/// </summary>
		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06001381 RID: 4993 RVA: 0x0003630A File Offset: 0x0003530A
		public bool IsDelegated
		{
			get
			{
				return (bool)base.PropertyBag[MeetingMessageSchema.IsDelegated];
			}
		}

		/// <summary>
		/// Gets a value indicating whether the meeting message is out of date.
		/// </summary>
		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06001382 RID: 4994 RVA: 0x00036321 File Offset: 0x00035321
		public bool IsOutOfDate
		{
			get
			{
				return (bool)base.PropertyBag[MeetingMessageSchema.IsOutOfDate];
			}
		}

		/// <summary>
		///  Gets a value indicating whether the meeting message has been processed by Exchange (i.e. Exchange has noted
		///  the arrival of a meeting request and has created the associated meeting item in the calendar).
		/// </summary>
		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06001383 RID: 4995 RVA: 0x00036338 File Offset: 0x00035338
		public bool HasBeenProcessed
		{
			get
			{
				return (bool)base.PropertyBag[MeetingMessageSchema.HasBeenProcessed];
			}
		}

		/// <summary>
		/// Gets the isorganizer property for this meeting
		/// </summary>
		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06001384 RID: 4996 RVA: 0x0003634F File Offset: 0x0003534F
		public bool? IsOrganizer
		{
			get
			{
				return (bool?)base.PropertyBag[MeetingMessageSchema.IsOrganizer];
			}
		}

		/// <summary>
		/// Gets the type of response the meeting message represents.
		/// </summary>
		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06001385 RID: 4997 RVA: 0x00036366 File Offset: 0x00035366
		public MeetingResponseType ResponseType
		{
			get
			{
				return (MeetingResponseType)base.PropertyBag[MeetingMessageSchema.ResponseType];
			}
		}

		/// <summary>
		/// Gets the ICalendar Uid.
		/// </summary>
		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06001386 RID: 4998 RVA: 0x0003637D File Offset: 0x0003537D
		public string ICalUid
		{
			get
			{
				return (string)base.PropertyBag[MeetingMessageSchema.ICalUid];
			}
		}

		/// <summary>
		/// Gets the ICalendar RecurrenceId.
		/// </summary>
		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06001387 RID: 4999 RVA: 0x00036394 File Offset: 0x00035394
		public DateTime? ICalRecurrenceId
		{
			get
			{
				return (DateTime?)base.PropertyBag[MeetingMessageSchema.ICalRecurrenceId];
			}
		}

		/// <summary>
		/// Gets the ICalendar DateTimeStamp.
		/// </summary>
		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06001388 RID: 5000 RVA: 0x000363AB File Offset: 0x000353AB
		public DateTime? ICalDateTimeStamp
		{
			get
			{
				return (DateTime?)base.PropertyBag[MeetingMessageSchema.ICalDateTimeStamp];
			}
		}
	}
}
