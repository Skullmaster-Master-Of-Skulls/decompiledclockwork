using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the available options which affect how message headers are encoded with
	/// mail transfer encodings such as Base64 or Quoted-Printable.
	/// <seealso cref="M:MailBee.Mime.MailMessage.EncodeAllHeaders(System.Text.Encoding,MailBee.Mime.HeaderEncodingOptions)" />
	/// </summary>
	/// <remarks>
	/// <para>The MIME standard requires message headers containing extended (non-ASCII) characters
	/// be encoded using Base64 or Quoted-Printable mail transfer encodings.</para>
	/// <para><see cref="M:MailBee.Mime.MailMessage.EncodeAllHeaders(System.Text.Encoding,MailBee.Mime.HeaderEncodingOptions)" /> method can be used to encode the message headers automatically.</para>
	/// <para>To encode individual headers, use <see cref="M:MailBee.Mime.MailMessage.GetEncodedHeaderValue(System.String,System.String,System.Text.Encoding,MailBee.Mime.HeaderEncodingOptions)" /> method.</para>
	/// </remarks>
	// Token: 0x02000540 RID: 1344
	[Flags]
	public enum HeaderEncodingOptions
	{
		/// <summary>
		/// Use default Quoted-Printable encoding when required.
		/// </summary>
		// Token: 0x04001E7A RID: 7802
		None = 0,
		/// <summary>
		/// Force headers encoding even if there are no extended characters in the header.
		/// </summary>
		// Token: 0x04001E7B RID: 7803
		ForceEncoding = 1,
		/// <summary>
		/// Use Base64 instead of Quoted-Printable encoding. Base64 encoding is more efficient than Quoted-Printable when header
		/// values mainly consist of extended characters. Quoted-Printable is preferred if header values mostly contain standard ASCII characters.
		/// </summary>
		// Token: 0x04001E7C RID: 7804
		Base64 = 2,
		/// <summary>
		/// Headers of message attachments should NOT be encoded (even if the <see cref="F:MailBee.Mime.HeaderEncodingOptions.ForceEncoding" /> flag is set).
		/// Useful if the mail reader program used by the message recipients can not properly handle encoded filenames.
		/// </summary>
		// Token: 0x04001E7D RID: 7805
		IgnoreAttachments = 4
	}
}
