using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Enumeration representing the different kinds of payloads ODatLib can write.
	/// </summary>
	// Token: 0x02000277 RID: 631
	public enum ODataPayloadKind
	{
		/// <summary>Payload kind for a feed.</summary>
		// Token: 0x04000760 RID: 1888
		Feed,
		/// <summary>Payload kind for an entry.</summary>
		// Token: 0x04000761 RID: 1889
		Entry,
		/// <summary>Payload kind for a property.</summary>
		// Token: 0x04000762 RID: 1890
		Property,
		/// <summary>Payload kind for an entity reference link.</summary>
		// Token: 0x04000763 RID: 1891
		EntityReferenceLink,
		/// <summary>Payload kind for entity reference links.</summary>
		// Token: 0x04000764 RID: 1892
		EntityReferenceLinks,
		/// <summary>Payload kind for a raw value.</summary>
		// Token: 0x04000765 RID: 1893
		Value,
		/// <summary>Payload kind for a binary value.</summary>
		// Token: 0x04000766 RID: 1894
		BinaryValue,
		/// <summary>Payload kind for a collection.</summary>
		// Token: 0x04000767 RID: 1895
		Collection,
		/// <summary>Payload kind for a service document.</summary>
		// Token: 0x04000768 RID: 1896
		ServiceDocument,
		/// <summary>Payload kind for a metadata document.</summary>
		// Token: 0x04000769 RID: 1897
		MetadataDocument,
		/// <summary>Payload kind for an error.</summary>
		// Token: 0x0400076A RID: 1898
		Error,
		/// <summary>Payload kind for a batch.</summary>
		// Token: 0x0400076B RID: 1899
		Batch,
		/// <summary>Payload kind for parameters for a service action.</summary>
		// Token: 0x0400076C RID: 1900
		Parameter,
		/// <summary>Unknown format</summary>
		// Token: 0x0400076D RID: 1901
		Unsupported = 2147483647
	}
}
