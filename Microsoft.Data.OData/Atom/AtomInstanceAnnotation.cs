using System;
using System.Xml;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Class responsible for storing and manipulating instance annotation data in ATOM payloads.
	/// </summary>
	// Token: 0x020000E7 RID: 231
	internal sealed class AtomInstanceAnnotation
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="target">The target of the annotation.</param>
		/// <param name="term">The term whose value is being expressed through this annotation.</param>
		/// <param name="value">The annotation's value.</param>
		// Token: 0x0600059F RID: 1439 RVA: 0x00013CE4 File Offset: 0x00011EE4
		private AtomInstanceAnnotation(string target, string term, ODataValue value)
		{
			this.target = target;
			this.term = term;
			this.value = value;
		}

		/// <summary>
		/// The target of this annotation, as specified in the m:annotation/@target attribute.
		/// </summary>
		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x00013D01 File Offset: 0x00011F01
		internal string Target
		{
			get
			{
				return this.target;
			}
		}

		/// <summary>
		/// The term of this annotation's value, as specified in the m:annotation/@term attribute.
		/// </summary>
		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x00013D09 File Offset: 0x00011F09
		internal string TermName
		{
			get
			{
				return this.term;
			}
		}

		/// <summary>
		/// The value of this annotation.
		/// </summary>
		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x00013D11 File Offset: 0x00011F11
		internal ODataValue Value
		{
			get
			{
				return this.value;
			}
		}

		/// <summary>
		/// True if the annotation is targeting the xml element in which the annotation was found; false if the annotation is targeting a different element.
		/// </summary>
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00013D19 File Offset: 0x00011F19
		internal bool IsTargetingCurrentElement
		{
			get
			{
				return string.IsNullOrEmpty(this.Target) || string.Equals(this.Target, ".", StringComparison.Ordinal);
			}
		}

		/// <summary>
		/// Creates a new instance of this class by consuming xml from the given reader.
		/// Creates an Atom-specific instance annotation from the format-independent representation of an annotation.
		/// </summary>
		/// <param name="odataInstanceAnnotation">The format-independent represetnation of an instance annotation.</param>
		/// <param name="target">The value of the target attribute on the m:annotation element, or null if the attribute should be omitted.</param>
		/// <returns>The created AtomInstanceAnnotation.</returns>
		// Token: 0x060005A4 RID: 1444 RVA: 0x00013D3B File Offset: 0x00011F3B
		internal static AtomInstanceAnnotation CreateFrom(ODataInstanceAnnotation odataInstanceAnnotation, string target)
		{
			return new AtomInstanceAnnotation(target, odataInstanceAnnotation.Name, odataInstanceAnnotation.Value);
		}

		/// <summary>
		/// Creates a new instance of this class by consuming xml from the given input context.
		/// </summary>
		/// <param name="inputContext">The input context to use to create the annotation.</param>
		/// <param name="propertyAndValueDeserializer">The property and value deserializer to use when reading values in the annotation element content.</param>
		/// <returns>The <see cref="T:Microsoft.Data.OData.Atom.AtomInstanceAnnotation" /> populated with the information from the 'm:annotation' XML element, as long as the value is a string. Returns null otherwise.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element    - The annotation element to read.
		/// Post-Condition:  XmlNodeType.Any        - The node after the end of the annotation element, or the same element as in the pre-condition if the annotation was skipped.
		/// </remarks>
		// Token: 0x060005A5 RID: 1445 RVA: 0x00013D50 File Offset: 0x00011F50
		internal static AtomInstanceAnnotation CreateFrom(ODataAtomInputContext inputContext, ODataAtomPropertyAndValueDeserializer propertyAndValueDeserializer)
		{
			BufferingXmlReader xmlReader = inputContext.XmlReader;
			string text = null;
			string text2 = null;
			string text3 = null;
			bool flag = false;
			bool flag2 = false;
			string text4 = null;
			string text5 = null;
			IEdmPrimitiveTypeReference edmPrimitiveTypeReference = null;
			XmlNameTable nameTable = xmlReader.NameTable;
			string text6 = nameTable.Get("http://schemas.microsoft.com/ado/2007/08/dataservices/metadata");
			string text7 = nameTable.Get("null");
			string text8 = nameTable.Get("type");
			string text9 = nameTable.Get(string.Empty);
			string text10 = nameTable.Get("term");
			string text11 = nameTable.Get("target");
			while (xmlReader.MoveToNextAttribute())
			{
				if (xmlReader.NamespaceEquals(text6))
				{
					if (xmlReader.LocalNameEquals(text8))
					{
						text3 = xmlReader.Value;
					}
					else if (xmlReader.LocalNameEquals(text7))
					{
						flag = ODataAtomReaderUtils.ReadMetadataNullAttributeValue(xmlReader.Value);
					}
				}
				else if (xmlReader.NamespaceEquals(text9))
				{
					if (xmlReader.LocalNameEquals(text10))
					{
						text = xmlReader.Value;
						if (propertyAndValueDeserializer.MessageReaderSettings.ShouldSkipAnnotation(text))
						{
							xmlReader.MoveToElement();
							return null;
						}
					}
					else if (xmlReader.LocalNameEquals(text11))
					{
						text2 = xmlReader.Value;
					}
					else
					{
						IEdmPrimitiveTypeReference edmPrimitiveTypeReference2 = AtomInstanceAnnotation.LookupEdmTypeByAttributeValueNotationName(xmlReader.LocalName);
						if (edmPrimitiveTypeReference2 != null)
						{
							if (edmPrimitiveTypeReference != null)
							{
								flag2 = true;
							}
							edmPrimitiveTypeReference = edmPrimitiveTypeReference2;
							text4 = xmlReader.LocalName;
							text5 = xmlReader.Value;
						}
					}
				}
			}
			xmlReader.MoveToElement();
			if (text == null)
			{
				throw new ODataException(Strings.AtomInstanceAnnotation_MissingTermAttributeOnAnnotationElement);
			}
			if (flag2)
			{
				throw new ODataException(Strings.AtomInstanceAnnotation_MultipleAttributeValueNotationAttributes);
			}
			IEdmTypeReference edmTypeReference = MetadataUtils.LookupTypeOfValueTerm(text, propertyAndValueDeserializer.Model);
			ODataValue odataValue;
			if (flag)
			{
				ReaderValidationUtils.ValidateNullValue(propertyAndValueDeserializer.Model, edmTypeReference, propertyAndValueDeserializer.MessageReaderSettings, true, propertyAndValueDeserializer.Version, text);
				odataValue = new ODataNullValue();
			}
			else if (edmPrimitiveTypeReference != null)
			{
				odataValue = AtomInstanceAnnotation.GetValueFromAttributeValueNotation(edmTypeReference, edmPrimitiveTypeReference, text4, text5, text3, xmlReader.IsEmptyElement, propertyAndValueDeserializer.Model, propertyAndValueDeserializer.MessageReaderSettings, propertyAndValueDeserializer.Version);
			}
			else
			{
				odataValue = AtomInstanceAnnotation.ReadValueFromElementContent(propertyAndValueDeserializer, edmTypeReference);
			}
			xmlReader.Read();
			return new AtomInstanceAnnotation(text2, text, odataValue);
		}

		/// <summary>
		/// Retrieves the name of the attribute used in attribute value notation to indicate the given primitive type kind.
		/// </summary>
		/// <param name="typeKind">The primitive type kind to look up.</param>
		/// <returns>The name of the corresponding attribute.</returns>
		// Token: 0x060005A6 RID: 1446 RVA: 0x00013F34 File Offset: 0x00012134
		internal static string LookupAttributeValueNotationNameByEdmTypeKind(EdmPrimitiveTypeKind typeKind)
		{
			if (typeKind != EdmPrimitiveTypeKind.Boolean)
			{
				switch (typeKind)
				{
				case EdmPrimitiveTypeKind.Decimal:
					return "decimal";
				case EdmPrimitiveTypeKind.Double:
					return "float";
				case EdmPrimitiveTypeKind.Guid:
				case EdmPrimitiveTypeKind.Int16:
					break;
				case EdmPrimitiveTypeKind.Int32:
					return "int";
				default:
					if (typeKind == EdmPrimitiveTypeKind.String)
					{
						return "string";
					}
					break;
				}
				return null;
			}
			return "bool";
		}

		/// <summary>
		/// Retrieves the Edm type represented by the given attribute name when using attribute value notation.
		/// </summary>
		/// <param name="attributeName">The name of the attribute (must be one of "string", "int", "bool", "decimal", "float")</param>
		/// <returns>A nullable reference to the type represented by the attribute name, or null if the given name is not a valid attribute value notation name.</returns>
		// Token: 0x060005A7 RID: 1447 RVA: 0x00013F8C File Offset: 0x0001218C
		internal static IEdmPrimitiveTypeReference LookupEdmTypeByAttributeValueNotationName(string attributeName)
		{
			if (attributeName != null)
			{
				if (attributeName == "int")
				{
					return EdmCoreModel.Instance.GetInt32(false);
				}
				if (attributeName == "string")
				{
					return EdmCoreModel.Instance.GetString(false);
				}
				if (attributeName == "float")
				{
					return EdmCoreModel.Instance.GetDouble(false);
				}
				if (attributeName == "bool")
				{
					return EdmCoreModel.Instance.GetBoolean(false);
				}
				if (attributeName == "decimal")
				{
					return EdmCoreModel.Instance.GetDecimal(false);
				}
			}
			return null;
		}

		/// <summary>
		/// Reads the current element's content as an ODataValue.
		/// </summary>
		/// <param name="propertyAndValueDeserializer">The property and value deserializer to use to read values in ATOM.</param>
		/// <param name="expectedType">The expected type of the annotation, may be null if the term is not defined in the model.</param>
		/// <returns>The deserialized value.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element    - The XML element containing the value to read (also the attributes will be read from it)
		/// Post-Condition:  XmlNodeType.EndElement - The end tag of the element.
		///                  XmlNodeType.Element    - The empty element node.
		/// </remarks>
		// Token: 0x060005A8 RID: 1448 RVA: 0x00014020 File Offset: 0x00012220
		private static ODataValue ReadValueFromElementContent(ODataAtomPropertyAndValueDeserializer propertyAndValueDeserializer, IEdmTypeReference expectedType)
		{
			object obj = propertyAndValueDeserializer.ReadNonEntityValue(expectedType, null, null, true, false);
			return obj.ToODataValue();
		}

		/// <summary>
		/// Reads an annotation's value from the annotation value notation specified on the current element. 
		/// </summary>
		/// <param name="expectedTypeReference">The expected type reference of the vocabulary term from the metadata.</param>
		/// <param name="attributeValueNotationTypeReference">The type reference indicated by the name of the attribute used in attribute value notation. 
		///   For example, if the attribute was called "string", this will be a reference to the string type.</param>
		/// <param name="attributeValueNotationAttributeName">The name of the attribute used by attribute avalue notation.</param>
		/// <param name="attributeValueNotationAttributeValue">The value of the attribute used by attribute value notation.</param>
		/// <param name="typeAttributeValue">The value of the "m:type" attribute on the annotation element.</param>
		/// <param name="positionedOnEmptyElement">true if the annotation element is empty, false otherwise.</param>
		/// <param name="model">The edm model instance.</param>
		/// <param name="messageReaderSettings">The message reader settings instance.</param>
		/// <param name="version">The payload version to read.</param>
		/// <returns>The primitive value represented on this element via attribute value notation.</returns>
		// Token: 0x060005A9 RID: 1449 RVA: 0x00014040 File Offset: 0x00012240
		private static ODataPrimitiveValue GetValueFromAttributeValueNotation(IEdmTypeReference expectedTypeReference, IEdmPrimitiveTypeReference attributeValueNotationTypeReference, string attributeValueNotationAttributeName, string attributeValueNotationAttributeValue, string typeAttributeValue, bool positionedOnEmptyElement, IEdmModel model, ODataMessageReaderSettings messageReaderSettings, ODataVersion version)
		{
			if (!positionedOnEmptyElement)
			{
				throw new ODataException(Strings.AtomInstanceAnnotation_AttributeValueNotationUsedOnNonEmptyElement(attributeValueNotationAttributeName));
			}
			if (typeAttributeValue != null && !string.Equals(attributeValueNotationTypeReference.Definition.ODataFullName(), typeAttributeValue, StringComparison.Ordinal))
			{
				throw new ODataException(Strings.AtomInstanceAnnotation_AttributeValueNotationUsedWithIncompatibleType(typeAttributeValue, attributeValueNotationAttributeName));
			}
			IEdmTypeReference edmTypeReference = ReaderValidationUtils.ResolveAndValidatePrimitiveTargetType(expectedTypeReference, EdmTypeKind.Primitive, attributeValueNotationTypeReference.Definition, attributeValueNotationTypeReference.ODataFullName(), attributeValueNotationTypeReference.Definition, model, messageReaderSettings, version);
			return new ODataPrimitiveValue(AtomValueUtils.ConvertStringToPrimitive(attributeValueNotationAttributeValue, edmTypeReference.AsPrimitive()));
		}

		/// <summary>
		/// Backing field of the Target property.
		/// </summary>
		// Token: 0x0400025F RID: 607
		private readonly string target;

		/// <summary>
		/// Backing field of the Term property.
		/// </summary>
		// Token: 0x04000260 RID: 608
		private readonly string term;

		/// <summary>
		/// Backing field of the Value property.
		/// </summary>
		// Token: 0x04000261 RID: 609
		private readonly ODataValue value;
	}
}
