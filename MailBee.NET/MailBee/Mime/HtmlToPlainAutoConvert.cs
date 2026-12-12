using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the available modes which specify when HTML body of a message should automatically be converted into plain text during parsing of this message.
	/// <seealso cref="P:MailBee.Mime.MailMessage.Parser" />
	/// <seealso cref="P:MailBee.Mime.MessageParserConfig.HtmlToPlainMode" />
	/// <seealso cref="P:MailBee.Mime.MessageParserConfig.HtmlToPlainOptions" />
	/// </summary>
	/// <remarks>
	/// You can set any of these mode via <see cref="P:MailBee.Mime.MessageParserConfig.HtmlToPlainMode">MailMessage.Parser.HtmlToPlainMode</see> property.
	/// </remarks>
	// Token: 0x02000537 RID: 1335
	public enum HtmlToPlainAutoConvert
	{
		/// <summary>
		/// Convert when the message does not have a plain text body.
		/// </summary>
		// Token: 0x04001E44 RID: 7748
		IfNoPlain,
		/// <summary>
		/// Convert when the message has an HTML body (if the plain text body exists as well, it will be overwritten).
		/// </summary>
		// Token: 0x04001E45 RID: 7749
		IfHtml,
		/// <summary>
		/// HTML body of the message will never be automatically converted into plain text during parsing of this message.
		/// </summary>
		// Token: 0x04001E46 RID: 7750
		Never
	}
}
