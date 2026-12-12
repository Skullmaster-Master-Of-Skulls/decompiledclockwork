using System;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;

namespace Google.Apis.Calendar.v3
{
	/// <summary>The "freebusy" collection of methods.</summary>
	// Token: 0x0200000A RID: 10
	public class FreebusyResource
	{
		/// <summary>Constructs a new resource.</summary>
		// Token: 0x06000049 RID: 73 RVA: 0x000025DE File Offset: 0x000007DE
		public FreebusyResource(IClientService service)
		{
			this.service = service;
		}

		/// <summary>Returns free/busy information for a set of calendars.</summary>
		/// <param name="body">The body of the request.</param>
		// Token: 0x0600004A RID: 74 RVA: 0x000025ED File Offset: 0x000007ED
		public virtual FreebusyResource.QueryRequest Query(FreeBusyRequest body)
		{
			return new FreebusyResource.QueryRequest(this.service, body);
		}

		// Token: 0x0400001E RID: 30
		private const string Resource = "freebusy";

		/// <summary>The service which this resource belongs to.</summary>
		// Token: 0x0400001F RID: 31
		private readonly IClientService service;

		/// <summary>Returns free/busy information for a set of calendars.</summary>
		// Token: 0x0200004D RID: 77
		public class QueryRequest : CalendarBaseServiceRequest<FreeBusyResponse>
		{
			/// <summary>Constructs a new Query request.</summary>
			// Token: 0x060003DD RID: 989 RVA: 0x00006427 File Offset: 0x00004627
			public QueryRequest(IClientService service, FreeBusyRequest body)
				: base(service)
			{
				this.Body = body;
				this.InitParameters();
			}

			/// <summary>Gets or sets the body of this request.</summary>
			// Token: 0x170001D5 RID: 469
			// (get) Token: 0x060003DE RID: 990 RVA: 0x0000643D File Offset: 0x0000463D
			// (set) Token: 0x060003DF RID: 991 RVA: 0x00006445 File Offset: 0x00004645
			private FreeBusyRequest Body { get; set; }

			/// <summary>Returns the body of the request.</summary>
			// Token: 0x060003E0 RID: 992 RVA: 0x0000644E File Offset: 0x0000464E
			protected override object GetBody()
			{
				return this.Body;
			}

			/// <summary>Gets the method name.</summary>
			// Token: 0x170001D6 RID: 470
			// (get) Token: 0x060003E1 RID: 993 RVA: 0x00006456 File Offset: 0x00004656
			public override string MethodName
			{
				get
				{
					return "query";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x170001D7 RID: 471
			// (get) Token: 0x060003E2 RID: 994 RVA: 0x000036A5 File Offset: 0x000018A5
			public override string HttpMethod
			{
				get
				{
					return "POST";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x170001D8 RID: 472
			// (get) Token: 0x060003E3 RID: 995 RVA: 0x0000645D File Offset: 0x0000465D
			public override string RestPath
			{
				get
				{
					return "freeBusy";
				}
			}

			/// <summary>Initializes Query parameter list.</summary>
			// Token: 0x060003E4 RID: 996 RVA: 0x00006464 File Offset: 0x00004664
			protected override void InitParameters()
			{
				base.InitParameters();
			}
		}
	}
}
