using System;
using System.Collections.Generic;
using System.Globalization;
using System.Spatial;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// OData JsonLight serializer for properties.
	/// </summary>
	// Token: 0x0200018F RID: 399
	internal class ODataJsonLightPropertySerializer : ODataJsonLightSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonLightOutputContext">The output context to write to.</param>
		// Token: 0x06000B6D RID: 2925 RVA: 0x000279FA File Offset: 0x00025BFA
		internal ODataJsonLightPropertySerializer(ODataJsonLightOutputContext jsonLightOutputContext)
			: base(jsonLightOutputContext)
		{
			this.jsonLightValueSerializer = new ODataJsonLightValueSerializer(this);
		}

		/// <summary>
		/// Gets the json light value writer.
		/// </summary>
		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x00027A0F File Offset: 0x00025C0F
		internal ODataJsonLightValueSerializer JsonLightValueSerializer
		{
			get
			{
				return this.jsonLightValueSerializer;
			}
		}

		/// <summary>
		/// Write an <see cref="T:Microsoft.Data.OData.ODataProperty" /> to the given stream. This method creates an
		/// async buffered stream and writes the property to it.
		/// </summary>
		/// <param name="property">The property to write.</param>
		// Token: 0x06000B6F RID: 2927 RVA: 0x00027A9C File Offset: 0x00025C9C
		internal void WriteTopLevelProperty(ODataProperty property)
		{
			base.WriteTopLevelPayload(delegate
			{
				this.JsonWriter.StartObjectScope();
				ODataJsonLightMetadataUriBuilder odataJsonLightMetadataUriBuilder = this.JsonLightOutputContext.CreateMetadataUriBuilder();
				Uri uri;
				if (odataJsonLightMetadataUriBuilder.TryBuildMetadataUriForValue(property, out uri))
				{
					this.WriteMetadataUriProperty(uri);
				}
				this.WriteProperty(property, null, true, false, this.CreateDuplicatePropertyNamesChecker(), null);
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
		// Token: 0x06000B70 RID: 2928 RVA: 0x00027AD0 File Offset: 0x00025CD0
		internal void WriteProperties(IEdmStructuredType owningType, IEnumerable<ODataProperty> properties, bool isComplexValue, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, ProjectedPropertiesAnnotation projectedProperties)
		{
			if (properties == null)
			{
				return;
			}
			foreach (ODataProperty odataProperty in properties)
			{
				this.WriteProperty(odataProperty, owningType, false, !isComplexValue, duplicatePropertyNamesChecker, projectedProperties);
			}
		}

		/// <summary>
		/// Test to see if <paramref name="property" /> is an open property or not.
		/// </summary>
		/// <param name="property">The property in question.</param>
		/// <param name="owningType">The owning type of the property.</param>
		/// <param name="edmProperty">The metadata of the property.</param>
		/// <returns>true if the property is an open property; false if it is not, or if openness cannot be determined</returns>
		// Token: 0x06000B71 RID: 2929 RVA: 0x00027B28 File Offset: 0x00025D28
		private static bool IsOpenPropertyType(ODataProperty property, IEdmStructuredType owningType, IEdmProperty edmProperty)
		{
			if (property.SerializationInfo != null)
			{
				return property.SerializationInfo.PropertyKind == ODataPropertyKind.Open;
			}
			return owningType != null && owningType.IsOpen && edmProperty == null;
		}

		/// <summary>
		/// Should write property or not.
		/// </summary>
		/// <param name="owningType">The IEdmStructuredType</param>
		/// <param name="property">The ODataProperty to be written.</param>
		/// <param name="edmProperty">The found edm information in model.</param>
		/// <param name="shouldWriteRawAnnotations">Outputs if should write raw annotations.</param>
		/// <returns>True if should write property.</returns>
		// Token: 0x06000B72 RID: 2930 RVA: 0x00027B54 File Offset: 0x00025D54
		private bool ShouldWriteProperty(IEdmStructuredType owningType, ODataProperty property, IEdmProperty edmProperty, out bool shouldWriteRawAnnotations)
		{
			shouldWriteRawAnnotations = false;
			if (owningType == null)
			{
				return true;
			}
			if (edmProperty != null)
			{
				return true;
			}
			string name = property.Name;
			if (owningType.IsOpen)
			{
				ODataComplexValue odataComplexValue = property.Value as ODataComplexValue;
				if (odataComplexValue != null && !string.IsNullOrEmpty(odataComplexValue.TypeName))
				{
					return true;
				}
				ODataCollectionValue odataCollectionValue = property.Value as ODataCollectionValue;
				if (odataCollectionValue != null && !string.IsNullOrEmpty(odataCollectionValue.TypeName))
				{
					return true;
				}
				if (!(property.Value is ODataUntypedValue))
				{
					return true;
				}
			}
			if (base.MessageWriterSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.SupportUndeclaredValueProperty))
			{
				shouldWriteRawAnnotations = true;
				return true;
			}
			if (base.MessageWriterSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.IgnoreUndeclaredValueProperty))
			{
				return false;
			}
			throw new ODataException(Strings.ValidationUtils_PropertyDoesNotExistOnType(name, owningType.ODataFullName()));
		}

		/// <summary>
		/// Writes a name/value pair for a property.
		/// </summary>
		/// <param name="property">The property to write out.</param>
		/// <param name="owningType">The owning type for the <paramref name="property" /> or null if no metadata is available.</param>
		/// <param name="isTopLevel">true when writing a top-level property; false for nested properties.</param>
		/// <param name="allowStreamProperty">Should pass in true if we are writing a property of an ODataEntry instance, false otherwise.
		/// Named stream properties should only be defined on ODataEntry instances.</param>
		/// <param name="duplicatePropertyNamesChecker">The checker instance for duplicate property names.</param>
		/// <param name="projectedProperties">Set of projected properties, or null if all properties should be written.</param>
		// Token: 0x06000B73 RID: 2931 RVA: 0x00027C00 File Offset: 0x00025E00
		private void WriteProperty(ODataProperty property, IEdmStructuredType owningType, bool isTopLevel, bool allowStreamProperty, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, ProjectedPropertiesAnnotation projectedProperties)
		{
			WriterValidationUtils.ValidatePropertyNotNull(property);
			string name = property.Name;
			if (projectedProperties.ShouldSkipProperty(name))
			{
				return;
			}
			WriterValidationUtils.ValidatePropertyName(name);
			duplicatePropertyNamesChecker.CheckForDuplicatePropertyNames(property);
			IEdmProperty edmProperty = WriterValidationUtils.ValidatePropertyDefined(name, owningType, base.MessageWriterSettings.UndeclaredPropertyBehaviorKinds);
			bool flag = false;
			if (!this.ShouldWriteProperty(owningType, property, edmProperty, out flag))
			{
				return;
			}
			IEdmTypeReference edmTypeReference = ((edmProperty == null) ? null : edmProperty.Type);
			bool flag2 = false;
			if (flag)
			{
				this.TryWriteRawAnnotations(property, out flag2);
			}
			ODataUntypedValue odataUntypedValue = property.Value as ODataUntypedValue;
			if (odataUntypedValue != null)
			{
				if (base.MessageWriterSettings.ContainUndeclaredPropertyBehavior(ODataUndeclaredPropertyBehaviorKinds.SupportUndeclaredValueProperty))
				{
					base.JsonWriter.WriteName(name);
					base.JsonWriter.WriteRawString(odataUntypedValue.RawJson);
				}
				return;
			}
			ODataValue odataValue = property.ODataValue;
			ODataPrimitiveValue odataPrimitiveValue = odataValue as ODataPrimitiveValue;
			bool flag3 = (edmTypeReference != null && edmTypeReference.IsSpatial()) || (edmTypeReference == null && odataPrimitiveValue != null && odataPrimitiveValue.Value is ISpatial);
			if (flag3)
			{
				ODataVersionChecker.CheckSpatialValue(base.Version);
			}
			ODataStreamReferenceValue odataStreamReferenceValue = odataValue as ODataStreamReferenceValue;
			if (odataStreamReferenceValue != null)
			{
				if (!allowStreamProperty)
				{
					throw new ODataException(Strings.ODataWriter_StreamPropertiesMustBePropertiesOfODataEntry(name));
				}
				WriterValidationUtils.ValidateStreamReferenceProperty(property, edmProperty, base.Version, base.WritingResponse);
				this.WriteStreamReferenceProperty(name, odataStreamReferenceValue);
				return;
			}
			else
			{
				string text = (isTopLevel ? "value" : name);
				if (odataValue is ODataNullValue || odataValue == null)
				{
					WriterValidationUtils.ValidateNullPropertyValue(edmTypeReference, name, base.MessageWriterSettings.WriterBehavior, base.Model);
					if (isTopLevel)
					{
						base.JsonWriter.WriteName("odata.null");
						base.JsonWriter.WriteValue(true);
						return;
					}
					base.JsonWriter.WriteName(text);
					this.JsonLightValueSerializer.WriteNullValue();
					return;
				}
				else
				{
					bool flag4 = ODataJsonLightPropertySerializer.IsOpenPropertyType(property, owningType, edmProperty);
					if (flag4)
					{
						ValidationUtils.ValidateOpenPropertyValue(name, odataValue, base.MessageWriterSettings.UndeclaredPropertyBehaviorKinds);
					}
					ODataComplexValue odataComplexValue = odataValue as ODataComplexValue;
					if (odataComplexValue != null)
					{
						if (!isTopLevel)
						{
							base.JsonWriter.WriteName(text);
						}
						this.JsonLightValueSerializer.WriteComplexValue(odataComplexValue, edmTypeReference, isTopLevel, flag4, base.CreateDuplicatePropertyNamesChecker());
						return;
					}
					IEdmTypeReference edmTypeReference2 = TypeNameOracle.ResolveAndValidateTypeNameForValue(base.Model, edmTypeReference, odataValue, flag4);
					ODataCollectionValue odataCollectionValue = odataValue as ODataCollectionValue;
					if (odataCollectionValue != null)
					{
						if (!flag2)
						{
							string valueTypeNameForWriting = base.JsonLightOutputContext.TypeNameOracle.GetValueTypeNameForWriting(odataCollectionValue, edmTypeReference, edmTypeReference2, flag4);
							this.WritePropertyTypeName(text, valueTypeNameForWriting, isTopLevel);
						}
						base.JsonWriter.WriteName(text);
						ODataVersionChecker.CheckCollectionValueProperties(base.Version, name);
						this.JsonLightValueSerializer.WriteCollectionValue(odataCollectionValue, edmTypeReference, isTopLevel, false, flag4);
						return;
					}
					if (!flag2)
					{
						string valueTypeNameForWriting2 = base.JsonLightOutputContext.TypeNameOracle.GetValueTypeNameForWriting(odataPrimitiveValue, edmTypeReference, edmTypeReference2, flag4);
						this.WritePropertyTypeName(text, valueTypeNameForWriting2, isTopLevel);
					}
					base.JsonWriter.WriteName(text);
					this.JsonLightValueSerializer.WritePrimitiveValue(odataPrimitiveValue.Value, edmTypeReference);
					return;
				}
			}
		}

		/// <summary>
		/// Write raw annotatoins if hte property value has any.
		/// </summary>
		/// <param name="property">The property.</param>
		/// <param name="isODataTypeWritten">Outputs if odata.type annotation has been written to the wire.</param>
		/// <returns>True if raw annotations have been written.</returns>
		// Token: 0x06000B74 RID: 2932 RVA: 0x00027EB0 File Offset: 0x000260B0
		private bool TryWriteRawAnnotations(ODataProperty property, out bool isODataTypeWritten)
		{
			ODataUntypedValue odataUntypedValue = property.Value as ODataUntypedValue;
			ODataAnnotatable odataAnnotatable = odataUntypedValue ?? property.ODataValue;
			isODataTypeWritten = false;
			if (odataAnnotatable != null)
			{
				ODataJsonLightRawAnnotationSet annotation = odataAnnotatable.GetAnnotation<ODataJsonLightRawAnnotationSet>();
				if (annotation != null)
				{
					foreach (KeyValuePair<string, string> keyValuePair in annotation.Annotations)
					{
						bool flag = string.Equals(keyValuePair.Key, "odata.type", StringComparison.OrdinalIgnoreCase);
						if (!flag || !(odataAnnotatable is ODataComplexValue))
						{
							base.JsonWriter.WriteName(string.Format(CultureInfo.InvariantCulture, "{0}@{1}", new object[] { property.Name, keyValuePair.Key }));
							base.JsonWriter.WriteRawString(keyValuePair.Value);
							if (flag)
							{
								isODataTypeWritten = true;
							}
						}
					}
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Writes a stream property.
		/// </summary>
		/// <param name="propertyName">The name of the property to write.</param>
		/// <param name="streamReferenceValue">The stream reference value to be written</param>
		// Token: 0x06000B75 RID: 2933 RVA: 0x00027FA4 File Offset: 0x000261A4
		private void WriteStreamReferenceProperty(string propertyName, ODataStreamReferenceValue streamReferenceValue)
		{
			Uri editLink = streamReferenceValue.EditLink;
			if (editLink != null)
			{
				base.JsonWriter.WritePropertyAnnotationName(propertyName, "odata.mediaEditLink");
				base.JsonWriter.WriteValue(base.UriToString(editLink));
			}
			Uri readLink = streamReferenceValue.ReadLink;
			if (readLink != null)
			{
				base.JsonWriter.WritePropertyAnnotationName(propertyName, "odata.mediaReadLink");
				base.JsonWriter.WriteValue(base.UriToString(readLink));
			}
			string contentType = streamReferenceValue.ContentType;
			if (contentType != null)
			{
				base.JsonWriter.WritePropertyAnnotationName(propertyName, "odata.mediaContentType");
				base.JsonWriter.WriteValue(contentType);
			}
			string etag = streamReferenceValue.ETag;
			if (etag != null)
			{
				base.JsonWriter.WritePropertyAnnotationName(propertyName, "odata.mediaETag");
				base.JsonWriter.WriteValue(etag);
			}
		}

		/// <summary>
		/// Writes the type name on the wire.
		/// </summary>
		/// <param name="propertyName">Name of the property.</param>
		/// <param name="typeNameToWrite">Type name of the property.</param>
		/// <param name="isTopLevel">true when writing a top-level property; false for nested properties.</param>
		// Token: 0x06000B76 RID: 2934 RVA: 0x00028065 File Offset: 0x00026265
		private void WritePropertyTypeName(string propertyName, string typeNameToWrite, bool isTopLevel)
		{
			if (typeNameToWrite != null)
			{
				if (isTopLevel)
				{
					base.JsonWriter.WriteName("odata.type");
					base.JsonWriter.WriteValue(typeNameToWrite);
					return;
				}
				ODataJsonLightWriterUtils.WriteODataTypePropertyAnnotation(base.JsonWriter, propertyName, typeNameToWrite);
			}
		}

		/// <summary>
		/// Serializer to use to write property values.
		/// </summary>
		// Token: 0x0400041C RID: 1052
		private readonly ODataJsonLightValueSerializer jsonLightValueSerializer;
	}
}
