using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Spatial;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Json;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// OData Verbose JSON serializer for properties and value types.
	/// </summary>
	// Token: 0x020001C4 RID: 452
	internal class ODataVerboseJsonPropertyAndValueSerializer : ODataVerboseJsonSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="verboseJsonOutputContext">The output context to write to.</param>
		// Token: 0x06000DF9 RID: 3577 RVA: 0x00031160 File Offset: 0x0002F360
		internal ODataVerboseJsonPropertyAndValueSerializer(ODataVerboseJsonOutputContext verboseJsonOutputContext)
			: base(verboseJsonOutputContext)
		{
		}

		/// <summary>
		/// Write an <see cref="T:Microsoft.Data.OData.ODataProperty" /> to the given stream. This method creates an
		/// async buffered stream and writes the property to it.
		/// </summary>
		/// <param name="property">The property to write.</param>
		// Token: 0x06000DFA RID: 3578 RVA: 0x000311C0 File Offset: 0x0002F3C0
		internal void WriteTopLevelProperty(ODataProperty property)
		{
			base.WriteTopLevelPayload(delegate
			{
				this.JsonWriter.StartObjectScope();
				this.WriteProperty(property, null, false, this.CreateDuplicatePropertyNamesChecker(), null);
				this.JsonWriter.EndObjectScope();
			});
		}

		/// <summary>
		/// Writes property names and value pairs.
		/// </summary>
		/// <param name="owningType">The <see cref="T:Microsoft.Data.Edm.IEdmStructuredType" /> of the entry (or null if not metadata is available).</param>
		/// <param name="properties">The enumeration of properties to write out.</param>
		/// <param name="isComplexValue">
		/// Whether the properties are being written for complex value. Also used for detecting whether stream properties
		/// are allowed as named stream properties should only be defined on ODataEntry instances
		/// </param>
		/// <param name="duplicatePropertyNamesChecker">The checker instance for duplicate property names.</param>
		/// <param name="projectedProperties">Set of projected properties, or null if all properties should be written.</param>
		// Token: 0x06000DFB RID: 3579 RVA: 0x000311F4 File Offset: 0x0002F3F4
		internal void WriteProperties(IEdmStructuredType owningType, IEnumerable<ODataProperty> properties, bool isComplexValue, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, ProjectedPropertiesAnnotation projectedProperties)
		{
			if (properties == null)
			{
				return;
			}
			foreach (ODataProperty odataProperty in properties)
			{
				this.WriteProperty(odataProperty, owningType, !isComplexValue, duplicatePropertyNamesChecker, projectedProperties);
			}
		}

		/// <summary>
		/// Writes a primitive value.
		/// Uses a registered primitive type converter to write the value if one is registered for the type, otherwise directly writes the value.
		/// </summary>
		/// <param name="value">The value to write.</param>
		/// <param name="collectionValidator">The collection validator instance.</param>
		/// <param name="expectedTypeReference">The expected type reference of the primitive value.</param>
		// Token: 0x06000DFC RID: 3580 RVA: 0x0003124C File Offset: 0x0002F44C
		internal void WritePrimitiveValue(object value, CollectionWithoutExpectedTypeValidator collectionValidator, IEdmTypeReference expectedTypeReference)
		{
			IEdmPrimitiveTypeReference primitiveTypeReference = EdmLibraryExtensions.GetPrimitiveTypeReference(value.GetType());
			if (collectionValidator != null)
			{
				if (primitiveTypeReference == null)
				{
					throw new ODataException(Strings.ValidationUtils_UnsupportedPrimitiveType(value.GetType().FullName));
				}
				collectionValidator.ValidateCollectionItem(primitiveTypeReference.FullName(), EdmTypeKind.Primitive);
			}
			if (expectedTypeReference != null)
			{
				ValidationUtils.ValidateIsExpectedPrimitiveType(value, primitiveTypeReference, expectedTypeReference);
			}
			if (primitiveTypeReference != null && primitiveTypeReference.IsSpatial())
			{
				string text = primitiveTypeReference.FullName();
				PrimitiveConverter.Instance.WriteVerboseJson(value, base.JsonWriter, text, base.Version);
				return;
			}
			base.JsonWriter.WritePrimitiveValue(value, base.Version);
		}

		/// <summary>
		/// Writes out the value of a complex property.
		/// </summary>
		/// <param name="complexValue">The complex value to write.</param>
		/// <param name="propertyTypeReference">The metadata type for the complex value.</param>
		/// <param name="isOpenPropertyType">true if the type name belongs to an open property.</param>
		/// <param name="duplicatePropertyNamesChecker">The checker instance for duplicate property names.</param>
		/// <param name="collectionValidator">The collection validator instance to validate the type names and type kinds of collection items; null if no validation is needed.</param>
		/// <remarks>The current recursion depth should be a value, measured by the number of complex and collection values between
		/// this complex value and the top-level payload, not including this one.</remarks>
		// Token: 0x06000DFD RID: 3581 RVA: 0x000312D8 File Offset: 0x0002F4D8
		internal void WriteComplexValue(ODataComplexValue complexValue, IEdmTypeReference propertyTypeReference, bool isOpenPropertyType, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, CollectionWithoutExpectedTypeValidator collectionValidator)
		{
			this.IncreaseRecursionDepth();
			base.JsonWriter.StartObjectScope();
			string text = complexValue.TypeName;
			if (collectionValidator != null)
			{
				collectionValidator.ValidateCollectionItem(text, EdmTypeKind.Complex);
			}
			IEdmComplexTypeReference edmComplexTypeReference = TypeNameOracle.ResolveAndValidateTypeNameForValue(base.Model, propertyTypeReference, complexValue, isOpenPropertyType).AsComplexOrNull();
			string text2;
			text = base.VerboseJsonOutputContext.TypeNameOracle.GetValueTypeNameForWriting(complexValue, edmComplexTypeReference, complexValue.GetAnnotation<SerializationTypeNameAnnotation>(), collectionValidator, out text2);
			if (text != null)
			{
				ODataJsonWriterUtils.WriteMetadataWithTypeName(base.JsonWriter, text);
			}
			this.WriteProperties((edmComplexTypeReference == null) ? null : edmComplexTypeReference.ComplexDefinition(), complexValue.Properties, true, duplicatePropertyNamesChecker, null);
			base.JsonWriter.EndObjectScope();
			this.DecreaseRecursionDepth();
		}

		/// <summary>
		/// Writes out the value of a collection property.
		/// </summary>
		/// <param name="collectionValue">The collection value to write.</param>
		/// <param name="metadataTypeReference">The metadata type reference for the collection.</param>
		/// <param name="isOpenPropertyType">true if the type name belongs to an open property.</param>
		/// <remarks>The current recursion depth is measured by the number of complex and collection values between 
		/// this one and the top-level payload, not including this one.</remarks>
		// Token: 0x06000DFE RID: 3582 RVA: 0x00031378 File Offset: 0x0002F578
		internal void WriteCollectionValue(ODataCollectionValue collectionValue, IEdmTypeReference metadataTypeReference, bool isOpenPropertyType)
		{
			this.IncreaseRecursionDepth();
			base.JsonWriter.StartObjectScope();
			IEdmCollectionTypeReference edmCollectionTypeReference = (IEdmCollectionTypeReference)TypeNameOracle.ResolveAndValidateTypeNameForValue(base.Model, metadataTypeReference, collectionValue, isOpenPropertyType);
			string text;
			string valueTypeNameForWriting = base.VerboseJsonOutputContext.TypeNameOracle.GetValueTypeNameForWriting(collectionValue, edmCollectionTypeReference, collectionValue.GetAnnotation<SerializationTypeNameAnnotation>(), null, out text);
			if (valueTypeNameForWriting != null)
			{
				ODataJsonWriterUtils.WriteMetadataWithTypeName(base.JsonWriter, valueTypeNameForWriting);
			}
			base.JsonWriter.WriteDataArrayName();
			base.JsonWriter.StartArrayScope();
			IEnumerable items = collectionValue.Items;
			if (items != null)
			{
				IEdmTypeReference edmTypeReference = ((edmCollectionTypeReference == null) ? null : edmCollectionTypeReference.ElementType());
				CollectionWithoutExpectedTypeValidator collectionWithoutExpectedTypeValidator = new CollectionWithoutExpectedTypeValidator(text);
				DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = null;
				foreach (object obj in items)
				{
					ValidationUtils.ValidateCollectionItem(obj, false);
					ODataComplexValue odataComplexValue = obj as ODataComplexValue;
					if (odataComplexValue != null)
					{
						if (duplicatePropertyNamesChecker == null)
						{
							duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
						}
						this.WriteComplexValue(odataComplexValue, edmTypeReference, false, duplicatePropertyNamesChecker, collectionWithoutExpectedTypeValidator);
						duplicatePropertyNamesChecker.Clear();
					}
					else
					{
						this.WritePrimitiveValue(obj, collectionWithoutExpectedTypeValidator, edmTypeReference);
					}
				}
			}
			base.JsonWriter.EndArrayScope();
			base.JsonWriter.EndObjectScope();
			this.DecreaseRecursionDepth();
		}

		/// <summary>
		/// Writes the metadata content for a media resource or a named stream
		/// </summary>
		/// <param name="streamReferenceValue">The stream reference value for which to write the metadata</param>
		// Token: 0x06000DFF RID: 3583 RVA: 0x000314B8 File Offset: 0x0002F6B8
		internal void WriteStreamReferenceValueContent(ODataStreamReferenceValue streamReferenceValue)
		{
			Uri editLink = streamReferenceValue.EditLink;
			if (editLink != null)
			{
				base.JsonWriter.WriteName("edit_media");
				base.JsonWriter.WriteValue(base.UriToAbsoluteUriString(editLink));
			}
			if (streamReferenceValue.ReadLink != null)
			{
				base.JsonWriter.WriteName("media_src");
				base.JsonWriter.WriteValue(base.UriToAbsoluteUriString(streamReferenceValue.ReadLink));
			}
			if (streamReferenceValue.ContentType != null)
			{
				base.JsonWriter.WriteName("content_type");
				base.JsonWriter.WriteValue(streamReferenceValue.ContentType);
			}
			string etag = streamReferenceValue.ETag;
			if (etag != null)
			{
				this.WriteETag("media_etag", etag);
			}
		}

		/// <summary>
		/// Writes the etag property with the given string value.
		/// </summary>
		/// <param name="etagName">The name of the ETag, e.g. media_etag or etag</param>
		/// <param name="etagValue">The value of the ETag</param>
		// Token: 0x06000E00 RID: 3584 RVA: 0x0003156B File Offset: 0x0002F76B
		internal void WriteETag(string etagName, string etagValue)
		{
			base.JsonWriter.WriteName(etagName);
			base.JsonWriter.WriteValue(etagValue);
		}

		/// <summary>
		/// Asserts that the current recursion depth of values is zero. This should be true on all calls into this class from outside of this class.
		/// </summary>
		// Token: 0x06000E01 RID: 3585 RVA: 0x00031585 File Offset: 0x0002F785
		[Conditional("DEBUG")]
		internal void AssertRecursionDepthIsZero()
		{
		}

		/// <summary>
		/// Writes a name/value pair for a property.
		/// </summary>
		/// <param name="property">The property to write out.</param>
		/// <param name="owningType">The <see cref="T:Microsoft.Data.Edm.IEdmStructuredType" /> of the entry or complex type containing the property (or null if not metadata is available).</param>
		/// <param name="allowStreamProperty">Should pass in true if we are writing a property of an ODataEntry instance, false otherwise.
		/// Named stream properties should only be defined on ODataEntry instances.</param>
		/// <param name="duplicatePropertyNamesChecker">The checker instance for duplicate property names.</param>
		/// <param name="projectedProperties">Set of projected properties, or null if all properties should be written.</param>
		// Token: 0x06000E02 RID: 3586 RVA: 0x00031588 File Offset: 0x0002F788
		private void WriteProperty(ODataProperty property, IEdmStructuredType owningType, bool allowStreamProperty, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, ProjectedPropertiesAnnotation projectedProperties)
		{
			WriterValidationUtils.ValidatePropertyNotNull(property);
			string name = property.Name;
			object value = property.Value;
			if (projectedProperties.ShouldSkipProperty(name))
			{
				return;
			}
			WriterValidationUtils.ValidatePropertyName(name);
			duplicatePropertyNamesChecker.CheckForDuplicatePropertyNames(property);
			IEdmProperty edmProperty = WriterValidationUtils.ValidatePropertyDefined(name, owningType, base.MessageWriterSettings.UndeclaredPropertyBehaviorKinds);
			IEdmTypeReference edmTypeReference = ((edmProperty == null) ? null : edmProperty.Type);
			if ((edmTypeReference != null && edmTypeReference.IsSpatial()) || (edmTypeReference == null && value is ISpatial))
			{
				ODataVersionChecker.CheckSpatialValue(base.Version);
			}
			base.JsonWriter.WriteName(name);
			if (value == null)
			{
				WriterValidationUtils.ValidateNullPropertyValue(edmTypeReference, name, base.MessageWriterSettings.WriterBehavior, base.Model);
				base.JsonWriter.WriteValue(null);
				return;
			}
			bool flag = owningType != null && owningType.IsOpen && edmTypeReference == null;
			if (flag)
			{
				ValidationUtils.ValidateOpenPropertyValue(name, value, base.MessageWriterSettings.UndeclaredPropertyBehaviorKinds);
			}
			ODataComplexValue odataComplexValue = value as ODataComplexValue;
			if (odataComplexValue != null)
			{
				this.WriteComplexValue(odataComplexValue, edmTypeReference, flag, base.CreateDuplicatePropertyNamesChecker(), null);
				return;
			}
			ODataCollectionValue odataCollectionValue = value as ODataCollectionValue;
			if (odataCollectionValue != null)
			{
				ODataVersionChecker.CheckCollectionValueProperties(base.Version, name);
				this.WriteCollectionValue(odataCollectionValue, edmTypeReference, flag);
				return;
			}
			ODataStreamReferenceValue odataStreamReferenceValue = value as ODataStreamReferenceValue;
			if (odataStreamReferenceValue == null)
			{
				this.WritePrimitiveValue(value, null, edmTypeReference);
				return;
			}
			if (!allowStreamProperty)
			{
				throw new ODataException(Strings.ODataWriter_StreamPropertiesMustBePropertiesOfODataEntry(name));
			}
			WriterValidationUtils.ValidateStreamReferenceProperty(property, edmProperty, base.Version, base.WritingResponse);
			WriterValidationUtils.ValidateStreamReferenceValue(odataStreamReferenceValue, false);
			this.WriteStreamReferenceValue(odataStreamReferenceValue);
		}

		/// <summary>
		/// Writes a stream property value.
		/// </summary>
		/// <param name="streamReferenceValue">The stream reference value to be written</param>
		// Token: 0x06000E03 RID: 3587 RVA: 0x000316EC File Offset: 0x0002F8EC
		private void WriteStreamReferenceValue(ODataStreamReferenceValue streamReferenceValue)
		{
			base.JsonWriter.StartObjectScope();
			base.JsonWriter.WriteName("__mediaresource");
			base.JsonWriter.StartObjectScope();
			this.WriteStreamReferenceValueContent(streamReferenceValue);
			base.JsonWriter.EndObjectScope();
			base.JsonWriter.EndObjectScope();
		}

		/// <summary>
		/// Increases the recursion depth of values by 1. This will throw if the recursion depth exceeds the current limit.
		/// </summary>
		// Token: 0x06000E04 RID: 3588 RVA: 0x0003173C File Offset: 0x0002F93C
		private void IncreaseRecursionDepth()
		{
			ValidationUtils.IncreaseAndValidateRecursionDepth(ref this.recursionDepth, base.MessageWriterSettings.MessageQuotas.MaxNestingDepth);
		}

		/// <summary>
		/// Decreases the recursion depth of values by 1.
		/// </summary>
		// Token: 0x06000E05 RID: 3589 RVA: 0x00031759 File Offset: 0x0002F959
		private void DecreaseRecursionDepth()
		{
			this.recursionDepth--;
		}

		/// <summary>
		/// The current recursion depth of values written by this serializer.
		/// </summary>
		// Token: 0x040004AF RID: 1199
		private int recursionDepth;
	}
}
