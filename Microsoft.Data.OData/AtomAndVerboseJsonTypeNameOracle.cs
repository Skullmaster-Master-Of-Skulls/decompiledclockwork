using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class responsible for determining the type name that should be written on the wire for entries and values in the ATOM and Verbose JSON formats.
	/// </summary>
	// Token: 0x020000E5 RID: 229
	internal sealed class AtomAndVerboseJsonTypeNameOracle : TypeNameOracle
	{
		/// <summary>
		/// Determines the type name for the given entry to write to the payload.
		/// </summary>
		/// <param name="entry">The ODataEntry whose type name is to be written</param>
		/// <returns>Type name to write to the payload, or null if no type name should be written.</returns>
		// Token: 0x06000593 RID: 1427 RVA: 0x00013C10 File Offset: 0x00011E10
		internal string GetEntryTypeNameForWriting(ODataEntry entry)
		{
			SerializationTypeNameAnnotation annotation = entry.GetAnnotation<SerializationTypeNameAnnotation>();
			if (annotation != null)
			{
				return annotation.TypeName;
			}
			return entry.TypeName;
		}

		/// <summary>
		/// Determines the type name for the given value to write to the payload.
		/// </summary>
		/// <param name="value">The value whose type name is to be written. This can be an ODataPrimitiveValue, an ODataComplexValue, an ODataCollectionValue or a Clr primitive object.</param>
		/// <param name="typeReferenceFromValue">The type resolved from the value.</param>
		/// <param name="typeNameAnnotation">The serialization type name annotation.</param>
		/// <param name="collectionValidator">true if the type name belongs to an open property, false otherwise.</param>
		/// <param name="collectionItemTypeName">Returns the item type name of the collection type if <paramref name="value" /> is a collection value and its type name can be determined.</param>
		/// <returns>Type name to write to the payload, or null if no type should be written.</returns>
		// Token: 0x06000594 RID: 1428 RVA: 0x00013C34 File Offset: 0x00011E34
		internal string GetValueTypeNameForWriting(object value, IEdmTypeReference typeReferenceFromValue, SerializationTypeNameAnnotation typeNameAnnotation, CollectionWithoutExpectedTypeValidator collectionValidator, out string collectionItemTypeName)
		{
			collectionItemTypeName = null;
			string text = TypeNameOracle.GetTypeNameFromValue(value);
			if (text == null && typeReferenceFromValue != null)
			{
				text = typeReferenceFromValue.ODataFullName();
			}
			if (text != null)
			{
				if (collectionValidator != null && string.CompareOrdinal(collectionValidator.ItemTypeNameFromCollection, text) == 0)
				{
					text = null;
				}
				if (text != null && value is ODataCollectionValue)
				{
					collectionItemTypeName = ValidationUtils.ValidateCollectionTypeName(text);
				}
			}
			if (typeNameAnnotation != null)
			{
				text = typeNameAnnotation.TypeName;
			}
			return text;
		}
	}
}
