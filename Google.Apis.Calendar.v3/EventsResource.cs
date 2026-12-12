using System;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Discovery;
using Google.Apis.Services;
using Google.Apis.Util;

namespace Google.Apis.Calendar.v3
{
	/// <summary>The "events" collection of methods.</summary>
	// Token: 0x02000009 RID: 9
	public class EventsResource
	{
		/// <summary>Constructs a new resource.</summary>
		// Token: 0x0600003D RID: 61 RVA: 0x00002528 File Offset: 0x00000728
		public EventsResource(IClientService service)
		{
			this.service = service;
		}

		/// <summary>Deletes an event.</summary>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		///
		/// <param name="eventId">Event identifier.</param>
		// Token: 0x0600003E RID: 62 RVA: 0x00002537 File Offset: 0x00000737
		public virtual EventsResource.DeleteRequest Delete(string calendarId, string eventId)
		{
			return new EventsResource.DeleteRequest(this.service, calendarId, eventId);
		}

		/// <summary>Returns an event.</summary>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		///
		/// <param name="eventId">Event identifier.</param>
		// Token: 0x0600003F RID: 63 RVA: 0x00002546 File Offset: 0x00000746
		public virtual EventsResource.GetRequest Get(string calendarId, string eventId)
		{
			return new EventsResource.GetRequest(this.service, calendarId, eventId);
		}

		/// <summary>Imports an event. This operation is used to add a private copy of an existing event to a
		/// calendar.</summary>
		/// <param name="body">The body of the request.</param>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		// Token: 0x06000040 RID: 64 RVA: 0x00002555 File Offset: 0x00000755
		public virtual EventsResource.ImportRequest Import(Event body, string calendarId)
		{
			return new EventsResource.ImportRequest(this.service, body, calendarId);
		}

		/// <summary>Creates an event.</summary>
		/// <param name="body">The body of the request.</param>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		// Token: 0x06000041 RID: 65 RVA: 0x00002564 File Offset: 0x00000764
		public virtual EventsResource.InsertRequest Insert(Event body, string calendarId)
		{
			return new EventsResource.InsertRequest(this.service, body, calendarId);
		}

		/// <summary>Returns instances of the specified recurring event.</summary>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		///
		/// <param name="eventId">Recurring event identifier.</param>
		// Token: 0x06000042 RID: 66 RVA: 0x00002573 File Offset: 0x00000773
		public virtual EventsResource.InstancesRequest Instances(string calendarId, string eventId)
		{
			return new EventsResource.InstancesRequest(this.service, calendarId, eventId);
		}

		/// <summary>Returns events on the specified calendar.</summary>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		// Token: 0x06000043 RID: 67 RVA: 0x00002582 File Offset: 0x00000782
		public virtual EventsResource.ListRequest List(string calendarId)
		{
			return new EventsResource.ListRequest(this.service, calendarId);
		}

		/// <summary>Moves an event to another calendar, i.e. changes an event's organizer.</summary>
		/// <param name="calendarId">Calendar identifier of the source calendar where the event currently is on.</param>
		///
		/// <param name="eventId">Event identifier.</param>
		/// <param name="destination">Calendar identifier of the target
		/// calendar where the event is to be moved to.</param>
		// Token: 0x06000044 RID: 68 RVA: 0x00002590 File Offset: 0x00000790
		public virtual EventsResource.MoveRequest Move(string calendarId, string eventId, string destination)
		{
			return new EventsResource.MoveRequest(this.service, calendarId, eventId, destination);
		}

		/// <summary>Updates an event. This method supports patch semantics.</summary>
		/// <param name="body">The body of the request.</param>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		///
		/// <param name="eventId">Event identifier.</param>
		// Token: 0x06000045 RID: 69 RVA: 0x000025A0 File Offset: 0x000007A0
		public virtual EventsResource.PatchRequest Patch(Event body, string calendarId, string eventId)
		{
			return new EventsResource.PatchRequest(this.service, body, calendarId, eventId);
		}

		/// <summary>Creates an event based on a simple text string.</summary>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		///
		/// <param name="text">The text describing the event to be created.</param>
		// Token: 0x06000046 RID: 70 RVA: 0x000025B0 File Offset: 0x000007B0
		public virtual EventsResource.QuickAddRequest QuickAdd(string calendarId, string text)
		{
			return new EventsResource.QuickAddRequest(this.service, calendarId, text);
		}

		/// <summary>Updates an event.</summary>
		/// <param name="body">The body of the request.</param>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		///
		/// <param name="eventId">Event identifier.</param>
		// Token: 0x06000047 RID: 71 RVA: 0x000025BF File Offset: 0x000007BF
		public virtual EventsResource.UpdateRequest Update(Event body, string calendarId, string eventId)
		{
			return new EventsResource.UpdateRequest(this.service, body, calendarId, eventId);
		}

		/// <summary>Watch for changes to Events resources.</summary>
		/// <param name="body">The body of the request.</param>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		// Token: 0x06000048 RID: 72 RVA: 0x000025CF File Offset: 0x000007CF
		public virtual EventsResource.WatchRequest Watch(Channel body, string calendarId)
		{
			return new EventsResource.WatchRequest(this.service, body, calendarId);
		}

		// Token: 0x0400001C RID: 28
		private const string Resource = "events";

		/// <summary>The service which this resource belongs to.</summary>
		// Token: 0x0400001D RID: 29
		private readonly IClientService service;

