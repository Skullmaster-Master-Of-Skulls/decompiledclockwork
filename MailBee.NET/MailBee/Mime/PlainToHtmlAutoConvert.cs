using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines modes which specify the condition which triggers automatic conversion of the plain-text body
	/// into HTML during parsing the message.
	/// <seealso cref="P:MailBee.Mime.MailMessage.Parser" />
	/// </summary>
	/// <remarks>You can set any of these modes via <see cref="P:MailBee.Mime.MessageParserConfig.PlainToHtmlMode">MailMessage.Parser.PlainToHtmlMode</see> property.</remarks>
	// Token: 0x02000531 RID: 1329
	public enum PlainToHtmlAutoConvert
	{
		/// <summary>
		/// When the message does not have an HTML body.
		/// </summary>
		// Token: 0x04001E2C RID: 7724
		IfNoHtml,
		/// <summary>
		/// When the message does have the plain-text body (if there is the HTML body as well, it will be overwritten).
		/// </summary>
		// Token: 0x04001E2D RID: 7725
		IfPlain,
		/// <summary>
		/// The plain-text body will not be automatically converted into HTML.
		/// </summary>
		// Token: 0x04001E2E RID: 7726
		Never
	}
}
