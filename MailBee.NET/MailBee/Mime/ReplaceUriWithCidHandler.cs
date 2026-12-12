using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the signature of a method supplied by the application in order to decide whether a particular URI in the HTML
	/// being imported must be replaced with a CID and the corresponding resource be attached to the message.
	/// <seealso cref="M:MailBee.Mime.MailMessage.LoadBodyText(System.String,MailBee.Mime.MessageBodyType,System.Text.Encoding,MailBee.Mime.ImportBodyOptions)" />
	/// <seealso cref="M:MailBee.Mime.MailMessage.ImportRelatedFiles(MailBee.Mime.ImportRelatedFilesOptions)" />
	/// </summary>
	/// <param name="uri">The URL of the resource referenced in the HTML being imported.</param>
	/// <returns>Must return <b>true</b> in order to replace this URL with the auto-generated CID and attach
	/// the correponding resource to the message.</returns>
	/// <remarks>
	/// <para>The purpose of this delegate is to let the application precisely control which links to the related resources must be left
	/// as-is in the HTML being imported (such as when using <see cref="M:MailBee.Mime.MailMessage.LoadBodyText(System.String,MailBee.Mime.MessageBodyType,System.Text.Encoding,MailBee.Mime.ImportBodyOptions)" /> or
	/// <see cref="M:MailBee.Mime.MailMessage.ImportRelatedFiles(MailBee.Mime.ImportRelatedFilesOptions)" /> methods). By default, all such resources are imported and attached to the message.</para>
	/// <para>To set this delegate, use <see cref="P:MailBee.Mime.MessageBuilderConfig.OnReplaceUriWithCid" /> property.</para>
	/// </remarks>
	// Token: 0x02000560 RID: 1376
	// (Invoke) Token: 0x06002D44 RID: 11588
	public delegate bool ReplaceUriWithCidHandler(string uri);
}
