using System;
using Google.Apis.Discovery;
using Google.Apis.Requests;
using Google.Apis.Services;
using Google.Apis.Util;

namespace Google.Apis.Calendar.v3
{
	/// <summary>A base abstract class for Calendar requests.</summary>
	// Token: 0x02000003 RID: 3
	public abstract class CalendarBaseServiceRequest<TResponse> : ClientServiceRequest<TResponse>
	{
		/// <summary>Constructs a new CalendarBaseServiceRequest instance.</summary>
		// Token: 0x06000012 RID: 18 RVA: 0x00002141 File Offset: 0x00000341
		protected CalendarBaseServiceRequest(IClientService service)
			: base(service)
		{
		}

		/// <summary>Data format for the response.</summary>
		/// [default: json]
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000013 RID: 19 RVA: 0x0000214A File Offset: 0x0000034A
		// (set) Token: 0x06000014 RID: 20 RVA: 0x00002152 File Offset: 0x00000352
		[RequestParameter("alt", RequestParameterType.Query)]
		public virtual CalendarBaseServiceRequest<TResponse>.AltEnum? Alt { get; set; }

		/// <summary>Selector specifying which fields to include in a partial response.</summary>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000015 RID: 21 RVA: 0x0000215B File Offset: 0x0000035B
		// (set) Token: 0x06000016 RID: 22 RVA: 0x00002163 File Offset: 0x00000363
		[RequestParameter("fields", RequestParameterType.Query)]
		public virtual string Fields { get; set; }

		/// <summary>API key. Your API key identifies your project and provides you with API access, quota, and reports.
		/// Required unless you provide an OAuth 2.0 token.</summary>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000017 RID: 23 RVA: 0x0000216C File Offset: 0x0000036C
		// (set) Token: 0x06000018 RID: 24 RVA: 0x00002174 File Offset: 0x00000374
		[RequestParameter("key", RequestParameterType.Query)]
		public virtual string Key { get; set; }

		/// <summary>OAuth 2.0 token for the current user.</summary>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000019 RID: 25 RVA: 0x0000217D File Offset: 0x0000037D
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00002185 File Offset: 0x00000385
		[RequestParameter("oauth_token", RequestParameterType.Query)]
		public virtual string OauthToken { get; set; }

		/// <summary>Returns response with indentations and line breaks.</summary>
		/// [default: true]
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600001B RID: 27 RVA: 0x0000218E File Offset: 0x0000038E
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00002196 File Offset: 0x00000396
		[RequestParameter("prettyPrint", RequestParameterType.Query)]
		public virtual bool? PrettyPrint { get; set; }

		/// <summary>Available to use for quota purposes for server-side applications. Can be any arbitrary string
		/// assigned to a user, but should not exceed 40 characters. Overrides userIp if both are provided.</summary>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600001D RID: 29 RVA: 0x0000219F File Offset: 0x0000039F
		// (set) Token: 0x0600001E RID: 30 RVA: 0x000021A7 File Offset: 0x000003A7
		[RequestParameter("quotaUser", RequestParameterType.Query)]
		public virtual string QuotaUser { get; set; }

		/// <summary>IP address of the site where the request originates. Use this if you want to enforce per-user
		/// limits.</summary>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600001F RID: 31 RVA: 0x000021B0 File Offset: 0x000003B0
		// (set) Token: 0x06000020 RID: 32 RVA: 0x000021B8 File Offset: 0x000003B8
		[RequestParameter("userIp", RequestParameterType.Query)]
		public virtual string UserIp { get; set; }

		/// <summary>Initializes Calendar parameter list.</summary>
		// Token: 0x06000021 RID: 33 RVA: 0x000021C4 File Offset: 0x000003C4
		protected override void InitParameters()
		{
			base.InitParameters();
			base.RequestParameters.Add("alt", new Parameter
			{
				Name = "alt",
				IsRequired = false,
				ParameterType = "query",
				DefaultValue = "json",
				Pattern = null
			});
			base.RequestParameters.Add("fields", new Parameter
			{
				Name = "fields",
				IsRequired = false,
				ParameterType = "query",
				DefaultValue = null,
				Pattern = null
			});
			base.RequestParameters.Add("key", new Parameter
			{
				Name = "key",
				IsRequired = false,
				ParameterType = "query",
				DefaultValue = null,
				Pattern = null
			});
			base.RequestParameters.Add("oauth_token", new Parameter
			{
				Name = "oauth_token",
				IsRequired = false,
				ParameterType = "query",
				DefaultValue = null,
				Pattern = null
			});
			base.RequestParameters.Add("prettyPrint", new Parameter
			{
				Name = "prettyPrint",
				IsRequired = false,
				ParameterType = "query",
				DefaultValue = "true",
				Pattern = null
			});
			base.RequestParameters.Add("quotaUser", new Parameter
			{
				Name = "quotaUser",
				IsRequired = false,
				ParameterType = "query",
				DefaultValue = null,
				Pattern = null
			});
			base.RequestParameters.Add("userIp", new Parameter
			{
				Name = "userIp",
				IsRequired = false,
				ParameterType = "query",
				DefaultValue = null,
				Pattern = null
			});
		}

		/// <summary>Data format for the response.</summary>
		// Token: 0x0200002B RID: 43
		public enum AltEnum
		{
			/// <summary>Responses with Content-Type of application/json</summary>
			// Token: 0x040000EA RID: 234
			[StringValue("json")]
			Json
		}
	}
}
