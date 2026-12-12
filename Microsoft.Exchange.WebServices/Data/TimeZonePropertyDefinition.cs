using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a property definition for properties of type TimeZoneInfo.
	/// </summary>
	// Token: 0x020002DC RID: 732
	internal class TimeZonePropertyDefinition : PropertyDefinition
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.TimeZonePropertyDefinition" /> class.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <param name="uri">The URI.</param>
		/// <param name="flags">The flags.</param>
		/// <param name="version">The version.</param>
		// Token: 0x060019E4 RID: 6628 RVA: 0x0004669C File Offset: 0x0004569C
		internal TimeZonePropertyDefinition(string xmlElementName, string uri, PropertyDefinitionFlags flags, ExchangeVersion version)
			: base(xmlElementName, uri, flags, version)
		{
		}

		/// <summary>
		/// Loads from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <param name="propertyBag">The property bag.</param>
		// Token: 0x060019E5 RID: 6629 RVA: 0x000466AC File Offset: 0x000456AC
		internal override void LoadPropertyValueFromXml(EwsServiceXmlReader reader, PropertyBag propertyBag)
		{
			TimeZoneDefinition timeZoneDefinition = new TimeZoneDefinition();
			timeZoneDefinition.LoadFromXml(reader, base.XmlElementName);
			propertyBag[this] = timeZoneDefinition.ToTimeZoneInfo();
		}

		/// <summary>
		/// Loads the property value from json.
		/// </summary>
		/// <param name="value">The JSON value.  Can be a JsonObject, string, number, bool, array, or null.</param>
		/// <param name="service">The service.</param>
		/// <param name="propertyBag">The property bag.</param>
		// Token: 0x060019E6 RID: 6630 RVA: 0x000466DC File Offset: 0x000456DC
		internal override void LoadPropertyValueFromJson(object value, ExchangeService service, PropertyBag propertyBag)
		{
			TimeZoneDefinition timeZoneDefinition = new TimeZoneDefinition();
			JsonObject jsonObject = value as JsonObject;
			if (jsonObject != null)
			{
				timeZoneDefinition.LoadFromJson(jsonObject, service);
			}
			propertyBag[this] = timeZoneDefinition.ToTimeZoneInfo();
		}

		/// <summary>
		/// Writes to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		/// <param name="propertyBag">The property bag.</param>
		/// <param name="isUpdateOperation">Indicates whether the context is an update operation.</param>
		// Token: 0x060019E7 RID: 6631 RVA: 0x00046710 File Offset: 0x00045710
		internal override void WritePropertyValueToXml(EwsServiceXmlWriter writer, PropertyBag propertyBag, bool isUpdateOperation)
		{
			TimeZoneInfo timeZoneInfo = (TimeZoneInfo)propertyBag[this];
			if (timeZoneInfo != null && (!writer.IsTimeZoneHeaderEmitted || timeZoneInfo != writer.Service.TimeZone))
			{
				TimeZoneDefinition timeZoneDefinition = new TimeZoneDefinition(timeZoneInfo);
				timeZoneDefinition.WriteToXml(writer, base.XmlElementName);
			}
		}

		/// <summary>
		/// Writes the json value.
		/// </summary>
		/// <param name="jsonObject">The json object.</param>
		/// <param name="propertyBag">The property bag.</param>
		/// <param name="service">The service.</param>
		/// <param name="isUpdateOperation">if set to <c>true</c> [is update operation].</param>
		// Token: 0x060019E8 RID: 6632 RVA: 0x00046758 File Offset: 0x00045758
		internal override void WriteJsonValue(JsonObject jsonObject, PropertyBag propertyBag, ExchangeService service, bool isUpdateOperation)
		{
			TimeZoneInfo timeZoneInfo = propertyBag[this] as TimeZoneInfo;
			if (timeZoneInfo != null && timeZoneInfo != service.TimeZone)
			{
				TimeZoneDefinition timeZoneDefinition = new TimeZoneDefinition(timeZoneInfo);
				jsonObject.Add(base.XmlElementName, timeZoneDefinition.InternalToJson(service));
			}
		}

		/// <summary>
		/// Gets the property type.
		/// </summary>
		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x060019E9 RID: 6633 RVA: 0x00046798 File Offset: 0x00045798
		public override Type Type
		{
			get
			{
				return typeof(TimeZoneInfo);
			}
		}
	}
}
