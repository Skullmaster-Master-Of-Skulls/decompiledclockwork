using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a DeleteFolder request.
	/// </summary>
	// Token: 0x020000FB RID: 251
	internal sealed class DeleteFolderRequest : DeleteRequest<ServiceResponse>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.DeleteFolderRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="errorHandlingMode"> Indicates how errors should be handled.</param>
		// Token: 0x06000C8E RID: 3214 RVA: 0x00029317 File Offset: 0x00028317
		internal DeleteFolderRequest(ExchangeService service, ServiceErrorHandling errorHandlingMode)
			: base(service, errorHandlingMode)
		{
		}

		/// <summary>
		/// Validate request.
		/// </summary>
		// Token: 0x06000C8F RID: 3215 RVA: 0x0002932C File Offset: 0x0002832C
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
		// Token: 0x06000C90 RID: 3216 RVA: 0x0002935A File Offset: 0x0002835A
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
		// Token: 0x06000C91 RID: 3217 RVA: 0x00029367 File Offset: 0x00028367
		internal override ServiceResponse CreateServiceResponse(ExchangeService service, int responseIndex)
		{
			return new ServiceResponse();
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000C92 RID: 3218 RVA: 0x0002936E File Offset: 0x0002836E
		internal override string GetXmlElementName()
		{
			return "DeleteFolder";
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000C93 RID: 3219 RVA: 0x00029375 File Offset: 0x00028375
		internal override string GetResponseXmlElementName()
		{
			return "DeleteFolderResponse";
		}

		/// <summary>
		/// Gets the name of the response message XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000C94 RID: 3220 RVA: 0x0002937C File Offset: 0x0002837C
		internal override string GetResponseMessageXmlElementName()
		{
			return "DeleteFolderResponseMessage";
		}

		/// <summary>
		/// Writes XML elements.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000C95 RID: 3221 RVA: 0x00029383 File Offset: 0x00028383
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			this.FolderIds.WriteToXml(writer, XmlNamespace.Messages, "FolderIds");
		}

		/// <summary>
		/// Serializes the property to a Json value.
		/// </summary>
		/// <param name="body">The body.</param>
		// Token: 0x06000C96 RID: 3222 RVA: 0x00029397 File Offset: 0x00028397
		protected override void InternalToJson(JsonObject body)
		{
			body.Add("FolderIds", this.FolderIds.InternalToJson(base.Service));
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000C97 RID: 3223 RVA: 0x000293B5 File Offset: 0x000283B5
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}

		/// <summary>
		/// Gets the folder ids.
		/// </summary>
		/// <value>The folder ids.</value>
		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000C98 RID: 3224 RVA: 0x000293B8 File Offset: 0x000283B8
		internal FolderIdWrapperList FolderIds
		{
			get
			{
				return this.folderIds;
			}
		}

		// Token: 0x040008CD RID: 2253
		private FolderIdWrapperList folderIds = new FolderIdWrapperList();
	}
}
