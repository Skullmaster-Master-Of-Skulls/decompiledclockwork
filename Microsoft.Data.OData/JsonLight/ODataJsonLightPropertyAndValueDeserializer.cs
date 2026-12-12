using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Json;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// OData JsonLight deserializer for properties and value types.
	/// </summary>
	// Token: 0x02000165 RID: 357
	internal class ODataJsonLightPropertyAndValueDeserializer : ODataJsonLightDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonLightInputContext">The JsonLight input context to read from.</param>
		// Token: 0x060009CD RID: 2509 RVA: 0x0001F135 File Offset: 0x0001D335
		internal ODataJsonLightPropertyAndValueDeserializer(ODataJsonLightInputContext jsonLightInputContext)
			: base(jsonLightInputContext)
		{
		}

		/// <summary>
		/// This method creates an reads the property from the input and 
		/// returns an <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.
		/// </summary>
		/// <param name="expectedPropertyTypeReference">The expected type reference of the property to read.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.</returns>
		// Token: 0x060009CE RID: 2510 RVA: 0x0001F140 File Offset: 0x0001D340
		internal ODataProperty ReadTopLevelProperty(IEdmTypeReference expectedPropertyTypeReference)
		{
			DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
			base.ReadPayloadStart(ODataPayloadKind.Property, duplicatePropertyNamesChecker, false, false);
			ODataProperty odataProperty = this.ReadTopLevelPropertyImplementation(expectedPropertyTypeReference, duplicatePropertyNamesChecker);
			base.ReadPayloadEnd(false);
			return odataProperty;
		}

		/// <summary>
		/// This method creates an reads the property from the input and 
		/// returns an <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.
		/// </summary>
		/// <param name="expectedPropertyTypeReference">The expected type reference of the property to read.</param>
		/// <returns>A task which returns an <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.</returns>
		// Token: 0x060009CF RID: 2511 RVA: 0x0001F1AC File Offset: 0x0001D3AC
		internal Task<ODataProperty> ReadTopLevelPropertyAsync(IEdmTypeReference expectedPropertyTypeReference)
		{
			DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
			return base.ReadPayloadStartAsync(ODataPayloadKind.Property, duplicatePropertyNamesChecker, false, false).FollowOnSuccessWith<ODataProperty>(delegate(Task t)
			{
				ODataProperty odataProperty = this.ReadTopLevelPropertyImplementation(expectedPropertyTypeReference, duplicatePropertyNamesChecker);
				this.ReadPayloadEnd(false);
				return odataProperty;
			});
		}

		/// <summary>
		/// Reads a primitive value, complex value or collection.
		/// </summary>
		/// <param name="payloadTypeName">The type name read from the payload as a property annotation, or null if none is available.</param>
		/// <param name="expectedValueTypeReference">The expected type reference of the property value.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use - if null the method should create a new one if necessary.</param>
		/// <param name="collectionValidator">The collection validator instance if no expected item type has been specified; otherwise null.</param>
		/// <param name="validateNullValue">true to validate null values; otherwise false.</param>
		/// <param name="isTopLevelPropertyValue">true if we are reading a top-level property value; otherwise false.</param>
		/// <param name="insideComplexValue">true if we are reading a complex value and the reader is already positioned inside the complex value; otherwise false.</param>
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
		// Token: 0x060009D0 RID: 2512 RVA: 0x0001F1FC File Offset: 0x0001D3FC
		internal object ReadNonEntityValue(string payloadTypeName, IEdmTypeReference expectedValueTypeReference, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, CollectionWithoutExpectedTypeValidator collectionValidator, bool validateNullValue, bool isTopLevelPropertyValue, bool insideComplexValue, string propertyName)
		{
			return this.ReadNonEntityValue(payloadTypeName, expectedValueTypeReference, duplicatePropertyNamesChecker, collectionValidator, validateNullValue, isTopLevelPropertyValue, insideComplexValue, propertyName, false);
		}

		/// <summary>
		/// Reads a primitive value, complex value or collection.
		/// </summary>
		/// <param name="payloadTypeName">The type name read from the payload as a property annotation, or null if none is available.</param>
		/// <param name="expectedValueTypeReference">The expected type reference of the property value.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use - if null the method should create a new one if necessary.</param>
		/// <param name="collectionValidator">The collection validator instance if no expected item type has been specified; otherwise null.</param>
		/// <param name="validateNullValue">true to validate null values; otherwise false.</param>
		/// <param name="isTopLevelPropertyValue">true if we are reading a top-level property value; otherwise false.</param>
		/// <param name="insideComplexValue">true if we are reading a complex value and the reader is already positioned inside the complex value; otherwise false.</param>
		/// <param name="propertyName">The name of the property whose value is being read, if applicable (used for error reporting).</param>
		/// <param name="readRawValueEvenIfNoTypeFound">If true: when no type info, read raw value as primitive (not including spatial type), untyped complex or untype collection.</param>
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
		// Token: 0x060009D1 RID: 2513 RVA: 0x0001F220 File Offset: 0x0001D420
		internal object ReadNonEntityValue(string payloadTypeName, IEdmTypeReference expectedValueTypeReference, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, CollectionWithoutExpectedTypeValidator collectionValidator, bool validateNullValue, bool isTopLevelPropertyValue, bool insideComplexValue, string propertyName, bool readRawValueEvenIfNoTypeFound)
		{
			return this.ReadNonEntityValueImplementation(payloadTypeName, expectedValueTypeReference, duplicatePropertyNamesChecker, collectionValidator, validateNullValue, isTopLevelPropertyValue, insideComplexValue, propertyName, readRawValueEvenIfNoTypeFound);
		}

		/// <summary>
		/// Gets and validates the type name annotation for the specified property.
		/// </summary>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker in use for the entry content.</param>
		/// <param name="propertyName">The name of the property to get the type name for.</param>
		/// <returns>The type name for the property or null if no type name was found.</returns>
		// Token: 0x060009D2 RID: 2514 RVA: 0x0001F244 File Offset: 0x0001D444
		internal static string ValidateDataPropertyTypeNameAnnotation(DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, string propertyName)
		{
			Dictionary<string, object> odataPropertyAnnotations = duplicatePropertyNamesChecker.GetODataPropertyAnnotations(propertyName);
			string text = null;
			if (odataPropertyAnnotations != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in odataPropertyAnnotations)
				{
					if (string.CompareOrdinal(keyValuePair.Key, "odata.type") != 0)
					{
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedDataPropertyAnnotation(propertyName, keyValuePair.Key));
					}
					text = (string)keyValuePair.Value;
				}
			}
			return text;
		}

		/// <summary>
		/// Tries to read an annotation as OData type name annotation.
		/// </summary>
		/// <param name="annotationName">The annotation name on which value the reader is positioned on.</param>
		/// <param name="value">The read value of the annotation (string).</param>
		/// <returns>true if the annotation is an OData type name annotation, false otherwise.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.PrimitiveValue - the value of the annotation
		///                 JsonNodeType.StartObject
		///                 JsonNodeType.StartArray
		/// Post-Condition: JsonNodeType.Property       - the next property after the annotation
		///                 JsonNodeType.EndObject      - end of the parent object
		///                 JsonNodeType.PrimitiveValue - the reader didn't move
		///                 JsonNodeType.StartObject
		///                 JsonNodeType.StartArray
		///
		/// If the method returns true, it consumed the value of the annotation from the reader.
		/// If it returns false, it didn't move the reader.
		/// </remarks>
		// Token: 0x060009D3 RID: 2515 RVA: 0x0001F2CC File Offset: 0x0001D4CC
		protected bool TryReadODataTypeAnnotationValue(string annotationName, out string value)
		{
			if (string.CompareOrdinal(annotationName, "odata.type") == 0)
			{
				value = this.ReadODataTypeAnnotationValue();
				return true;
			}
			value = null;
			return false;
		}

		/// <summary>
		/// Reads the value of the odata.type annotation.
		/// </summary>
		/// <returns>The type name read from the annotation.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.PrimitiveValue - the value of the annotation, will fail if it's not PrimitiveValue
		///                 JsonNodeType.StartObject
		///                 JsonNodeType.StartArray
		/// Post-Condition: JsonNodeType.Property    - the next property after the annotation
		///                 JsonNodeType.EndObject   - end of the parent object
		/// </remarks>
		// Token: 0x060009D4 RID: 2516 RVA: 0x0001F2EC File Offset: 0x0001D4EC
		protected string ReadODataTypeAnnotationValue()
		{
			string text = base.JsonReader.ReadStringValue();
			if (text == null)
			{
				throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_InvalidTypeName(text));
			}
			return text;
		}

		/// <summary>
		/// Reads top-level property payload property annotation value.
		/// </summary>
		/// <param name="propertyAnnotationName">The name of the property annotation.</param>
		/// <returns>The value of the annotation read.</returns>
		// Token: 0x060009D5 RID: 2517 RVA: 0x0001F318 File Offset: 0x0001D518
		protected object ReadTypePropertyAnnotationValue(string propertyAnnotationName)
		{
			string text;
			if (this.TryReadODataTypeAnnotationValue(propertyAnnotationName, out text))
			{
				return text;
			}
			throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedAnnotationProperties(propertyAnnotationName));
		}

		/// <summary>
		/// Check if a property value type in non-open entity is deterministic .
		/// </summary>
		/// <param name="jsonReaderNodeType">The current JsonReader NodeType.</param>
		/// <param name="jsonReaderValue">The current JsonReader Value</param>
		/// <param name="payloadTypeName">The 'odata.type' annotation in payload.</param>
		/// <param name="payloadTypeReference">The payloadTypeReference of 'odata.type'.</param>
		/// <returns>True if property value type is deterministic.</returns>
		// Token: 0x060009D6 RID: 2518 RVA: 0x0001F340 File Offset: 0x0001D540
		protected static bool IsKnownValueTypeForNonOpenEntityOrComplex(JsonNodeType jsonReaderNodeType, object jsonReaderValue, string payloadTypeName, IEdmTypeReference payloadTypeReference)
		{
			if (string.IsNullOrEmpty(payloadTypeName))
			{
				bool flag = jsonReaderNodeType == JsonNodeType.PrimitiveValue && jsonReaderValue == null;
				bool flag2 = jsonReaderNodeType == JsonNodeType.PrimitiveValue && jsonReaderValue is bool;
				return flag || flag2;
			}
			return payloadTypeReference != null;
		}

		/// <summary>
		/// Check if a property value type in open entity is deterministic .
		/// </summary>
		/// <param name="jsonReaderNodeType">The current JsonReader NodeType.</param>
		/// <param name="jsonReaderValue">The current JsonReader Value</param>
		/// <param name="payloadTypeName">The 'odata.type' annotation in payload.</param>
		/// <param name="payloadTypeReference">The payloadTypeReference of 'odata.type'.</param>
		/// <returns>True if property value type is deterministic.</returns>
		// Token: 0x060009D7 RID: 2519 RVA: 0x0001F380 File Offset: 0x0001D580
		protected static bool IsKnownValueTypeForOpenEntityOrComplex(JsonNodeType jsonReaderNodeType, object jsonReaderValue, string payloadTypeName, IEdmTypeReference payloadTypeReference)
		{
			if (string.IsNullOrEmpty(payloadTypeName))
			{
				return jsonReaderNodeType == JsonNodeType.PrimitiveValue;
			}
			return payloadTypeReference != null;
		}

		/// <summary>
		/// Try to read or peek the odata.type annotation.
		/// </summary>
		/// <param name="duplicatePropertyNamesChecker">The current level's DuplicatePropertyNamesChecker.</param>
		/// <param name="propertyName">The property name.</param>
		/// <param name="insideComplexValue">If inside complex value.</param>
		/// <returns>The odata.type value or null.</returns>
		// Token: 0x060009D8 RID: 2520 RVA: 0x0001F398 File Offset: 0x0001D598
		protected string TryReadOrPeekPayloadType(DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, string propertyName, bool insideComplexValue)
		{
			string text = ODataJsonLightPropertyAndValueDeserializer.ValidateDataPropertyTypeNameAnnotation(duplicatePropertyNamesChecker, propertyName);
			bool flag = base.JsonReader.NodeType == JsonNodeType.StartObject;
			if (string.IsNullOrEmpty(text) && flag)
			{
				try
				{
					base.JsonReader.StartBuffering();
					duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
					string text2;
					bool flag2 = this.TryReadPayloadTypeFromObject(duplicatePropertyNamesChecker, insideComplexValue, out text2);
					if (flag2)
					{
						text = text2;
					}
				}
				finally
				{
					base.JsonReader.StopBuffering();
				}
			}
			return text;
		}

		/// <summary>
		/// Reads a non-open entity or complex type's undeclared property.
		/// </summary>
		/// <param name="duplicatePropertyNamesChecker">duplicatePropertyNamesChecker.</param>
		/// <param name="propertyName">Now this name can't be found in model.</param>
		/// <param name="isTopLevelPropertyValue">bool</param>
		/// <returns>The read result.</returns>
		// Token: 0x060009D9 RID: 2521 RVA: 0x0001F40C File Offset: 0x0001D60C
		protected object InnerReadNonOpenUndeclaredProperty(DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, string propertyName, bool isTopLevelPropertyValue)
		{
			bool flag = false;
			string text = ODataJsonLightPropertyAndValueDeserializer.ValidateDataPropertyTypeNameAnnotation(duplicatePropertyNamesChecker, propertyName);
			string text2 = this.TryReadOrPeekPayloadType(duplicatePropertyNamesChecker, propertyName, flag);
			EdmTypeKind edmTypeKind;
			IEdmType edmType = ReaderValidationUtils.ResolvePayloadTypeName(base.Model, null, text2, EdmTypeKind.Complex, base.MessageReaderSettings.ReaderBehavior, base.Version, out edmTypeKind);
			IEdmTypeReference edmTypeReference = null;
			if (!string.IsNullOrEmpty(text2) && edmType != null)
			{
				EdmTypeKind edmTypeKind2;
				SerializationTypeNameAnnotation serializationTypeNameAnnotation;
				edmTypeReference = ReaderValidationUtils.ResolvePayloadTypeNameAndComputeTargetType(EdmTypeKind.None, null, null, text2, base.Model, base.MessageReaderSettings, base.Version, new Func<EdmTypeKind>(this.GetNonEntityValueKind), out edmTypeKind2, out serializationTypeNameAnnotation);
			}
			bool flag2 = ODataJsonLightPropertyAndValueDeserializer.IsKnownValueTypeForNonOpenEntityOrComplex(base.JsonReader.NodeType, base.JsonReader.Value, text2, edmTypeReference);
			object obj;
			if (flag2)
			{
				bool flag3 = true;
				if (ODataJsonReaderCoreUtils.TryReadNullValue(base.JsonReader, base.JsonLightInputContext, edmTypeReference, flag3, propertyName))
				{
					if (isTopLevelPropertyValue)
					{
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_TopLevelPropertyWithPrimitiveNullValue("odata.null", "true"));
					}
					obj = null;
				}
				else
				{
					ODataJsonLightPropertyAndValueDeserializer.ValidateDataPropertyTypeNameAnnotation(duplicatePropertyNamesChecker, propertyName);
					obj = this.ReadNonEntityValueImplementation(text, edmTypeReference, null, null, false, isTopLevelPropertyValue, flag, propertyName);
				}
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				base.JsonReader.SkipValue(stringBuilder);
				ODataUntypedValue odataUntypedValue = new ODataUntypedValue
				{
					RawJson = stringBuilder.ToString()
				};
				obj = odataUntypedValue;
			}
			return obj;
		}

		/// <summary>
		/// Adds an ODataJsonLightRawAnnotationSet to the property's value (ODataAnnotatable) if it has raw annotation.
		/// </summary>
		/// <param name="duplicatePropertyNamesChecker">The DuplicatePropertyNamesChecker already containing raw annotations.</param>
		/// <param name="property">The target property.</param>
		/// <returns>True if annotation is added to property value.</returns>
		// Token: 0x060009DA RID: 2522 RVA: 0x0001F53C File Offset: 0x0001D73C
		protected static bool TryAttachRawAnnotationSetToPropertyValue(DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, ODataProperty property)
		{
			if (duplicatePropertyNamesChecker != null)
			{
				ODataJsonLightRawAnnotationSet propertyRawAnnotationSet = duplicatePropertyNamesChecker.AnnotationCollector.GetPropertyRawAnnotationSet(property.Name);
				if (propertyRawAnnotationSet != null)
				{
					ODataUntypedValue odataUntypedValue = property.Value as ODataUntypedValue;
					ODataAnnotatable odataAnnotatable = odataUntypedValue ?? property.ODataValue;
					if (odataAnnotatable != null)
					{
						odataAnnotatable.SetAnnotation<ODataJsonLightRawAnnotationSet>(propertyRawAnnotationSet);
						return true;
					}
				}
			}
			return false;
		}

		/// <summary>
		/// Determines the value kind for a non-entity value (that is top-level property value, property value on a complex type, item in a collection)
		/// </summary>
		/// <returns>The type kind of the property value.</returns>
		/// <remarks>
		/// Doesn't move the JSON reader.
		/// </remarks>
		// Token: 0x060009DB RID: 2523 RVA: 0x0001F588 File Offset: 0x0001D788
		protected EdmTypeKind GetNonEntityValueKind()
		{
			JsonNodeType nodeType = base.JsonReader.NodeType;
			if (nodeType == JsonNodeType.StartArray)
			{
				return EdmTypeKind.Collection;
			}
			if (nodeType == JsonNodeType.PrimitiveValue)
			{
				return EdmTypeKind.Primitive;
			}
			return EdmTypeKind.Complex;
		}

		/// <summary>
		/// Tries to read an annotation as OData type name annotation.
		/// </summary>
		/// <param name="payloadTypeName">The read value of the annotation (string).</param>
		/// <returns>true if the annotation is an OData type name annotation, false otherwise.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.Property       - the property that possibly is an odata.type instance annotation
		/// Post-Condition: JsonNodeType.Property       - the next property after the annotation or if the reader did not move
		///                 JsonNodeType.EndObject      - end of the parent object
		/// If the method returns true, it consumed the value of the annotation from the reader.
		/// If it returns false, it didn't move the reader.
		/// </remarks>
		// Token: 0x060009DC RID: 2524 RVA: 0x0001F5B0 File Offset: 0x0001D7B0
		private bool TryReadODataTypeAnnotation(out string payloadTypeName)
		{
			payloadTypeName = null;
			bool flag = false;
			string propertyName = base.JsonReader.GetPropertyName();
			if (string.CompareOrdinal(propertyName, "odata.type") == 0)
			{
				base.JsonReader.ReadNext();
				payloadTypeName = this.ReadODataTypeAnnotationValue();
				flag = true;
			}
			return flag;
		}

		/// <summary>
		/// This method creates an reads the property from the input and 
		/// returns an <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.
		/// </summary>
		/// <param name="expectedPropertyTypeReference">The expected type reference of the property to read.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.</returns>
		/// <remarks>
		/// The method assumes that the ReadPayloadStart has already been called and it will not call ReadPayloadEnd.
		/// </remarks>
		// Token: 0x060009DD RID: 2525 RVA: 0x0001F74C File Offset: 0x0001D94C
		private ODataProperty ReadTopLevelPropertyImplementation(IEdmTypeReference expectedPropertyTypeReference, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
		{
			expectedPropertyTypeReference = this.UpdateExpectedTypeBasedOnMetadataUri(expectedPropertyTypeReference);
			object propertyValue = ODataJsonLightPropertyAndValueDeserializer.missingPropertyValue;
			if (this.IsTopLevelNullValue())
			{
				ReaderValidationUtils.ValidateNullValue(base.Model, expectedPropertyTypeReference, base.MessageReaderSettings, true, base.Version, null);
				this.ValidateNoPropertyInNullPayload(duplicatePropertyNamesChecker);
				propertyValue = null;
			}
			else
			{
				string payloadTypeName = null;
				if (this.ReadingComplexProperty(duplicatePropertyNamesChecker, expectedPropertyTypeReference, out payloadTypeName))
				{
					propertyValue = this.ReadNonEntityValue(payloadTypeName, expectedPropertyTypeReference, duplicatePropertyNamesChecker, null, true, true, true, null);
				}
				else
				{
					bool isReordering = base.JsonReader is ReorderingJsonReader;
					Func<string, object> func = delegate(string annotationName)
					{
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedODataPropertyAnnotation(annotationName));
					};
					while (base.JsonReader.NodeType == JsonNodeType.Property)
					{
						base.ProcessProperty(duplicatePropertyNamesChecker, func, delegate(ODataJsonLightDeserializer.PropertyParsingResult propertyParsingResult, string propertyName)
						{
							switch (propertyParsingResult)
							{
							case ODataJsonLightDeserializer.PropertyParsingResult.EndOfObject:
								return;
							case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithValue:
								if (string.CompareOrdinal("value", propertyName) == 0)
								{
									propertyValue = this.ReadNonEntityValue(payloadTypeName, expectedPropertyTypeReference, null, null, true, true, false, propertyName);
									return;
								}
								throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_InvalidTopLevelPropertyName(propertyName, "value"));
							case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithoutValue:
								throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_TopLevelPropertyAnnotationWithoutProperty(propertyName));
							case ODataJsonLightDeserializer.PropertyParsingResult.ODataInstanceAnnotation:
								if (string.CompareOrdinal("odata.type", propertyName) != 0)
								{
									throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedAnnotationProperties(propertyName));
								}
								if (isReordering)
								{
									this.JsonReader.SkipValue();
									return;
								}
								if (!object.ReferenceEquals(ODataJsonLightPropertyAndValueDeserializer.missingPropertyValue, propertyValue))
								{
									throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_TypePropertyAfterValueProperty("odata.type", "value"));
								}
								payloadTypeName = this.ReadODataTypeAnnotationValue();
								return;
							case ODataJsonLightDeserializer.PropertyParsingResult.CustomInstanceAnnotation:
								this.JsonReader.SkipValue();
								return;
							case ODataJsonLightDeserializer.PropertyParsingResult.MetadataReferenceProperty:
								throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty(propertyName));
							default:
								return;
							}
						});
					}
					if (object.ReferenceEquals(ODataJsonLightPropertyAndValueDeserializer.missingPropertyValue, propertyValue))
					{
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_InvalidTopLevelPropertyPayload);
					}
				}
			}
			ODataProperty odataProperty = new ODataProperty
			{
				Name = null,
				Value = propertyValue
			};
			base.JsonReader.Read();
			return odataProperty;
		}

		/// <summary>
		/// Updates the expected type based on the metadata URI if there is one.
		/// </summary>
		/// <param name="expectedPropertyTypeReference">The expected property type reference provided by the user through public APIs, or null if one was not provided.</param>
		/// <returns>The expected type reference updated based on the metadata uri, if there is one.</returns>
		// Token: 0x060009DE RID: 2526 RVA: 0x0001F8D4 File Offset: 0x0001DAD4
		private IEdmTypeReference UpdateExpectedTypeBasedOnMetadataUri(IEdmTypeReference expectedPropertyTypeReference)
		{
			if (base.MetadataUriParseResult == null || base.MetadataUriParseResult.EdmType == null)
			{
				return expectedPropertyTypeReference;
			}
			IEdmType edmType = base.MetadataUriParseResult.EdmType;
			if (expectedPropertyTypeReference != null && !expectedPropertyTypeReference.Definition.IsAssignableFrom(edmType))
			{
				throw new ODataException(Strings.ReaderValidationUtils_TypeInMetadataUriDoesNotMatchExpectedType(UriUtilsCommon.UriToString(base.MetadataUriParseResult.MetadataUri), edmType.ODataFullName(), expectedPropertyTypeReference.ODataFullName()));
			}
			bool flag = true;
			if (expectedPropertyTypeReference != null)
			{
				flag = expectedPropertyTypeReference.IsNullable;
			}
			return edmType.ToTypeReference(flag);
		}

		/// <summary>
		/// Reads a collection value.
		/// </summary>
		/// <param name="collectionValueTypeReference">The collection type reference of the value.</param>
		/// <param name="payloadTypeName">The type name read from the payload.</param>
		/// <param name="serializationTypeNameAnnotation">The serialization type name for the collection value (possibly null).</param>
		/// <returns>The value of the collection.</returns>
		/// <remarks>
		/// Pre-Condition:  Fails if the current node is not a JsonNodeType.StartArray
		/// Post-Condition: almost anything - the node after the collection value (after the EndArray)
		/// </remarks>
		// Token: 0x060009DF RID: 2527 RVA: 0x0001F950 File Offset: 0x0001DB50
		private ODataCollectionValue ReadCollectionValue(IEdmCollectionTypeReference collectionValueTypeReference, string payloadTypeName, SerializationTypeNameAnnotation serializationTypeNameAnnotation)
		{
			ODataVersionChecker.CheckCollectionValue(base.Version);
			this.IncreaseRecursionDepth();
			base.JsonReader.ReadStartArray();
			ODataCollectionValue odataCollectionValue = new ODataCollectionValue();
			odataCollectionValue.TypeName = ((collectionValueTypeReference != null) ? collectionValueTypeReference.ODataFullName() : payloadTypeName);
			if (serializationTypeNameAnnotation != null)
			{
				odataCollectionValue.SetAnnotation<SerializationTypeNameAnnotation>(serializationTypeNameAnnotation);
			}
			if (collectionValueTypeReference != null)
			{
				odataCollectionValue.SetAnnotation<ODataTypeAnnotation>(new ODataTypeAnnotation(collectionValueTypeReference));
			}
			List<object> list = new List<object>();
			DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
			IEdmTypeReference edmTypeReference = null;
			if (collectionValueTypeReference != null)
			{
				edmTypeReference = collectionValueTypeReference.CollectionDefinition().ElementType;
			}
			CollectionWithoutExpectedTypeValidator collectionWithoutExpectedTypeValidator = null;
			while (base.JsonReader.NodeType != JsonNodeType.EndArray)
			{
				object obj = this.ReadNonEntityValueImplementation(null, edmTypeReference, duplicatePropertyNamesChecker, collectionWithoutExpectedTypeValidator, true, false, false, null);
				ValidationUtils.ValidateCollectionItem(obj, false);
				list.Add(obj);
			}
			base.JsonReader.ReadEndArray();
			odataCollectionValue.Items = new ReadOnlyEnumerable(list);
			this.DecreaseRecursionDepth();
			return odataCollectionValue;
		}

		/// <summary>
		/// Reads a primitive value.
		/// </summary>
		/// <param name="insideJsonObjectValue">true if the reader is positioned on the first property of the value which is a JSON Object 
		///     (or the second property if the first one was odata.type).</param>
		/// <param name="expectedValueTypeReference">The expected type reference of the value, or null if none is available.</param>
		/// <param name="validateNullValue">true to validate null values; otherwise false.</param>
		/// <param name="propertyName">The name of the property whose value is being read, if applicable (used for error reporting).</param>
		/// <returns>The value of the primitive value.</returns>
		/// <remarks>
		/// Pre-Condition:  insideJsonObjectValue == false -&gt; none - Fails if the current node is not a JsonNodeType.PrimitiveValue
		///                 insideJsonObjectValue == true -&gt; JsonNodeType.Property or JsonNodeType.EndObject - the first property of the value object,
		///                     or the second property if first was odata.type, or the end-object.
		/// Post-Condition: almost anything - the node after the primitive value.
		/// </remarks>
		// Token: 0x060009E0 RID: 2528 RVA: 0x0001FA1C File Offset: 0x0001DC1C
		private object ReadPrimitiveValue(bool insideJsonObjectValue, IEdmPrimitiveTypeReference expectedValueTypeReference, bool validateNullValue, string propertyName)
		{
			object obj;
			if (expectedValueTypeReference != null && expectedValueTypeReference.IsSpatial())
			{
				obj = ODataJsonReaderCoreUtils.ReadSpatialValue(base.JsonReader, insideJsonObjectValue, base.JsonLightInputContext, expectedValueTypeReference, validateNullValue, this.recursionDepth, propertyName);
			}
			else
			{
				if (insideJsonObjectValue)
				{
					throw new ODataException(Strings.JsonReaderExtensions_UnexpectedNodeDetected(JsonNodeType.PrimitiveValue, JsonNodeType.StartObject));
				}
				obj = base.JsonReader.ReadPrimitiveValue();
				if (expectedValueTypeReference != null)
				{
					obj = ODataJsonLightReaderUtils.ConvertValue(obj, expectedValueTypeReference, base.MessageReaderSettings, base.Version, validateNullValue, propertyName);
				}
			}
			return obj;
		}

		/// <summary>
		/// Reads a complex value.
		/// </summary>
		/// <param name="complexValueTypeReference">The expected type reference of the value.</param>
		/// <param name="payloadTypeName">The type name read from the payload.</param>
		/// <param name="serializationTypeNameAnnotation">The serialization type name for the collection value (possibly null).</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use - this is always initialized as necessary, do not clear.</param>
		/// <returns>The value of the complex value.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.Property - the first property of the complex value object, or the second one if the first one was odata.type.
		///                 JsonNodeType.EndObject - the end object of the complex value object.
		/// Post-Condition: almost anything - the node after the complex value (after the EndObject)
		/// </remarks>
		// Token: 0x060009E1 RID: 2529 RVA: 0x0001FCB0 File Offset: 0x0001DEB0
		private ODataComplexValue ReadComplexValue(IEdmComplexTypeReference complexValueTypeReference, string payloadTypeName, SerializationTypeNameAnnotation serializationTypeNameAnnotation, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
		{
			this.IncreaseRecursionDepth();
			ODataComplexValue odataComplexValue = new ODataComplexValue();
			odataComplexValue.TypeName = ((complexValueTypeReference != null) ? complexValueTypeReference.ODataFullName() : payloadTypeName);
			if (serializationTypeNameAnnotation != null)
			{
				odataComplexValue.SetAnnotation<SerializationTypeNameAnnotation>(serializationTypeNameAnnotation);
			}
			if (complexValueTypeReference != null)
			{
				odataComplexValue.SetAnnotation<ODataTypeAnnotation>(new ODataTypeAnnotation(complexValueTypeReference));
			}
			List<ODataProperty> properties = new List<ODataProperty>();
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				base.ProcessProperty(duplicatePropertyNamesChecker, new Func<string, object>(this.ReadTypePropertyAnnotationValue), delegate(ODataJsonLightDeserializer.PropertyParsingResult propertyParsingResult, string propertyName)
				{
					switch (propertyParsingResult)
					{
					case ODataJsonLightDeserializer.PropertyParsingResult.EndOfObject:
						break;
					case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithValue:
					{
						ODataProperty odataProperty = new ODataProperty();
						odataProperty.Name = propertyName;
						IEdmProperty edmProperty = null;
						bool flag = false;
						if (complexValueTypeReference != null)
						{
							edmProperty = ReaderValidationUtils.ValidateValuePropertyDefined(propertyName, complexValueTypeReference.ComplexDefinition(), this.MessageReaderSettings, out flag);
						}
						if (flag)
						{
							this.JsonReader.SkipValue();
							return;
						}
						ODataNullValueBehaviorKind odataNullValueBehaviorKind = ((this.ReadingResponse || edmProperty == null) ? ODataNullValueBehaviorKind.Default : this.Model.NullValueReadBehaviorKind(edmProperty));
						IEdmProperty edmProperty2 = ((complexValueTypeReference == null) ? null : complexValueTypeReference.FindProperty(propertyName));
						object obj = null;
						bool flag2 = true;
						if (edmProperty2 == null)
						{
							if (!this.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.IgnoreUndeclaredValueProperty) && !this.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.SupportUndeclaredValueProperty))
							{
								IEdmStructuredType edmStructuredType = complexValueTypeReference.Definition as IEdmStructuredType;
								throw new ODataException(Strings.ValidationUtils_PropertyDoesNotExistOnType(propertyName, (edmStructuredType != null) ? edmStructuredType.ODataFullName() : null));
							}
							if (this.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.SupportUndeclaredValueProperty))
							{
								bool flag3 = false;
								obj = this.InnerReadNonOpenUndeclaredProperty(duplicatePropertyNamesChecker, propertyName, flag3);
							}
							else
							{
								this.JsonReader.SkipValue();
								flag2 = false;
							}
						}
						else
						{
							obj = this.ReadNonEntityValueImplementation(ODataJsonLightPropertyAndValueDeserializer.ValidateDataPropertyTypeNameAnnotation(duplicatePropertyNamesChecker, propertyName), (edmProperty == null) ? null : edmProperty.Type, null, null, odataNullValueBehaviorKind == ODataNullValueBehaviorKind.Default, false, false, propertyName);
						}
						if (flag2 && (odataNullValueBehaviorKind != ODataNullValueBehaviorKind.IgnoreValue || obj != null))
						{
							duplicatePropertyNamesChecker.CheckForDuplicatePropertyNames(odataProperty);
							odataProperty.Value = obj;
							ODataJsonLightPropertyAndValueDeserializer.TryAttachRawAnnotationSetToPropertyValue(duplicatePropertyNamesChecker, odataProperty);
							properties.Add(odataProperty);
							return;
						}
						break;
					}
					case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithoutValue:
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_ComplexValuePropertyAnnotationWithoutProperty(propertyName));
					case ODataJsonLightDeserializer.PropertyParsingResult.ODataInstanceAnnotation:
						if (string.CompareOrdinal("odata.type", propertyName) == 0)
						{
							throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_ComplexTypeAnnotationNotFirst);
						}
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedAnnotationProperties(propertyName));
					case ODataJsonLightDeserializer.PropertyParsingResult.CustomInstanceAnnotation:
						this.JsonReader.SkipValue();
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.MetadataReferenceProperty:
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty(propertyName));
					default:
						return;
					}
				});
			}
			base.JsonReader.ReadEndObject();
			odataComplexValue.Properties = new ReadOnlyEnumerable<ODataProperty>(properties);
			this.DecreaseRecursionDepth();
			return odataComplexValue;
		}

		/// <summary>
		/// Reads a primitive, complex or collection value.
		/// </summary>
		/// <param name="payloadTypeName">The type name read from the payload as a property annotation, or null if none is available.</param>
		/// <param name="expectedTypeReference">The expected type reference of the property value.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use - if null the method should create a new one if necessary.</param>
		/// <param name="collectionValidator">The collection validator instance if no expected item type has been specified; otherwise null.</param>
		/// <param name="validateNullValue">true to validate null values; otherwise false.</param>
		/// <param name="isTopLevelPropertyValue">true if we are reading a top-level property value; otherwise false.</param>
		/// <param name="insideComplexValue">true if we are reading a complex value and the reader is already positioned inside the complex value; otherwise false.</param>
		/// <param name="propertyName">The name of the property whose value is being read, if applicable (used for error reporting).</param>
		/// <returns>The value of the property read.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.PrimitiveValue   - the value of the property is a primitive value
		///                 JsonNodeType.StartObject      - the value of the property is an object
		///                 JsonNodeType.StartArray       - the value of the property is an array
		/// Post-Condition: almost anything - the node after the property value.
		///
		/// Returns the value of the property read, which can be one of:
		/// - null
		/// - primitive value
		/// - <see cref="T:Microsoft.Data.OData.ODataComplexValue" />
		/// - <see cref="T:Microsoft.Data.OData.ODataCollectionValue" />
		/// </remarks>
		// Token: 0x060009E2 RID: 2530 RVA: 0x0001FD90 File Offset: 0x0001DF90
		private object ReadNonEntityValueImplementation(string payloadTypeName, IEdmTypeReference expectedTypeReference, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, CollectionWithoutExpectedTypeValidator collectionValidator, bool validateNullValue, bool isTopLevelPropertyValue, bool insideComplexValue, string propertyName)
		{
			return this.ReadNonEntityValueImplementation(payloadTypeName, expectedTypeReference, duplicatePropertyNamesChecker, collectionValidator, validateNullValue, isTopLevelPropertyValue, insideComplexValue, propertyName, false);
		}

		/// <summary>
		/// Reads a primitive, complex or collection value.
		/// </summary>
		/// <param name="payloadTypeName">The type name read from the payload as a property annotation, or null if none is available.</param>
		/// <param name="expectedTypeReference">The expected type reference of the property value.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use - if null the method should create a new one if necessary.</param>
		/// <param name="collectionValidator">The collection validator instance if no expected item type has been specified; otherwise null.</param>
		/// <param name="validateNullValue">true to validate null values; otherwise false.</param>
		/// <param name="isTopLevelPropertyValue">true if we are reading a top-level property value; otherwise false.</param>
		/// <param name="insideComplexValue">true if we are reading a complex value and the reader is already positioned inside the complex value; otherwise false.</param>
		/// <param name="propertyName">The name of the property whose value is being read, if applicable (used for error reporting). this property name may be re-read from inside json object's odata.type.</param>
		/// <param name="readRawValueEvenIfNoTypeFound">If true: when no type info, read raw value as primitive (not including spatial type), untyped complex or untype collection.</param>
		/// <returns>The value of the property read.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.PrimitiveValue   - the value of the property is a primitive value
		///                 JsonNodeType.StartObject      - the value of the property is an object
		///                 JsonNodeType.StartArray       - the value of the property is an array
		/// Post-Condition: almost anything - the node after the property value.
		///
		/// Returns the value of the property read, which can be one of:
		/// - null
		/// - primitive value
		/// - <see cref="T:Microsoft.Data.OData.ODataComplexValue" />
		/// - <see cref="T:Microsoft.Data.OData.ODataCollectionValue" />
		/// </remarks>
		// Token: 0x060009E3 RID: 2531 RVA: 0x0001FDB4 File Offset: 0x0001DFB4
		private object ReadNonEntityValueImplementation(string payloadTypeName, IEdmTypeReference expectedTypeReference, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, CollectionWithoutExpectedTypeValidator collectionValidator, bool validateNullValue, bool isTopLevelPropertyValue, bool insideComplexValue, string propertyName, bool readRawValueEvenIfNoTypeFound)
		{
			bool flag = base.JsonReader.NodeType == JsonNodeType.StartObject;
			bool flag2;
			if (duplicatePropertyNamesChecker != null && propertyName != null)
			{
				string text = ODataJsonLightPropertyAndValueDeserializer.ValidateDataPropertyTypeNameAnnotation(duplicatePropertyNamesChecker, propertyName);
				flag2 = !insideComplexValue && text != null;
			}
			else
			{
				flag2 = !insideComplexValue && payloadTypeName != null;
			}
			bool flag3 = false;
			if (flag || insideComplexValue)
			{
				if (duplicatePropertyNamesChecker == null)
				{
					duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
				}
				else
				{
					duplicatePropertyNamesChecker.Clear();
				}
				if (!insideComplexValue)
				{
					string text2;
					flag3 = this.TryReadPayloadTypeFromObject(duplicatePropertyNamesChecker, insideComplexValue, out text2);
					if (flag3)
					{
						payloadTypeName = text2;
					}
				}
			}
			if (string.IsNullOrEmpty(payloadTypeName) && expectedTypeReference == null && readRawValueEvenIfNoTypeFound)
			{
				ODataJsonLightGeneralDeserializer odataJsonLightGeneralDeserializer = new ODataJsonLightGeneralDeserializer(base.JsonLightInputContext);
				return odataJsonLightGeneralDeserializer.ReadValue();
			}
			EdmTypeKind edmTypeKind;
			SerializationTypeNameAnnotation serializationTypeNameAnnotation;
			IEdmTypeReference edmTypeReference = ReaderValidationUtils.ResolvePayloadTypeNameAndComputeTargetType(EdmTypeKind.None, null, expectedTypeReference, payloadTypeName, base.Model, base.MessageReaderSettings, base.Version, new Func<EdmTypeKind>(this.GetNonEntityValueKind), out edmTypeKind, out serializationTypeNameAnnotation);
			object obj;
			if (ODataJsonReaderCoreUtils.TryReadNullValue(base.JsonReader, base.JsonLightInputContext, edmTypeReference, validateNullValue, propertyName))
			{
				if (isTopLevelPropertyValue)
				{
					throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_TopLevelPropertyWithPrimitiveNullValue("odata.null", "true"));
				}
				obj = null;
			}
			else
			{
				if (!base.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.IgnoreUndeclaredValueProperty) && !base.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.SupportUndeclaredValueProperty) && edmTypeReference == null && edmTypeKind != EdmTypeKind.Primitive)
				{
					throw new ODataException(Strings.ReaderValidationUtils_ValueWithoutType);
				}
				switch (edmTypeKind)
				{
				case EdmTypeKind.Primitive:
				{
					IEdmPrimitiveTypeReference edmPrimitiveTypeReference = ((edmTypeReference == null) ? null : edmTypeReference.AsPrimitive());
					if (flag3)
					{
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_ODataTypeAnnotationInPrimitiveValue("odata.type"));
					}
					obj = this.ReadPrimitiveValue(flag, edmPrimitiveTypeReference, validateNullValue, propertyName);
					goto IL_025B;
				}
				case EdmTypeKind.Complex:
					if (!base.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.IgnoreUndeclaredValueProperty))
					{
						base.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.SupportUndeclaredValueProperty);
					}
					if (flag2)
					{
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_ComplexValueWithPropertyTypeAnnotation("odata.type"));
					}
					if (!flag && !insideComplexValue)
					{
						base.JsonReader.ReadStartObject();
					}
					if (base.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.IgnoreUndeclaredValueProperty) || base.MessageReaderSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.SupportUndeclaredValueProperty))
					{
						obj = this.ReadComplexValue((edmTypeReference == null) ? null : edmTypeReference.AsComplex(), payloadTypeName, serializationTypeNameAnnotation, duplicatePropertyNamesChecker);
						goto IL_025B;
					}
					obj = this.ReadComplexValue(edmTypeReference.AsComplex(), payloadTypeName, serializationTypeNameAnnotation, duplicatePropertyNamesChecker);
					goto IL_025B;
				case EdmTypeKind.Collection:
				{
					IEdmCollectionTypeReference edmCollectionTypeReference = ValidationUtils.ValidateCollectionType(edmTypeReference);
					if (flag)
					{
						throw new ODataException(Strings.JsonReaderExtensions_UnexpectedNodeDetected(JsonNodeType.StartArray, JsonNodeType.StartObject));
					}
					obj = this.ReadCollectionValue(edmCollectionTypeReference, payloadTypeName, serializationTypeNameAnnotation);
					goto IL_025B;
				}
				}
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataJsonLightPropertyAndValueDeserializer_ReadPropertyValue));
				IL_025B:
				if (collectionValidator != null)
				{
					string payloadTypeName2 = ODataJsonLightReaderUtils.GetPayloadTypeName(obj);
					collectionValidator.ValidateCollectionItem(payloadTypeName2, edmTypeKind);
				}
			}
			return obj;
		}

		/// <summary>
		/// Reads the payload type name from a JSON object (if it exists).
		/// </summary>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to track the detected 'odata.type' annotation (if any).</param>
		/// <param name="insideComplexValue">true if we are reading a complex value and the reader is already positioned inside the complex value; otherwise false.</param>
		/// <param name="payloadTypeName">The value of the odata.type annotation or null if no such annotation exists.</param>
		/// <returns>true if a type name was read from the payload; otherwise false.</returns>
		/// <remarks>
		/// Precondition:   StartObject     the start of a JSON object
		/// Postcondition:  Property        the first property of the object if no 'odata.type' annotation exists as first property
		///                                 or the first property after the 'odata.type' annotation.
		///                 EndObject       for an empty JSON object or an object with only the 'odata.type' annotation
		/// </remarks>
		// Token: 0x060009E4 RID: 2532 RVA: 0x00020038 File Offset: 0x0001E238
		private bool TryReadPayloadTypeFromObject(DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, bool insideComplexValue, out string payloadTypeName)
		{
			bool flag = false;
			payloadTypeName = null;
			if (!insideComplexValue)
			{
				base.JsonReader.ReadStartObject();
			}
			if (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				flag = this.TryReadODataTypeAnnotation(out payloadTypeName);
				if (flag)
				{
					duplicatePropertyNamesChecker.MarkPropertyAsProcessed("odata.type");
				}
			}
			return flag;
		}

		/// <summary>
		/// Detects whether we are currently reading a complex property or not. This can be determined from metadata (if we have it)
		/// or from the presence of the odata.type instance annotation in the payload.
		/// </summary>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker in use for the entry content.</param>
		/// <param name="expectedPropertyTypeReference">The expected type reference of the property to read.</param>
		/// <param name="payloadTypeName">The type name of the complex value if found in the payload; otherwise null.</param>
		/// <returns>true if we are reading a complex property; otherwise false.</returns>
		/// <remarks>
		/// This method does not move the reader.
		/// </remarks>
		// Token: 0x060009E5 RID: 2533 RVA: 0x00020080 File Offset: 0x0001E280
		private bool ReadingComplexProperty(DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, IEdmTypeReference expectedPropertyTypeReference, out string payloadTypeName)
		{
			payloadTypeName = null;
			bool flag = false;
			if (expectedPropertyTypeReference != null)
			{
				flag = expectedPropertyTypeReference.IsComplex();
			}
			if (base.JsonReader.NodeType == JsonNodeType.Property && this.TryReadODataTypeAnnotation(out payloadTypeName))
			{
				duplicatePropertyNamesChecker.MarkPropertyAsProcessed("odata.type");
				IEdmType edmType = null;
				if (expectedPropertyTypeReference != null)
				{
					edmType = expectedPropertyTypeReference.Definition;
				}
				EdmTypeKind edmTypeKind = EdmTypeKind.None;
				IEdmType edmType2 = MetadataUtils.ResolveTypeNameForRead(base.Model, edmType, payloadTypeName, base.MessageReaderSettings.ReaderBehavior, base.MessageReaderSettings.MaxProtocolVersion, out edmTypeKind);
				if (edmType2 != null)
				{
					flag = edmType2.IsODataComplexTypeKind();
				}
			}
			return flag;
		}

		/// <summary>
		/// Tries to read a top-level null value from the JSON reader.
		/// </summary>
		/// <returns>true if a null value could be read from the JSON reader; otherwise false.</returns>
		/// <remarks>If the method detects the odata.null annotation, it will read it; otherwise the reader does not move.</remarks>
		// Token: 0x060009E6 RID: 2534 RVA: 0x00020100 File Offset: 0x0001E300
		private bool IsTopLevelNullValue()
		{
			bool flag = base.MetadataUriParseResult != null && base.MetadataUriParseResult.IsNullProperty;
			bool flag2 = base.JsonReader.NodeType == JsonNodeType.Property && string.CompareOrdinal("odata.null", base.JsonReader.GetPropertyName()) == 0;
			if (flag2)
			{
				base.JsonReader.ReadNext();
				object obj = base.JsonReader.ReadPrimitiveValue();
				if (!(obj is bool) || !(bool)obj)
				{
					throw new ODataException(Strings.ODataJsonLightReaderUtils_InvalidValueForODataNullAnnotation("odata.null", "true"));
				}
			}
			return flag || flag2;
		}

		/// <summary>
		/// Make sure that we don't find any other odata.* annotations or properties after reading a payload with the odata.null annotation or the odata.metadata annotation with value ending #Edm.Null
		/// </summary>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use.</param>
		// Token: 0x060009E7 RID: 2535 RVA: 0x00020210 File Offset: 0x0001E410
		private void ValidateNoPropertyInNullPayload(DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
		{
			Func<string, object> func = delegate(string annotationName)
			{
				throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedODataPropertyAnnotation(annotationName));
			};
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				base.ProcessProperty(duplicatePropertyNamesChecker, func, delegate(ODataJsonLightDeserializer.PropertyParsingResult propertyParsingResult, string propertyName)
				{
					switch (propertyParsingResult)
					{
					case ODataJsonLightDeserializer.PropertyParsingResult.EndOfObject:
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithValue:
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_NoPropertyAndAnnotationAllowedInNullPayload(propertyName));
					case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithoutValue:
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_TopLevelPropertyAnnotationWithoutProperty(propertyName));
					case ODataJsonLightDeserializer.PropertyParsingResult.ODataInstanceAnnotation:
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedAnnotationProperties(propertyName));
					case ODataJsonLightDeserializer.PropertyParsingResult.CustomInstanceAnnotation:
						base.JsonReader.SkipValue();
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.MetadataReferenceProperty:
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty(propertyName));
					default:
						return;
					}
				});
			}
		}

		/// <summary>
		/// Increases the recursion depth of values by 1. This will throw if the recursion depth exceeds the current limit.
		/// </summary>
		// Token: 0x060009E8 RID: 2536 RVA: 0x00020266 File Offset: 0x0001E466
		private void IncreaseRecursionDepth()
		{
			ValidationUtils.IncreaseAndValidateRecursionDepth(ref this.recursionDepth, base.MessageReaderSettings.MessageQuotas.MaxNestingDepth);
		}

		/// <summary>
		/// Decreases the recursion depth of values by 1.
		/// </summary>
		// Token: 0x060009E9 RID: 2537 RVA: 0x00020283 File Offset: 0x0001E483
		private void DecreaseRecursionDepth()
		{
			this.recursionDepth--;
		}

		/// <summary>
		/// Asserts that the current recursion depth of values is zero. This should be true on all calls into this class from outside of this class.
		/// </summary>
		// Token: 0x060009EA RID: 2538 RVA: 0x00020293 File Offset: 0x0001E493
		[Conditional("DEBUG")]
		private void AssertRecursionDepthIsZero()
		{
		}

		/// <summary>A sentinel value indicating a missing property value.</summary>
		// Token: 0x0400039E RID: 926
		private static readonly object missingPropertyValue = new object();

		/// <summary>
		/// The current recursion depth of values read by this deserializer, measured by the number of complex, collection, JSON object and JSON array values read so far.
		/// </summary>
		// Token: 0x0400039F RID: 927
		private int recursionDepth;
	}
}
