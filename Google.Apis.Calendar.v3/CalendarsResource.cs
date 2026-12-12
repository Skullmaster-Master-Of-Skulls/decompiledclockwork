using System;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Discovery;
using Google.Apis.Services;
using Google.Apis.Util;

namespace Google.Apis.Calendar.v3
{
	/// <summary>The "calendars" collection of methods.</summary>
	// Token: 0x02000006 RID: 6
	public class CalendarsResource
	{
		/// <summary>Constructs a new resource.</summary>
		// Token: 0x06000032 RID: 50 RVA: 0x0000248A File Offset: 0x0000068A
		public CalendarsResource(IClientService service)
		{
			this.service = service;
		}

		/// <summary>Clears a primary calendar. This operation deletes all events associated with the primary calendar
		/// of an account.</summary>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		// Token: 0x06000033 RID: 51 RVA: 0x00002499 File Offset: 0x00000699
		public virtual CalendarsResource.ClearRequest Clear(string calendarId)
		{
			return new CalendarsResource.ClearRequest(this.service, calendarId);
		}

		/// <summary>Deletes a secondary calendar. Use calendars.clear for clearing all events on primary
		/// calendars.</summary>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		// Token: 0x06000034 RID: 52 RVA: 0x000024A7 File Offset: 0x000006A7
		public virtual CalendarsResource.DeleteRequest Delete(string calendarId)
		{
			return new CalendarsResource.DeleteRequest(this.service, calendarId);
		}

		/// <summary>Returns metadata for a calendar.</summary>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		// Token: 0x06000035 RID: 53 RVA: 0x000024B5 File Offset: 0x000006B5
		public virtual CalendarsResource.GetRequest Get(string calendarId)
		{
			return new CalendarsResource.GetRequest(this.service, calendarId);
		}

		/// <summary>Creates a secondary calendar.</summary>
		/// <param name="body">The body of the request.</param>
		// Token: 0x06000036 RID: 54 RVA: 0x000024C3 File Offset: 0x000006C3
		public virtual CalendarsResource.InsertRequest Insert(Calendar body)
		{
			return new CalendarsResource.InsertRequest(this.service, body);
		}

		/// <summary>Updates metadata for a calendar. This method supports patch semantics.</summary>
		/// <param name="body">The body of the request.</param>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		// Token: 0x06000037 RID: 55 RVA: 0x000024D1 File Offset: 0x000006D1
		public virtual CalendarsResource.PatchRequest Patch(Calendar body, string calendarId)
		{
			return new CalendarsResource.PatchRequest(this.service, body, calendarId);
		}

		/// <summary>Updates metadata for a calendar.</summary>
		/// <param name="body">The body of the request.</param>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		// Token: 0x06000038 RID: 56 RVA: 0x000024E0 File Offset: 0x000006E0
		public virtual CalendarsResource.UpdateRequest Update(Calendar body, string calendarId)
		{
			return new CalendarsResource.UpdateRequest(this.service, body, calendarId);
		}

		// Token: 0x04000016 RID: 22
		private const string Resource = "calendars";

		/// <summary>The service which this resource belongs to.</summary>
		// Token: 0x04000017 RID: 23
		private readonly IClientService service;

		/// <summary>Clears a primary calendar. This operation deletes all events associated with the primary calendar
		/// of an account.</summary>
		// Token: 0x0200003A RID: 58
		public class ClearRequest : CalendarBaseServiceRequest<string>
		{
			/// <summary>Constructs a new Clear request.</summary>
			// Token: 0x060002B9 RID: 697 RVA: 0x0000446F File Offset: 0x0000266F
			public ClearRequest(IClientService service, string calendarId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x1700013E RID: 318
			// (get) Token: 0x060002BA RID: 698 RVA: 0x00004485 File Offset: 0x00002685
			// (set) Token: 0x060002BB RID: 699 RVA: 0x0000448D File Offset: 0x0000268D
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Gets the method name.</summary>
			// Token: 0x1700013F RID: 319
			// (get) Token: 0x060002BC RID: 700 RVA: 0x00004496 File Offset: 0x00002696
			public override string MethodName
			{
				get
				{
					return "clear";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x17000140 RID: 320
			// (get) Token: 0x060002BD RID: 701 RVA: 0x000036A5 File Offset: 0x000018A5
			public override string HttpMethod
			{
				get
				{
					return "POST";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x17000141 RID: 321
			// (get) Token: 0x060002BE RID: 702 RVA: 0x0000449D File Offset: 0x0000269D
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}/clear";
				}
			}

			/// <summary>Initializes Clear parameter list.</summary>
			// Token: 0x060002BF RID: 703 RVA: 0x000044A4 File Offset: 0x000026A4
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
			}
		}

