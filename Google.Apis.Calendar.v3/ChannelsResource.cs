using System;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;

namespace Google.Apis.Calendar.v3
{
	/// <summary>The "channels" collection of methods.</summary>
	// Token: 0x02000007 RID: 7
	public class ChannelsResource
	{
		/// <summary>Constructs a new resource.</summary>
		// Token: 0x06000039 RID: 57 RVA: 0x000024EF File Offset: 0x000006EF
		public ChannelsResource(IClientService service)
		{
			this.service = service;
		}

		/// <summary>Stop watching resources through this channel</summary>
		/// <param name="body">The body of the request.</param>
		// Token: 0x0600003A RID: 58 RVA: 0x000024FE File Offset: 0x000006FE
		public virtual ChannelsResource.StopRequest Stop(Channel body)
		{
			return new ChannelsResource.StopRequest(this.service, body);
		}

		// Token: 0x04000018 RID: 24
		private const string Resource = "channels";

		/// <summary>The service which this resource belongs to.</summary>
		// Token: 0x04000019 RID: 25
		private readonly IClientService service;

		/// <summary>Stop watching resources through this channel</summary>
		// Token: 0x02000040 RID: 64
		public class StopRequest : CalendarBaseServiceRequest<string>
		{
			/// <summary>Constructs a new Stop request.</summary>
			// Token: 0x060002EA RID: 746 RVA: 0x0000476B File Offset: 0x0000296B
			public StopRequest(IClientService service, Channel body)
				: base(service)
			{
				this.Body = body;
				this.InitParameters();
			}

			/// <summary>Gets or sets the body of this request.</summary>
			// Token: 0x17000158 RID: 344
			// (get) Token: 0x060002EB RID: 747 RVA: 0x00004781 File Offset: 0x00002981
			// (set) Token: 0x060002EC RID: 748 RVA: 0x00004789 File Offset: 0x00002989
			private Channel Body { get; set; }

			/// <summary>Returns the body of the request.</summary>
			// Token: 0x060002ED RID: 749 RVA: 0x00004792 File Offset: 0x00002992
			protected override object GetBody()
			{
				return this.Body;
			}

			/// <summary>Gets the method name.</summary>
			// Token: 0x17000159 RID: 345
			// (get) Token: 0x060002EE RID: 750 RVA: 0x0000479A File Offset: 0x0000299A
			public override string MethodName
			{
				get
				{
					return "stop";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x1700015A RID: 346
			// (get) Token: 0x060002EF RID: 751 RVA: 0x000036A5 File Offset: 0x000018A5
			public override string HttpMethod
			{
				get
				{
					return "POST";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x1700015B RID: 347
			// (get) Token: 0x060002F0 RID: 752 RVA: 0x000047A1 File Offset: 0x000029A1
			public override string RestPath
			{
				get
				{
					return "channels/stop";
				}
			}

			/// <summary>Initializes Stop parameter list.</summary>
			// Token: 0x060002F1 RID: 753 RVA: 0x000047A8 File Offset: 0x000029A8
			protected override void InitParameters()
			{
				base.InitParameters();
			}
		}
	}
}
