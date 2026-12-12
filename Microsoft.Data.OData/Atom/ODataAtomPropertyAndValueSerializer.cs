using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Services.Common;
using System.Diagnostics;
using System.Linq;
using System.Spatial;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// OData ATOM serializer for properties and values.
	/// </summary>
	// Token: 0x020000F1 RID: 241
	internal class ODataAtomPropertyAndValueSerializer : ODataAtomSerializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomOutputContext">The output context to write to.</param>
		// Token: 0x0600060D RID: 1549 RVA: 0x00015398 File Offset: 0x00013598
		internal ODataAtomPropertyAndValueSerializer(ODataAtomOutputContext atomOutputContext)
			: base(atomOutputContext)
		{
		}

		/// <summary>
		/// Writes a single property in ATOM format.
		/// </summary>
		/// <param name="property">The property to write out.</param>
		// Token: 0x0600060E RID: 1550 RVA: 0x000153A4 File Offset: 0x000135A4
		internal void WriteTopLevelProperty(ODataProperty property)
		{
			base.WritePayloadStart();
			this.WriteProperty(property, null, true, false, null, null, null, base.CreateDuplicatePropertyNamesChecker(), null);
			base.WritePayloadEnd();
		}

		/// <summary>
		/// Writes a collection of instance annotations in ATOM format.
		/// </summary>
		/// <param name="instanceAnnotations">Instance annotation collection to write.</param>
		/// <param name="tracker">The tracker to track which instance annotations have been written.</param>
		// Token: 0x0600060F RID: 1551 RVA: 0x000153D4 File Offset: 0x000135D4
		internal void WriteInstanceAnnotations(IEnumerable<AtomInstanceAnnotation> instanceAnnotations, InstanceAnnotationWriteTracker tracker)
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			foreach (AtomInstanceAnnotation atomInstanceAnnotation in instanceAnnotations)
			{
				if (!hashSet.Add(atomInstanceAnnotation.TermName))
				{
					throw new ODataException(Strings.JsonLightInstanceAnnotationWriter_DuplicateAnnotationNameInCollection(atomInstanceAnnotation.TermName));
				}
				if (!tracker.IsAnnotationWritten(atomInstanceAnnotation.TermName))
				{
					this.WriteInstanceAnnotation(atomInstanceAnnotation);
					tracker.MarkAnnotationWritten(atomInstanceAnnotation.TermName);
				}
			}
		}

		/// <summary>
		/// Writes a single instance annotation in ATOM format.
		/// </summary>
		/// <param name="instanceAnnotation">The instance annotation to write.</param>
		// Token: 0x06000610 RID: 1552 RVA: 0x00015464 File Offset: 0x00013664
		internal void WriteInstanceAnnotation(AtomInstanceAnnotation instanceAnnotation)
		{
			if (base.MessageWriterSettings.ShouldSkipAnnotation(instanceAnnotation.TermName))
			{
				return;
			}
			IEdmTypeReference edmTypeReference = MetadataUtils.LookupTypeOfValueTerm(instanceAnnotation.TermName, base.Model);
			this.WriteInstanceAnnotationStart(instanceAnnotation);
			ODataPrimitiveValue odataPrimitiveValue = instanceAnnotation.Value as ODataPrimitiveValue;
			if (odataPrimitiveValue != null)
			{
				this.WritePrimitiveInstanceAnnotationValue(odataPrimitiveValue, edmTypeReference);
			}
			else
			{
				ODataComplexValue odataComplexValue = instanceAnnotation.Value as ODataComplexValue;
				if (odataComplexValue != null)
				{
					this.WriteComplexValue(odataComplexValue, edmTypeReference, false, false, null, null, base.CreateDuplicatePropertyNamesChecker(), null, null, null, null);
				}
				else
				{
					ODataCollectionValue odataCollectionValue = instanceAnnotation.Value as ODataCollectionValue;
					if (odataCollectionValue != null)
					{
						this.WriteCollectionValue(odataCollectionValue, edmTypeReference, false, false);
					}
					else
					{
						if (edmTypeReference != null && !edmTypeReference.IsNullable)
						{
							throw new ODataException(Strings.ODataAtomPropertyAndValueSerializer_NullValueNotAllowedForInstanceAnnotation(instanceAnnotation.TermName, edmTypeReference.ODataFullName()));
						}
						this.WriteNullAttribute();
					}
				}
			}
			this.WriteInstanceAnnotationEnd();
		}

		/// <summary>
		/// Write the given collection of properties.
		/// </summary>
		/// <param name="owningType">The <see cref="T:Microsoft.Data.Edm.IEdmStructuredType" /> of the entry (or null if not metadata is available).</param>
		/// <param name="cachedProperties">Collection of cached properties for the entry.</param>
		/// <param name="isWritingCollection">true if we are writing a top level collection instead of an entry.</param>
		/// <param name="beforePropertiesAction">Action which is called before the properties are written, if there are any property.</param>
		/// <param name="afterPropertiesAction">Action which is called after the properties are written, if there are any property.</param>
		/// <param name="duplicatePropertyNamesChecker">The checker instance for duplicate property names.</param>
		/// <param name="epmValueCache">Cache of values used in EPM so that we avoid multiple enumerations of properties/items. (can be null)</param>
		/// <param name="epmSourcePathSegment">The EPM source path segment which points to the property which sub-properites we're writing. (can be null)</param>
		/// <param name="projectedProperties">Set of projected properties, or null if all properties should be written.</param>
		/// <returns>true if anything was written, false otherwise.</returns>
		// Token: 0x06000611 RID: 1553 RVA: 0x00015528 File Offset: 0x00013728
		internal bool WriteProperties(IEdmStructuredType owningType, IEnumerable<ODataProperty> cachedProperties, bool isWritingCollection, Action beforePropertiesAction, Action afterPropertiesAction, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, EpmValueCache epmValueCache, EpmSourcePathSegment epmSourcePathSegment, ProjectedPropertiesAnnotation projectedProperties)
		{
			if (cachedProperties == null)
			{
				return false;
			}
			bool flag = false;
			foreach (ODataProperty odataProperty in cachedProperties)
			{
				flag |= this.WriteProperty(odataProperty, owningType, false, isWritingCollection, flag ? null : beforePropertiesAction, epmValueCache, epmSourcePathSegment, duplicatePropertyNamesChecker, projectedProperties);
			}
			if (afterPropertiesAction != null && flag)
			{
				afterPropertiesAction();
			}
			return flag;
		}

		/// <summary>
		/// Writes a primitive value.
		/// </summary>
		/// <param name="value">The value to write.</param>
		/// <param name="collectionValidator">The collection validator instance.</param>
		/// <param name="expectedTypeReference">The expected type of the primitive value.</param>
		/// <param name="typeNameAnnotation">The optional type name annotation provided by the user on the OM for this primitive value. The annotation value will override whatever type name is being written.</param>
		// Token: 0x06000612 RID: 1554 RVA: 0x0001559C File Offset: 0x0001379C
		internal void WritePrimitiveValue(object value, CollectionWithoutExpectedTypeValidator collectionValidator, IEdmTypeReference expectedTypeReference, SerializationTypeNameAnnotation typeNameAnnotation)
		{
			IEdmPrimitiveTypeReference primitiveTypeReference = EdmLibraryExtensions.GetPrimitiveTypeReference(value.GetType());
			if (primitiveTypeReference == null)
			{
				throw new ODataException(Strings.ValidationUtils_UnsupportedPrimitiveType(value.GetType().FullName));
			}
			if (collectionValidator != null)
			{
				collectionValidator.ValidateCollectionItem(primitiveTypeReference.FullName(), EdmTypeKind.Primitive);
			}
			if (expectedTypeReference != null)
			{
				ValidationUtils.ValidateIsExpectedPrimitiveType(value, primitiveTypeReference, expectedTypeReference);
			}
			string text;
			string valueTypeNameForWriting = base.AtomOutputContext.TypeNameOracle.GetValueTypeNameForWriting(value, primitiveTypeReference, typeNameAnnotation, collectionValidator, out text);
			if (valueTypeNameForWriting != null && valueTypeNameForWriting != "Edm.String")
			{
				this.WritePropertyTypeAttribute(valueTypeNameForWriting);
			}
			AtomValueUtils.WritePrimitiveValue(base.XmlWriter, value);
		}

		/// <summary>
		/// Writes out the value of a complex property.
		/// </summary>
		/// <param name="complexValue">The complex value to write.</param>
		/// <param name="metadataTypeReference">The metadata type for the complex value.</param>
		/// <param name="isOpenPropertyType">true if the type name belongs to an open property.</param>
		/// <param name="isWritingCollection">true if we are writing a collection instead of an entry.</param>
		/// <param name="beforeValueAction">Action called before the complex value is written, if it's actually written.</param>
		/// <param name="afterValueAction">Action called after the copmlex value is written, if it's actually written.</param>
		/// <param name="duplicatePropertyNamesChecker">The checker instance for duplicate property names.</param>
		/// <param name="collectionValidator">The collection validator instance to validate the type names and type kinds of collection items; null if no validation is needed.</param>
		/// <param name="epmValueCache">Cache of values used in EPM so that we avoid multiple enumerations of properties/items. (can be null)</param>
		/// <param name="epmSourcePathSegment">The EPM source path segment which points to the property we're writing. (can be null)</param>
		/// <param name="projectedProperties">Set of projected properties, or null if all properties should be written.</param>
		/// <returns>true if anything was written, false otherwise.</returns>
		// Token: 0x06000613 RID: 1555 RVA: 0x00015658 File Offset: 0x00013858
		internal bool WriteComplexValue(ODataComplexValue complexValue, IEdmTypeReference metadataTypeReference, bool isOpenPropertyType, bool isWritingCollection, Action beforeValueAction, Action afterValueAction, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, CollectionWithoutExpectedTypeValidator collectionValidator, EpmValueCache epmValueCache, EpmSourcePathSegment epmSourcePathSegment, ProjectedPropertiesAnnotation projectedProperties)
		{
			string typeName = complexValue.TypeName;
			if (collectionValidator != null)
			{
				collectionValidator.ValidateCollectionItem(typeName, EdmTypeKind.Complex);
			}
			this.IncreaseRecursionDepth();
			IEdmComplexTypeReference edmComplexTypeReference = TypeNameOracle.ResolveAndValidateTypeNameForValue(base.Model, metadataTypeReference, complexValue, isOpenPropertyType).AsComplexOrNull();
			string text;
			typeName = base.AtomOutputContext.TypeNameOracle.GetValueTypeNameForWriting(complexValue, edmComplexTypeReference, complexValue.GetAnnotation<SerializationTypeNameAnnotation>(), collectionValidator, out text);
			Action action = beforeValueAction;
			if (typeName != null)
			{
				if (beforeValueAction != null)
				{
					action = delegate
					{
						beforeValueAction();
						this.WritePropertyTypeAttribute(typeName);
					};
				}
				else
				{
					this.WritePropertyTypeAttribute(typeName);
				}
			}
			if (base.MessageWriterSettings.WriterBehavior != null && base.MessageWriterSettings.WriterBehavior.UseV1ProviderBehavior && !object.ReferenceEquals(projectedProperties, ProjectedPropertiesAnnotation.EmptyProjectedPropertiesInstance))
			{
				IEdmComplexType edmComplexType = (IEdmComplexType)edmComplexTypeReference.Definition;
				if (base.Model.EpmCachedKeepPrimitiveInContent(edmComplexType) == null)
				{
					List<string> list = null;
					foreach (IEdmProperty edmProperty in from p in edmComplexType.Properties()
						where p.Type.IsODataPrimitiveTypeKind()
						select p)
					{
						EntityPropertyMappingAttribute entityPropertyMapping = EpmWriterUtils.GetEntityPropertyMapping(epmSourcePathSegment, edmProperty.Name);
						if (entityPropertyMapping != null && entityPropertyMapping.KeepInContent)
						{
							if (list == null)
							{
								list = new List<string>();
							}
							list.Add(edmProperty.Name);
						}
					}
					base.Model.SetAnnotationValue(edmComplexType, new CachedPrimitiveKeepInContentAnnotation(list));
				}
			}
			bool flag = this.WriteProperties((edmComplexTypeReference == null) ? null : edmComplexTypeReference.ComplexDefinition(), EpmValueCache.GetComplexValueProperties(epmValueCache, complexValue, true), isWritingCollection, action, afterValueAction, duplicatePropertyNamesChecker, epmValueCache, epmSourcePathSegment, projectedProperties);
			this.DecreaseRecursionDepth();
			return flag;
		}

		/// <summary>
		/// Asserts that the current recursion depth of values is zero. This should be true on all calls into this class from outside of this class.
		/// </summary>
		// Token: 0x06000614 RID: 1556 RVA: 0x00015854 File Offset: 0x00013A54
		[Conditional("DEBUG")]
		internal void AssertRecursionDepthIsZero()
		{
		}

		/// <summary>
		/// Write the items of a collection in ATOM format.
		/// </summary>
		/// <param name="collectionValue">The collection value to write.</param>
		/// <param name="propertyTypeReference">The type reference of the collection value (or null if not metadata is available).</param>
		/// <param name="isOpenPropertyType">true if the type name belongs to an open property.</param>
		/// <param name="isWritingCollection">true if we are writing a top-level collection instead of an entry.</param>
		// Token: 0x06000615 RID: 1557 RVA: 0x00015858 File Offset: 0x00013A58
		private void WriteCollectionValue(ODataCollectionValue collectionValue, IEdmTypeReference propertyTypeReference, bool isOpenPropertyType, bool isWritingCollection)
		{
			this.IncreaseRecursionDepth();
			IEdmCollectionTypeReference edmCollectionTypeReference = (IEdmCollectionTypeReference)TypeNameOracle.ResolveAndValidateTypeNameForValue(base.Model, propertyTypeReference, collectionValue, isOpenPropertyType);
			string text;
			string valueTypeNameForWriting = base.AtomOutputContext.TypeNameOracle.GetValueTypeNameForWriting(collectionValue, edmCollectionTypeReference, collectionValue.GetAnnotation<SerializationTypeNameAnnotation>(), null, out text);
			if (valueTypeNameForWriting != null)
			{
				this.WritePropertyTypeAttribute(valueTypeNameForWriting);
			}
			IEdmTypeReference edmTypeReference = ((edmCollectionTypeReference == null) ? null : edmCollectionTypeReference.ElementType());
			CollectionWithoutExpectedTypeValidator collectionWithoutExpectedTypeValidator = new CollectionWithoutExpectedTypeValidator(text);
			IEnumerable items = collectionValue.Items;
			if (items != null)
			{
				DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = null;
				foreach (object obj in items)
				{
					ValidationUtils.ValidateCollectionItem(obj, false);
					base.XmlWriter.WriteStartElement("d", "element", base.MessageWriterSettings.WriterBehavior.ODataNamespace);
					ODataComplexValue odataComplexValue = obj as ODataComplexValue;
					if (odataComplexValue != null)
					{
						if (duplicatePropertyNamesChecker == null)
						{
							duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
						}
						this.WriteComplexValue(odataComplexValue, edmTypeReference, false, isWritingCollection, null, null, duplicatePropertyNamesChecker, collectionWithoutExpectedTypeValidator, null, null, null);
						duplicatePropertyNamesChecker.Clear();
					}
					else
					{
						this.WritePrimitiveValue(obj, collectionWithoutExpectedTypeValidator, edmTypeReference, null);
					}
					base.XmlWriter.WriteEndElement();
				}
			}
			this.DecreaseRecursionDepth();
		}

		/// <summary>
		/// Writes the value of a primitive instance annotation.
		/// </summary>
		/// <param name="primitiveValue">The primitive value to write.</param>
		/// <param name="expectedTypeReference">The expected type of the annotation from the metadata.</param>
		// Token: 0x06000616 RID: 1558 RVA: 0x00015998 File Offset: 0x00013B98
		private void WritePrimitiveInstanceAnnotationValue(ODataPrimitiveValue primitiveValue, IEdmTypeReference expectedTypeReference)
		{
			object value = primitiveValue.Value;
			IEdmPrimitiveTypeReference primitiveTypeReference = EdmLibraryExtensions.GetPrimitiveTypeReference(value.GetType());
			string text = AtomInstanceAnnotation.LookupAttributeValueNotationNameByEdmTypeKind(primitiveTypeReference.PrimitiveKind());
			if (text != null)
			{
				if (expectedTypeReference != null)
				{
					ValidationUtils.ValidateIsExpectedPrimitiveType(primitiveValue.Value, primitiveTypeReference, expectedTypeReference);
				}
				base.XmlWriter.WriteAttributeString(text, AtomValueUtils.ConvertPrimitiveToString(value));
				return;
			}
			this.WritePrimitiveValue(value, null, expectedTypeReference, primitiveValue.GetAnnotation<SerializationTypeNameAnnotation>());
		}

		/// <summary>
		/// Writes a single property in ATOM format.
		/// </summary>
		/// <param name="property">The property to write out.</param>
		/// <param name="owningType">The owning type for the <paramref name="property" /> or null if no metadata is available.</param>
		/// <param name="isTopLevel">true if writing a top-level property payload; otherwise false.</param>
		/// <param name="isWritingCollection">true if we are writing a top-level collection instead of an entry.</param>
		/// <param name="beforePropertyAction">Action which is called before the property is written, if it's going to be written.</param>
		/// <param name="epmValueCache">Cache of values used in EPM so that we avoid multiple enumerations of properties/items. (can be null)</param>
		/// <param name="epmParentSourcePathSegment">The EPM source path segment which points to the property which sub-property we're writing. (can be null)</param>
		/// <param name="duplicatePropertyNamesChecker">The checker instance for duplicate property names.</param>
		/// <param name="projectedProperties">Set of projected properties, or null if all properties should be written.</param>
		/// <returns>true if the property was actually written, false otherwise.</returns>
		// Token: 0x06000617 RID: 1559 RVA: 0x000159FC File Offset: 0x00013BFC
		private bool WriteProperty(ODataProperty property, IEdmStructuredType owningType, bool isTopLevel, bool isWritingCollection, Action beforePropertyAction, EpmValueCache epmValueCache, EpmSourcePathSegment epmParentSourcePathSegment, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, ProjectedPropertiesAnnotation projectedProperties)
		{
			WriterValidationUtils.ValidatePropertyNotNull(property);
			object value = property.Value;
			string name = property.Name;
			EpmSourcePathSegment propertySourcePathSegment = EpmWriterUtils.GetPropertySourcePathSegment(epmParentSourcePathSegment, name);
			ODataComplexValue odataComplexValue = value as ODataComplexValue;
			ProjectedPropertiesAnnotation projectedPropertiesAnnotation = null;
			if (!this.ShouldWritePropertyInContent(owningType, projectedProperties, name, value, propertySourcePathSegment))
			{
				if (propertySourcePathSegment == null || odataComplexValue == null)
				{
					return false;
				}
				projectedPropertiesAnnotation = ProjectedPropertiesAnnotation.EmptyProjectedPropertiesInstance;
			}
			WriterValidationUtils.ValidatePropertyName(name);
			duplicatePropertyNamesChecker.CheckForDuplicatePropertyNames(property);
			IEdmProperty edmProperty = WriterValidationUtils.ValidatePropertyDefined(name, owningType, base.MessageWriterSettings.UndeclaredPropertyBehaviorKinds);
			IEdmTypeReference edmTypeReference = ((edmProperty == null) ? null : edmProperty.Type);
			if (value is ODataStreamReferenceValue)
			{
				throw new ODataException(Strings.ODataWriter_StreamPropertiesMustBePropertiesOfODataEntry(name));
			}
			if ((edmTypeReference != null && edmTypeReference.IsSpatial()) || (edmTypeReference == null && value is ISpatial))
			{
				ODataVersionChecker.CheckSpatialValue(base.Version);
			}
			if (value == null)
			{
				this.WriteNullPropertyValue(edmTypeReference, name, isTopLevel, isWritingCollection, beforePropertyAction);
				return true;
			}
			bool flag = owningType != null && owningType.IsOpen && edmTypeReference == null;
			if (flag)
			{
				ValidationUtils.ValidateOpenPropertyValue(name, value, base.MessageWriterSettings.UndeclaredPropertyBehaviorKinds);
			}
			if (odataComplexValue != null)
			{
				return this.WriteComplexValueProperty(odataComplexValue, name, isTopLevel, isWritingCollection, beforePropertyAction, epmValueCache, edmTypeReference, flag, propertySourcePathSegment, projectedPropertiesAnnotation);
			}
			ODataCollectionValue odataCollectionValue = value as ODataCollectionValue;
			if (odataCollectionValue != null)
			{
				this.WriteCollectionValueProperty(odataCollectionValue, name, isTopLevel, isWritingCollection, beforePropertyAction, edmTypeReference, flag);
				return true;
			}
			this.WritePropertyStart(beforePropertyAction, name, isWritingCollection, isTopLevel);
			SerializationTypeNameAnnotation annotation = property.ODataValue.GetAnnotation<SerializationTypeNameAnnotation>();
			this.WritePrimitiveValue(value, null, edmTypeReference, annotation);
			this.WritePropertyEnd();
			return true;
		}

		/// <summary>
		/// Writes a property with a complex value in ATOM format.
		/// </summary>
		/// <param name="complexValue">The complex value to write.</param>
		/// <param name="propertyName">The name of the property being written.</param>
		/// <param name="isTopLevel">true if writing a top-level property payload; otherwise false.</param>
		/// <param name="isWritingCollection">true if we are writing a top-level collection instead of an entry.</param>
		/// <param name="beforeValueAction">Action called before the complex value is written, if it's actually written.</param>
		/// <param name="epmValueCache">Cache of values used in EPM so that we avoid multiple enumerations of properties/items. (can be null)</param>
		/// <param name="propertyTypeReference">The type information for the property being written.</param>
		/// <param name="isOpenPropertyType">true if the type name belongs to an open property.</param>
		/// <param name="epmSourcePathSegment">The EPM source path segment which points to the property we're writing. (can be null)</param>
		/// <param name="complexValueProjectedProperties">Set of projected properties, or null if all properties should be written.</param>
		/// <returns>true if anything was written, false otherwise.</returns>
		// Token: 0x06000618 RID: 1560 RVA: 0x00015B88 File Offset: 0x00013D88
		private bool WriteComplexValueProperty(ODataComplexValue complexValue, string propertyName, bool isTopLevel, bool isWritingCollection, Action beforeValueAction, EpmValueCache epmValueCache, IEdmTypeReference propertyTypeReference, bool isOpenPropertyType, EpmSourcePathSegment epmSourcePathSegment, ProjectedPropertiesAnnotation complexValueProjectedProperties)
		{
			DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
			if (isTopLevel)
			{
				this.WritePropertyStart(beforeValueAction, propertyName, isWritingCollection, true);
				this.WriteComplexValue(complexValue, propertyTypeReference, isOpenPropertyType, isWritingCollection, null, null, duplicatePropertyNamesChecker, null, epmValueCache, epmSourcePathSegment, null);
				this.WritePropertyEnd();
				return true;
			}
			return this.WriteComplexValue(complexValue, propertyTypeReference, isOpenPropertyType, isWritingCollection, delegate
			{
				this.WritePropertyStart(beforeValueAction, propertyName, isWritingCollection, false);
			}, new Action(this.WritePropertyEnd), duplicatePropertyNamesChecker, null, epmValueCache, epmSourcePathSegment, complexValueProjectedProperties);
		}

		/// <summary>
		/// Writes a property with a collection value in ATOM format.
		/// </summary>
		/// <param name="collectionValue">The collection value to write.</param>
		/// <param name="propertyName">The name of the property being written.</param>
		/// <param name="isTopLevel">true if writing a top-level property payload; otherwise false.</param>
		/// <param name="isWritingTopLevelCollection">true if writing a top-level collection payload instead of an entry.</param>
		/// <param name="beforePropertyAction">Action which is called before the property is written, if it's going to be written.</param>
		/// <param name="propertyTypeReference">The type reference of the collection value (or null if no metadata is available).</param>
		/// <param name="isOpenPropertyType">true if this property is undeclared and the owning type is open.</param>
		// Token: 0x06000619 RID: 1561 RVA: 0x00015C30 File Offset: 0x00013E30
		private void WriteCollectionValueProperty(ODataCollectionValue collectionValue, string propertyName, bool isTopLevel, bool isWritingTopLevelCollection, Action beforePropertyAction, IEdmTypeReference propertyTypeReference, bool isOpenPropertyType)
		{
			ODataVersionChecker.CheckCollectionValueProperties(base.Version, propertyName);
			this.WritePropertyStart(beforePropertyAction, propertyName, isWritingTopLevelCollection, isTopLevel);
			this.WriteCollectionValue(collectionValue, propertyTypeReference, isOpenPropertyType, isWritingTopLevelCollection);
			this.WritePropertyEnd();
		}

		/// <summary>
		/// Determines if the property with the specified value should be written into content or not.
		/// </summary>
		/// <param name="owningType">The owning type of the property to be checked.</param>
		/// <param name="projectedProperties">The set of projected properties for the <paramref name="owningType" /></param>
		/// <param name="propertyName">The name of the property to be checked.</param>
		/// <param name="propertyValue">The property value to write.</param>
		/// <param name="epmSourcePathSegment">The EPM source path segment for the property being written.</param>
		/// <returns>true if the property should be written into content, or false otherwise</returns>
		// Token: 0x0600061A RID: 1562 RVA: 0x00015C60 File Offset: 0x00013E60
		private bool ShouldWritePropertyInContent(IEdmStructuredType owningType, ProjectedPropertiesAnnotation projectedProperties, string propertyName, object propertyValue, EpmSourcePathSegment epmSourcePathSegment)
		{
			bool flag = !projectedProperties.ShouldSkipProperty(propertyName);
			bool flag2 = base.MessageWriterSettings.WriterBehavior != null && base.MessageWriterSettings.WriterBehavior.UseV1ProviderBehavior;
			if (flag2 && owningType != null && owningType.IsODataComplexTypeKind())
			{
				IEdmComplexType edmComplexType = (IEdmComplexType)owningType;
				CachedPrimitiveKeepInContentAnnotation cachedPrimitiveKeepInContentAnnotation = base.Model.EpmCachedKeepPrimitiveInContent(edmComplexType);
				if (cachedPrimitiveKeepInContentAnnotation != null && cachedPrimitiveKeepInContentAnnotation.IsKeptInContent(propertyName))
				{
					return flag;
				}
			}
			if (propertyValue == null && epmSourcePathSegment != null)
			{
				return true;
			}
			EntityPropertyMappingAttribute entityPropertyMapping = EpmWriterUtils.GetEntityPropertyMapping(epmSourcePathSegment);
			if (entityPropertyMapping == null)
			{
				return flag;
			}
			string text = propertyValue as string;
			if (text != null && text.Length == 0)
			{
				switch (entityPropertyMapping.TargetSyndicationItem)
				{
				case SyndicationItemProperty.AuthorEmail:
				case SyndicationItemProperty.AuthorUri:
				case SyndicationItemProperty.ContributorEmail:
				case SyndicationItemProperty.ContributorUri:
					return true;
				}
			}
			return entityPropertyMapping.KeepInContent && flag;
		}

		/// <summary>
		/// Writes a null property value in Atom format.
		/// </summary>
		/// <param name="propertyTypeReference">The property type or null if we don't have any.</param>
		/// <param name="propertyName">The name of the property to write out.</param>
		/// <param name="isTopLevel">true if writing a top-level property payload; otherwise false.</param>
		/// <param name="isWritingCollection">true if we are writing a collection instead of an entry.</param>
		/// <param name="beforePropertyAction">Action which is called before the property is written, if it's going to be written.</param>
		// Token: 0x0600061B RID: 1563 RVA: 0x00015D34 File Offset: 0x00013F34
		private void WriteNullPropertyValue(IEdmTypeReference propertyTypeReference, string propertyName, bool isTopLevel, bool isWritingCollection, Action beforePropertyAction)
		{
			WriterValidationUtils.ValidateNullPropertyValue(propertyTypeReference, propertyName, base.MessageWriterSettings.WriterBehavior, base.Model);
			this.WritePropertyStart(beforePropertyAction, propertyName, isWritingCollection, isTopLevel);
			if (propertyTypeReference != null && !base.UseDefaultFormatBehavior)
			{
				string text = propertyTypeReference.ODataFullName();
				if (text != "Edm.String" && (propertyTypeReference.IsODataPrimitiveTypeKind() || base.UseServerFormatBehavior))
				{
					this.WritePropertyTypeAttribute(text);
				}
			}
			this.WriteNullAttribute();
			this.WritePropertyEnd();
		}

		/// <summary>
		/// Writes the property start element.
		/// </summary>
		/// <param name="beforePropertyCallback">Action called before anything else is written (if it's not null).</param>
		/// <param name="propertyName">The name of the property to write.</param>
		/// <param name="isWritingCollection">true if we are writing a collection instead of an entry.</param>
		/// <param name="isTopLevel">true if writing a top-level property payload; otherwise false.</param>
		// Token: 0x0600061C RID: 1564 RVA: 0x00015DA8 File Offset: 0x00013FA8
		private void WritePropertyStart(Action beforePropertyCallback, string propertyName, bool isWritingCollection, bool isTopLevel)
		{
			if (beforePropertyCallback != null)
			{
				beforePropertyCallback();
			}
			base.XmlWriter.WriteStartElement(isWritingCollection ? string.Empty : "d", propertyName, base.MessageWriterSettings.WriterBehavior.ODataNamespace);
			if (isTopLevel)
			{
				ODataAtomSerializer.DefaultNamespaceFlags defaultNamespaceFlags = ODataAtomSerializer.DefaultNamespaceFlags.ODataMetadata | ODataAtomSerializer.DefaultNamespaceFlags.GeoRss | ODataAtomSerializer.DefaultNamespaceFlags.Gml;
				if (!base.MessageWriterSettings.AlwaysUseDefaultXmlNamespaceForRootElement)
				{
					defaultNamespaceFlags |= ODataAtomSerializer.DefaultNamespaceFlags.OData;
				}
				base.WriteDefaultNamespaceAttributes(defaultNamespaceFlags);
			}
		}

		/// <summary>
		/// Writes the property end element.
		/// </summary>
		// Token: 0x0600061D RID: 1565 RVA: 0x00015E08 File Offset: 0x00014008
		private void WritePropertyEnd()
		{
			base.XmlWriter.WriteEndElement();
		}

		/// <summary>
		/// Writes the instance annotation start element.
		/// </summary>
		/// <param name="instanceAnnotation">The the instance annotation to write.</param>
		// Token: 0x0600061E RID: 1566 RVA: 0x00015E18 File Offset: 0x00014018
		private void WriteInstanceAnnotationStart(AtomInstanceAnnotation instanceAnnotation)
		{
			base.XmlWriter.WriteStartElement("annotation", "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata");
			base.XmlWriter.WriteAttributeString("term", string.Empty, instanceAnnotation.TermName);
			if (!string.IsNullOrEmpty(instanceAnnotation.Target))
			{
				base.XmlWriter.WriteAttributeString("target", string.Empty, instanceAnnotation.Target);
			}
		}

		/// <summary>
		/// Writes the instance annotation end element.
		/// </summary>
		// Token: 0x0600061F RID: 1567 RVA: 0x00015E7D File Offset: 0x0001407D
		private void WriteInstanceAnnotationEnd()
		{
			base.XmlWriter.WriteEndElement();
		}

		/// <summary>
		/// Writes the m:type attribute for a property given the name of the type.
		/// </summary>
		/// <param name="typeName">The type name to write.</param>
		// Token: 0x06000620 RID: 1568 RVA: 0x00015E8A File Offset: 0x0001408A
		private void WritePropertyTypeAttribute(string typeName)
		{
			base.XmlWriter.WriteAttributeString("m", "type", "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata", typeName);
		}

		/// <summary>
		/// Write the m:null attribute with a value of 'true'
		/// </summary>
		// Token: 0x06000621 RID: 1569 RVA: 0x00015EA7 File Offset: 0x000140A7
		private void WriteNullAttribute()
		{
			base.XmlWriter.WriteAttributeString("m", "null", "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata", "true");
		}

		/// <summary>
		/// Increases the recursion depth of values by 1. This will throw if the recursion depth exceeds the current limit.
		/// </summary>
		// Token: 0x06000622 RID: 1570 RVA: 0x00015EC8 File Offset: 0x000140C8
		private void IncreaseRecursionDepth()
		{
			ValidationUtils.IncreaseAndValidateRecursionDepth(ref this.recursionDepth, base.MessageWriterSettings.MessageQuotas.MaxNestingDepth);
		}

		/// <summary>
		/// Decreases the recursion depth of values by 1.
		/// </summary>
		// Token: 0x06000623 RID: 1571 RVA: 0x00015EE5 File Offset: 0x000140E5
		private void DecreaseRecursionDepth()
		{
			this.recursionDepth--;
		}

		/// <summary>
		/// The current recursion depth of values written by this serializer.
		/// </summary>
		// Token: 0x0400027B RID: 635
		private int recursionDepth;
	}
}
