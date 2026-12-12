using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the available categories of MIME parts.
	/// <seealso cref="T:MailBee.Mime.MimePart" />
	/// </summary>
	/// <remarks>
	/// To determine the category of the given MIME part, use <see cref="P:MailBee.Mime.MimePart.PartType" /> property.
	/// </remarks>
	// Token: 0x0200053F RID: 1343
	public enum MimePartType
	{
		/// <summary>
		/// The MIME part format is non-standard.
		/// </summary>
		// Token: 0x04001E71 RID: 7793
		Other,
		/// <summary>
		/// The MIME part contains plain text (<see cref="P:MailBee.Mime.MimePart.ContentType" /> is <i>text/plain</i> value).
		/// </summary>
		// Token: 0x04001E72 RID: 7794
		PlainText,
		/// <summary>
		/// The MIME part contains HTML (<see cref="P:MailBee.Mime.MimePart.ContentType" /> is <i>text/html</i> value).
		/// </summary>
		// Token: 0x04001E73 RID: 7795
		Html,
		/// <summary>
		/// The MIME part contains text in rich-text format (<see cref="P:MailBee.Mime.MimePart.ContentType" /> is <i>text/rtf</i> or <i>text/richtext</i> value).
		/// </summary>
		// Token: 0x04001E74 RID: 7796
		RichText,
		/// <summary>
		/// The MIME part contains XML data (<see cref="P:MailBee.Mime.MimePart.ContentType" /> is <i>text/xml</i> value).
		/// </summary>
		// Token: 0x04001E75 RID: 7797
		Xml,
		/// <summary>
		/// The MIME part contains encapsulated e-mail message (<see cref="P:MailBee.Mime.MimePart.ContentType" /> is <i>message/rfc822</i> value).
		/// </summary>
		// Token: 0x04001E76 RID: 7798
		Rfc822Message,
		/// <summary>
		/// The MIME part represents an image (<see cref="P:MailBee.Mime.MimePart.ContentType" /> is <i>image/*</i> value, e.g.
		/// <i>image/jpeg</i>, <i>image/gif</i>, etc).
		/// </summary>
		// Token: 0x04001E77 RID: 7799
		Image,
		/// <summary>
		/// The MIME part contains nested MIME parts
		/// (<see cref="P:MailBee.Mime.MimePart.ContentType" /> is <i>multipart/*</i> value, e.g.
		/// <i>multipart/mixed</i>, <i>multipart/related</i>, etc).
		/// </summary>
		// Token: 0x04001E78 RID: 7800
		Multipart
	}
}
