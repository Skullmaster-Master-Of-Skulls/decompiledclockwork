using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the available flags affecting which items to extract from a TNEF container (winmail.dat). 
	/// </summary>
	/// <remarks>To extract data from MS-TNEF (winmail.dat) attachments, use <see cref="M:MailBee.Mime.Attachment.GetAttachmentsFromTnef(MailBee.Mime.TnefExtractionOptions)" /> method.</remarks>
	// Token: 0x0200052F RID: 1327
	[Flags]
	public enum TnefExtractionOptions
	{
		/// <summary>
		/// No additional options. If used with <see cref="M:MailBee.Mime.Attachment.GetAttachmentsFromTnef" />, empty collection
		/// will be returned.
		/// </summary>
		// Token: 0x04001E21 RID: 7713
		None = 0,
		/// <summary>
		/// Extract attachments from a TNEF container.
		/// </summary>
		// Token: 0x04001E22 RID: 7714
		ExtractAttachments = 1,
		/// <summary>
		/// Extract RTF body from a TNEF container. MailBee will add the RTF body as "richbody.rtf" file
		/// to the returned collection (if the RTF body exists in the TNEF). If combined with <see cref="F:MailBee.Mime.TnefExtractionOptions.ExtractAttachments" /> flag,
		/// "richbody.rtf" will be the last element of the returned collection. 
		/// </summary>
		// Token: 0x04001E23 RID: 7715
		ExtractRtfBody = 2
	}
}
