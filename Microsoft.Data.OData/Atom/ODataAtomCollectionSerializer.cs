using System;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// OData ATOM serializer for collections.
	/// </summary>
	// Token: 0x020000F2 RID: 242
	internal sealed class ODataAtomCollectionSerializer : ODataAtomPropertyAndValueSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomOutputContext">The output context to write to.</param>
		// Token: 0x06000625 RID: 1573 RVA: 0x00015EF5 File Offset: 0x000140F5
		internal ODataAtomCollectionSerializer(ODataAtomOutputContext atomOutputContext)
			: base(atomOutputContext)
		{
		}
	}
}
