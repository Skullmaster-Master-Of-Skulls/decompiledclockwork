using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the base class for e-mail related responses (Reply, Reply all and Forward).
	/// </summary>
	// Token: 0x020001A9 RID: 425
	public sealed class ResponseMessage : ResponseObject<EmailMessage>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ResponseMessage" /> class.
		/// </summary>
		/// <param name="referenceItem">The reference item.</param>
		/// <param name="responseType">Type of the response.</param>
		// Token: 0x06001464 RID: 5220 RVA: 0x0003752E File Offset: 0x0003652E
		internal ResponseMessage(Item referenceItem, ResponseMessageType responseType)
			: base(referenceItem)
		{
			this.responseType = responseType;
		}

		/// <summary>
		/// Internal method to return the schema associated with this type of object.
		/// </summary>
		/// <returns>The schema associated with this type of object.</returns>
		// Token: 0x06001465 RID: 5221 RVA: 0x0003753E File Offset: 0x0003653E
		internal override ServiceObjectSchema GetSchema()
		{
			return ResponseMessageSchema.Instance;
		}

		/// <summary>
		/// Gets the minimum required server version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this service object type is supported.</returns>
		// Token: 0x06001466 RID: 5222 RVA: 0x00037545 File Offset: 0x00036545
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}

		/// <summary>
		/// This methods lets subclasses of ServiceObject override the default mechanism
		/// by which the XML element name associated with their type is retrieved.
		/// </summary>
		/// <returns>
		/// The XML element name associated with this type.
		/// If this method returns null or empty, the XML element name associated with this
		/// type is determined by the EwsObjectDefinition attribute that decorates the type,
		/// if present.
		/// </returns>
		/// <remarks>
		/// Item and folder classes that can be returned by EWS MUST rely on the EwsObjectDefinition
		/// attribute for XML element name determination.
		/// </remarks>
		// Token: 0x06001467 RID: 5223 RVA: 0x00037548 File Offset: 0x00036548
		internal override string GetXmlElementNameOverride()
		{
			switch (this.responseType)
			{
			case ResponseMessageType.Reply:
				return "ReplyToItem";
			case ResponseMessageType.ReplyAll:
				return "ReplyAllToItem";
			case ResponseMessageType.Forward:
				return "ForwardItem";
			default:
				EwsUtilities.Assert(false, "ResponseMessage.GetXmlElementNameOverride", "An unexpected value for responseType could not be handled.");
				return null;
			}
		}

		/// <summary>
		/// Gets a value indicating the type of response this object represents.
		/// </summary>
		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06001468 RID: 5224 RVA: 0x00037593 File Offset: 0x00036593
		public ResponseMessageType ResponseType
		{
			get
			{
				return this.responseType;
			}
		}

		/// <summary>
		/// Gets or sets the body of the response.
		/// </summary>
		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06001469 RID: 5225 RVA: 0x0003759B File Offset: 0x0003659B
		// (set) Token: 0x0600146A RID: 5226 RVA: 0x000375B2 File Offset: 0x000365B2
		public MessageBody Body
		{
			get
			{
				return (MessageBody)base.PropertyBag[ItemSchema.Body];
			}
			set
			{
				base.PropertyBag[ItemSchema.Body] = value;
			}
		}

		/// <summary>
		/// Gets a list of recipients the response will be sent to.
		/// </summary>
		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x0600146B RID: 5227 RVA: 0x000375C5 File Offset: 0x000365C5
		public EmailAddressCollection ToRecipients
		{
			get
			{
				return (EmailAddressCollection)base.PropertyBag[EmailMessageSchema.ToRecipients];
			}
		}

		/// <summary>
		/// Gets a list of recipients the response will be sent to as Cc.
		/// </summary>
		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x0600146C RID: 5228 RVA: 0x000375DC File Offset: 0x000365DC
		public EmailAddressCollection CcRecipients
		{
			get
			{
				return (EmailAddressCollection)base.PropertyBag[EmailMessageSchema.CcRecipients];
			}
		}

		/// <summary>
		/// Gets a list of recipients this response will be sent to as Bcc.
		/// </summary>
		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x0600146D RID: 5229 RVA: 0x000375F3 File Offset: 0x000365F3
		public EmailAddressCollection BccRecipients
		{
			get
			{
				return (EmailAddressCollection)base.PropertyBag[EmailMessageSchema.BccRecipients];
			}
		}

		/// <summary>
		/// Gets or sets the subject of this response.
		/// </summary>
		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x0600146E RID: 5230 RVA: 0x0003760A File Offset: 0x0003660A
		// (set) Token: 0x0600146F RID: 5231 RVA: 0x00037621 File Offset: 0x00036621
		public string Subject
		{
			get
			{
				return (string)base.PropertyBag[ItemSchema.Subject];
			}
			set
			{
				base.PropertyBag[ItemSchema.Subject] = value;
			}
		}

		/// <summary>
		/// Gets or sets the body prefix of this response. The body prefix will be prepended to the original
		/// message's body when the response is created.
		/// </summary>
		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06001470 RID: 5232 RVA: 0x00037634 File Offset: 0x00036634
		// (set) Token: 0x06001471 RID: 5233 RVA: 0x0003764B File Offset: 0x0003664B
		public MessageBody BodyPrefix
		{
			get
			{
				return (MessageBody)base.PropertyBag[ResponseObjectSchema.BodyPrefix];
			}
			set
			{
				base.PropertyBag[ResponseObjectSchema.BodyPrefix] = value;
			}
		}

		// Token: 0x04000A0E RID: 2574
		private ResponseMessageType responseType;
	}
}
