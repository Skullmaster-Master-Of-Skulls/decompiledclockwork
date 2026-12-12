using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Class responsible for determining the type name that should be written on the wire for entries and values in JSON full metadata mode.
	/// </summary>
	// Token: 0x0200010F RID: 271
	internal sealed class JsonFullMetadataTypeNameOracle : JsonLightTypeNameOracle
	{
		/// <summary>
		/// Determines the entity type name to write to the payload.
		/// </summary>
		/// <param name="expectedTypeName">The expected type name, e.g. the base type of the set or the nav prop.</param>
		/// <param name="entry">The ODataEntry whose type is to be written.</param>
		/// <returns>Type name to write to the payload, or null if no type name should be written.</returns>
		// Token: 0x0600074E RID: 1870 RVA: 0x00018F4C File Offset: 0x0001714C
		internal override string GetEntryTypeNameForWriting(string expectedTypeName, ODataEntry entry)
		{
			SerializationTypeNameAnnotation annotation = entry.GetAnnotation<SerializationTypeNameAnnotation>();
			if (annotation != null)
			{
				return annotation.TypeName;
			}
			return entry.TypeName;
		}

		/// <summary>
		/// Determines the type name to write to the payload.  Json Light type names are only written into the payload for open properties
		/// or if the payload type name is more derived than the model type name.
		/// </summary>
		/// <param name="value">The ODataValue whose type name is to be written.</param>
		/// <param name="typeReferenceFromMetadata">The type as expected by the model.</param>
		/// <param name="typeReferenceFromValue">The type resolved from the value.</param>
		/// <param name="isOpenProperty">true if the type name belongs to an open property, false otherwise.</param>
		/// <returns>Type name to write to the payload, or null if no type should be written.</returns>
		// Token: 0x0600074F RID: 1871 RVA: 0x00018F70 File Offset: 0x00017170
		internal override string GetValueTypeNameForWriting(ODataValue value, IEdmTypeReference typeReferenceFromMetadata, IEdmTypeReference typeReferenceFromValue, bool isOpenProperty)
		{
			SerializationTypeNameAnnotation annotation = value.GetAnnotation<SerializationTypeNameAnnotation>();
			if (annotation != null)
			{
				return annotation.TypeName;
			}
			if (typeReferenceFromValue != null && typeReferenceFromValue.IsPrimitive() && JsonSharedUtils.ValueTypeMatchesJsonType((ODataPrimitiveValue)value, typeReferenceFromValue.AsPrimitive()))
			{
				return null;
			}
			return TypeNameOracle.GetTypeNameFromValue(value);
		}
	}
}
