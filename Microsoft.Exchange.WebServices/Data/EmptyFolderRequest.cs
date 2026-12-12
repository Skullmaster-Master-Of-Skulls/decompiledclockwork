using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an EmptyFolder request.
	/// </summary>
	// Token: 0x02000101 RID: 257
	internal sealed class EmptyFolderRequest : DeleteRequest<ServiceResponse>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.EmptyFolderRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="errorHandlingMode"> Indicates how errors should be handled.</param>
		// Token: 0x06000CCD RID: 3277 RVA: 0x000297F1 File Offset: 0x000287F1
		internal EmptyFolderRequest(ExchangeService service, ServiceErrorHandling errorHandlingMode)
			: base(service, errorHandlingMode)
		{
		}

		/// <summary>
		/// Validates request.
		/// </summary>
		// Token: 0x06000CCE RID: 3278 RVA: 0x00029806 File Offset: 0x00028806
		internal override void Validate()
		{
			base.Validate();
			EwsUtilities.ValidateParam(this.FolderIds, "FolderIds");
			this.FolderIds.Validate(base.Service.RequestedServerVersion);
		}

		/// <summary>
		/// Gets the expected response message count.
		/// </summary>
		/// <returns>Number of expected response messages.</returns>
		// Token: 0x06000CCF RID: 3279 RVA: 0x00029834 File Offset: 0x00028834
		internal override int GetExpectedResponseMessageCount()
		{
			return this.FolderIds.Count;
		}

		/// <summary>
		/// Creates the service response.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="responseIndex">Index of the response.</param>
		/// <returns>Service object.</returns>
		// Token: 0x06000CD0 RID: 3280 RVA: 0x00029841 File Offset: 0x00028841
		internal override ServiceResponse CreateServiceResponse(ExchangeService service, int responseIndex)
		{
			return new ServiceResponse();
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000CD1 RID: 3281 RVA: 0x00029848 File Offset: 0x00028848
		internal override string GetXmlElementName()
		{
			return "EmptyFolder";
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000CD2 RID: 3282 RVA: 0x0002984F File Offset: 0x0002884F
		internal override string GetResponseXmlElementName()
		{
			return "EmptyFolderResponse";
		}

		/// <summary>
		/// Gets the name of the response message XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000CD3 RID: 3283 RVA: 0x00029856 File Offset: 0x00028856
		internal override string GetResponseMessageXmlElementName()
		{
			return "EmptyFolderResponseMessage";
		}

		/// <summary>
		/// Writes XML elements.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000CD4 RID: 3284 RVA: 0x0002985D File Offset: 0x0002885D
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			this.FolderIds.WriteToXml(writer, XmlNamespace.Messages, "FolderIds");
		}

		/// <summary>
		/// Writes XML attributes.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000CD5 RID: 3285 RVA: 0x00029871 File Offset: 0x00028871
		internal override void WriteAttributesToXml(EwsServiceXmlWriter writer)
		{
			base.WriteAttributesToXml(writer);
			writer.WriteAttributeValue("DeleteSubFolders", this.DeleteSubFolders);
		}

		/// <summary>
		/// Serializes the property to a Json value.
		/// </summary>
		/// <param name="body">The body.</param>
		// Token: 0x06000CD6 RID: 3286 RVA: 0x00029890 File Offset: 0x00028890
		protected override void InternalToJson(JsonObject body)
		{
			body.Add("DeleteSubFolders", this.DeleteSubFolders);
			body.Add("FolderIds", this.FolderIds.InternalToJson(base.Service));
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000CD7 RID: 3287 RVA: 0x000298BF File Offset: 0x000288BF
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2010_SP1;
		}

		/// <summary>
		/// Gets the folder ids.
		/// </summary>
		/// <value>The folder ids.</value>
		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000CD8 RID: 3288 RVA: 0x000298C2 File Offset: 0x000288C2
		internal FolderIdWrapperList FolderIds
		{
			get
			{
				return this.folderIds;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether empty folder should also delete sub folders.
		/// </summary>
		/// <value><c>true</c> if empty folder should also delete sub folders, otherwise <c>false</c></value>
		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x000298CA File Offset: 0x000288CA
		// (set) Token: 0x06000CDA RID: 3290 RVA: 0x000298D2 File Offset: 0x000288D2
		internal bool DeleteSubFolders { get; set; }

		// Token: 0x040008DC RID: 2268
		private FolderIdWrapperList folderIds = new FolderIdWrapperList();
	}
}
