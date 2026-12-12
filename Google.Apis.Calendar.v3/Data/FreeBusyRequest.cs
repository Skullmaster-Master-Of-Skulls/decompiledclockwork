using System;
using System.Collections.Generic;
using Google.Apis.Requests;
using Google.Apis.Util;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x02000021 RID: 33
	public class FreeBusyRequest : IDirectResponseSchema
	{
		/// <summary>Maximal number of calendars for which FreeBusy information is to be provided. Optional.</summary>
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x0000310D File Offset: 0x0000130D
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x00003115 File Offset: 0x00001315
		[JsonProperty("calendarExpansionMax")]
		public virtual int? CalendarExpansionMax { get; set; }

		/// <summary>Maximal number of calendar identifiers to be provided for a single group. Optional. An error will
		/// be returned for a group with more members than this value.</summary>
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x0000311E File Offset: 0x0000131E
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x00003126 File Offset: 0x00001326
		[JsonProperty("groupExpansionMax")]
		public virtual int? GroupExpansionMax { get; set; }

		/// <summary>List of calendars and/or groups to query.</summary>
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x0000312F File Offset: 0x0000132F
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x00003137 File Offset: 0x00001337
		[JsonProperty("items")]
		public virtual IList<FreeBusyRequestItem> Items { get; set; }

		/// <summary>The end of the interval for the query.</summary>
		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00003140 File Offset: 0x00001340
		// (set) Token: 0x060001AB RID: 427 RVA: 0x00003148 File Offset: 0x00001348
		[JsonProperty("timeMax")]
		public virtual string TimeMaxRaw { get; set; }

		/// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Calendar.v3.Data.FreeBusyRequest.TimeMaxRaw" />.</summary>
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00003151 File Offset: 0x00001351
		// (set) Token: 0x060001AD RID: 429 RVA: 0x0000315E File Offset: 0x0000135E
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

		/// <summary>The start of the interval for the query.</summary>
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060001AE RID: 430 RVA: 0x0000316C File Offset: 0x0000136C
		// (set) Token: 0x060001AF RID: 431 RVA: 0x00003174 File Offset: 0x00001374
		[JsonProperty("timeMin")]
		public virtual string TimeMinRaw { get; set; }

		/// <summary><seealso cref="T:System.DateTime" /> representation of <see cref="P:Google.Apis.Calendar.v3.Data.FreeBusyRequest.TimeMinRaw" />.</summary>
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x0000317D File Offset: 0x0000137D
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x0000318A File Offset: 0x0000138A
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

		/// <summary>Time zone used in the response. Optional. The default is UTC.</summary>
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00003198 File Offset: 0x00001398
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x000031A0 File Offset: 0x000013A0
		[JsonProperty("timeZone")]
		public virtual string TimeZone { get; set; }

		/// <summary>The ETag of the item.</summary>
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x000031A9 File Offset: 0x000013A9
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x000031B1 File Offset: 0x000013B1
		public virtual string ETag { get; set; }
	}
}
