using System;

namespace Microsoft.Data.OData.Query.Metadata
{
	/// <summary>
	/// Annotation to hold information for a particular property.
	/// </summary>
	// Token: 0x020000A2 RID: 162
	internal sealed class ODataQueryEdmPropertyAnnotation
	{
		/// <summary>
		/// true if reflection over the property is allowed; otherwise false.
		/// </summary>
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x0000BE25 File Offset: 0x0000A025
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x0000BE2D File Offset: 0x0000A02D
		public bool CanReflectOnProperty { get; set; }
	}
}
