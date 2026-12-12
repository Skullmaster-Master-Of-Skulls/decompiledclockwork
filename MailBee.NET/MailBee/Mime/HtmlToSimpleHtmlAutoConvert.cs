using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the available modes which specify if HTML body of a message should be converted into simple HTML.
	/// <seealso cref="P:MailBee.Mime.MailMessage.Parser" />
	/// <seealso cref="P:MailBee.Mime.MessageParserConfig.HtmlToSimpleHtmlMode" />
	/// <seealso cref="P:MailBee.Mime.MessageParserConfig.HtmlToSimpleHtmlOptions" />
	/// </summary>
	/// <remarks>
	/// <para>
	/// Simple HTML is a plain text representation intended for displaying in HTML container (such
	/// as browser) where line terminators are replaced with &lt;br&gt; tags, URIs are high-lighted
	/// using &lt;a href="<i>URI</i>"&gt; tags, etc.
	/// </para>
	/// <para>
	/// For instance, Outlook Express displays simple HTML version of plain text body for those messages which do
	/// not have their original HTML body. In other words, simple HTML is an HTML converted into plain-text and then back to HTML.
	/// </para>
	/// <para>The developer may consider to render HTML documents into simple HTML format for security reasons (because all potentially
	/// dangerous content will be removed from the document).</para>
	/// The developer can set this mode via <see cref="P:MailBee.Mime.MessageParserConfig.HtmlToSimpleHtmlMode">MailMessage.Parser.HtmlToSimpleHtmlMode</see> property.
	/// <note>URI is a synonym of an URL.</note>
	/// </remarks>
	/// <example>
	/// The example is available in <see cref="P:MailBee.Mime.MessageParserConfig.HtmlToSimpleHtmlMode">MailMessage.Parser.HtmlToSimpleHtmlMode</see> property documentation.
	/// </example>
	// Token: 0x02000535 RID: 1333
	public enum HtmlToSimpleHtmlAutoConvert
	{
		/// <summary>
		/// If the HTML message body exists, it will automatically be converted into simple HTML.
		/// The previous HTML body of the message will be overwritten.
		/// </summary>
		// Token: 0x04001E3B RID: 7739
		IfHtml,
		/// <summary>
		/// The HTML message body will never be automatically converted into simple HTML.
		/// </summary>
		// Token: 0x04001E3C RID: 7740
		Never
	}
}
