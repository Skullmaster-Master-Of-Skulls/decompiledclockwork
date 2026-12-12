using System;
using Google.Apis.Requests;
using Google.Apis.Util;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x02000029 RID: 41
	public class TimePeriod : IDirectResponseSchema
	{
		/// <summary>The (exclusive) end of the time period.</summary>
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000202 RID: 514 RVA: 0x00003410 File Offset: 0x00001610
		// (set) Token: 0x06000203 RID: 515 RVA: 0x00003418 File Offset: 0x00001618
		[JsonProperty("end")]
		public virtual string EndRaw { get; set; }

		/// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Calendar.v3.Data.TimePeriod.EndRaw" />.</summary>
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000204 RID: 516 RVA: 0x00003421 File Offset: 0x00001621
		// (set) Token: 0x06000205 RID: 517 RVA: 0x0000342E File Offset: 0x0000162E
		[JsonIgnore]
		public virtual DateTime? End
		{
			get
			{
				return Utilities.GetDateTimeFromString(this.EndRaw);
			}
			set
			{
				this.EndRaw = Utilities.GetStringFromDateTime(value);
			}
		}

		/// <summary>The (inclusive) start of the time period.</summary>
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000206 RID: 518 RVA: 0x0000343C File Offset: 0x0000163C
		// (set) Token: 0x06000207 RID: 519 RVA: 0x00003444 File Offset: 0x00001644
		[JsonProperty("start")]
		public virtual string StartRaw { get; set; }

		/// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Calendar.v3.Data.TimePeriod.StartRaw" />.</summary>
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000208 RID: 520 RVA: 0x0000344D File Offset: 0x0000164D
		// (set) Token: 0x06000209 RID: 521 RVA: 0x0000345A File Offset: 0x0000165A
		[JsonIgnore]
		public virtual DateTime? Start
		{
			get
			{
				return Utilities.GetDateTimeFromString(this.StartRaw);
			}
			set
			{
				this.StartRaw = Utilities.GetStringFromDateTime(value);
			}
		}

		/// <summary>The ETag of the item.</summary>
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600020A RID: 522 RVA: 0x00003468 File Offset: 0x00001668
		// (set) Token: 0x0600020B RID: 523 RVA: 0x00003470 File Offset: 0x00001670
		public virtual string ETag { get; set; }
	}
}
