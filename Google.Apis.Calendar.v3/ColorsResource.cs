using System;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;

namespace Google.Apis.Calendar.v3
{
	/// <summary>The "colors" collection of methods.</summary>
	// Token: 0x02000008 RID: 8
	public class ColorsResource
	{
		/// <summary>Constructs a new resource.</summary>
		// Token: 0x0600003B RID: 59 RVA: 0x0000250C File Offset: 0x0000070C
		public ColorsResource(IClientService service)
		{
			this.service = service;
		}

		/// <summary>Returns the color definitions for calendars and events.</summary>
		// Token: 0x0600003C RID: 60 RVA: 0x0000251B File Offset: 0x0000071B
		public virtual ColorsResource.GetRequest Get()
		{
			return new ColorsResource.GetRequest(this.service);
		}

		// Token: 0x0400001A RID: 26
		private const string Resource = "colors";

		/// <summary>The service which this resource belongs to.</summary>
		// Token: 0x0400001B RID: 27
		private readonly IClientService service;

		/// <summary>Returns the color definitions for calendars and events.</summary>
		// Token: 0x02000041 RID: 65
		public class GetRequest : CalendarBaseServiceRequest<Colors>
		{
			/// <summary>Constructs a new Get request.</summary>
			// Token: 0x060002F2 RID: 754 RVA: 0x000047B0 File Offset: 0x000029B0
			public GetRequest(IClientService service)
				: base(service)
			{
				this.InitParameters();
			}

			/// <summary>Gets the method name.</summary>
			// Token: 0x1700015C RID: 348
			// (get) Token: 0x060002F3 RID: 755 RVA: 0x000035B6 File Offset: 0x000017B6
			public override string MethodName
			{
				get
				{
					return "get";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x1700015D RID: 349
			// (get) Token: 0x060002F4 RID: 756 RVA: 0x000035BD File Offset: 0x000017BD
			public override string HttpMethod
			{
				get
				{
					return "GET";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x1700015E RID: 350
			// (get) Token: 0x060002F5 RID: 757 RVA: 0x000047BF File Offset: 0x000029BF
			public override string RestPath
			{
				get
				{
					return "colors";
				}
			}

			/// <summary>Initializes Get parameter list.</summary>
			// Token: 0x060002F6 RID: 758 RVA: 0x000047C6 File Offset: 0x000029C6
			protected override void InitParameters()
			{
				base.InitParameters();
			}
		}
	}
}
