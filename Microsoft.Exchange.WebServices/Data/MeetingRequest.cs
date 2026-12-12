using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a meeting request that an attendee can accept or decline. Properties available on meeting requests are defined in the MeetingRequestSchema class.
	/// </summary>
	// Token: 0x0200019D RID: 413
	[ServiceObjectDefinition("MeetingRequest")]
	public class MeetingRequest : MeetingMessage, ICalendarActionProvider
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.MeetingRequest" /> class.
		/// </summary>
		/// <param name="parentAttachment">The parent attachment.</param>
		// Token: 0x06001395 RID: 5013 RVA: 0x00036491 File Offset: 0x00035491
		internal MeetingRequest(ItemAttachment parentAttachment)
			: base(parentAttachment)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.MeetingRequest" /> class.
		/// </summary>
		/// <param name="service">EWS service to which this object belongs.</param>
		// Token: 0x06001396 RID: 5014 RVA: 0x0003649A File Offset: 0x0003549A
		internal MeetingRequest(ExchangeService service)
			: base(service)
		{
		}

		/// <summary>
		/// Binds to an existing meeting request and loads the specified set of properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the meeting request.</param>
		/// <param name="id">The Id of the meeting request to bind to.</param>
		/// <param name="propertySet">The set of properties to load.</param>
		/// <returns>A MeetingRequest instance representing the meeting request corresponding to the specified Id.</returns>
		// Token: 0x06001397 RID: 5015 RVA: 0x000364A3 File Offset: 0x000354A3
		public new static MeetingRequest Bind(ExchangeService service, ItemId id, PropertySet propertySet)
		{
			return service.BindToItem<MeetingRequest>(id, propertySet);
		}

		/// <summary>
		/// Binds to an existing meeting request and loads its first class properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the meeting request.</param>
		/// <param name="id">The Id of the meeting request to bind to.</param>
		/// <returns>A MeetingRequest instance representing the meeting request corresponding to the specified Id.</returns>
		// Token: 0x06001398 RID: 5016 RVA: 0x000364AD File Offset: 0x000354AD
		public new static MeetingRequest Bind(ExchangeService service, ItemId id)
		{
			return MeetingRequest.Bind(service, id, PropertySet.FirstClassProperties);
		}

		/// <summary>
		/// Internal method to return the schema associated with this type of object.
		/// </summary>
		/// <returns>The schema associated with this type of object.</returns>
		// Token: 0x06001399 RID: 5017 RVA: 0x000364BB File Offset: 0x000354BB
		internal override ServiceObjectSchema GetSchema()
		{
			return MeetingRequestSchema.Instance;
		}

		/// <summary>
		/// Gets the minimum required server version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this service object type is supported.</returns>
		// Token: 0x0600139A RID: 5018 RVA: 0x000364C2 File Offset: 0x000354C2
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}

		/// <summary>
		/// Creates a local meeting acceptance message that can be customized and sent.
		/// </summary>
		/// <param name="tentative">Specifies whether the meeting will be tentatively accepted.</param>
		/// <returns>An AcceptMeetingInvitationMessage representing the meeting acceptance message. </returns>
		// Token: 0x0600139B RID: 5019 RVA: 0x000364C5 File Offset: 0x000354C5
		public AcceptMeetingInvitationMessage CreateAcceptMessage(bool tentative)
		{
			return new AcceptMeetingInvitationMessage(this, tentative);
		}

		/// <summary>
		/// Creates a local meeting declination message that can be customized and sent.
		/// </summary>
		/// <returns>A DeclineMeetingInvitation representing the meeting declination message. </returns>
		// Token: 0x0600139C RID: 5020 RVA: 0x000364CE File Offset: 0x000354CE
		public DeclineMeetingInvitationMessage CreateDeclineMessage()
		{
			return new DeclineMeetingInvitationMessage(this);
		}

		/// <summary>
		/// Accepts the meeting. Calling this method results in a call to EWS. 
		/// </summary>
		/// <param name="sendResponse">Indicates whether to send a response to the organizer.</param>
		/// <returns>
		/// A CalendarActionResults object containing the various items that were created or modified as a
		/// results of this operation.
		/// </returns>
		// Token: 0x0600139D RID: 5021 RVA: 0x000364D6 File Offset: 0x000354D6
		public CalendarActionResults Accept(bool sendResponse)
		{
			return this.InternalAccept(false, sendResponse);
		}

		/// <summary>
		/// Tentatively accepts the meeting. Calling this method results in a call to EWS. 
		/// </summary>
		/// <param name="sendResponse">Indicates whether to send a response to the organizer.</param>
		/// <returns>
		/// A CalendarActionResults object containing the various items that were created or modified as a
		/// results of this operation.
		/// </returns>
		// Token: 0x0600139E RID: 5022 RVA: 0x000364E0 File Offset: 0x000354E0
		public CalendarActionResults AcceptTentatively(bool sendResponse)
		{
			return this.InternalAccept(true, sendResponse);
		}

		/// <summary>
		/// Accepts the meeting.
		/// </summary>
		/// <param name="tentative">True if tentative accept.</param>
		/// <param name="sendResponse">Indicates whether to send a response to the organizer.</param>
		/// <returns>
		/// A CalendarActionResults object containing the various items that were created or modified as a
		/// results of this operation.
		/// </returns>
		// Token: 0x0600139F RID: 5023 RVA: 0x000364EC File Offset: 0x000354EC
		internal CalendarActionResults InternalAccept(bool tentative, bool sendResponse)
		{
			AcceptMeetingInvitationMessage acceptMeetingInvitationMessage = this.CreateAcceptMessage(tentative);
			if (sendResponse)
			{
				return acceptMeetingInvitationMessage.SendAndSaveCopy();
			}
			return acceptMeetingInvitationMessage.Save();
		}

		/// <summary>
		/// Declines the meeting invitation. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="sendResponse">Indicates whether to send a response to the organizer.</param>
		/// <returns>
		/// A CalendarActionResults object containing the various items that were created or modified as a
		/// results of this operation.
		/// </returns>
		// Token: 0x060013A0 RID: 5024 RVA: 0x00036514 File Offset: 0x00035514
		public CalendarActionResults Decline(bool sendResponse)
		{
			DeclineMeetingInvitationMessage declineMeetingInvitationMessage = this.CreateDeclineMessage();
			if (sendResponse)
			{
				return declineMeetingInvitationMessage.SendAndSaveCopy();
			}
			return declineMeetingInvitationMessage.Save();
		}

		/// <summary>
		/// Gets the type of this meeting request.
		/// </summary>
		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x060013A1 RID: 5025 RVA: 0x00036538 File Offset: 0x00035538
		public MeetingRequestType MeetingRequestType
		{
			get
			{
				return (MeetingRequestType)base.PropertyBag[MeetingRequestSchema.MeetingRequestType];
			}
		}

		/// <summary>
		/// Gets the a value representing the intended free/busy status of the meeting.
		/// </summary>
		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x060013A2 RID: 5026 RVA: 0x0003654F File Offset: 0x0003554F
		public LegacyFreeBusyStatus IntendedFreeBusyStatus
		{
			get
			{
				return (LegacyFreeBusyStatus)base.PropertyBag[MeetingRequestSchema.IntendedFreeBusyStatus];
			}
		}

		/// <summary>
		/// Gets the change highlights of the meeting request.
		/// </summary>
		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x060013A3 RID: 5027 RVA: 0x00036566 File Offset: 0x00035566
		public ChangeHighlights ChangeHighlights
		{
			get
			{
				return (ChangeHighlights)base.PropertyBag[MeetingRequestSchema.ChangeHighlights];
			}
		}

		/// <summary>
		/// Gets the Enhanced location object.
		/// </summary>
		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x060013A4 RID: 5028 RVA: 0x0003657D File Offset: 0x0003557D
		public EnhancedLocation EnhancedLocation
		{
			get
			{
				return (EnhancedLocation)base.PropertyBag[MeetingRequestSchema.EnhancedLocation];
			}
		}

		/// <summary>
		/// Gets the start time of the appointment.
		/// </summary>
		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x060013A5 RID: 5029 RVA: 0x00036594 File Offset: 0x00035594
		public DateTime Start
		{
			get
			{
				return (DateTime)base.PropertyBag[AppointmentSchema.Start];
			}
		}

		/// <summary>
		/// Gets the end time of the appointment.
		/// </summary>
		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x060013A6 RID: 5030 RVA: 0x000365AB File Offset: 0x000355AB
		public DateTime End
		{
			get
			{
				return (DateTime)base.PropertyBag[AppointmentSchema.End];
			}
		}

		/// <summary>
		/// Gets the original start time of this appointment.
		/// </summary>
		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x060013A7 RID: 5031 RVA: 0x000365C2 File Offset: 0x000355C2
		public DateTime OriginalStart
		{
			get
			{
				return (DateTime)base.PropertyBag[AppointmentSchema.OriginalStart];
			}
		}

		/// <summary>
		/// Gets a value indicating whether this appointment is an all day event.
		/// </summary>
		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x060013A8 RID: 5032 RVA: 0x000365D9 File Offset: 0x000355D9
		public bool IsAllDayEvent
		{
			get
			{
				return (bool)base.PropertyBag[AppointmentSchema.IsAllDayEvent];
			}
		}

		/// <summary>
		/// Gets a value indicating the free/busy status of the owner of this appointment. 
		/// </summary>
		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x060013A9 RID: 5033 RVA: 0x000365F0 File Offset: 0x000355F0
		public LegacyFreeBusyStatus LegacyFreeBusyStatus
		{
			get
			{
				return (LegacyFreeBusyStatus)base.PropertyBag[AppointmentSchema.LegacyFreeBusyStatus];
			}
		}

		/// <summary>
		/// Gets the location of this appointment.
		/// </summary>
		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x060013AA RID: 5034 RVA: 0x00036607 File Offset: 0x00035607
		public string Location
		{
			get
			{
				return (string)base.PropertyBag[AppointmentSchema.Location];
			}
		}

		/// <summary>
		/// Gets a text indicating when this appointment occurs. The text returned by When is localized using the Exchange Server culture or using the culture specified in the PreferredCulture property of the ExchangeService object this appointment is bound to.
		/// </summary>
		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x060013AB RID: 5035 RVA: 0x0003661E File Offset: 0x0003561E
		public string When
		{
			get
			{
				return (string)base.PropertyBag[AppointmentSchema.When];
			}
		}

		/// <summary>
		/// Gets a value indicating whether the appointment is a meeting.
		/// </summary>
		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x060013AC RID: 5036 RVA: 0x00036635 File Offset: 0x00035635
		public bool IsMeeting
		{
			get
			{
				return (bool)base.PropertyBag[AppointmentSchema.IsMeeting];
			}
		}

		/// <summary>
		///  Gets a value indicating whether the appointment has been cancelled.
		/// </summary>
		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x060013AD RID: 5037 RVA: 0x0003664C File Offset: 0x0003564C
		public bool IsCancelled
		{
			get
			{
				return (bool)base.PropertyBag[AppointmentSchema.IsCancelled];
			}
		}

		/// <summary>
		///  Gets a value indicating whether the appointment is recurring.
		/// </summary>
		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x060013AE RID: 5038 RVA: 0x00036663 File Offset: 0x00035663
		public bool IsRecurring
		{
			get
			{
				return (bool)base.PropertyBag[AppointmentSchema.IsRecurring];
			}
		}

		/// <summary>
		///  Gets a value indicating whether the meeting request has already been sent.
		/// </summary>
		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x060013AF RID: 5039 RVA: 0x0003667A File Offset: 0x0003567A
		public bool MeetingRequestWasSent
		{
			get
			{
				return (bool)base.PropertyBag[AppointmentSchema.MeetingRequestWasSent];
			}
		}

		/// <summary>
		/// Gets a value indicating the type of this appointment.
		/// </summary>
		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x060013B0 RID: 5040 RVA: 0x00036691 File Offset: 0x00035691
		public AppointmentType AppointmentType
		{
			get
			{
				return (AppointmentType)base.PropertyBag[AppointmentSchema.AppointmentType];
			}
		}

		/// <summary>
		/// Gets a value indicating what was the last response of the user that loaded this meeting.
		/// </summary>
		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x060013B1 RID: 5041 RVA: 0x000366A8 File Offset: 0x000356A8
		public MeetingResponseType MyResponseType
		{
			get
			{
				return (MeetingResponseType)base.PropertyBag[AppointmentSchema.MyResponseType];
			}
		}

		/// <summary>
		/// Gets the organizer of this meeting.
		/// </summary>
		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x060013B2 RID: 5042 RVA: 0x000366BF File Offset: 0x000356BF
		public EmailAddress Organizer
		{
			get
			{
				return (EmailAddress)base.PropertyBag[AppointmentSchema.Organizer];
			}
		}

		/// <summary>
		/// Gets a list of required attendees for this meeting.
		/// </summary>
		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x060013B3 RID: 5043 RVA: 0x000366D6 File Offset: 0x000356D6
		public AttendeeCollection RequiredAttendees
		{
			get
			{
				return (AttendeeCollection)base.PropertyBag[AppointmentSchema.RequiredAttendees];
			}
		}

		/// <summary>
		/// Gets a list of optional attendeed for this meeting.
		/// </summary>
		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x060013B4 RID: 5044 RVA: 0x000366ED File Offset: 0x000356ED
		public AttendeeCollection OptionalAttendees
		{
			get
			{
				return (AttendeeCollection)base.PropertyBag[AppointmentSchema.OptionalAttendees];
			}
		}

		/// <summary>
		/// Gets a list of resources for this meeting.
		/// </summary>
		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x060013B5 RID: 5045 RVA: 0x00036704 File Offset: 0x00035704
		public AttendeeCollection Resources
		{
			get
			{
				return (AttendeeCollection)base.PropertyBag[AppointmentSchema.Resources];
			}
		}

		/// <summary>
		/// Gets the number of calendar entries that conflict with this appointment in the authenticated user's calendar.
		/// </summary>
		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x060013B6 RID: 5046 RVA: 0x0003671B File Offset: 0x0003571B
		public int ConflictingMeetingCount
		{
			get
			{
				return (int)base.PropertyBag[AppointmentSchema.ConflictingMeetingCount];
			}
		}

		/// <summary>
		/// Gets the number of calendar entries that are adjacent to this appointment in the authenticated user's calendar.
		/// </summary>
		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x060013B7 RID: 5047 RVA: 0x00036732 File Offset: 0x00035732
		public int AdjacentMeetingCount
		{
			get
			{
				return (int)base.PropertyBag[AppointmentSchema.AdjacentMeetingCount];
			}
		}

		/// <summary>
		/// Gets a list of meetings that conflict with this appointment in the authenticated user's calendar.
		/// </summary>
		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x060013B8 RID: 5048 RVA: 0x00036749 File Offset: 0x00035749
		public ItemCollection<Appointment> ConflictingMeetings
		{
			get
			{
				return (ItemCollection<Appointment>)base.PropertyBag[AppointmentSchema.ConflictingMeetings];
			}
		}

		/// <summary>
		/// Gets a list of meetings that conflict with this appointment in the authenticated user's calendar.
		/// </summary>
		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x060013B9 RID: 5049 RVA: 0x00036760 File Offset: 0x00035760
		public ItemCollection<Appointment> AdjacentMeetings
		{
			get
			{
				return (ItemCollection<Appointment>)base.PropertyBag[AppointmentSchema.AdjacentMeetings];
			}
		}

		/// <summary>
		/// Gets the duration of this appointment.
		/// </summary>
		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x060013BA RID: 5050 RVA: 0x00036777 File Offset: 0x00035777
		public TimeSpan Duration
		{
			get
			{
				return (TimeSpan)base.PropertyBag[AppointmentSchema.Duration];
			}
		}

		/// <summary>
		/// Gets the name of the time zone this appointment is defined in.
		/// </summary>
		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x060013BB RID: 5051 RVA: 0x0003678E File Offset: 0x0003578E
		public string TimeZone
		{
			get
			{
				return (string)base.PropertyBag[AppointmentSchema.TimeZone];
			}
		}

		/// <summary>
		/// Gets the time when the attendee replied to the meeting request.
		/// </summary>
		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x060013BC RID: 5052 RVA: 0x000367A5 File Offset: 0x000357A5
		public DateTime AppointmentReplyTime
		{
			get
			{
				return (DateTime)base.PropertyBag[AppointmentSchema.AppointmentReplyTime];
			}
		}

		/// <summary>
		/// Gets the sequence number of this appointment.
		/// </summary>
		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x060013BD RID: 5053 RVA: 0x000367BC File Offset: 0x000357BC
		public int AppointmentSequenceNumber
		{
			get
			{
				return (int)base.PropertyBag[AppointmentSchema.AppointmentSequenceNumber];
			}
		}

		/// <summary>
		/// Gets the state of this appointment.
		/// </summary>
		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x060013BE RID: 5054 RVA: 0x000367D3 File Offset: 0x000357D3
		public int AppointmentState
		{
			get
			{
				return (int)base.PropertyBag[AppointmentSchema.AppointmentState];
			}
		}

		/// <summary>
		/// Gets the recurrence pattern for this meeting request.
		/// </summary>
		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x060013BF RID: 5055 RVA: 0x000367EA File Offset: 0x000357EA
		public Recurrence Recurrence
		{
			get
			{
				return (Recurrence)base.PropertyBag[AppointmentSchema.Recurrence];
			}
		}

		/// <summary>
		/// Gets an OccurrenceInfo identifying the first occurrence of this meeting.
		/// </summary>
		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x060013C0 RID: 5056 RVA: 0x00036801 File Offset: 0x00035801
		public OccurrenceInfo FirstOccurrence
		{
			get
			{
				return (OccurrenceInfo)base.PropertyBag[AppointmentSchema.FirstOccurrence];
			}
		}

		/// <summary>
		/// Gets an OccurrenceInfo identifying the last occurrence of this meeting.
		/// </summary>
		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x060013C1 RID: 5057 RVA: 0x00036818 File Offset: 0x00035818
		public OccurrenceInfo LastOccurrence
		{
			get
			{
				return (OccurrenceInfo)base.PropertyBag[AppointmentSchema.LastOccurrence];
			}
		}

		/// <summary>
		/// Gets a list of modified occurrences for this meeting.
		/// </summary>
		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x060013C2 RID: 5058 RVA: 0x0003682F File Offset: 0x0003582F
		public OccurrenceInfoCollection ModifiedOccurrences
		{
			get
			{
				return (OccurrenceInfoCollection)base.PropertyBag[AppointmentSchema.ModifiedOccurrences];
			}
		}

		/// <summary>
		/// Gets a list of deleted occurrences for this meeting.
		/// </summary>
		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x060013C3 RID: 5059 RVA: 0x00036846 File Offset: 0x00035846
		public DeletedOccurrenceInfoCollection DeletedOccurrences
		{
			get
			{
				return (DeletedOccurrenceInfoCollection)base.PropertyBag[AppointmentSchema.DeletedOccurrences];
			}
		}

		/// <summary>
		/// Gets time zone of the start property of this meeting request.
		/// </summary>
		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x060013C4 RID: 5060 RVA: 0x0003685D File Offset: 0x0003585D
		public TimeZoneInfo StartTimeZone
		{
			get
			{
				return (TimeZoneInfo)base.PropertyBag[AppointmentSchema.StartTimeZone];
			}
		}

		/// <summary>
		/// Gets time zone of the end property of this meeting request.
		/// </summary>
		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x060013C5 RID: 5061 RVA: 0x00036874 File Offset: 0x00035874
		public TimeZoneInfo EndTimeZone
		{
			get
			{
				return (TimeZoneInfo)base.PropertyBag[AppointmentSchema.EndTimeZone];
			}
		}

		/// <summary>
		/// Gets the type of conferencing that will be used during the meeting.
		/// </summary>
		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x060013C6 RID: 5062 RVA: 0x0003688B File Offset: 0x0003588B
		public int ConferenceType
		{
			get
			{
				return (int)base.PropertyBag[AppointmentSchema.ConferenceType];
			}
		}

		/// <summary>
		/// Gets a value indicating whether new time proposals are allowed for attendees of this meeting.
		/// </summary>
		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x060013C7 RID: 5063 RVA: 0x000368A2 File Offset: 0x000358A2
		public bool AllowNewTimeProposal
		{
			get
			{
				return (bool)base.PropertyBag[AppointmentSchema.AllowNewTimeProposal];
			}
		}

		/// <summary>
		/// Gets a value indicating whether this is an online meeting.
		/// </summary>
		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x060013C8 RID: 5064 RVA: 0x000368B9 File Offset: 0x000358B9
		public bool IsOnlineMeeting
		{
			get
			{
				return (bool)base.PropertyBag[AppointmentSchema.IsOnlineMeeting];
			}
		}

		/// <summary>
		/// Gets the URL of the meeting workspace. A meeting workspace is a shared Web site for planning meetings and tracking results.
		/// </summary>
		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x060013C9 RID: 5065 RVA: 0x000368D0 File Offset: 0x000358D0
		public string MeetingWorkspaceUrl
		{
			get
			{
				return (string)base.PropertyBag[AppointmentSchema.MeetingWorkspaceUrl];
			}
		}

		/// <summary>
		/// Gets the URL of the Microsoft NetShow online meeting.
		/// </summary>
		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x060013CA RID: 5066 RVA: 0x000368E7 File Offset: 0x000358E7
		public string NetShowUrl
		{
			get
			{
				return (string)base.PropertyBag[AppointmentSchema.NetShowUrl];
			}
		}
	}
}
