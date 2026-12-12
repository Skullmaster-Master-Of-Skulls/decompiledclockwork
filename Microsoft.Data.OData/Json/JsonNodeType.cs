using System;

namespace Microsoft.Data.OData.Json
{
	/// <summary>
	/// Enumeration of all JSON node type.
	/// </summary>
	// Token: 0x02000251 RID: 593
	internal enum JsonNodeType
	{
		/// <summary>
		/// No node - invalid value.
		/// </summary>
		// Token: 0x040006F2 RID: 1778
		None,
		/// <summary>
		/// Start of JSON object record, the { character.
		/// </summary>
		// Token: 0x040006F3 RID: 1779
		StartObject,
		/// <summary>
		/// End of JSON object record, the } character.
		/// </summary>
		// Token: 0x040006F4 RID: 1780
		EndObject,
		/// <summary>
		/// Start of JSON array, the [ character.
		/// </summary>
		// Token: 0x040006F5 RID: 1781
		StartArray,
		/// <summary>
		/// End of JSON array, the ] character.
		/// </summary>
		// Token: 0x040006F6 RID: 1782
		EndArray,
		/// <summary>
		/// Property, the name of the property (the value will be reported as a separate node or nodes)
		/// </summary>
		// Token: 0x040006F7 RID: 1783
		Property,
		/// <summary>
		/// Primitive value, that is either null, true, false, number or string.
		/// </summary>
		// Token: 0x040006F8 RID: 1784
		PrimitiveValue,
		/// <summary>
		/// End of input reached.
		/// </summary>
		// Token: 0x040006F9 RID: 1785
		EndOfInput
	}
}
