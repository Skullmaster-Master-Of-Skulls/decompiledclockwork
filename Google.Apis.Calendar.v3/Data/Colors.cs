using System;
using System.Collections.Generic;
using Google.Apis.Requests;
using Google.Apis.Util;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x02000014 RID: 20
	public class Colors : IDirectResponseSchema
	{
		/// <summary>A global palette of calendar colors, mapping from the color ID to its definition. A
		/// calendarListEntry resource refers to one of these color IDs in its color field. Read-only.</summary>
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00002A04 File Offset: 0x00000C04
		// (set) Token: 0x060000CA RID: 202 RVA: 0x00002A0C File Offset: 0x00000C0C
		[JsonProperty("calendar")]
		public virtual IDictionary<string, ColorDefinition> Calendar { get; set; }

		/// <summary>A global palette of event colors, mapping from the color ID to its definition. An event resource
		/// may refer to one of these color IDs in its color field. Read-only.</summary>
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00002A15 File Offset: 0x00000C15
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00002A1D File Offset: 0x00000C1D
		[JsonProperty("event")]
		public virtual IDictionary<string, ColorDefinition> Event__ { get; set; }

		/// <summary>Type of the resource ("calendar#colors").</summary>
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00002A26 File Offset: 0x00000C26
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00002A2E File Offset: 0x00000C2E
		[JsonProperty("kind")]
		public virtual string Kind { get; set; }

		/// <summary>Last modification time of the color palette (as a RFC3339 timestamp). Read-only.</summary>
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00002A37 File Offset: 0x00000C37
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00002A3F File Offset: 0x00000C3F
		[JsonProperty("updated")]
		public virtual string UpdatedRaw { get; set; }

		/// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Calendar.v3.Data.Colors.UpdatedRaw" />.</summary>
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00002A48 File Offset: 0x00000C48
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00002A55 File Offset: 0x00000C55
		[JsonIgnore]
		public virtual DateTime? Updated
		{
			get
			{
				return Utilities.GetDateTimeFromString(this.UpdatedRaw);
			}
			set
			{
				this.UpdatedRaw = Utilities.GetStringFromDateTime(value);
			}
		}

		/// <summary>The ETag of the item.</summary>
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00002A63 File Offset: 0x00000C63
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00002A6B File Offset: 0x00000C6B
		public virtual string ETag { get; set; }
	}
}
