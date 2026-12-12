using System;

namespace MailBee.Outlook
{
	/// <summary>
	/// Defines supported methods of HTML-to-RTF transformation to be performed during EML-to-MSG conversion.
	/// <seealso cref="T:MailBee.Outlook.HtmlToRtfConversionHandler" />
	/// </summary>
	/// <remarks>
	/// <para>.MSG files may have up to 3 alternative versions of the text body: plain-text, HTML, RTF (Rich-Text-format).
	/// By default, RTF body is displayed if present. However, .EML messages do not have RTF body. If, for some reason, you need
	/// to generate .MSG file with RTF body (HTML in .MSG is not enough for your purpose), the conversion between HTML and RTF must be performed. Such conversion is very complex because
	/// HTML and RTF formats are very different and both have very sophisticated formatting mechanisms, so it's not practically possible to match
	/// all the features of one format with another. MailBee provides only basic level of such conversions. If you, however, have a tool
	/// which is capable of making a better HTML-to-RTF conversion, you can use it with MailBee.</para>
	/// <para>You can specify any of the values defined by <see cref="T:MailBee.Outlook.HtmlToRtfConversionMethod" /> type through <see cref="P:MailBee.Outlook.MsgConvert.HtmlToRtfMethod" /> property.</para>
	/// <para><see cref="P:MailBee.Outlook.MsgConvert.OnHtmlToRtfConversion" /> property allows you to specify the handler for performing custom HTML-to-RTF conversions.</para>
	/// </remarks>
	// Token: 0x02000585 RID: 1413
	public enum HtmlToRtfConversionMethod
	{
		/// <summary>
		/// Do not use HTML-to-RTF conversion. The resulting .MSG will not contain Rich-Text-Format part. Outlook will show HTML part (if available) or plain-text part.
		/// </summary>
		// Token: 0x04002005 RID: 8197
		None,
		/// <summary>
		/// Internal converter is used for HTML-to-RTF conversion. It provides only basic level of transformation so most advanced HTML formatting
		/// may be lost in the resulting RTF. Not supported in .NET Core and UWP.
		/// </summary>
		// Token: 0x04002006 RID: 8198
		Internal,
		/// <summary>
		/// Use the application-supplied <see cref="P:MailBee.Outlook.MsgConvert.OnHtmlToRtfConversion" /> callback function to perform HTML-to-RTF conversion. You can also use this method
		/// when you need to create RTF body even for .EML which does not have HTML body part. The callback will be called for any
		/// .EML source, regardless if it actually has HTML part or not.
		/// </summary>
		// Token: 0x04002007 RID: 8199
		UseDelegate
	}
}
