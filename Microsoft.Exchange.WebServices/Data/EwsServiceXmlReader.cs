using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// XML reader.
	/// </summary>
	// Token: 0x020000CE RID: 206
	internal class EwsServiceXmlReader : EwsXmlReader
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.EwsServiceXmlReader" /> class.
		/// </summary>
		/// <param name="stream">The stream.</param>
		/// <param name="service">The service.</param>
		// Token: 0x0600095C RID: 2396 RVA: 0x0001E58E File Offset: 0x0001D58E
		internal EwsServiceXmlReader(Stream stream, ExchangeService service)
			: base(stream)
		{
			this.service = service;
		}

		/// <summary>
		/// Converts the specified string into a DateTime objects.
		/// </summary>
		/// <param name="dateTimeString">The date time string to convert.</param>
		/// <returns>A DateTime representing the converted string.</returns>
		// Token: 0x0600095D RID: 2397 RVA: 0x0001E59E File Offset: 0x0001D59E
		private DateTime? ConvertStringToDateTime(string dateTimeString)
		{
			return this.Service.ConvertUniversalDateTimeStringToLocalDateTime(dateTimeString);
		}

		/// <summary>
		/// Converts the specified string into a unspecified Date object, ignoring offset.
		/// </summary>
		/// <param name="dateTimeString">The date time string to convert.</param>
		/// <returns>A DateTime representing the converted string.</returns>
		// Token: 0x0600095E RID: 2398 RVA: 0x0001E5AC File Offset: 0x0001D5AC
		private DateTime? ConvertStringToUnspecifiedDate(string dateTimeString)
		{
			return this.Service.ConvertStartDateToUnspecifiedDateTime(dateTimeString);
		}

		/// <summary>
		/// Reads the element value as date time.
		/// </summary>
		/// <returns>Element value.</returns>
		// Token: 0x0600095F RID: 2399 RVA: 0x0001E5BA File Offset: 0x0001D5BA
		public DateTime? ReadElementValueAsDateTime()
		{
			return this.ConvertStringToDateTime(base.ReadElementValue());
		}

		/// <summary>
		/// Reads the element value as unspecified date.
		/// </summary>
		/// <returns>Element value.</returns>
		// Token: 0x06000960 RID: 2400 RVA: 0x0001E5C8 File Offset: 0x0001D5C8
		public DateTime? ReadElementValueAsUnspecifiedDate()
		{
			return this.ConvertStringToUnspecifiedDate(base.ReadElementValue());
		}

		/// <summary>
		/// Reads the element value as date time, assuming it is unbiased (e.g. 2009/01/01T08:00) 
		/// and scoped to service's time zone.
		/// </summary>
		/// <returns>The element's value as a DateTime object.</returns>
		// Token: 0x06000961 RID: 2401 RVA: 0x0001E5D8 File Offset: 0x0001D5D8
		public DateTime ReadElementValueAsUnbiasedDateTimeScopedToServiceTimeZone()
		{
			string text = base.ReadElementValue();
			return EwsUtilities.ParseAsUnbiasedDatetimescopedToServicetimeZone(text, this.Service);
		}

		/// <summary>
		/// Reads the element value as date time.
		/// </summary>
		/// <param name="xmlNamespace">The XML namespace.</param>
		/// <param name="localName">Name of the local.</param>
		/// <returns>Element value.</returns>
		// Token: 0x06000962 RID: 2402 RVA: 0x0001E5F8 File Offset: 0x0001D5F8
		public DateTime? ReadElementValueAsDateTime(XmlNamespace xmlNamespace, string localName)
		{
			return this.ConvertStringToDateTime(base.ReadElementValue(xmlNamespace, localName));
		}

		/// <summary>
		/// Reads the service objects collection from XML.
		/// </summary>
		/// <typeparam name="TServiceObject">The type of the service object.</typeparam>
		/// <param name="collectionXmlNamespace">Namespace of the collection XML element.</param>
		/// <param name="collectionXmlElementName">Name of the collection XML element.</param>
		/// <param name="getObjectInstanceDelegate">The get object instance delegate.</param>
		/// <param name="clearPropertyBag">if set to <c>true</c> [clear property bag].</param>
		/// <param name="requestedPropertySet">The requested property set.</param>
		/// <param name="summaryPropertiesOnly">if set to <c>true</c> [summary properties only].</param>
		/// <returns>List of service objects.</returns>
		// Token: 0x06000963 RID: 2403 RVA: 0x0001E608 File Offset: 0x0001D608
		public List<TServiceObject> ReadServiceObjectsCollectionFromXml<TServiceObject>(XmlNamespace collectionXmlNamespace, string collectionXmlElementName, GetObjectInstanceDelegate<TServiceObject> getObjectInstanceDelegate, bool clearPropertyBag, PropertySet requestedPropertySet, bool summaryPropertiesOnly) where TServiceObject : ServiceObject
		{
			List<TServiceObject> list = new List<TServiceObject>();
			TServiceObject tserviceObject = default(TServiceObject);
			if (!base.IsStartElement(collectionXmlNamespace, collectionXmlElementName))
			{
				base.ReadStartElement(collectionXmlNamespace, collectionXmlElementName);
			}
			if (!base.IsEmptyElement)
			{
				for (;;)
				{
					base.Read();
					if (base.IsStartElement())
					{
						tserviceObject = getObjectInstanceDelegate(this.Service, base.LocalName);
						if (tserviceObject == null)
						{
							base.SkipCurrentElement();
						}
						else
						{
							if (string.Compare(base.LocalName, tserviceObject.GetXmlElementName(), StringComparison.Ordinal) != 0)
							{
								break;
							}
							tserviceObject.LoadFromXml(this, clearPropertyBag, requestedPropertySet, summaryPropertiesOnly);
							list.Add(tserviceObject);
						}
					}
					if (base.IsEndElement(collectionXmlNamespace, collectionXmlElementName))
					{
						return list;
					}
				}
				throw new ServiceLocalException(string.Format("The type of the object in the store ({0}) does not match that of the local object ({1}).", base.LocalName, tserviceObject.GetXmlElementName()));
			}
			return list;
		}

		/// <summary>
		/// Reads the service objects collection from XML.
		/// </summary>
		/// <typeparam name="TServiceObject">The type of the service object.</typeparam>
		/// <param name="collectionXmlElementName">Name of the collection XML element.</param>
		/// <param name="getObjectInstanceDelegate">The get object instance delegate.</param>
		/// <param name="clearPropertyBag">if set to <c>true</c> [clear property bag].</param>
		/// <param name="requestedPropertySet">The requested property set.</param>
		/// <param name="summaryPropertiesOnly">if set to <c>true</c> [summary properties only].</param>
		/// <returns>List of service objects.</returns>
		// Token: 0x06000964 RID: 2404 RVA: 0x0001E6D8 File Offset: 0x0001D6D8
		public List<TServiceObject> ReadServiceObjectsCollectionFromXml<TServiceObject>(string collectionXmlElementName, GetObjectInstanceDelegate<TServiceObject> getObjectInstanceDelegate, bool clearPropertyBag, PropertySet requestedPropertySet, bool summaryPropertiesOnly) where TServiceObject : ServiceObject
		{
			return this.ReadServiceObjectsCollectionFromXml<TServiceObject>(XmlNamespace.Messages, collectionXmlElementName, getObjectInstanceDelegate, clearPropertyBag, requestedPropertySet, summaryPropertiesOnly);
		}

		/// <summary>
		/// Gets the service.
		/// </summary>
		/// <value>The service.</value>
		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000965 RID: 2405 RVA: 0x0001E6E8 File Offset: 0x0001D6E8
		public ExchangeService Service
		{
			get
			{
				return this.service;
			}
		}

		// Token: 0x040002C8 RID: 712
		private ExchangeService service;
	}
}
