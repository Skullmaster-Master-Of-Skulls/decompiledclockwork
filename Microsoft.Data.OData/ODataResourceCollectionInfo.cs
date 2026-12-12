using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class representing a resource collection in a workspace of a data service.
	/// </summary>
	// Token: 0x02000278 RID: 632
	public sealed class ODataResourceCollectionInfo : ODataAnnotatable
	{
		/// <summary>Gets or sets the URI representing the Unified Resource Locator (URL) to the collection.</summary>
		/// <returns>The URI representing the Unified Resource Locator (URL) to the collection.</returns>
		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x060014ED RID: 5357 RVA: 0x0004E22D File Offset: 0x0004C42D
		// (set) Token: 0x060014EE RID: 5358 RVA: 0x0004E235 File Offset: 0x0004C435
		public Uri Url { get; set; }

		/// <summary>Gets or sets the name of the collection; this is the entity set name in JSON and the HREF in Atom.</summary>
		/// <returns>The name of the collection.</returns>
		/// <remarks>
		/// This property is required when reading and writing the JSON light format, but has no meaning in the Verbose JSON format.
		/// If present in ATOM, it will be used to populate the title element.
		/// </remarks>
		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x060014EF RID: 5359 RVA: 0x0004E23E File Offset: 0x0004C43E
		// (set) Token: 0x060014F0 RID: 5360 RVA: 0x0004E246 File Offset: 0x0004C446
		public string Name { get; set; }
	}
}
