using System;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Atom metadata description of a content generator.
	/// </summary>
	// Token: 0x02000282 RID: 642
	public sealed class AtomGeneratorMetadata
	{
		/// <summary>Gets or sets the human readable name of the generator of the content.</summary>
		/// <returns>The human readable name of the generator of the content.</returns>
		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x0600155B RID: 5467 RVA: 0x0004E713 File Offset: 0x0004C913
		// (set) Token: 0x0600155C RID: 5468 RVA: 0x0004E71B File Offset: 0x0004C91B
		public string Name { get; set; }

		/// <summary>Gets or sets the (optional) URI describing the generator of the content.</summary>
		/// <returns>The (optional) URI describing the generator of the content.</returns>
		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x0600155D RID: 5469 RVA: 0x0004E724 File Offset: 0x0004C924
		// (set) Token: 0x0600155E RID: 5470 RVA: 0x0004E72C File Offset: 0x0004C92C
		public Uri Uri { get; set; }

		/// <summary>Gets or sets the (optional) version of the generator.</summary>
		/// <returns>The (optional) version of the generator.</returns>
		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x0600155F RID: 5471 RVA: 0x0004E735 File Offset: 0x0004C935
		// (set) Token: 0x06001560 RID: 5472 RVA: 0x0004E73D File Offset: 0x0004C93D
		public string Version { get; set; }
	}
}
