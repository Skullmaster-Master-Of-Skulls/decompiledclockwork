using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an indexed property definition.
	/// </summary>
	// Token: 0x020002D3 RID: 723
	public sealed class IndexedPropertyDefinition : ServiceObjectPropertyDefinition
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.IndexedPropertyDefinition" /> class.
		/// </summary>
		/// <param name="uri">The FieldURI attribute of the IndexedFieldURI element.</param>
		/// <param name="index">The Index attribute of the IndexedFieldURI element.</param>
		// Token: 0x060019B2 RID: 6578 RVA: 0x00045DA1 File Offset: 0x00044DA1
		internal IndexedPropertyDefinition(string uri, string index)
			: base(uri)
		{
			this.index = index;
		}

		/// <summary>
		/// Determines whether two specified instances of IndexedPropertyDefinition are equal.
		/// </summary>
		/// <param name="idxPropDef1">First indexed property definition.</param>
		/// <param name="idxPropDef2">Second indexed property definition.</param>
		/// <returns>True if indexed property definitions are equal.</returns>
		// Token: 0x060019B3 RID: 6579 RVA: 0x00045DB1 File Offset: 0x00044DB1
		internal static bool IsEqualTo(IndexedPropertyDefinition idxPropDef1, IndexedPropertyDefinition idxPropDef2)
		{
			return object.ReferenceEquals(idxPropDef1, idxPropDef2) || (idxPropDef1 != null && idxPropDef2 != null && idxPropDef1.Uri == idxPropDef2.Uri && idxPropDef1.Index == idxPropDef2.Index);
		}

		/// <summary>
		/// Gets the index of the property.
		/// </summary>
		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x060019B4 RID: 6580 RVA: 0x00045DEA File Offset: 0x00044DEA
		public string Index
		{
			get
			{
				return this.index;
			}
		}

		/// <summary>
		/// Writes the attributes to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x060019B5 RID: 6581 RVA: 0x00045DF2 File Offset: 0x00044DF2
		internal override void WriteAttributesToXml(EwsServiceXmlWriter writer)
		{
			base.WriteAttributesToXml(writer);
			writer.WriteAttributeValue("FieldIndex", this.Index);
		}

		/// <summary>
		/// Adds the json properties.
		/// </summary>
		/// <param name="jsonPropertyDefinition">The json property definition.</param>
		/// <param name="service">The service.</param>
		// Token: 0x060019B6 RID: 6582 RVA: 0x00045E0C File Offset: 0x00044E0C
		internal override void AddJsonProperties(JsonObject jsonPropertyDefinition, ExchangeService service)
		{
			base.AddJsonProperties(jsonPropertyDefinition, service);
			jsonPropertyDefinition.Add("FieldIndex", this.Index);
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x060019B7 RID: 6583 RVA: 0x00045E27 File Offset: 0x00044E27
		internal override string GetXmlElementName()
		{
			return "IndexedFieldURI";
		}

		/// <summary>
		/// Gets the type for json.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060019B8 RID: 6584 RVA: 0x00045E2E File Offset: 0x00044E2E
		protected override string GetJsonType()
		{
			return "DictionaryPropertyUri";
		}

		/// <summary>
		/// Gets the property definition's printable name.
		/// </summary>
		/// <returns>
		/// The property definition's printable name.
		/// </returns>
		// Token: 0x060019B9 RID: 6585 RVA: 0x00045E35 File Offset: 0x00044E35
		internal override string GetPrintableName()
		{
			return string.Format("{0}:{1}", base.Uri, this.Index);
		}

		/// <summary>
		/// Determines whether two specified instances of IndexedPropertyDefinition are equal.
		/// </summary>
		/// <param name="idxPropDef1">First indexed property definition.</param>
		/// <param name="idxPropDef2">Second indexed property definition.</param>
		/// <returns>True if indexed property definitions are equal.</returns>
		// Token: 0x060019BA RID: 6586 RVA: 0x00045E4D File Offset: 0x00044E4D
		public static bool operator ==(IndexedPropertyDefinition idxPropDef1, IndexedPropertyDefinition idxPropDef2)
		{
			return IndexedPropertyDefinition.IsEqualTo(idxPropDef1, idxPropDef2);
		}

		/// <summary>
		/// Determines whether two specified instances of IndexedPropertyDefinition are not equal.
		/// </summary>
		/// <param name="idxPropDef1">First indexed property definition.</param>
		/// <param name="idxPropDef2">Second indexed property definition.</param>
		/// <returns>True if indexed property definitions are equal.</returns>
		// Token: 0x060019BB RID: 6587 RVA: 0x00045E56 File Offset: 0x00044E56
		public static bool operator !=(IndexedPropertyDefinition idxPropDef1, IndexedPropertyDefinition idxPropDef2)
		{
			return !IndexedPropertyDefinition.IsEqualTo(idxPropDef1, idxPropDef2);
		}

		/// <summary>
		/// Determines whether a given indexed property definition is equal to this indexed property definition.
		/// </summary>
		/// <param name="obj">The object to check for equality.</param>
		/// <returns>True if the properties definitions define the same indexed property.</returns>
		// Token: 0x060019BC RID: 6588 RVA: 0x00045E64 File Offset: 0x00044E64
		public override bool Equals(object obj)
		{
			IndexedPropertyDefinition indexedPropertyDefinition = obj as IndexedPropertyDefinition;
			return IndexedPropertyDefinition.IsEqualTo(indexedPropertyDefinition, this);
		}

		/// <summary>
		/// Serves as a hash function for a particular type.
		/// </summary>
		/// <returns>
		/// A hash code for the current <see cref="T:System.Object" />.
		/// </returns>
		// Token: 0x060019BD RID: 6589 RVA: 0x00045E7F File Offset: 0x00044E7F
		public override int GetHashCode()
		{
			return base.Uri.GetHashCode() ^ this.Index.GetHashCode();
		}

		/// <summary>
		/// Gets the property type.
		/// </summary>
		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x060019BE RID: 6590 RVA: 0x00045E98 File Offset: 0x00044E98
		public override Type Type
		{
			get
			{
				return typeof(string);
			}
		}

		/// <summary>
		/// Index attribute of IndexedFieldURI element.
		/// </summary>
		// Token: 0x04001407 RID: 5127
		private string index;
	}
}
