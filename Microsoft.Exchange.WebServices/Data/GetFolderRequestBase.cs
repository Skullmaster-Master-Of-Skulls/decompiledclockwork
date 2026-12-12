using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an abstract GetFolder request.
	/// </summary>
	/// <typeparam name="TResponse">The type of ServiceResponse.</typeparam>
	// Token: 0x02000113 RID: 275
	internal abstract class GetFolderRequestBase<TResponse> : GetRequest<Folder, TResponse> where TResponse : ServiceResponse
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.GetFolderRequestBase`1" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="errorHandlingMode"> Indicates how errors should be handled.</param>
		// Token: 0x06000DAF RID: 3503 RVA: 0x0002B22F File Offset: 0x0002A22F
		protected GetFolderRequestBase(ExchangeService service, ServiceErrorHandling errorHandlingMode)
			: base(service, errorHandlingMode)
		{
		}

		/// <summary>
		/// Validate request.
		/// </summary>
		// Token: 0x06000DB0 RID: 3504 RVA: 0x0002B244 File Offset: 0x0002A244
		internal override void Validate()
		{
			base.Validate();
			EwsUtilities.ValidateParamCollection(this.FolderIds, "FolderIds");
			this.FolderIds.Validate(base.Service.RequestedServerVersion);
		}

		/// <summary>
		/// Gets the expected response message count.
		/// </summary>
		/// <returns>Number of expected response messages.</returns>
		// Token: 0x06000DB1 RID: 3505 RVA: 0x0002B272 File Offset: 0x0002A272
		internal override int GetExpectedResponseMessageCount()
		{
			return this.FolderIds.Count;
		}

		/// <summary>
		/// Gets the type of the service object this request applies to.
		/// </summary>
		/// <returns>The type of service object the request applies to.</returns>
		// Token: 0x06000DB2 RID: 3506 RVA: 0x0002B27F File Offset: 0x0002A27F
		internal override ServiceObjectType GetServiceObjectType()
		{
			return ServiceObjectType.Folder;
		}

		/// <summary>
		/// Writes XML elements.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000DB3 RID: 3507 RVA: 0x0002B282 File Offset: 0x0002A282
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			base.WriteElementsToXml(writer);
			this.FolderIds.WriteToXml(writer, XmlNamespace.Messages, "FolderIds");
		}

		/// <summary>
		/// Adds the ids to request.
		/// </summary>
		/// <param name="jsonRequest">The json request.</param>
		/// <param name="service">The service.</param>
		// Token: 0x06000DB4 RID: 3508 RVA: 0x0002B29D File Offset: 0x0002A29D
		internal override void AddIdsToRequest(JsonObject jsonRequest, ExchangeService service)
		{
			jsonRequest.Add("FolderIds", this.FolderIds.InternalToJson(service));
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000DB5 RID: 3509 RVA: 0x0002B2B6 File Offset: 0x0002A2B6
		internal override string GetXmlElementName()
		{
			return "GetFolder";
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000DB6 RID: 3510 RVA: 0x0002B2BD File Offset: 0x0002A2BD
		internal override string GetResponseXmlElementName()
		{
			return "GetFolderResponse";
		}

		/// <summary>
		/// Gets the name of the response message XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000DB7 RID: 3511 RVA: 0x0002B2C4 File Offset: 0x0002A2C4
		internal override string GetResponseMessageXmlElementName()
		{
			return "GetFolderResponseMessage";
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000DB8 RID: 3512 RVA: 0x0002B2CB File Offset: 0x0002A2CB
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}

		/// <summary>
		/// Gets the folder ids.
		/// </summary>
		/// <value>The folder ids.</value>
		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000DB9 RID: 3513 RVA: 0x0002B2CE File Offset: 0x0002A2CE
		public FolderIdWrapperList FolderIds
		{
			get
			{
				return this.folderIds;
			}
		}

		// Token: 0x0400090A RID: 2314
		private FolderIdWrapperList folderIds = new FolderIdWrapperList();
	}
}
