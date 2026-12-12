using System;
using System.Collections.Generic;
using Google.Apis.Discovery;
using Google.Apis.Services;

namespace Google.Apis.Calendar.v3
{
	/// <summary>The Calendar Service.</summary>
	// Token: 0x02000002 RID: 2
	public class CalendarService : BaseClientService
	{
		/// <summary>Constructs a new service.</summary>
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public CalendarService()
			: this(new BaseClientService.Initializer())
		{
		}

		/// <summary>Constructs a new service.</summary>
		/// <param name="initializer">The service initializer.</param>
		// Token: 0x06000002 RID: 2 RVA: 0x00002060 File Offset: 0x00000260
		public CalendarService(BaseClientService.Initializer initializer)
			: base(initializer)
		{
			this.acl = new AclResource(this);
			this.calendarList = new CalendarListResource(this);
			this.calendars = new CalendarsResource(this);
			this.channels = new ChannelsResource(this);
			this.colors = new ColorsResource(this);
			this.events = new EventsResource(this);
			this.freebusy = new FreebusyResource(this);
			this.settings = new SettingsResource(this);
		}

		/// <summary>Gets the service supported features.</summary>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x000020D4 File Offset: 0x000002D4
		public override IList<string> Features
		{
			get
			{
				return new string[0];
			}
		}

		/// <summary>Gets the service name.</summary>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000004 RID: 4 RVA: 0x000020DC File Offset: 0x000002DC
		public override string Name
		{
			get
			{
				return "calendar";
			}
		}

		/// <summary>Gets the service base URI.</summary>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000020E3 File Offset: 0x000002E3
		public override string BaseUri
		{
			get
			{
				return "https://www.googleapis.com/calendar/v3/";
			}
		}

		/// <summary>Gets the service base path.</summary>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000006 RID: 6 RVA: 0x000020EA File Offset: 0x000002EA
		public override string BasePath
		{
			get
			{
				return "calendar/v3/";
			}
		}

		/// <summary>Gets the batch base URI; <c>null</c> if unspecified.</summary>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000020F1 File Offset: 0x000002F1
		public override string BatchUri
		{
			get
			{
				return "https://www.googleapis.com/batch";
			}
		}

		/// <summary>Gets the batch base path; <c>null</c> if unspecified.</summary>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000008 RID: 8 RVA: 0x000020F8 File Offset: 0x000002F8
		public override string BatchPath
		{
			get
			{
				return "batch";
			}
		}

		/// <summary>Gets the Acl resource.</summary>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000020FF File Offset: 0x000002FF
		public virtual AclResource Acl
		{
			get
			{
				return this.acl;
			}
		}

		/// <summary>Gets the CalendarList resource.</summary>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002107 File Offset: 0x00000307
		public virtual CalendarListResource CalendarList
		{
			get
			{
				return this.calendarList;
			}
		}

		/// <summary>Gets the Calendars resource.</summary>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600000B RID: 11 RVA: 0x0000210F File Offset: 0x0000030F
		public virtual CalendarsResource Calendars
		{
			get
			{
				return this.calendars;
			}
		}

		/// <summary>Gets the Channels resource.</summary>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002117 File Offset: 0x00000317
		public virtual ChannelsResource Channels
		{
			get
			{
				return this.channels;
			}
		}

		/// <summary>Gets the Colors resource.</summary>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600000D RID: 13 RVA: 0x0000211F File Offset: 0x0000031F
		public virtual ColorsResource Colors
		{
			get
			{
				return this.colors;
			}
		}

		/// <summary>Gets the Events resource.</summary>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002127 File Offset: 0x00000327
		public virtual EventsResource Events
		{
			get
			{
				return this.events;
			}
		}

		/// <summary>Gets the Freebusy resource.</summary>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600000F RID: 15 RVA: 0x0000212F File Offset: 0x0000032F
		public virtual FreebusyResource Freebusy
		{
			get
			{
				return this.freebusy;
			}
		}

		/// <summary>Gets the Settings resource.</summary>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002137 File Offset: 0x00000337
		public virtual SettingsResource Settings
		{
			get
			{
				return this.settings;
			}
		}

		/// <summary>The API version.</summary>
		// Token: 0x04000001 RID: 1
		public const string Version = "v3";

		/// <summary>The discovery version used to generate this service.</summary>
		// Token: 0x04000002 RID: 2
		public static DiscoveryVersion DiscoveryVersionUsed;

		// Token: 0x04000003 RID: 3
		private readonly AclResource acl;

		// Token: 0x04000004 RID: 4
		private readonly CalendarListResource calendarList;

		// Token: 0x04000005 RID: 5
		private readonly CalendarsResource calendars;

		// Token: 0x04000006 RID: 6
		private readonly ChannelsResource channels;

		// Token: 0x04000007 RID: 7
		private readonly ColorsResource colors;

		// Token: 0x04000008 RID: 8
		private readonly EventsResource events;

		// Token: 0x04000009 RID: 9
		private readonly FreebusyResource freebusy;

		// Token: 0x0400000A RID: 10
		private readonly SettingsResource settings;

		/// <summary>Available OAuth 2.0 scopes for use with the Calendar API.</summary>
		// Token: 0x0200002A RID: 42
		public class Scope
		{
			/// <summary>Manage your calendars</summary>
			// Token: 0x040000E7 RID: 231
			public static string Calendar = "https://www.googleapis.com/auth/calendar";

			/// <summary>View your calendars</summary>
			// Token: 0x040000E8 RID: 232
			public static string CalendarReadonly = "https://www.googleapis.com/auth/calendar.readonly";
		}
	}
}
