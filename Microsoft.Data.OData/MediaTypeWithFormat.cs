using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// A helper class to associate a <see cref="T:Microsoft.Data.OData.ODataFormat" /> with a media type.
	/// </summary>
	// Token: 0x020001B4 RID: 436
	internal sealed class MediaTypeWithFormat
	{
		/// <summary>The media type.</summary>
		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000D85 RID: 3461 RVA: 0x0002F4E6 File Offset: 0x0002D6E6
		// (set) Token: 0x06000D86 RID: 3462 RVA: 0x0002F4EE File Offset: 0x0002D6EE
		public MediaType MediaType { get; set; }

		/// <summary>
		/// The <see cref="T:Microsoft.Data.OData.ODataFormat" /> for this media type.
		/// </summary>
		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000D87 RID: 3463 RVA: 0x0002F4F7 File Offset: 0x0002D6F7
		// (set) Token: 0x06000D88 RID: 3464 RVA: 0x0002F4FF File Offset: 0x0002D6FF
		public ODataFormat Format { get; set; }
	}
}
