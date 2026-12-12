using System;

namespace MailBee.Pdf
{
	/// <summary>
	/// Defines the available values for
	/// <see cref="P:MailBee.Pdf.HtmlToPdf.SourceType">HtmlToPdf.SourceType</see>
	/// property to specify the type of source data for conversion to PDF document.
	/// </summary>
	/// <remarks>
	/// <para>Internally, the component always takes XML on input in order to produce PDF content. This XML is much
	/// like XHTML with &lt;xml&gt; element and some restrictions like the necessity to encode styles and javascript in CDATA blocks.
	/// MailBee automatically does all the required conversion of any HTML into this XHTML-over-XML format. However, your application
	/// can provide this XHTML-over-XML on input to avoid such conversion in MailBee. In this case, use <see cref="F:MailBee.Pdf.PdfSourceType.Xhtml" /> value for
	/// <see cref="P:MailBee.Pdf.HtmlToPdf.SourceType" /> property.</para>
	/// <para>This can be useful in case if you want to use <see cref="P:MailBee.Pdf.HtmlToPdf.OnConvertXmlNodeToPdf" /> delegate to precisely control
	/// how some nodes of the input data are converted from XML to PDF. In this case, providing HTML input may not be sufficient as
	/// you may not know which nodes will exist in the document after HTML-to-XML conversion. Providing the input which can be consumed
	/// by the PDF producer without any additional conversion of HTML into XML solves this problem - <see cref="P:MailBee.Pdf.HtmlToPdf.OnConvertXmlNodeToPdf" /> delegate will fire
	/// on the same nodes your document contains.</para>
	/// </remarks>
	/// <example>
	/// This C# code shows the logic of HTML-to-XML conversion. To use <c>HtmlDocument</c>, you must import <b>HtmlAgilityPack</b> namespace and reference its .DLL
	/// (shipped with the component). You can use this snippet to prepare your data or get the idea which data MailBee expects when
	/// <see cref="P:MailBee.Pdf.HtmlToPdf.SourceType" /> is <see cref="F:MailBee.Pdf.PdfSourceType.Xhtml" />.
	/// <code lang="C#">
	/// HtmlDocument html = new HtmlDocument();
	/// html.OptionSupportOptionalEndTags = true;
	/// html.LoadHtml(source);
	/// html.OptionOutputAsXml = true;
	///
	/// StringWriter sw = new StringWriter();
	/// html.Save(sw);
	///
	/// xml = sw.ToString();
	/// </code>
	/// In case if the input is plain-text, text-to-XML transformation is as follows:
	/// <code lang="C#">
	/// StringBuilder sb = new StringBuilder("&lt;?xml version=\"1.0\" encoding=\"utf-8\"?&gt;&lt;span&gt;&lt;html&gt;&lt;body&gt;&lt;pre&gt;");
	/// sb.Append(HttpUtility.HtmlEncode(source));
	/// sb.Append("&lt;/pre&gt;&lt;/body&gt;&lt;/html&gt;&lt;/span&gt;");
	/// xml = sb.ToString();
	/// </code>
	/// </example>
	// Token: 0x02000013 RID: 19
	public enum PdfSourceType
	{
		/// <summary>
		/// Use HTML as input data source. HtmlAgilityPack will be used to make the input XHTML-compliant XML.
		/// </summary>
		// Token: 0x04000061 RID: 97
		Html,
		/// <summary>
		/// Use XHTML wrapped in XML (XMLized XHTML) as input data source. HtmlAgilityPack won't be used as the input is already expected to be XML-compliant XHTML.
		/// </summary>
		// Token: 0x04000062 RID: 98
		Xhtml,
		/// <summary>
		/// Use plain text as input data source. Will wrap plain-text into XMLized XHTML as shown in the second example above.
		/// </summary>
		// Token: 0x04000063 RID: 99
		Text
	}
}
