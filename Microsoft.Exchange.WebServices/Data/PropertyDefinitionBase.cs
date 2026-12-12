using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the base class for all property definitions.
	/// </summary>
	// Token: 0x020002C2 RID: 706
	[Serializable]
	public abstract class PropertyDefinitionBase : IJsonSerializable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.PropertyDefinitionBase" /> class.
		/// </summary>
		// Token: 0x0600191F RID: 6431 RVA: 0x0004480F File Offset: 0x0004380F
		internal PropertyDefinitionBase()
		{
		}

		/// <summary>
		/// Tries to load from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <param name="propertyDefinition">The property definition.</param>
		/// <returns>True if property was loaded.</returns>
		// Token: 0x06001920 RID: 6432 RVA: 0x00044818 File Offset: 0x00043818
		internal static bool TryLoadFromXml(EwsServiceXmlReader reader, ref PropertyDefinitionBase propertyDefinition)
		{
			string localName;
			if ((localName = reader.LocalName) != null)
			{
				if (localName == "FieldURI")
				{
					propertyDefinition = ServiceObjectSchema.FindPropertyDefinition(reader.ReadAttributeValue("FieldURI"));
					reader.SkipCurrentElement();
					return true;
				}
				if (localName == "IndexedFieldURI")
				{
					propertyDefinition = new IndexedPropertyDefinition(reader.ReadAttributeValue("FieldURI"), reader.ReadAttributeValue("FieldIndex"));
					reader.SkipCurrentElement();
					return true;
				}
				if (localName == "ExtendedFieldURI")
				{
					propertyDefinition = new ExtendedPropertyDefinition();
					(propertyDefinition as ExtendedPropertyDefinition).LoadFromXml(reader);
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Tries to load from XML.
		/// </summary>
		/// <param name="jsonObject">The json object.</param>
		/// <returns>True if property was loaded.</returns>
		// Token: 0x06001921 RID: 6433 RVA: 0x000448B0 File Offset: 0x000438B0
		internal static PropertyDefinitionBase TryLoadFromJson(JsonObject jsonObject)
		{
			string text;
			if ((text = jsonObject.ReadTypeString()) != null)
			{
				if (text == "PropertyUri")
				{
					return ServiceObjectSchema.FindPropertyDefinition(jsonObject.ReadAsString("FieldURI"));
				}
				if (text == "DictionaryPropertyUri")
				{
					return new IndexedPropertyDefinition(jsonObject.ReadAsString("FieldURI"), jsonObject.ReadAsString("FieldIndex"));
				}
				if (text == "ExtendedPropertyUri")
				{
					ExtendedPropertyDefinition extendedPropertyDefinition = new ExtendedPropertyDefinition();
					extendedPropertyDefinition.LoadFromJson(jsonObject);
					return extendedPropertyDefinition;
				}
			}
			return null;
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06001922 RID: 6434
		internal abstract string GetXmlElementName();

		/// <summary>
		/// Gets the type for json.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06001923 RID: 6435
		protected abstract string GetJsonType();

		/// <summary>
		/// Writes the attributes to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06001924 RID: 6436
		internal abstract void WriteAttributesToXml(EwsServiceXmlWriter writer);

		/// <summary>
		/// Gets the minimum Exchange version that supports this property.
		/// </summary>
		/// <value>The version.</value>
		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06001925 RID: 6437
		public abstract ExchangeVersion Version { get; }

		/// <summary>
		/// Gets the property definition's printable name.
		/// </summary>
		/// <returns>The property definition's printable name.</returns>
		// Token: 0x06001926 RID: 6438
		internal abstract string GetPrintableName();

		/// <summary>
		/// Gets the type of the property.
		/// </summary>
		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06001927 RID: 6439
		public abstract Type Type { get; }

		/// <summary>
		/// Writes to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06001928 RID: 6440 RVA: 0x0004492D File Offset: 0x0004392D
		internal virtual void WriteToXml(EwsServiceXmlWriter writer)
		{
			writer.WriteStartElement(XmlNamespace.Types, this.GetXmlElementName());
			this.WriteAttributesToXml(writer);
			writer.WriteEndElement();
		}

		/// <summary>
		/// Creates a JSON representation of this object.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x06001929 RID: 6441 RVA: 0x0004494C File Offset: 0x0004394C
		object IJsonSerializable.ToJson(ExchangeService service)
		{
			JsonObject jsonObject = new JsonObject();
			jsonObject.AddTypeParameter(this.GetJsonType());
			this.AddJsonProperties(jsonObject, service);
			return jsonObject;
		}

		/// <summary>
		/// Adds the json properties.
		/// </summary>
		/// <param name="jsonPropertyDefinition">The json property definition.</param>
		/// <param name="service">The service.</param>
		// Token: 0x0600192A RID: 6442
		internal abstract void AddJsonProperties(JsonObject jsonPropertyDefinition, ExchangeService service);

		/// <summary>
		/// Returns a <see cref="T:System.String" /> that represents the current <see cref="T:System.Object" />.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.String" /> that represents the current <see cref="T:System.Object" />.
		/// </returns>
		// Token: 0x0600192B RID: 6443 RVA: 0x00044974 File Offset: 0x00043974
		public override string ToString()
		{
			return this.GetPrintableName();
		}
	}
}