		/// <summary>Deletes an event.</summary>
		// Token: 0x02000042 RID: 66
		public class DeleteRequest : CalendarBaseServiceRequest<string>
		{
			/// <summary>Constructs a new Delete request.</summary>
			// Token: 0x060002F7 RID: 759 RVA: 0x000047CE File Offset: 0x000029CE
			public DeleteRequest(IClientService service, string calendarId, string eventId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.EventId = eventId;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x1700015F RID: 351
			// (get) Token: 0x060002F8 RID: 760 RVA: 0x000047EB File Offset: 0x000029EB
			// (set) Token: 0x060002F9 RID: 761 RVA: 0x000047F3 File Offset: 0x000029F3
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Event identifier.</summary>
			// Token: 0x17000160 RID: 352
			// (get) Token: 0x060002FA RID: 762 RVA: 0x000047FC File Offset: 0x000029FC
			// (set) Token: 0x060002FB RID: 763 RVA: 0x00004804 File Offset: 0x00002A04
			[RequestParameter("eventId", RequestParameterType.Path)]
			public virtual string EventId { get; private set; }

			/// <summary>Whether to send notifications about the deletion of the event. Optional. The default is
			/// False.</summary>
			// Token: 0x17000161 RID: 353
			// (get) Token: 0x060002FC RID: 764 RVA: 0x0000480D File Offset: 0x00002A0D
			// (set) Token: 0x060002FD RID: 765 RVA: 0x00004815 File Offset: 0x00002A15
			[RequestParameter("sendNotifications", RequestParameterType.Query)]
			public virtual bool? SendNotifications { get; set; }

			/// <summary>Gets the method name.</summary>
			// Token: 0x17000162 RID: 354
			// (get) Token: 0x060002FE RID: 766 RVA: 0x000034CE File Offset: 0x000016CE
			public override string MethodName
			{
				get
				{
					return "delete";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x17000163 RID: 355
			// (get) Token: 0x060002FF RID: 767 RVA: 0x000034D5 File Offset: 0x000016D5
			public override string HttpMethod
			{
				get
				{
					return "DELETE";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x17000164 RID: 356
			// (get) Token: 0x06000300 RID: 768 RVA: 0x0000481E File Offset: 0x00002A1E
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}/events/{eventId}";
				}
			}

			/// <summary>Initializes Delete parameter list.</summary>
			// Token: 0x06000301 RID: 769 RVA: 0x00004828 File Offset: 0x00002A28
			protected override void InitParameters()
			{
				base.InitParameters();
				base.RequestParameters.Add("calendarId", new Parameter
				{
					Name = "calendarId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("eventId", new Parameter
				{
					Name = "eventId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("sendNotifications", new Parameter
				{
					Name = "sendNotifications",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
			}
		}

		/// <summary>Returns an event.</summary>
		// Token: 0x02000043 RID: 67
		public class GetRequest : CalendarBaseServiceRequest<Event>
		{
			/// <summary>Constructs a new Get request.</summary>
			// Token: 0x06000302 RID: 770 RVA: 0x000048FB File Offset: 0x00002AFB
			public GetRequest(IClientService service, string calendarId, string eventId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.EventId = eventId;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x17000165 RID: 357
			// (get) Token: 0x06000303 RID: 771 RVA: 0x00004918 File Offset: 0x00002B18
			// (set) Token: 0x06000304 RID: 772 RVA: 0x00004920 File Offset: 0x00002B20
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Event identifier.</summary>
			// Token: 0x17000166 RID: 358
			// (get) Token: 0x06000305 RID: 773 RVA: 0x00004929 File Offset: 0x00002B29
			// (set) Token: 0x06000306 RID: 774 RVA: 0x00004931 File Offset: 0x00002B31
			[RequestParameter("eventId", RequestParameterType.Path)]
			public virtual string EventId { get; private set; }

			/// <summary>Whether to always include a value in the email field for the organizer, creator and attendees,
			/// even if no real email is available (i.e. a generated, non-working value will be provided). The use of
			/// this option is discouraged and should only be used by clients which cannot handle the absence of an
			/// email address value in the mentioned places. Optional. The default is False.</summary>
			// Token: 0x17000167 RID: 359
			// (get) Token: 0x06000307 RID: 775 RVA: 0x0000493A File Offset: 0x00002B3A
			// (set) Token: 0x06000308 RID: 776 RVA: 0x00004942 File Offset: 0x00002B42
			[RequestParameter("alwaysIncludeEmail", RequestParameterType.Query)]
			public virtual bool? AlwaysIncludeEmail { get; set; }

			/// <summary>The maximum number of attendees to include in the response. If there are more than the
			/// specified number of attendees, only the participant is returned. Optional.</summary>
			/// [minimum: 1]
			// Token: 0x17000168 RID: 360
			// (get) Token: 0x06000309 RID: 777 RVA: 0x0000494B File Offset: 0x00002B4B
			// (set) Token: 0x0600030A RID: 778 RVA: 0x00004953 File Offset: 0x00002B53
			[RequestParameter("maxAttendees", RequestParameterType.Query)]
			public virtual int? MaxAttendees { get; set; }

			/// <summary>Time zone used in the response. Optional. The default is the time zone of the
			/// calendar.</summary>
			// Token: 0x17000169 RID: 361
			// (get) Token: 0x0600030B RID: 779 RVA: 0x0000495C File Offset: 0x00002B5C
			// (set) Token: 0x0600030C RID: 780 RVA: 0x00004964 File Offset: 0x00002B64
			[RequestParameter("timeZone", RequestParameterType.Query)]
			public virtual string TimeZone { get; set; }

			/// <summary>Gets the method name.</summary>
			// Token: 0x1700016A RID: 362
			// (get) Token: 0x0600030D RID: 781 RVA: 0x000035B6 File Offset: 0x000017B6
			public override string MethodName
			{
				get
				{
					return "get";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x1700016B RID: 363
			// (get) Token: 0x0600030E RID: 782 RVA: 0x000035BD File Offset: 0x000017BD
			public override string HttpMethod
			{
				get
				{
					return "GET";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x1700016C RID: 364
			// (get) Token: 0x0600030F RID: 783 RVA: 0x0000481E File Offset: 0x00002A1E
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}/events/{eventId}";
				}
			}

			/// <summary>Initializes Get parameter list.</summary>
			// Token: 0x06000310 RID: 784 RVA: 0x00004970 File Offset: 0x00002B70
			protected override void InitParameters()
			{
				base.InitParameters();
				base.RequestParameters.Add("calendarId", new Parameter
				{
					Name = "calendarId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("eventId", new Parameter
				{
					Name = "eventId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("alwaysIncludeEmail", new Parameter
				{
					Name = "alwaysIncludeEmail",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("maxAttendees", new Parameter
				{
					Name = "maxAttendees",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("timeZone", new Parameter
				{
					Name = "timeZone",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
			}
		}

		/// <summary>Imports an event. This operation is used to add a private copy of an existing event to a
		/// calendar.</summary>
		// Token: 0x02000044 RID: 68
		public class ImportRequest : CalendarBaseServiceRequest<Event>
		{
			/// <summary>Constructs a new Import request.</summary>
			// Token: 0x06000311 RID: 785 RVA: 0x00004AC3 File Offset: 0x00002CC3
			public ImportRequest(IClientService service, Event body, string calendarId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.Body = body;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x1700016D RID: 365
			// (get) Token: 0x06000312 RID: 786 RVA: 0x00004AE0 File Offset: 0x00002CE0
			// (set) Token: 0x06000313 RID: 787 RVA: 0x00004AE8 File Offset: 0x00002CE8
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Whether API client performing operation supports event attachments. Optional. The default is
			/// False.</summary>
			// Token: 0x1700016E RID: 366
			// (get) Token: 0x06000314 RID: 788 RVA: 0x00004AF1 File Offset: 0x00002CF1
			// (set) Token: 0x06000315 RID: 789 RVA: 0x00004AF9 File Offset: 0x00002CF9
			[RequestParameter("supportsAttachments", RequestParameterType.Query)]
			public virtual bool? SupportsAttachments { get; set; }

			/// <summary>Gets or sets the body of this request.</summary>
			// Token: 0x1700016F RID: 367
			// (get) Token: 0x06000316 RID: 790 RVA: 0x00004B02 File Offset: 0x00002D02
			// (set) Token: 0x06000317 RID: 791 RVA: 0x00004B0A File Offset: 0x00002D0A
			private Event Body { get; set; }

			/// <summary>Returns the body of the request.</summary>
			// Token: 0x06000318 RID: 792 RVA: 0x00004B13 File Offset: 0x00002D13
			protected override object GetBody()
			{
				return this.Body;
			}

			/// <summary>Gets the method name.</summary>
			// Token: 0x17000170 RID: 368
			// (get) Token: 0x06000319 RID: 793 RVA: 0x00004B1B File Offset: 0x00002D1B
			public override string MethodName
			{
				get
				{
					return "import";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x17000171 RID: 369
			// (get) Token: 0x0600031A RID: 794 RVA: 0x000036A5 File Offset: 0x000018A5
			public override string HttpMethod
			{
				get
				{
					return "POST";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x17000172 RID: 370
			// (get) Token: 0x0600031B RID: 795 RVA: 0x00004B22 File Offset: 0x00002D22
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}/events/import";
				}
			}

			/// <summary>Initializes Import parameter list.</summary>
			// Token: 0x0600031C RID: 796 RVA: 0x00004B2C File Offset: 0x00002D2C
			protected override void InitParameters()
			{
				base.InitParameters();
				base.RequestParameters.Add("calendarId", new Parameter
				{
					Name = "calendarId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("supportsAttachments", new Parameter
				{
					Name = "supportsAttachments",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
			}
		}

		/// <summary>Creates an event.</summary>
		// Token: 0x02000045 RID: 69
		public class InsertRequest : CalendarBaseServiceRequest<Event>
		{
			/// <summary>Constructs a new Insert request.</summary>
			// Token: 0x0600031D RID: 797 RVA: 0x00004BBF File Offset: 0x00002DBF
			public InsertRequest(IClientService service, Event body, string calendarId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.Body = body;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x17000173 RID: 371
			// (get) Token: 0x0600031E RID: 798 RVA: 0x00004BDC File Offset: 0x00002DDC
			// (set) Token: 0x0600031F RID: 799 RVA: 0x00004BE4 File Offset: 0x00002DE4
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>The maximum number of attendees to include in the response. If there are more than the
			/// specified number of attendees, only the participant is returned. Optional.</summary>
			/// [minimum: 1]
			// Token: 0x17000174 RID: 372
			// (get) Token: 0x06000320 RID: 800 RVA: 0x00004BED File Offset: 0x00002DED
			// (set) Token: 0x06000321 RID: 801 RVA: 0x00004BF5 File Offset: 0x00002DF5
			[RequestParameter("maxAttendees", RequestParameterType.Query)]
			public virtual int? MaxAttendees { get; set; }

			/// <summary>Whether to send notifications about the creation of the new event. Optional. The default is
			/// False.</summary>
			// Token: 0x17000175 RID: 373
			// (get) Token: 0x06000322 RID: 802 RVA: 0x00004BFE File Offset: 0x00002DFE
			// (set) Token: 0x06000323 RID: 803 RVA: 0x00004C06 File Offset: 0x00002E06
			[RequestParameter("sendNotifications", RequestParameterType.Query)]
			public virtual bool? SendNotifications { get; set; }

			/// <summary>Whether API client performing operation supports event attachments. Optional. The default is
			/// False.</summary>
			// Token: 0x17000176 RID: 374
			// (get) Token: 0x06000324 RID: 804 RVA: 0x00004C0F File Offset: 0x00002E0F
			// (set) Token: 0x06000325 RID: 805 RVA: 0x00004C17 File Offset: 0x00002E17
			[RequestParameter("supportsAttachments", RequestParameterType.Query)]
			public virtual bool? SupportsAttachments { get; set; }

			/// <summary>Gets or sets the body of this request.</summary>
			// Token: 0x17000177 RID: 375
			// (get) Token: 0x06000326 RID: 806 RVA: 0x00004C20 File Offset: 0x00002E20
			// (set) Token: 0x06000327 RID: 807 RVA: 0x00004C28 File Offset: 0x00002E28
			private Event Body { get; set; }

			/// <summary>Returns the body of the request.</summary>
			// Token: 0x06000328 RID: 808 RVA: 0x00004C31 File Offset: 0x00002E31
			protected override object GetBody()
			{
				return this.Body;
			}

			/// <summary>Gets the method name.</summary>
			// Token: 0x17000178 RID: 376
			// (get) Token: 0x06000329 RID: 809 RVA: 0x0000369E File Offset: 0x0000189E
			public override string MethodName
			{
				get
				{
					return "insert";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x17000179 RID: 377
			// (get) Token: 0x0600032A RID: 810 RVA: 0x000036A5 File Offset: 0x000018A5
			public override string HttpMethod
			{
				get
				{
					return "POST";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x1700017A RID: 378
			// (get) Token: 0x0600032B RID: 811 RVA: 0x00004C39 File Offset: 0x00002E39
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}/events";
				}
			}

			/// <summary>Initializes Insert parameter list.</summary>
			// Token: 0x0600032C RID: 812 RVA: 0x00004C40 File Offset: 0x00002E40
			protected override void InitParameters()
			{
				base.InitParameters();
				base.RequestParameters.Add("calendarId", new Parameter
				{
					Name = "calendarId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("maxAttendees", new Parameter
				{
					Name = "maxAttendees",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("sendNotifications", new Parameter
				{
					Name = "sendNotifications",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("supportsAttachments", new Parameter
				{
					Name = "supportsAttachments",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
			}
		}

		/// <summary>Returns instances of the specified recurring event.</summary>
		// Token: 0x02000046 RID: 70
		public class InstancesRequest : CalendarBaseServiceRequest<Events>
		{
			/// <summary>Constructs a new Instances request.</summary>
			// Token: 0x0600032D RID: 813 RVA: 0x00004D53 File Offset: 0x00002F53
			public InstancesRequest(IClientService service, string calendarId, string eventId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.EventId = eventId;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x1700017B RID: 379
			// (get) Token: 0x0600032E RID: 814 RVA: 0x00004D70 File Offset: 0x00002F70
			// (set) Token: 0x0600032F RID: 815 RVA: 0x00004D78 File Offset: 0x00002F78
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Recurring event identifier.</summary>
			// Token: 0x1700017C RID: 380
			// (get) Token: 0x06000330 RID: 816 RVA: 0x00004D81 File Offset: 0x00002F81
			// (set) Token: 0x06000331 RID: 817 RVA: 0x00004D89 File Offset: 0x00002F89
			[RequestParameter("eventId", RequestParameterType.Path)]
			public virtual string EventId { get; private set; }

			/// <summary>Whether to always include a value in the email field for the organizer, creator and attendees,
			/// even if no real email is available (i.e. a generated, non-working value will be provided). The use of
			/// this option is discouraged and should only be used by clients which cannot handle the absence of an
			/// email address value in the mentioned places. Optional. The default is False.</summary>
			// Token: 0x1700017D RID: 381
			// (get) Token: 0x06000332 RID: 818 RVA: 0x00004D92 File Offset: 0x00002F92
			// (set) Token: 0x06000333 RID: 819 RVA: 0x00004D9A File Offset: 0x00002F9A
			[RequestParameter("alwaysIncludeEmail", RequestParameterType.Query)]
			public virtual bool? AlwaysIncludeEmail { get; set; }

			/// <summary>The maximum number of attendees to include in the response. If there are more than the
			/// specified number of attendees, only the participant is returned. Optional.</summary>
			/// [minimum: 1]
			// Token: 0x1700017E RID: 382
			// (get) Token: 0x06000334 RID: 820 RVA: 0x00004DA3 File Offset: 0x00002FA3
			// (set) Token: 0x06000335 RID: 821 RVA: 0x00004DAB File Offset: 0x00002FAB
			[RequestParameter("maxAttendees", RequestParameterType.Query)]
			public virtual int? MaxAttendees { get; set; }

			/// <summary>Maximum number of events returned on one result page. By default the value is 250 events. The
			/// page size can never be larger than 2500 events. Optional.</summary>
			/// [minimum: 1]
			// Token: 0x1700017F RID: 383
			// (get) Token: 0x06000336 RID: 822 RVA: 0x00004DB4 File Offset: 0x00002FB4
			// (set) Token: 0x06000337 RID: 823 RVA: 0x00004DBC File Offset: 0x00002FBC
			[RequestParameter("maxResults", RequestParameterType.Query)]
			public virtual int? MaxResults { get; set; }

			/// <summary>The original start time of the instance in the result. Optional.</summary>
			// Token: 0x17000180 RID: 384
			// (get) Token: 0x06000338 RID: 824 RVA: 0x00004DC5 File Offset: 0x00002FC5
			// (set) Token: 0x06000339 RID: 825 RVA: 0x00004DCD File Offset: 0x00002FCD
			[RequestParameter("originalStart", RequestParameterType.Query)]
			public virtual string OriginalStart { get; set; }

			/// <summary>Token specifying which result page to return. Optional.</summary>
			// Token: 0x17000181 RID: 385
			// (get) Token: 0x0600033A RID: 826 RVA: 0x00004DD6 File Offset: 0x00002FD6
			// (set) Token: 0x0600033B RID: 827 RVA: 0x00004DDE File Offset: 0x00002FDE
			[RequestParameter("pageToken", RequestParameterType.Query)]
			public virtual string PageToken { get; set; }

			/// <summary>Whether to include deleted events (with status equals "cancelled") in the result. Cancelled
			/// instances of recurring events will still be included if singleEvents is False. Optional. The default is
			/// False.</summary>
			// Token: 0x17000182 RID: 386
			// (get) Token: 0x0600033C RID: 828 RVA: 0x00004DE7 File Offset: 0x00002FE7
			// (set) Token: 0x0600033D RID: 829 RVA: 0x00004DEF File Offset: 0x00002FEF
			[RequestParameter("showDeleted", RequestParameterType.Query)]
			public virtual bool? ShowDeleted { get; set; }

			/// <summary>Upper bound (exclusive) for an event's start time to filter by. Optional. The default is not to
			/// filter by start time. Must be an RFC3339 timestamp with mandatory time zone offset.</summary>
			// Token: 0x17000183 RID: 387
			// (get) Token: 0x0600033E RID: 830 RVA: 0x00004DF8 File Offset: 0x00002FF8
			// (set) Token: 0x0600033F RID: 831 RVA: 0x00004E00 File Offset: 0x00003000
			[RequestParameter("timeMax", RequestParameterType.Query)]
			public virtual DateTime? TimeMax { get; set; }

			/// <summary>Lower bound (inclusive) for an event's end time to filter by. Optional. The default is not to
			/// filter by end time. Must be an RFC3339 timestamp with mandatory time zone offset.</summary>
			// Token: 0x17000184 RID: 388
			// (get) Token: 0x06000340 RID: 832 RVA: 0x00004E09 File Offset: 0x00003009
			// (set) Token: 0x06000341 RID: 833 RVA: 0x00004E11 File Offset: 0x00003011
			[RequestParameter("timeMin", RequestParameterType.Query)]
			public virtual DateTime? TimeMin { get; set; }

			/// <summary>Time zone used in the response. Optional. The default is the time zone of the
			/// calendar.</summary>
			// Token: 0x17000185 RID: 389
			// (get) Token: 0x06000342 RID: 834 RVA: 0x00004E1A File Offset: 0x0000301A
			// (set) Token: 0x06000343 RID: 835 RVA: 0x00004E22 File Offset: 0x00003022
			[RequestParameter("timeZone", RequestParameterType.Query)]
			public virtual string TimeZone { get; set; }

			/// <summary>Gets the method name.</summary>
			// Token: 0x17000186 RID: 390
			// (get) Token: 0x06000344 RID: 836 RVA: 0x00004E2B File Offset: 0x0000302B
			public override string MethodName
			{
				get
				{
					return "instances";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x17000187 RID: 391
			// (get) Token: 0x06000345 RID: 837 RVA: 0x000035BD File Offset: 0x000017BD
			public override string HttpMethod
			{
				get
				{
					return "GET";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x17000188 RID: 392
			// (get) Token: 0x06000346 RID: 838 RVA: 0x00004E32 File Offset: 0x00003032
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}/events/{eventId}/instances";
				}
			}

			/// <summary>Initializes Instances parameter list.</summary>
			// Token: 0x06000347 RID: 839 RVA: 0x00004E3C File Offset: 0x0000303C
			protected override void InitParameters()
			{
				base.InitParameters();
				base.RequestParameters.Add("calendarId", new Parameter
				{
					Name = "calendarId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("eventId", new Parameter
				{
					Name = "eventId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("alwaysIncludeEmail", new Parameter
				{
					Name = "alwaysIncludeEmail",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("maxAttendees", new Parameter
				{
					Name = "maxAttendees",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("maxResults", new Parameter
				{
					Name = "maxResults",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("originalStart", new Parameter
				{
					Name = "originalStart",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("pageToken", new Parameter
				{
					Name = "pageToken",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("showDeleted", new Parameter
				{
					Name = "showDeleted",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("timeMax", new Parameter
				{
					Name = "timeMax",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("timeMin", new Parameter
				{
					Name = "timeMin",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("timeZone", new Parameter
				{
					Name = "timeZone",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
			}
		}

		/// <summary>Returns events on the specified calendar.</summary>
		// Token: 0x02000047 RID: 71
		public class ListRequest : CalendarBaseServiceRequest<Events>
		{
			/// <summary>Constructs a new List request.</summary>
			// Token: 0x06000348 RID: 840 RVA: 0x0000510F File Offset: 0x0000330F
			public ListRequest(IClientService service, string calendarId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x17000189 RID: 393
			// (get) Token: 0x06000349 RID: 841 RVA: 0x00005125 File Offset: 0x00003325
			// (set) Token: 0x0600034A RID: 842 RVA: 0x0000512D File Offset: 0x0000332D
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Whether to always include a value in the email field for the organizer, creator and attendees,
			/// even if no real email is available (i.e. a generated, non-working value will be provided). The use of
			/// this option is discouraged and should only be used by clients which cannot handle the absence of an
			/// email address value in the mentioned places. Optional. The default is False.</summary>
			// Token: 0x1700018A RID: 394
			// (get) Token: 0x0600034B RID: 843 RVA: 0x00005136 File Offset: 0x00003336
			// (set) Token: 0x0600034C RID: 844 RVA: 0x0000513E File Offset: 0x0000333E
			[RequestParameter("alwaysIncludeEmail", RequestParameterType.Query)]
			public virtual bool? AlwaysIncludeEmail { get; set; }

			/// <summary>Specifies event ID in the iCalendar format to be included in the response. Optional.</summary>
			// Token: 0x1700018B RID: 395
			// (get) Token: 0x0600034D RID: 845 RVA: 0x00005147 File Offset: 0x00003347
			// (set) Token: 0x0600034E RID: 846 RVA: 0x0000514F File Offset: 0x0000334F
			[RequestParameter("iCalUID", RequestParameterType.Query)]
			public virtual string ICalUID { get; set; }

			/// <summary>The maximum number of attendees to include in the response. If there are more than the
			/// specified number of attendees, only the participant is returned. Optional.</summary>
			/// [minimum: 1]
			// Token: 0x1700018C RID: 396
			// (get) Token: 0x0600034F RID: 847 RVA: 0x00005158 File Offset: 0x00003358
			// (set) Token: 0x06000350 RID: 848 RVA: 0x00005160 File Offset: 0x00003360
			[RequestParameter("maxAttendees", RequestParameterType.Query)]
			public virtual int? MaxAttendees { get; set; }

			/// <summary>Maximum number of events returned on one result page. By default the value is 250 events. The
			/// page size can never be larger than 2500 events. Optional.</summary>
			/// [default: 250]
			/// [minimum: 1]
			// Token: 0x1700018D RID: 397
			// (get) Token: 0x06000351 RID: 849 RVA: 0x00005169 File Offset: 0x00003369
			// (set) Token: 0x06000352 RID: 850 RVA: 0x00005171 File Offset: 0x00003371
			[RequestParameter("maxResults", RequestParameterType.Query)]
			public virtual int? MaxResults { get; set; }

			/// <summary>The order of the events returned in the result. Optional. The default is an unspecified, stable
			/// order.</summary>
			// Token: 0x1700018E RID: 398
			// (get) Token: 0x06000353 RID: 851 RVA: 0x0000517A File Offset: 0x0000337A
			// (set) Token: 0x06000354 RID: 852 RVA: 0x00005182 File Offset: 0x00003382
			[RequestParameter("orderBy", RequestParameterType.Query)]
			public virtual EventsResource.ListRequest.OrderByEnum? OrderBy { get; set; }

			/// <summary>Token specifying which result page to return. Optional.</summary>
			// Token: 0x1700018F RID: 399
			// (get) Token: 0x06000355 RID: 853 RVA: 0x0000518B File Offset: 0x0000338B
			// (set) Token: 0x06000356 RID: 854 RVA: 0x00005193 File Offset: 0x00003393
			[RequestParameter("pageToken", RequestParameterType.Query)]
			public virtual string PageToken { get; set; }

			/// <summary>Extended properties constraint specified as propertyName=value. Matches only private
			/// properties. This parameter might be repeated multiple times to return events that match all given
			/// constraints.</summary>
			// Token: 0x17000190 RID: 400
			// (get) Token: 0x06000357 RID: 855 RVA: 0x0000519C File Offset: 0x0000339C
			// (set) Token: 0x06000358 RID: 856 RVA: 0x000051A4 File Offset: 0x000033A4
			[RequestParameter("privateExtendedProperty", RequestParameterType.Query)]
			public virtual Repeatable<string> PrivateExtendedProperty { get; set; }

			/// <summary>Free text search terms to find events that match these terms in any field, except for extended
			/// properties. Optional.</summary>
			// Token: 0x17000191 RID: 401
			// (get) Token: 0x06000359 RID: 857 RVA: 0x000051AD File Offset: 0x000033AD
			// (set) Token: 0x0600035A RID: 858 RVA: 0x000051B5 File Offset: 0x000033B5
			[RequestParameter("q", RequestParameterType.Query)]
			public virtual string Q { get; set; }

			/// <summary>Extended properties constraint specified as propertyName=value. Matches only shared properties.
			/// This parameter might be repeated multiple times to return events that match all given
			/// constraints.</summary>
			// Token: 0x17000192 RID: 402
			// (get) Token: 0x0600035B RID: 859 RVA: 0x000051BE File Offset: 0x000033BE
			// (set) Token: 0x0600035C RID: 860 RVA: 0x000051C6 File Offset: 0x000033C6
			[RequestParameter("sharedExtendedProperty", RequestParameterType.Query)]
			public virtual Repeatable<string> SharedExtendedProperty { get; set; }

			/// <summary>Whether to include deleted events (with status equals "cancelled") in the result. Cancelled
			/// instances of recurring events (but not the underlying recurring event) will still be included if
			/// showDeleted and singleEvents are both False. If showDeleted and singleEvents are both True, only single
			/// instances of deleted events (but not the underlying recurring events) are returned. Optional. The
			/// default is False.</summary>
			// Token: 0x17000193 RID: 403
			// (get) Token: 0x0600035D RID: 861 RVA: 0x000051CF File Offset: 0x000033CF
			// (set) Token: 0x0600035E RID: 862 RVA: 0x000051D7 File Offset: 0x000033D7
			[RequestParameter("showDeleted", RequestParameterType.Query)]
			public virtual bool? ShowDeleted { get; set; }

			/// <summary>Whether to include hidden invitations in the result. Optional. The default is False.</summary>
			// Token: 0x17000194 RID: 404
			// (get) Token: 0x0600035F RID: 863 RVA: 0x000051E0 File Offset: 0x000033E0
			// (set) Token: 0x06000360 RID: 864 RVA: 0x000051E8 File Offset: 0x000033E8
			[RequestParameter("showHiddenInvitations", RequestParameterType.Query)]
			public virtual bool? ShowHiddenInvitations { get; set; }

			/// <summary>Whether to expand recurring events into instances and only return single one-off events and
			/// instances of recurring events, but not the underlying recurring events themselves. Optional. The default
			/// is False.</summary>
			// Token: 0x17000195 RID: 405
			// (get) Token: 0x06000361 RID: 865 RVA: 0x000051F1 File Offset: 0x000033F1
			// (set) Token: 0x06000362 RID: 866 RVA: 0x000051F9 File Offset: 0x000033F9
			[RequestParameter("singleEvents", RequestParameterType.Query)]
			public virtual bool? SingleEvents { get; set; }

			/// <summary>Token obtained from the nextSyncToken field returned on the last page of results from the
			/// previous list request. It makes the result of this list request contain only entries that have changed
			/// since then. All events deleted since the previous list request will always be in the result set and it
			/// is not allowed to set showDeleted to False. There are several query parameters that cannot be specified
			/// together with nextSyncToken to ensure consistency of the client state.
			///
			/// These are: - iCalUID - orderBy - privateExtendedProperty - q - sharedExtendedProperty - timeMin -
			/// timeMax - updatedMin If the syncToken expires, the server will respond with a 410 GONE response code and
			/// the client should clear its storage and perform a full synchronization without any syncToken. Learn more
			/// about incremental synchronization. Optional. The default is to return all entries.</summary>
			// Token: 0x17000196 RID: 406
			// (get) Token: 0x06000363 RID: 867 RVA: 0x00005202 File Offset: 0x00003402
			// (set) Token: 0x06000364 RID: 868 RVA: 0x0000520A File Offset: 0x0000340A
			[RequestParameter("syncToken", RequestParameterType.Query)]
			public virtual string SyncToken { get; set; }

			/// <summary>Upper bound (exclusive) for an event's start time to filter by. Optional. The default is not to
			/// filter by start time. Must be an RFC3339 timestamp with mandatory time zone offset, e.g.,
			/// 2011-06-03T10:00:00-07:00, 2011-06-03T10:00:00Z. Milliseconds may be provided but will be
			/// ignored.</summary>
			// Token: 0x17000197 RID: 407
			// (get) Token: 0x06000365 RID: 869 RVA: 0x00005213 File Offset: 0x00003413
			// (set) Token: 0x06000366 RID: 870 RVA: 0x0000521B File Offset: 0x0000341B
			[RequestParameter("timeMax", RequestParameterType.Query)]
			public virtual DateTime? TimeMax { get; set; }

			/// <summary>Lower bound (inclusive) for an event's end time to filter by. Optional. The default is not to
			/// filter by end time. Must be an RFC3339 timestamp with mandatory time zone offset, e.g.,
			/// 2011-06-03T10:00:00-07:00, 2011-06-03T10:00:00Z. Milliseconds may be provided but will be
			/// ignored.</summary>
			// Token: 0x17000198 RID: 408
			// (get) Token: 0x06000367 RID: 871 RVA: 0x00005224 File Offset: 0x00003424
			// (set) Token: 0x06000368 RID: 872 RVA: 0x0000522C File Offset: 0x0000342C
			[RequestParameter("timeMin", RequestParameterType.Query)]
			public virtual DateTime? TimeMin { get; set; }

			/// <summary>Time zone used in the response. Optional. The default is the time zone of the
			/// calendar.</summary>
			// Token: 0x17000199 RID: 409
			// (get) Token: 0x06000369 RID: 873 RVA: 0x00005235 File Offset: 0x00003435
			// (set) Token: 0x0600036A RID: 874 RVA: 0x0000523D File Offset: 0x0000343D
			[RequestParameter("timeZone", RequestParameterType.Query)]
			public virtual string TimeZone { get; set; }

			/// <summary>Lower bound for an event's last modification time (as a RFC3339 timestamp) to filter by. When
			/// specified, entries deleted since this time will always be included regardless of showDeleted. Optional.
			/// The default is not to filter by last modification time.</summary>
			// Token: 0x1700019A RID: 410
			// (get) Token: 0x0600036B RID: 875 RVA: 0x00005246 File Offset: 0x00003446
			// (set) Token: 0x0600036C RID: 876 RVA: 0x0000524E File Offset: 0x0000344E
			[RequestParameter("updatedMin", RequestParameterType.Query)]
			public virtual DateTime? UpdatedMin { get; set; }

			/// <summary>Gets the method name.</summary>
			// Token: 0x1700019B RID: 411
			// (get) Token: 0x0600036D RID: 877 RVA: 0x00003772 File Offset: 0x00001972
			public override string MethodName
			{
				get
				{
					return "list";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x1700019C RID: 412
			// (get) Token: 0x0600036E RID: 878 RVA: 0x000035BD File Offset: 0x000017BD
			public override string HttpMethod
			{
				get
				{
					return "GET";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x1700019D RID: 413
			// (get) Token: 0x0600036F RID: 879 RVA: 0x00004C39 File Offset: 0x00002E39
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}/events";
				}
			}

			/// <summary>Initializes List parameter list.</summary>
			// Token: 0x06000370 RID: 880 RVA: 0x00005258 File Offset: 0x00003458
			protected override void InitParameters()
			{
				base.InitParameters();
				base.RequestParameters.Add("calendarId", new Parameter
				{
					Name = "calendarId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("alwaysIncludeEmail", new Parameter
				{
					Name = "alwaysIncludeEmail",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("iCalUID", new Parameter
				{
					Name = "iCalUID",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("maxAttendees", new Parameter
				{
					Name = "maxAttendees",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("maxResults", new Parameter
				{
					Name = "maxResults",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = "250",
					Pattern = null
				});
				base.RequestParameters.Add("orderBy", new Parameter
				{
					Name = "orderBy",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("pageToken", new Parameter
				{
					Name = "pageToken",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("privateExtendedProperty", new Parameter
				{
					Name = "privateExtendedProperty",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("q", new Parameter
				{
					Name = "q",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("sharedExtendedProperty", new Parameter
				{
					Name = "sharedExtendedProperty",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("showDeleted", new Parameter
				{
					Name = "showDeleted",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("showHiddenInvitations", new Parameter
				{
					Name = "showHiddenInvitations",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("singleEvents", new Parameter
				{
					Name = "singleEvents",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("syncToken", new Parameter
				{
					Name = "syncToken",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("timeMax", new Parameter
				{
					Name = "timeMax",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("timeMin", new Parameter
				{
					Name = "timeMin",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("timeZone", new Parameter
				{
					Name = "timeZone",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("updatedMin", new Parameter
				{
					Name = "updatedMin",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
			}

			/// <summary>The order of the events returned in the result. Optional. The default is an unspecified, stable
			/// order.</summary>
			// Token: 0x0200005B RID: 91
			public enum OrderByEnum
			{
				/// <summary>Order by the start date/time (ascending). This is only available when querying single
				/// events (i.e. the parameter singleEvents is True)</summary>
				// Token: 0x040001A4 RID: 420
				[StringValue("startTime")]
				StartTime,
				/// <summary>Order by last modification time (ascending).</summary>
				// Token: 0x040001A5 RID: 421
				[StringValue("updated")]
				Updated
			}
		}

		/// <summary>Moves an event to another calendar, i.e. changes an event's organizer.</summary>
		// Token: 0x02000048 RID: 72
		public class MoveRequest : CalendarBaseServiceRequest<Event>
		{
			/// <summary>Constructs a new Move request.</summary>
			// Token: 0x06000371 RID: 881 RVA: 0x000056EF File Offset: 0x000038EF
			public MoveRequest(IClientService service, string calendarId, string eventId, string destination)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.EventId = eventId;
				this.Destination = destination;
				this.InitParameters();
			}

			/// <summary>Calendar identifier of the source calendar where the event currently is on.</summary>
			// Token: 0x1700019E RID: 414
			// (get) Token: 0x06000372 RID: 882 RVA: 0x00005714 File Offset: 0x00003914
			// (set) Token: 0x06000373 RID: 883 RVA: 0x0000571C File Offset: 0x0000391C
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Event identifier.</summary>
			// Token: 0x1700019F RID: 415
			// (get) Token: 0x06000374 RID: 884 RVA: 0x00005725 File Offset: 0x00003925
			// (set) Token: 0x06000375 RID: 885 RVA: 0x0000572D File Offset: 0x0000392D
			[RequestParameter("eventId", RequestParameterType.Path)]
			public virtual string EventId { get; private set; }

			/// <summary>Calendar identifier of the target calendar where the event is to be moved to.</summary>
			// Token: 0x170001A0 RID: 416
			// (get) Token: 0x06000376 RID: 886 RVA: 0x00005736 File Offset: 0x00003936
			// (set) Token: 0x06000377 RID: 887 RVA: 0x0000573E File Offset: 0x0000393E
			[RequestParameter("destination", RequestParameterType.Query)]
			public virtual string Destination { get; private set; }

			/// <summary>Whether to send notifications about the change of the event's organizer. Optional. The default
			/// is False.</summary>
			// Token: 0x170001A1 RID: 417
			// (get) Token: 0x06000378 RID: 888 RVA: 0x00005747 File Offset: 0x00003947
			// (set) Token: 0x06000379 RID: 889 RVA: 0x0000574F File Offset: 0x0000394F
			[RequestParameter("sendNotifications", RequestParameterType.Query)]
			public virtual bool? SendNotifications { get; set; }

			/// <summary>Gets the method name.</summary>
			// Token: 0x170001A2 RID: 418
			// (get) Token: 0x0600037A RID: 890 RVA: 0x00005758 File Offset: 0x00003958
			public override string MethodName
			{
				get
				{
					return "move";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x170001A3 RID: 419
			// (get) Token: 0x0600037B RID: 891 RVA: 0x000036A5 File Offset: 0x000018A5
			public override string HttpMethod
			{
				get
				{
					return "POST";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x170001A4 RID: 420
			// (get) Token: 0x0600037C RID: 892 RVA: 0x0000575F File Offset: 0x0000395F
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}/events/{eventId}/move";
				}
			}

			/// <summary>Initializes Move parameter list.</summary>
			// Token: 0x0600037D RID: 893 RVA: 0x00005768 File Offset: 0x00003968
			protected override void InitParameters()
			{
				base.InitParameters();
				base.RequestParameters.Add("calendarId", new Parameter
				{
					Name = "calendarId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("eventId", new Parameter
				{
					Name = "eventId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("destination", new Parameter
				{
					Name = "destination",
					IsRequired = true,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("sendNotifications", new Parameter
				{
					Name = "sendNotifications",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
			}
		}

		/// <summary>Updates an event. This method supports patch semantics.</summary>
		// Token: 0x02000049 RID: 73
		public class PatchRequest : CalendarBaseServiceRequest<Event>
		{
			/// <summary>Constructs a new Patch request.</summary>
			// Token: 0x0600037E RID: 894 RVA: 0x0000587B File Offset: 0x00003A7B
			public PatchRequest(IClientService service, Event body, string calendarId, string eventId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.EventId = eventId;
				this.Body = body;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x170001A5 RID: 421
			// (get) Token: 0x0600037F RID: 895 RVA: 0x000058A0 File Offset: 0x00003AA0
			// (set) Token: 0x06000380 RID: 896 RVA: 0x000058A8 File Offset: 0x00003AA8
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Event identifier.</summary>
			// Token: 0x170001A6 RID: 422
			// (get) Token: 0x06000381 RID: 897 RVA: 0x000058B1 File Offset: 0x00003AB1
			// (set) Token: 0x06000382 RID: 898 RVA: 0x000058B9 File Offset: 0x00003AB9
			[RequestParameter("eventId", RequestParameterType.Path)]
			public virtual string EventId { get; private set; }

			/// <summary>Whether to always include a value in the email field for the organizer, creator and attendees,
			/// even if no real email is available (i.e. a generated, non-working value will be provided). The use of
			/// this option is discouraged and should only be used by clients which cannot handle the absence of an
			/// email address value in the mentioned places. Optional. The default is False.</summary>
			// Token: 0x170001A7 RID: 423
			// (get) Token: 0x06000383 RID: 899 RVA: 0x000058C2 File Offset: 0x00003AC2
			// (set) Token: 0x06000384 RID: 900 RVA: 0x000058CA File Offset: 0x00003ACA
			[RequestParameter("alwaysIncludeEmail", RequestParameterType.Query)]
			public virtual bool? AlwaysIncludeEmail { get; set; }

			/// <summary>The maximum number of attendees to include in the response. If there are more than the
			/// specified number of attendees, only the participant is returned. Optional.</summary>
			/// [minimum: 1]
			// Token: 0x170001A8 RID: 424
			// (get) Token: 0x06000385 RID: 901 RVA: 0x000058D3 File Offset: 0x00003AD3
			// (set) Token: 0x06000386 RID: 902 RVA: 0x000058DB File Offset: 0x00003ADB
			[RequestParameter("maxAttendees", RequestParameterType.Query)]
			public virtual int? MaxAttendees { get; set; }

			/// <summary>Whether to send notifications about the event update (e.g. attendee's responses, title changes,
			/// etc.). Optional. The default is False.</summary>
			// Token: 0x170001A9 RID: 425
			// (get) Token: 0x06000387 RID: 903 RVA: 0x000058E4 File Offset: 0x00003AE4
			// (set) Token: 0x06000388 RID: 904 RVA: 0x000058EC File Offset: 0x00003AEC
			[RequestParameter("sendNotifications", RequestParameterType.Query)]
			public virtual bool? SendNotifications { get; set; }

			/// <summary>Whether API client performing operation supports event attachments. Optional. The default is
			/// False.</summary>
			// Token: 0x170001AA RID: 426
			// (get) Token: 0x06000389 RID: 905 RVA: 0x000058F5 File Offset: 0x00003AF5
			// (set) Token: 0x0600038A RID: 906 RVA: 0x000058FD File Offset: 0x00003AFD
			[RequestParameter("supportsAttachments", RequestParameterType.Query)]
			public virtual bool? SupportsAttachments { get; set; }

			/// <summary>Gets or sets the body of this request.</summary>
			// Token: 0x170001AB RID: 427
			// (get) Token: 0x0600038B RID: 907 RVA: 0x00005906 File Offset: 0x00003B06
			// (set) Token: 0x0600038C RID: 908 RVA: 0x0000590E File Offset: 0x00003B0E
			private Event Body { get; set; }

			/// <summary>Returns the body of the request.</summary>
			// Token: 0x0600038D RID: 909 RVA: 0x00005917 File Offset: 0x00003B17
			protected override object GetBody()
			{
				return this.Body;
			}

			/// <summary>Gets the method name.</summary>
			// Token: 0x170001AC RID: 428
			// (get) Token: 0x0600038E RID: 910 RVA: 0x0000392F File Offset: 0x00001B2F
			public override string MethodName
			{
				get
				{
					return "patch";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x170001AD RID: 429
			// (get) Token: 0x0600038F RID: 911 RVA: 0x00003936 File Offset: 0x00001B36
			public override string HttpMethod
			{
				get
				{
					return "PATCH";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x170001AE RID: 430
			// (get) Token: 0x06000390 RID: 912 RVA: 0x0000481E File Offset: 0x00002A1E
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}/events/{eventId}";
				}
			}

			/// <summary>Initializes Patch parameter list.</summary>
			// Token: 0x06000391 RID: 913 RVA: 0x00005920 File Offset: 0x00003B20
			protected override void InitParameters()
			{
				base.InitParameters();
				base.RequestParameters.Add("calendarId", new Parameter
				{
					Name = "calendarId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("eventId", new Parameter
				{
					Name = "eventId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("alwaysIncludeEmail", new Parameter
				{
					Name = "alwaysIncludeEmail",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("maxAttendees", new Parameter
				{
					Name = "maxAttendees",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("sendNotifications", new Parameter
				{
					Name = "sendNotifications",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("supportsAttachments", new Parameter
				{
					Name = "supportsAttachments",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
			}
		}

		/// <summary>Creates an event based on a simple text string.</summary>
		// Token: 0x0200004A RID: 74
		public class QuickAddRequest : CalendarBaseServiceRequest<Event>
		{
			/// <summary>Constructs a new QuickAdd request.</summary>
			// Token: 0x06000392 RID: 914 RVA: 0x00005AB3 File Offset: 0x00003CB3
			public QuickAddRequest(IClientService service, string calendarId, string text)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.Text = text;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x170001AF RID: 431
			// (get) Token: 0x06000393 RID: 915 RVA: 0x00005AD0 File Offset: 0x00003CD0
			// (set) Token: 0x06000394 RID: 916 RVA: 0x00005AD8 File Offset: 0x00003CD8
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>The text describing the event to be created.</summary>
			// Token: 0x170001B0 RID: 432
			// (get) Token: 0x06000395 RID: 917 RVA: 0x00005AE1 File Offset: 0x00003CE1
			// (set) Token: 0x06000396 RID: 918 RVA: 0x00005AE9 File Offset: 0x00003CE9
			[RequestParameter("text", RequestParameterType.Query)]
			public virtual string Text { get; private set; }

			/// <summary>Whether to send notifications about the creation of the event. Optional. The default is
			/// False.</summary>
			// Token: 0x170001B1 RID: 433
			// (get) Token: 0x06000397 RID: 919 RVA: 0x00005AF2 File Offset: 0x00003CF2
			// (set) Token: 0x06000398 RID: 920 RVA: 0x00005AFA File Offset: 0x00003CFA
			[RequestParameter("sendNotifications", RequestParameterType.Query)]
			public virtual bool? SendNotifications { get; set; }

			/// <summary>Gets the method name.</summary>
			// Token: 0x170001B2 RID: 434
			// (get) Token: 0x06000399 RID: 921 RVA: 0x00005B03 File Offset: 0x00003D03
			public override string MethodName
			{
				get
				{
					return "quickAdd";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x170001B3 RID: 435
			// (get) Token: 0x0600039A RID: 922 RVA: 0x000036A5 File Offset: 0x000018A5
			public override string HttpMethod
			{
				get
				{
					return "POST";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x170001B4 RID: 436
			// (get) Token: 0x0600039B RID: 923 RVA: 0x00005B0A File Offset: 0x00003D0A
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}/events/quickAdd";
				}
			}

			/// <summary>Initializes QuickAdd parameter list.</summary>
			// Token: 0x0600039C RID: 924 RVA: 0x00005B14 File Offset: 0x00003D14
			protected override void InitParameters()
			{
				base.InitParameters();
				base.RequestParameters.Add("calendarId", new Parameter
				{
					Name = "calendarId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("text", new Parameter
				{
					Name = "text",
					IsRequired = true,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("sendNotifications", new Parameter
				{
					Name = "sendNotifications",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
			}
		}

		/// <summary>Updates an event.</summary>
		// Token: 0x0200004B RID: 75
		public class UpdateRequest : CalendarBaseServiceRequest<Event>
		{
			/// <summary>Constructs a new Update request.</summary>
			// Token: 0x0600039D RID: 925 RVA: 0x00005BE7 File Offset: 0x00003DE7
			public UpdateRequest(IClientService service, Event body, string calendarId, string eventId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.EventId = eventId;
				this.Body = body;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x170001B5 RID: 437
			// (get) Token: 0x0600039E RID: 926 RVA: 0x00005C0C File Offset: 0x00003E0C
			// (set) Token: 0x0600039F RID: 927 RVA: 0x00005C14 File Offset: 0x00003E14
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Event identifier.</summary>
			// Token: 0x170001B6 RID: 438
			// (get) Token: 0x060003A0 RID: 928 RVA: 0x00005C1D File Offset: 0x00003E1D
			// (set) Token: 0x060003A1 RID: 929 RVA: 0x00005C25 File Offset: 0x00003E25
			[RequestParameter("eventId", RequestParameterType.Path)]
			public virtual string EventId { get; private set; }

			/// <summary>Whether to always include a value in the email field for the organizer, creator and attendees,
			/// even if no real email is available (i.e. a generated, non-working value will be provided). The use of
			/// this option is discouraged and should only be used by clients which cannot handle the absence of an
			/// email address value in the mentioned places. Optional. The default is False.</summary>
			// Token: 0x170001B7 RID: 439
			// (get) Token: 0x060003A2 RID: 930 RVA: 0x00005C2E File Offset: 0x00003E2E
			// (set) Token: 0x060003A3 RID: 931 RVA: 0x00005C36 File Offset: 0x00003E36
			[RequestParameter("alwaysIncludeEmail", RequestParameterType.Query)]
			public virtual bool? AlwaysIncludeEmail { get; set; }

			/// <summary>The maximum number of attendees to include in the response. If there are more than the
			/// specified number of attendees, only the participant is returned. Optional.</summary>
			/// [minimum: 1]
			// Token: 0x170001B8 RID: 440
			// (get) Token: 0x060003A4 RID: 932 RVA: 0x00005C3F File Offset: 0x00003E3F
			// (set) Token: 0x060003A5 RID: 933 RVA: 0x00005C47 File Offset: 0x00003E47
			[RequestParameter("maxAttendees", RequestParameterType.Query)]
			public virtual int? MaxAttendees { get; set; }

			/// <summary>Whether to send notifications about the event update (e.g. attendee's responses, title changes,
			/// etc.). Optional. The default is False.</summary>
			// Token: 0x170001B9 RID: 441
			// (get) Token: 0x060003A6 RID: 934 RVA: 0x00005C50 File Offset: 0x00003E50
			// (set) Token: 0x060003A7 RID: 935 RVA: 0x00005C58 File Offset: 0x00003E58
			[RequestParameter("sendNotifications", RequestParameterType.Query)]
			public virtual bool? SendNotifications { get; set; }

			/// <summary>Whether API client performing operation supports event attachments. Optional. The default is
			/// False.</summary>
			// Token: 0x170001BA RID: 442
			// (get) Token: 0x060003A8 RID: 936 RVA: 0x00005C61 File Offset: 0x00003E61
			// (set) Token: 0x060003A9 RID: 937 RVA: 0x00005C69 File Offset: 0x00003E69
			[RequestParameter("supportsAttachments", RequestParameterType.Query)]
			public virtual bool? SupportsAttachments { get; set; }

			/// <summary>Gets or sets the body of this request.</summary>
			// Token: 0x170001BB RID: 443
			// (get) Token: 0x060003AA RID: 938 RVA: 0x00005C72 File Offset: 0x00003E72
			// (set) Token: 0x060003AB RID: 939 RVA: 0x00005C7A File Offset: 0x00003E7A
			private Event Body { get; set; }

			/// <summary>Returns the body of the request.</summary>
			// Token: 0x060003AC RID: 940 RVA: 0x00005C83 File Offset: 0x00003E83
			protected override object GetBody()
			{
				return this.Body;
			}

			/// <summary>Gets the method name.</summary>
			// Token: 0x170001BC RID: 444
			// (get) Token: 0x060003AD RID: 941 RVA: 0x00003A33 File Offset: 0x00001C33
			public override string MethodName
			{
				get
				{
					return "update";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x170001BD RID: 445
			// (get) Token: 0x060003AE RID: 942 RVA: 0x00003A3A File Offset: 0x00001C3A
			public override string HttpMethod
			{
				get
				{
					return "PUT";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x170001BE RID: 446
			// (get) Token: 0x060003AF RID: 943 RVA: 0x0000481E File Offset: 0x00002A1E
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}/events/{eventId}";
				}
			}

			/// <summary>Initializes Update parameter list.</summary>
			// Token: 0x060003B0 RID: 944 RVA: 0x00005C8C File Offset: 0x00003E8C
			protected override void InitParameters()
			{
				base.InitParameters();
				base.RequestParameters.Add("calendarId", new Parameter
				{
					Name = "calendarId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("eventId", new Parameter
				{
					Name = "eventId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("alwaysIncludeEmail", new Parameter
				{
					Name = "alwaysIncludeEmail",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("maxAttendees", new Parameter
				{
					Name = "maxAttendees",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("sendNotifications", new Parameter
				{
					Name = "sendNotifications",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("supportsAttachments", new Parameter
				{
					Name = "supportsAttachments",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
			}
		}

		/// <summary>Watch for changes to Events resources.</summary>
		// Token: 0x0200004C RID: 76
		public class WatchRequest : CalendarBaseServiceRequest<Channel>
		{
			/// <summary>Constructs a new Watch request.</summary>
			// Token: 0x060003B1 RID: 945 RVA: 0x00005E1F File Offset: 0x0000401F
			public WatchRequest(IClientService service, Channel body, string calendarId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.Body = body;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x170001BF RID: 447
			// (get) Token: 0x060003B2 RID: 946 RVA: 0x00005E3C File Offset: 0x0000403C
			// (set) Token: 0x060003B3 RID: 947 RVA: 0x00005E44 File Offset: 0x00004044
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Whether to always include a value in the email field for the organizer, creator and attendees,
			/// even if no real email is available (i.e. a generated, non-working value will be provided). The use of
			/// this option is discouraged and should only be used by clients which cannot handle the absence of an
			/// email address value in the mentioned places. Optional. The default is False.</summary>
			// Token: 0x170001C0 RID: 448
			// (get) Token: 0x060003B4 RID: 948 RVA: 0x00005E4D File Offset: 0x0000404D
			// (set) Token: 0x060003B5 RID: 949 RVA: 0x00005E55 File Offset: 0x00004055
			[RequestParameter("alwaysIncludeEmail", RequestParameterType.Query)]
			public virtual bool? AlwaysIncludeEmail { get; set; }

			/// <summary>Specifies event ID in the iCalendar format to be included in the response. Optional.</summary>
			// Token: 0x170001C1 RID: 449
			// (get) Token: 0x060003B6 RID: 950 RVA: 0x00005E5E File Offset: 0x0000405E
			// (set) Token: 0x060003B7 RID: 951 RVA: 0x00005E66 File Offset: 0x00004066
			[RequestParameter("iCalUID", RequestParameterType.Query)]
			public virtual string ICalUID { get; set; }

			/// <summary>The maximum number of attendees to include in the response. If there are more than the
			/// specified number of attendees, only the participant is returned. Optional.</summary>
			/// [minimum: 1]
			// Token: 0x170001C2 RID: 450
			// (get) Token: 0x060003B8 RID: 952 RVA: 0x00005E6F File Offset: 0x0000406F
			// (set) Token: 0x060003B9 RID: 953 RVA: 0x00005E77 File Offset: 0x00004077
			[RequestParameter("maxAttendees", RequestParameterType.Query)]
			public virtual int? MaxAttendees { get; set; }

			/// <summary>Maximum number of events returned on one result page. By default the value is 250 events. The
			/// page size can never be larger than 2500 events. Optional.</summary>
			/// [default: 250]
			/// [minimum: 1]
			// Token: 0x170001C3 RID: 451
			// (get) Token: 0x060003BA RID: 954 RVA: 0x00005E80 File Offset: 0x00004080
			// (set) Token: 0x060003BB RID: 955 RVA: 0x00005E88 File Offset: 0x00004088
			[RequestParameter("maxResults", RequestParameterType.Query)]
			public virtual int? MaxResults { get; set; }

			/// <summary>The order of the events returned in the result. Optional. The default is an unspecified, stable
			/// order.</summary>
			// Token: 0x170001C4 RID: 452
			// (get) Token: 0x060003BC RID: 956 RVA: 0x00005E91 File Offset: 0x00004091
			// (set) Token: 0x060003BD RID: 957 RVA: 0x00005E99 File Offset: 0x00004099
			[RequestParameter("orderBy", RequestParameterType.Query)]
			public virtual EventsResource.WatchRequest.OrderByEnum? OrderBy { get; set; }

			/// <summary>Token specifying which result page to return. Optional.</summary>
			// Token: 0x170001C5 RID: 453
			// (get) Token: 0x060003BE RID: 958 RVA: 0x00005EA2 File Offset: 0x000040A2
			// (set) Token: 0x060003BF RID: 959 RVA: 0x00005EAA File Offset: 0x000040AA
			[RequestParameter("pageToken", RequestParameterType.Query)]
			public virtual string PageToken { get; set; }

			/// <summary>Extended properties constraint specified as propertyName=value. Matches only private
			/// properties. This parameter might be repeated multiple times to return events that match all given
			/// constraints.</summary>
			// Token: 0x170001C6 RID: 454
			// (get) Token: 0x060003C0 RID: 960 RVA: 0x00005EB3 File Offset: 0x000040B3
			// (set) Token: 0x060003C1 RID: 961 RVA: 0x00005EBB File Offset: 0x000040BB
			[RequestParameter("privateExtendedProperty", RequestParameterType.Query)]
			public virtual Repeatable<string> PrivateExtendedProperty { get; set; }

			/// <summary>Free text search terms to find events that match these terms in any field, except for extended
			/// properties. Optional.</summary>
			// Token: 0x170001C7 RID: 455
			// (get) Token: 0x060003C2 RID: 962 RVA: 0x00005EC4 File Offset: 0x000040C4
			// (set) Token: 0x060003C3 RID: 963 RVA: 0x00005ECC File Offset: 0x000040CC
			[RequestParameter("q", RequestParameterType.Query)]
			public virtual string Q { get; set; }

			/// <summary>Extended properties constraint specified as propertyName=value. Matches only shared properties.
			/// This parameter might be repeated multiple times to return events that match all given
			/// constraints.</summary>
			// Token: 0x170001C8 RID: 456
			// (get) Token: 0x060003C4 RID: 964 RVA: 0x00005ED5 File Offset: 0x000040D5
			// (set) Token: 0x060003C5 RID: 965 RVA: 0x00005EDD File Offset: 0x000040DD
			[RequestParameter("sharedExtendedProperty", RequestParameterType.Query)]
			public virtual Repeatable<string> SharedExtendedProperty { get; set; }

			/// <summary>Whether to include deleted events (with status equals "cancelled") in the result. Cancelled
			/// instances of recurring events (but not the underlying recurring event) will still be included if
			/// showDeleted and singleEvents are both False. If showDeleted and singleEvents are both True, only single
			/// instances of deleted events (but not the underlying recurring events) are returned. Optional. The
			/// default is False.</summary>
			// Token: 0x170001C9 RID: 457
			// (get) Token: 0x060003C6 RID: 966 RVA: 0x00005EE6 File Offset: 0x000040E6
			// (set) Token: 0x060003C7 RID: 967 RVA: 0x00005EEE File Offset: 0x000040EE
			[RequestParameter("showDeleted", RequestParameterType.Query)]
			public virtual bool? ShowDeleted { get; set; }

			/// <summary>Whether to include hidden invitations in the result. Optional. The default is False.</summary>
			// Token: 0x170001CA RID: 458
			// (get) Token: 0x060003C8 RID: 968 RVA: 0x00005EF7 File Offset: 0x000040F7
			// (set) Token: 0x060003C9 RID: 969 RVA: 0x00005EFF File Offset: 0x000040FF
			[RequestParameter("showHiddenInvitations", RequestParameterType.Query)]
			public virtual bool? ShowHiddenInvitations { get; set; }

			/// <summary>Whether to expand recurring events into instances and only return single one-off events and
			/// instances of recurring events, but not the underlying recurring events themselves. Optional. The default
			/// is False.</summary>
			// Token: 0x170001CB RID: 459
			// (get) Token: 0x060003CA RID: 970 RVA: 0x00005F08 File Offset: 0x00004108
			// (set) Token: 0x060003CB RID: 971 RVA: 0x00005F10 File Offset: 0x00004110
			[RequestParameter("singleEvents", RequestParameterType.Query)]
			public virtual bool? SingleEvents { get; set; }

			/// <summary>Token obtained from the nextSyncToken field returned on the last page of results from the
			/// previous list request. It makes the result of this list request contain only entries that have changed
			/// since then. All events deleted since the previous list request will always be in the result set and it
			/// is not allowed to set showDeleted to False. There are several query parameters that cannot be specified
			/// together with nextSyncToken to ensure consistency of the client state.
			///
			/// These are: - iCalUID - orderBy - privateExtendedProperty - q - sharedExtendedProperty - timeMin -
			/// timeMax - updatedMin If the syncToken expires, the server will respond with a 410 GONE response code and
			/// the client should clear its storage and perform a full synchronization without any syncToken. Learn more
			/// about incremental synchronization. Optional. The default is to return all entries.</summary>
			// Token: 0x170001CC RID: 460
			// (get) Token: 0x060003CC RID: 972 RVA: 0x00005F19 File Offset: 0x00004119
			// (set) Token: 0x060003CD RID: 973 RVA: 0x00005F21 File Offset: 0x00004121
			[RequestParameter("syncToken", RequestParameterType.Query)]
			public virtual string SyncToken { get; set; }

			/// <summary>Upper bound (exclusive) for an event's start time to filter by. Optional. The default is not to
			/// filter by start time. Must be an RFC3339 timestamp with mandatory time zone offset, e.g.,
			/// 2011-06-03T10:00:00-07:00, 2011-06-03T10:00:00Z. Milliseconds may be provided but will be
			/// ignored.</summary>
			// Token: 0x170001CD RID: 461
			// (get) Token: 0x060003CE RID: 974 RVA: 0x00005F2A File Offset: 0x0000412A
			// (set) Token: 0x060003CF RID: 975 RVA: 0x00005F32 File Offset: 0x00004132
			[RequestParameter("timeMax", RequestParameterType.Query)]
			public virtual DateTime? TimeMax { get; set; }

			/// <summary>Lower bound (inclusive) for an event's end time to filter by. Optional. The default is not to
			/// filter by end time. Must be an RFC3339 timestamp with mandatory time zone offset, e.g.,
			/// 2011-06-03T10:00:00-07:00, 2011-06-03T10:00:00Z. Milliseconds may be provided but will be
			/// ignored.</summary>
			// Token: 0x170001CE RID: 462
			// (get) Token: 0x060003D0 RID: 976 RVA: 0x00005F3B File Offset: 0x0000413B
			// (set) Token: 0x060003D1 RID: 977 RVA: 0x00005F43 File Offset: 0x00004143
			[RequestParameter("timeMin", RequestParameterType.Query)]
			public virtual DateTime? TimeMin { get; set; }

			/// <summary>Time zone used in the response. Optional. The default is the time zone of the
			/// calendar.</summary>
			// Token: 0x170001CF RID: 463
			// (get) Token: 0x060003D2 RID: 978 RVA: 0x00005F4C File Offset: 0x0000414C
			// (set) Token: 0x060003D3 RID: 979 RVA: 0x00005F54 File Offset: 0x00004154
			[RequestParameter("timeZone", RequestParameterType.Query)]
			public virtual string TimeZone { get; set; }

			/// <summary>Lower bound for an event's last modification time (as a RFC3339 timestamp) to filter by. When
			/// specified, entries deleted since this time will always be included regardless of showDeleted. Optional.
			/// The default is not to filter by last modification time.</summary>
			// Token: 0x170001D0 RID: 464
			// (get) Token: 0x060003D4 RID: 980 RVA: 0x00005F5D File Offset: 0x0000415D
			// (set) Token: 0x060003D5 RID: 981 RVA: 0x00005F65 File Offset: 0x00004165
			[RequestParameter("updatedMin", RequestParameterType.Query)]
			public virtual DateTime? UpdatedMin { get; set; }

			/// <summary>Gets or sets the body of this request.</summary>
			// Token: 0x170001D1 RID: 465
			// (get) Token: 0x060003D6 RID: 982 RVA: 0x00005F6E File Offset: 0x0000416E
			// (set) Token: 0x060003D7 RID: 983 RVA: 0x00005F76 File Offset: 0x00004176
			private Channel Body { get; set; }

			/// <summary>Returns the body of the request.</summary>
			// Token: 0x060003D8 RID: 984 RVA: 0x00005F7F File Offset: 0x0000417F
			protected override object GetBody()
			{
				return this.Body;
			}

			/// <summary>Gets the method name.</summary>
			// Token: 0x170001D2 RID: 466
			// (get) Token: 0x060003D9 RID: 985 RVA: 0x00003B62 File Offset: 0x00001D62
			public override string MethodName
			{
				get
				{
					return "watch";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x170001D3 RID: 467
			// (get) Token: 0x060003DA RID: 986 RVA: 0x000036A5 File Offset: 0x000018A5
			public override string HttpMethod
			{
				get
				{
					return "POST";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x170001D4 RID: 468
			// (get) Token: 0x060003DB RID: 987 RVA: 0x00005F87 File Offset: 0x00004187
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}/events/watch";
				}
			}

			/// <summary>Initializes Watch parameter list.</summary>
			// Token: 0x060003DC RID: 988 RVA: 0x00005F90 File Offset: 0x00004190
			protected override void InitParameters()
			{
				base.InitParameters();
				base.RequestParameters.Add("calendarId", new Parameter
				{
					Name = "calendarId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("alwaysIncludeEmail", new Parameter
				{
					Name = "alwaysIncludeEmail",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("iCalUID", new Parameter
				{
					Name = "iCalUID",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("maxAttendees", new Parameter
				{
					Name = "maxAttendees",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("maxResults", new Parameter
				{
					Name = "maxResults",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = "250",
					Pattern = null
				});
				base.RequestParameters.Add("orderBy", new Parameter
				{
					Name = "orderBy",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("pageToken", new Parameter
				{
					Name = "pageToken",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("privateExtendedProperty", new Parameter
				{
					Name = "privateExtendedProperty",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("q", new Parameter
				{
					Name = "q",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("sharedExtendedProperty", new Parameter
				{
					Name = "sharedExtendedProperty",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("showDeleted", new Parameter
				{
					Name = "showDeleted",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("showHiddenInvitations", new Parameter
				{
					Name = "showHiddenInvitations",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("singleEvents", new Parameter
				{
					Name = "singleEvents",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("syncToken", new Parameter
				{
					Name = "syncToken",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("timeMax", new Parameter
				{
					Name = "timeMax",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("timeMin", new Parameter
				{
					Name = "timeMin",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("timeZone", new Parameter
				{
					Name = "timeZone",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
				base.RequestParameters.Add("updatedMin", new Parameter
				{
					Name = "updatedMin",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
			}

			/// <summary>The order of the events returned in the result. Optional. The default is an unspecified, stable
			/// order.</summary>
			// Token: 0x0200005C RID: 92
			public enum OrderByEnum
			{
				/// <summary>Order by the start date/time (ascending). This is only available when querying single
				/// events (i.e. the parameter singleEvents is True)</summary>
				// Token: 0x040001A7 RID: 423
				[StringValue("startTime")]
				StartTime,
				/// <summary>Order by last modification time (ascending).</summary>
				// Token: 0x040001A8 RID: 424
				[StringValue("updated")]
				Updated
			}
		}
	}
}
