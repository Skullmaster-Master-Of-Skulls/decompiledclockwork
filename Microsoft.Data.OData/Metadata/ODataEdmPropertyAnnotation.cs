using System;

namespace Microsoft.Data.OData.Metadata
{
	/// <summary>Represents an annotation to hold information for a particular property.</summary>
	// Token: 0x020001FD RID: 509
	public sealed class ODataEdmPropertyAnnotation
	{
		/// <summary> Gets the behavior for readers when reading property with null value. </summary>
		/// <returns>The behavior for readers when reading property with null value.</returns>
		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000F82 RID: 3970 RVA: 0x00037E4B File Offset: 0x0003604B
		// (set) Token: 0x06000F83 RID: 3971 RVA: 0x00037E53 File Offset: 0x00036053
		public ODataNullValueBehaviorKind NullValueReadBehaviorKind { get; set; }
	}
}
