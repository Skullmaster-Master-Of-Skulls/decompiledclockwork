using System;
using System.Collections.Generic;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a DeleteAttachment request.
	/// </summary>
	// Token: 0x020000F9 RID: 249
	internal sealed class DeleteAttachmentRequest : MultiResponseServiceRequest<DeleteAttachmentResponse>, IJsonSerializable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.DeleteAttachmentRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="errorHandlingMode"> Indicates how errors should be handled.</param>
		// Token: 0x06000C7D RID: 3197 RVA: 0x000290D2 File Offset: 0x000280D2
		internal DeleteAttachmentRequest(ExchangeService service, ServiceErrorHandling errorHandlingMode)
			: base(service, errorHandlingMode)
		{
		}

		/// <summary>
		/// Validate request.
		/// </summary>
		// Token: 0x06000C7E RID: 3198 RVA: 0x000290E8 File Offset: 0x000280E8
		internal override void Validate()
		{
			base.Validate();
			EwsUtilities.ValidateParamCollection(this.Attachments, "Attachments");
			for (int i = 0; i < this.Attachments.Count; i++)
			{
				EwsUtilities.ValidateParam(this.Attachments[i].Id, string.Format("Attachment[{0}].Id", i));
			}
		}

		/// <summary>
		/// Creates the service response.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="responseIndex">Index of the response.</param>
		/// <returns>Service object.</returns>
		// Token: 0x06000C7F RID: 3199 RVA: 0x00029147 File Offset: 0x00028147
		internal override DeleteAttachmentResponse CreateServiceResponse(ExchangeService service, int responseIndex)
		{
			return new DeleteAttachmentResponse(this.Attachments[responseIndex]);
		}

		/// <summary>
		/// Gets the expected response message count.
		/// </summary>
		/// <returns>Number of expected response messages.</returns>
		// Token: 0x06000C80 RID: 3200 RVA: 0x0002915A File Offset: 0x0002815A
		internal override int GetExpectedResponseMessageCount()
		{
			return this.Attachments.Count;
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000C81 RID: 3201 RVA: 0x00029167 File Offset: 0x00028167
		internal override string GetXmlElementName()
		{
			return "DeleteAttachment";
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000C82 RID: 3202 RVA: 0x0002916E File Offset: 0x0002816E
		internal override string GetResponseXmlElementName()
		{
			return "DeleteAttachmentResponse";
		}

		/// <summary>
		/// Gets the name of the response message XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000C83 RID: 3203 RVA: 0x00029175 File Offset: 0x00028175
		internal override string GetResponseMessageXmlElementName()
		{
			return "DeleteAttachmentResponseMessage";
		}

		/// <summary>
		/// Writes XML elements.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000C84 RID: 3204 RVA: 0x0002917C File Offset: 0x0002817C
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			writer.WriteStartElement(XmlNamespace.Messages, "AttachmentIds");
			foreach (Attachment attachment in this.Attachments)
			{
				writer.WriteStartElement(XmlNamespace.Types, "AttachmentId");
				writer.WriteAttributeValue("Id", attachment.Id);
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
		}

		/// <summary>
		/// Creates a JSON representation of this object.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x06000C85 RID: 3205 RVA: 0x00029200 File Offset: 0x00028200
		object IJsonSerializable.ToJson(ExchangeService service)
		{
			JsonObject jsonObject = new JsonObject();
			List<object> list = new List<object>();
			foreach (Attachment attachment in this.Attachments)
			{
				JsonObject jsonObject2 = new JsonObject();
				jsonObject2.AddTypeParameter("AttachmentId");
				jsonObject2.Add("Id", attachment.Id);
				list.Add(jsonObject2);
			}
			jsonObject.Add("AttachmentIds", list.ToArray());
			return jsonObject;
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000C86 RID: 3206 RVA: 0x00029294 File Offset: 0x00028294
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}

		/// <summary>
		/// Gets the attachments.
		/// </summary>
		/// <value>The attachments.</value>
		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x00029297 File Offset: 0x00028297
		public List<Attachment> Attachments
		{
			get
			{
				return this.attachments;
			}
		}

		// Token: 0x040008CB RID: 2251
		private List<Attachment> attachments = new List<Attachment>();
	}
}
