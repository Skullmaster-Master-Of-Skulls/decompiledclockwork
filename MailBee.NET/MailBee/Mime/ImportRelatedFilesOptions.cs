using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the available flags which affect how files related to the HTML body of the mail message
	/// are attached to the message by <see cref="M:MailBee.Mime.MailMessage.ImportRelatedFiles(MailBee.Mime.ImportRelatedFilesOptions)" /> method.
	/// <seealso cref="M:MailBee.Mime.MailMessage.ImportRelatedFiles(MailBee.Mime.ImportRelatedFilesOptions)" />
	/// </summary>
	/// <remarks>
	/// URI is a synonym of an URL.
	/// </remarks>
	// Token: 0x02000544 RID: 1348
	[Flags]
	public enum ImportRelatedFilesOptions
	{
		/// <summary>
		/// No additional options.
		/// </summary>
		// Token: 0x04001E8C RID: 7820
		None = 0,
		/// <summary>
		/// The files which are referenced in the HTML message body via URIs will be downloaded from their
		/// web locations and attached to the message. If this flag is not set, only local files will be imported
		/// while URI references will be left as-is.
		/// </summary>
		// Token: 0x04001E8D RID: 7821
		ImportFromUris = 1
	}
}
