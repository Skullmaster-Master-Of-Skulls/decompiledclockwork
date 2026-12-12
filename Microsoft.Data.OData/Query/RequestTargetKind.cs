using System;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Provides values to describe the kind of thing targetted by a 
	/// client request.
	/// </summary>
	// Token: 0x0200005A RID: 90
	internal enum RequestTargetKind
	{
		/// <summary>Nothing specific is being requested.</summary>
		// Token: 0x0400008C RID: 140
		Nothing,
		/// <summary>A top-level directory of service capabilities.</summary>
		// Token: 0x0400008D RID: 141
		ServiceDirectory,
		/// <summary>Entity Resource is requested - it can be a collection or a single value.</summary>
		// Token: 0x0400008E RID: 142
		Resource,
		/// <summary>A single complex value is requested (eg: an Address).</summary>
		// Token: 0x0400008F RID: 143
		ComplexObject,
		/// <summary>A single value is requested (eg: a Picture property).</summary>
		// Token: 0x04000090 RID: 144
		Primitive,
		/// <summary>A single value is requested (eg: the raw stream of a Picture).</summary>
		// Token: 0x04000091 RID: 145
		PrimitiveValue,
		/// <summary>System metadata.</summary>
		// Token: 0x04000092 RID: 146
		Metadata,
		/// <summary>A data-service-defined operation that doesn't return anything.</summary>
		// Token: 0x04000093 RID: 147
		VoidOperation,
		/// <summary>The request is a batch request.</summary>
		// Token: 0x04000094 RID: 148
		Batch,
		/// <summary>An open property is requested.</summary>
		// Token: 0x04000095 RID: 149
		OpenProperty,
		/// <summary>An open property value is requested.</summary>
		// Token: 0x04000096 RID: 150
		OpenPropertyValue,
		/// <summary>A stream property value is requested.</summary>
		// Token: 0x04000097 RID: 151
		MediaResource,
		/// <summary>A single collection of primitive or complex values is requested.</summary>
		// Token: 0x04000098 RID: 152
		Collection
	}
}
