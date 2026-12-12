using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Definition for MarkAsJunkRequest
	/// </summary>
	// Token: 0x0200012F RID: 303
	internal sealed class MarkAsJunkRequest : MultiResponseServiceRequest<MarkAsJunkResponse>, IJsonSerializable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.MarkAsJunkRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="errorHandlingMode"> Indicates how errors should be handled.</param>
		// Token: 0x06000EAC RID: 3756 RVA: 0x0002C85B File Offset: 0x0002B85B
		internal MarkAsJunkRequest(ExchangeService service, ServiceErrorHandling errorHandlingMode)
			: base(service, errorHandlingMode)
		{
		}

		/// <summary>
		/// Validate request.
		/// </summary>
		// Token: 0x06000EAD RID: 3757 RVA: 0x0002C870 File Offset: 0x0002B870
		internal override void Validate()
		{
			base.Validate();
			EwsUtilities.ValidateParam(this.ItemIds, "ItemIds");
		}

		/// <summary>
		/// Creates the service response.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="responseIndex">Index of the response.</param>
		/// <returns>Response object.</returns>
		// Token: 0x06000EAE RID: 3758 RVA: 0x0002C888 File Offset: 0x0002B888
		internal override MarkAsJunkResponse CreateServiceResponse(ExchangeService service, int responseIndex)
		{
			return new MarkAsJunkResponse();
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000EAF RID: 3759 RVA: 0x0002C88F File Offset: 0x0002B88F
		internal override string GetXmlElementName()
		{
			return "MarkAsJunk";
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>Xml element name.</returns>
		// Token: 0x06000EB0 RID: 3760 RVA: 0x0002C896 File Offset: 0x0002B896
		internal override string GetResponseXmlElementName()
		{
			return "MarkAsJunkResponse";
		}

		/// <summary>
		/// Gets the name of the response message XML element.
		/// </summary>
		/// <returns>Xml element name.</returns>
		// Token: 0x06000EB1 RID: 3761 RVA: 0x0002C89D File Offset: 0x0002B89D
		internal override string GetResponseMessageXmlElementName()
		{
			return "MarkAsJunkResponseMessage";
		}

		/// <summary>
		/// Gets the expected response message count.
		/// </summary>
		/// <returns>Number of items in response.</returns>
		// Token: 0x06000EB2 RID: 3762 RVA: 0x0002C8A4 File Offset: 0x0002B8A4
		internal override int GetExpectedResponseMessageCount()
		{
			return this.itemIds.Count;
		}

		/// <summary>
		/// Writes attribute.
		/// </summary>
		/// <param name="writer">Xml writer.</param>
		// Token: 0x06000EB3 RID: 3763 RVA: 0x0002C8B1 File Offset: 0x0002B8B1
		internal override void WriteAttributesToXml(EwsServiceXmlWriter writer)
		{
			writer.WriteAttributeValue("IsJunk", this.IsJunk);
			writer.WriteAttributeValue("MoveItem", this.MoveItem);
		}

		/// <summary>
		/// Writes XML elements.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000EB4 RID: 3764 RVA: 0x0002C8DF File Offset: 0x0002B8DF
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			this.itemIds.WriteToXml(writer, XmlNamespace.Messages, "ItemIds");
		}

		/// <summary>
		/// Creates a JSON representation of this object.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x06000EB5 RID: 3765 RVA: 0x0002C8F4 File Offset: 0x0002B8F4
		object IJsonSerializable.ToJson(ExchangeService service)
		{
			return new JsonObject { 
			{
				"ItemIds",
				this.ItemIds.InternalToJson(service)
			} };
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000EB6 RID: 3766 RVA: 0x0002C91F File Offset: 0x0002B91F
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2013;
		}

		/// <summary>
		/// Gets the item ids.
		/// </summary>
		/// <value>The item ids.</value>
		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000EB7 RID: 3767 RVA: 0x0002C922 File Offset: 0x0002B922
		internal ItemIdWrapperList ItemIds
		{
			get
			{
				return this.itemIds;
			}
		}

		/// <summary>
		/// Gets or sets the isJunk flag.
		/// If true, add sender to junk email rule
		/// If false,remove sender to junk email rule
		/// </summary>
		/// <value>The IsJunk flag.</value>
		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000EB8 RID: 3768 RVA: 0x0002C92A File Offset: 0x0002B92A
		// (set) Token: 0x06000EB9 RID: 3769 RVA: 0x0002C932 File Offset: 0x0002B932
		internal bool IsJunk { get; set; }

		/// <summary>
		/// Gets or sets the MoveItem flag.
		/// If true, item is moved to junk folder if IsJunk is true. Item is moved to inbox if IsJunk is false.
		/// If false, item is not moved.
		/// </summary>
		/// <value>The MoveItem flag.</value>
		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000EBA RID: 3770 RVA: 0x0002C93B File Offset: 0x0002B93B
		// (set) Token: 0x06000EBB RID: 3771 RVA: 0x0002C943 File Offset: 0x0002B943
		internal bool MoveItem { get; set; }

		// Token: 0x0400093D RID: 2365
		private ItemIdWrapperList itemIds = new ItemIdWrapperList();
	}
}
