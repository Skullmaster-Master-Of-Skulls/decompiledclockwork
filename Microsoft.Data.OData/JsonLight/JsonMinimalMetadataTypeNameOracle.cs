using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Json;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Class responsible for determining the type name that should be written on the wire for entries and values in JSON minimal metadata mode, 
	/// or the other metadata modes of JSON light when <see cref="P:Microsoft.Data.OData.ODataMessageWriterSettings.AutoComputePayloadMetadataInJson" /> is false.
	/// </summary>
	// Token: 0x02000111 RID: 273
	internal sealed class JsonMinimalMetadataTypeNameOracle : JsonLightTypeNameOracle
	{
		/// <summary>
		/// Determines the entity type name to write to the payload.
		/// </summary>
		/// <param name="expectedTypeName">The expected type name, e.g. the base type of the set or the nav prop.</param>
		/// <param name="entry">The ODataEntry whose type is to be written.</param>
		/// <returns>Type name to write to the payload, or null if no type name should be written.</returns>
		// Token: 0x06000756 RID: 1878 RVA: 0x00018FD4 File Offset: 0x000171D4
		internal override string GetEntryTypeNameForWriting(string expectedTypeName, ODataEntry entry)
		{
			SerializationTypeNameAnnotation annotation = entry.GetAnnotation<SerializationTypeNameAnnotation>();
			if (annotation != null)
			{
				return annotation.TypeName;
			}
			string typeName = entry.TypeName;
			if (expectedTypeName != typeName)
			{
				return typeName;
			}
			return null;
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
		// Token: 0x06000757 RID: 1879 RVA: 0x00019008 File Offset: 0x00017208
		internal override string GetValueTypeNameForWriting(ODataValue value, IEdmTypeReference typeReferenceFromMetadata, IEdmTypeReference typeReferenceFromValue, bool isOpenProperty)
		{
			SerializationTypeNameAnnotation annotation = value.GetAnnotation<SerializationTypeNameAnnotation>();
			if (annotation != null)
			{
				return annotation.TypeName;
			}
			if (typeReferenceFromValue != null)
			{
				if (typeReferenceFromMetadata != null && typeReferenceFromMetadata.ODataFullName() != typeReferenceFromValue.ODataFullName())
				{
					return typeReferenceFromValue.ODataFullName();
				}
				if (typeReferenceFromValue.IsPrimitive() && JsonSharedUtils.ValueTypeMatchesJsonType((ODataPrimitiveValue)value, typeReferenceFromValue.AsPrimitive()))
				{
					return null;
				}
			}
			if (!isOpenProperty)
			{
				return null;
			}
			return TypeNameOracle.GetTypeNameFromValue(value);
		}
	}
}
