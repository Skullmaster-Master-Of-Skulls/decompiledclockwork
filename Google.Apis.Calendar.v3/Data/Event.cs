using System;
using System.Collections.Generic;
using Google.Apis.Requests;
using Google.Apis.Util;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x02000018 RID: 24
	public class Event : IDirectResponseSchema
	{
		/// <summary>Whether anyone can invite themselves to the event (currently works for Google+ events only).
		/// Optional. The default is False.</summary>
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00002B40 File Offset: 0x00000D40
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00002B48 File Offset: 0x00000D48
		[JsonProperty("anyoneCanAddSelf")]
		public virtual bool? AnyoneCanAddSelf { get; set; }

		/// <summary>File attachments for the event. Currently only Google Drive attachments are supported. In order to
		/// modify attachments the supportsAttachments request parameter should be set to true. There can be at most 25
		/// attachments per event,</summary>
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00002B51 File Offset: 0x00000D51
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00002B59 File Offset: 0x00000D59
		[JsonProperty("attachments")]
		public virtual IList<EventAttachment> Attachments { get; set; }

		/// <summary>The attendees of the event. See the Events with attendees guide for more information on scheduling
		/// events with other calendar users.</summary>
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00002B62 File Offset: 0x00000D62
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x00002B6A File Offset: 0x00000D6A
		[JsonProperty("attendees")]
		public virtual IList<EventAttendee> Attendees { get; set; }

		/// <summary>Whether attendees may have been omitted from the event's representation. When retrieving an event,
		/// this may be due to a restriction specified by the maxAttendee query parameter. When updating an event, this
		/// can be used to only update the participant's response. Optional. The default is False.</summary>
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00002B73 File Offset: 0x00000D73
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x00002B7B File Offset: 0x00000D7B
		[JsonProperty("attendeesOmitted")]
		public virtual bool? AttendeesOmitted { get; set; }

		/// <summary>The color of the event. This is an ID referring to an entry in the event section of the colors
		/// definition (see the  colors endpoint). Optional.</summary>
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00002B84 File Offset: 0x00000D84
		// (set) Token: 0x060000FA RID: 250 RVA: 0x00002B8C File Offset: 0x00000D8C
		[JsonProperty("colorId")]
		public virtual string ColorId { get; set; }

		/// <summary>Creation time of the event (as a RFC3339 timestamp). Read-only.</summary>
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00002B95 File Offset: 0x00000D95
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00002B9D File Offset: 0x00000D9D
		[JsonProperty("created")]
		public virtual string CreatedRaw { get; set; }

		/// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Calendar.v3.Data.Event.CreatedRaw" />.</summary>
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00002BA6 File Offset: 0x00000DA6
		// (set) Token: 0x060000FE RID: 254 RVA: 0x00002BB3 File Offset: 0x00000DB3
		[JsonIgnore]
		public virtual DateTime? Created
		{
			get
			{
				return Utilities.GetDateTimeFromString(this.CreatedRaw);
			}
			set
			{
				this.CreatedRaw = Utilities.GetStringFromDateTime(value);
			}
		}

		/// <summary>The creator of the event. Read-only.</summary>
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00002BC1 File Offset: 0x00000DC1
		// (set) Token: 0x06000100 RID: 256 RVA: 0x00002BC9 File Offset: 0x00000DC9
		[JsonProperty("creator")]
		public virtual Event.CreatorData Creator { get; set; }

		/// <summary>Description of the event. Optional.</summary>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00002BD2 File Offset: 0x00000DD2
		// (set) Token: 0x06000102 RID: 258 RVA: 0x00002BDA File Offset: 0x00000DDA
		[JsonProperty("description")]
		public virtual string Description { get; set; }

		/// <summary>The (exclusive) end time of the event. For a recurring event, this is the end time of the first
		/// instance.</summary>
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00002BE3 File Offset: 0x00000DE3
		// (set) Token: 0x06000104 RID: 260 RVA: 0x00002BEB File Offset: 0x00000DEB
		[JsonProperty("end")]
		public virtual EventDateTime End { get; set; }

		/// <summary>Whether the end time is actually unspecified. An end time is still provided for compatibility
		/// reasons, even if this attribute is set to True. The default is False.</summary>
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00002BF4 File Offset: 0x00000DF4
		// (set) Token: 0x06000106 RID: 262 RVA: 0x00002BFC File Offset: 0x00000DFC
		[JsonProperty("endTimeUnspecified")]
		public virtual bool? EndTimeUnspecified { get; set; }

		/// <summary>ETag of the resource.</summary>
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00002C05 File Offset: 0x00000E05
		// (set) Token: 0x06000108 RID: 264 RVA: 0x00002C0D File Offset: 0x00000E0D
		[JsonProperty("etag")]
		public virtual string ETag { get; set; }

		/// <summary>Extended properties of the event.</summary>
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00002C16 File Offset: 0x00000E16
		// (set) Token: 0x0600010A RID: 266 RVA: 0x00002C1E File Offset: 0x00000E1E
		[JsonProperty("extendedProperties")]
		public virtual Event.ExtendedPropertiesData ExtendedProperties { get; set; }

		/// <summary>A gadget that extends this event.</summary>
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00002C27 File Offset: 0x00000E27
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00002C2F File Offset: 0x00000E2F
		[JsonProperty("gadget")]
		public virtual Event.GadgetData Gadget { get; set; }

		/// <summary>Whether attendees other than the organizer can invite others to the event. Optional. The default is
		/// True.</summary>
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00002C38 File Offset: 0x00000E38
		// (set) Token: 0x0600010E RID: 270 RVA: 0x00002C40 File Offset: 0x00000E40
		[JsonProperty("guestsCanInviteOthers")]
		public virtual bool? GuestsCanInviteOthers { get; set; }

		/// <summary>Whether attendees other than the organizer can modify the event. Optional. The default is
		/// False.</summary>
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00002C49 File Offset: 0x00000E49
		// (set) Token: 0x06000110 RID: 272 RVA: 0x00002C51 File Offset: 0x00000E51
		[JsonProperty("guestsCanModify")]
		public virtual bool? GuestsCanModify { get; set; }

		/// <summary>Whether attendees other than the organizer can see who the event's attendees are. Optional. The
		/// default is True.</summary>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00002C5A File Offset: 0x00000E5A
		// (set) Token: 0x06000112 RID: 274 RVA: 0x00002C62 File Offset: 0x00000E62
		[JsonProperty("guestsCanSeeOtherGuests")]
		public virtual bool? GuestsCanSeeOtherGuests { get; set; }

		/// <summary>An absolute link to the Google+ hangout associated with this event. Read-only.</summary>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00002C6B File Offset: 0x00000E6B
		// (set) Token: 0x06000114 RID: 276 RVA: 0x00002C73 File Offset: 0x00000E73
		[JsonProperty("hangoutLink")]
		public virtual string HangoutLink { get; set; }

		/// <summary>An absolute link to this event in the Google Calendar Web UI. Read-only.</summary>
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00002C7C File Offset: 0x00000E7C
		// (set) Token: 0x06000116 RID: 278 RVA: 0x00002C84 File Offset: 0x00000E84
		[JsonProperty("htmlLink")]
		public virtual string HtmlLink { get; set; }

		/// <summary>Event unique identifier as defined in RFC5545. It is used to uniquely identify events accross
		/// calendaring systems and must be supplied when importing events via the import method. Note that the icalUID
		/// and the id are not identical and only one of them should be supplied at event creation time. One difference
		/// in their semantics is that in recurring events, all occurrences of one event have different ids while they
		/// all share the same icalUIDs.</summary>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00002C8D File Offset: 0x00000E8D
		// (set) Token: 0x06000118 RID: 280 RVA: 0x00002C95 File Offset: 0x00000E95
		[JsonProperty("iCalUID")]
		public virtual string ICalUID { get; set; }

		/// <summary>Opaque identifier of the event. When creating new single or recurring events, you can specify their
		/// IDs. Provided IDs must follow these rules: - characters allowed in the ID are those used in base32hex
		/// encoding, i.e. lowercase letters a-v and digits 0-9, see section 3.1.2 in RFC2938 - the length of the ID
		/// must be between 5 and 1024 characters - the ID must be unique per calendar  Due to the globally distributed
		/// nature of the system, we cannot guarantee that ID collisions will be detected at event creation time. To
		/// minimize the risk of collisions we recommend using an established UUID algorithm such as one described in
		/// RFC4122. If you do not specify an ID, it will be automatically generated by the server. Note that the
		/// icalUID and the id are not identical and only one of them should be supplied at event creation time. One
		/// difference in their semantics is that in recurring events, all occurrences of one event have different ids
		/// while they all share the same icalUIDs.</summary>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00002C9E File Offset: 0x00000E9E
		// (set) Token: 0x0600011A RID: 282 RVA: 0x00002CA6 File Offset: 0x00000EA6
		[JsonProperty("id")]
		public virtual string Id { get; set; }

		/// <summary>Type of the resource ("calendar#event").</summary>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600011B RID: 283 RVA: 0x00002CAF File Offset: 0x00000EAF
		// (set) Token: 0x0600011C RID: 284 RVA: 0x00002CB7 File Offset: 0x00000EB7
		[JsonProperty("kind")]
		public virtual string Kind { get; set; }

		/// <summary>Geographic location of the event as free-form text. Optional.</summary>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00002CC0 File Offset: 0x00000EC0
		// (set) Token: 0x0600011E RID: 286 RVA: 0x00002CC8 File Offset: 0x00000EC8
		[JsonProperty("location")]
		public virtual string Location { get; set; }

		/// <summary>Whether this is a locked event copy where no changes can be made to the main event fields
		/// "summary", "description", "location", "start", "end" or "recurrence". The default is False. Read-
		/// Only.</summary>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00002CD1 File Offset: 0x00000ED1
		// (set) Token: 0x06000120 RID: 288 RVA: 0x00002CD9 File Offset: 0x00000ED9
		[JsonProperty("locked")]
		public virtual bool? Locked { get; set; }

		/// <summary>The organizer of the event. If the organizer is also an attendee, this is indicated with a separate
		/// entry in attendees with the organizer field set to True. To change the organizer, use the move operation.
		/// Read-only, except when importing an event.</summary>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00002CE2 File Offset: 0x00000EE2
		// (set) Token: 0x06000122 RID: 290 RVA: 0x00002CEA File Offset: 0x00000EEA
		[JsonProperty("organizer")]
		public virtual Event.OrganizerData Organizer { get; set; }

		/// <summary>For an instance of a recurring event, this is the time at which this event would start according to
		/// the recurrence data in the recurring event identified by recurringEventId. Immutable.</summary>
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00002CF3 File Offset: 0x00000EF3
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00002CFB File Offset: 0x00000EFB
		[JsonProperty("originalStartTime")]
		public virtual EventDateTime OriginalStartTime { get; set; }

		/// <summary>Whether this is a private event copy where changes are not shared with other copies on other
		/// calendars. Optional. Immutable. The default is False.</summary>
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00002D04 File Offset: 0x00000F04
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00002D0C File Offset: 0x00000F0C
		[JsonProperty("privateCopy")]
		public virtual bool? PrivateCopy { get; set; }

		/// <summary>List of RRULE, EXRULE, RDATE and EXDATE lines for a recurring event, as specified in RFC5545. Note
		/// that DTSTART and DTEND lines are not allowed in this field; event start and end times are specified in the
		/// start and end fields. This field is omitted for single events or instances of recurring events.</summary>
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00002D15 File Offset: 0x00000F15
		// (set) Token: 0x06000128 RID: 296 RVA: 0x00002D1D File Offset: 0x00000F1D
		[JsonProperty("recurrence")]
		public virtual IList<string> Recurrence { get; set; }

		/// <summary>For an instance of a recurring event, this is the id of the recurring event to which this instance
		/// belongs. Immutable.</summary>
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00002D26 File Offset: 0x00000F26
		// (set) Token: 0x0600012A RID: 298 RVA: 0x00002D2E File Offset: 0x00000F2E
		[JsonProperty("recurringEventId")]
		public virtual string RecurringEventId { get; set; }

		/// <summary>Information about the event's reminders for the authenticated user.</summary>
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00002D37 File Offset: 0x00000F37
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00002D3F File Offset: 0x00000F3F
		[JsonProperty("reminders")]
		public virtual Event.RemindersData Reminders { get; set; }

		/// <summary>Sequence number as per iCalendar.</summary>
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00002D48 File Offset: 0x00000F48
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00002D50 File Offset: 0x00000F50
		[JsonProperty("sequence")]
		public virtual int? Sequence { get; set; }

		/// <summary>Source from which the event was created. For example, a web page, an email message or any document
		/// identifiable by an URL with HTTP or HTTPS scheme. Can only be seen or modified by the creator of the
		/// event.</summary>
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00002D59 File Offset: 0x00000F59
		// (set) Token: 0x06000130 RID: 304 RVA: 0x00002D61 File Offset: 0x00000F61
		[JsonProperty("source")]
		public virtual Event.SourceData Source { get; set; }

		/// <summary>The (inclusive) start time of the event. For a recurring event, this is the start time of the first
		/// instance.</summary>
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00002D6A File Offset: 0x00000F6A
		// (set) Token: 0x06000132 RID: 306 RVA: 0x00002D72 File Offset: 0x00000F72
		[JsonProperty("start")]
		public virtual EventDateTime Start { get; set; }

		/// <summary>Status of the event. Optional. Possible values are: - "confirmed" - The event is confirmed. This is
		/// the default status. - "tentative" - The event is tentatively confirmed. - "cancelled" - The event is
		/// cancelled.</summary>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00002D7B File Offset: 0x00000F7B
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00002D83 File Offset: 0x00000F83
		[JsonProperty("status")]
		public virtual string Status { get; set; }

		/// <summary>Title of the event.</summary>
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00002D8C File Offset: 0x00000F8C
		// (set) Token: 0x06000136 RID: 310 RVA: 0x00002D94 File Offset: 0x00000F94
		[JsonProperty("summary")]
		public virtual string Summary { get; set; }

		/// <summary>Whether the event blocks time on the calendar. Optional. Possible values are: - "opaque" - The
		/// event blocks time on the calendar. This is the default value. - "transparent" - The event does not block
		/// time on the calendar.</summary>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000137 RID: 311 RVA: 0x00002D9D File Offset: 0x00000F9D
		// (set) Token: 0x06000138 RID: 312 RVA: 0x00002DA5 File Offset: 0x00000FA5
		[JsonProperty("transparency")]
		public virtual string Transparency { get; set; }

		/// <summary>Last modification time of the event (as a RFC3339 timestamp). Read-only.</summary>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00002DAE File Offset: 0x00000FAE
		// (set) Token: 0x0600013A RID: 314 RVA: 0x00002DB6 File Offset: 0x00000FB6
		[JsonProperty("updated")]
		public virtual string UpdatedRaw { get; set; }

		/// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Calendar.v3.Data.Event.UpdatedRaw" />.</summary>
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00002DBF File Offset: 0x00000FBF
		// (set) Token: 0x0600013C RID: 316 RVA: 0x00002DCC File Offset: 0x00000FCC
		[JsonIgnore]
		public virtual DateTime? Updated
		{
			get
			{
				return Utilities.GetDateTimeFromString(this.UpdatedRaw);
			}
			set
			{
				this.UpdatedRaw = Utilities.GetStringFromDateTime(value);
			}
		}

		/// <summary>Visibility of the event. Optional. Possible values are: - "default" - Uses the default visibility
		/// for events on the calendar. This is the default value. - "public" - The event is public and event details
		/// are visible to all readers of the calendar. - "private" - The event is private and only event attendees may
		/// view event details. - "confidential" - The event is private. This value is provided for compatibility
		/// reasons.</summary>
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00002DDA File Offset: 0x00000FDA
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00002DE2 File Offset: 0x00000FE2
		[JsonProperty("visibility")]
		public virtual string Visibility { get; set; }

		/// <summary>The creator of the event. Read-only.</summary>
		// Token: 0x02000053 RID: 83
		public class CreatorData
		{
			/// <summary>The creator's name, if available.</summary>
			// Token: 0x170001ED RID: 493
			// (get) Token: 0x0600040D RID: 1037 RVA: 0x0000677A File Offset: 0x0000497A
			// (set) Token: 0x0600040E RID: 1038 RVA: 0x00006782 File Offset: 0x00004982
			[JsonProperty("displayName")]
			public virtual string DisplayName { get; set; }

			/// <summary>The creator's email address, if available.</summary>
			// Token: 0x170001EE RID: 494
			// (get) Token: 0x0600040F RID: 1039 RVA: 0x0000678B File Offset: 0x0000498B
			// (set) Token: 0x06000410 RID: 1040 RVA: 0x00006793 File Offset: 0x00004993
			[JsonProperty("email")]
			public virtual string Email { get; set; }

			/// <summary>The creator's Profile ID, if available. It corresponds to theid field in the People collection
			/// of the Google+ API</summary>
			// Token: 0x170001EF RID: 495
			// (get) Token: 0x06000411 RID: 1041 RVA: 0x0000679C File Offset: 0x0000499C
			// (set) Token: 0x06000412 RID: 1042 RVA: 0x000067A4 File Offset: 0x000049A4
			[JsonProperty("id")]
			public virtual string Id { get; set; }

			/// <summary>Whether the creator corresponds to the calendar on which this copy of the event appears. Read-
			/// only. The default is False.</summary>
			// Token: 0x170001F0 RID: 496
			// (get) Token: 0x06000413 RID: 1043 RVA: 0x000067AD File Offset: 0x000049AD
			// (set) Token: 0x06000414 RID: 1044 RVA: 0x000067B5 File Offset: 0x000049B5
			[JsonProperty("self")]
			public virtual bool? Self { get; set; }
		}

		/// <summary>Extended properties of the event.</summary>
		// Token: 0x02000054 RID: 84
		public class ExtendedPropertiesData
		{
			/// <summary>Properties that are private to the copy of the event that appears on this calendar.</summary>
			// Token: 0x170001F1 RID: 497
			// (get) Token: 0x06000416 RID: 1046 RVA: 0x000067BE File Offset: 0x000049BE
			// (set) Token: 0x06000417 RID: 1047 RVA: 0x000067C6 File Offset: 0x000049C6
			[JsonProperty("private")]
			public virtual IDictionary<string, string> Private__ { get; set; }

			/// <summary>Properties that are shared between copies of the event on other attendees' calendars.</summary>
			// Token: 0x170001F2 RID: 498
			// (get) Token: 0x06000418 RID: 1048 RVA: 0x000067CF File Offset: 0x000049CF
			// (set) Token: 0x06000419 RID: 1049 RVA: 0x000067D7 File Offset: 0x000049D7
			[JsonProperty("shared")]
			public virtual IDictionary<string, string> Shared { get; set; }
		}

		/// <summary>A gadget that extends this event.</summary>
		// Token: 0x02000055 RID: 85
		public class GadgetData
		{
			/// <summary>The gadget's display mode. Optional. Possible values are: - "icon" - The gadget displays next
			/// to the event's title in the calendar view. - "chip" - The gadget displays when the event is
			/// clicked.</summary>
			// Token: 0x170001F3 RID: 499
			// (get) Token: 0x0600041B RID: 1051 RVA: 0x000067E0 File Offset: 0x000049E0
			// (set) Token: 0x0600041C RID: 1052 RVA: 0x000067E8 File Offset: 0x000049E8
			[JsonProperty("display")]
			public virtual string Display { get; set; }

			/// <summary>The gadget's height in pixels. The height must be an integer greater than 0.
			/// Optional.</summary>
			// Token: 0x170001F4 RID: 500
			// (get) Token: 0x0600041D RID: 1053 RVA: 0x000067F1 File Offset: 0x000049F1
			// (set) Token: 0x0600041E RID: 1054 RVA: 0x000067F9 File Offset: 0x000049F9
			[JsonProperty("height")]
			public virtual int? Height { get; set; }

			/// <summary>The gadget's icon URL. The URL scheme must be HTTPS.</summary>
			// Token: 0x170001F5 RID: 501
			// (get) Token: 0x0600041F RID: 1055 RVA: 0x00006802 File Offset: 0x00004A02
			// (set) Token: 0x06000420 RID: 1056 RVA: 0x0000680A File Offset: 0x00004A0A
			[JsonProperty("iconLink")]
			public virtual string IconLink { get; set; }

			/// <summary>The gadget's URL. The URL scheme must be HTTPS.</summary>
			// Token: 0x170001F6 RID: 502
			// (get) Token: 0x06000421 RID: 1057 RVA: 0x00006813 File Offset: 0x00004A13
			// (set) Token: 0x06000422 RID: 1058 RVA: 0x0000681B File Offset: 0x00004A1B
			[JsonProperty("link")]
			public virtual string Link { get; set; }

			/// <summary>Preferences.</summary>
			// Token: 0x170001F7 RID: 503
			// (get) Token: 0x06000423 RID: 1059 RVA: 0x00006824 File Offset: 0x00004A24
			// (set) Token: 0x06000424 RID: 1060 RVA: 0x0000682C File Offset: 0x00004A2C
			[JsonProperty("preferences")]
			public virtual IDictionary<string, string> Preferences { get; set; }

			/// <summary>The gadget's title.</summary>
			// Token: 0x170001F8 RID: 504
			// (get) Token: 0x06000425 RID: 1061 RVA: 0x00006835 File Offset: 0x00004A35
			// (set) Token: 0x06000426 RID: 1062 RVA: 0x0000683D File Offset: 0x00004A3D
			[JsonProperty("title")]
			public virtual string Title { get; set; }

			/// <summary>The gadget's type.</summary>
			// Token: 0x170001F9 RID: 505
			// (get) Token: 0x06000427 RID: 1063 RVA: 0x00006846 File Offset: 0x00004A46
			// (set) Token: 0x06000428 RID: 1064 RVA: 0x0000684E File Offset: 0x00004A4E
			[JsonProperty("type")]
			public virtual string Type { get; set; }

			/// <summary>The gadget's width in pixels. The width must be an integer greater than 0. Optional.</summary>
			// Token: 0x170001FA RID: 506
			// (get) Token: 0x06000429 RID: 1065 RVA: 0x00006857 File Offset: 0x00004A57
			// (set) Token: 0x0600042A RID: 1066 RVA: 0x0000685F File Offset: 0x00004A5F
			[JsonProperty("width")]
			public virtual int? Width { get; set; }
		}

		/// <summary>The organizer of the event. If the organizer is also an attendee, this is indicated with a separate
		/// entry in attendees with the organizer field set to True. To change the organizer, use the move operation.
		/// Read-only, except when importing an event.</summary>
		// Token: 0x02000056 RID: 86
		public class OrganizerData
		{
			/// <summary>The organizer's name, if available.</summary>
			// Token: 0x170001FB RID: 507
			// (get) Token: 0x0600042C RID: 1068 RVA: 0x00006868 File Offset: 0x00004A68
			// (set) Token: 0x0600042D RID: 1069 RVA: 0x00006870 File Offset: 0x00004A70
			[JsonProperty("displayName")]
			public virtual string DisplayName { get; set; }

			/// <summary>The organizer's email address, if available. It must be a valid email address as per
			/// RFC5322.</summary>
			// Token: 0x170001FC RID: 508
			// (get) Token: 0x0600042E RID: 1070 RVA: 0x00006879 File Offset: 0x00004A79
			// (set) Token: 0x0600042F RID: 1071 RVA: 0x00006881 File Offset: 0x00004A81
			[JsonProperty("email")]
			public virtual string Email { get; set; }

			/// <summary>The organizer's Profile ID, if available. It corresponds to theid field in the People
			/// collection of the Google+ API</summary>
			// Token: 0x170001FD RID: 509
			// (get) Token: 0x06000430 RID: 1072 RVA: 0x0000688A File Offset: 0x00004A8A
			// (set) Token: 0x06000431 RID: 1073 RVA: 0x00006892 File Offset: 0x00004A92
			[JsonProperty("id")]
			public virtual string Id { get; set; }

			/// <summary>Whether the organizer corresponds to the calendar on which this copy of the event appears.
			/// Read-only. The default is False.</summary>
			// Token: 0x170001FE RID: 510
			// (get) Token: 0x06000432 RID: 1074 RVA: 0x0000689B File Offset: 0x00004A9B
			// (set) Token: 0x06000433 RID: 1075 RVA: 0x000068A3 File Offset: 0x00004AA3
			[JsonProperty("self")]
			public virtual bool? Self { get; set; }
		}

		/// <summary>Information about the event's reminders for the authenticated user.</summary>
		// Token: 0x02000057 RID: 87
		public class RemindersData
		{
			/// <summary>If the event doesn't use the default reminders, this lists the reminders specific to the event,
			/// or, if not set, indicates that no reminders are set for this event. The maximum number of override
			/// reminders is 5.</summary>
			// Token: 0x170001FF RID: 511
			// (get) Token: 0x06000435 RID: 1077 RVA: 0x000068AC File Offset: 0x00004AAC
			// (set) Token: 0x06000436 RID: 1078 RVA: 0x000068B4 File Offset: 0x00004AB4
			[JsonProperty("overrides")]
			public virtual IList<EventReminder> Overrides { get; set; }

			/// <summary>Whether the default reminders of the calendar apply to the event.</summary>
			// Token: 0x17000200 RID: 512
			// (get) Token: 0x06000437 RID: 1079 RVA: 0x000068BD File Offset: 0x00004ABD
			// (set) Token: 0x06000438 RID: 1080 RVA: 0x000068C5 File Offset: 0x00004AC5
			[JsonProperty("useDefault")]
			public virtual bool? UseDefault { get; set; }
		}

		/// <summary>Source from which the event was created. For example, a web page, an email message or any document
		/// identifiable by an URL with HTTP or HTTPS scheme. Can only be seen or modified by the creator of the
		/// event.</summary>
		// Token: 0x02000058 RID: 88
		public class SourceData
		{
			/// <summary>Title of the source; for example a title of a web page or an email subject.</summary>
			// Token: 0x17000201 RID: 513
			// (get) Token: 0x0600043A RID: 1082 RVA: 0x000068CE File Offset: 0x00004ACE
			// (set) Token: 0x0600043B RID: 1083 RVA: 0x000068D6 File Offset: 0x00004AD6
			[JsonProperty("title")]
			public virtual string Title { get; set; }

			/// <summary>URL of the source pointing to a resource. The URL scheme must be HTTP or HTTPS.</summary>
			// Token: 0x17000202 RID: 514
			// (get) Token: 0x0600043C RID: 1084 RVA: 0x000068DF File Offset: 0x00004ADF
			// (set) Token: 0x0600043D RID: 1085 RVA: 0x000068E7 File Offset: 0x00004AE7
			[JsonProperty("url")]
			public virtual string Url { get; set; }
		}
	}
}
