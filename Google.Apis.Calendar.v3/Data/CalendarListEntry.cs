using System;
using System.Collections.Generic;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x02000010 RID: 16
	public class CalendarListEntry : IDirectResponseSchema
	{
		/// <summary>The effective access role that the authenticated user has on the calendar. Read-only. Possible
		/// values are: - "freeBusyReader" - Provides read access to free/busy information. - "reader" - Provides read
		/// access to the calendar. Private events will appear to users with reader access, but event details will be
		/// hidden. - "writer" - Provides read and write access to the calendar. Private events will appear to users
		/// with writer access, and event details will be visible. - "owner" - Provides ownership of the calendar. This
		/// role has all of the permissions of the writer role with the additional ability to see and manipulate
		/// ACLs.</summary>
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000027B1 File Offset: 0x000009B1
		// (set) Token: 0x06000080 RID: 128 RVA: 0x000027B9 File Offset: 0x000009B9
		[JsonProperty("accessRole")]
		public virtual string AccessRole { get; set; }

		/// <summary>The main color of the calendar in the hexadecimal format "#0088aa". This property supersedes the
		/// index-based colorId property. To set or change this property, you need to specify colorRgbFormat=true in the
		/// parameters of the insert, update and patch methods. Optional.</summary>
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000081 RID: 129 RVA: 0x000027C2 File Offset: 0x000009C2
		// (set) Token: 0x06000082 RID: 130 RVA: 0x000027CA File Offset: 0x000009CA
		[JsonProperty("backgroundColor")]
		public virtual string BackgroundColor { get; set; }

		/// <summary>The color of the calendar. This is an ID referring to an entry in the calendar section of the
		/// colors definition (see the colors endpoint). This property is superseded by the backgroundColor and
		/// foregroundColor properties and can be ignored when using these properties. Optional.</summary>
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000083 RID: 131 RVA: 0x000027D3 File Offset: 0x000009D3
		// (set) Token: 0x06000084 RID: 132 RVA: 0x000027DB File Offset: 0x000009DB
		[JsonProperty("colorId")]
		public virtual string ColorId { get; set; }

		/// <summary>The default reminders that the authenticated user has for this calendar.</summary>
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000085 RID: 133 RVA: 0x000027E4 File Offset: 0x000009E4
		// (set) Token: 0x06000086 RID: 134 RVA: 0x000027EC File Offset: 0x000009EC
		[JsonProperty("defaultReminders")]
		public virtual IList<EventReminder> DefaultReminders { get; set; }

		/// <summary>Whether this calendar list entry has been deleted from the calendar list. Read-only. Optional. The
		/// default is False.</summary>
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000087 RID: 135 RVA: 0x000027F5 File Offset: 0x000009F5
		// (set) Token: 0x06000088 RID: 136 RVA: 0x000027FD File Offset: 0x000009FD
		[JsonProperty("deleted")]
		public virtual bool? Deleted { get; set; }

		/// <summary>Description of the calendar. Optional. Read-only.</summary>
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00002806 File Offset: 0x00000A06
		// (set) Token: 0x0600008A RID: 138 RVA: 0x0000280E File Offset: 0x00000A0E
		[JsonProperty("description")]
		public virtual string Description { get; set; }

		/// <summary>ETag of the resource.</summary>
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00002817 File Offset: 0x00000A17
		// (set) Token: 0x0600008C RID: 140 RVA: 0x0000281F File Offset: 0x00000A1F
		[JsonProperty("etag")]
		public virtual string ETag { get; set; }

		/// <summary>The foreground color of the calendar in the hexadecimal format "#ffffff". This property supersedes
		/// the index-based colorId property. To set or change this property, you need to specify colorRgbFormat=true in
		/// the parameters of the insert, update and patch methods. Optional.</summary>
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00002828 File Offset: 0x00000A28
		// (set) Token: 0x0600008E RID: 142 RVA: 0x00002830 File Offset: 0x00000A30
		[JsonProperty("foregroundColor")]
		public virtual string ForegroundColor { get; set; }

		/// <summary>Whether the calendar has been hidden from the list. Optional. The default is False.</summary>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00002839 File Offset: 0x00000A39
		// (set) Token: 0x06000090 RID: 144 RVA: 0x00002841 File Offset: 0x00000A41
		[JsonProperty("hidden")]
		public virtual bool? Hidden { get; set; }

		/// <summary>Identifier of the calendar.</summary>
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000091 RID: 145 RVA: 0x0000284A File Offset: 0x00000A4A
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00002852 File Offset: 0x00000A52
		[JsonProperty("id")]
		public virtual string Id { get; set; }

		/// <summary>Type of the resource ("calendar#calendarListEntry").</summary>
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000093 RID: 147 RVA: 0x0000285B File Offset: 0x00000A5B
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00002863 File Offset: 0x00000A63
		[JsonProperty("kind")]
		public virtual string Kind { get; set; }

		/// <summary>Geographic location of the calendar as free-form text. Optional. Read-only.</summary>
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000095 RID: 149 RVA: 0x0000286C File Offset: 0x00000A6C
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00002874 File Offset: 0x00000A74
		[JsonProperty("location")]
		public virtual string Location { get; set; }

		/// <summary>The notifications that the authenticated user is receiving for this calendar.</summary>
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000097 RID: 151 RVA: 0x0000287D File Offset: 0x00000A7D
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00002885 File Offset: 0x00000A85
		[JsonProperty("notificationSettings")]
		public virtual CalendarListEntry.NotificationSettingsData NotificationSettings { get; set; }

		/// <summary>Whether the calendar is the primary calendar of the authenticated user. Read-only. Optional. The
		/// default is False.</summary>
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000099 RID: 153 RVA: 0x0000288E File Offset: 0x00000A8E
		// (set) Token: 0x0600009A RID: 154 RVA: 0x00002896 File Offset: 0x00000A96
		[JsonProperty("primary")]
		public virtual bool? Primary { get; set; }

		/// <summary>Whether the calendar content shows up in the calendar UI. Optional. The default is False.</summary>
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600009B RID: 155 RVA: 0x0000289F File Offset: 0x00000A9F
		// (set) Token: 0x0600009C RID: 156 RVA: 0x000028A7 File Offset: 0x00000AA7
		[JsonProperty("selected")]
		public virtual bool? Selected { get; set; }

		/// <summary>Title of the calendar. Read-only.</summary>
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600009D RID: 157 RVA: 0x000028B0 File Offset: 0x00000AB0
		// (set) Token: 0x0600009E RID: 158 RVA: 0x000028B8 File Offset: 0x00000AB8
		[JsonProperty("summary")]
		public virtual string Summary { get; set; }

		/// <summary>The summary that the authenticated user has set for this calendar. Optional.</summary>
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600009F RID: 159 RVA: 0x000028C1 File Offset: 0x00000AC1
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x000028C9 File Offset: 0x00000AC9
		[JsonProperty("summaryOverride")]
		public virtual string SummaryOverride { get; set; }

		/// <summary>The time zone of the calendar. Optional. Read-only.</summary>
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x000028D2 File Offset: 0x00000AD2
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x000028DA File Offset: 0x00000ADA
		[JsonProperty("timeZone")]
		public virtual string TimeZone { get; set; }

		/// <summary>The notifications that the authenticated user is receiving for this calendar.</summary>
		// Token: 0x02000052 RID: 82
		public class NotificationSettingsData
		{
			/// <summary>The list of notifications set for this calendar.</summary>
			// Token: 0x170001EC RID: 492
			// (get) Token: 0x0600040A RID: 1034 RVA: 0x00006769 File Offset: 0x00004969
			// (set) Token: 0x0600040B RID: 1035 RVA: 0x00006771 File Offset: 0x00004971
			[JsonProperty("notifications")]
			public virtual IList<CalendarNotification> Notifications { get; set; }
		}
	}
}
