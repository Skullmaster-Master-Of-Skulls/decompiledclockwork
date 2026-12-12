using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Definition for MarkAsJunkResponse
	/// </summary>
	// Token: 0x02000179 RID: 377
	public class MarkAsJunkResponse : ServiceResponse
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.GetItemResponse" /> class.
		/// </summary>
		// Token: 0x060010EC RID: 4332 RVA: 0x00031A08 File Offset: 0x00030A08
		internal MarkAsJunkResponse()
		{
		}

		/// <summary>
		/// Reads response elements from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		// Token: 0x060010ED RID: 4333 RVA: 0x00031A10 File Offset: 0x00030A10
		internal override void ReadElementsFromXml(EwsServiceXmlReader reader)
		{
			base.ReadElementsFromXml(reader);
			reader.Read();
			if (reader.IsStartElement(XmlNamespace.Messages, "MovedItemId"))
			{
				this.MovedItemId = new ItemId();
				this.MovedItemId.LoadFromXml(reader, XmlNamespace.Messages, "MovedItemId");
				reader.ReadEndElementIfNecessary(XmlNamespace.Messages, "MovedItemId");
			}
		}

		/// <summary>
		/// Reads response elements from Json.
		/// </summary>
		/// <param name="responseObject">Json response object</param>
		/// <param name="service">Exchange service</param>
		// Token: 0x060010EE RID: 4334 RVA: 0x00031A61 File Offset: 0x00030A61
		internal override void ReadElementsFromJson(JsonObject responseObject, ExchangeService service)
		{
			base.ReadElementsFromJson(responseObject, service);
			if (responseObject.ContainsKey("Token"))
			{
				this.MovedItemId = new ItemId();
				this.MovedItemId.LoadFromJson(responseObject.ReadAsJsonObject("MovedItemId"), service);
			}
		}

		/// <summary>
		/// Gets the moved item id.
		/// </summary>
		// Token: 0x17000389 RID: 905
		// (get) Token: 0x060010EF RID: 4335 RVA: 0x00031A9A File Offset: 0x00030A9A
		// (set) Token: 0x060010F0 RID: 4336 RVA: 0x00031AA2 File Offset: 0x00030AA2
		public ItemId MovedItemId { get; private set; }
	}
}
