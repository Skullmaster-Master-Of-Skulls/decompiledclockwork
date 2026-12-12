using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class to provide additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataWriter" /> for an <see cref="T:Microsoft.Data.OData.ODataProperty" />.
	/// </summary>
	// Token: 0x0200011F RID: 287
	public sealed class ODataPropertySerializationInfo
	{
		/// <summary>
		/// The kind of the property
		/// </summary>
		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060007AF RID: 1967 RVA: 0x00019CBA File Offset: 0x00017EBA
		// (set) Token: 0x060007B0 RID: 1968 RVA: 0x00019CC2 File Offset: 0x00017EC2
		public ODataPropertyKind PropertyKind { get; set; }
	}
}
