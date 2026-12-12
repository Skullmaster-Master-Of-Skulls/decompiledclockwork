using System;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an entry of an ImAddressDictionary.
	/// </summary>
	// Token: 0x0200006A RID: 106
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class ImAddressEntry : DictionaryEntryProperty<ImAddressKey>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ImAddressEntry" /> class.
		/// </summary>
		// Token: 0x060004EF RID: 1263 RVA: 0x00011D3D File Offset: 0x00010D3D
		internal ImAddressEntry()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ImAddressEntry" /> class.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <param name="imAddress">The im address.</param>
		// Token: 0x060004F0 RID: 1264 RVA: 0x00011D45 File Offset: 0x00010D45
		internal ImAddressEntry(ImAddressKey key, string imAddress)
			: base(key)
		{
			this.imAddress = imAddress;
		}

		/// <summary>
		/// Gets or sets the Instant Messaging address of the entry.
		/// </summary>
		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x00011D55 File Offset: 0x00010D55
		// (set) Token: 0x060004F2 RID: 1266 RVA: 0x00011D5D File Offset: 0x00010D5D
		public string ImAddress
		{
			get
			{
				return this.imAddress;
			}
			set
			{
				this.SetFieldValue<string>(ref this.imAddress, value);
			}
		}

		/// <summary>
		/// Reads the text value from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		// Token: 0x060004F3 RID: 1267 RVA: 0x00011D6C File Offset: 0x00010D6C
		internal override void ReadTextValueFromXml(EwsServiceXmlReader reader)
		{
			this.imAddress = reader.ReadValue();
		}

		/// <summary>
		/// Writes elements to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x060004F4 RID: 1268 RVA: 0x00011D7A File Offset: 0x00010D7A
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			writer.WriteValue(this.ImAddress, "ImAddress");
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00011D90 File Offset: 0x00010D90
		internal override object InternalToJson(ExchangeService service)
		{
			return new JsonObject
			{
				{ "Key", base.Key },
				{ "ImAddress", this.ImAddress }
			};
		}

		/// <summary>
		/// Loads from json.
		/// </summary>
		/// <param name="jsonProperty">The json property.</param>
		/// <param name="service">The service.</param>
		// Token: 0x060004F6 RID: 1270 RVA: 0x00011DCB File Offset: 0x00010DCB
		internal override void LoadFromJson(JsonObject jsonProperty, ExchangeService service)
		{
			base.Key = jsonProperty.ReadEnumValue<ImAddressKey>("Key");
			this.ImAddress = jsonProperty.ReadAsString("ImAddress");
		}

		// Token: 0x040001B2 RID: 434
		private string imAddress;
	}
}
