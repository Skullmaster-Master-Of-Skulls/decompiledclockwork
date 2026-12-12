using System;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Discovery;
using Google.Apis.Services;
using Google.Apis.Util;

namespace Google.Apis.Calendar.v3
{
	/// <summary>The "acl" collection of methods.</summary>
	// Token: 0x02000004 RID: 4
	public class AclResource
	{
		/// <summary>Constructs a new resource.</summary>
		// Token: 0x06000022 RID: 34 RVA: 0x0000239F File Offset: 0x0000059F
		public AclResource(IClientService service)
		{
			this.service = service;
		}

		/// <summary>Deletes an access control rule.</summary>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		///
		/// <param name="ruleId">ACL rule identifier.</param>
		// Token: 0x06000023 RID: 35 RVA: 0x000023AE File Offset: 0x000005AE
		public virtual AclResource.DeleteRequest Delete(string calendarId, string ruleId)
		{
			return new AclResource.DeleteRequest(this.service, calendarId, ruleId);
		}

		/// <summary>Returns an access control rule.</summary>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		///
		/// <param name="ruleId">ACL rule identifier.</param>
		// Token: 0x06000024 RID: 36 RVA: 0x000023BD File Offset: 0x000005BD
		public virtual AclResource.GetRequest Get(string calendarId, string ruleId)
		{
			return new AclResource.GetRequest(this.service, calendarId, ruleId);
		}

		/// <summary>Creates an access control rule.</summary>
		/// <param name="body">The body of the request.</param>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		// Token: 0x06000025 RID: 37 RVA: 0x000023CC File Offset: 0x000005CC
		public virtual AclResource.InsertRequest Insert(AclRule body, string calendarId)
		{
			return new AclResource.InsertRequest(this.service, body, calendarId);
		}

		/// <summary>Returns the rules in the access control list for the calendar.</summary>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		// Token: 0x06000026 RID: 38 RVA: 0x000023DB File Offset: 0x000005DB
		public virtual AclResource.ListRequest List(string calendarId)
		{
			return new AclResource.ListRequest(this.service, calendarId);
		}

		/// <summary>Updates an access control rule. This method supports patch semantics.</summary>
		/// <param name="body">The body of the request.</param>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		///
		/// <param name="ruleId">ACL rule identifier.</param>
		// Token: 0x06000027 RID: 39 RVA: 0x000023E9 File Offset: 0x000005E9
		public virtual AclResource.PatchRequest Patch(AclRule body, string calendarId, string ruleId)
		{
			return new AclResource.PatchRequest(this.service, body, calendarId, ruleId);
		}

		/// <summary>Updates an access control rule.</summary>
		/// <param name="body">The body of the request.</param>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		///
		/// <param name="ruleId">ACL rule identifier.</param>
		// Token: 0x06000028 RID: 40 RVA: 0x000023F9 File Offset: 0x000005F9
		public virtual AclResource.UpdateRequest Update(AclRule body, string calendarId, string ruleId)
		{
			return new AclResource.UpdateRequest(this.service, body, calendarId, ruleId);
		}

		/// <summary>Watch for changes to ACL resources.</summary>
		/// <param name="body">The body of the request.</param>
		/// <param name="calendarId">Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you
		/// want to access the primary calendar of the currently logged in user, use the "primary" keyword.</param>
		// Token: 0x06000029 RID: 41 RVA: 0x00002409 File Offset: 0x00000609
		public virtual AclResource.WatchRequest Watch(Channel body, string calendarId)
		{
			return new AclResource.WatchRequest(this.service, body, calendarId);
		}

		// Token: 0x04000012 RID: 18
		private const string Resource = "acl";

		/// <summary>The service which this resource belongs to.</summary>
		// Token: 0x04000013 RID: 19
		private readonly IClientService service;

