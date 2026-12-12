using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Represents a collection of entity reference links (the result of a $links query).
	/// Might include an inline count and a next link.
	/// </summary>
	// Token: 0x0200025C RID: 604
	public sealed class ODataEntityReferenceLinks : ODataAnnotatable
	{
		/// <summary>Gets or sets the optional inline count of the $links collection.</summary>
		/// <returns>The optional inline count of the $links collection.</returns>
		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x060013FA RID: 5114 RVA: 0x0004B676 File Offset: 0x00049876
		// (set) Token: 0x060013FB RID: 5115 RVA: 0x0004B67E File Offset: 0x0004987E
		public long? Count { get; set; }

		/// <summary>Gets or sets the optional next link of the $links collection.</summary>
		/// <returns>The optional next link of the $links collection.</returns>
		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x060013FC RID: 5116 RVA: 0x0004B687 File Offset: 0x00049887
		// (set) Token: 0x060013FD RID: 5117 RVA: 0x0004B68F File Offset: 0x0004988F
		public Uri NextPageLink { get; set; }

		/// <summary>Gets or sets the enumerable of <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> instances representing the links of the referenced entities.</summary>
		/// <returns>The enumerable of <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" /> instances.</returns>
		/// <remarks>These links should be usable to retrieve or modify the referenced entities.</remarks>
		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x060013FE RID: 5118 RVA: 0x0004B698 File Offset: 0x00049898
		// (set) Token: 0x060013FF RID: 5119 RVA: 0x0004B6A0 File Offset: 0x000498A0
		public IEnumerable<ODataEntityReferenceLink> Links { get; set; }

		/// <summary>
		/// Provides additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataMessageWriter" /> for this <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLinks" />.
		/// </summary>
		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06001400 RID: 5120 RVA: 0x0004B6A9 File Offset: 0x000498A9
		// (set) Token: 0x06001401 RID: 5121 RVA: 0x0004B6B1 File Offset: 0x000498B1
		internal ODataEntityReferenceLinksSerializationInfo SerializationInfo
		{
			get
			{
				return this.serializationInfo;
			}
			set
			{
				this.serializationInfo = ODataEntityReferenceLinksSerializationInfo.Validate(value);
			}
		}

		/// <summary>
		/// Provides additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataMessageWriter" /> for this <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLinks" />.
		/// </summary>
		// Token: 0x0400071A RID: 1818
		private ODataEntityReferenceLinksSerializationInfo serializationInfo;
	}
}
