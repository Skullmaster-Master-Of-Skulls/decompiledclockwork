using System;
using System.Collections.Generic;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an appointment or a meeting. Properties available on appointments are defined in the AppointmentSchema class.
	/// </summary>
	// Token: 0x02000196 RID: 406
	[Attachable]
	[ServiceObjectDefinition("CalendarItem")]
	public class Appointment : Item, ICalendarActionProvider
	{
		/// <summary>
		/// Initializes an unsaved local instance of <see cref="T:Microsoft.Exchange.WebServices.Data.Appointment" />. To bind to an existing appointment, use Appointment.Bind() instead.
		/// </summary>
		/// <param name="service">The ExchangeService instance to which this appointmtnt is bound.</param>
		// Token: 0x06001256 RID: 4694 RVA: 0x0003430D File Offset: 0x0003330D
		public Appointment(ExchangeService service)
			: base(service)
		{
			if (service.RequestedServerVersion == ExchangeVersion.Exchange2007_SP1)
			{
				this.StartTimeZone = service.TimeZone;
			}
		}

		/// <summary>
		/// Initializes a new instance of Appointment.
		/// </summary>
		/// <param name="parentAttachment">Parent attachment.</param>
		/// <param name="isNew">If true, attachment is new.</param>
		// Token: 0x06001257 RID: 4695 RVA: 0x0003432A File Offset: 0x0003332A
		internal Appointment(ItemAttachment parentAttachment, bool isNew)
			: base(parentAttachment)
		{
			if (parentAttachment.Service.RequestedServerVersion == ExchangeVersion.Exchange2007_SP1 && isNew)
			{
				this.StartTimeZone = parentAttachment.Service.TimeZone;
			}
		}

		/// <summary>
		/// Binds to an existing appointment and loads the specified set of properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the appointment.</param>
		/// <param name="id">The Id of the appointment to bind to.</param>
		/// <param name="propertySet">The set of properties to load.</param>
		/// <returns>An Appointment instance representing the appointment corresponding to the specified Id.</returns>
		// Token: 0x06001258 RID: 4696 RVA: 0x00034354 File Offset: 0x00033354
		public new static Appointment Bind(ExchangeService service, ItemId id, PropertySet propertySet)
		{
			return service.BindToItem<Appointment>(id, propertySet);
		}

		/// <summary>
		/// Binds to an existing appointment and loads its first class properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the appointment.</param>
		/// <param name="id">The Id of the appointment to bind to.</param>
		/// <returns>An Appointment instance representing the appointment corresponding to the specified Id.</returns>
		// Token: 0x06001259 RID: 4697 RVA: 0x0003435E File Offset: 0x0003335E
		public new static Appointment Bind(ExchangeService service, ItemId id)
		{
			return Appointment.Bind(service, id, PropertySet.FirstClassProperties);
		}

		/// <summary>
		/// Binds to an occurence of an existing appointment and loads its first class properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the appointment.</param>
		/// <param name="recurringMasterId">The Id of the recurring master that the index represents an occurrence of.</param>
		/// <param name="occurenceIndex">The index of the occurrence.</param>
		/// <returns>An Appointment instance representing the appointment occurence corresponding to the specified occurence index .</returns>
		// Token: 0x0600125A RID: 4698 RVA: 0x0003436C File Offset: 0x0003336C
		public static Appointment BindToOccurrence(ExchangeService service, ItemId recurringMasterId, int occurenceIndex)
		{
			return Appointment.BindToOccurrence(service, recurringMasterId, occurenceIndex, PropertySet.FirstClassProperties);
		}

		/// <summary>
		/// Binds to an occurence of an existing appointment and loads the specified set of properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the appointment.</param>
		/// <param name="recurringMasterId">The Id of the recurring master that the index represents an occurrence of.</param>
		/// <param name="occurenceIndex">The index of the occurrence.</param>
		/// <param name="propertySet">The set of properties to load.</param>
		/// <returns>An Appointment instance representing the appointment occurence corresponding to the specified occurence index.</returns>
		// Token: 0x0600125B RID: 4699 RVA: 0x0003437C File Offset: 0x0003337C
		public static Appointment BindToOccurrence(ExchangeService service, ItemId recurringMasterId, int occurenceIndex, PropertySet propertySet)
		{
			AppointmentOccurrenceId appointmentOccurrenceId = new AppointmentOccurrenceId(recurringMasterId.UniqueId, occurenceIndex);
			return Appointment.Bind(service, appointmentOccurrenceId, propertySet);
		}

		/// <summary>
		/// Binds to the master appointment of a recurring series and loads its first class properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the appointment.</param>
		/// <param name="occurrenceId">The Id of one of the occurrences in the series.</param>
		/// <returns>An Appointment instance representing the master appointment of the recurring series to which the specified occurrence belongs.</returns>
		// Token: 0x0600125C RID: 4700 RVA: 0x0003439E File Offset: 0x0003339E
		public static Appointment BindToRecurringMaster(ExchangeService service, ItemId occurrenceId)
		{
			return Appointment.BindToRecurringMaster(service, occurrenceId, PropertySet.FirstClassProperties);
		}

		/// <summary>
		/// Binds to the master appointment of a recurring series and loads the specified set of properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the appointment.</param>
		/// <param name="occurrenceId">The Id of one of the occurrences in the series.</param>
		/// <param name="propertySet">The set of properties to load.</param>
		/// <returns>An Appointment instance representing the master appointment of the recurring series to which the specified occurrence belongs.</returns>
		// Token: 0x0600125D RID: 4701 RVA: 0x000343AC File Offset: 0x000333AC
		public static Appointment BindToRecurringMaster(ExchangeService service, ItemId occurrenceId, PropertySet propertySet)
		{
			RecurringAppointmentMasterId recurringAppointmentMasterId = new RecurringAppointmentMasterId(occurrenceId.UniqueId);
			return Appointment.Bind(service, recurringAppointmentMasterId, propertySet);
		}

		/// <summary>
		/// Internal method to return the schema associated with this type of object.
		/// </summary>
		/// <returns>The schema associated with this type of object.</returns>
		// Token: 0x0600125E RID: 4702 RVA: 0x000343CD File Offset: 0x000333CD
		internal override ServiceObjectSchema GetSchema()
		{
			return AppointmentSchema.Instance;
		}

		/// <summary>
		/// Gets the minimum required server version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this service object type is supported.</returns>
		// Token: 0x0600125F RID: 4703 RVA: 0x000343D4 File Offset: 0x000333D4
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}

		/// <summary>
		/// Gets a value indicating whether a time zone SOAP header should be emitted in a CreateItem
		/// or UpdateItem request so this item can be property saved or updated.
		/// </summary>
		/// <param name="isUpdateOperation">Indicates whether the operation being petrformed is an update operation.</param>
		/// <returns>
		///     <c>true</c> if a time zone SOAP header should be emitted; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06001260 RID: 4704 RVA: 0x000343D8 File Offset: 0x000333D8
		internal override bool GetIsTimeZoneHeaderRequired(bool isUpdateOperation)
		{
			if (isUpdateOperation)
			{
				return false;
			}
			bool flag = base.PropertyBag.IsPropertyUpdated(AppointmentSchema.StartTimeZone);
			bool flag2 = base.PropertyBag.IsPropertyUpdated(AppointmentSchema.EndTimeZone);
			if (flag && flag2)
			{
				TimeZoneInfo timeZoneInfo;
				base.PropertyBag.TryGetProperty<TimeZoneInfo>(AppointmentSchema.StartTimeZone, out timeZoneInfo);
				TimeZoneInfo timeZoneInfo2;
				base.PropertyBag.TryGetProperty<TimeZoneInfo>(AppointmentSchema.EndTimeZone, out timeZoneInfo2);
				return timeZoneInfo == base.Service.TimeZone || timeZoneInfo2 == base.Service.TimeZone;
			}
			return true;
		}

		/// <summary>
		/// Determines whether properties defined with ScopedDateTimePropertyDefinition require custom time zone scoping.
		/// </summary>
		/// <returns>
		///     <c>true</c> if this item type requires custom scoping for scoped date/time properties; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06001261 RID: 4705 RVA: 0x00034458 File Offset: 0x00033458
		internal override bool GetIsCustomDateTimeScopingRequired()
		{
			return true;
		}

		/// <summary>
		/// Validates this instance.
		/// </summary>
		// Token: 0x06001262 RID: 4706 RVA: 0x0003445C File Offset: 0x0003345C
		internal override void Validate()
		{
			base.Validate();
			if (base.Service.RequestedServerVersion == ExchangeVersion.Exchange2007_SP1 && !base.Service.Exchange2007CompatibilityMode && (base.PropertyBag.IsPropertyUpdated(AppointmentSchema.Start) || base.PropertyBag.IsPropertyUpdated(AppointmentSchema.End) || base.PropertyBag.IsPropertyUpdated(AppointmentSchema.IsAllDayEvent) || base.PropertyBag.IsPropertyUpdated(AppointmentSchema.Recurrence)))
			{
				if (!base.PropertyBag.Contains(AppointmentSchema.StartTimeZone))
				{
					throw new ServiceLocalException(Strings.StartTimeZoneRequired);
				}
				this.StartTimeZone = this.StartTimeZone;
			}
		}

		/// <summary>
		/// Creates a reply response to the organizer and/or attendees of the meeting.
		/// </summary>
		/// <param name="replyAll">Indicates whether the reply should go to the organizer only or to all the attendees.</param>
		/// <returns>A ResponseMessage representing the reply response that can subsequently be modified and sent.</returns>
		// Token: 0x06001263 RID: 4707 RVA: 0x00034502 File Offset: 0x00033502
		public ResponseMessage CreateReply(bool replyAll)
		{
			base.ThrowIfThisIsNew();
			return new ResponseMessage(this, replyAll ? ResponseMessageType.ReplyAll : ResponseMessageType.Reply);
		}

		/// <summary>
		/// Replies to the organizer and/or the attendees of the meeting. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="bodyPrefix">The prefix to prepend to the body of the meeting.</param>
		/// <param name="replyAll">Indicates whether the reply should go to the organizer only or to all the attendees.</param>
		// Token: 0x06001264 RID: 4708 RVA: 0x00034518 File Offset: 0x00033518
		public void Reply(MessageBody bodyPrefix, bool replyAll)
		{
			ResponseMessage responseMessage = this.CreateReply(replyAll);
			responseMessage.BodyPrefix = bodyPrefix;
			responseMessage.SendAndSaveCopy();
		}

		/// <summary>
		/// Creates a forward message from this appointment.
		/// </summary>
		/// <returns>A ResponseMessage representing the forward response that can subsequently be modified and sent.</returns>
		// Token: 0x06001265 RID: 4709 RVA: 0x0003453A File Offset: 0x0003353A
		public ResponseMessage CreateForward()
		{
			base.ThrowIfThisIsNew();
			return new ResponseMessage(this, ResponseMessageType.Forward);
		}

		/// <summary>
		/// Forwards the appointment. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="bodyPrefix">The prefix to prepend to the original body of the message.</param>
		/// <param name="toRecipients">The recipients to forward the appointment to.</param>
		// Token: 0x06001266 RID: 4710 RVA: 0x00034549 File Offset: 0x00033549
		public void Forward(MessageBody bodyPrefix, params EmailAddress[] toRecipients)
		{
			this.Forward(bodyPrefix, (IEnumerable<EmailAddress>)toRecipients);
		}

		/// <summary>
		/// Forwards the appointment. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="bodyPrefix">The prefix to prepend to the original body of the message.</param>
		/// <param name="toRecipients">The recipients to forward the appointment to.</param>
		// Token: 0x06001267 RID: 4711 RVA: 0x00034558 File Offset: 0x00033558
		public void Forward(MessageBody bodyPrefix, IEnumerable<EmailAddress> toRecipients)
		{
			ResponseMessage responseMessage = this.CreateForward();
			responseMessage.BodyPrefix = bodyPrefix;
			responseMessage.ToRecipients.AddRange(toRecipients);
			responseMessage.SendAndSaveCopy();
		}

		/// <summary>
		/// Saves this appointment in the specified folder. Calling this method results in at least one call to EWS.
		/// Mutliple calls to EWS might be made if attachments have been added.
		/// </summary>
		/// <param name="destinationFolderName">The name of the folder in which to save this appointment.</param>
		/// <param name="sendInvitationsMode">Specifies if and how invitations should be sent if this appointment is a meeting.</param>
		// Token: 0x06001268 RID: 4712 RVA: 0x00034588 File Offset: 0x00033588
		public void Save(WellKnownFolderName destinationFolderName, SendInvitationsMode sendInvitationsMode)
		{
			base.InternalCreate(new FolderId(destinationFolderName), null, new SendInvitationsMode?(sendInvitationsMode));
		}

		/// <summary>
		/// Saves this appointment in the specified folder. Calling this method results in at least one call to EWS.
		/// Mutliple calls to EWS might be made if attachments have been added.
		/// </summary>
		/// <param name="destinationFolderId">The Id of the folder in which to save this appointment.</param>
		/// <param name="sendInvitationsMode">Specifies if and how invitations should be sent if this appointment is a meeting.</param>
		// Token: 0x06001269 RID: 4713 RVA: 0x000345B0 File Offset: 0x000335B0
		public void Save(FolderId destinationFolderId, SendInvitationsMode sendInvitationsMode)
		{
			EwsUtilities.ValidateParam(destinationFolderId, "destinationFolderId");
			base.InternalCreate(destinationFolderId, null, new SendInvitationsMode?(sendInvitationsMode));
		}

		/// <summary>
		/// Saves this appointment in the Calendar folder. Calling this method results in at least one call to EWS.
		/// Mutliple calls to EWS might be made if attachments have been added.
		/// </summary>
		/// <param name="sendInvitationsMode">Specifies if and how invitations should be sent if this appointment is a meeting.</param>
		// Token: 0x0600126A RID: 4714 RVA: 0x000345E0 File Offset: 0x000335E0
		public void Save(SendInvitationsMode sendInvitationsMode)
		{
			base.InternalCreate(null, null, new SendInvitationsMode?(sendInvitationsMode));
		}

		/// <summary>
		/// Applies the local changes that have been made to this appointment. Calling this method results in at least one call to EWS.
		/// Mutliple calls to EWS might be made if attachments have been added or removed.
		/// </summary>
		/// <param name="conflictResolutionMode">Specifies how conflicts should be resolved.</param>
		/// <param name="sendInvitationsOrCancellationsMode">Specifies if and how invitations or cancellations should be sent if this appointment is a meeting.</param>
		// Token: 0x0600126B RID: 4715 RVA: 0x00034604 File Offset: 0x00033604
		public void Update(ConflictResolutionMode conflictResolutionMode, SendInvitationsOrCancellationsMode sendInvitationsOrCancellationsMode)
		{
			base.InternalUpdate(null, conflictResolutionMode, null, new SendInvitationsOrCancellationsMode?(sendInvitationsOrCancellationsMode));
		}

		/// <summary>
		/// Deletes this appointment. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="deleteMode">The deletion mode.</param>
		/// <param name="sendCancellationsMode">Specifies if and how cancellations should be sent if this appointment is a meeting.</param>
		// Token: 0x0600126C RID: 4716 RVA: 0x0003462C File Offset: 0x0003362C
		public void Delete(DeleteMode deleteMode, SendCancellationsMode sendCancellationsMode)
		{
			this.InternalDelete(deleteMode, new SendCancellationsMode?(sendCancellationsMode), null);
		}

		/// <summary>
		/// Creates a local meeting acceptance message that can be customized and sent.
		/// </summary>
		/// <param name="tentative">Specifies whether the meeting will be tentatively accepted.</param>
		/// <returns>An AcceptMeetingInvitationMessage representing the meeting acceptance message. </returns>
		// Token: 0x0600126D RID: 4717 RVA: 0x0003464F File Offset: 0x0003364F
		public AcceptMeetingInvitationMessage CreateAcceptMessage(bool tentative)
		{
			return new AcceptMeetingInvitationMessage(this, tentative);
		}

		/// <summary>
		/// Creates a local meeting cancellation message that can be customized and sent.
		/// </summary>
		/// <returns>A CancelMeetingMessage representing the meeting cancellation message. </returns>
		// Token: 0x0600126E RID: 4718 RVA: 0x00034658 File Offset: 0x00033658
		public CancelMeetingMessage CreateCancelMeetingMessage()
		{
			return new CancelMeetingMessage(this);
		}

		/// <summary>
		/// Creates a local meeting declination message that can be customized and sent.
		/// </summary>
		/// <returns>A DeclineMeetingInvitation representing the meeting declination message. </returns>
		// Token: 0x0600126F RID: 4719 RVA: 0x00034660 File Offset: 0x00033660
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
		// Token: 0x06001270 RID: 4720 RVA: 0x00034668 File Offset: 0x00033668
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
		// Token: 0x06001271 RID: 4721 RVA: 0x00034672 File Offset: 0x00033672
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
		// Token: 0x06001272 RID: 4722 RVA: 0x0003467C File Offset: 0x0003367C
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
		/// Cancels the meeting and sends cancellation messages to all attendees. Calling this method results in a call to EWS.
		/// </summary>
		/// <returns>
		/// A CalendarActionResults object containing the various items that were created or modified as a
		/// results of this operation.
		/// </returns>
		// Token: 0x06001273 RID: 4723 RVA: 0x000346A1 File Offset: 0x000336A1
		public CalendarActionResults CancelMeeting()
		{
			return this.CreateCancelMeetingMessage().SendAndSaveCopy();
		}

		/// <summary>
		/// Cancels the meeting and sends cancellation messages to all attendees. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="cancellationMessageText">Cancellation message text sent to all attendees.</param>
		/// <returns>
		/// A CalendarActionResults object containing the various items that were created or modified as a
		/// results of this operation.
		/// </returns>
		// Token: 0x06001274 RID: 4724 RVA: 0x000346B0 File Offset: 0x000336B0
		public CalendarActionResults CancelMeeting(string cancellationMessageText)
		{
			CancelMeetingMessage cancelMeetingMessage = this.CreateCancelMeetingMessage();
			cancelMeetingMessage.Body = cancellationMessageText;
			return cancelMeetingMessage.SendAndSaveCopy();
		}

		/// <summary>
		/// Declines the meeting invitation. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="sendResponse">Indicates whether to send a response to the organizer.</param>
		/// <returns>
		/// A CalendarActionResults object containing the various items that were created or modified as a
		/// results of this operation.
		/// </returns>
		// Token: 0x06001275 RID: 4725 RVA: 0x000346D8 File Offset: 0x000336D8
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
		/// Gets the default setting for sending cancellations on Delete.
		/// </summary>
		/// <returns>If Delete() is called on Appointment, we want to send cancellations and save a copy.</returns>
		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06001276 RID: 4726 RVA: 0x000346FC File Offset: 0x000336FC
		internal override SendCancellationsMode? DefaultSendCancellationsMode
		{
			get
			{
				return new SendCancellationsMode?(SendCancellationsMode.SendToAllAndSaveCopy);
			}
		}

		/// <summary>
		/// Gets the default settings for sending invitations on Save.
		/// </summary>
		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06001277 RID: 4727 RVA: 0x00034704 File Offset: 0x00033704
		internal override SendInvitationsMode? DefaultSendInvitationsMode
		{
			get
			{
				return new SendInvitationsMode?(SendInvitationsMode.SendToAllAndSaveCopy);
			}
		}

		/// <summary>
		/// Gets the default settings for sending invitations or cancellations on Update.
		/// </summary>
		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06001278 RID: 4728 RVA: 0x0003470C File Offset: 0x0003370C
		internal override SendInvitationsOrCancellationsMode? DefaultSendInvitationsOrCancellationsMode
		{
			get
			{
				return new SendInvitationsOrCancellationsMode?(SendInvitationsOrCancellationsMode.SendToAllAndSaveCopy);
			}
		}

		/// <summary>
		/// Gets or sets the start time of the appointment.
		/// </summary>
		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06001279 RID: 4729 RVA: 0x00034714 File Offset: 0x00033714
		// (set) Token: 0x0600127A RID: 4730 RVA: 0x0003472B File Offset: 0x0003372B
		public DateTime Start
		{
			get
			{
				return (DateTime)base.PropertyBag[AppointmentSchema.Start];
			}
			set
			{
				base.PropertyBag[AppointmentSchema.Start] = value;
			}
		}

		/// <summary>
		/// Gets or sets the end time of the appointment.
		/// </summary>
		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x0600127B RID: 4731 RVA: 0x00034743 File Offset: 0x00033743
		// (set) Token: 0x0600127C RID: 4732 RVA: 0x0003475A File Offset: 0x0003375A
		public DateTime End
		{
			get
			{
				return (DateTime)base.PropertyBag[AppointmentSchema.End];
			}
			set
			{
				base.PropertyBag[AppointmentSchema.End] = value;
			}
		}

		/// <summary>
		/// Gets the original start time of this appointment.
		/// </summary>
		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x0600127D RID: 4733 RVA: 0x00034772 File Offset: 0x00033772
		public DateTime OriginalStart
		{
			get
			{
				return (DateTime)base.PropertyBag[AppointmentSchema.OriginalStart];
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this appointment is an all day event.
		/// </summary>
		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x0600127E RID: 4734 RVA: 0x00034789 File Offset: 0x00033789
		// (set) Token: 0x0600127F RID: 4735 RVA: 0x000347A0 File Offset: 0x000337A0
		public bool IsAllDayEvent
		{
			get
			{
				return (bool)base.PropertyBag[AppointmentSchema.IsAllDayEvent];
			}
			set
			{
				base.PropertyBag[AppointmentSchema.IsAllDayEvent] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating the free/busy status of the owner of this appointment. 
		/// </summary>
		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06001280 RID: 4736 RVA: 0x000347B8 File Offset: 0x000337B8
		// (set) Token: 0x06001281 RID: 4737 RVA: 0x000347CF File Offset: 0x000337CF
		public LegacyFreeBusyStatus LegacyFreeBusyStatus
		{
			get
			{
				return (LegacyFreeBusyStatus)base.PropertyBag[AppointmentSchema.LegacyFreeBusyStatus];
			}
			set
			{
				base.PropertyBag[AppointmentSchema.LegacyFreeBusyStatus] = value;
			}
		}

		/// <summary>
		/// Gets or sets the location of this appointment.
		/// </summary>
		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06001282 RID: 4738 RVA: 0x000347E7 File Offset: 0x000337E7
		// (set) Token: 0x06001283 RID: 4739 RVA: 0x000347FE File Offset: 0x000337FE
		public string Location
		{
			get
			{
				return (string)base.PropertyBag[AppointmentSchema.Location];
			}
			set
			{
				base.PropertyBag[AppointmentSchema.Location] = value;
			}
		}

		/// <summary>
		/// Gets a text indicating when this appointment occurs. The text returned by When is localized using the Exchange Server culture or using the culture specified in the PreferredCulture property of the ExchangeService object this appointment is bound to.
		/// </summary>
		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06001284 RID: 4740 RVA: 0x00034811 File Offset: 0x00033811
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
		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06001285 RID: 4741 RVA: 0x00034828 File Offset: 0x00033828
		public bool IsMeeting
		{
			get
			{
				return (bool)base.PropertyBag[AppointmentSchema.IsMeeting];
			}
		}

		/// <summary>
		/// Gets a value indicating whether the appointment has been cancelled.
		/// </summary>
		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06001286 RID: 4742 RVA: 0x0003483F File Offset: 0x0003383F
		public bool IsCancelled
		{
			get
			{
				return (bool)base.PropertyBag[AppointmentSchema.IsCancelled];
			}
		}

		/// <summary>
		/// Gets a value indicating whether the appointment is recurring.
		/// </summary>
		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06001287 RID: 4743 RVA: 0x00034856 File Offset: 0x00033856
		public bool IsRecurring
		{
			get
			{
				return (bool)base.PropertyBag[AppointmentSchema.IsRecurring];
			}
		}

		/// <summary>
		/// Gets a value indicating whether the meeting request has already been sent.
		/// </summary>
		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06001288 RID: 4744 RVA: 0x0003486D File Offset: 0x0003386D
		public bool MeetingRequestWasSent
		{
			get
			{
				return (bool)base.PropertyBag[AppointmentSchema.MeetingRequestWasSent];
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether responses are requested when invitations are sent for this meeting.
		/// </summary>
		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06001289 RID: 4745 RVA: 0x00034884 File Offset: 0x00033884
		// (set) Token: 0x0600128A RID: 4746 RVA: 0x0003489B File Offset: 0x0003389B
		public bool IsResponseRequested
		{
			get
			{
				return (bool)base.PropertyBag[AppointmentSchema.IsResponseRequested];
			}
			set
			{
				base.PropertyBag[AppointmentSchema.IsResponseRequested] = value;
			}
		}

		/// <summary>
		/// Gets a value indicating the type of this appointment.
		/// </summary>
		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x0600128B RID: 4747 RVA: 0x000348B3 File Offset: 0x000338B3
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
		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x0600128C RID: 4748 RVA: 0x000348CA File Offset: 0x000338CA
		public MeetingResponseType MyResponseType
		{
			get
			{
				return (MeetingResponseType)base.PropertyBag[AppointmentSchema.MyResponseType];
			}
		}

		/// <summary>
		/// Gets the organizer of this meeting. The Organizer property is read-only and is only relevant for attendees.
		/// The organizer of a meeting is automatically set to the user that created the meeting.
		/// </summary>
		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x0600128D RID: 4749 RVA: 0x000348E1 File Offset: 0x000338E1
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
		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x0600128E RID: 4750 RVA: 0x000348F8 File Offset: 0x000338F8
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
		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x0600128F RID: 4751 RVA: 0x0003490F File Offset: 0x0003390F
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
		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06001290 RID: 4752 RVA: 0x00034926 File Offset: 0x00033926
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
		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06001291 RID: 4753 RVA: 0x0003493D File Offset: 0x0003393D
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
		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06001292 RID: 4754 RVA: 0x00034954 File Offset: 0x00033954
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
		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06001293 RID: 4755 RVA: 0x0003496B File Offset: 0x0003396B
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
		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06001294 RID: 4756 RVA: 0x00034982 File Offset: 0x00033982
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
		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06001295 RID: 4757 RVA: 0x00034999 File Offset: 0x00033999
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
		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06001296 RID: 4758 RVA: 0x000349B0 File Offset: 0x000339B0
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
		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06001297 RID: 4759 RVA: 0x000349C7 File Offset: 0x000339C7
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
		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06001298 RID: 4760 RVA: 0x000349DE File Offset: 0x000339DE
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
		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06001299 RID: 4761 RVA: 0x000349F5 File Offset: 0x000339F5
		public int AppointmentState
		{
			get
			{
				return (int)base.PropertyBag[AppointmentSchema.AppointmentState];
			}
		}

		/// <summary>
		/// Gets or sets the recurrence pattern for this appointment. Available recurrence pattern classes include
		/// Recurrence.DailyPattern, Recurrence.MonthlyPattern and Recurrence.YearlyPattern.
		/// </summary>
		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x0600129A RID: 4762 RVA: 0x00034A0C File Offset: 0x00033A0C
		// (set) Token: 0x0600129B RID: 4763 RVA: 0x00034A23 File Offset: 0x00033A23
		public Recurrence Recurrence
		{
			get
			{
				return (Recurrence)base.PropertyBag[AppointmentSchema.Recurrence];
			}
			set
			{
				if (value != null && value.IsRegenerationPattern)
				{
					throw new ServiceLocalException(Strings.RegenerationPatternsOnlyValidForTasks);
				}
				base.PropertyBag[AppointmentSchema.Recurrence] = value;
			}
		}

		/// <summary>
		/// Gets an OccurrenceInfo identifying the first occurrence of this meeting.
		/// </summary>
		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x0600129C RID: 4764 RVA: 0x00034A51 File Offset: 0x00033A51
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
		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x0600129D RID: 4765 RVA: 0x00034A68 File Offset: 0x00033A68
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
		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x0600129E RID: 4766 RVA: 0x00034A7F File Offset: 0x00033A7F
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
		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x0600129F RID: 4767 RVA: 0x00034A96 File Offset: 0x00033A96
		public DeletedOccurrenceInfoCollection DeletedOccurrences
		{
			get
			{
				return (DeletedOccurrenceInfoCollection)base.PropertyBag[AppointmentSchema.DeletedOccurrences];
			}
		}

		/// <summary>
		/// Gets or sets time zone of the start property of this appointment.
		/// </summary>
		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x060012A0 RID: 4768 RVA: 0x00034AAD File Offset: 0x00033AAD
		// (set) Token: 0x060012A1 RID: 4769 RVA: 0x00034AC4 File Offset: 0x00033AC4
		public TimeZoneInfo StartTimeZone
		{
			get
			{
				return (TimeZoneInfo)base.PropertyBag[AppointmentSchema.StartTimeZone];
			}
			set
			{
				base.PropertyBag[AppointmentSchema.StartTimeZone] = value;
			}
		}

		/// <summary>
		/// Gets or sets time zone of the end property of this appointment.
		/// </summary>
		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x060012A2 RID: 4770 RVA: 0x00034AD7 File Offset: 0x00033AD7
		// (set) Token: 0x060012A3 RID: 4771 RVA: 0x00034AEE File Offset: 0x00033AEE
		public TimeZoneInfo EndTimeZone
		{
			get
			{
				return (TimeZoneInfo)base.PropertyBag[AppointmentSchema.EndTimeZone];
			}
			set
			{
				base.PropertyBag[AppointmentSchema.EndTimeZone] = value;
			}
		}

		/// <summary>
		/// Gets or sets the type of conferencing that will be used during the meeting.
		/// </summary>
		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x060012A4 RID: 4772 RVA: 0x00034B01 File Offset: 0x00033B01
		// (set) Token: 0x060012A5 RID: 4773 RVA: 0x00034B18 File Offset: 0x00033B18
		public int ConferenceType
		{
			get
			{
				return (int)base.PropertyBag[AppointmentSchema.ConferenceType];
			}
			set
			{
				base.PropertyBag[AppointmentSchema.ConferenceType] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether new time proposals are allowed for attendees of this meeting.
		/// </summary>
		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x060012A6 RID: 4774 RVA: 0x00034B30 File Offset: 0x00033B30
		// (set) Token: 0x060012A7 RID: 4775 RVA: 0x00034B47 File Offset: 0x00033B47
		public bool AllowNewTimeProposal
		{
			get
			{
				return (bool)base.PropertyBag[AppointmentSchema.AllowNewTimeProposal];
			}
			set
			{
				base.PropertyBag[AppointmentSchema.AllowNewTimeProposal] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this is an online meeting.
		/// </summary>
		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x060012A8 RID: 4776 RVA: 0x00034B5F File Offset: 0x00033B5F
		// (set) Token: 0x060012A9 RID: 4777 RVA: 0x00034B76 File Offset: 0x00033B76
		public bool IsOnlineMeeting
		{
			get
			{
				return (bool)base.PropertyBag[AppointmentSchema.IsOnlineMeeting];
			}
			set
			{
				base.PropertyBag[AppointmentSchema.IsOnlineMeeting] = value;
			}
		}

		/// <summary>
		/// Gets or sets the URL of the meeting workspace. A meeting workspace is a shared Web site for planning meetings and tracking results.
		/// </summary>
		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x060012AA RID: 4778 RVA: 0x00034B8E File Offset: 0x00033B8E
		// (set) Token: 0x060012AB RID: 4779 RVA: 0x00034BA5 File Offset: 0x00033BA5
		public string MeetingWorkspaceUrl
		{
			get
			{
				return (string)base.PropertyBag[AppointmentSchema.MeetingWorkspaceUrl];
			}
			set
			{
				base.PropertyBag[AppointmentSchema.MeetingWorkspaceUrl] = value;
			}
		}

		/// <summary>
		/// Gets or sets the URL of the Microsoft NetShow online meeting.
		/// </summary>
		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x060012AC RID: 4780 RVA: 0x00034BB8 File Offset: 0x00033BB8
		// (set) Token: 0x060012AD RID: 4781 RVA: 0x00034BCF File Offset: 0x00033BCF
		public string NetShowUrl
		{
			get
			{
				return (string)base.PropertyBag[AppointmentSchema.NetShowUrl];
			}
			set
			{
				base.PropertyBag[AppointmentSchema.NetShowUrl] = value;
			}
		}

		/// <summary>
		/// Gets or sets the ICalendar Uid.
		/// </summary>
		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x060012AE RID: 4782 RVA: 0x00034BE2 File Offset: 0x00033BE2
		// (set) Token: 0x060012AF RID: 4783 RVA: 0x00034BF9 File Offset: 0x00033BF9
		public string ICalUid
		{
			get
			{
				return (string)base.PropertyBag[AppointmentSchema.ICalUid];
			}
			set
			{
				base.PropertyBag[AppointmentSchema.ICalUid] = value;
			}
		}

		/// <summary>
		/// Gets the ICalendar RecurrenceId.
		/// </summary>
		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x060012B0 RID: 4784 RVA: 0x00034C0C File Offset: 0x00033C0C
		public DateTime? ICalRecurrenceId
		{
			get
			{
				return (DateTime?)base.PropertyBag[AppointmentSchema.ICalRecurrenceId];
			}
		}

		/// <summary>
		/// Gets the ICalendar DateTimeStamp.
		/// </summary>
		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x060012B1 RID: 4785 RVA: 0x00034C23 File Offset: 0x00033C23
		public DateTime? ICalDateTimeStamp
		{
			get
			{
				return (DateTime?)base.PropertyBag[AppointmentSchema.ICalDateTimeStamp];
			}
		}

		/// <summary>
		/// Gets or sets the Enhanced location object.
		/// </summary>
		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x060012B2 RID: 4786 RVA: 0x00034C3A File Offset: 0x00033C3A
		// (set) Token: 0x060012B3 RID: 4787 RVA: 0x00034C51 File Offset: 0x00033C51
		public EnhancedLocation EnhancedLocation
		{
			get
			{
				return (EnhancedLocation)base.PropertyBag[AppointmentSchema.EnhancedLocation];
			}
			set
			{
				base.PropertyBag[AppointmentSchema.EnhancedLocation] = value;
			}
		}

		/// <summary>
		/// Gets the Url for joining an online meeting
		/// </summary>
		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x060012B4 RID: 4788 RVA: 0x00034C64 File Offset: 0x00033C64
		public string JoinOnlineMeetingUrl
		{
			get
			{
				return (string)base.PropertyBag[AppointmentSchema.JoinOnlineMeetingUrl];
			}
		}

		/// <summary>
		/// Gets the Online Meeting Settings
		/// </summary>
		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x060012B5 RID: 4789 RVA: 0x00034C7B File Offset: 0x00033C7B
		public OnlineMeetingSettings OnlineMeetingSettings
		{
			get
			{
				return (OnlineMeetingSettings)base.PropertyBag[AppointmentSchema.OnlineMeetingSettings];
			}
		}
	}
}
