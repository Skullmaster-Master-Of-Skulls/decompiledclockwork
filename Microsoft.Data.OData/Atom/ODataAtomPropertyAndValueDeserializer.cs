using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Xml;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// OData ATOM deserializer for properties and value types.
	/// </summary>
	// Token: 0x020000EC RID: 236
	internal class ODataAtomPropertyAndValueDeserializer : ODataAtomDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomInputContext">The ATOM input context to read from.</param>
		// Token: 0x060005E0 RID: 1504 RVA: 0x00014564 File Offset: 0x00012764
		internal ODataAtomPropertyAndValueDeserializer(ODataAtomInputContext atomInputContext)
			: base(atomInputContext)
		{
			XmlNameTable nameTable = base.XmlReader.NameTable;
			this.EmptyNamespace = nameTable.Add(string.Empty);
			this.ODataNullAttributeName = nameTable.Add("null");
			this.ODataCollectionItemElementName = nameTable.Add("element");
			this.AtomTypeAttributeName = nameTable.Add("type");
		}

		/// <summary>
		/// This method creates and reads the property from the input and 
		/// returns an <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.
		/// </summary>
		/// <param name="expectedProperty">The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> producing the property to be read.</param>
		/// <param name="expectedPropertyTypeReference">The expected type of the property to read.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataProperty" /> representing the read property.</returns>
		// Token: 0x060005E1 RID: 1505 RVA: 0x000145C8 File Offset: 0x000127C8
		internal ODataProperty ReadTopLevelProperty(IEdmStructuralProperty expectedProperty, IEdmTypeReference expectedPropertyTypeReference)
		{
			base.ReadPayloadStart();
			if (!base.UseServerFormatBehavior && !base.XmlReader.NamespaceEquals(base.XmlReader.ODataNamespace))
			{
				throw new ODataException(Strings.ODataAtomPropertyAndValueDeserializer_TopLevelPropertyElementWrongNamespace(base.XmlReader.NamespaceURI, base.XmlReader.ODataNamespace));
			}
			string expectedPropertyName = ReaderUtils.GetExpectedPropertyName(expectedProperty);
			ODataProperty odataProperty = this.ReadProperty(expectedPropertyName, expectedPropertyTypeReference, ODataNullValueBehaviorKind.Default, false);
			base.ReadPayloadEnd();
			return odataProperty;
		}

		/// <summary>
		/// Reads the primitive, complex or collection value.
		/// </summary>
		/// <param name="expectedValueTypeReference">The expected type reference of the value.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use (cached), or null if new one should be created.</param>
		/// <param name="collectionValidator">The collection validator instance if no expected item type has been specified; otherwise null.</param>
		/// <param name="validateNullValue">true to validate a null value (i.e., throw if a null value is being written for a non-nullable property); otherwise false.</param>
		/// <param name="epmPresent">Whether any EPM mappings exist.</param>
		/// <returns>The value read (null, primitive CLR value, ODataComplexValue or ODataCollectionValue).</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element    - The XML element containing the value to read (also the attributes will be read from it)
		/// Post-Condition:  XmlNodeType.EndElement - The end tag of the element.
		///                  XmlNodeType.Element    - The empty element node.
		/// </remarks>
		// Token: 0x060005E2 RID: 1506 RVA: 0x00014638 File Offset: 0x00012838
		internal object ReadNonEntityValue(IEdmTypeReference expectedValueTypeReference, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, CollectionWithoutExpectedTypeValidator collectionValidator, bool validateNullValue, bool epmPresent)
		{
			return this.ReadNonEntityValueImplementation(expectedValueTypeReference, duplicatePropertyNamesChecker, collectionValidator, validateNullValue, epmPresent, null);
		}

		/// <summary>
		/// Determines the kind of value to read based on the payload shape.
		/// </summary>
		/// <returns>The kind of type of the value to read.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element -   The XML element containing the value to get the kind for.
		/// Post-Condition:  XmlNodeType.Element -   The XML element containing the value to get the kind for.
		/// </remarks>
		// Token: 0x060005E3 RID: 1507 RVA: 0x00014658 File Offset: 0x00012858
		protected EdmTypeKind GetNonEntityValueKind()
		{
			if (base.XmlReader.IsEmptyElement)
			{
				return EdmTypeKind.Primitive;
			}
			base.XmlReader.StartBuffering();
			EdmTypeKind edmTypeKind;
			try
			{
				base.XmlReader.Read();
				bool flag = false;
				for (;;)
				{
					XmlNodeType nodeType = base.XmlReader.NodeType;
					if (nodeType != XmlNodeType.Element)
					{
						if (nodeType != XmlNodeType.EndElement)
						{
							base.XmlReader.Skip();
						}
					}
					else
					{
						if (base.XmlReader.NamespaceEquals(base.XmlReader.ODataNamespace))
						{
							if (!base.XmlReader.LocalNameEquals(this.ODataCollectionItemElementName) || base.Version < ODataVersion.V3)
							{
								break;
							}
							flag = true;
						}
						base.XmlReader.Skip();
					}
					if (base.XmlReader.NodeType == XmlNodeType.EndElement)
					{
						goto Block_9;
					}
				}
				return EdmTypeKind.Complex;
				Block_9:
				edmTypeKind = (flag ? EdmTypeKind.Collection : EdmTypeKind.Primitive);
			}
			finally
			{
				base.XmlReader.StopBuffering();
			}
			return edmTypeKind;
		}

		/// <summary>
		/// Reads the 'type' and 'isNull' attributes of a value.
		/// </summary>
		/// <param name="typeName">The value of the 'type' attribute or null if no 'type' attribute exists.</param>
		/// <param name="isNull">The value of the 'isNull' attribute or null if no 'isNull' attribute exists.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element    - The element to read attributes from.
		/// Post-Condition: XmlNodeType.Element    - The element to read attributes from.
		/// </remarks>
		// Token: 0x060005E4 RID: 1508 RVA: 0x00014730 File Offset: 0x00012930
		protected void ReadNonEntityValueAttributes(out string typeName, out bool isNull)
		{
			typeName = null;
			isNull = false;
			while (base.XmlReader.MoveToNextAttribute())
			{
				if (base.XmlReader.NamespaceEquals(base.XmlReader.ODataMetadataNamespace))
				{
					if (base.XmlReader.LocalNameEquals(this.AtomTypeAttributeName))
					{
						typeName = base.XmlReader.Value;
					}
					else if (base.XmlReader.LocalNameEquals(this.ODataNullAttributeName))
					{
						isNull = ODataAtomReaderUtils.ReadMetadataNullAttributeValue(base.XmlReader.Value);
						break;
					}
				}
				else if (base.UseClientFormatBehavior && base.XmlReader.NamespaceEquals(this.EmptyNamespace) && base.XmlReader.LocalNameEquals(this.AtomTypeAttributeName))
				{
					typeName = typeName ?? base.XmlReader.Value;
				}
			}
			base.XmlReader.MoveToElement();
		}

		/// <summary>
		/// Reads the content of a properties in an element (complex value, m:properties, ...)
		/// </summary>
		/// <param name="structuredType">The type which should declare the properties to be read. Optional.</param>
		/// <param name="properties">The list of properties to add properties to.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use.</param>
		/// <param name="epmPresent">Whether any EPM mappings exist.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element    - The element to read properties from.
		/// Post-Condition: XmlNodeType.Element    - The element to read properties from if it is an empty element.
		///                 XmlNodeType.EndElement - The end element of the element to read properties from.
		/// </remarks>
		// Token: 0x060005E5 RID: 1509 RVA: 0x00014806 File Offset: 0x00012A06
		protected void ReadProperties(IEdmStructuredType structuredType, ReadOnlyEnumerable<ODataProperty> properties, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, bool epmPresent)
		{
			this.ReadPropertiesImplementation(structuredType, properties, duplicatePropertyNamesChecker, epmPresent);
		}

		/// <summary>
		/// Reads the primitive, complex or collection value.
		/// </summary>
		/// <param name="expectedTypeReference">The expected type reference of the value.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use (cached), or null if new one should be created.</param>
		/// <param name="collectionValidator">The collection validator instance if no expected item type has been specified; otherwise null.</param>
		/// <param name="validateNullValue">true to validate a null value (i.e., throw if a null value is being written for a non-nullable property); otherwise false.</param>
		/// <param name="epmPresent">Whether any EPM mappings exist.</param>
		/// <param name="propertyName">The name of the property whose value is being read, if applicable (used for error reporting).</param>
		/// <returns>The value read (null, primitive CLR value, ODataComplexValue or ODataCollectionValue).</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element    - The XML element containing the value to read (also the attributes will be read from it)
		/// Post-Condition:  XmlNodeType.EndElement - The end tag of the element.
		///                  XmlNodeType.Element    - The empty element node.
		/// </remarks>
		// Token: 0x060005E6 RID: 1510 RVA: 0x00014814 File Offset: 0x00012A14
		private object ReadNonEntityValueImplementation(IEdmTypeReference expectedTypeReference, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, CollectionWithoutExpectedTypeValidator collectionValidator, bool validateNullValue, bool epmPresent, string propertyName)
		{
			string itemTypeNameFromCollection;
			bool flag;
			this.ReadNonEntityValueAttributes(out itemTypeNameFromCollection, out flag);
			if (!flag)
			{
				bool flag2 = false;
				if (collectionValidator != null && itemTypeNameFromCollection == null)
				{
					itemTypeNameFromCollection = collectionValidator.ItemTypeNameFromCollection;
					EdmTypeKind itemTypeKindFromCollection = collectionValidator.ItemTypeKindFromCollection;
					flag2 = itemTypeKindFromCollection != EdmTypeKind.None;
				}
				EdmTypeKind edmTypeKind;
				SerializationTypeNameAnnotation serializationTypeNameAnnotation;
				IEdmTypeReference edmTypeReference = ReaderValidationUtils.ResolvePayloadTypeNameAndComputeTargetType(EdmTypeKind.None, ODataAtomPropertyAndValueDeserializer.edmStringType, expectedTypeReference, itemTypeNameFromCollection, base.Model, base.MessageReaderSettings, base.Version, new Func<EdmTypeKind>(this.GetNonEntityValueKind), out edmTypeKind, out serializationTypeNameAnnotation);
				if (flag2)
				{
					serializationTypeNameAnnotation = new SerializationTypeNameAnnotation
					{
						TypeName = null
					};
				}
				if (collectionValidator != null)
				{
					collectionValidator.ValidateCollectionItem(itemTypeNameFromCollection, edmTypeKind);
				}
				switch (edmTypeKind)
				{
				case EdmTypeKind.Primitive:
					return this.ReadPrimitiveValue(edmTypeReference.AsPrimitive());
				case EdmTypeKind.Complex:
					return this.ReadComplexValue((edmTypeReference == null) ? null : edmTypeReference.AsComplex(), itemTypeNameFromCollection, serializationTypeNameAnnotation, duplicatePropertyNamesChecker, epmPresent);
				case EdmTypeKind.Collection:
				{
					IEdmCollectionTypeReference edmCollectionTypeReference = ValidationUtils.ValidateCollectionType(edmTypeReference);
					return this.ReadCollectionValue(edmCollectionTypeReference, itemTypeNameFromCollection, serializationTypeNameAnnotation);
				}
				}
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataAtomPropertyAndValueDeserializer_ReadNonEntityValue));
			}
			return this.ReadNullValue(expectedTypeReference, validateNullValue, propertyName);
		}

		/// <summary>
		/// Read a null value from the payload.
		/// </summary>
		/// <param name="expectedTypeReference">The expected type reference (for validation purposes).</param>
		/// <param name="validateNullValue">true to validate the value against the <paramref name="expectedTypeReference" />.</param>
		/// <param name="propertyName">The name of the property whose value is being read, if applicable (used for error reporting).</param>
		/// <returns>The null value.</returns>
		// Token: 0x060005E7 RID: 1511 RVA: 0x0001492D File Offset: 0x00012B2D
		private object ReadNullValue(IEdmTypeReference expectedTypeReference, bool validateNullValue, string propertyName)
		{
			base.XmlReader.SkipElementContent();
			ReaderValidationUtils.ValidateNullValue(base.Model, expectedTypeReference, base.MessageReaderSettings, validateNullValue, base.Version, propertyName);
			return null;
		}

		/// <summary>
		/// Reads the content of a properties in an element (complex value, m:properties, ...)
		/// </summary>
		/// <param name="structuredType">The type which should declare the properties to be read. Optional.</param>
		/// <param name="properties">The list of properties to add properties to.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use.</param>
		/// <param name="epmPresent">Whether any EPM mappings exist.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element    - The element to read properties from.
		/// Post-Condition: XmlNodeType.Element    - The element to read properties from if it is an empty element.
		///                 XmlNodeType.EndElement - The end element of the element to read properties from.
		/// </remarks>
		// Token: 0x060005E8 RID: 1512 RVA: 0x00014958 File Offset: 0x00012B58
		private void ReadPropertiesImplementation(IEdmStructuredType structuredType, ReadOnlyEnumerable<ODataProperty> properties, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, bool epmPresent)
		{
			if (!base.XmlReader.IsEmptyElement)
			{
				base.XmlReader.ReadStartElement();
				IEdmProperty edmProperty;
				for (;;)
				{
					XmlNodeType nodeType = base.XmlReader.NodeType;
					if (nodeType != XmlNodeType.Element)
					{
						if (nodeType != XmlNodeType.EndElement)
						{
							base.XmlReader.Skip();
						}
					}
					else if (base.XmlReader.NamespaceEquals(base.XmlReader.ODataNamespace))
					{
						edmProperty = null;
						bool flag = false;
						bool flag2 = false;
						if (structuredType != null)
						{
							edmProperty = ReaderValidationUtils.ValidateValuePropertyDefined(base.XmlReader.LocalName, structuredType, base.MessageReaderSettings, out flag2);
							if (edmProperty != null && edmProperty.PropertyKind == EdmPropertyKind.Navigation)
							{
								break;
							}
							flag = edmProperty == null;
						}
						if (flag2)
						{
							base.XmlReader.Skip();
						}
						else
						{
							ODataNullValueBehaviorKind odataNullValueBehaviorKind = ((base.ReadingResponse || edmProperty == null) ? ODataNullValueBehaviorKind.Default : base.Model.NullValueReadBehaviorKind(edmProperty));
							ODataProperty odataProperty = this.ReadProperty((edmProperty == null) ? null : edmProperty.Name, (edmProperty == null) ? null : edmProperty.Type, odataNullValueBehaviorKind, epmPresent);
							if (odataProperty != null)
							{
								if (flag)
								{
									ValidationUtils.ValidateOpenPropertyValue(odataProperty.Name, odataProperty.Value, base.MessageReaderSettings.UndeclaredPropertyBehaviorKinds);
								}
								duplicatePropertyNamesChecker.CheckForDuplicatePropertyNames(odataProperty);
								properties.AddToSourceList(odataProperty);
							}
						}
					}
					else
					{
						base.XmlReader.Skip();
					}
					if (base.XmlReader.NodeType == XmlNodeType.EndElement)
					{
						return;
					}
				}
				throw new ODataException(Strings.ODataAtomPropertyAndValueDeserializer_NavigationPropertyInProperties(edmProperty.Name, structuredType));
			}
		}

		/// <summary>
		/// Reads a property.
		/// </summary>
		/// <param name="expectedPropertyName">The expected property name to be read from the payload (or null if no expected property name was specified).</param>
		/// <param name="expectedPropertyTypeReference">The expected type reference of the property value.</param>
		/// <param name="nullValueReadBehaviorKind">Behavior to use when reading null value for the property.</param>
		/// <param name="epmPresent">Whether any EPM mappings exist.</param>
		/// <returns>The ODataProperty representing the property in question; if null is returned from this method it means that the property is to be ignored.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element - The XML element representing the property to read.
		///                                        Note that the method does NOT check for the property name neither it resolves the property against metadata.
		/// Post-Condition:  Any                 - The node after the property.
		/// </remarks>
		// Token: 0x060005E9 RID: 1513 RVA: 0x00014AB4 File Offset: 0x00012CB4
		private ODataProperty ReadProperty(string expectedPropertyName, IEdmTypeReference expectedPropertyTypeReference, ODataNullValueBehaviorKind nullValueReadBehaviorKind, bool epmPresent)
		{
			ODataProperty odataProperty = new ODataProperty();
			string localName = base.XmlReader.LocalName;
			ValidationUtils.ValidatePropertyName(localName);
			ReaderValidationUtils.ValidateExpectedPropertyName(expectedPropertyName, localName);
			odataProperty.Name = localName;
			object obj = this.ReadNonEntityValueImplementation(expectedPropertyTypeReference, null, null, nullValueReadBehaviorKind == ODataNullValueBehaviorKind.Default, epmPresent, localName);
			if (nullValueReadBehaviorKind == ODataNullValueBehaviorKind.IgnoreValue && obj == null)
			{
				odataProperty = null;
			}
			else
			{
				odataProperty.Value = obj;
			}
			base.XmlReader.Read();
			return odataProperty;
		}

		/// <summary>
		/// Read a primitive value from the reader.
		/// </summary>
		/// <param name="actualValueTypeReference">The type of the value to read.</param>
		/// <returns>The value read from the payload and converted as appropriate to the target type.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element   - the element to read the value for.
		///                  XmlNodeType.Attribute - an attribute on the element to read the value for.
		/// Post-Condition:  XmlNodeType.Element    - the element was empty.
		///                  XmlNodeType.EndElement - the element had some value.
		///
		/// Note that this method will not read null values, those should be handled by the caller already.
		/// </remarks>
		// Token: 0x060005EA RID: 1514 RVA: 0x00014B18 File Offset: 0x00012D18
		private object ReadPrimitiveValue(IEdmPrimitiveTypeReference actualValueTypeReference)
		{
			return AtomValueUtils.ReadPrimitiveValue(base.XmlReader, actualValueTypeReference);
		}

		/// <summary>
		/// Read a complex value from the reader.
		/// </summary>
		/// <param name="complexTypeReference">The type reference of the value to read (or null if no type is available).</param>
		/// <param name="payloadTypeName">The name of the type specified in the payload.</param>
		/// <param name="serializationTypeNameAnnotation">The serialization type name for the complex value (possibly null).</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use (cached), or null if new one should be created.</param>
		/// <param name="epmPresent">Whether any EPM mappings exist.</param>
		/// <returns>The value read from the payload.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element   - the element to read the value for.
		///                  XmlNodeType.Attribute - an attribute on the element to read the value for.
		/// Post-Condition:  XmlNodeType.EndElement - the element has been read.
		///
		/// Note that this method will not read null values, those should be handled by the caller already.
		/// </remarks>
		// Token: 0x060005EB RID: 1515 RVA: 0x00014B34 File Offset: 0x00012D34
		private ODataComplexValue ReadComplexValue(IEdmComplexTypeReference complexTypeReference, string payloadTypeName, SerializationTypeNameAnnotation serializationTypeNameAnnotation, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, bool epmPresent)
		{
			this.IncreaseRecursionDepth();
			ODataComplexValue odataComplexValue = new ODataComplexValue();
			IEdmComplexType edmComplexType = ((complexTypeReference == null) ? null : ((IEdmComplexType)complexTypeReference.Definition));
			odataComplexValue.TypeName = ((edmComplexType == null) ? payloadTypeName : edmComplexType.ODataFullName());
			if (serializationTypeNameAnnotation != null)
			{
				odataComplexValue.SetAnnotation<SerializationTypeNameAnnotation>(serializationTypeNameAnnotation);
			}
			base.XmlReader.MoveToElement();
			if (duplicatePropertyNamesChecker == null)
			{
				duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
			}
			else
			{
				duplicatePropertyNamesChecker.Clear();
			}
			ReadOnlyEnumerable<ODataProperty> readOnlyEnumerable = new ReadOnlyEnumerable<ODataProperty>();
			this.ReadPropertiesImplementation(edmComplexType, readOnlyEnumerable, duplicatePropertyNamesChecker, epmPresent);
			odataComplexValue.Properties = readOnlyEnumerable;
			this.DecreaseRecursionDepth();
			return odataComplexValue;
		}

		/// <summary>
		/// Read a collection from the reader.
		/// </summary>
		/// <param name="collectionTypeReference">The type of the collection to read (or null if no type is available).</param>
		/// <param name="payloadTypeName">The name of the collection type specified in the payload.</param>
		/// <param name="serializationTypeNameAnnotation">The serialization type name for the collection value (possibly null).</param>
		/// <returns>The value read from the payload.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element   - the element to read the value for.
		///                  XmlNodeType.Attribute - an attribute on the element to read the value for.
		/// Post-Condition:  XmlNodeType.Element    - the element was empty.
		///                  XmlNodeType.EndElement - the element had some value.
		///
		/// Note that this method will not read null values, those should be handled by the caller already.
		/// </remarks>
		// Token: 0x060005EC RID: 1516 RVA: 0x00014BBC File Offset: 0x00012DBC
		private ODataCollectionValue ReadCollectionValue(IEdmCollectionTypeReference collectionTypeReference, string payloadTypeName, SerializationTypeNameAnnotation serializationTypeNameAnnotation)
		{
			this.IncreaseRecursionDepth();
			ODataCollectionValue odataCollectionValue = new ODataCollectionValue();
			odataCollectionValue.TypeName = ((collectionTypeReference == null) ? payloadTypeName : collectionTypeReference.ODataFullName());
			if (serializationTypeNameAnnotation != null)
			{
				odataCollectionValue.SetAnnotation<SerializationTypeNameAnnotation>(serializationTypeNameAnnotation);
			}
			base.XmlReader.MoveToElement();
			List<object> list = new List<object>();
			if (!base.XmlReader.IsEmptyElement)
			{
				base.XmlReader.ReadStartElement();
				IEdmTypeReference edmTypeReference = ((collectionTypeReference == null) ? null : collectionTypeReference.ElementType());
				DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
				CollectionWithoutExpectedTypeValidator collectionWithoutExpectedTypeValidator = null;
				if (collectionTypeReference == null)
				{
					string text = ((payloadTypeName == null) ? null : EdmLibraryExtensions.GetCollectionItemTypeName(payloadTypeName));
					collectionWithoutExpectedTypeValidator = new CollectionWithoutExpectedTypeValidator(text);
				}
				for (;;)
				{
					XmlNodeType nodeType = base.XmlReader.NodeType;
					if (nodeType != XmlNodeType.Element)
					{
						if (nodeType != XmlNodeType.EndElement)
						{
							base.XmlReader.Skip();
						}
					}
					else if (base.XmlReader.NamespaceEquals(base.XmlReader.ODataNamespace))
					{
						if (!base.XmlReader.LocalNameEquals(this.ODataCollectionItemElementName))
						{
							break;
						}
						object obj = this.ReadNonEntityValueImplementation(edmTypeReference, duplicatePropertyNamesChecker, collectionWithoutExpectedTypeValidator, true, false, null);
						base.XmlReader.Read();
						ValidationUtils.ValidateCollectionItem(obj, false);
						list.Add(obj);
					}
					else
					{
						base.XmlReader.Skip();
					}
					if (base.XmlReader.NodeType == XmlNodeType.EndElement)
					{
						goto IL_0149;
					}
				}
				throw new ODataException(Strings.ODataAtomPropertyAndValueDeserializer_InvalidCollectionElement(base.XmlReader.LocalName, base.XmlReader.ODataNamespace));
			}
			IL_0149:
			odataCollectionValue.Items = new ReadOnlyEnumerable(list);
			this.DecreaseRecursionDepth();
			return odataCollectionValue;
		}

		/// <summary>
		/// Increases the recursion depth of values by 1. This will throw if the recursion depth exceeds the current limit.
		/// </summary>
		// Token: 0x060005ED RID: 1517 RVA: 0x00014D25 File Offset: 0x00012F25
		private void IncreaseRecursionDepth()
		{
			ValidationUtils.IncreaseAndValidateRecursionDepth(ref this.recursionDepth, base.MessageReaderSettings.MessageQuotas.MaxNestingDepth);
		}

		/// <summary>
		/// Decreases the recursion depth of values by 1.
		/// </summary>
		// Token: 0x060005EE RID: 1518 RVA: 0x00014D42 File Offset: 0x00012F42
		private void DecreaseRecursionDepth()
		{
			this.recursionDepth--;
		}

		/// <summary>
		/// Asserts that the current recursion depth of values is zero. This should be true on all calls into this class from outside of this class.
		/// </summary>
		// Token: 0x060005EF RID: 1519 RVA: 0x00014D52 File Offset: 0x00012F52
		[Conditional("DEBUG")]
		private void AssertRecursionDepthIsZero()
		{
		}

		/// <summary>The empty namespace used for attributes in no namespace.</summary>
		// Token: 0x0400026A RID: 618
		protected readonly string EmptyNamespace;

		/// <summary>OData attribute which indicates the null value for the element.</summary>
		// Token: 0x0400026B RID: 619
		protected readonly string ODataNullAttributeName;

		/// <summary>Element name for the items in a Collection.</summary>
		// Token: 0x0400026C RID: 620
		protected readonly string ODataCollectionItemElementName;

		/// <summary>XML element name to mark type attribute in Atom.</summary>
		// Token: 0x0400026D RID: 621
		protected readonly string AtomTypeAttributeName;

		/// <summary>The Edm.String type from the core model.</summary>
		// Token: 0x0400026E RID: 622
		private static readonly IEdmType edmStringType = EdmCoreModel.Instance.GetPrimitiveType(EdmPrimitiveTypeKind.String);

		/// <summary>The current recursion depth of values read by this deserializer, measured by the number of complex and collection values read so far.</summary>
		// Token: 0x0400026F RID: 623
		private int recursionDepth;
	}
}
