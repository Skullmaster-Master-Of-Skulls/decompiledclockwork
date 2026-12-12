using System;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Responsible for reading the annotation element in ATOM.
	/// </summary>
	// Token: 0x020000E9 RID: 233
	internal sealed class ODataAtomAnnotationReader
	{
		/// <summary>
		/// Creates a new ATOM annotation parser.
		/// </summary>
		/// <param name="inputContext">The input context this annotation reader should use to read annotation elements.</param>
		/// <param name="propertyAndValueDeserializer">The property and value deserializer to use to read the value of an annotation element.</param>
		// Token: 0x060005CC RID: 1484 RVA: 0x000142CC File Offset: 0x000124CC
		internal ODataAtomAnnotationReader(ODataAtomInputContext inputContext, ODataAtomPropertyAndValueDeserializer propertyAndValueDeserializer)
		{
			this.inputContext = inputContext;
			this.propertyAndValueDeserializer = propertyAndValueDeserializer;
			BufferingXmlReader xmlReader = this.inputContext.XmlReader;
			xmlReader.NameTable.Add("target");
			xmlReader.NameTable.Add("term");
			xmlReader.NameTable.Add("type");
			xmlReader.NameTable.Add("null");
			xmlReader.NameTable.Add("string");
			xmlReader.NameTable.Add("bool");
			xmlReader.NameTable.Add("decimal");
			xmlReader.NameTable.Add("int");
			xmlReader.NameTable.Add("float");
			this.odataMetadataNamespace = xmlReader.NameTable.Add("http://schemas.microsoft.com/ado/2007/08/dataservices/metadata");
			this.attributeElementName = xmlReader.NameTable.Add("annotation");
		}

		/// <summary>
		/// Attempts to read the current element as an annotation element.
		/// </summary>
		/// <param name="annotation">If this method returned true, this is the instance annotation information from the parsed element.</param>
		/// <returns>true if the element was an annotation element, false if it wasn't.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element    - The element to read.
		/// Post-Condition:  XmlNodeType.EndElement - The end tag of the element (if the element was a non-empty annotation element).
		///                  XmlNodeType.Element    - The same element as the pre-condition if this method returned false, or an empty annotation element.
		/// </remarks>
		// Token: 0x060005CD RID: 1485 RVA: 0x000143C0 File Offset: 0x000125C0
		internal bool TryReadAnnotation(out AtomInstanceAnnotation annotation)
		{
			BufferingXmlReader xmlReader = this.inputContext.XmlReader;
			annotation = null;
			if (this.propertyAndValueDeserializer.MessageReaderSettings.ShouldIncludeAnnotation != null && xmlReader.NamespaceEquals(this.odataMetadataNamespace) && xmlReader.LocalNameEquals(this.attributeElementName))
			{
				annotation = AtomInstanceAnnotation.CreateFrom(this.inputContext, this.propertyAndValueDeserializer);
			}
			return annotation != null;
		}

		/// <summary>
		/// The input context to use when parsing the annotation element.
		/// </summary>
		// Token: 0x04000264 RID: 612
		private readonly ODataAtomInputContext inputContext;

		/// <summary>Atomized string representation of the URI used for the OData metadata namespace.</summary>
		// Token: 0x04000265 RID: 613
		private readonly string odataMetadataNamespace;

		/// <summary>Atomized name of the decimal attribute of an annotation element.</summary>
		// Token: 0x04000266 RID: 614
		private readonly string attributeElementName;

		/// <summary>The property and value deserializer used to read values in ATOM.</summary>
		// Token: 0x04000267 RID: 615
		private readonly ODataAtomPropertyAndValueDeserializer propertyAndValueDeserializer;
	}
}
