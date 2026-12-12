using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines a set of flags which specify message elements to be cleared by <see cref="M:MailBee.Mime.MailMessage.Clear(MailBee.Mime.MessageElements)">MailMessage.Clear</see> method call.
	/// <seealso cref="M:MailBee.Mime.MailMessage.Clear(MailBee.Mime.MessageElements)" />
	/// </summary>
	// Token: 0x0200053E RID: 1342
	[Flags]
	public enum MessageElements
	{
		/// <summary>
		/// No elements to remove.
		/// </summary>
		// Token: 0x04001E6A RID: 7786
		None = 0,
		/// <summary>
		/// Remove all message recipients specified in <see cref="P:MailBee.Mime.MailMessage.To" />, 
		/// <see cref="P:MailBee.Mime.MailMessage.Cc" />, and <see cref="P:MailBee.Mime.MailMessage.Bcc" /> fields.
		/// </summary>
		// Token: 0x04001E6B RID: 7787
		Recipients = 1,
		/// <summary>
		/// Remove all items from <see cref="P:MailBee.Mime.MailMessage.Attachments" /> collection.
		/// </summary>
		// Token: 0x04001E6C RID: 7788
		Attachments = 2,
		/// <summary>
		/// Remove all non-standard headers from the message.
		/// </summary>
		// Token: 0x04001E6D RID: 7789
		CustomHeaders = 4,
		/// <summary>
		/// Remove all <i>Received</i> and <i>Return-Path</i> headers from the message. 
		/// </summary>
		// Token: 0x04001E6E RID: 7790
		RouteHeaders = 8,
		/// <summary>
		/// Clear the raw body presentation of the message (in MIME format). This can save memory when dealing with very large e-mails.
		/// See <see cref="M:MailBee.Mime.MailMessage.Clear(MailBee.Mime.MessageElements)" /> topic for details.
		/// </summary>
		// Token: 0x04001E6F RID: 7791
		RawBody = 16
	}
}
