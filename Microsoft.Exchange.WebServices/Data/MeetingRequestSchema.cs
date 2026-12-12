using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the schema for meeting requests.
	/// </summary>
	// Token: 0x020001C0 RID: 448
	[Schema]
	public class MeetingRequestSchema : MeetingMessageSchema
	{
		/// <summary>
		/// Registers properties.
		/// </summary>
		/// <remarks>
		/// IMPORTANT NOTE: PROPERTIES MUST BE REGISTERED IN SCHEMA ORDER (i.e. the same order as they are defined in types.xsd)
		/// </remarks>
		// Token: 0x060014FB RID: 5371 RVA: 0x0003AB58 File Offset: 0x00039B58
		internal override void RegisterProperties()
		{
			base.RegisterProperties();
			base.RegisterProperty(MeetingRequestSchema.MeetingRequestType);
			base.RegisterProperty(MeetingRequestSchema.IntendedFreeBusyStatus);
			base.RegisterProperty(MeetingRequestSchema.ChangeHighlights);
			base.RegisterProperty(MeetingRequestSchema.Start);
			base.RegisterProperty(MeetingRequestSchema.End);
			base.RegisterProperty(MeetingRequestSchema.OriginalStart);
			base.RegisterProperty(MeetingRequestSchema.IsAllDayEvent);
			base.RegisterProperty(MeetingRequestSchema.LegacyFreeBusyStatus);
			base.RegisterProperty(MeetingRequestSchema.Location);
			base.RegisterProperty(MeetingRequestSchema.When);
			base.RegisterProperty(MeetingRequestSchema.IsMeeting);
			base.RegisterProperty(MeetingRequestSchema.IsCancelled);
			base.RegisterProperty(MeetingRequestSchema.IsRecurring);
			base.RegisterProperty(MeetingRequestSchema.MeetingRequestWasSent);
			base.RegisterProperty(MeetingRequestSchema.AppointmentType);
			base.RegisterProperty(MeetingRequestSchema.MyResponseType);
			base.RegisterProperty(MeetingRequestSchema.Organizer);
			base.RegisterProperty(MeetingRequestSchema.RequiredAttendees);
			base.RegisterProperty(MeetingRequestSchema.OptionalAttendees);
			base.RegisterProperty(MeetingRequestSchema.Resources);
			base.RegisterProperty(MeetingRequestSchema.ConflictingMeetingCount);
			base.RegisterProperty(MeetingRequestSchema.AdjacentMeetingCount);
			base.RegisterProperty(MeetingRequestSchema.ConflictingMeetings);
			base.RegisterProperty(MeetingRequestSchema.AdjacentMeetings);
			base.RegisterProperty(MeetingRequestSchema.Duration);
			base.RegisterProperty(MeetingRequestSchema.TimeZone);
			base.RegisterProperty(MeetingRequestSchema.AppointmentReplyTime);
			base.RegisterProperty(MeetingRequestSchema.AppointmentSequenceNumber);
			base.RegisterProperty(MeetingRequestSchema.AppointmentState);
			base.RegisterProperty(MeetingRequestSchema.Recurrence);
			base.RegisterProperty(MeetingRequestSchema.FirstOccurrence);
			base.RegisterProperty(MeetingRequestSchema.LastOccurrence);
			base.RegisterProperty(MeetingRequestSchema.ModifiedOccurrences);
			base.RegisterProperty(MeetingRequestSchema.DeletedOccurrences);
			base.RegisterInternalProperty(MeetingRequestSchema.MeetingTimeZone);
			base.RegisterProperty(MeetingRequestSchema.StartTimeZone);
			base.RegisterProperty(MeetingRequestSchema.EndTimeZone);
			base.RegisterProperty(MeetingRequestSchema.ConferenceType);
			base.RegisterProperty(MeetingRequestSchema.AllowNewTimeProposal);
			base.RegisterProperty(MeetingRequestSchema.IsOnlineMeeting);
			base.RegisterProperty(MeetingRequestSchema.MeetingWorkspaceUrl);
			base.RegisterProperty(MeetingRequestSchema.NetShowUrl);
			base.RegisterProperty(MeetingRequestSchema.EnhancedLocation);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.MeetingRequestSchema" /> class.
		/// </summary>
		// Token: 0x060014FC RID: 5372 RVA: 0x0003AD44 File Offset: 0x00039D44
		internal MeetingRequestSchema()
		{
		}

		/// <summary>
		/// Defines the MeetingRequestType property.
		/// </summary>
		// Token: 0x04000C50 RID: 3152
		public static readonly PropertyDefinition MeetingRequestType = new GenericPropertyDefinition<MeetingRequestType>("MeetingRequestType", "meetingRequest:MeetingRequestType", ExchangeVersion.Exchange2007_SP1);

		/// <summary>
		/// Defines the IntendedFreeBusyStatus property.
		/// </summary>
		// Token: 0x04000C51 RID: 3153
		public static readonly PropertyDefinition IntendedFreeBusyStatus = new GenericPropertyDefinition<LegacyFreeBusyStatus>("IntendedFreeBusyStatus", "meetingRequest:IntendedFreeBusyStatus", PropertyDefinitionFlags.CanFind, ExchangeVersion.Exchange2007_SP1);

		/// <summary>
		/// Defines the ChangeHighlights property.
		/// </summary>
		// Token: 0x04000C52 RID: 3154
		public static readonly PropertyDefinition ChangeHighlights = new ComplexPropertyDefinition<ChangeHighlights>("ChangeHighlights", "meetingRequest:ChangeHighlights", ExchangeVersion.Exchange2013, () => new ChangeHighlights());

		/// <summary>
		/// Enhanced Location property.
		/// </summary>
		// Token: 0x04000C53 RID: 3155
		public static readonly PropertyDefinition EnhancedLocation = AppointmentSchema.EnhancedLocation;

		/// <summary>
		/// Defines the Start property.
		/// </summary>
		// Token: 0x04000C54 RID: 3156
		public static readonly PropertyDefinition Start = AppointmentSchema.Start;

		/// <summary>
		/// Defines the End property.
		/// </summary>
		// Token: 0x04000C55 RID: 3157
		public static readonly PropertyDefinition End = AppointmentSchema.End;

		/// <summary>
		/// Defines the OriginalStart property.
		/// </summary>
		// Token: 0x04000C56 RID: 3158
		public static readonly PropertyDefinition OriginalStart = AppointmentSchema.OriginalStart;

		/// <summary>
		/// Defines the IsAllDayEvent property.
		/// </summary>
		// Token: 0x04000C57 RID: 3159
		public static readonly PropertyDefinition IsAllDayEvent = AppointmentSchema.IsAllDayEvent;

		/// <summary>
		/// Defines the LegacyFreeBusyStatus property.
		/// </summary>
		// Token: 0x04000C58 RID: 3160
		public static readonly PropertyDefinition LegacyFreeBusyStatus = AppointmentSchema.LegacyFreeBusyStatus;

		/// <summary>
		/// Defines the Location property.
		/// </summary>
		// Token: 0x04000C59 RID: 3161
		public static readonly PropertyDefinition Location = AppointmentSchema.Location;

		/// <summary>
		/// Defines the When property.
		/// </summary>
		// Token: 0x04000C5A RID: 3162
		public static readonly PropertyDefinition When = AppointmentSchema.When;

		/// <summary>
		/// Defines the IsMeeting property.
		/// </summary>
		// Token: 0x04000C5B RID: 3163
		public static readonly PropertyDefinition IsMeeting = AppointmentSchema.IsMeeting;

		/// <summary>
		/// Defines the IsCancelled property.
		/// </summary>
		// Token: 0x04000C5C RID: 3164
		public static readonly PropertyDefinition IsCancelled = AppointmentSchema.IsCancelled;

		/// <summary>
		/// Defines the IsRecurring property.
		/// </summary>
		// Token: 0x04000C5D RID: 3165
		public static readonly PropertyDefinition IsRecurring = AppointmentSchema.IsRecurring;

		/// <summary>
		/// Defines the MeetingRequestWasSent property.
		/// </summary>
		// Token: 0x04000C5E RID: 3166
		public static readonly PropertyDefinition MeetingRequestWasSent = AppointmentSchema.MeetingRequestWasSent;

		/// <summary>
		/// Defines the AppointmentType property.
		/// </summary>
		// Token: 0x04000C5F RID: 3167
		public static readonly PropertyDefinition AppointmentType = AppointmentSchema.AppointmentType;

		/// <summary>
		/// Defines the MyResponseType property.
		/// </summary>
		// Token: 0x04000C60 RID: 3168
		public static readonly PropertyDefinition MyResponseType = AppointmentSchema.MyResponseType;

		/// <summary>
		/// Defines the Organizer property.
		/// </summary>
		// Token: 0x04000C61 RID: 3169
		public static readonly PropertyDefinition Organizer = AppointmentSchema.Organizer;

		/// <summary>
		/// Defines the RequiredAttendees property.
		/// </summary>
		// Token: 0x04000C62 RID: 3170
		public static readonly PropertyDefinition RequiredAttendees = AppointmentSchema.RequiredAttendees;

		/// <summary>
		/// Defines the OptionalAttendees property.
		/// </summary>
		// Token: 0x04000C63 RID: 3171
		public static readonly PropertyDefinition OptionalAttendees = AppointmentSchema.OptionalAttendees;

		/// <summary>
		/// Defines the Resources property.
		/// </summary>
		// Token: 0x04000C64 RID: 3172
		public static readonly PropertyDefinition Resources = AppointmentSchema.Resources;

		/// <summary>
		/// Defines the ConflictingMeetingCount property.
		/// </summary>
		// Token: 0x04000C65 RID: 3173
		public static readonly PropertyDefinition ConflictingMeetingCount = AppointmentSchema.ConflictingMeetingCount;

		/// <summary>
		/// Defines the AdjacentMeetingCount property.
		/// </summary>
		// Token: 0x04000C66 RID: 3174
		public static readonly PropertyDefinition AdjacentMeetingCount = AppointmentSchema.AdjacentMeetingCount;

		/// <summary>
		/// Defines the ConflictingMeetings property.
		/// </summary>
		// Token: 0x04000C67 RID: 3175
		public static readonly PropertyDefinition ConflictingMeetings = AppointmentSchema.ConflictingMeetings;

		/// <summary>
		/// Defines the AdjacentMeetings property.
		/// </summary>
		// Token: 0x04000C68 RID: 3176
		public static readonly PropertyDefinition AdjacentMeetings = AppointmentSchema.AdjacentMeetings;

		/// <summary>
		/// Defines the Duration property.
		/// </summary>
		// Token: 0x04000C69 RID: 3177
		public static readonly PropertyDefinition Duration = AppointmentSchema.Duration;

		/// <summary>
		/// Defines the TimeZone property.
		/// </summary>
		// Token: 0x04000C6A RID: 3178
		public static readonly PropertyDefinition TimeZone = AppointmentSchema.TimeZone;

		/// <summary>
		/// Defines the AppointmentReplyTime property.
		/// </summary>
		// Token: 0x04000C6B RID: 3179
		public static readonly PropertyDefinition AppointmentReplyTime = AppointmentSchema.AppointmentReplyTime;

		/// <summary>
		/// Defines the AppointmentSequenceNumber property.
		/// </summary>
		// Token: 0x04000C6C RID: 3180
		public static readonly PropertyDefinition AppointmentSequenceNumber = AppointmentSchema.AppointmentSequenceNumber;

		/// <summary>
		/// Defines the AppointmentState property.
		/// </summary>
		// Token: 0x04000C6D RID: 3181
		public static readonly PropertyDefinition AppointmentState = AppointmentSchema.AppointmentState;

		/// <summary>
		/// Defines the Recurrence property.
		/// </summary>
		// Token: 0x04000C6E RID: 3182
		public static readonly PropertyDefinition Recurrence = AppointmentSchema.Recurrence;

		/// <summary>
		/// Defines the FirstOccurrence property.
		/// </summary>
		// Token: 0x04000C6F RID: 3183
		public static readonly PropertyDefinition FirstOccurrence = AppointmentSchema.FirstOccurrence;

		/// <summary>
		/// Defines the LastOccurrence property.
		/// </summary>
		// Token: 0x04000C70 RID: 3184
		public static readonly PropertyDefinition LastOccurrence = AppointmentSchema.LastOccurrence;

		/// <summary>
		/// Defines the ModifiedOccurrences property.
		/// </summary>
		// Token: 0x04000C71 RID: 3185
		public static readonly PropertyDefinition ModifiedOccurrences = AppointmentSchema.ModifiedOccurrences;

		/// <summary>
		/// Defines the DeletedOccurrences property.
		/// </summary>
		// Token: 0x04000C72 RID: 3186
		public static readonly PropertyDefinition DeletedOccurrences = AppointmentSchema.DeletedOccurrences;

		/// <summary>
		/// Defines the MeetingTimeZone property.
		/// </summary>
		// Token: 0x04000C73 RID: 3187
		internal static readonly PropertyDefinition MeetingTimeZone = AppointmentSchema.MeetingTimeZone;

		/// <summary>
		/// Defines the StartTimeZone property.
		/// </summary>
		// Token: 0x04000C74 RID: 3188
		public static readonly PropertyDefinition StartTimeZone = AppointmentSchema.StartTimeZone;

		/// <summary>
		/// Defines the EndTimeZone property.
		/// </summary>
		// Token: 0x04000C75 RID: 3189
		public static readonly PropertyDefinition EndTimeZone = AppointmentSchema.EndTimeZone;

		/// <summary>
		/// Defines the ConferenceType property.
		/// </summary>
		// Token: 0x04000C76 RID: 3190
		public static readonly PropertyDefinition ConferenceType = AppointmentSchema.ConferenceType;

		/// <summary>
		/// Defines the AllowNewTimeProposal property.
		/// </summary>
		// Token: 0x04000C77 RID: 3191
		public static readonly PropertyDefinition AllowNewTimeProposal = AppointmentSchema.AllowNewTimeProposal;

		/// <summary>
		/// Defines the IsOnlineMeeting property.
		/// </summary>
		// Token: 0x04000C78 RID: 3192
		public static readonly PropertyDefinition IsOnlineMeeting = AppointmentSchema.IsOnlineMeeting;

		/// <summary>
		/// Defines the MeetingWorkspaceUrl property.
		/// </summary>
		// Token: 0x04000C79 RID: 3193
		public static readonly PropertyDefinition MeetingWorkspaceUrl = AppointmentSchema.MeetingWorkspaceUrl;

		/// <summary>
		/// Defines the NetShowUrl property.
		/// </summary>
		// Token: 0x04000C7A RID: 3194
		public static readonly PropertyDefinition NetShowUrl = AppointmentSchema.NetShowUrl;

		// Token: 0x04000C7B RID: 3195
		internal new static readonly MeetingRequestSchema Instance = new MeetingRequestSchema();

		/// <summary>
		/// Field URIs for MeetingRequest.
		/// </summary>
		// Token: 0x020001C1 RID: 449
		private static class FieldUris
		{
			// Token: 0x04000C7D RID: 3197
			public const string MeetingRequestType = "meetingRequest:MeetingRequestType";

			// Token: 0x04000C7E RID: 3198
			public const string IntendedFreeBusyStatus = "meetingRequest:IntendedFreeBusyStatus";

			// Token: 0x04000C7F RID: 3199
			public const string ChangeHighlights = "meetingRequest:ChangeHighlights";
		}
	}
}
