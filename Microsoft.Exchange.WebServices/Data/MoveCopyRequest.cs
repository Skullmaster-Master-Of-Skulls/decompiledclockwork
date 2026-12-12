using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an abstract Move/Copy request.
	/// </summary>
	/// <typeparam name="TServiceObject">The type of the service object.</typeparam>
	/// <typeparam name="TResponse">The type of the response.</typeparam>
	// Token: 0x020000ED RID: 237
	internal abstract class MoveCopyRequest<TServiceObject, TResponse> : MultiResponseServiceRequest<TResponse>, IJsonSerializable where TServiceObject : ServiceObject where TResponse : ServiceResponse
	{
		/// <summary>
		/// Validates request.
		/// </summary>
		// Token: 0x06000C13 RID: 3091 RVA: 0x000286F4 File Offset: 0x000276F4
		internal override void Validate()
		{
			EwsUtilities.ValidateParam(this.DestinationFolderId, "DestinationFolderId");
			this.DestinationFolderId.Validate(base.Service.RequestedServerVersion);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.MoveCopyRequest`2" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="errorHandlingMode"> Indicates how errors should be handled.</param>
		// Token: 0x06000C14 RID: 3092 RVA: 0x0002871C File Offset: 0x0002771C
		internal MoveCopyRequest(ExchangeService service, ServiceErrorHandling errorHandlingMode)
			: base(service, errorHandlingMode)
		{
		}

		/// <summary>
		/// Writes the ids as XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000C15 RID: 3093
		internal abstract void WriteIdsToXml(EwsServiceXmlWriter writer);

		/// <summary>
		/// Writes XML elements.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000C16 RID: 3094 RVA: 0x00028726 File Offset: 0x00027726
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			writer.WriteStartElement(XmlNamespace.Messages, "ToFolderId");
			this.DestinationFolderId.WriteToXml(writer);
			writer.WriteEndElement();
			this.WriteIdsToXml(writer);
		}

		/// <summary>
		/// Gets or sets the destination folder id.
		/// </summary>
		/// <value>The destination folder id.</value>
		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000C17 RID: 3095 RVA: 0x0002874D File Offset: 0x0002774D
		// (set) Token: 0x06000C18 RID: 3096 RVA: 0x00028755 File Offset: 0x00027755
		public FolderId DestinationFolderId
		{
			get
			{
				return this.destinationFolderId;
			}
			set
			{
				this.destinationFolderId = value;
			}
		}

		/// <summary>
		/// Creates a JSON representation of this object.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x06000C19 RID: 3097 RVA: 0x00028760 File Offset: 0x00027760
		object IJsonSerializable.ToJson(ExchangeService service)
		{
			JsonObject jsonObject = new JsonObject();
			jsonObject.Add("ToFolderId", new JsonObject { 
			{
				"BaseFolderId",
				this.DestinationFolderId.InternalToJson(service)
			} });
			this.AddIdsToJson(jsonObject, service);
			return jsonObject;
		}

		/// <summary>
		/// Adds the ids to json.
		/// </summary>
		/// <param name="jsonObject">The json object.</param>
		/// <param name="service">The service.</param>
		// Token: 0x06000C1A RID: 3098
		internal abstract void AddIdsToJson(JsonObject jsonObject, ExchangeService service);

		// Token: 0x040008C0 RID: 2240
		private FolderId destinationFolderId;
	}
}
