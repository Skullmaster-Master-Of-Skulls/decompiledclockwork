using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the available types of the mail message body being loaded with <see cref="M:MailBee.Mime.MailMessage.LoadBodyText(System.String,MailBee.Mime.MessageBodyType)" /> method.
	/// <seealso cref="T:MailBee.Mime.MailMessage" />
	/// </summary>
	// Token: 0x02000543 RID: 1347
	public enum MessageBodyType
	{
		/// <summary>
		/// Plain-text body.
		/// </summary>
		// Token: 0x04001E89 RID: 7817
		Plain,
		/// <summary>
		/// HTML body.
		/// </summary>
		// Token: 0x04001E8A RID: 7818
		Html
	}
}
