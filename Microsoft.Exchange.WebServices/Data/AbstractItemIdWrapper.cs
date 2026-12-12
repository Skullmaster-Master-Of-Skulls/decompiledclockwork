using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the abstraction of an item Id.
	/// </summary>
	// Token: 0x02000289 RID: 649
	internal abstract class AbstractItemIdWrapper : IJsonSerializable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.AbstractItemIdWrapper" /> class.
		/// </summary>
		// Token: 0x060016FD RID: 5885 RVA: 0x0003ED5E File Offset: 0x0003DD5E
		internal AbstractItemIdWrapper()
		{
		}

		/// <summary>
		/// Obtains the ItemBase object associated with the wrapper.
		/// </summary>
		/// <returns>The ItemBase object associated with the wrapper.</returns>
		// Token: 0x060016FE RID: 5886 RVA: 0x0003ED66 File Offset: 0x0003DD66
		public virtual Item GetItem()
		{
			return null;
		}

		/// <summary>
		/// Writes the Id encapsulated in the wrapper to XML.
		/// </summary>
		/// <param name="writer">The writer to write the Id to.</param>
		// Token: 0x060016FF RID: 5887
		internal abstract void WriteToXml(EwsServiceXmlWriter writer);

		/// <summary>
		/// Creates a JSON representation of this object.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x06001700 RID: 5888 RVA: 0x0003ED69 File Offset: 0x0003DD69
		object IJsonSerializable.ToJson(ExchangeService service)
		{
			return this.IternalToJson(service);
		}

		/// <summary>
		/// Creates a JSON representation of this object.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x06001701 RID: 5889
		internal abstract object IternalToJson(ExchangeService service);
	}
}
