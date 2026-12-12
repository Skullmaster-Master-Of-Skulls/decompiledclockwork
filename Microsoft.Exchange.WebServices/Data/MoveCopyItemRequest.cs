using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an abstract Move/Copy Item request.
	/// </summary>
	/// <typeparam name="TResponse">The type of the response.</typeparam>
	// Token: 0x020000F0 RID: 240
	internal abstract class MoveCopyItemRequest<TResponse> : MoveCopyRequest<Item, TResponse> where TResponse : ServiceResponse
	{
		/// <summary>
		/// Validates request.
		/// </summary>
		// Token: 0x06000C27 RID: 3111 RVA: 0x00028861 File Offset: 0x00027861
		internal override void Validate()
		{
			base.Validate();
			EwsUtilities.ValidateParam(this.ItemIds, "ItemIds");
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.MoveCopyItemRequest`1" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="errorHandlingMode"> Indicates how errors should be handled.</param>
		// Token: 0x06000C28 RID: 3112 RVA: 0x00028879 File Offset: 0x00027879
		internal MoveCopyItemRequest(ExchangeService service, ServiceErrorHandling errorHandlingMode)
			: base(service, errorHandlingMode)
		{
		}

		/// <summary>
		/// Writes the ids and returnNewItemIds flag as XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000C29 RID: 3113 RVA: 0x00028890 File Offset: 0x00027890
		internal override void WriteIdsToXml(EwsServiceXmlWriter writer)
		{
			this.ItemIds.WriteToXml(writer, XmlNamespace.Messages, "ItemIds");
			if (this.ReturnNewItemIds != null)
			{
				writer.WriteElementValue(XmlNamespace.Messages, "ReturnNewItemIds", this.ReturnNewItemIds.Value);
			}
		}

		/// <summary>
		/// Adds the ids to json.
		/// </summary>
		/// <param name="jsonObject">The json object.</param>
		/// <param name="service">The service.</param>
		// Token: 0x06000C2A RID: 3114 RVA: 0x000288E0 File Offset: 0x000278E0
		internal override void AddIdsToJson(JsonObject jsonObject, ExchangeService service)
		{
			jsonObject.Add("ItemIds", this.ItemIds.InternalToJson(service));
			if (this.ReturnNewItemIds != null)
			{
				jsonObject.Add("ReturnNewItemIds", this.ReturnNewItemIds.Value);
			}
		}

		/// <summary>
		/// Gets the expected response message count.
		/// </summary>
		/// <returns>Number of expected response messages.</returns>
		// Token: 0x06000C2B RID: 3115 RVA: 0x0002892D File Offset: 0x0002792D
		internal override int GetExpectedResponseMessageCount()
		{
			return this.ItemIds.Count;
		}

		/// <summary>
		/// Gets the item ids.
		/// </summary>
		/// <value>The item ids.</value>
		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000C2C RID: 3116 RVA: 0x0002893A File Offset: 0x0002793A
		internal ItemIdWrapperList ItemIds
		{
			get
			{
				return this.itemIds;
			}
		}

		/// <summary>
		/// Gets or sets flag indicating whether we require that the service return new item ids.
		/// </summary>
		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000C2D RID: 3117 RVA: 0x00028942 File Offset: 0x00027942
		// (set) Token: 0x06000C2E RID: 3118 RVA: 0x0002894A File Offset: 0x0002794A
		internal bool? ReturnNewItemIds { get; set; }

		// Token: 0x040008C2 RID: 2242
		private ItemIdWrapperList itemIds = new ItemIdWrapperList();
	}
}
