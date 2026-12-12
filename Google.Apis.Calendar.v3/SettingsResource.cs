using System;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Discovery;
using Google.Apis.Services;
using Google.Apis.Util;

namespace Google.Apis.Calendar.v3
{
	/// <summary>The "settings" collection of methods.</summary>
	// Token: 0x0200000B RID: 11
	public class SettingsResource
	{
		/// <summary>Constructs a new resource.</summary>
		// Token: 0x0600004B RID: 75 RVA: 0x000025FB File Offset: 0x000007FB
		public SettingsResource(IClientService service)
		{
			this.service = service;
		}

		/// <summary>Returns a single user setting.</summary>
		/// <param name="setting">The id of the user setting.</param>
		// Token: 0x0600004C RID: 76 RVA: 0x0000260A File Offset: 0x0000080A
		public virtual SettingsResource.GetRequest Get(string setting)
		{
			return new SettingsResource.GetRequest(this.service, setting);
		}

		/// <summary>Returns all user settings for the authenticated user.</summary>
		// Token: 0x0600004D RID: 77 RVA: 0x00002618 File Offset: 0x00000818
		public virtual SettingsResource.ListRequest List()
		{
			return new SettingsResource.ListRequest(this.service);
		}

		/// <summary>Watch for changes to Settings resources.</summary>
		/// <param name="body">The body of the request.</param>
		// Token: 0x0600004E RID: 78 RVA: 0x00002625 File Offset: 0x00000825
		public virtual SettingsResource.WatchRequest Watch(Channel body)
		{
			return new SettingsResource.WatchRequest(this.service, body);
		}

		// Token: 0x04000020 RID: 32
		private const string Resource = "settings";

		/// <summary>The service which this resource belongs to.</summary>
		// Token: 0x04000021 RID: 33
		private readonly IClientService service;

		/// <summary>Returns a single user setting.</summary>
		// Token: 0x0200004E RID: 78
		public class GetRequest : CalendarBaseServiceRequest<Setting>
		{
			/// <summary>Constructs a new Get request.</summary>
			// Token: 0x060003E5 RID: 997 RVA: 0x0000646C File Offset: 0x0000466C
			public GetRequest(IClientService service, string setting)
				: base(service)
			{
				this.Setting = setting;
				this.InitParameters();
			}

			/// <summary>The id of the user setting.</summary>
			// Token: 0x170001D9 RID: 473
			// (get) Token: 0x060003E6 RID: 998 RVA: 0x00006482 File Offset: 0x00004682
			// (set) Token: 0x060003E7 RID: 999 RVA: 0x0000648A File Offset: 0x0000468A
			[RequestParameter("setting", RequestParameterType.Path)]
			public virtual string Setting { get; private set; }

