using System;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Discovery;
using Google.Apis.Services;
using Google.Apis.Util;

namespace Google.Apis.Calendar.v3
{
	/// <summary>The "calendarList" collection of methods.</summary>
	// Token: 0x02000005 RID: 5
	public class CalendarListResource
	{
		/// <summary>Constructs a new resource.</summary>
		// Token: 0x0600002A RID: 42 RVA: 0x00002418 File Offset: 0x00000618
		public CalendarListResource(IClientService service)
		{
			this.service = service;
		}

		/// <summary>Deletes an entry on the user's calendar list.</summary>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		// Token: 0x0600002B RID: 43 RVA: 0x00002427 File Offset: 0x00000627
		public virtual CalendarListResource.DeleteRequest Delete(string calendarId)
		{
			return new CalendarListResource.DeleteRequest(this.service, calendarId);
		}

		/// <summary>Returns an entry on the user's calendar list.</summary>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		// Token: 0x0600002C RID: 44 RVA: 0x00002435 File Offset: 0x00000635
		public virtual CalendarListResource.GetRequest Get(string calendarId)
		{
			return new CalendarListResource.GetRequest(this.service, calendarId);
		}

		/// <summary>Adds an entry to the user's calendar list.</summary>
		/// <param name="body">The body of the request.</param>
		// Token: 0x0600002D RID: 45 RVA: 0x00002443 File Offset: 0x00000643
		public virtual CalendarListResource.InsertRequest Insert(CalendarListEntry body)
		{
			return new CalendarListResource.InsertRequest(this.service, body);
		}

		/// <summary>Returns entries on the user's calendar list.</summary>
		// Token: 0x0600002E RID: 46 RVA: 0x00002451 File Offset: 0x00000651
		public virtual CalendarListResource.ListRequest List()
		{
			return new CalendarListResource.ListRequest(this.service);
		}

		/// <summary>Updates an entry on the user's calendar list. This method supports patch semantics.</summary>
		/// <param name="body">The body of the request.</param>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		// Token: 0x0600002F RID: 47 RVA: 0x0000245E File Offset: 0x0000065E
		public virtual CalendarListResource.PatchRequest Patch(CalendarListEntry body, string calendarId)
		{
			return new CalendarListResource.PatchRequest(this.service, body, calendarId);
		}

		/// <summary>Updates an entry on the user's calendar list.</summary>
		/// <param name="body">The body of the request.</param>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		// Token: 0x06000030 RID: 48 RVA: 0x0000246D File Offset: 0x0000066D
		public virtual CalendarListResource.UpdateRequest Update(CalendarListEntry body, string calendarId)
		{
			return new CalendarListResource.UpdateRequest(this.service, body, calendarId);
		}

		/// <summary>Watch for changes to CalendarList resources.</summary>
		/// <param name="body">The body of the request.</param>
		// Token: 0x06000031 RID: 49 RVA: 0x0000247C File Offset: 0x0000067C
		public virtual CalendarListResource.WatchRequest Watch(Channel body)
		{
			return new CalendarListResource.WatchRequest(this.service, body);
		}

		// Token: 0x04000014 RID: 20
		private const string Resource = "calendarList";

		/// <summary>The service which this resource belongs to.</summary>
		// Token: 0x04000015 RID: 21
		private readonly IClientService service;

