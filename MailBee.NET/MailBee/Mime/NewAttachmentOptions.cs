using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the available flags affecting how a new <see cref="T:MailBee.Mime.Attachment" /> object will be created by 
	/// <see cref="M:MailBee.Mime.AttachmentCollection.Add(System.String,System.String,System.String,System.String,MailBee.Mime.HeaderCollection,MailBee.Mime.NewAttachmentOptions,MailBee.Mime.MailTransferEncoding)" />
	/// method and its overloads which accept <i>options</i> parameter.
	/// </summary>
	// Token: 0x02000530 RID: 1328
	[Flags]
	public enum NewAttachmentOptions
	{
		/// <summary>
		/// No additional options.
		/// </summary>
		// Token: 0x04001E25 RID: 7717
		None = 0,
		/// <summary>
		/// If the attachment with such name already exists in collection, it will be replaced with the newly created one.
		/// Otherwise, the newly created attachment will be appended to collection.
		/// </summary>
		// Token: 0x04001E26 RID: 7718
		ReplaceIfExists = 1,
		/// <summary>
		/// Forcibly add the attachment as inline object. This causes MailBee to insert "Content-Disposition: inline" instead of "Content-Disposition: attachment" in the header section.
		/// </summary>
		// Token: 0x04001E27 RID: 7719
		Inline = 2,
		/// <summary>
		/// Add only custom headers (specified by <i>customHeaders</i> parameter of
		/// <see cref="M:MailBee.Mime.AttachmentCollection.Add(System.String,System.String,System.String,System.String,MailBee.Mime.HeaderCollection,MailBee.Mime.NewAttachmentOptions,MailBee.Mime.MailTransferEncoding)" />)
		/// method) and do not produce any default headers.
		/// </summary>
		// Token: 0x04001E28 RID: 7720
		NoDefaultHeaders = 4,
		/// <summary>
		/// The path to the attachment is a URI (URL) rather than filesystem path. Example is <i>http://www.domain.com/picture.gif</i>.
		/// If this flag is not set, filesystem path will be assumed (e.g. <i>C:\Inetpub\wwwroot\picture.gif</i>).
		/// This flag has no effect for those overloads of <see cref="M:MailBee.Mime.AttachmentCollection.Add(System.String,System.String,System.String,System.String,MailBee.Mime.HeaderCollection,MailBee.Mime.NewAttachmentOptions,MailBee.Mime.MailTransferEncoding)" />
		/// method which add the attachment from memory rather than from a file.
		/// </summary>
		// Token: 0x04001E29 RID: 7721
		PathIsUri = 8,
		/// <summary>
		/// If <see cref="F:MailBee.Mime.NewAttachmentOptions.Inline" /> flag is set, <see cref="F:MailBee.Mime.NewAttachmentOptions.NoContentDispositionForInline" /> flag will cause the header section not contain Content-Disposition header at all.
		/// Because "inline" is the default value of Content-Disposition parameter in MIME, it's usually safe to omit it completely for inline attachments. Note that not including
		/// Content-Disposition header will also cause its "filename" parameter not being set.
		/// </summary>
		// Token: 0x04001E2A RID: 7722
		NoContentDispositionForInline = 16
	}
}
