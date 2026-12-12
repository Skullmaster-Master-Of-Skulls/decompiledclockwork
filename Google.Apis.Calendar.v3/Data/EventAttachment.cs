using System;
using Google.Apis.Requests;
using Newtonsoft.Json;

namespace Google.Apis.Calendar.v3.Data
{
	// Token: 0x02000019 RID: 25
	public class EventAttachment : IDirectResponseSchema
	{
		/// <summary>ID of the attached file. Read-only. For Google Drive files, this is the ID of the corresponding
		/// Files resource entry in the Drive API.</summary>
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00002DEB File Offset: 0x00000FEB
		// (set) Token: 0x06000141 RID: 321 RVA: 0x00002DF3 File Offset: 0x00000FF3
		[JsonProperty("fileId")]
		public virtual string FileId { get; set; }

		/// <summary>URL link to the attachment. For adding Google Drive file attachments use the same format as in
		/// alternateLink property of the Files resource in the Drive API.</summary>
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00002DFC File Offset: 0x00000FFC
		// (set) Token: 0x06000143 RID: 323 RVA: 0x00002E04 File Offset: 0x00001004
		[JsonProperty("fileUrl")]
		public virtual string FileUrl { get; set; }

		/// <summary>URL link to the attachment's icon. Read-only.</summary>
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00002E0D File Offset: 0x0000100D
		// (set) Token: 0x06000145 RID: 325 RVA: 0x00002E15 File Offset: 0x00001015
		[JsonProperty("iconLink")]
		public virtual string IconLink { get; set; }

		/// <summary>Internet media type (MIME type) of the attachment.</summary>
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00002E1E File Offset: 0x0000101E
		// (set) Token: 0x06000147 RID: 327 RVA: 0x00002E26 File Offset: 0x00001026
		[JsonProperty("mimeType")]
		public virtual string MimeType { get; set; }

		/// <summary>Attachment title.</summary>
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00002E2F File Offset: 0x0000102F
		// (set) Token: 0x06000149 RID: 329 RVA: 0x00002E37 File Offset: 0x00001037
		[JsonProperty("title")]
		public virtual string Title { get; set; }

		/// <summary>The ETag of the item.</summary>
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00002E40 File Offset: 0x00001040
		// (set) Token: 0x0600014B RID: 331 RVA: 0x00002E48 File Offset: 0x00001048
		public virtual string ETag { get; set; }
	}
}
