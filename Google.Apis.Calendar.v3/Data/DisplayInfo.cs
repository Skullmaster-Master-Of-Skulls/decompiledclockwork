using System;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x02000016 RID: 22
	public class DisplayInfo : IDirectResponseSchema
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00002AA7 File Offset: 0x00000CA7
		// (set) Token: 0x060000DE RID: 222 RVA: 0x00002AAF File Offset: 0x00000CAF
		[JsonProperty("appIconUrl")]
		public virtual string AppIconUrl { get; set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00002AB8 File Offset: 0x00000CB8
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00002AC0 File Offset: 0x00000CC0
		[JsonProperty("appShortTitle")]
		public virtual string AppShortTitle { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00002AC9 File Offset: 0x00000CC9
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00002AD1 File Offset: 0x00000CD1
		[JsonProperty("appTitle")]
		public virtual string AppTitle { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00002ADA File Offset: 0x00000CDA
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00002AE2 File Offset: 0x00000CE2
		[JsonProperty("linkShortTitle")]
		public virtual string LinkShortTitle { get; set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00002AEB File Offset: 0x00000CEB
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00002AF3 File Offset: 0x00000CF3
		[JsonProperty("linkTitle")]
		public virtual string LinkTitle { get; set; }

		/// <summary>The ETag of the item.</summary>
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00002AFC File Offset: 0x00000CFC
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x00002B04 File Offset: 0x00000D04
		public virtual string ETag { get; set; }
	}
}
