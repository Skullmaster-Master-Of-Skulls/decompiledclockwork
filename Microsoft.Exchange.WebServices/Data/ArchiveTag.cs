using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the archive tag of an item or folder.
	/// </summary>
	// Token: 0x02000035 RID: 53
	public sealed class ArchiveTag : RetentionTagBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ArchiveTag" /> class.
		/// </summary>
		// Token: 0x06000263 RID: 611 RVA: 0x0000A180 File Offset: 0x00009180
		public ArchiveTag()
			: base("ArchiveTag")
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ArchiveTag" /> class.
		/// </summary>
		/// <param name="isExplicit">Is explicit.</param>
		/// <param name="retentionId">Retention id.</param>
		// Token: 0x06000264 RID: 612 RVA: 0x0000A18D File Offset: 0x0000918D
		public ArchiveTag(bool isExplicit, Guid retentionId)
			: this()
		{
			base.IsExplicit = isExplicit;
			base.RetentionId = retentionId;
		}
	}
}
