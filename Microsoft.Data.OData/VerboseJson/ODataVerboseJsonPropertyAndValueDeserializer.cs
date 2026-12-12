using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Json;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// OData Verbose JSON deserializer for properties and value types.
	/// </summary>
	// Token: 0x020001B9 RID: 441
	internal class ODataVerboseJsonPropertyAndValueDeserializer : ODataVerboseJsonDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="verboseJsonInputContext">The JSON input context to read from.</param>
		// Token: 0x06000DB5 RID: 3509 RVA: 0x0002FA01 File Offset: 0x0002DC01
		internal ODataVerboseJsonPropertyAndValueDeserializer(ODataVerboseJsonInputContext verboseJsonInputContext)
			: base(verboseJsonInputContext)
		{
		}

		/// <summary>
		/// This method creates an reads the property from the input and 
		/// returns an <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.
		/// </summary>
		/// <param name="expectedProperty">The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> producing the property to be read.</param>
		/// <param name="expectedPropertyTypeReference">The expected type reference of the property to read.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.</returns>
		// Token: 0x06000DB6 RID: 3510 RVA: 0x0002FA0C File Offset: 0x0002DC0C
		internal ODataProperty ReadTopLevelProperty(IEdmStructuralProperty expectedProperty, IEdmTypeReference expectedPropertyTypeReference)
		{
			if (!base.Model.IsUserModel())
			{
				throw new ODataException(Strings.ODataJsonPropertyAndValueDeserializer_TopLevelPropertyWithoutMetadata);
			}
			base.ReadPayloadStart(false);
			string expectedPropertyName = ReaderUtils.GetExpectedPropertyName(expectedProperty);
			object obj = null;
			string text;
			if (this.ShouldReadTopLevelPropertyValueWithoutPropertyWrapper(expectedPropertyTypeReference))
			{
				text = expectedPropertyName ?? string.Empty;
				obj = this.ReadNonEntityValue(expectedPropertyTypeReference, null, null, true, text);
			}
			else
			{
				base.JsonReader.ReadStartObject();
				bool flag = false;
				string text2 = null;
				while (base.JsonReader.NodeType == JsonNodeType.Property)
				{
					text = base.JsonReader.ReadPropertyName();
					if (!ValidationUtils.IsValidPropertyName(text))
					{
						base.JsonReader.SkipValue();
					}
					else
					{
						if (flag)
						{
							throw new ODataException(Strings.ODataJsonPropertyAndValueDeserializer_InvalidTopLevelPropertyPayload);
						}
						flag = true;
						text2 = text;
						obj = this.ReadNonEntityValue(expectedPropertyTypeReference, null, null, true, text);
					}
				}
				if (!flag)
				{
					throw new ODataException(Strings.ODataJsonPropertyAndValueDeserializer_InvalidTopLevelPropertyPayload);
				}
				ReaderValidationUtils.ValidateExpectedPropertyName(expectedPropertyName, text2);
				text = text2;
				base.JsonReader.Read();
			}
			base.ReadPayloadEnd(false);
			return new ODataProperty
			{
				Name = text,
				Value = obj
			};
		}

		/// <summary>
		/// Reads an entry, complex or collection content in buffering mode until it finds the type name in the __metadata object
		/// or hits the end of the object. If called for a primitive value, returns 'null' (since primitive types cannot have
		/// type names in JSON)
		/// </summary>
		/// <returns>The type name as read from the __metadata object; null if none was found.</returns>
		/// <remarks>
		/// This method does not move the reader.
		/// Pre-Condition:  JsonNodeType.PrimitiveValue         A primitive value
		///                 JsonNodeType.StartObject            Any non-primitive value
		/// Post-Condition: JsonNodeType.PrimitiveValue         A primitive value
		///                 JsonNodeType.StartObject            Any non-primitive value
		/// </remarks>
		// Token: 0x06000DB7 RID: 3511 RVA: 0x0002FB10 File Offset: 0x0002DD10
		internal string FindTypeNameInPayload()
		{
			if (base.JsonReader.NodeType == JsonNodeType.PrimitiveValue)
			{
				return null;
			}
			base.JsonReader.StartBuffering();
			base.JsonReader.ReadStartObject();
			string text = null;
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				string text2 = base.JsonReader.ReadPropertyName();
				if (string.CompareOrdinal(text2, "__metadata") == 0)
				{
					text = this.ReadTypeNameFromMetadataPropertyValue();
					break;
				}
				base.JsonReader.SkipValue();
			}
			base.JsonReader.StopBuffering();
			return text;
		}

		/// <summary>
		/// Reads a primitive value, complex value or collection.
		/// </summary>
		/// <param name="expectedValueTypeReference">The expected type reference of the property value.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use - if null the method should create a new one if necessary.</param>
		/// <param name="collectionValidator">The collection validator instance if no expected item type has been specified; otherwise null.</param>
		/// <param name="validateNullValue">true to validate null values; otherwise false.</param>
		/// <param name="propertyName">The name of the property whose value is being read, if applicable (used for error reporting).</param>
		/// <returns>The value of the property read.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.PrimitiveValue   - the value of the property is a primitive value
		///                 JsonNodeType.StartObject      - the value of the property is an object
		///                 JsonNodeType.StartArray       - the value of the property is an array - method will fail in this case.
		/// Post-Condition: almost anything - the node after the property value.
		///
		/// Returns the value of the property read, which can be one of:
		/// - null
		/// - primitive value
		/// - <see cref="T:Microsoft.Data.OData.ODataComplexValue" />
		/// - <see cref="T:Microsoft.Data.OData.ODataCollectionValue" />
		/// </remarks>
		// Token: 0x06000DB8 RID: 3512 RVA: 0x0002FB90 File Offset: 0x0002DD90
		internal object ReadNonEntityValue(IEdmTypeReference expectedValueTypeReference, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, CollectionWithoutExpectedTypeValidator collectionValidator, bool validateNullValue, string propertyName)
		{
			return this.ReadNonEntityValueImplementation(expectedValueTypeReference, duplicatePropertyNamesChecker, collectionValidator, validateNullValue, propertyName);
		}

		/// <summary>
		/// Reads the type name from the value of a __metadata property. All other properties in the __metadata property value are ignored.
		/// </summary>
		/// <returns>The type name found, or null if none was found.</returns>
		/// <remarks>
		/// This method can be used in buffering and non-buffering mode.
		///
		/// Pre-Condition:  Fails if the current node is not a JsonNodeType.StartObject
		/// Post-Condition: JsonNodeType.Property - the next property after the __metadata property value.
		///                 JsonNodeType.EndObject - if the __metadata property was the last property in the object.
		/// </remarks>
		// Token: 0x06000DB9 RID: 3513 RVA: 0x0002FBAC File Offset: 0x0002DDAC
		internal string ReadTypeNameFromMetadataPropertyValue()
		{
			string text = null;
			if (base.JsonReader.NodeType != JsonNodeType.StartObject)
			{
				throw new ODataException(Strings.ODataJsonPropertyAndValueDeserializer_MetadataPropertyMustHaveObjectValue(base.JsonReader.NodeType));
			}
			base.JsonReader.ReadStartObject();
			ODataVerboseJsonReaderUtils.MetadataPropertyBitMask metadataPropertyBitMask = ODataVerboseJsonReaderUtils.MetadataPropertyBitMask.None;
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				string text2 = base.JsonReader.ReadPropertyName();
				if (string.CompareOrdinal("type", text2) == 0)
				{
					ODataVerboseJsonReaderUtils.VerifyMetadataPropertyNotFound(ref metadataPropertyBitMask, ODataVerboseJsonReaderUtils.MetadataPropertyBitMask.Type, "type");
					object obj = base.JsonReader.ReadPrimitiveValue();
					text = obj as string;
					if (text == null)
					{
						throw new ODataException(Strings.ODataJsonPropertyAndValueDeserializer_InvalidTypeName(obj));
					}
				}
				else
				{
					base.JsonReader.SkipValue();
				}
			}
			base.JsonReader.ReadEndObject();
			return text;
		}

		/// <summary>
		/// Reads a primitive value.
		/// </summary>
		/// <param name="expectedValueTypeReference">The expected type reference of the value.</param>
		/// <param name="validateNullValue">true to validate null values; otherwise false.</param>
		/// <param name="propertyName">The name of the property whose value is being read, if applicable (used for error reporting).</param>
		/// <returns>The value of the primitive value.</returns>
		/// <remarks>
		/// Pre-Condition:  none - Fails if the current node is not a JsonNodeType.PrimitiveValue
		/// Post-Condition: almost anything - the node after the primitive value.
		///
		/// Made internal only for testability.
		/// </remarks>
		// Token: 0x06000DBA RID: 3514 RVA: 0x0002FC60 File Offset: 0x0002DE60
		internal object ReadPrimitiveValue(IEdmPrimitiveTypeReference expectedValueTypeReference, bool validateNullValue, string propertyName)
		{
			object obj;
			if (expectedValueTypeReference != null && expectedValueTypeReference.IsSpatial())
			{
				obj = ODataJsonReaderCoreUtils.ReadSpatialValue(base.JsonReader, false, base.VerboseJsonInputContext, expectedValueTypeReference, validateNullValue, this.recursionDepth, propertyName);
			}
			else
			{
				obj = base.JsonReader.ReadPrimitiveValue();
				if (expectedValueTypeReference != null && !base.MessageReaderSettings.DisablePrimitiveTypeConversion)
				{
					obj = ODataVerboseJsonReaderUtils.ConvertValue(obj, expectedValueTypeReference, base.MessageReaderSettings, base.Version, validateNullValue, propertyName);
				}
			}
			return obj;
		}

		/// <summary>
		/// Reads a collection value.
		/// </summary>
		/// <param name="collectionValueTypeReference">The collection type reference of the value.</param>
		/// <param name="payloadTypeName">The type name read from the payload.</param>
		/// <param name="serializationTypeNameAnnotation">The serialization type name for the collection value (possibly null).</param>
		/// <returns>The value of the collection.</returns>
		/// <remarks>
		/// Pre-Condition:  Fails if the current node is not a JsonNodeType.StartObject
		/// Post-Condition: almost anything - the node after the collection value (after the EndObject)
		/// </remarks>
		// Token: 0x06000DBB RID: 3515 RVA: 0x0002FCCC File Offset: 0x0002DECC
		private ODataCollectionValue ReadCollectionValueImplementation(IEdmCollectionTypeReference collectionValueTypeReference, string payloadTypeName, SerializationTypeNameAnnotation serializationTypeNameAnnotation)
		{
			ODataVersionChecker.CheckCollectionValue(base.Version);
			this.IncreaseRecursionDepth();
			base.JsonReader.ReadStartObject();
			ODataCollectionValue odataCollectionValue = new ODataCollectionValue();
			odataCollectionValue.TypeName = ((collectionValueTypeReference != null) ? collectionValueTypeReference.ODataFullName() : payloadTypeName);
			if (serializationTypeNameAnnotation != null)
			{
				odataCollectionValue.SetAnnotation<SerializationTypeNameAnnotation>(serializationTypeNameAnnotation);
			}
			List<object> list = null;
			bool flag = false;
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				string text = base.JsonReader.ReadPropertyName();
				if (string.CompareOrdinal("__metadata", text) == 0)
				{
					if (flag)
					{
						throw new ODataException(Strings.ODataJsonPropertyAndValueDeserializer_MultiplePropertiesInCollectionWrapper("__metadata"));
					}
					flag = true;
					base.JsonReader.SkipValue();
				}
				else if (string.CompareOrdinal("results", text) == 0)
				{
					if (list != null)
					{
						throw new ODataException(Strings.ODataJsonPropertyAndValueDeserializer_MultiplePropertiesInCollectionWrapper("results"));
					}
					list = new List<object>();
					base.JsonReader.ReadStartArray();
					DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
					IEdmTypeReference edmTypeReference = null;
					if (collectionValueTypeReference != null)
					{
						edmTypeReference = collectionValueTypeReference.CollectionDefinition().ElementType;
					}
					CollectionWithoutExpectedTypeValidator collectionWithoutExpectedTypeValidator = null;
					while (base.JsonReader.NodeType != JsonNodeType.EndArray)
					{
						object obj = this.ReadNonEntityValueImplementation(edmTypeReference, duplicatePropertyNamesChecker, collectionWithoutExpectedTypeValidator, true, null);
						ValidationUtils.ValidateCollectionItem(obj, false);
						list.Add(obj);
					}
					base.JsonReader.ReadEndArray();
				}
				else
				{
					base.JsonReader.SkipValue();
				}
			}
			base.JsonReader.ReadEndObject();
			if (list == null)
			{
				throw new ODataException(Strings.ODataJsonPropertyAndValueDeserializer_CollectionWithoutResults);
			}
			odataCollectionValue.Items = new ReadOnlyEnumerable(list);
			this.DecreaseRecursionDepth();
			return odataCollectionValue;
		}

		/// <summary>
		/// Reads a complex value.
		/// </summary>
		/// <param name="complexValueTypeReference">The expected type reference of the value.</param>
		/// <param name="payloadTypeName">The type name read from the payload.</param>
		/// <param name="serializationTypeNameAnnotation">The serialization type name for the collection value (possibly null).</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use - if null the method should create a new one if necessary.</param>
		/// <returns>The value of the complex value.</returns>
		/// <remarks>
		/// Pre-Condition:  Fails if the current node is not a JsonNodeType.StartObject or JsonNodeType.PrimitiveValue (with null value)
		/// Post-Condition: almost anything - the node after the complex value (after the EndObject)
		/// </remarks>
		// Token: 0x06000DBC RID: 3516 RVA: 0x0002FE34 File Offset: 0x0002E034
		private ODataComplexValue ReadComplexValueImplementation(IEdmComplexTypeReference complexValueTypeReference, string payloadTypeName, SerializationTypeNameAnnotation serializationTypeNameAnnotation, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
		{
			this.IncreaseRecursionDepth();
			base.JsonReader.ReadStartObject();
			ODataComplexValue odataComplexValue = new ODataComplexValue();
			odataComplexValue.TypeName = ((complexValueTypeReference != null) ? complexValueTypeReference.ODataFullName() : payloadTypeName);
			if (serializationTypeNameAnnotation != null)
			{
				odataComplexValue.SetAnnotation<SerializationTypeNameAnnotation>(serializationTypeNameAnnotation);
			}
			if (duplicatePropertyNamesChecker == null)
			{
				duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
			}
			else
			{
				duplicatePropertyNamesChecker.Clear();
			}
			List<ODataProperty> list = new List<ODataProperty>();
			bool flag = false;
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				string text = base.JsonReader.ReadPropertyName();
				if (string.CompareOrdinal("__metadata", text) == 0)
				{
					if (flag)
					{
						throw new ODataException(Strings.ODataJsonPropertyAndValueDeserializer_MultipleMetadataPropertiesInComplexValue);
					}
					flag = true;
					base.JsonReader.SkipValue();
				}
				else if (!ValidationUtils.IsValidPropertyName(text))
				{
					base.JsonReader.SkipValue();
				}
				else
				{
					ODataProperty odataProperty = new ODataProperty();
					odataProperty.Name = text;
					IEdmProperty edmProperty = null;
					bool flag2 = false;
					if (complexValueTypeReference != null)
					{
						edmProperty = ReaderValidationUtils.ValidateValuePropertyDefined(text, complexValueTypeReference.ComplexDefinition(), base.MessageReaderSettings, out flag2);
					}
					if (flag2)
					{
						base.JsonReader.SkipValue();
					}
					else
					{
						ODataNullValueBehaviorKind odataNullValueBehaviorKind = ((base.ReadingResponse || edmProperty == null) ? ODataNullValueBehaviorKind.Default : base.Model.NullValueReadBehaviorKind(edmProperty));
						object obj = this.ReadNonEntityValueImplementation((edmProperty == null) ? null : edmProperty.Type, null, null, odataNullValueBehaviorKind == ODataNullValueBehaviorKind.Default, text);
						if (odataNullValueBehaviorKind != ODataNullValueBehaviorKind.IgnoreValue || obj != null)
						{
							duplicatePropertyNamesChecker.CheckForDuplicatePropertyNames(odataProperty);
							odataProperty.Value = obj;
							list.Add(odataProperty);
						}
					}
				}
			}
			base.JsonReader.ReadEndObject();
			odataComplexValue.Properties = new ReadOnlyEnumerable<ODataProperty>(list);
			this.DecreaseRecursionDepth();
			return odataComplexValue;
		}

		/// <summary>
		/// Reads a primitive, complex or collection value.
		/// </summary>
		/// <param name="expectedTypeReference">The expected type reference of the property value.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use - if null the method should create a new one if necessary.</param>
		/// <param name="collectionValidator">The collection validator instance if no expected item type has been specified; otherwise null.</param>
		/// <param name="validateNullValue">true to validate null values; otherwise false.</param>
		/// <param name="propertyName">The name of the property whose value is being read, if applicable.</param>
		/// <returns>The value of the property read.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.PrimitiveValue   - the value of the property is a primitive value
		///                 JsonNodeType.StartObject      - the value of the property is an object
		///                 JsonNodeType.StartArray       - the value of the property is an array - method will fail in this case.
		/// Post-Condition: almost anything - the node after the property value.
		///
		/// Returns the value of the property read, which can be one of:
		/// - null
		/// - primitive value
		/// - <see cref="T:Microsoft.Data.OData.ODataComplexValue" />
		/// - <see cref="T:Microsoft.Data.OData.ODataCollectionValue" />
		/// </remarks>
		// Token: 0x06000DBD RID: 3517 RVA: 0x0002FFB4 File Offset: 0x0002E1B4
		private object ReadNonEntityValueImplementation(IEdmTypeReference expectedTypeReference, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, CollectionWithoutExpectedTypeValidator collectionValidator, bool validateNullValue, string propertyName)
		{
			JsonNodeType nodeType = base.JsonReader.NodeType;
			if (nodeType == JsonNodeType.StartArray)
			{
				throw new ODataException(Strings.ODataJsonPropertyAndValueDeserializer_CannotReadPropertyValue(nodeType));
			}
			object obj;
			if (ODataJsonReaderCoreUtils.TryReadNullValue(base.JsonReader, base.VerboseJsonInputContext, expectedTypeReference, validateNullValue, propertyName))
			{
				obj = null;
			}
			else
			{
				string text = this.FindTypeNameInPayload();
				EdmTypeKind edmTypeKind;
				SerializationTypeNameAnnotation serializationTypeNameAnnotation;
				IEdmTypeReference edmTypeReference = ReaderValidationUtils.ResolvePayloadTypeNameAndComputeTargetType(EdmTypeKind.None, null, expectedTypeReference, text, base.Model, base.MessageReaderSettings, base.Version, new Func<EdmTypeKind>(this.GetNonEntityValueKind), out edmTypeKind, out serializationTypeNameAnnotation);
				switch (edmTypeKind)
				{
				case EdmTypeKind.Primitive:
				{
					IEdmPrimitiveTypeReference edmPrimitiveTypeReference = ((edmTypeReference == null) ? null : edmTypeReference.AsPrimitive());
					if (text != null && !edmPrimitiveTypeReference.IsSpatial())
					{
						throw new ODataException(Strings.ODataJsonPropertyAndValueDeserializer_InvalidPrimitiveTypeName(text));
					}
					obj = this.ReadPrimitiveValue(edmPrimitiveTypeReference, validateNullValue, propertyName);
					goto IL_0110;
				}
				case EdmTypeKind.Complex:
					obj = this.ReadComplexValueImplementation((edmTypeReference == null) ? null : edmTypeReference.AsComplex(), text, serializationTypeNameAnnotation, duplicatePropertyNamesChecker);
					goto IL_0110;
				case EdmTypeKind.Collection:
				{
					IEdmCollectionTypeReference edmCollectionTypeReference = ValidationUtils.ValidateCollectionType(edmTypeReference);
					obj = this.ReadCollectionValueImplementation(edmCollectionTypeReference, text, serializationTypeNameAnnotation);
					goto IL_0110;
				}
				}
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataVerboseJsonPropertyAndValueDeserializer_ReadPropertyValue));
				IL_0110:
				if (collectionValidator != null)
				{
					string payloadTypeName = ODataVerboseJsonReaderUtils.GetPayloadTypeName(obj);
					collectionValidator.ValidateCollectionItem(payloadTypeName, edmTypeKind);
				}
			}
			return obj;
		}

		/// <summary>
		/// Determines the value kind for a non-entity value (that is top-level property value, property value on a complex type, item in a collection)
		/// </summary>
		/// <returns>The type kind of the property value.</returns>
		/// <remarks>
		/// Doesn't move the JSON reader.
		/// Pre-Condition:  JsonNodeType.PrimitiveValue
		///                 JsonNodeType.StartObject
		/// Post-Condition: JsonNodeType.PrimitiveValue
		///                 JsonNodeType.StartObject
		/// </remarks>
		// Token: 0x06000DBE RID: 3518 RVA: 0x000300E8 File Offset: 0x0002E2E8
		private EdmTypeKind GetNonEntityValueKind()
		{
			JsonNodeType nodeType = base.JsonReader.NodeType;
			if (nodeType == JsonNodeType.PrimitiveValue)
			{
				return EdmTypeKind.Primitive;
			}
			base.JsonReader.StartBuffering();
			EdmTypeKind edmTypeKind;
			try
			{
				base.JsonReader.ReadNext();
				while (base.JsonReader.NodeType == JsonNodeType.Property)
				{
					string text = base.JsonReader.ReadPropertyName();
					if (string.Equals("results", text, StringComparison.Ordinal))
					{
						if (base.JsonReader.NodeType == JsonNodeType.StartArray && base.Version >= ODataVersion.V3)
						{
							return EdmTypeKind.Collection;
						}
						return EdmTypeKind.Complex;
					}
					else
					{
						base.JsonReader.SkipValue();
					}
				}
				edmTypeKind = EdmTypeKind.Complex;
			}
			finally
			{
				base.JsonReader.StopBuffering();
			}
			return edmTypeKind;
		}

		/// <summary>
		/// Determines if the top-level property payload should be read as usual, or without the property wrapper.
		/// </summary>
		/// <param name="expectedPropertyTypeReference">The expected type reference for the property value to read.</param>
		/// <returns>true if the property payload should be read without the property wrapper, false if it should be read as usual with the property wrapper.</returns>
		/// <remarks>This method is to support backward compat behavior for WCF DS Server, which can read open property values without property wrapper.</remarks>
		// Token: 0x06000DBF RID: 3519 RVA: 0x00030194 File Offset: 0x0002E394
		private bool ShouldReadTopLevelPropertyValueWithoutPropertyWrapper(IEdmTypeReference expectedPropertyTypeReference)
		{
			if (base.UseServerFormatBehavior && expectedPropertyTypeReference == null)
			{
				base.JsonReader.StartBuffering();
				try
				{
					base.JsonReader.ReadStartObject();
					if (base.JsonReader.NodeType == JsonNodeType.EndObject)
					{
						return false;
					}
					string text = base.JsonReader.ReadPropertyName();
					base.JsonReader.SkipValue();
					if (base.JsonReader.NodeType != JsonNodeType.EndObject)
					{
						return true;
					}
					if (string.CompareOrdinal(text, "__metadata") == 0)
					{
						return true;
					}
				}
				finally
				{
					base.JsonReader.StopBuffering();
				}
				return false;
			}
			return false;
		}

		/// <summary>
		/// Increases the recursion depth of values by 1. This will throw if the recursion depth exceeds the current limit.
		/// </summary>
		// Token: 0x06000DC0 RID: 3520 RVA: 0x00030230 File Offset: 0x0002E430
		private void IncreaseRecursionDepth()
		{
			ValidationUtils.IncreaseAndValidateRecursionDepth(ref this.recursionDepth, base.MessageReaderSettings.MessageQuotas.MaxNestingDepth);
		}

		/// <summary>
		/// Decreases the recursion depth of values by 1.
		/// </summary>
		// Token: 0x06000DC1 RID: 3521 RVA: 0x0003024D File Offset: 0x0002E44D
		private void DecreaseRecursionDepth()
		{
			this.recursionDepth--;
		}

		/// <summary>
		/// Asserts that the current recursion depth of values is zero. This should be true on all calls into this class from outside of this class.
		/// </summary>
		// Token: 0x06000DC2 RID: 3522 RVA: 0x0003025D File Offset: 0x0002E45D
		[Conditional("DEBUG")]
		private void AssertRecursionDepthIsZero()
		{
		}

		/// <summary>
		/// The current recursion depth of values read by this deserializer, measured by the number of complex, collection, JSON object and JSON array values read so far.
		/// </summary>
		// Token: 0x04000494 RID: 1172
		private int recursionDepth;
	}
}
