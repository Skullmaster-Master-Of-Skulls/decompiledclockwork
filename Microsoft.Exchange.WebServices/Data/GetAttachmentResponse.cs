using System;
using System.Xml;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the response to an individual attachment retrieval request.
	/// </summary>
	// Token: 0x0200015E RID: 350
	public sealed class GetAttachmentResponse : ServiceResponse
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.GetAttachmentResponse" /> class.
		/// </summary>
		/// <param name="attachment">The attachment.</param>
		// Token: 0x0600107A RID: 4218 RVA: 0x000308EB File Offset: 0x0002F8EB
		internal GetAttachmentResponse(Attachment attachment)
		{
			this.attachment = attachment;
		}

		/// <summary>
		/// Reads response elements from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		// Token: 0x0600107B RID: 4219 RVA: 0x000308FC File Offset: 0x0002F8FC
		internal override void ReadElementsFromXml(EwsServiceXmlReader reader)
		{
			base.ReadElementsFromXml(reader);
			reader.ReadStartElement(XmlNamespace.Messages, "Attachments");
			if (!reader.IsEmptyElement)
			{
				reader.Read(XmlNodeType.Element);
				if (this.attachment == null)
				{
					if (string.Equals(reader.LocalName, "FileAttachment", StringComparison.OrdinalIgnoreCase))
					{
						this.attachment = new FileAttachment(reader.Service);
					}
					else if (string.Equals(reader.LocalName, "ItemAttachment", StringComparison.OrdinalIgnoreCase))
					{
						this.attachment = new ItemAttachment(reader.Service);
					}
				}
				if (this.attachment != null)
				{
					this.attachment.LoadFromXml(reader, reader.LocalName);
				}
				reader.ReadEndElement(XmlNamespace.Messages, "Attachments");
			}
		}

		/// <summary>
		/// Reads response elements from Json.
		/// </summary>
		/// <param name="responseObject">The response object.</param>
		/// <param name="service">The service.</param>
		// Token: 0x0600107C RID: 4220 RVA: 0x000309A4 File Offset: 0x0002F9A4
		internal override void ReadElementsFromJson(JsonObject responseObject, ExchangeService service)
		{
			object[] array;
			if (responseObject.ContainsKey("Attachments") && (array = responseObject.ReadAsArray("Attachments")).Length > 0)
			{
				JsonObject jsonObject = array[0] as JsonObject;
				if (this.attachment == null && jsonObject != null)
				{
					if (jsonObject.ContainsKey("FileAttachment"))
					{
						this.attachment = new FileAttachment(service);
					}
					else if (jsonObject.ContainsKey("ItemAttachment"))
					{
						this.attachment = new ItemAttachment(service);
					}
				}
				if (this.attachment != null)
				{
					this.attachment.LoadFromJson(jsonObject, service);
				}
			}
		}

		/// <summary>
		/// Gets the attachment that was retrieved.
		/// </summary>
		// Token: 0x17000366 RID: 870
		// (get) Token: 0x0600107D RID: 4221 RVA: 0x00030A2D File Offset: 0x0002FA2D
		public Attachment Attachment
		{
			get
			{
				return this.attachment;
			}
		}

		// Token: 0x040009A8 RID: 2472
		private Attachment attachment;
	}
}
