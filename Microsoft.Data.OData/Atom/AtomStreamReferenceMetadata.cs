using System;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Atom metadata for stream reference values.
	/// </summary>
	// Token: 0x02000226 RID: 550
	public sealed class AtomStreamReferenceMetadata : ODataAnnotatable
	{
		/// <summary>Gets or sets an Atom link metadata for the self link.</summary>
		/// <returns>An Atom link metadata for the self link.</returns>
		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x0600113E RID: 4414 RVA: 0x00040C43 File Offset: 0x0003EE43
		// (set) Token: 0x0600113F RID: 4415 RVA: 0x00040C4B File Offset: 0x0003EE4B
		public AtomLinkMetadata SelfLink { get; set; }

		/// <summary>Gets or sets an Atom link metadata for the edit link.</summary>
		/// <returns>An Atom link metadata for the edit link.</returns>
		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06001140 RID: 4416 RVA: 0x00040C54 File Offset: 0x0003EE54
		// (set) Token: 0x06001141 RID: 4417 RVA: 0x00040C5C File Offset: 0x0003EE5C
		public AtomLinkMetadata EditLink { get; set; }
	}
}
