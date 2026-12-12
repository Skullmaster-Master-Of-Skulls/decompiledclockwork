using System;
using System.Collections.Generic;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x02000012 RID: 18
	public class Channel : IDirectResponseSchema
	{
		/// <summary>The address where notifications are delivered for this channel.</summary>
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00002916 File Offset: 0x00000B16
		// (set) Token: 0x060000AC RID: 172 RVA: 0x0000291E File Offset: 0x00000B1E
		[JsonProperty("address")]
		public virtual string Address { get; set; }

		/// <summary>Date and time of notification channel expiration, expressed as a Unix timestamp, in milliseconds.
		/// Optional.</summary>
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00002927 File Offset: 0x00000B27
		// (set) Token: 0x060000AE RID: 174 RVA: 0x0000292F File Offset: 0x00000B2F
		[JsonProperty("expiration")]
		public virtual long? Expiration { get; set; }

		/// <summary>A UUID or similar unique string that identifies this channel.</summary>
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00002938 File Offset: 0x00000B38
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00002940 File Offset: 0x00000B40
		[JsonProperty("id")]
		public virtual string Id { get; set; }

		/// <summary>Identifies this as a notification channel used to watch for changes to a resource. Value: the fixed
		/// string "api#channel".</summary>
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00002949 File Offset: 0x00000B49
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x00002951 File Offset: 0x00000B51
		[JsonProperty("kind")]
		public virtual string Kind { get; set; }

		/// <summary>Additional parameters controlling delivery channel behavior. Optional.</summary>
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x0000295A File Offset: 0x00000B5A
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x00002962 File Offset: 0x00000B62
		[JsonProperty("params")]
		public virtual IDictionary<string, string> Params__ { get; set; }

		/// <summary>A Boolean value to indicate whether payload is wanted. Optional.</summary>
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x0000296B File Offset: 0x00000B6B
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00002973 File Offset: 0x00000B73
		[JsonProperty("payload")]
		public virtual bool? Payload { get; set; }

		/// <summary>An opaque ID that identifies the resource being watched on this channel. Stable across different
		/// API versions.</summary>
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x0000297C File Offset: 0x00000B7C
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00002984 File Offset: 0x00000B84
		[JsonProperty("resourceId")]
		public virtual string ResourceId { get; set; }

		/// <summary>A version-specific identifier for the watched resource.</summary>
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x0000298D File Offset: 0x00000B8D
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00002995 File Offset: 0x00000B95
		[JsonProperty("resourceUri")]
		public virtual string ResourceUri { get; set; }

		/// <summary>An arbitrary string delivered to the target address with each notification delivered over this
		/// channel. Optional.</summary>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000BB RID: 187 RVA: 0x0000299E File Offset: 0x00000B9E
		// (set) Token: 0x060000BC RID: 188 RVA: 0x000029A6 File Offset: 0x00000BA6
		[JsonProperty("token")]
		public virtual string Token { get; set; }

		/// <summary>The type of delivery mechanism used for this channel.</summary>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000BD RID: 189 RVA: 0x000029AF File Offset: 0x00000BAF
		// (set) Token: 0x060000BE RID: 190 RVA: 0x000029B7 File Offset: 0x00000BB7
		[JsonProperty("type")]
		public virtual string Type { get; set; }

		/// <summary>The ETag of the item.</summary>
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000029C0 File Offset: 0x00000BC0
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x000029C8 File Offset: 0x00000BC8
		public virtual string ETag { get; set; }
	}
}
