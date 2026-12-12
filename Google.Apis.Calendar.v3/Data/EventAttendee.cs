using System;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x0200001A RID: 26
	public class EventAttendee : IDirectResponseSchema
	{
		/// <summary>Number of additional guests. Optional. The default is 0.</summary>
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00002E51 File Offset: 0x00001051
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00002E59 File Offset: 0x00001059
		[JsonProperty("additionalGuests")]
		public virtual int? AdditionalGuests { get; set; }

		/// <summary>The attendee's response comment. Optional.</summary>
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00002E62 File Offset: 0x00001062
		// (set) Token: 0x06000150 RID: 336 RVA: 0x00002E6A File Offset: 0x0000106A
		[JsonProperty("comment")]
		public virtual string Comment { get; set; }

		/// <summary>The attendee's name, if available. Optional.</summary>
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00002E73 File Offset: 0x00001073
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00002E7B File Offset: 0x0000107B
		[JsonProperty("displayName")]
		public virtual string DisplayName { get; set; }

		/// <summary>The attendee's email address, if available. This field must be present when adding an attendee. It
		/// must be a valid email address as per RFC5322.</summary>
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00002E84 File Offset: 0x00001084
		// (set) Token: 0x06000154 RID: 340 RVA: 0x00002E8C File Offset: 0x0000108C
		[JsonProperty("email")]
		public virtual string Email { get; set; }

		/// <summary>The attendee's Profile ID, if available. It corresponds to theid field in the People collection of
		/// the Google+ API</summary>
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00002E95 File Offset: 0x00001095
		// (set) Token: 0x06000156 RID: 342 RVA: 0x00002E9D File Offset: 0x0000109D
		[JsonProperty("id")]
		public virtual string Id { get; set; }

		/// <summary>Whether this is an optional attendee. Optional. The default is False.</summary>
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00002EA6 File Offset: 0x000010A6
		// (set) Token: 0x06000158 RID: 344 RVA: 0x00002EAE File Offset: 0x000010AE
		[JsonProperty("optional")]
		public virtual bool? Optional { get; set; }

		/// <summary>Whether the attendee is the organizer of the event. Read-only. The default is False.</summary>
		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00002EB7 File Offset: 0x000010B7
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00002EBF File Offset: 0x000010BF
		[JsonProperty("organizer")]
		public virtual bool? Organizer { get; set; }

		/// <summary>Whether the attendee is a resource. Read-only. The default is False.</summary>
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00002EC8 File Offset: 0x000010C8
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00002ED0 File Offset: 0x000010D0
		[JsonProperty("resource")]
		public virtual bool? Resource { get; set; }

		/// <summary>The attendee's response status. Possible values are: - "needsAction" - The attendee has not
		/// responded to the invitation. - "declined" - The attendee has declined the invitation. - "tentative" - The
		/// attendee has tentatively accepted the invitation. - "accepted" - The attendee has accepted the
		/// invitation.</summary>
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00002ED9 File Offset: 0x000010D9
		// (set) Token: 0x0600015E RID: 350 RVA: 0x00002EE1 File Offset: 0x000010E1
		[JsonProperty("responseStatus")]
		public virtual string ResponseStatus { get; set; }

		/// <summary>Whether this entry represents the calendar on which this copy of the event appears. Read-only. The
		/// default is False.</summary>
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00002EEA File Offset: 0x000010EA
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00002EF2 File Offset: 0x000010F2
		[JsonProperty("self")]
		public virtual bool? Self { get; set; }

		/// <summary>The ETag of the item.</summary>
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00002EFB File Offset: 0x000010FB
		// (set) Token: 0x06000162 RID: 354 RVA: 0x00002F03 File Offset: 0x00001103
		public virtual string ETag { get; set; }
	}
}
