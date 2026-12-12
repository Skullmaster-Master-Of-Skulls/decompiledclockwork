using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Google.Apis.Auth
{
	/// <summary>
	/// JSON Web Token (JWT) implementation as specified in 
	/// http://tools.ietf.org/html/draft-ietf-oauth-json-web-token-08.
	/// </summary>
	// Token: 0x02000003 RID: 3
	public class JsonWebToken
	{
		/// <summary>
		/// JWT Header as specified in http://tools.ietf.org/html/draft-ietf-oauth-json-web-token-08#section-5.
		/// </summary>
		// Token: 0x02000027 RID: 39
		public class Header
		{
			/// <summary>
			/// Gets or sets type header parameter used to declare the type of this object or <c>null</c>.
			/// </summary>
			// Token: 0x17000058 RID: 88
			// (get) Token: 0x060000EF RID: 239 RVA: 0x0000353F File Offset: 0x0000173F
			// (set) Token: 0x060000F0 RID: 240 RVA: 0x00003547 File Offset: 0x00001747
			[JsonProperty("typ")]
			public string Type { get; set; }

			/// <summary>
			/// Gets or sets content type header parameter used to declare structural information about the JWT or 
			/// <c>null</c>.
			/// </summary>
			// Token: 0x17000059 RID: 89
			// (get) Token: 0x060000F1 RID: 241 RVA: 0x00003550 File Offset: 0x00001750
			// (set) Token: 0x060000F2 RID: 242 RVA: 0x00003558 File Offset: 0x00001758
			[JsonProperty("cty")]
			public string ContentType { get; set; }
		}

		/// <summary>
		/// JWT Payload as specified in http://tools.ietf.org/html/draft-ietf-oauth-json-web-token-08#section-4.1.
		/// </summary>
		// Token: 0x02000028 RID: 40
		public class Payload
		{
			/// <summary>
			/// Gets or sets issuer claim that identifies the principal that issued the JWT or <c>null</c>.
			/// </summary>
			// Token: 0x1700005A RID: 90
			// (get) Token: 0x060000F4 RID: 244 RVA: 0x00003561 File Offset: 0x00001761
			// (set) Token: 0x060000F5 RID: 245 RVA: 0x00003569 File Offset: 0x00001769
			[JsonProperty("iss")]
			public string Issuer { get; set; }

			/// <summary>
			/// Gets or sets subject claim identifying the principal that is the subject of the JWT or <c>null</c>.
			/// </summary>
			// Token: 0x1700005B RID: 91
			// (get) Token: 0x060000F6 RID: 246 RVA: 0x00003572 File Offset: 0x00001772
			// (set) Token: 0x060000F7 RID: 247 RVA: 0x0000357A File Offset: 0x0000177A
			[JsonProperty("sub")]
			public string Subject { get; set; }

			/// <summary>
			/// Gets or sets audience claim that identifies the audience that the JWT is intended for (should either be
			/// a string or list) or <c>null</c>.
			/// </summary>
			// Token: 0x1700005C RID: 92
			// (get) Token: 0x060000F8 RID: 248 RVA: 0x00003583 File Offset: 0x00001783
			// (set) Token: 0x060000F9 RID: 249 RVA: 0x0000358B File Offset: 0x0000178B
			[JsonProperty("aud")]
			public object Audience { get; set; }

			/// <summary>
			/// Gets or sets expiration time claim that identifies the expiration time (in seconds) on or after which 
			/// the token MUST NOT be accepted for processing or <c>null</c>.
			/// </summary>
			// Token: 0x1700005D RID: 93
			// (get) Token: 0x060000FA RID: 250 RVA: 0x00003594 File Offset: 0x00001794
			// (set) Token: 0x060000FB RID: 251 RVA: 0x0000359C File Offset: 0x0000179C
			[JsonProperty("exp")]
			public long? ExpirationTimeSeconds { get; set; }

			/// <summary>
			/// Gets or sets not before claim that identifies the time (in seconds) before which the token MUST NOT be
			/// accepted for processing or <c>null</c>.
			/// </summary>
			// Token: 0x1700005E RID: 94
			// (get) Token: 0x060000FC RID: 252 RVA: 0x000035A5 File Offset: 0x000017A5
			// (set) Token: 0x060000FD RID: 253 RVA: 0x000035AD File Offset: 0x000017AD
			[JsonProperty("nbf")]
			public long? NotBeforeTimeSeconds { get; set; }

			/// <summary>
			/// Gets or sets issued at claim that identifies the time (in seconds) at which the JWT was issued or 
			/// <c>null</c>.
			/// </summary>
			// Token: 0x1700005F RID: 95
			// (get) Token: 0x060000FE RID: 254 RVA: 0x000035B6 File Offset: 0x000017B6
			// (set) Token: 0x060000FF RID: 255 RVA: 0x000035BE File Offset: 0x000017BE
			[JsonProperty("iat")]
			public long? IssuedAtTimeSeconds { get; set; }

			/// <summary>
			/// Gets or sets JWT ID claim that provides a unique identifier for the JWT or <c>null</c>.
			/// </summary>
			// Token: 0x17000060 RID: 96
			// (get) Token: 0x06000100 RID: 256 RVA: 0x000035C7 File Offset: 0x000017C7
			// (set) Token: 0x06000101 RID: 257 RVA: 0x000035CF File Offset: 0x000017CF
			[JsonProperty("jti")]
			public string JwtId { get; set; }

			/// <summary>
			/// Gets or sets type claim that is used to declare a type for the contents of this JWT Claims Set or 
			/// <c>null</c>.
			/// </summary>
			// Token: 0x17000061 RID: 97
			// (get) Token: 0x06000102 RID: 258 RVA: 0x000035D8 File Offset: 0x000017D8
			// (set) Token: 0x06000103 RID: 259 RVA: 0x000035E0 File Offset: 0x000017E0
			[JsonProperty("typ")]
			public string Type { get; set; }

			/// <summary>Gets the audience property as a list.</summary>
			// Token: 0x17000062 RID: 98
			// (get) Token: 0x06000104 RID: 260 RVA: 0x000035EC File Offset: 0x000017EC
			[JsonIgnore]
			public IEnumerable<string> AudienceAsList
			{
				get
				{
					List<string> list = this.Audience as List<string>;
					if (list != null)
					{
						return list;
					}
					List<string> list2 = new List<string>();
					string text = this.Audience as string;
					if (text != null)
					{
						list2.Add(text);
					}
					return list2;
				}
			}
		}
	}
}
