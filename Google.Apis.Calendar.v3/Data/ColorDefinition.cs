using System;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x02000013 RID: 19
	public class ColorDefinition : IDirectResponseSchema
	{
		/// <summary>The background color associated with this color definition.</summary>
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x000029D1 File Offset: 0x00000BD1
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x000029D9 File Offset: 0x00000BD9
		[JsonProperty("background")]
		public virtual string Background { get; set; }

		/// <summary>The foreground color that can be used to write on top of a background with 'background'
		/// color.</summary>
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x000029E2 File Offset: 0x00000BE2
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x000029EA File Offset: 0x00000BEA
		[JsonProperty("foreground")]
		public virtual string Foreground { get; set; }

		/// <summary>The ETag of the item.</summary>
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x000029F3 File Offset: 0x00000BF3
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x000029FB File Offset: 0x00000BFB
		public virtual string ETag { get; set; }
	}
}