		/// <summary>Deletes a secondary calendar. Use calendars.clear for clearing all events on primary
		/// calendars.</summary>
		// Token: 0x0200003B RID: 59
		public class DeleteRequest : CalendarBaseServiceRequest<string>
		{
			/// <summary>Constructs a new Delete request.</summary>
			// Token: 0x060002C0 RID: 704 RVA: 0x000044F7 File Offset: 0x000026F7
			public DeleteRequest(IClientService service, string calendarId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x17000142 RID: 322
			// (get) Token: 0x060002C1 RID: 705 RVA: 0x0000450D File Offset: 0x0000270D
			// (set) Token: 0x060002C2 RID: 706 RVA: 0x00004515 File Offset: 0x00002715
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Gets the method name.</summary>
			// Token: 0x17000143 RID: 323
			// (get) Token: 0x060002C3 RID: 707 RVA: 0x000034CE File Offset: 0x000016CE
			public override string MethodName
			{
				get
				{
					return "delete";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x17000144 RID: 324
			// (get) Token: 0x060002C4 RID: 708 RVA: 0x000034D5 File Offset: 0x000016D5
			public override string HttpMethod
			{
				get
				{
					return "DELETE";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x17000145 RID: 325
			// (get) Token: 0x060002C5 RID: 709 RVA: 0x0000451E File Offset: 0x0000271E
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}";
				}
			}

			/// <summary>Initializes Delete parameter list.</summary>
			// Token: 0x060002C6 RID: 710 RVA: 0x00004528 File Offset: 0x00002728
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
			}
		}

		/// <summary>Returns metadata for a calendar.</summary>
		// Token: 0x0200003C RID: 60
		public class GetRequest : CalendarBaseServiceRequest<Calendar>
		{
			/// <summary>Constructs a new Get request.</summary>
			// Token: 0x060002C7 RID: 711 RVA: 0x0000457B File Offset: 0x0000277B
			public GetRequest(IClientService service, string calendarId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x17000146 RID: 326
			// (get) Token: 0x060002C8 RID: 712 RVA: 0x00004591 File Offset: 0x00002791
			// (set) Token: 0x060002C9 RID: 713 RVA: 0x00004599 File Offset: 0x00002799
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Gets the method name.</summary>
			// Token: 0x17000147 RID: 327
			// (get) Token: 0x060002CA RID: 714 RVA: 0x000035B6 File Offset: 0x000017B6
			public override string MethodName
			{
				get
				{
					return "get";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x17000148 RID: 328
			// (get) Token: 0x060002CB RID: 715 RVA: 0x000035BD File Offset: 0x000017BD
			public override string HttpMethod
			{
				get
				{
					return "GET";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x17000149 RID: 329
			// (get) Token: 0x060002CC RID: 716 RVA: 0x0000451E File Offset: 0x0000271E
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}";
				}
			}

			/// <summary>Initializes Get parameter list.</summary>
			// Token: 0x060002CD RID: 717 RVA: 0x000045A4 File Offset: 0x000027A4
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
			}
		}

		/// <summary>Creates a secondary calendar.</summary>
		// Token: 0x0200003D RID: 61
		public class InsertRequest : CalendarBaseServiceRequest<Calendar>
		{
			/// <summary>Constructs a new Insert request.</summary>
			// Token: 0x060002CE RID: 718 RVA: 0x000045F7 File Offset: 0x000027F7
			public InsertRequest(IClientService service, Calendar body)
				: base(service)
			{
				this.Body = body;
				this.InitParameters();
			}

			/// <summary>Gets or sets the body of this request.</summary>
			// Token: 0x1700014A RID: 330
			// (get) Token: 0x060002CF RID: 719 RVA: 0x0000460D File Offset: 0x0000280D
			// (set) Token: 0x060002D0 RID: 720 RVA: 0x00004615 File Offset: 0x00002815
			private Calendar Body { get; set; }

			/// <summary>Returns the body of the request.</summary>
			// Token: 0x060002D1 RID: 721 RVA: 0x0000461E File Offset: 0x0000281E
			protected override object GetBody()
			{
				return this.Body;
			}

