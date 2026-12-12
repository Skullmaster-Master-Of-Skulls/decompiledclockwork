using System;
using System.Collections.Generic;
using Google.Apis.Requests;
using Google.Apis.Util;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x02000023 RID: 35
	public class FreeBusyResponse : IDirectResponseSchema
	{
		/// <summary>List of free/busy information for calendars.</summary>
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060001BC RID: 444 RVA: 0x000031DC File Offset: 0x000013DC
		// (set) Token: 0x060001BD RID: 445 RVA: 0x000031E4 File Offset: 0x000013E4
		[JsonProperty("calendars")]
		public virtual IDictionary<string, FreeBusyCalendar> Calendars { get; set; }

		/// <summary>Expansion of groups.</summary>
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060001BE RID: 446 RVA: 0x000031ED File Offset: 0x000013ED
		// (set) Token: 0x060001BF RID: 447 RVA: 0x000031F5 File Offset: 0x000013F5
		[JsonProperty("groups")]
		public virtual IDictionary<string, FreeBusyGroup> Groups { get; set; }

		/// <summary>Type of the resource ("calendar#freeBusy").</summary>
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x000031FE File Offset: 0x000013FE
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x00003206 File Offset: 0x00001406
		[JsonProperty("kind")]
		public virtual string Kind { get; set; }

		/// <summary>The end of the interval.</summary>
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x0000320F File Offset: 0x0000140F
		// (set) Token: 0x060001C3 RID: 451 RVA: 0x00003217 File Offset: 0x00001417
		[JsonProperty("timeMax")]
		public virtual string TimeMaxRaw { get; set; }

		/// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Calendar.v3.Data.FreeBusyResponse.TimeMaxRaw" />.</summary>
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x00003220 File Offset: 0x00001420
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x0000322D File Offset: 0x0000142D
		[JsonIgnore]
		public virtual DateTime? TimeMax
		{
			get
			{
				return Utilities.GetDateTimeFromString(this.TimeMaxRaw);
			}
			set
			{
				this.TimeMaxRaw = Utilities.GetStringFromDateTime(value);
			}
		}

		/// <summary>The start of the interval.</summary>
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x0000323B File Offset: 0x0000143B
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x00003243 File Offset: 0x00001443
		[JsonProperty("timeMin")]
		public virtual string TimeMinRaw { get; set; }

		/// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Calendar.v3.Data.FreeBusyResponse.TimeMinRaw" />.</summary>
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0000324C File Offset: 0x0000144C
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x00003259 File Offset: 0x00001459
		[JsonIgnore]
		public virtual DateTime? TimeMin
		{
			get
			{
				return Utilities.GetDateTimeFromString(this.TimeMinRaw);
			}
			set
			{
				this.TimeMinRaw = Utilities.GetStringFromDateTime(value);
			}
		}

		/// <summary>The ETag of the item.</summary>
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00003267 File Offset: 0x00001467
		// (set) Token: 0x060001CB RID: 459 RVA: 0x0000326F File Offset: 0x0000146F
		public virtual string ETag { get; set; }
	}
}
