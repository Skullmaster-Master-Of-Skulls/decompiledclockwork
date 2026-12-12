using System;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Helper methods used by the OData writer for the JsonLight format.
	/// </summary>
	// Token: 0x020001B1 RID: 433
	internal static class ODataJsonLightWriterUtils
	{
		/// <summary>
		/// Writes the odata.type instance annotation with the specified type name.
		/// </summary>
		/// <param name="jsonWriter">The JSON writer to write to.</param>
		/// <param name="typeName">The type name to write.</param>
		// Token: 0x06000D72 RID: 3442 RVA: 0x0002E7FC File Offset: 0x0002C9FC
		internal static void WriteODataTypeInstanceAnnotation(IJsonWriter jsonWriter, string typeName)
		{
			jsonWriter.WriteName("odata.type");
			jsonWriter.WriteValue(typeName);
		}

		/// <summary>
		/// Writes the odata.type propert annotation for the specified property with the specified type name.
		/// </summary>
		/// <param name="jsonWriter">The JSON writer to write to.</param>
		/// <param name="propertyName">The name of the property for which to write the odata.type annotation.</param>
		/// <param name="typeName">The type name to write.</param>
		// Token: 0x06000D73 RID: 3443 RVA: 0x0002E810 File Offset: 0x0002CA10
		internal static void WriteODataTypePropertyAnnotation(IJsonWriter jsonWriter, string propertyName, string typeName)
		{
			jsonWriter.WritePropertyAnnotationName(propertyName, "odata.type");
			jsonWriter.WriteValue(typeName);
		}

		/// <summary>
		/// Writes the 'value' property name.
		/// </summary>
		/// <param name="jsonWriter">The JSON writer to write to.</param>
		// Token: 0x06000D74 RID: 3444 RVA: 0x0002E825 File Offset: 0x0002CA25
		internal static void WriteValuePropertyName(this IJsonWriter jsonWriter)
		{
			jsonWriter.WriteName("value");
		}

		/// <summary>
		/// Write a JSON property name which represents a property annotation.
		/// </summary>
		/// <param name="jsonWriter">The JSON writer to write to.</param>
		/// <param name="propertyName">The name of the property to annotate.</param>
		/// <param name="annotationName">The name of the annotation to write.</param>
		// Token: 0x06000D75 RID: 3445 RVA: 0x0002E832 File Offset: 0x0002CA32
		internal static void WritePropertyAnnotationName(this IJsonWriter jsonWriter, string propertyName, string annotationName)
		{
			jsonWriter.WriteName(propertyName + '@' + annotationName);
		}
	}
}
