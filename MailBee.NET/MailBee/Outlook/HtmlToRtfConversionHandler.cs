using System;
using MailBee.Mime;

namespace MailBee.Outlook
{
	/// <summary>
	/// Defines the signature of a method supplied by the application in order to get RTF text from HTML body when making EML-to-MSG conversion.
	/// <seealso cref="T:MailBee.Outlook.HtmlToRtfConversionMethod" />
	/// </summary>
	/// <param name="sourceMsg">The <see cref="T:MailBee.Mime.MailMessage" /> object for which the converter is executed.</param>
	/// <param name="sourceHtml">The HTML text for conversion.</param>
	/// <returns>A string with RTF text.</returns>
	/// <remarks>
	/// <para>If you decided to use custom HTML-to-RTF conversion in your application (see <see cref="T:MailBee.Outlook.HtmlToRtfConversionMethod" /> topic for details),
	/// then your application must implement a method with <see cref="T:MailBee.Outlook.HtmlToRtfConversionHandler" /> signature which deals with <paramref name="sourceHtml" /> string,
	/// converts its contents into RTF and returns it to MailBee.
	/// You can also use <paramref name="sourceMsg" /> object if you need other information from the source .EML message. You can also modify that message
	/// (for instance, if your process of HTML-to-RTF conversion also implies changing the message like adding or removing attachments or whatever).
	/// All your changes will take effect on the resulting .MSG message.</para>
	/// <para>To let MailBee know which <see cref="T:MailBee.Outlook.HtmlToRtfConversionHandler" /> delegate to execute, use
	/// <see cref="P:MailBee.Outlook.MsgConvert.OnHtmlToRtfConversion" /> property.</para>
	/// <note>Using custom HTML-to-RTF conversion is an advanced topic which assumes you have a tool (such as third-party component)
	/// which can perform such a conversion with a very high quality (because MailBee already provides basic-level HTML-to-RTF
	/// conversion). Also, it assumes you actually need RTF body in .MSG message and HTML body is not enough for your case.
	/// Most Outlook versions can open .MSG with HTML (and no RTF) just fine.</note>
	/// </remarks>
	// Token: 0x02000587 RID: 1415
	// (Invoke) Token: 0x06002F55 RID: 12117
	public delegate string HtmlToRtfConversionHandler(MailMessage sourceMsg, string sourceHtml);
}
