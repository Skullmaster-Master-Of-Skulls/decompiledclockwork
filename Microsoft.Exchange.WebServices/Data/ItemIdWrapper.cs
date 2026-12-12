using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an item Id provided by a ItemId object.
	/// </summary>
	// Token: 0x0200029A RID: 666
	internal class ItemIdWrapper : AbstractItemIdWrapper
	{
		/// <summary>
		/// Initializes a new instance of ItemIdWrapper.
		/// </summary>
		/// <param name="itemId">The ItemId object providing the Id.</param>
		// Token: 0x06001775 RID: 6005 RVA: 0x0003FC2C File Offset: 0x0003EC2C
		internal ItemIdWrapper(ItemId itemId)
		{
			EwsUtilities.Assert(itemId != null, "ItemIdWrapper.ctor", "itemId is null");
			this.itemId = itemId;
		}

		/// <summary>
		/// Writes the Id encapsulated in the wrapper to XML.
		/// </summary>
		/// <param name="writer">The writer to write the Id to.</param>
		// Token: 0x06001776 RID: 6006 RVA: 0x0003FC51 File Offset: 0x0003EC51
		internal override void WriteToXml(EwsServiceXmlWriter writer)
		{
			this.itemId.WriteToXml(writer);
		}

		/// <summary>
		/// Creates a JSON representation of this object.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x06001777 RID: 6007 RVA: 0x0003FC5F File Offset: 0x0003EC5F
		internal override object IternalToJson(ExchangeService service)
		{
			return this.itemId.InternalToJson(service);
		}

		/// <summary>
		/// The ItemId object providing the Id.
		/// </summary>
		// Token: 0x04001358 RID: 4952
		private ItemId itemId;
	}
}
