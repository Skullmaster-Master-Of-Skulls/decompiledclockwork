using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the available flags for importing the body of the mail message from a file or URI via
	/// <see cref="M:MailBee.Mime.MailMessage.LoadBodyText(System.String,MailBee.Mime.MessageBodyType,System.Text.Encoding,MailBee.Mime.ImportBodyOptions)" /> method.
	/// <seealso cref="M:MailBee.Mime.MailMessage.LoadBodyText(System.String,MailBee.Mime.MessageBodyType,System.Text.Encoding,MailBee.Mime.ImportBodyOptions)" />
	/// </summary>
	/// <remarks>
	/// URI is a synonym of an URL.
	/// </remarks>
	// Token: 0x02000545 RID: 1349
	[Flags]
	public enum ImportBodyOptions
	{
		/// <summary>
		/// Simply overwrite the existing message body with the imported data.
		/// </summary>
		// Token: 0x04001E8F RID: 7823
		None = 0,
		/// <summary>
		/// The imported body will be appended to the existing message body.
		/// </summary>
		// Token: 0x04001E90 RID: 7824
		Append = 1,
		/// <summary>
		/// The <i>path</i> parameter of <see cref="M:MailBee.Mime.MailMessage.LoadBodyText(System.String,MailBee.Mime.MessageBodyType,System.Text.Encoding,MailBee.Mime.ImportBodyOptions)" /> method is URI rather than disk file path.
		/// If this option is not set, absolute or relative path on disk is assumed.
		/// </summary>
		// Token: 0x04001E91 RID: 7825
		PathIsUri = 2,
		/// <summary>
		/// The files related to the imported message body (inline pictures, etc) will also be imported
		/// (they will appear as inline attachments, having <see cref="P:MailBee.Mime.Attachment.IsInline" /> set to <b>true</b>).
		/// </summary>
		// Token: 0x04001E92 RID: 7826
		ImportRelatedFiles = 4,
		/// <summary>
		/// The files which are referenced in the imported message body via URIs will be downloaded from their
		/// web locations and attached to the message. If this flag is not set, only local files will be imported
		/// while URI references will be left as-is.
		/// </summary>
		// Token: 0x04001E93 RID: 7827
		ImportRelatedFilesFromUris = 8,
		/// <summary>
		/// If <i>sourceEncoding</i> parameter of <see cref="M:MailBee.Mime.MailMessage.LoadBodyText(System.String,MailBee.Mime.MessageBodyType,System.Text.Encoding,MailBee.Mime.ImportBodyOptions)" />
		/// method is set, use it only if charset information is not available in META tag of the HTML data being imported.
		/// Has no effect for plain-text data or when <i>sourceEncoding</i> is a null reference (<b>Nothing</b> in Visual Basic).
		/// </summary>
		// Token: 0x04001E94 RID: 7828
		PreferCharsetFromMetaTag = 16
	}
}