			/// <summary>Gets the method name.</summary>
			// Token: 0x170001DA RID: 474
			// (get) Token: 0x060003E8 RID: 1000 RVA: 0x000035B6 File Offset: 0x000017B6
			public override string MethodName
			{
				get
				{
					return "get";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x170001DB RID: 475
			// (get) Token: 0x060003E9 RID: 1001 RVA: 0x000035BD File Offset: 0x000017BD
			public override string HttpMethod
			{
				get
				{
					return "GET";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x170001DC RID: 476
			// (get) Token: 0x060003EA RID: 1002 RVA: 0x00006493 File Offset: 0x00004693
			public override string RestPath
			{
				get
				{
					return "users/me/settings/{setting}";
				}
			}

			/// <summary>Initializes Get parameter list.</summary>
			// Token: 0x060003EB RID: 1003 RVA: 0x0000649C File Offset: 0x0000469C
			protected override void InitParameters()
			{
				base.InitParameters();
				base.RequestParameters.Add("setting", new Parameter
				{
					Name = "setting",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
			}
		}

		/// <summary>Returns all user settings for the authenticated user.</summary>
		// Token: 0x0200004F RID: 79
		public class ListRequest : CalendarBaseServiceRequest<Settings>
		{
			/// <summary>Constructs a new List request.</summary>
			// Token: 0x060003EC RID: 1004 RVA: 0x000064EF File Offset: 0x000046EF
			public ListRequest(IClientService service)
				: base(service)
			{
				this.InitParameters();
			}

			/// <summary>Maximum number of entries returned on one result page. By default the value is 100 entries. The
			/// page size can never be larger than 250 entries. Optional.</summary>
			/// [minimum: 1]
			// Token: 0x170001DD RID: 477
			// (get) Token: 0x060003ED RID: 1005 RVA: 0x000064FE File Offset: 0x000046FE
			// (set) Token: 0x060003EE RID: 1006 RVA: 0x00006506 File Offset: 0x00004706
			[RequestParameter("maxResults", RequestParameterType.Query)]
			public virtual int? MaxResults { get; set; }

			/// <summary>Token specifying which result page to return. Optional.</summary>
			// Token: 0x170001DE RID: 478
			// (get) Token: 0x060003EF RID: 1007 RVA: 0x0000650F File Offset: 0x0000470F
			// (set) Token: 0x060003F0 RID: 1008 RVA: 0x00006517 File Offset: 0x00004717
			[RequestParameter("pageToken", RequestParameterType.Query)]
			public virtual string PageToken { get; set; }

			/// <summary>Token obtained from the nextSyncToken field returned on the last page of results from the
			/// previous list request. It makes the result of this list request contain only entries that have changed
			/// since then. If the syncToken expires, the server will respond with a 410 GONE response code and the
			/// client should clear its storage and perform a full synchronization without any syncToken. Learn more
			/// about incremental synchronization. Optional. The default is to return all entries.</summary>
			// Token: 0x170001DF RID: 479
			// (get) Token: 0x060003F1 RID: 1009 RVA: 0x00006520 File Offset: 0x00004720
			// (set) Token: 0x060003F2 RID: 1010 RVA: 0x00006528 File Offset: 0x00004728
			[RequestParameter("syncToken", RequestParameterType.Query)]
			public virtual string SyncToken { get; set; }

			/// <summary>Gets the method name.</summary>
			// Token: 0x170001E0 RID: 480
			// (get) Token: 0x060003F3 RID: 1011 RVA: 0x00003772 File Offset: 0x00001972
			public override string MethodName
			{
				get
				{
					return "list";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x170001E1 RID: 481
			// (get) Token: 0x060003F4 RID: 1012 RVA: 0x000035BD File Offset: 0x000017BD
			public override string HttpMethod
			{
				get
				{
					return "GET";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x170001E2 RID: 482
			// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00006531 File Offset: 0x00004731
			public override string RestPath
			{
				get
				{
					return "users/me/settings";
				}
			}

			/// <summary>Initializes List parameter list.</summary>
			// Token: 0x060003F6 RID: 1014 RVA: 0x00006538 File Offset: 0x00004738
			protected override void InitParameters()
			{
				base.InitParameters();
				base.RequestParameters.Add("maxResults", new Parameter
				{
					Name = "maxResults",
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
				base.RequestParameters.Add("syncToken", new Parameter
				{
					Name = "syncToken",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
			}
		}

		/// <summary>Watch for changes to Settings resources.</summary>
		// Token: 0x02000050 RID: 80
		public class WatchRequest : CalendarBaseServiceRequest<Channel>
		{
			/// <summary>Constructs a new Watch request.</summary>
			// Token: 0x060003F7 RID: 1015 RVA: 0x0000660B File Offset: 0x0000480B
			public WatchRequest(IClientService service, Channel body)
				: base(service)
			{
				this.Body = body;
				this.InitParameters();
			}

			/// <summary>Maximum number of entries returned on one result page. By default the value is 100 entries. The
			/// page size can never be larger than 250 entries. Optional.</summary>
			/// [minimum: 1]
			// Token: 0x170001E3 RID: 483
			// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00006621 File Offset: 0x00004821
			// (set) Token: 0x060003F9 RID: 1017 RVA: 0x00006629 File Offset: 0x00004829
			[RequestParameter("maxResults", RequestParameterType.Query)]
			public virtual int? MaxResults { get; set; }

			/// <summary>Token specifying which result page to return. Optional.</summary>
			// Token: 0x170001E4 RID: 484
			// (get) Token: 0x060003FA RID: 1018 RVA: 0x00006632 File Offset: 0x00004832
			// (set) Token: 0x060003FB RID: 1019 RVA: 0x0000663A File Offset: 0x0000483A
			[RequestParameter("pageToken", RequestParameterType.Query)]
			public virtual string PageToken { get; set; }

			/// <summary>Token obtained from the nextSyncToken field returned on the last page of results from the
			/// previous list request. It makes the result of this list request contain only entries that have changed
			/// since then. If the syncToken expires, the server will respond with a 410 GONE response code and the
			/// client should clear its storage and perform a full synchronization without any syncToken. Learn more
			/// about incremental synchronization. Optional. The default is to return all entries.</summary>
			// Token: 0x170001E5 RID: 485
			// (get) Token: 0x060003FC RID: 1020 RVA: 0x00006643 File Offset: 0x00004843
			// (set) Token: 0x060003FD RID: 1021 RVA: 0x0000664B File Offset: 0x0000484B
			[RequestParameter("syncToken", RequestParameterType.Query)]
			public virtual string SyncToken { get; set; }

			/// <summary>Gets or sets the body of this request.</summary>
			// Token: 0x170001E6 RID: 486
			// (get) Token: 0x060003FE RID: 1022 RVA: 0x00006654 File Offset: 0x00004854
			// (set) Token: 0x060003FF RID: 1023 RVA: 0x0000665C File Offset: 0x0000485C
			private Channel Body { get; set; }

			/// <summary>Returns the body of the request.</summary>
			// Token: 0x06000400 RID: 1024 RVA: 0x00006665 File Offset: 0x00004865
			protected override object GetBody()
			{
				return this.Body;
			}

			/// <summary>Gets the method name.</summary>
			// Token: 0x170001E7 RID: 487
			// (get) Token: 0x06000401 RID: 1025 RVA: 0x00003B62 File Offset: 0x00001D62
			public override string MethodName
			{
				get
				{
					return "watch";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x170001E8 RID: 488
			// (get) Token: 0x06000402 RID: 1026 RVA: 0x000036A5 File Offset: 0x000018A5
			public override string HttpMethod
			{
				get
				{
					return "POST";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x170001E9 RID: 489
			// (get) Token: 0x06000403 RID: 1027 RVA: 0x0000666D File Offset: 0x0000486D
			public override string RestPath
			{
				get
				{
					return "users/me/settings/watch";
				}
			}

			/// <summary>Initializes Watch parameter list.</summary>
			// Token: 0x06000404 RID: 1028 RVA: 0x00006674 File Offset: 0x00004874
			protected override void InitParameters()
			{
				base.InitParameters();
				base.RequestParameters.Add("maxResults", new Parameter
				{
					Name = "maxResults",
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
				base.RequestParameters.Add("syncToken", new Parameter
				{
					Name = "syncToken",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
			}
		}
	}
}
