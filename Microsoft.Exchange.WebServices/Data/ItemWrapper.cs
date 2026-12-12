using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an item Id provided by a ItemBase object.
	/// </summary>
	// Token: 0x0200029C RID: 668
	internal class ItemWrapper : AbstractItemIdWrapper
	{
		/// <summary>
		/// Initializes a new instance of ItemWrapper.
		/// </summary>
		/// <param name="item">The ItemBase object provinding the Id.</param>
		// Token: 0x06001783 RID: 6019 RVA: 0x0003FE50 File Offset: 0x0003EE50
		internal ItemWrapper(Item item)
		{
			EwsUtilities.Assert(item != null, "ItemWrapper.ctor", "item is null");
			EwsUtilities.Assert(!item.IsNew, "ItemWrapper.ctor", "item does not have an Id");
			this.item = item;
		}

		/// <summary>
		/// Obtains the ItemBase object associated with the wrapper.
		/// </summary>
		/// <returns>The ItemBase object associated with the wrapper.</returns>
		// Token: 0x06001784 RID: 6020 RVA: 0x0003FE8D File Offset: 0x0003EE8D
		public override Item GetItem()
		{
			return this.item;
		}

		/// <summary>
		/// Writes the Id encapsulated in the wrapper to XML.
		/// </summary>
		/// <param name="writer">The writer to write the Id to.</param>
		// Token: 0x06001785 RID: 6021 RVA: 0x0003FE95 File Offset: 0x0003EE95
		internal override void WriteToXml(EwsServiceXmlWriter writer)
		{
			this.item.Id.WriteToXml(writer);
		}

		/// <summary>
		/// Creates a JSON representation of this object.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x06001786 RID: 6022 RVA: 0x0003FEA8 File Offset: 0x0003EEA8
		internal override object IternalToJson(ExchangeService service)
		{
			return ((IJsonSerializable)this.item.Id).ToJson(service);
		}

		/// <summary>
		/// The ItemBase object providing the Id.
		/// </summary>
		// Token: 0x0400135A RID: 4954
		private Item item;
	}
}
