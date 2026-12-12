using System;
using System.Collections.Generic;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a post item. Properties available on post items are defined in the PostItemSchema class.
	/// </summary>
	// Token: 0x0200019F RID: 415
	[Attachable]
	[ServiceObjectDefinition("PostItem")]
	public sealed class PostItem : Item
	{
		/// <summary>
		/// Initializes an unsaved local instance of <see cref="T:Microsoft.Exchange.WebServices.Data.PostItem" />. To bind to an existing post item, use PostItem.Bind() instead.
		/// </summary>
		/// <param name="service">The ExchangeService object to which the e-mail message will be bound.</param>
		// Token: 0x060013D8 RID: 5080 RVA: 0x000369D3 File Offset: 0x000359D3
		public PostItem(ExchangeService service)
			: base(service)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.PostItem" /> class.
		/// </summary>
		/// <param name="parentAttachment">The parent attachment.</param>
		// Token: 0x060013D9 RID: 5081 RVA: 0x000369DC File Offset: 0x000359DC
		internal PostItem(ItemAttachment parentAttachment)
			: base(parentAttachment)
		{
		}

		/// <summary>
		/// Binds to an existing post item and loads the specified set of properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the post item.</param>
		/// <param name="id">The Id of the post item to bind to.</param>
		/// <param name="propertySet">The set of properties to load.</param>
		/// <returns>An PostItem instance representing the post item corresponding to the specified Id.</returns>
		// Token: 0x060013DA RID: 5082 RVA: 0x000369E5 File Offset: 0x000359E5
		public new static PostItem Bind(ExchangeService service, ItemId id, PropertySet propertySet)
		{
			return service.BindToItem<PostItem>(id, propertySet);
		}

		/// <summary>
		/// Binds to an existing post item and loads its first class properties.
		/// Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="service">The service to use to bind to the post item.</param>
		/// <param name="id">The Id of the post item to bind to.</param>
		/// <returns>An PostItem instance representing the post item corresponding to the specified Id.</returns>
		// Token: 0x060013DB RID: 5083 RVA: 0x000369EF File Offset: 0x000359EF
		public new static PostItem Bind(ExchangeService service, ItemId id)
		{
			return PostItem.Bind(service, id, PropertySet.FirstClassProperties);
		}

		/// <summary>
		/// Internal method to return the schema associated with this type of object.
		/// </summary>
		/// <returns>The schema associated with this type of object.</returns>
		// Token: 0x060013DC RID: 5084 RVA: 0x000369FD File Offset: 0x000359FD
		internal override ServiceObjectSchema GetSchema()
		{
			return PostItemSchema.Instance;
		}

		/// <summary>
		/// Gets the minimum required server version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this service object type is supported.</returns>
		// Token: 0x060013DD RID: 5085 RVA: 0x00036A04 File Offset: 0x00035A04
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}

		/// <summary>
		/// Creates a post reply to this post item.
		/// </summary>
		/// <returns>A PostReply that can be modified and saved.</returns>
		// Token: 0x060013DE RID: 5086 RVA: 0x00036A07 File Offset: 0x00035A07
		public PostReply CreatePostReply()
		{
			base.ThrowIfThisIsNew();
			return new PostReply(this);
		}

		/// <summary>
		/// Posts a reply to this post item. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="bodyPrefix">Body prefix.</param>
		// Token: 0x060013DF RID: 5087 RVA: 0x00036A18 File Offset: 0x00035A18
		public void PostReply(MessageBody bodyPrefix)
		{
			PostReply postReply = this.CreatePostReply();
			postReply.BodyPrefix = bodyPrefix;
			postReply.Save();
		}

		/// <summary>
		/// Creates a e-mail reply response to the post item.
		/// </summary>
		/// <param name="replyAll">Indicates whether the reply should go to everyone involved in the thread.</param>
		/// <returns>A ResponseMessage representing the e-mail reply response that can subsequently be modified and sent.</returns>
		// Token: 0x060013E0 RID: 5088 RVA: 0x00036A3A File Offset: 0x00035A3A
		public ResponseMessage CreateReply(bool replyAll)
		{
			base.ThrowIfThisIsNew();
			return new ResponseMessage(this, replyAll ? ResponseMessageType.ReplyAll : ResponseMessageType.Reply);
		}

		/// <summary>
		/// Replies to the post item. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="bodyPrefix">The prefix to prepend to the original body of the post item.</param>
		/// <param name="replyAll">Indicates whether the reply should be sent to everyone involved in the thread.</param>
		// Token: 0x060013E1 RID: 5089 RVA: 0x00036A50 File Offset: 0x00035A50
		public void Reply(MessageBody bodyPrefix, bool replyAll)
		{
			ResponseMessage responseMessage = this.CreateReply(replyAll);
			responseMessage.BodyPrefix = bodyPrefix;
			responseMessage.SendAndSaveCopy();
		}

		/// <summary>
		/// Creates a forward response to the post item.
		/// </summary>
		/// <returns>A ResponseMessage representing the forward response that can subsequently be modified and sent.</returns>
		// Token: 0x060013E2 RID: 5090 RVA: 0x00036A72 File Offset: 0x00035A72
		public ResponseMessage CreateForward()
		{
			base.ThrowIfThisIsNew();
			return new ResponseMessage(this, ResponseMessageType.Forward);
		}

		/// <summary>
		/// Forwards the post item. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="bodyPrefix">The prefix to prepend to the original body of the post item.</param>
		/// <param name="toRecipients">The recipients to forward the post item to.</param>
		// Token: 0x060013E3 RID: 5091 RVA: 0x00036A81 File Offset: 0x00035A81
		public void Forward(MessageBody bodyPrefix, params EmailAddress[] toRecipients)
		{
			this.Forward(bodyPrefix, (IEnumerable<EmailAddress>)toRecipients);
		}

		/// <summary>
		/// Forwards the post item. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="bodyPrefix">The prefix to prepend to the original body of the post item.</param>
		/// <param name="toRecipients">The recipients to forward the post item to.</param>
		// Token: 0x060013E4 RID: 5092 RVA: 0x00036A90 File Offset: 0x00035A90
		public void Forward(MessageBody bodyPrefix, IEnumerable<EmailAddress> toRecipients)
		{
			ResponseMessage responseMessage = this.CreateForward();
			responseMessage.BodyPrefix = bodyPrefix;
			responseMessage.ToRecipients.AddRange(toRecipients);
			responseMessage.SendAndSaveCopy();
		}

		/// <summary>
		/// Gets the conversation index of the post item.
		/// </summary>
		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x060013E5 RID: 5093 RVA: 0x00036ABD File Offset: 0x00035ABD
		public byte[] ConversationIndex
		{
			get
			{
				return (byte[])base.PropertyBag[EmailMessageSchema.ConversationIndex];
			}
		}

		/// <summary>
		/// Gets the conversation topic of the post item.
		/// </summary>
		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x060013E6 RID: 5094 RVA: 0x00036AD4 File Offset: 0x00035AD4
		public string ConversationTopic
		{
			get
			{
				return (string)base.PropertyBag[EmailMessageSchema.ConversationTopic];
			}
		}

		/// <summary>
		/// Gets or sets the "on behalf" poster of the post item.
		/// </summary>
		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x060013E7 RID: 5095 RVA: 0x00036AEB File Offset: 0x00035AEB
		// (set) Token: 0x060013E8 RID: 5096 RVA: 0x00036B02 File Offset: 0x00035B02
		public EmailAddress From
		{
			get
			{
				return (EmailAddress)base.PropertyBag[EmailMessageSchema.From];
			}
			set
			{
				base.PropertyBag[EmailMessageSchema.From] = value;
			}
		}

		/// <summary>
		/// Gets the Internet message Id of the post item.
		/// </summary>
		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x060013E9 RID: 5097 RVA: 0x00036B15 File Offset: 0x00035B15
		public string InternetMessageId
		{
			get
			{
				return (string)base.PropertyBag[EmailMessageSchema.InternetMessageId];
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether the post item is read.
		/// </summary>
		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x060013EA RID: 5098 RVA: 0x00036B2C File Offset: 0x00035B2C
		// (set) Token: 0x060013EB RID: 5099 RVA: 0x00036B43 File Offset: 0x00035B43
		public bool IsRead
		{
			get
			{
				return (bool)base.PropertyBag[EmailMessageSchema.IsRead];
			}
			set
			{
				base.PropertyBag[EmailMessageSchema.IsRead] = value;
			}
		}

		/// <summary>
		/// Gets the the date and time when the post item was posted.
		/// </summary>
		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x060013EC RID: 5100 RVA: 0x00036B5B File Offset: 0x00035B5B
		public DateTime PostedTime
		{
			get
			{
				return (DateTime)base.PropertyBag[PostItemSchema.PostedTime];
			}
		}

		/// <summary>
		/// Gets or sets the references of the post item.
		/// </summary>
		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x060013ED RID: 5101 RVA: 0x00036B72 File Offset: 0x00035B72
		// (set) Token: 0x060013EE RID: 5102 RVA: 0x00036B89 File Offset: 0x00035B89
		public string References
		{
			get
			{
				return (string)base.PropertyBag[EmailMessageSchema.References];
			}
			set
			{
				base.PropertyBag[EmailMessageSchema.References] = value;
			}
		}

		/// <summary>
		/// Gets or sets the sender (poster) of the post item.
		/// </summary>
		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x060013EF RID: 5103 RVA: 0x00036B9C File Offset: 0x00035B9C
		// (set) Token: 0x060013F0 RID: 5104 RVA: 0x00036BB3 File Offset: 0x00035BB3
		public EmailAddress Sender
		{
			get
			{
				return (EmailAddress)base.PropertyBag[EmailMessageSchema.Sender];
			}
			set
			{
				base.PropertyBag[EmailMessageSchema.Sender] = value;
			}
		}
	}
}
