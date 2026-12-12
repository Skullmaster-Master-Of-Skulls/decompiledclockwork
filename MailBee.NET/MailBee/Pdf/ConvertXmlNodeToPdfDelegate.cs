using System;
using System.Xml;
using iTextSharp.text;

namespace MailBee.Pdf
{
	/// <summary>
	/// Defines the delegate for fine-tuning of HTML to PDF conversion.
	/// </summary>
	/// <param name="xmlNode">An <see cref="T:System.Xml.XmlNode" /> object for the current document node.</param>
	/// <param name="pdfChunk">An <b>iTextSharp.text.IElement</b> object for the current document node,
	/// processed by Html to Pdf converter</param>
	/// <returns>An <b>iTextSharp.text.IElement</b> object with processed part of .pdf document</returns>
	/// <remarks>
	/// <para>You can use it if you want to add processing of CSS or change default behaviour of the converter.</para>
	/// <para>To set this delegate, use <see cref="P:MailBee.Pdf.HtmlToPdf.OnConvertXmlNodeToPdf" /> property.</para>
	/// </remarks>
	// Token: 0x02000015 RID: 21
	// (Invoke) Token: 0x060000DA RID: 218
	[CLSCompliant(false)]
	public delegate IElement ConvertXmlNodeToPdfDelegate(XmlNode xmlNode, IElement pdfChunk);
}
