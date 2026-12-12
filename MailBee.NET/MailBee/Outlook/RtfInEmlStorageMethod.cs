using System;

namespace MailBee.Outlook
{
	/// <summary>
	/// Defines supported methods of placing RTF body of the source .MSG message into resulting .EML message.
	/// </summary>
	// Token: 0x02000586 RID: 1414
	public enum RtfInEmlStorageMethod
	{
		/// <summary>
		/// RTF body will not be added into the produced .EML message. The .EML message will have only plain-text part
		/// unless the source .MSG message explicitly included HTML part.
		/// </summary>
		// Token: 0x04002009 RID: 8201
		None,
		/// <summary>
		/// RTF body will be added as "richbody.rtf" attachment of the resulting .EML message.
		/// </summary>
		// Token: 0x0400200A RID: 8202
		AsAttachment,
		/// <summary>
		/// RTF body will be added as a text part of content-type "text/rtf" of the resulting .EML message.
		/// </summary>
		// Token: 0x0400200B RID: 8203
		AsBodyPart
	}
}
