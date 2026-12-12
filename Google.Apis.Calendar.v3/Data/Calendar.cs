using System;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x0200000E RID: 14
	public class Calendar : IDirectResponseSchema
	{
		/// <summary>Description of the calendar. Optional.</summary>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000065 RID: 101 RVA: 0x000026E5 File Offset: 0x000008E5
		// (set) Token: 0x06000066 RID: 102 RVA: 0x000026ED File Offset: 0x000008ED
		[JsonProperty("description")]
		public virtual string Description { get; set; }

		/// <summary>ETag of the resource.</summary>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000067 RID: 103 RVA: 0x000026F6 File Offset: 0x000008F6
		// (set) Token: 0x06000068 RID: 104 RVA: 0x000026FE File Offset: 0x000008FE
		[JsonProperty("etag")]
		public virtual string ETag { get; set; }

		/// <summary>Identifier of the calendar. To retrieve IDs call the calendarList.list() method.</summary>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00002707 File Offset: 0x00000907
		// (set) Token: 0x0600006A RID: 106 RVA: 0x0000270F File Offset: 0x0000090F
		[JsonProperty("id")]
		public virtual string Id { get; set; }

		/// <summary>Type of the resource ("calendar#calendar").</summary>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00002718 File Offset: 0x00000918
		// (set) Token: 0x0600006C RID: 108 RVA: 0x00002720 File Offset: 0x00000920
		[JsonProperty("kind")]
		public virtual string Kind { get; set; }

		/// <summary>Geographic location of the calendar as free-form text. Optional.</summary>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00002729 File Offset: 0x00000929
		// (set) Token: 0x0600006E RID: 110 RVA: 0x00002731 File Offset: 0x00000931
		[JsonProperty("location")]
		public virtual string Location { get; set; }

		/// <summary>Title of the calendar.</summary>
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600006F RID: 111 RVA: 0x0000273A File Offset: 0x0000093A
		// (set) Token: 0x06000070 RID: 112 RVA: 0x00002742 File Offset: 0x00000942
		[JsonProperty("summary")]
		public virtual string Summary { get; set; }

		/// <summary>The time zone of the calendar. (Formatted as an IANA Time Zone Database name, e.g.
		/// "Europe/Zurich".) Optional.</summary>
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000071 RID: 113 RVA: 0x0000274B File Offset: 0x0000094B
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00002753 File Offset: 0x00000953
		[JsonProperty("timeZone")]
		public virtual string TimeZone { get; set; }
	}
}
