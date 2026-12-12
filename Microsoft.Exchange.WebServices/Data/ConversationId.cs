using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the Id of a Conversation.
	/// </summary>
	// Token: 0x0200006F RID: 111
	public class ConversationId : ServiceId
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ConversationId" /> class.
		/// </summary>
		// Token: 0x06000514 RID: 1300 RVA: 0x0001213A File Offset: 0x0001113A
		internal ConversationId()
		{
		}

		/// <summary>
		/// Defines an implicit conversion between string and ConversationId.
		/// </summary>
		/// <param name="uniqueId">The unique Id to convert to ConversationId.</param>
		/// <returns>A ConversationId initialized with the specified unique Id.</returns>
		// Token: 0x06000515 RID: 1301 RVA: 0x00012142 File Offset: 0x00011142
		public static implicit operator ConversationId(string uniqueId)
		{
			return new ConversationId(uniqueId);
		}

		/// <summary>
		/// Defines an implicit conversion between ConversationId and String.
		/// </summary>
		/// <param name="conversationId">The conversationId to String.</param>
		/// <returns>A ConversationId initialized with the specified unique Id.</returns>
		// Token: 0x06000516 RID: 1302 RVA: 0x0001214A File Offset: 0x0001114A
		public static implicit operator string(ConversationId conversationId)
		{
			if (conversationId == null)
			{
				throw new ArgumentNullException("conversationId");
			}
			if (string.IsNullOrEmpty(conversationId.UniqueId))
			{
				return string.Empty;
			}
			return conversationId.UniqueId;
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000517 RID: 1303 RVA: 0x00012173 File Offset: 0x00011173
		internal override string GetXmlElementName()
		{
			return "ConversationId";
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0001217A File Offset: 0x0001117A
		internal override string GetJsonTypeName()
		{
			return "ItemId";
		}

		/// <summary>
		/// Initializes a new instance of ConversationId.
		/// </summary>
		/// <param name="uniqueId">The unique Id used to initialize the <see cref="T:Microsoft.Exchange.WebServices.Data.ConversationId" />.</param>
		// Token: 0x06000519 RID: 1305 RVA: 0x00012181 File Offset: 0x00011181
		public ConversationId(string uniqueId)
			: base(uniqueId)
		{
		}

		/// <summary>
		/// Gets a string representation of the Conversation Id.
		/// </summary>
		/// <returns>The string representation of the conversation id.</returns>
		// Token: 0x0600051A RID: 1306 RVA: 0x0001218A File Offset: 0x0001118A
		public override string ToString()
		{
			return base.UniqueId;
		}
	}
}
