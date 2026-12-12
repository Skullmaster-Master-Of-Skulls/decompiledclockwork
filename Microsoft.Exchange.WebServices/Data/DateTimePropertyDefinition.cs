using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents DateTime property definition.
	/// </summary>
	// Token: 0x020002CE RID: 718
	internal class DateTimePropertyDefinition : PropertyDefinition
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.DateTimePropertyDefinition" /> class.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <param name="uri">The URI.</param>
		/// <param name="version">The version.</param>
		// Token: 0x0600197A RID: 6522 RVA: 0x00045059 File Offset: 0x00044059
		internal DateTimePropertyDefinition(string xmlElementName, string uri, ExchangeVersion version)
			: base(xmlElementName, uri, version)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.DateTimePropertyDefinition" /> class.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <param name="uri">The URI.</param>
		/// <param name="flags">The flags.</param>
		/// <param name="version">The version.</param>
		// Token: 0x0600197B RID: 6523 RVA: 0x00045064 File Offset: 0x00044064
		internal DateTimePropertyDefinition(string xmlElementName, string uri, PropertyDefinitionFlags flags, ExchangeVersion version)
			: base(xmlElementName, uri, flags, version)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.DateTimePropertyDefinition" /> class.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <param name="uri">The URI.</param>
		/// <param name="flags">The flags.</param>
		/// <param name="version">The version.</param>
		/// <param name="isNullable">Indicates that this property definition is for a nullable property.</param>
		// Token: 0x0600197C RID: 6524 RVA: 0x00045071 File Offset: 0x00044071
		internal DateTimePropertyDefinition(string xmlElementName, string uri, PropertyDefinitionFlags flags, ExchangeVersion version, bool isNullable)
			: base(xmlElementName, uri, flags, version)
		{
			this.isNullable = isNullable;
		}

		/// <summary>
		/// Loads from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <param name="propertyBag">The property bag.</param>
		// Token: 0x0600197D RID: 6525 RVA: 0x00045088 File Offset: 0x00044088
		internal override void LoadPropertyValueFromXml(EwsServiceXmlReader reader, PropertyBag propertyBag)
		{
			string text = reader.ReadElementValue(XmlNamespace.Types, base.XmlElementName);
			propertyBag[this] = reader.Service.ConvertUniversalDateTimeStringToLocalDateTime(text);
		}

		/// <summary>
		/// Loads the property value from json.
		/// </summary>
		/// <param name="value">The JSON value.  Can be a JsonObject, string, number, bool, array, or null.</param>
		/// <param name="service">The service.</param>
		/// <param name="propertyBag">The property bag.</param>
		// Token: 0x0600197E RID: 6526 RVA: 0x000450BC File Offset: 0x000440BC
		internal override void LoadPropertyValueFromJson(object value, ExchangeService service, PropertyBag propertyBag)
		{
			string text = value as string;
			if (!string.IsNullOrEmpty(text))
			{
				propertyBag[this] = service.ConvertUniversalDateTimeStringToLocalDateTime(text);
			}
		}

		/// <summary>
		/// Scopes the date time property to the appropriate time zone, if necessary.
		/// </summary>
		/// <param name="service">The service emitting the request.</param>
		/// <param name="dateTime">The date time.</param>
		/// <param name="propertyBag">The property bag.</param>
		/// <param name="isUpdateOperation">Indicates whether the scoping is to be performed in the context of an update operation.</param>
		/// <returns>The converted DateTime.</returns>
		// Token: 0x0600197F RID: 6527 RVA: 0x000450EC File Offset: 0x000440EC
		internal virtual DateTime ScopeToTimeZone(ExchangeServiceBase service, DateTime dateTime, PropertyBag propertyBag, bool isUpdateOperation)
		{
			DateTime dateTime2;
			try
			{
				dateTime2 = new DateTime(EwsUtilities.ConvertTime(dateTime, service.TimeZone, TimeZoneInfo.Utc).Ticks, DateTimeKind.Utc);
			}
			catch (TimeZoneConversionException ex)
			{
				throw new PropertyException(string.Format(Strings.InvalidDateTime, dateTime), base.Name, ex);
			}
			return dateTime2;
		}

		/// <summary>
		/// Writes the property value to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		/// <param name="propertyBag">The property bag.</param>
		/// <param name="isUpdateOperation">Indicates whether the context is an update operation.</param>
		// Token: 0x06001980 RID: 6528 RVA: 0x00045150 File Offset: 0x00044150
		internal override void WritePropertyValueToXml(EwsServiceXmlWriter writer, PropertyBag propertyBag, bool isUpdateOperation)
		{
			object obj = propertyBag[this];
			if (obj != null)
			{
				writer.WriteStartElement(XmlNamespace.Types, base.XmlElementName);
				DateTime convertedDateTime = this.GetConvertedDateTime(writer.Service, propertyBag, isUpdateOperation, obj);
				writer.WriteValue(EwsUtilities.DateTimeToXSDateTime(convertedDateTime), base.Name);
				writer.WriteEndElement();
			}
		}

		/// <summary>
		/// Writes the json value.
		/// </summary>
		/// <param name="jsonObject">The json object.</param>
		/// <param name="propertyBag">The property bag.</param>
		/// <param name="service">The service.</param>
		///
		/// <param name="isUpdateOperation">if set to <c>true</c> [is update operation].</param>
		// Token: 0x06001981 RID: 6529 RVA: 0x000451A0 File Offset: 0x000441A0
		internal override void WriteJsonValue(JsonObject jsonObject, PropertyBag propertyBag, ExchangeService service, bool isUpdateOperation)
		{
			object obj = propertyBag[this];
			if (obj != null)
			{
				DateTime convertedDateTime = this.GetConvertedDateTime(service, propertyBag, isUpdateOperation, obj);
				jsonObject.Add(base.XmlElementName, EwsUtilities.DateTimeToXSDateTime(convertedDateTime));
			}
		}

		/// <summary>
		/// Gets the converted date time.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="propertyBag">The property bag.</param>
		/// <param name="isUpdateOperation">if set to <c>true</c> [is update operation].</param>
		/// <param name="value">The value.</param>
		/// <returns></returns>
		// Token: 0x06001982 RID: 6530 RVA: 0x000451D8 File Offset: 0x000441D8
		private DateTime GetConvertedDateTime(ExchangeServiceBase service, PropertyBag propertyBag, bool isUpdateOperation, object value)
		{
			DateTime dateTime = (DateTime)value;
			DateTime dateTime2;
			if (dateTime.Kind == DateTimeKind.Unspecified)
			{
				dateTime2 = this.ScopeToTimeZone(service, (DateTime)value, propertyBag, isUpdateOperation);
			}
			else
			{
				dateTime2 = dateTime;
			}
			return dateTime2;
		}

		/// <summary>
		/// Gets a value indicating whether this property definition is for a nullable type (ref, int?, bool?...).
		/// </summary>
		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06001983 RID: 6531 RVA: 0x0004520C File Offset: 0x0004420C
		internal override bool IsNullable
		{
			get
			{
				return this.isNullable;
			}
		}

		/// <summary>
		/// Gets the property type.
		/// </summary>
		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06001984 RID: 6532 RVA: 0x00045214 File Offset: 0x00044214
		public override Type Type
		{
			get
			{
				if (!this.IsNullable)
				{
					return typeof(DateTime);
				}
				return typeof(DateTime?);
			}
		}

		// Token: 0x040013F7 RID: 5111
		private bool isNullable;
	}
}
