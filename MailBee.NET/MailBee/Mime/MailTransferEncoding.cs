using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the available values for the properties specifying mail transfer encoding for text parts or attachments of the message.
	/// </summary>
	/// <remarks>The properties of this type are <see cref="P:MailBee.Mime.MailMessage.MailTransferEncodingPlain">MailMessage.MailTransferEncodingPlain</see>,
	/// <see cref="P:MailBee.Mime.MailMessage.MailTransferEncodingHtml">MailMessage.MailTransferEncodingHtml</see>, <see cref="P:MailBee.Mime.TextBodyPart.TransferEncoding">TextBodyPart.TransferEncoding</see>.
	/// To add attachments with mail-transfer-encoding specification, use the method like <see cref="M:MailBee.Mime.AttachmentCollection.Add(System.String,System.String,System.String,System.String,MailBee.Mime.HeaderCollection,MailBee.Mime.NewAttachmentOptions,MailBee.Mime.MailTransferEncoding)" />.
	/// </remarks>
	// Token: 0x0200053C RID: 1340
	public enum MailTransferEncoding
	{
		/// <summary>
		/// The text part is not encoded.
		/// </summary>
		// Token: 0x04001E5C RID: 7772
		None,
		/// <summary>
		/// The contents of the text part are not encoded 7-bit chars (ASCII) only.
		/// </summary>
		// Token: 0x04001E5D RID: 7773
		Raw7bit,
		/// <summary>
		/// The contents of the text part are not encoded 8-bit chars.
		/// </summary>
		// Token: 0x04001E5E RID: 7774
		Raw8bit,
		/// <summary>
		/// The contents of the text part are encoded with Quoted-Printable. The output is 7-bit,
		/// ASCII chars except '=' char are represented as itself, 8-bit chars and '=' char are represented as '=XX'.
		/// Recommended for texts which are mostly ASCII.
		/// </summary>
		// Token: 0x04001E5F RID: 7775
		QuotedPrintable,
		/// <summary>
		/// The contents of the text part are encoded with Base64. The output is 7-bit but not human readable. 3 chars are
		/// represented as 4 7-bit bytes. Recommended for binary data and non-ASCII texts.
		/// </summary>
		// Token: 0x04001E60 RID: 7776
		Base64,
		/// <summary>
		/// The contents of the text part are encoded with UUE. Like Base64, the ouput is 7-bit but not human readable.
		/// Not recommended for use but supported for compatibility.
		/// </summary>
		// Token: 0x04001E61 RID: 7777
		Uue
	}
}