			/// <summary>Gets the method name.</summary>
			// Token: 0x1700014B RID: 331
			// (get) Token: 0x060002D2 RID: 722 RVA: 0x0000369E File Offset: 0x0000189E
			public override string MethodName
			{
				get
				{
					return "insert";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x1700014C RID: 332
			// (get) Token: 0x060002D3 RID: 723 RVA: 0x000036A5 File Offset: 0x000018A5
			public override string HttpMethod
			{
				get
				{
					return "POST";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x1700014D RID: 333
			// (get) Token: 0x060002D4 RID: 724 RVA: 0x00004626 File Offset: 0x00002826
			public override string RestPath
			{
				get
				{
					return "calendars";
				}
			}

			/// <summary>Initializes Insert parameter list.</summary>
			// Token: 0x060002D5 RID: 725 RVA: 0x0000462D File Offset: 0x0000282D
			protected override void InitParameters()
			{
				base.InitParameters();
			}
		}

		/// <summary>Updates metadata for a calendar. This method supports patch semantics.</summary>
		// Token: 0x0200003E RID: 62
		public class PatchRequest : CalendarBaseServiceRequest<Calendar>
		{
			/// <summary>Constructs a new Patch request.</summary>
			// Token: 0x060002D6 RID: 726 RVA: 0x00004635 File Offset: 0x00002835
			public PatchRequest(IClientService service, Calendar body, string calendarId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.Body = body;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x1700014E RID: 334
			// (get) Token: 0x060002D7 RID: 727 RVA: 0x00004652 File Offset: 0x00002852
			// (set) Token: 0x060002D8 RID: 728 RVA: 0x0000465A File Offset: 0x0000285A
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Gets or sets the body of this request.</summary>
			// Token: 0x1700014F RID: 335
			// (get) Token: 0x060002D9 RID: 729 RVA: 0x00004663 File Offset: 0x00002863
			// (set) Token: 0x060002DA RID: 730 RVA: 0x0000466B File Offset: 0x0000286B
			private Calendar Body { get; set; }

			/// <summary>Returns the body of the request.</summary>
			// Token: 0x060002DB RID: 731 RVA: 0x00004674 File Offset: 0x00002874
			protected override object GetBody()
			{
				return this.Body;
			}

			/// <summary>Gets the method name.</summary>
			// Token: 0x17000150 RID: 336
			// (get) Token: 0x060002DC RID: 732 RVA: 0x0000392F File Offset: 0x00001B2F
			public override string MethodName
			{
				get
				{
					return "patch";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x17000151 RID: 337
			// (get) Token: 0x060002DD RID: 733 RVA: 0x00003936 File Offset: 0x00001B36
			public override string HttpMethod
			{
				get
				{
					return "PATCH";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x17000152 RID: 338
			// (get) Token: 0x060002DE RID: 734 RVA: 0x0000451E File Offset: 0x0000271E
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}";
				}
			}

			/// <summary>Initializes Patch parameter list.</summary>
			// Token: 0x060002DF RID: 735 RVA: 0x0000467C File Offset: 0x0000287C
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
			}
		}

		/// <summary>Updates metadata for a calendar.</summary>
		// Token: 0x0200003F RID: 63
		public class UpdateRequest : CalendarBaseServiceRequest<Calendar>
		{
			/// <summary>Constructs a new Update request.</summary>
			// Token: 0x060002E0 RID: 736 RVA: 0x000046CF File Offset: 0x000028CF
			public UpdateRequest(IClientService service, Calendar body, string calendarId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.Body = body;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x17000153 RID: 339
			// (get) Token: 0x060002E1 RID: 737 RVA: 0x000046EC File Offset: 0x000028EC
			// (set) Token: 0x060002E2 RID: 738 RVA: 0x000046F4 File Offset: 0x000028F4
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Gets or sets the body of this request.</summary>
			// Token: 0x17000154 RID: 340
			// (get) Token: 0x060002E3 RID: 739 RVA: 0x000046FD File Offset: 0x000028FD
			// (set) Token: 0x060002E4 RID: 740 RVA: 0x00004705 File Offset: 0x00002905
			private Calendar Body { get; set; }

			/// <summary>Returns the body of the request.</summary>
			// Token: 0x060002E5 RID: 741 RVA: 0x0000470E File Offset: 0x0000290E
			protected override object GetBody()
			{
				return this.Body;
			}

			/// <summary>Gets the method name.</summary>
			// Token: 0x17000155 RID: 341
			// (get) Token: 0x060002E6 RID: 742 RVA: 0x00003A33 File Offset: 0x00001C33
			public override string MethodName
			{
				get
				{
					return "update";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x17000156 RID: 342
			// (get) Token: 0x060002E7 RID: 743 RVA: 0x00003A3A File Offset: 0x00001C3A
			public override string HttpMethod
			{
				get
				{
					return "PUT";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x17000157 RID: 343
			// (get) Token: 0x060002E8 RID: 744 RVA: 0x0000451E File Offset: 0x0000271E
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}";
				}
			}

			/// <summary>Initializes Update parameter list.</summary>
			// Token: 0x060002E9 RID: 745 RVA: 0x00004718 File Offset: 0x00002918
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
			}
		}
	}
}
