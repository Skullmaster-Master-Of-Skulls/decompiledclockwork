using System;

namespace MailBee.EwsMail
{
	/// <summary>
	/// Defines message elements available for download using <see cref="M:MailBee.EwsMail.Ews.DownloadItem(Microsoft.Exchange.WebServices.Data.ItemId,MailBee.EwsMail.EwsItemParts)" /> or <see cref="M:MailBee.EwsMail.Ews.DownloadItems(Microsoft.Exchange.WebServices.Data.FolderId,Microsoft.Exchange.WebServices.Data.ItemView,System.Boolean,MailBee.EwsMail.EwsItemParts)" /> methods.
	/// </summary>
	/// <remarks>
	/// <para>These values control to which extent <see cref="T:MailBee.EwsMail.EwsItem" /> objects returned by <see cref="M:MailBee.EwsMail.Ews.DownloadItem(Microsoft.Exchange.WebServices.Data.ItemId,MailBee.EwsMail.EwsItemParts)" /> or <see cref="M:MailBee.EwsMail.Ews.DownloadItems(Microsoft.Exchange.WebServices.Data.FolderId,Microsoft.Exchange.WebServices.Data.ItemView,System.Boolean,MailBee.EwsMail.EwsItemParts)" /> methods
	/// will be set. For instance, to have <see cref="P:MailBee.EwsMail.EwsItem.MailBeeMessage" /> set, you need to specify <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageRawData" /> or <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageFull" /> flag when calling these methods.</para>
	/// <para>Item ID is always loaded.</para>
	/// <para>You can combine multiple values to request multiple properties at once.</para>
	/// </remarks>
	// Token: 0x02000521 RID: 1313
	[Flags]
	public enum EwsItemParts
	{
		/// <summary>
		/// Only item ID is requested. This is the fastest option.
		/// </summary>
		// Token: 0x04001DCF RID: 7631
		IdOnly = 0,
		/// <summary>
		/// <see cref="T:Microsoft.Exchange.WebServices.Data.BasePropertySet" />'s <b>FirstClassProperties</b> are requested. For e-mail messages, includes ID, From, Subject, Read/Unread status.
		/// </summary>
		// Token: 0x04001DD0 RID: 7632
		GenericItem = 1,
		/// <summary>
		/// To, CC, BCC, Reply-To.
		/// </summary>
		// Token: 0x04001DD1 RID: 7633
		MailMessageRecipients = 2,
		/// <summary>
		/// Mail message body and, if MS Exchange version is 2013 or higher, also plain-text version of the body.
		/// </summary>
		// Token: 0x04001DD2 RID: 7634
		MailMessageBody = 4,
		/// <summary>
		/// The attachments to the message.
		/// </summary>
		// Token: 0x04001DD3 RID: 7635
		MailMessageAttachments = 8,
		/// <summary>
		/// The complete MIME source of the message. MailBee uses it to construct <see cref="T:MailBee.Mime.MailMessage" /> objects.
		/// </summary>
		// Token: 0x04001DD4 RID: 7636
		MailMessageRawData = 16,
		/// <summary>
		/// Combines <see cref="F:MailBee.EwsMail.EwsItemParts.GenericItem" />, <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageRecipients" />, <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageBody" />, <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageAttachments" />, <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageRawData" />.
		/// </summary>
		// Token: 0x04001DD5 RID: 7637
		MailMessageFull = 31
	}
}