		/// <summary>Deletes an entry on the user's calendar list.</summary>
		// Token: 0x02000033 RID: 51
		public class DeleteRequest : CalendarBaseServiceRequest<string>
		{
			/// <summary>Constructs a new Delete request.</summary>
			// Token: 0x06000264 RID: 612 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public DeleteRequest(IClientService service, string calendarId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x17000112 RID: 274
			// (get) Token: 0x06000265 RID: 613 RVA: 0x00003CD9 File Offset: 0x00001ED9
			// (set) Token: 0x06000266 RID: 614 RVA: 0x00003CE1 File Offset: 0x00001EE1
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Gets the method name.</summary>
			// Token: 0x17000113 RID: 275
			// (get) Token: 0x06000267 RID: 615 RVA: 0x000034CE File Offset: 0x000016CE
			public override string MethodName
			{
				get
				{
					return "delete";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x17000114 RID: 276
			// (get) Token: 0x06000268 RID: 616 RVA: 0x000034D5 File Offset: 0x000016D5
			public override string HttpMethod
			{
				get
				{
					return "DELETE";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x17000115 RID: 277
			// (get) Token: 0x06000269 RID: 617 RVA: 0x00003CEA File Offset: 0x00001EEA
			public override string RestPath
			{
				get
				{
					return "users/me/calendarList/{calendarId}";
				}
			}

			/// <summary>Initializes Delete parameter list.</summary>
			// Token: 0x0600026A RID: 618 RVA: 0x00003CF4 File Offset: 0x00001EF4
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

		/// <summary>Returns an entry on the user's calendar list.</summary>
		// Token: 0x02000034 RID: 52
		public class GetRequest : CalendarBaseServiceRequest<CalendarListEntry>
		{
			/// <summary>Constructs a new Get request.</summary>
			// Token: 0x0600026B RID: 619 RVA: 0x00003D47 File Offset: 0x00001F47
			public GetRequest(IClientService service, string calendarId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x17000116 RID: 278
			// (get) Token: 0x0600026C RID: 620 RVA: 0x00003D5D File Offset: 0x00001F5D
			// (set) Token: 0x0600026D RID: 621 RVA: 0x00003D65 File Offset: 0x00001F65
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Gets the method name.</summary>
			// Token: 0x17000117 RID: 279
			// (get) Token: 0x0600026E RID: 622 RVA: 0x000035B6 File Offset: 0x000017B6
			public override string MethodName
			{
				get
				{
					return "get";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x17000118 RID: 280
			// (get) Token: 0x0600026F RID: 623 RVA: 0x000035BD File Offset: 0x000017BD
			public override string HttpMethod
			{
				get
				{
					return "GET";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x17000119 RID: 281
			// (get) Token: 0x06000270 RID: 624 RVA: 0x00003CEA File Offset: 0x00001EEA
			public override string RestPath
			{
				get
				{
					return "users/me/calendarList/{calendarId}";
				}
			}

			/// <summary>Initializes Get parameter list.</summary>
			// Token: 0x06000271 RID: 625 RVA: 0x00003D70 File Offset: 0x00001F70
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

		/// <summary>Adds an entry to the user's calendar list.</summary>
		// Token: 0x02000035 RID: 53
		public class InsertRequest : CalendarBaseServiceRequest<CalendarListEntry>
		{
			/// <summary>Constructs a new Insert request.</summary>
			// Token: 0x06000272 RID: 626 RVA: 0x00003DC3 File Offset: 0x00001FC3
			public InsertRequest(IClientService service, CalendarListEntry body)
				: base(service)
			{
				this.Body = body;
				this.InitParameters();
			}

			/// <summary>Whether to use the foregroundColor and backgroundColor fields to write the calendar colors
			/// (RGB). If this feature is used, the index-based colorId field will be set to the best matching option
			/// automatically. Optional. The default is False.</summary>
			// Token: 0x1700011A RID: 282
			// (get) Token: 0x06000273 RID: 627 RVA: 0x00003DD9 File Offset: 0x00001FD9
			// (set) Token: 0x06000274 RID: 628 RVA: 0x00003DE1 File Offset: 0x00001FE1
			[RequestParameter("colorRgbFormat", RequestParameterType.Query)]
			public virtual bool? ColorRgbFormat { get; set; }

			/// <summary>Gets or sets the body of this request.</summary>
			// Token: 0x1700011B RID: 283
			// (get) Token: 0x06000275 RID: 629 RVA: 0x00003DEA File Offset: 0x00001FEA
			// (set) Token: 0x06000276 RID: 630 RVA: 0x00003DF2 File Offset: 0x00001FF2
			private CalendarListEntry Body { get; set; }

			/// <summary>Returns the body of the request.</summary>
			// Token: 0x06000277 RID: 631 RVA: 0x00003DFB File Offset: 0x00001FFB
			protected override object GetBody()
			{
				return this.Body;
			}

			/// <summary>Gets the method name.</summary>
			// Token: 0x1700011C RID: 284
			// (get) Token: 0x06000278 RID: 632 RVA: 0x0000369E File Offset: 0x0000189E
			public override string MethodName
			{
				get
				{
					return "insert";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x1700011D RID: 285
			// (get) Token: 0x06000279 RID: 633 RVA: 0x000036A5 File Offset: 0x000018A5
			public override string HttpMethod
			{
				get
				{
					return "POST";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x1700011E RID: 286
			// (get) Token: 0x0600027A RID: 634 RVA: 0x00003E03 File Offset: 0x00002003
			public override string RestPath
			{
				get
				{
					return "users/me/calendarList";
				}
			}

			/// <summary>Initializes Insert parameter list.</summary>
			// Token: 0x0600027B RID: 635 RVA: 0x00003E0C File Offset: 0x0000200C
			protected override void InitParameters()
			{
				base.InitParameters();
				base.RequestParameters.Add("colorRgbFormat", new Parameter
				{
					Name = "colorRgbFormat",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
			}
		}

		/// <summary>Returns entries on the user's calendar list.</summary>
		// Token: 0x02000036 RID: 54
		public class ListRequest : CalendarBaseServiceRequest<CalendarList>
		{
			/// <summary>Constructs a new List request.</summary>
			// Token: 0x0600027C RID: 636 RVA: 0x00003E5F File Offset: 0x0000205F
			public ListRequest(IClientService service)
				: base(service)
			{
				this.InitParameters();
			}

			/// <summary>Maximum number of entries returned on one result page. By default the value is 100 entries. The
			/// page size can never be larger than 250 entries. Optional.</summary>
			/// [minimum: 1]
			// Token: 0x1700011F RID: 287
			// (get) Token: 0x0600027D RID: 637 RVA: 0x00003E6E File Offset: 0x0000206E
			// (set) Token: 0x0600027E RID: 638 RVA: 0x00003E76 File Offset: 0x00002076
			[RequestParameter("maxResults", RequestParameterType.Query)]
			public virtual int? MaxResults { get; set; }

			/// <summary>The minimum access role for the user in the returned entries. Optional. The default is no
			/// restriction.</summary>
			// Token: 0x17000120 RID: 288
			// (get) Token: 0x0600027F RID: 639 RVA: 0x00003E7F File Offset: 0x0000207F
			// (set) Token: 0x06000280 RID: 640 RVA: 0x00003E87 File Offset: 0x00002087
			[RequestParameter("minAccessRole", RequestParameterType.Query)]
			public virtual CalendarListResource.ListRequest.MinAccessRoleEnum? MinAccessRole { get; set; }

			/// <summary>Token specifying which result page to return. Optional.</summary>
			// Token: 0x17000121 RID: 289
			// (get) Token: 0x06000281 RID: 641 RVA: 0x00003E90 File Offset: 0x00002090
			// (set) Token: 0x06000282 RID: 642 RVA: 0x00003E98 File Offset: 0x00002098
			[RequestParameter("pageToken", RequestParameterType.Query)]
			public virtual string PageToken { get; set; }

			/// <summary>Whether to include deleted calendar list entries in the result. Optional. The default is
			/// False.</summary>
			// Token: 0x17000122 RID: 290
			// (get) Token: 0x06000283 RID: 643 RVA: 0x00003EA1 File Offset: 0x000020A1
			// (set) Token: 0x06000284 RID: 644 RVA: 0x00003EA9 File Offset: 0x000020A9
			[RequestParameter("showDeleted", RequestParameterType.Query)]
			public virtual bool? ShowDeleted { get; set; }

			/// <summary>Whether to show hidden entries. Optional. The default is False.</summary>
			// Token: 0x17000123 RID: 291
			// (get) Token: 0x06000285 RID: 645 RVA: 0x00003EB2 File Offset: 0x000020B2
			// (set) Token: 0x06000286 RID: 646 RVA: 0x00003EBA File Offset: 0x000020BA
			[RequestParameter("showHidden", RequestParameterType.Query)]
			public virtual bool? ShowHidden { get; set; }

			/// <summary>Token obtained from the nextSyncToken field returned on the last page of results from the
			/// previous list request. It makes the result of this list request contain only entries that have changed
			/// since then. If only read-only fields such as calendar properties or ACLs have changed, the entry won't
			/// be returned. All entries deleted and hidden since the previous list request will always be in the result
			/// set and it is not allowed to set showDeleted neither showHidden to False. To ensure client state
			/// consistency minAccessRole query parameter cannot be specified together with nextSyncToken. If the
			/// syncToken expires, the server will respond with a 410 GONE response code and the client should clear its
			/// storage and perform a full synchronization without any syncToken. Learn more about incremental
			/// synchronization. Optional. The default is to return all entries.</summary>
			// Token: 0x17000124 RID: 292
			// (get) Token: 0x06000287 RID: 647 RVA: 0x00003EC3 File Offset: 0x000020C3
			// (set) Token: 0x06000288 RID: 648 RVA: 0x00003ECB File Offset: 0x000020CB
			[RequestParameter("syncToken", RequestParameterType.Query)]
			public virtual string SyncToken { get; set; }

			/// <summary>Gets the method name.</summary>
			// Token: 0x17000125 RID: 293
			// (get) Token: 0x06000289 RID: 649 RVA: 0x00003772 File Offset: 0x00001972
			public override string MethodName
			{
				get
				{
					return "list";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x17000126 RID: 294
			// (get) Token: 0x0600028A RID: 650 RVA: 0x000035BD File Offset: 0x000017BD
			public override string HttpMethod
			{
				get
				{
					return "GET";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x17000127 RID: 295
			// (get) Token: 0x0600028B RID: 651 RVA: 0x00003E03 File Offset: 0x00002003
			public override string RestPath
			{
				get
				{
					return "users/me/calendarList";
				}
			}

			/// <summary>Initializes List parameter list.</summary>
			// Token: 0x0600028C RID: 652 RVA: 0x00003ED4 File Offset: 0x000020D4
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
				base.RequestParameters.Add("minAccessRole", new Parameter
				{
					Name = "minAccessRole",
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
				base.RequestParameters.Add("showHidden", new Parameter
				{
					Name = "showHidden",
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

			/// <summary>The minimum access role for the user in the returned entries. Optional. The default is no
			/// restriction.</summary>
			// Token: 0x02000059 RID: 89
			public enum MinAccessRoleEnum
			{
				/// <summary>The user can read free/busy information.</summary>
				// Token: 0x0400019A RID: 410
				[StringValue("freeBusyReader")]
				FreeBusyReader,
				/// <summary>The user can read and modify events and access control lists.</summary>
				// Token: 0x0400019B RID: 411
				[StringValue("owner")]
				Owner,
				/// <summary>The user can read events that are not private.</summary>
				// Token: 0x0400019C RID: 412
				[StringValue("reader")]
				Reader,
				/// <summary>The user can read and modify events.</summary>
				// Token: 0x0400019D RID: 413
				[StringValue("writer")]
				Writer
			}
		}

		/// <summary>Updates an entry on the user's calendar list. This method supports patch semantics.</summary>
		// Token: 0x02000037 RID: 55
		public class PatchRequest : CalendarBaseServiceRequest<CalendarListEntry>
		{
			/// <summary>Constructs a new Patch request.</summary>
			// Token: 0x0600028D RID: 653 RVA: 0x00004067 File Offset: 0x00002267
			public PatchRequest(IClientService service, CalendarListEntry body, string calendarId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.Body = body;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x17000128 RID: 296
			// (get) Token: 0x0600028E RID: 654 RVA: 0x00004084 File Offset: 0x00002284
			// (set) Token: 0x0600028F RID: 655 RVA: 0x0000408C File Offset: 0x0000228C
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Whether to use the foregroundColor and backgroundColor fields to write the calendar colors
			/// (RGB). If this feature is used, the index-based colorId field will be set to the best matching option
			/// automatically. Optional. The default is False.</summary>
			// Token: 0x17000129 RID: 297
			// (get) Token: 0x06000290 RID: 656 RVA: 0x00004095 File Offset: 0x00002295
			// (set) Token: 0x06000291 RID: 657 RVA: 0x0000409D File Offset: 0x0000229D
			[RequestParameter("colorRgbFormat", RequestParameterType.Query)]
			public virtual bool? ColorRgbFormat { get; set; }

			/// <summary>Gets or sets the body of this request.</summary>
			// Token: 0x1700012A RID: 298
			// (get) Token: 0x06000292 RID: 658 RVA: 0x000040A6 File Offset: 0x000022A6
			// (set) Token: 0x06000293 RID: 659 RVA: 0x000040AE File Offset: 0x000022AE
			private CalendarListEntry Body { get; set; }

			/// <summary>Returns the body of the request.</summary>
			// Token: 0x06000294 RID: 660 RVA: 0x000040B7 File Offset: 0x000022B7
			protected override object GetBody()
			{
				return this.Body;
			}

			/// <summary>Gets the method name.</summary>
			// Token: 0x1700012B RID: 299
			// (get) Token: 0x06000295 RID: 661 RVA: 0x0000392F File Offset: 0x00001B2F
			public override string MethodName
			{
				get
				{
					return "patch";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x1700012C RID: 300
			// (get) Token: 0x06000296 RID: 662 RVA: 0x00003936 File Offset: 0x00001B36
			public override string HttpMethod
			{
				get
				{
					return "PATCH";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x1700012D RID: 301
			// (get) Token: 0x06000297 RID: 663 RVA: 0x00003CEA File Offset: 0x00001EEA
			public override string RestPath
			{
				get
				{
					return "users/me/calendarList/{calendarId}";
				}
			}

			/// <summary>Initializes Patch parameter list.</summary>
			// Token: 0x06000298 RID: 664 RVA: 0x000040C0 File Offset: 0x000022C0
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
				base.RequestParameters.Add("colorRgbFormat", new Parameter
				{
					Name = "colorRgbFormat",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
			}
		}

		/// <summary>Updates an entry on the user's calendar list.</summary>
		// Token: 0x02000038 RID: 56
		public class UpdateRequest : CalendarBaseServiceRequest<CalendarListEntry>
		{
			/// <summary>Constructs a new Update request.</summary>
			// Token: 0x06000299 RID: 665 RVA: 0x00004153 File Offset: 0x00002353
			public UpdateRequest(IClientService service, CalendarListEntry body, string calendarId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.Body = body;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x1700012E RID: 302
			// (get) Token: 0x0600029A RID: 666 RVA: 0x00004170 File Offset: 0x00002370
			// (set) Token: 0x0600029B RID: 667 RVA: 0x00004178 File Offset: 0x00002378
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Whether to use the foregroundColor and backgroundColor fields to write the calendar colors
			/// (RGB). If this feature is used, the index-based colorId field will be set to the best matching option
			/// automatically. Optional. The default is False.</summary>
			// Token: 0x1700012F RID: 303
			// (get) Token: 0x0600029C RID: 668 RVA: 0x00004181 File Offset: 0x00002381
			// (set) Token: 0x0600029D RID: 669 RVA: 0x00004189 File Offset: 0x00002389
			[RequestParameter("colorRgbFormat", RequestParameterType.Query)]
			public virtual bool? ColorRgbFormat { get; set; }

			/// <summary>Gets or sets the body of this request.</summary>
			// Token: 0x17000130 RID: 304
			// (get) Token: 0x0600029E RID: 670 RVA: 0x00004192 File Offset: 0x00002392
			// (set) Token: 0x0600029F RID: 671 RVA: 0x0000419A File Offset: 0x0000239A
			private CalendarListEntry Body { get; set; }

			/// <summary>Returns the body of the request.</summary>
			// Token: 0x060002A0 RID: 672 RVA: 0x000041A3 File Offset: 0x000023A3
			protected override object GetBody()
			{
				return this.Body;
			}

			/// <summary>Gets the method name.</summary>
			// Token: 0x17000131 RID: 305
			// (get) Token: 0x060002A1 RID: 673 RVA: 0x00003A33 File Offset: 0x00001C33
			public override string MethodName
			{
				get
				{
					return "update";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x17000132 RID: 306
			// (get) Token: 0x060002A2 RID: 674 RVA: 0x00003A3A File Offset: 0x00001C3A
			public override string HttpMethod
			{
				get
				{
					return "PUT";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x17000133 RID: 307
			// (get) Token: 0x060002A3 RID: 675 RVA: 0x00003CEA File Offset: 0x00001EEA
			public override string RestPath
			{
				get
				{
					return "users/me/calendarList/{calendarId}";
				}
			}

			/// <summary>Initializes Update parameter list.</summary>
			// Token: 0x060002A4 RID: 676 RVA: 0x000041AC File Offset: 0x000023AC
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
				base.RequestParameters.Add("colorRgbFormat", new Parameter
				{
					Name = "colorRgbFormat",
					IsRequired = false,
					ParameterType = "query",
					DefaultValue = null,
					Pattern = null
				});
			}
		}

		/// <summary>Watch for changes to CalendarList resources.</summary>
		// Token: 0x02000039 RID: 57
		public class WatchRequest : CalendarBaseServiceRequest<Channel>
		{
			/// <summary>Constructs a new Watch request.</summary>
			// Token: 0x060002A5 RID: 677 RVA: 0x0000423F File Offset: 0x0000243F
			public WatchRequest(IClientService service, Channel body)
				: base(service)
			{
				this.Body = body;
				this.InitParameters();
			}

			/// <summary>Maximum number of entries returned on one result page. By default the value is 100 entries. The
			/// page size can never be larger than 250 entries. Optional.</summary>
			/// [minimum: 1]
			// Token: 0x17000134 RID: 308
			// (get) Token: 0x060002A6 RID: 678 RVA: 0x00004255 File Offset: 0x00002455
			// (set) Token: 0x060002A7 RID: 679 RVA: 0x0000425D File Offset: 0x0000245D
			[RequestParameter("maxResults", RequestParameterType.Query)]
			public virtual int? MaxResults { get; set; }

			/// <summary>The minimum access role for the user in the returned entries. Optional. The default is no
			/// restriction.</summary>
			// Token: 0x17000135 RID: 309
			// (get) Token: 0x060002A8 RID: 680 RVA: 0x00004266 File Offset: 0x00002466
			// (set) Token: 0x060002A9 RID: 681 RVA: 0x0000426E File Offset: 0x0000246E
			[RequestParameter("minAccessRole", RequestParameterType.Query)]
			public virtual CalendarListResource.WatchRequest.MinAccessRoleEnum? MinAccessRole { get; set; }

			/// <summary>Token specifying which result page to return. Optional.</summary>
			// Token: 0x17000136 RID: 310
			// (get) Token: 0x060002AA RID: 682 RVA: 0x00004277 File Offset: 0x00002477
			// (set) Token: 0x060002AB RID: 683 RVA: 0x0000427F File Offset: 0x0000247F
			[RequestParameter("pageToken", RequestParameterType.Query)]
			public virtual string PageToken { get; set; }

			/// <summary>Whether to include deleted calendar list entries in the result. Optional. The default is
			/// False.</summary>
			// Token: 0x17000137 RID: 311
			// (get) Token: 0x060002AC RID: 684 RVA: 0x00004288 File Offset: 0x00002488
			// (set) Token: 0x060002AD RID: 685 RVA: 0x00004290 File Offset: 0x00002490
			[RequestParameter("showDeleted", RequestParameterType.Query)]
			public virtual bool? ShowDeleted { get; set; }

			/// <summary>Whether to show hidden entries. Optional. The default is False.</summary>
			// Token: 0x17000138 RID: 312
			// (get) Token: 0x060002AE RID: 686 RVA: 0x00004299 File Offset: 0x00002499
			// (set) Token: 0x060002AF RID: 687 RVA: 0x000042A1 File Offset: 0x000024A1
			[RequestParameter("showHidden", RequestParameterType.Query)]
			public virtual bool? ShowHidden { get; set; }

			/// <summary>Token obtained from the nextSyncToken field returned on the last page of results from the
			/// previous list request. It makes the result of this list request contain only entries that have changed
			/// since then. If only read-only fields such as calendar properties or ACLs have changed, the entry won't
			/// be returned. All entries deleted and hidden since the previous list request will always be in the result
			/// set and it is not allowed to set showDeleted neither showHidden to False. To ensure client state
			/// consistency minAccessRole query parameter cannot be specified together with nextSyncToken. If the
			/// syncToken expires, the server will respond with a 410 GONE response code and the client should clear its
			/// storage and perform a full synchronization without any syncToken. Learn more about incremental
			/// synchronization. Optional. The default is to return all entries.</summary>
			// Token: 0x17000139 RID: 313
			// (get) Token: 0x060002B0 RID: 688 RVA: 0x000042AA File Offset: 0x000024AA
			// (set) Token: 0x060002B1 RID: 689 RVA: 0x000042B2 File Offset: 0x000024B2
			[RequestParameter("syncToken", RequestParameterType.Query)]
			public virtual string SyncToken { get; set; }

			/// <summary>Gets or sets the body of this request.</summary>
			// Token: 0x1700013A RID: 314
			// (get) Token: 0x060002B2 RID: 690 RVA: 0x000042BB File Offset: 0x000024BB
			// (set) Token: 0x060002B3 RID: 691 RVA: 0x000042C3 File Offset: 0x000024C3
			private Channel Body { get; set; }

			/// <summary>Returns the body of the request.</summary>
			// Token: 0x060002B4 RID: 692 RVA: 0x000042CC File Offset: 0x000024CC
			protected override object GetBody()
			{
				return this.Body;
			}

			/// <summary>Gets the method name.</summary>
			// Token: 0x1700013B RID: 315
			// (get) Token: 0x060002B5 RID: 693 RVA: 0x00003B62 File Offset: 0x00001D62
			public override string MethodName
			{
				get
				{
					return "watch";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x1700013C RID: 316
			// (get) Token: 0x060002B6 RID: 694 RVA: 0x000036A5 File Offset: 0x000018A5
			public override string HttpMethod
			{
				get
				{
					return "POST";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x1700013D RID: 317
			// (get) Token: 0x060002B7 RID: 695 RVA: 0x000042D4 File Offset: 0x000024D4
			public override string RestPath
			{
				get
				{
					return "users/me/calendarList/watch";
				}
			}

			/// <summary>Initializes Watch parameter list.</summary>
			// Token: 0x060002B8 RID: 696 RVA: 0x000042DC File Offset: 0x000024DC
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
				base.RequestParameters.Add("minAccessRole", new Parameter
				{
					Name = "minAccessRole",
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
				base.RequestParameters.Add("showHidden", new Parameter
				{
					Name = "showHidden",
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

			/// <summary>The minimum access role for the user in the returned entries. Optional. The default is no
			/// restriction.</summary>
			// Token: 0x0200005A RID: 90
			public enum MinAccessRoleEnum
			{
				/// <summary>The user can read free/busy information.</summary>
				// Token: 0x0400019F RID: 415
				[StringValue("freeBusyReader")]
				FreeBusyReader,
				/// <summary>The user can read and modify events and access control lists.</summary>
				// Token: 0x040001A0 RID: 416
				[StringValue("owner")]
				Owner,
				/// <summary>The user can read events that are not private.</summary>
				// Token: 0x040001A1 RID: 417
				[StringValue("reader")]
				Reader,
				/// <summary>The user can read and modify events.</summary>
				// Token: 0x040001A2 RID: 418
				[StringValue("writer")]
				Writer
			}
		}
	}
}
