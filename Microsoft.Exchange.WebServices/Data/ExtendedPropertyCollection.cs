using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of extended properties.
	/// </summary>
	// Token: 0x0200005D RID: 93
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class ExtendedPropertyCollection : ComplexPropertyCollection<ExtendedProperty>, ICustomUpdateSerializer
	{
		/// <summary>
		/// Creates the complex property.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <returns>Complex property instance.</returns>
		// Token: 0x06000416 RID: 1046 RVA: 0x0000EEA7 File Offset: 0x0000DEA7
		internal override ExtendedProperty CreateComplexProperty(string xmlElementName)
		{
			return new ExtendedProperty();
		}

		/// <summary>
		/// Creates the default complex property.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000417 RID: 1047 RVA: 0x0000EEAE File Offset: 0x0000DEAE
		internal override ExtendedProperty CreateDefaultComplexProperty()
		{
			return new ExtendedProperty();
		}

		/// <summary>
		/// Gets the name of the collection item XML element.
		/// </summary>
		/// <param name="complexProperty">The complex property.</param>
		/// <returns>XML element name.</returns>
		// Token: 0x06000418 RID: 1048 RVA: 0x0000EEB5 File Offset: 0x0000DEB5
		internal override string GetCollectionItemXmlElementName(ExtendedProperty complexProperty)
		{
			return null;
		}

		/// <summary>
		/// Loads from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <param name="localElementName">Name of the local element.</param>
		// Token: 0x06000419 RID: 1049 RVA: 0x0000EEB8 File Offset: 0x0000DEB8
		internal override void LoadFromXml(EwsServiceXmlReader reader, string localElementName)
		{
			ExtendedProperty extendedProperty = new ExtendedProperty();
			extendedProperty.LoadFromXml(reader, reader.LocalName);
			base.InternalAdd(extendedProperty);
		}

		/// <summary>
		/// Writes to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		/// <param name="xmlElementName">Name of the XML element.</param>
		// Token: 0x0600041A RID: 1050 RVA: 0x0000EEE0 File Offset: 0x0000DEE0
		internal override void WriteToXml(EwsServiceXmlWriter writer, string xmlElementName)
		{
			foreach (ExtendedProperty extendedProperty in this)
			{
				extendedProperty.WriteToXml(writer, "ExtendedProperty");
			}
		}

		/// <summary>
		/// Internals to json.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns></returns>
		// Token: 0x0600041B RID: 1051 RVA: 0x0000EF30 File Offset: 0x0000DF30
		internal override object InternalToJson(ExchangeService service)
		{
			List<object> list = new List<object>();
			foreach (ExtendedProperty extendedProperty in this)
			{
				list.Add(extendedProperty.InternalToJson(service));
			}
			return list.ToArray();
		}

		/// <summary>
		/// Gets existing or adds new extended property.
		/// </summary>
		/// <param name="propertyDefinition">The property definition.</param>
		/// <returns>ExtendedProperty.</returns>
		// Token: 0x0600041C RID: 1052 RVA: 0x0000EF8C File Offset: 0x0000DF8C
		private ExtendedProperty GetOrAddExtendedProperty(ExtendedPropertyDefinition propertyDefinition)
		{
			ExtendedProperty extendedProperty;
			if (!this.TryGetProperty(propertyDefinition, out extendedProperty))
			{
				extendedProperty = new ExtendedProperty(propertyDefinition);
				base.InternalAdd(extendedProperty);
			}
			return extendedProperty;
		}

		/// <summary>
		/// Sets an extended property.
		/// </summary>
		/// <param name="propertyDefinition">The property definition.</param>
		/// <param name="value">The value.</param>
		// Token: 0x0600041D RID: 1053 RVA: 0x0000EFB4 File Offset: 0x0000DFB4
		internal void SetExtendedProperty(ExtendedPropertyDefinition propertyDefinition, object value)
		{
			ExtendedProperty orAddExtendedProperty = this.GetOrAddExtendedProperty(propertyDefinition);
			orAddExtendedProperty.Value = value;
		}

		/// <summary>
		/// Removes a specific extended property definition from the collection. 
		/// </summary>
		/// <param name="propertyDefinition">The definition of the extended property to remove.</param>
		/// <returns>True if the property matching the extended property definition was successfully removed from the collection, false otherwise.</returns>
		// Token: 0x0600041E RID: 1054 RVA: 0x0000EFD0 File Offset: 0x0000DFD0
		internal bool RemoveExtendedProperty(ExtendedPropertyDefinition propertyDefinition)
		{
			EwsUtilities.ValidateParam(propertyDefinition, "propertyDefinition");
			ExtendedProperty extendedProperty;
			return this.TryGetProperty(propertyDefinition, out extendedProperty) && base.InternalRemove(extendedProperty);
		}

		/// <summary>
		/// Tries to get property.
		/// </summary>
		/// <param name="propertyDefinition">The property definition.</param>
		/// <param name="extendedProperty">The extended property.</param>
		/// <returns>True of property exists in collection.</returns>
		// Token: 0x0600041F RID: 1055 RVA: 0x0000F018 File Offset: 0x0000E018
		private bool TryGetProperty(ExtendedPropertyDefinition propertyDefinition, out ExtendedProperty extendedProperty)
		{
			extendedProperty = base.Items.Find((ExtendedProperty prop) => prop.PropertyDefinition.Equals(propertyDefinition));
			return extendedProperty != null;
		}

		/// <summary>
		/// Tries to get property value.
		/// </summary>
		/// <param name="propertyDefinition">The property definition.</param>
		/// <param name="propertyValue">The property value.</param>
		/// <typeparam name="T">Type of expected property value.</typeparam>
		/// <returns>True if property exists in collection.</returns>
		// Token: 0x06000420 RID: 1056 RVA: 0x0000F054 File Offset: 0x0000E054
		internal bool TryGetValue<T>(ExtendedPropertyDefinition propertyDefinition, out T propertyValue)
		{
			ExtendedProperty extendedProperty;
			if (!this.TryGetProperty(propertyDefinition, out extendedProperty))
			{
				propertyValue = default(T);
				return false;
			}
			if (!typeof(T).IsAssignableFrom(propertyDefinition.Type))
			{
				string text = string.Format(Strings.PropertyDefinitionTypeMismatch, EwsUtilities.GetPrintableTypeName(propertyDefinition.Type), EwsUtilities.GetPrintableTypeName(typeof(T)));
				throw new ArgumentException(text, "propertyDefinition");
			}
			propertyValue = (T)((object)extendedProperty.Value);
			return true;
		}

		/// <summary>
		/// Writes the update to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		/// <param name="ewsObject">The ews object.</param>
		/// <param name="propertyDefinition">Property definition.</param>
		/// <returns>
		/// True if property generated serialization.
		/// </returns>
		// Token: 0x06000421 RID: 1057 RVA: 0x0000F0D4 File Offset: 0x0000E0D4
		bool ICustomUpdateSerializer.WriteSetUpdateToXml(EwsServiceXmlWriter writer, ServiceObject ewsObject, PropertyDefinition propertyDefinition)
		{
			List<ExtendedProperty> list = new List<ExtendedProperty>();
			list.AddRange(base.AddedItems);
			list.AddRange(base.ModifiedItems);
			foreach (ExtendedProperty extendedProperty in list)
			{
				writer.WriteStartElement(XmlNamespace.Types, ewsObject.GetSetFieldXmlElementName());
				extendedProperty.PropertyDefinition.WriteToXml(writer);
				writer.WriteStartElement(XmlNamespace.Types, ewsObject.GetXmlElementName());
				extendedProperty.WriteToXml(writer, "ExtendedProperty");
				writer.WriteEndElement();
				writer.WriteEndElement();
			}
			foreach (ExtendedProperty extendedProperty2 in base.RemovedItems)
			{
				writer.WriteStartElement(XmlNamespace.Types, ewsObject.GetDeleteFieldXmlElementName());
				extendedProperty2.PropertyDefinition.WriteToXml(writer);
				writer.WriteEndElement();
			}
			return true;
		}

		/// <summary>
		/// Writes the set update to json.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="ewsObject">The ews object.</param>
		/// <param name="propertyDefinition">The property definition.</param>
		/// <param name="updates">The updates.</param>
		/// <returns></returns>
		// Token: 0x06000422 RID: 1058 RVA: 0x0000F1D4 File Offset: 0x0000E1D4
		bool ICustomUpdateSerializer.WriteSetUpdateToJson(ExchangeService service, ServiceObject ewsObject, PropertyDefinition propertyDefinition, List<JsonObject> updates)
		{
			List<ExtendedProperty> list = new List<ExtendedProperty>();
			list.AddRange(base.AddedItems);
			list.AddRange(base.ModifiedItems);
			foreach (ExtendedProperty extendedProperty in list)
			{
				updates.Add(PropertyBag.CreateJsonSetUpdate(extendedProperty, service, ewsObject));
			}
			foreach (ExtendedProperty extendedProperty2 in base.RemovedItems)
			{
				updates.Add(PropertyBag.CreateJsonDeleteUpdate(extendedProperty2.PropertyDefinition, service, ewsObject));
			}
			return true;
		}

		/// <summary>
		/// Writes the deletion update to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		/// <param name="ewsObject">The ews object.</param>
		/// <returns>
		/// True if property generated serialization.
		/// </returns>
		// Token: 0x06000423 RID: 1059 RVA: 0x0000F29C File Offset: 0x0000E29C
		bool ICustomUpdateSerializer.WriteDeleteUpdateToXml(EwsServiceXmlWriter writer, ServiceObject ewsObject)
		{
			foreach (ExtendedProperty extendedProperty in base.Items)
			{
				writer.WriteStartElement(XmlNamespace.Types, ewsObject.GetDeleteFieldXmlElementName());
				extendedProperty.PropertyDefinition.WriteToXml(writer);
				writer.WriteEndElement();
			}
			return true;
		}

		/// <summary>
		/// Writes the delete update to json.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="ewsObject">The ews object.</param>
		/// <param name="updates">The updates.</param>
		/// <returns></returns>
		// Token: 0x06000424 RID: 1060 RVA: 0x0000F308 File Offset: 0x0000E308
		bool ICustomUpdateSerializer.WriteDeleteUpdateToJson(ExchangeService service, ServiceObject ewsObject, List<JsonObject> updates)
		{
			foreach (ExtendedProperty extendedProperty in base.Items)
			{
				updates.Add(PropertyBag.CreateJsonDeleteUpdate(extendedProperty.PropertyDefinition, service, ewsObject));
			}
			return true;
		}
	}
}
