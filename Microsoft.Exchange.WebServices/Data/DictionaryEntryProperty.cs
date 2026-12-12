using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an entry of a DictionaryProperty object.
	/// </summary>
	/// <remarks>
	/// All descendants of DictionaryEntryProperty must implement a parameterless
	/// constructor. That constructor does not have to be public.
	/// </remarks>
	/// <typeparam name="TKey">The type of the key used by this dictionary.</typeparam>
	// Token: 0x02000051 RID: 81
	[EditorBrowsable(EditorBrowsableState.Never)]
	public abstract class DictionaryEntryProperty<TKey> : ComplexProperty
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.DictionaryEntryProperty`1" /> class.
		/// </summary>
		// Token: 0x06000394 RID: 916 RVA: 0x0000D351 File Offset: 0x0000C351
		internal DictionaryEntryProperty()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.DictionaryEntryProperty`1" /> class.
		/// </summary>
		/// <param name="key">The key.</param>
		// Token: 0x06000395 RID: 917 RVA: 0x0000D359 File Offset: 0x0000C359
		internal DictionaryEntryProperty(TKey key)
		{
			this.key = key;
		}

		/// <summary>
		/// Gets or sets the key.
		/// </summary>
		/// <value>The key.</value>
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000396 RID: 918 RVA: 0x0000D368 File Offset: 0x0000C368
		// (set) Token: 0x06000397 RID: 919 RVA: 0x0000D370 File Offset: 0x0000C370
		internal TKey Key
		{
			get
			{
				return this.key;
			}
			set
			{
				this.key = value;
			}
		}

		/// <summary>
		/// Reads the attributes from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		// Token: 0x06000398 RID: 920 RVA: 0x0000D379 File Offset: 0x0000C379
		internal override void ReadAttributesFromXml(EwsServiceXmlReader reader)
		{
			this.key = reader.ReadAttributeValue<TKey>("Key");
		}

		/// <summary>
		/// Writes the attributes to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000399 RID: 921 RVA: 0x0000D38C File Offset: 0x0000C38C
		internal override void WriteAttributesToXml(EwsServiceXmlWriter writer)
		{
			writer.WriteAttributeValue("Key", this.Key);
		}

		/// <summary>
		/// Writes the set update to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		/// <param name="ewsObject">The ews object.</param>
		/// <param name="ownerDictionaryXmlElementName">Name of the owner dictionary XML element.</param>
		/// <returns>True if update XML was written.</returns>
		// Token: 0x0600039A RID: 922 RVA: 0x0000D3A4 File Offset: 0x0000C3A4
		internal virtual bool WriteSetUpdateToXml(EwsServiceXmlWriter writer, ServiceObject ewsObject, string ownerDictionaryXmlElementName)
		{
			return false;
		}

		/// <summary>
		/// Writes the set update to json.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="ewsObject">The ews object.</param>
		/// <param name="propertyDefinition">The property definition.</param>
		/// <param name="updates">The updates.</param>
		/// <returns></returns>
		// Token: 0x0600039B RID: 923 RVA: 0x0000D3A7 File Offset: 0x0000C3A7
		internal virtual bool WriteSetUpdateToJson(ExchangeService service, ServiceObject ewsObject, PropertyDefinition propertyDefinition, List<JsonObject> updates)
		{
			return false;
		}

		/// <summary>
		/// Writes the delete update to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		/// <param name="ewsObject">The ews object.</param>
		/// <returns>True if update XML was written.</returns>
		// Token: 0x0600039C RID: 924 RVA: 0x0000D3AA File Offset: 0x0000C3AA
		internal virtual bool WriteDeleteUpdateToXml(EwsServiceXmlWriter writer, ServiceObject ewsObject)
		{
			return false;
		}

		/// <summary>
		/// Writes the delete update to json.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="ewsObject">The ews object.</param>
		/// <param name="updates">The updates.</param>
		/// <returns></returns>
		// Token: 0x0600039D RID: 925 RVA: 0x0000D3AD File Offset: 0x0000C3AD
		internal virtual bool WriteDeleteUpdateToJson(ExchangeService service, ServiceObject ewsObject, List<JsonObject> updates)
		{
			return false;
		}

		// Token: 0x0400017A RID: 378
		private TKey key;
	}
}