		/// <summary>Deletes an access control rule.</summary>
		// Token: 0x0200002C RID: 44
		public class DeleteRequest : CalendarBaseServiceRequest<string>
		{
			/// <summary>Constructs a new Delete request.</summary>
			// Token: 0x0600020F RID: 527 RVA: 0x0000348F File Offset: 0x0000168F
			public DeleteRequest(IClientService service, string calendarId, string ruleId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.RuleId = ruleId;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x170000E6 RID: 230
			// (get) Token: 0x06000210 RID: 528 RVA: 0x000034AC File Offset: 0x000016AC
			// (set) Token: 0x06000211 RID: 529 RVA: 0x000034B4 File Offset: 0x000016B4
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>ACL rule identifier.</summary>
			// Token: 0x170000E7 RID: 231
			// (get) Token: 0x06000212 RID: 530 RVA: 0x000034BD File Offset: 0x000016BD
			// (set) Token: 0x06000213 RID: 531 RVA: 0x000034C5 File Offset: 0x000016C5
			[RequestParameter("ruleId", RequestParameterType.Path)]
			public virtual string RuleId { get; private set; }

			/// <summary>Gets the method name.</summary>
			// Token: 0x170000E8 RID: 232
			// (get) Token: 0x06000214 RID: 532 RVA: 0x000034CE File Offset: 0x000016CE
			public override string MethodName
			{
				get
				{
					return "delete";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x170000E9 RID: 233
			// (get) Token: 0x06000215 RID: 533 RVA: 0x000034D5 File Offset: 0x000016D5
			public override string HttpMethod
			{
				get
				{
					return "DELETE";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x170000EA RID: 234
			// (get) Token: 0x06000216 RID: 534 RVA: 0x000034DC File Offset: 0x000016DC
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}/acl/{ruleId}";
				}
			}

			/// <summary>Initializes Delete parameter list.</summary>
			// Token: 0x06000217 RID: 535 RVA: 0x000034E4 File Offset: 0x000016E4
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
				base.RequestParameters.Add("ruleId", new Parameter
				{
					Name = "ruleId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
			}
		}

		/// <summary>Returns an access control rule.</summary>
		// Token: 0x0200002D RID: 45
		public class GetRequest : CalendarBaseServiceRequest<AclRule>
		{
			/// <summary>Constructs a new Get request.</summary>
			// Token: 0x06000218 RID: 536 RVA: 0x00003577 File Offset: 0x00001777
			public GetRequest(IClientService service, string calendarId, string ruleId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.RuleId = ruleId;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x170000EB RID: 235
			// (get) Token: 0x06000219 RID: 537 RVA: 0x00003594 File Offset: 0x00001794
			// (set) Token: 0x0600021A RID: 538 RVA: 0x0000359C File Offset: 0x0000179C
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>ACL rule identifier.</summary>
			// Token: 0x170000EC RID: 236
			// (get) Token: 0x0600021B RID: 539 RVA: 0x000035A5 File Offset: 0x000017A5
			// (set) Token: 0x0600021C RID: 540 RVA: 0x000035AD File Offset: 0x000017AD
			[RequestParameter("ruleId", RequestParameterType.Path)]
			public virtual string RuleId { get; private set; }

			/// <summary>Gets the method name.</summary>
			// Token: 0x170000ED RID: 237
			// (get) Token: 0x0600021D RID: 541 RVA: 0x000035B6 File Offset: 0x000017B6
			public override string MethodName
			{
				get
				{
					return "get";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x170000EE RID: 238
			// (get) Token: 0x0600021E RID: 542 RVA: 0x000035BD File Offset: 0x000017BD
			public override string HttpMethod
			{
				get
				{
					return "GET";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x170000EF RID: 239
			// (get) Token: 0x0600021F RID: 543 RVA: 0x000034DC File Offset: 0x000016DC
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}/acl/{ruleId}";
				}
			}

			/// <summary>Initializes Get parameter list.</summary>
			// Token: 0x06000220 RID: 544 RVA: 0x000035C4 File Offset: 0x000017C4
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
				base.RequestParameters.Add("ruleId", new Parameter
				{
					Name = "ruleId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
			}
		}

		/// <summary>Creates an access control rule.</summary>
		// Token: 0x0200002E RID: 46
		public class InsertRequest : CalendarBaseServiceRequest<AclRule>
		{
			/// <summary>Constructs a new Insert request.</summary>
			// Token: 0x06000221 RID: 545 RVA: 0x00003657 File Offset: 0x00001857
			public InsertRequest(IClientService service, AclRule body, string calendarId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.Body = body;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x170000F0 RID: 240
			// (get) Token: 0x06000222 RID: 546 RVA: 0x00003674 File Offset: 0x00001874
			// (set) Token: 0x06000223 RID: 547 RVA: 0x0000367C File Offset: 0x0000187C
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Gets or sets the body of this request.</summary>
			// Token: 0x170000F1 RID: 241
			// (get) Token: 0x06000224 RID: 548 RVA: 0x00003685 File Offset: 0x00001885
			// (set) Token: 0x06000225 RID: 549 RVA: 0x0000368D File Offset: 0x0000188D
			private AclRule Body { get; set; }

			/// <summary>Returns the body of the request.</summary>
			// Token: 0x06000226 RID: 550 RVA: 0x00003696 File Offset: 0x00001896
			protected override object GetBody()
			{
				return this.Body;
			}

			/// <summary>Gets the method name.</summary>
			// Token: 0x170000F2 RID: 242
			// (get) Token: 0x06000227 RID: 551 RVA: 0x0000369E File Offset: 0x0000189E
			public override string MethodName
			{
				get
				{
					return "insert";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x170000F3 RID: 243
			// (get) Token: 0x06000228 RID: 552 RVA: 0x000036A5 File Offset: 0x000018A5
			public override string HttpMethod
			{
				get
				{
					return "POST";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x170000F4 RID: 244
			// (get) Token: 0x06000229 RID: 553 RVA: 0x000036AC File Offset: 0x000018AC
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}/acl";
				}
			}

			/// <summary>Initializes Insert parameter list.</summary>
			// Token: 0x0600022A RID: 554 RVA: 0x000036B4 File Offset: 0x000018B4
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

		/// <summary>Returns the rules in the access control list for the calendar.</summary>
		// Token: 0x0200002F RID: 47
		public class ListRequest : CalendarBaseServiceRequest<Acl>
		{
			/// <summary>Constructs a new List request.</summary>
			// Token: 0x0600022B RID: 555 RVA: 0x00003707 File Offset: 0x00001907
			public ListRequest(IClientService service, string calendarId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x170000F5 RID: 245
			// (get) Token: 0x0600022C RID: 556 RVA: 0x0000371D File Offset: 0x0000191D
			// (set) Token: 0x0600022D RID: 557 RVA: 0x00003725 File Offset: 0x00001925
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Maximum number of entries returned on one result page. By default the value is 100 entries. The
			/// page size can never be larger than 250 entries. Optional.</summary>
			/// [minimum: 1]
			// Token: 0x170000F6 RID: 246
			// (get) Token: 0x0600022E RID: 558 RVA: 0x0000372E File Offset: 0x0000192E
			// (set) Token: 0x0600022F RID: 559 RVA: 0x00003736 File Offset: 0x00001936
			[RequestParameter("maxResults", RequestParameterType.Query)]
			public virtual int? MaxResults { get; set; }

			/// <summary>Token specifying which result page to return. Optional.</summary>
			// Token: 0x170000F7 RID: 247
			// (get) Token: 0x06000230 RID: 560 RVA: 0x0000373F File Offset: 0x0000193F
			// (set) Token: 0x06000231 RID: 561 RVA: 0x00003747 File Offset: 0x00001947
			[RequestParameter("pageToken", RequestParameterType.Query)]
			public virtual string PageToken { get; set; }

			/// <summary>Whether to include deleted ACLs in the result. Deleted ACLs are represented by role equal to
			/// "none". Deleted ACLs will always be included if syncToken is provided. Optional. The default is
			/// False.</summary>
			// Token: 0x170000F8 RID: 248
			// (get) Token: 0x06000232 RID: 562 RVA: 0x00003750 File Offset: 0x00001950
			// (set) Token: 0x06000233 RID: 563 RVA: 0x00003758 File Offset: 0x00001958
			[RequestParameter("showDeleted", RequestParameterType.Query)]
			public virtual bool? ShowDeleted { get; set; }

			/// <summary>Token obtained from the nextSyncToken field returned on the last page of results from the
			/// previous list request. It makes the result of this list request contain only entries that have changed
			/// since then. All entries deleted since the previous list request will always be in the result set and it
			/// is not allowed to set showDeleted to False. If the syncToken expires, the server will respond with a 410
			/// GONE response code and the client should clear its storage and perform a full synchronization without
			/// any syncToken. Learn more about incremental synchronization. Optional. The default is to return all
			/// entries.</summary>
			// Token: 0x170000F9 RID: 249
			// (get) Token: 0x06000234 RID: 564 RVA: 0x00003761 File Offset: 0x00001961
			// (set) Token: 0x06000235 RID: 565 RVA: 0x00003769 File Offset: 0x00001969
			[RequestParameter("syncToken", RequestParameterType.Query)]
			public virtual string SyncToken { get; set; }

			/// <summary>Gets the method name.</summary>
			// Token: 0x170000FA RID: 250
			// (get) Token: 0x06000236 RID: 566 RVA: 0x00003772 File Offset: 0x00001972
			public override string MethodName
			{
				get
				{
					return "list";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x170000FB RID: 251
			// (get) Token: 0x06000237 RID: 567 RVA: 0x000035BD File Offset: 0x000017BD
			public override string HttpMethod
			{
				get
				{
					return "GET";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x170000FC RID: 252
			// (get) Token: 0x06000238 RID: 568 RVA: 0x000036AC File Offset: 0x000018AC
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}/acl";
				}
			}

			/// <summary>Initializes List parameter list.</summary>
			// Token: 0x06000239 RID: 569 RVA: 0x0000377C File Offset: 0x0000197C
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
				base.RequestParameters.Add("showDeleted", new Parameter
				{
					Name = "showDeleted",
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

		/// <summary>Updates an access control rule. This method supports patch semantics.</summary>
		// Token: 0x02000030 RID: 48
		public class PatchRequest : CalendarBaseServiceRequest<AclRule>
		{
			/// <summary>Constructs a new Patch request.</summary>
			// Token: 0x0600023A RID: 570 RVA: 0x000038CF File Offset: 0x00001ACF
			public PatchRequest(IClientService service, AclRule body, string calendarId, string ruleId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.RuleId = ruleId;
				this.Body = body;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x170000FD RID: 253
			// (get) Token: 0x0600023B RID: 571 RVA: 0x000038F4 File Offset: 0x00001AF4
			// (set) Token: 0x0600023C RID: 572 RVA: 0x000038FC File Offset: 0x00001AFC
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>ACL rule identifier.</summary>
			// Token: 0x170000FE RID: 254
			// (get) Token: 0x0600023D RID: 573 RVA: 0x00003905 File Offset: 0x00001B05
			// (set) Token: 0x0600023E RID: 574 RVA: 0x0000390D File Offset: 0x00001B0D
			[RequestParameter("ruleId", RequestParameterType.Path)]
			public virtual string RuleId { get; private set; }

			/// <summary>Gets or sets the body of this request.</summary>
			// Token: 0x170000FF RID: 255
			// (get) Token: 0x0600023F RID: 575 RVA: 0x00003916 File Offset: 0x00001B16
			// (set) Token: 0x06000240 RID: 576 RVA: 0x0000391E File Offset: 0x00001B1E
			private AclRule Body { get; set; }

			/// <summary>Returns the body of the request.</summary>
			// Token: 0x06000241 RID: 577 RVA: 0x00003927 File Offset: 0x00001B27
			protected override object GetBody()
			{
				return this.Body;
			}

			/// <summary>Gets the method name.</summary>
			// Token: 0x17000100 RID: 256
			// (get) Token: 0x06000242 RID: 578 RVA: 0x0000392F File Offset: 0x00001B2F
			public override string MethodName
			{
				get
				{
					return "patch";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x17000101 RID: 257
			// (get) Token: 0x06000243 RID: 579 RVA: 0x00003936 File Offset: 0x00001B36
			public override string HttpMethod
			{
				get
				{
					return "PATCH";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x17000102 RID: 258
			// (get) Token: 0x06000244 RID: 580 RVA: 0x000034DC File Offset: 0x000016DC
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}/acl/{ruleId}";
				}
			}

			/// <summary>Initializes Patch parameter list.</summary>
			// Token: 0x06000245 RID: 581 RVA: 0x00003940 File Offset: 0x00001B40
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
				base.RequestParameters.Add("ruleId", new Parameter
				{
					Name = "ruleId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
			}
		}

		/// <summary>Updates an access control rule.</summary>
		// Token: 0x02000031 RID: 49
		public class UpdateRequest : CalendarBaseServiceRequest<AclRule>
		{
			/// <summary>Constructs a new Update request.</summary>
			// Token: 0x06000246 RID: 582 RVA: 0x000039D3 File Offset: 0x00001BD3
			public UpdateRequest(IClientService service, AclRule body, string calendarId, string ruleId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.RuleId = ruleId;
				this.Body = body;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x17000103 RID: 259
			// (get) Token: 0x06000247 RID: 583 RVA: 0x000039F8 File Offset: 0x00001BF8
			// (set) Token: 0x06000248 RID: 584 RVA: 0x00003A00 File Offset: 0x00001C00
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>ACL rule identifier.</summary>
			// Token: 0x17000104 RID: 260
			// (get) Token: 0x06000249 RID: 585 RVA: 0x00003A09 File Offset: 0x00001C09
			// (set) Token: 0x0600024A RID: 586 RVA: 0x00003A11 File Offset: 0x00001C11
			[RequestParameter("ruleId", RequestParameterType.Path)]
			public virtual string RuleId { get; private set; }

			/// <summary>Gets or sets the body of this request.</summary>
			// Token: 0x17000105 RID: 261
			// (get) Token: 0x0600024B RID: 587 RVA: 0x00003A1A File Offset: 0x00001C1A
			// (set) Token: 0x0600024C RID: 588 RVA: 0x00003A22 File Offset: 0x00001C22
			private AclRule Body { get; set; }

			/// <summary>Returns the body of the request.</summary>
			// Token: 0x0600024D RID: 589 RVA: 0x00003A2B File Offset: 0x00001C2B
			protected override object GetBody()
			{
				return this.Body;
			}

			/// <summary>Gets the method name.</summary>
			// Token: 0x17000106 RID: 262
			// (get) Token: 0x0600024E RID: 590 RVA: 0x00003A33 File Offset: 0x00001C33
			public override string MethodName
			{
				get
				{
					return "update";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x17000107 RID: 263
			// (get) Token: 0x0600024F RID: 591 RVA: 0x00003A3A File Offset: 0x00001C3A
			public override string HttpMethod
			{
				get
				{
					return "PUT";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x17000108 RID: 264
			// (get) Token: 0x06000250 RID: 592 RVA: 0x000034DC File Offset: 0x000016DC
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}/acl/{ruleId}";
				}
			}

			/// <summary>Initializes Update parameter list.</summary>
			// Token: 0x06000251 RID: 593 RVA: 0x00003A44 File Offset: 0x00001C44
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
				base.RequestParameters.Add("ruleId", new Parameter
				{
					Name = "ruleId",
					IsRequired = true,
					ParameterType = "path",
					DefaultValue = null,
					Pattern = null
				});
			}
		}

		/// <summary>Watch for changes to ACL resources.</summary>
		// Token: 0x02000032 RID: 50
		public class WatchRequest : CalendarBaseServiceRequest<Channel>
		{
			/// <summary>Constructs a new Watch request.</summary>
			// Token: 0x06000252 RID: 594 RVA: 0x00003AD7 File Offset: 0x00001CD7
			public WatchRequest(IClientService service, Channel body, string calendarId)
				: base(service)
			{
				this.CalendarId = calendarId;
				this.Body = body;
				this.InitParameters();
			}

			/// <summary>Calendar identifier. To retrieve calendar IDs call the calendarList.list method. If you want to
			/// access the primary calendar of the currently logged in user, use the "primary" keyword.</summary>
			// Token: 0x17000109 RID: 265
			// (get) Token: 0x06000253 RID: 595 RVA: 0x00003AF4 File Offset: 0x00001CF4
			// (set) Token: 0x06000254 RID: 596 RVA: 0x00003AFC File Offset: 0x00001CFC
			[RequestParameter("calendarId", RequestParameterType.Path)]
			public virtual string CalendarId { get; private set; }

			/// <summary>Maximum number of entries returned on one result page. By default the value is 100 entries. The
			/// page size can never be larger than 250 entries. Optional.</summary>
			/// [minimum: 1]
			// Token: 0x1700010A RID: 266
			// (get) Token: 0x06000255 RID: 597 RVA: 0x00003B05 File Offset: 0x00001D05
			// (set) Token: 0x06000256 RID: 598 RVA: 0x00003B0D File Offset: 0x00001D0D
			[RequestParameter("maxResults", RequestParameterType.Query)]
			public virtual int? MaxResults { get; set; }

			/// <summary>Token specifying which result page to return. Optional.</summary>
			// Token: 0x1700010B RID: 267
			// (get) Token: 0x06000257 RID: 599 RVA: 0x00003B16 File Offset: 0x00001D16
			// (set) Token: 0x06000258 RID: 600 RVA: 0x00003B1E File Offset: 0x00001D1E
			[RequestParameter("pageToken", RequestParameterType.Query)]
			public virtual string PageToken { get; set; }

			/// <summary>Whether to include deleted ACLs in the result. Deleted ACLs are represented by role equal to
			/// "none". Deleted ACLs will always be included if syncToken is provided. Optional. The default is
			/// False.</summary>
			// Token: 0x1700010C RID: 268
			// (get) Token: 0x06000259 RID: 601 RVA: 0x00003B27 File Offset: 0x00001D27
			// (set) Token: 0x0600025A RID: 602 RVA: 0x00003B2F File Offset: 0x00001D2F
			[RequestParameter("showDeleted", RequestParameterType.Query)]
			public virtual bool? ShowDeleted { get; set; }

			/// <summary>Token obtained from the nextSyncToken field returned on the last page of results from the
			/// previous list request. It makes the result of this list request contain only entries that have changed
			/// since then. All entries deleted since the previous list request will always be in the result set and it
			/// is not allowed to set showDeleted to False. If the syncToken expires, the server will respond with a 410
			/// GONE response code and the client should clear its storage and perform a full synchronization without
			/// any syncToken. Learn more about incremental synchronization. Optional. The default is to return all
			/// entries.</summary>
			// Token: 0x1700010D RID: 269
			// (get) Token: 0x0600025B RID: 603 RVA: 0x00003B38 File Offset: 0x00001D38
			// (set) Token: 0x0600025C RID: 604 RVA: 0x00003B40 File Offset: 0x00001D40
			[RequestParameter("syncToken", RequestParameterType.Query)]
			public virtual string SyncToken { get; set; }

			/// <summary>Gets or sets the body of this request.</summary>
			// Token: 0x1700010E RID: 270
			// (get) Token: 0x0600025D RID: 605 RVA: 0x00003B49 File Offset: 0x00001D49
			// (set) Token: 0x0600025E RID: 606 RVA: 0x00003B51 File Offset: 0x00001D51
			private Channel Body { get; set; }

			/// <summary>Returns the body of the request.</summary>
			// Token: 0x0600025F RID: 607 RVA: 0x00003B5A File Offset: 0x00001D5A
			protected override object GetBody()
			{
				return this.Body;
			}

			/// <summary>Gets the method name.</summary>
			// Token: 0x1700010F RID: 271
			// (get) Token: 0x06000260 RID: 608 RVA: 0x00003B62 File Offset: 0x00001D62
			public override string MethodName
			{
				get
				{
					return "watch";
				}
			}

			/// <summary>Gets the HTTP method.</summary>
			// Token: 0x17000110 RID: 272
			// (get) Token: 0x06000261 RID: 609 RVA: 0x000036A5 File Offset: 0x000018A5
			public override string HttpMethod
			{
				get
				{
					return "POST";
				}
			}

			/// <summary>Gets the REST path.</summary>
			// Token: 0x17000111 RID: 273
			// (get) Token: 0x06000262 RID: 610 RVA: 0x00003B69 File Offset: 0x00001D69
			public override string RestPath
			{
				get
				{
					return "calendars/{calendarId}/acl/watch";
				}
			}

			/// <summary>Initializes Watch parameter list.</summary>
			// Token: 0x06000263 RID: 611 RVA: 0x00003B70 File Offset: 0x00001D70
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
				base.RequestParameters.Add("showDeleted", new Parameter
				{
					Name = "showDeleted",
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
