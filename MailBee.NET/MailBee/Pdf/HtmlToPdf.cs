using System;
using System.IO;
using System.Text;
using a;
using a.c;
using iTextSharp.text;

namespace MailBee.Pdf
{
	/// <summary>
	/// Provides methods and properties for HTML to PDF conversion.
	/// </summary>
	/// <remarks>
	/// <para>This class is capable of converting table-based HTML/XHTML documents (like invoices and reports) or plain-text into PDF format. For
	/// HTML, only the most common CSS styles are supported. The component, however, provides <see cref="P:MailBee.Pdf.HtmlToPdf.OnConvertXmlNodeToPdf" /> delegate
	/// which allows you to fine-tune the conversion process by adjusting colors, alignment, fonts, or with direct emitting PDF content.</para>
	/// <para>Prior to creating instances of this class, the correct license key must be set. See <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property for details.</para>
	/// <note>This class uses <b>iTextSharp</b> and <b>HtmlAgilityPack</b> open source libraries to make HTML be XHTML compliant and build actual PDF content.
	/// If you're using <see cref="T:MailBee.Pdf.HtmlToPdf" /> class, you'll also need to copy the corresponding .DLLs with your application. By default,
	/// iTextSharp and HtmlAgilityPack .DLLs reside at the same location where MailBee.NET.dll itself.</note>
	/// <note>This class is not supported in .NET Core and UWP apps.</note>
	/// </remarks>
	/// <example>See <see cref="M:MailBee.Pdf.HtmlToPdf.#ctor" /> topic for examples.</example>
	// Token: 0x02000014 RID: 20
	public class HtmlToPdf
	{
		/// <summary>
		/// Assigns the license key.
		/// </summary>
		/// <value>A string value which contains the license key which unlocks the component.
		/// This property is write-only.</value>
		/// <exception cref="T:MailBee.MailBeeLicenseException">The license key is invalid.</exception>
		/// <remarks>
		/// This property is obsolete. Use <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> instead.
		/// </remarks>
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000BB RID: 187 RVA: 0x000066A3 File Offset: 0x000056A3
		// (set) Token: 0x060000BC RID: 188 RVA: 0x000066AF File Offset: 0x000056AF
		[Obsolete("This property is obsolete. Use MailBee.Global.LicenseKey instead.")]
		public static string LicenseKey
		{
			get
			{
				return Resources.Instance.LicenseKeyIsWriteOnlyWarning;
			}
			set
			{
				Global.u = bn.a(value, typeof(HtmlToPdf));
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000BD RID: 189 RVA: 0x000066C6 File Offset: 0x000056C6
		internal static bm License
		{
			get
			{
				return Global.u;
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x000066CD File Offset: 0x000056CD
		internal static void a(string A_0)
		{
			Global.a(typeof(HtmlToPdf), A_0);
		}

		/// <summary>
		/// Gets the number of days left to the date of the trial license key expiration.
		/// </summary>
		/// <value>An integer value indicating the number of days left to the date of
		/// the trial license key expiration, or -1 if the permanent license key is used.</value>
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000066DF File Offset: 0x000056DF
		public int TrialDaysLeft
		{
			get
			{
				return Global.u.b();
			}
		}

		/// <overloads>Creates an instance of <see cref="T:MailBee.Pdf.HtmlToPdf" /> class.</overloads>
		/// <summary>Creates an instance of <see cref="T:MailBee.Pdf.HtmlToPdf" /> class.</summary>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET PDF not licensed.</exception>
		/// <remarks>
		/// <para>This overload requires the license key be already set (such as with <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property,
		/// app.config, web.config, or in Windows registry).</para>
		/// <para>To use international charsets or the fonts besides built-in ones, use <see cref="M:MailBee.Pdf.HtmlToPdf.#ctor(System.Boolean,System.Text.Encoding,System.String,System.String)">HtmlToPdf(bool, Encoding, string, string)</see>
		/// overload. See <see cref="P:MailBee.Pdf.HtmlToPdf.DefaultFont" /> property for the list of built-in fonts.</para></remarks>
		/// <example>
		/// <para>All the samples assume <see cref="P:MailBee.Global.LicenseKey" /> property is set.</para>
		/// <para>The first sample shows how to convert HTML invoice without CSS to .pdf file and send it via e-mail.</para>
		/// <para>Please save the HTML code below as "C:\Temp\invoice543.html". It's used by the code samples.</para>
		/// <code>
		/// &lt;body&gt;
		/// &lt;h1&gt;Invoice Samples&lt;/h1&gt;
		/// &lt;p&gt;
		/// &lt;strong&gt;HTML Invoice (with shading)&lt;/strong&gt;
		/// &lt;/p&gt;
		/// &lt;br /&gt;
		/// &lt;p&gt;
		/// &lt;!-- begin invoice --&gt;
		/// &lt;div&gt;		&lt;table width="620" border="0" cellpadding="5" cellspacing="0"&gt;
		/// &lt;tbody&gt;
		/// &lt;tr bgcolor="#FFBF00"&gt;
		/// 	&lt;td&gt;
		///
		/// 	&lt;/td&gt;
		/// &lt;/tr&gt;
		/// &lt;tr bgcolor="#FFBF00"&gt;
		/// 	&lt;td align="center" valign="middle"&gt;
		/// 	&lt;table width="600" border="0" cellpadding="3" cellspacing="2" style="color:black;"&gt;
		/// 	&lt;tbody&gt;
		/// 		&lt;tr&gt;&lt;td colspan="5"&gt;&lt;img src="http://www.afterlogic.com/images/logo-transparent.png" border="0"&gt;&lt;/td&gt;&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td width="300" colspan="3"&gt;
		/// 				&lt;strong&gt;AfterLogic Inc. &lt;/strong&gt;
		/// 			&lt;/td&gt;
		/// 			&lt;td width="300" colspan="2" align="right"&gt;
		/// 				&lt;strong&gt;Invoice #543&lt;/strong&gt;
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td colspan="3"&gt;
		/// 				1234 Main St.
		/// 			&lt;/td&gt;
		/// 			&lt;td align="right" colspan="2"&gt;
		/// 				Apr 12, 2011
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td colspan="3"&gt;
		/// 				Seattle, WA 98103
		/// 			&lt;/td&gt;
		/// 			&lt;td align="right" colspan="2"&gt;
		/// 				Client: John Smith
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td colspan="3"&gt;
		/// 				206-123-4567
		/// 			&lt;/td&gt;
		/// 			&lt;td align="right" colspan="2"&gt;&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td colspan="3"&gt;
		///
		/// 			&lt;/td&gt;
		/// 			&lt;td align="right" colspan="2"&gt;
		/// 				Terms: Due On Receipt
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td colspan="5"&gt;
		///
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td colspan="5"&gt;
		/// 				&lt;b&gt;Project:&lt;/b&gt; Smith Remodel
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td colspan="5"&gt;
		///
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td colspan="5"&gt;
		/// 				&lt;b&gt;Hours Detail:&lt;/b&gt; (4.00 Hours)
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td colspan="5"&gt;
		///
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td width="125"&gt;
		/// 				&lt;strong&gt;Date&lt;/strong&gt;
		/// 			&lt;/td&gt;
		/// 			&lt;td width="250"&gt;
		/// 				&lt;strong&gt;Description&lt;/strong&gt;
		/// 			&lt;/td&gt;
		/// 			&lt;td width="75"&gt;
		/// 				&lt;strong&gt;Hours&lt;/strong&gt;
		/// 			&lt;/td&gt;
		/// 			&lt;td width="75"&gt;
		/// 				&lt;strong&gt;Price&lt;/strong&gt;
		/// 			&lt;/td&gt;
		/// 			&lt;td width="75" align="right"&gt;
		/// 				&lt;strong&gt;Amount&lt;/strong&gt;
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#999999" style=""&gt;
		/// 			&lt;td valign="top"&gt;
		/// 				Jun 2, 2011
		/// 			&lt;/td&gt;
		/// 			&lt;td valign="top"&gt;
		/// 				Software project development. WebMail customization for ISP.
		/// 			&lt;/td&gt;
		/// 			&lt;td valign="top"&gt;
		/// 				4.00
		/// 			&lt;/td&gt;
		/// 			&lt;td valign="top"&gt;
		/// 				$100.00
		/// 			&lt;/td&gt;
		/// 			&lt;td valign="top" align="right"&gt;
		/// 				$400.00
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td colspan="5"&gt;
		///
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td colspan="5"&gt;
		/// 				&lt;b&gt;Items Detail:&lt;/b&gt; (1.00 Items)
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td colspan="5"&gt;
		///
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td width="125"&gt;
		/// 				&lt;strong&gt;Date&lt;/strong&gt;
		/// 			&lt;/td&gt;
		/// 			&lt;td width="250"&gt;
		/// 				&lt;strong&gt;Description&lt;/strong&gt;
		/// 			&lt;/td&gt;
		/// 			&lt;td width="75"&gt;
		/// 				&lt;strong&gt;Quantity&lt;/strong&gt;
		/// 			&lt;/td&gt;
		/// 			&lt;td width="75"&gt;
		/// 				&lt;strong&gt;Price&lt;/strong&gt;
		/// 			&lt;/td&gt;
		/// 			&lt;td width="75" align="right"&gt;
		/// 				&lt;strong&gt;Amount&lt;/strong&gt;
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#999999"&gt;
		/// 			&lt;td valign="top"&gt;
		/// 				Oct 15, 2011
		/// 			&lt;/td&gt;
		/// 			&lt;td valign="top"&gt;
		/// 				12v Halogen bulbs
		/// 			&lt;/td&gt;
		/// 			&lt;td valign="top"&gt;
		/// 				4.00
		/// 			&lt;/td&gt;
		/// 			&lt;td valign="top"&gt;
		/// 				$3.99
		/// 			&lt;/td&gt;
		/// 			&lt;td valign="top" align="right"&gt;
		/// 				$15.96
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td colspan="5"&gt;
		///
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td colspan="2" width="300"&gt;
		///
		/// 			&lt;/td&gt;
		/// 			&lt;td colspan="2" width="225" align="right"&gt;
		/// 				&lt;strong&gt;Subtotal:&lt;/strong&gt;  
		/// 			&lt;/td&gt;
		/// 			&lt;td width="75" align="right"&gt;
		/// 				&lt;strong&gt;$415.96&lt;/strong&gt;
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td colspan="2" width="300"&gt;
		///
		/// 			&lt;/td&gt;
		/// 			&lt;td colspan="2" width="225" align="right"&gt;
		/// 				&lt;strong&gt;Discount -5.00%:&lt;/strong&gt;  
		/// 			&lt;/td&gt;
		/// 			&lt;td width="75" align="right"&gt;
		/// 				&lt;strong&gt;($20.80)&lt;/strong&gt;
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td colspan="4" width="525" align="right"&gt;
		/// 				&lt;strong&gt;Total:&lt;/strong&gt;  
		/// 			&lt;/td&gt;
		/// 			&lt;td width="75" align="right"&gt;
		/// 				&lt;strong&gt;$395.16&lt;/strong&gt;
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td colspan="2" width="300"&gt;
		/// 				&lt;dl&gt;
		/// 					&lt;dt&gt;
		/// 						&lt;strong&gt;Payment Details:&lt;/strong&gt;
		/// 					&lt;/dt&gt;
		/// 					&lt;dd&gt;
		/// 						May 20, 2011 Check #11223 - $2000.00
		/// 					&lt;/dd&gt;
		/// 				&lt;/dl&gt;
		/// 			&lt;/td&gt;
		/// 			&lt;td colspan="2" width="225" align="right" valign="bottom"&gt;
		/// 				&lt;strong&gt;Total Payments:&lt;/strong&gt;  
		/// 			&lt;/td&gt;
		/// 			&lt;td width="75" align="right" valign="bottom"&gt;
		/// 				&lt;strong&gt;$2000.00&lt;/strong&gt;
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 		&lt;tr bgcolor="#FFBF00"&gt;
		/// 			&lt;td colspan="2" width="300"&gt;
		/// 				Thanks for your business!
		/// 			&lt;/td&gt;
		/// 			&lt;td colspan="2" width="225" align="right"&gt;
		/// 				&lt;strong&gt;Amount Due:&lt;/strong&gt;  
		/// 			&lt;/td&gt;
		/// 			&lt;td width="75" align="right"&gt;
		/// 				&lt;strong&gt;$195.16&lt;/strong&gt;
		/// 			&lt;/td&gt;
		/// 		&lt;/tr&gt;
		/// 	&lt;/tbody&gt;
		/// 	&lt;/table&gt;
		/// 	&lt;/td&gt;
		/// &lt;/tr&gt;
		/// &lt;/tbody&gt;
		/// &lt;/table&gt;&lt;/div&gt;
		/// &lt;!-- end invoice --&gt;
		///
		/// &lt;/p&gt;
		/// &lt;p&gt;
		/// &lt;strong&gt;HTML Invoice (without shading)&lt;/strong&gt;
		/// &lt;/p&gt;
		/// &lt;br /&gt;
		/// &lt;p&gt;
		/// &lt;!-- begin invoice --&gt;
		/// &lt;div&gt;		&lt;table width="600" border="0" cellpadding="3" cellspacing="2" style="color:black;"&gt;
		/// &lt;tbody&gt;
		/// 	&lt;tr&gt;&lt;td colspan="5"&gt;&lt;img src="http://www.afterlogic.com/images/logo-transparent.png" border="0"&gt;&lt;/td&gt;&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td width="300" colspan="3"&gt;
		/// 			&lt;strong&gt;AfterLogic Inc. &lt;/strong&gt;
		/// 		&lt;/td&gt;
		/// 		&lt;td width="300" colspan="2" align="right"&gt;
		/// 			&lt;strong&gt;Invoice #543&lt;/strong&gt;
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td colspan="3"&gt;
		/// 			1234 Main St.
		/// 		&lt;/td&gt;
		/// 		&lt;td align="right" colspan="2"&gt;
		/// 			Apr 12, 2011
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td colspan="3"&gt;
		/// 			Seattle, WA 98103
		/// 		&lt;/td&gt;
		/// 		&lt;td align="right" colspan="2"&gt;
		/// 			Client: John Smith
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td colspan="3"&gt;
		/// 			206-123-4567
		/// 		&lt;/td&gt;
		/// 		&lt;td align="right" colspan="2"&gt;&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td colspan="3"&gt;
		///
		/// 		&lt;/td&gt;
		/// 		&lt;td align="right" colspan="2"&gt;
		/// 			Terms: Due On Receipt
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td colspan="5"&gt;
		///
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td colspan="5"&gt;
		/// 			&lt;b&gt;Project:&lt;/b&gt; Smith Remodel
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td colspan="5"&gt;
		///
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td colspan="5"&gt;
		/// 			&lt;b&gt;Hours Detail:&lt;/b&gt; (20.00 Hours)
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td colspan="5"&gt;
		///
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td width="125"&gt;
		/// 			&lt;strong&gt;Date&lt;/strong&gt;
		/// 		&lt;/td&gt;
		/// 		&lt;td width="250"&gt;
		/// 			&lt;strong&gt;Description&lt;/strong&gt;
		/// 		&lt;/td&gt;
		/// 		&lt;td width="75"&gt;
		/// 			&lt;strong&gt;Hours&lt;/strong&gt;
		/// 		&lt;/td&gt;
		/// 		&lt;td width="75"&gt;
		/// 			&lt;strong&gt;Price&lt;/strong&gt;
		/// 		&lt;/td&gt;
		/// 		&lt;td width="75" align="right"&gt;
		/// 			&lt;strong&gt;Amount&lt;/strong&gt;
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td valign="top"&gt;
		/// 			Jun 2, 2011
		/// 		&lt;/td&gt;
		/// 		&lt;td valign="top"&gt;
		/// 			Software project development. WebMail customization for ISP.
		/// 		&lt;/td&gt;
		/// 		&lt;td valign="top"&gt;
		/// 			4.00
		/// 		&lt;/td&gt;
		/// 		&lt;td valign="top"&gt;
		/// 			$100.00
		/// 		&lt;/td&gt;
		/// 		&lt;td valign="top" align="right"&gt;
		/// 			$400.00
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td colspan="5"&gt;
		///
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td colspan="5"&gt;
		/// 			&lt;b&gt;Items Detail:&lt;/b&gt; (1.00 Items)
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td colspan="5"&gt;
		///
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td width="125"&gt;
		/// 			&lt;strong&gt;Date&lt;/strong&gt;
		/// 		&lt;/td&gt;
		/// 		&lt;td width="250"&gt;
		/// 			&lt;strong&gt;Description&lt;/strong&gt;
		/// 		&lt;/td&gt;
		/// 		&lt;td width="75"&gt;
		/// 			&lt;strong&gt;Quantity&lt;/strong&gt;
		/// 		&lt;/td&gt;
		/// 		&lt;td width="75"&gt;
		/// 			&lt;strong&gt;Price&lt;/strong&gt;
		/// 		&lt;/td&gt;
		/// 		&lt;td width="75" align="right"&gt;
		/// 			&lt;strong&gt;Amount&lt;/strong&gt;
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td valign="top"&gt;
		/// 			Oct 15, 2011
		/// 		&lt;/td&gt;
		/// 		&lt;td valign="top"&gt;
		/// 			12v Halogen bulbs
		/// 		&lt;/td&gt;
		/// 		&lt;td valign="top"&gt;
		/// 			4.00
		/// 		&lt;/td&gt;
		/// 		&lt;td valign="top"&gt;
		/// 			$3.99
		/// 		&lt;/td&gt;
		/// 		&lt;td valign="top" align="right"&gt;
		/// 			$15.96
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td colspan="5"&gt;
		///
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td colspan="2" width="300"&gt;
		///
		/// 		&lt;/td&gt;
		/// 		&lt;td colspan="2" width="225" align="right"&gt;
		/// 			&lt;strong&gt;Subtotal:&lt;/strong&gt;  
		/// 		&lt;/td&gt;
		/// 		&lt;td width="75" align="right"&gt;
		/// 			&lt;strong&gt;$415.96&lt;/strong&gt;
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td colspan="2" width="300"&gt;
		///
		/// 		&lt;/td&gt;
		/// 		&lt;td colspan="2" width="225" align="right"&gt;
		/// 			&lt;strong&gt;Discount -5.00%:&lt;/strong&gt;  
		/// 		&lt;/td&gt;
		/// 		&lt;td width="75" align="right"&gt;
		/// 			&lt;strong&gt;($20.80)&lt;/strong&gt;
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td colspan="4" width="525" align="right"&gt;
		/// 			&lt;strong&gt;Total:&lt;/strong&gt;  
		/// 		&lt;/td&gt;
		/// 		&lt;td width="75" align="right"&gt;
		/// 			&lt;strong&gt;$395.16&lt;/strong&gt;
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td colspan="2" width="300"&gt;
		/// 			&lt;dl&gt;
		/// 				&lt;dt&gt;
		/// 					&lt;strong&gt;Payment Details:&lt;/strong&gt;
		/// 				&lt;/dt&gt;
		/// 				&lt;dd&gt;
		/// 					May 20, 2011 Check #11223 - $2000.00
		/// 				&lt;/dd&gt;
		/// 			&lt;/dl&gt;
		/// 		&lt;/td&gt;
		/// 		&lt;td colspan="2" width="225" align="right" valign="bottom"&gt;
		/// 			&lt;strong&gt;Total Payments:&lt;/strong&gt;  
		/// 		&lt;/td&gt;
		/// 		&lt;td width="75" align="right" valign="bottom"&gt;
		/// 			&lt;strong&gt;$2000.00&lt;/strong&gt;
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// 	&lt;tr bgcolor="#FFFFFF"&gt;
		/// 		&lt;td colspan="2" width="300"&gt;
		/// 			Thanks for your business!
		/// 		&lt;/td&gt;
		/// 		&lt;td colspan="2" width="225" align="right"&gt;
		/// 			&lt;strong&gt;Amount Due:&lt;/strong&gt;  
		/// 		&lt;/td&gt;
		/// 		&lt;td width="75" align="right"&gt;
		/// 			&lt;strong&gt;$195.16&lt;/strong&gt;
		/// 		&lt;/td&gt;
		/// 	&lt;/tr&gt;
		/// &lt;/tbody&gt;
		/// &lt;/table&gt;&lt;/div&gt;
		/// &lt;!-- end invoice --&gt;
		/// &lt;/p&gt;
		/// &lt;/body&gt;
		/// </code>
		/// <code lang="C#">
		/// using System;
		/// using System.IO;
		/// using System.Xml;
		/// using MailBee.Pdf;
		/// using MailBee.Mime;
		/// using MailBee.SmtpMail;
		/// using iTextSharp.text;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		HtmlToPdf conv = new HtmlToPdf();
		///
		/// 		conv.DefaultFontSize = 7;
		///
		/// 		// Uncomment to use black-and-white colors only.
		///
		/// 		//conv.UseBlackAndWhiteStyle = true;
		///
		/// 		// Uncomment to use Windows fonts instead of built-in fonts (requires permissions to access Windows folder).
		///
		/// 		//FontFactory.RegisterDirectory(Environment.SystemDirectory + @"\..\Fonts");
		/// 		//conv.DefaultFont = FontFactory.GetFont("Arial", "windows-1252", true, (float)8, iTextSharp.text.Font.NORMAL);
		/// 		//conv.DefaultFont = FontFactory.GetFont("Times New Roman", "windows-1255", true, (float)8, iTextSharp.text.Font.NORMAL);
		///
		/// 		// To save .pdf file use this code.
		/// 		conv.ConvertFile(@"C:\Temp\invoice543.html", @"C:\Temp\invoice543.pdf");
		///
		/// 		// Or uncomment to send .pdf file as message attachment.
		///
		/// 		/*MemoryStream memStream = new MemoryStream();
		/// 		conv.ConvertFile(@"C:\Temp\invoice543.html", memStream);
		///
		/// 		MailMessage msg = new MailMessage();
		///
		/// 		msg.From = new EmailAddress("bill1@domain1.com", "Bill Goodwin");
		/// 		msg.To.AddFromString("John Smith &lt;john@host.com&gt;");
		/// 		msg.Subject = "Invoice 534";
		/// 		msg.BodyPlainText = "See attached invoice";
		///
		/// 		msg.Attachments.Add(memStream, "invoice543.pdf", null, "application/pdf", null,
		/// 			NewAttachmentOptions.None, MailTransferEncoding.Base64);
		///
		/// 		Smtp mailer = new Smtp();
		///
		/// 		mailer.SmtpServers.Add("smtp.domain1.com", "jdoe", "secret");
		///
		/// 		mailer.Message = msg;
		///
		/// 		mailer.Send();*/
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System.IO
		/// Imports System.Xml
		/// Imports MailBee.Pdf
		/// Imports MailBee.Mime
		/// Imports MailBee.SmtpMail
		/// Imports iTextSharp.text
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim conv As New HtmlToPdf
		///
		/// 		conv.DefaultFontSize = 7
		///
		/// 		' Uncomment to use black-and-white colors only.
		///
		/// 		'conv.UseBlackAndWhiteStyle = True
		///
		/// 		' Uncomment to use Windows fonts instead of built-in fonts (requires permissions to access Windows folder).
		///
		/// 		'FontFactory.RegisterDirectory(Environment.SystemDirectory &amp; "\..\Fonts")
		/// 		'conv.DefaultFont = FontFactory.GetFont("Arial", "windows-1252", True, CSng(8), iTextSharp.text.Font.NORMAL)
		/// 		'conv.DefaultFont = FontFactory.GetFont("Times New Roman", "windows-1255", True, CSng(8), iTextSharp.text.Font.NORMAL)
		///
		/// 		' To save .pdf file use this code.
		/// 		conv.ConvertFile("C:\Temp\invoice543.html", "C:\Temp\invoice543.pdf")
		///
		/// 		' Or uncomment to send .pdf file as message attachment.
		///
		/// 		'Dim memStream As New MemoryStream()
		/// 		'conv.ConvertFile("C:\Temp\invoice543.html", memStream)
		///
		/// 		'Dim msg As New MailMessage()
		///
		/// 		'msg.From = New EmailAddress("bill1@domain1.com", "Bill Goodwin")
		/// 		'msg.[To].AddFromString("John Smith &lt;john@host.com&gt;")
		/// 		'msg.Subject = "Invoice 534"
		/// 		'msg.BodyPlainText = "See attached invoice"
		///
		/// 		'msg.Attachments.Add(memStream, "invoice543.pdf", Nothing, "application/pdf", Nothing, NewAttachmentOptions.None, _
		/// 		' MailTransferEncoding.Base64)
		///
		/// 		'Dim mailer As New Smtp()
		///
		/// 		'mailer.SmtpServers.Add("smtp.domain1.com", "jdoe", "secret")
		///
		/// 		'mailer.Message = msg
		///
		/// 		'mailer.Send()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example><example>
		/// This sample shows how to convert HTML invoice with CSS to .pdf file and save it to file.
		///
		/// Please save the HTML code below as "C:\Temp\table1.html". It's used by the code samples.
		///
		/// <code>
		/// &lt;style&gt;
		/// /* COMPATIBILITY TABLES */
		///
		/// table.compatibility {
		/// margin-left: -233px;
		/// margin-right: -30em;
		/// line-height: 140%;
		/// border-bottom: 1px dotted #9198C1;
		/// border-spacing: 0.5em;
		/// position: relative; 
		/// 	/* for IE6; if this declaration isn't there the links in 
		/// 		the leftmost tds are unclickable */
		/// }
		///
		/// table.compatibility caption {
		/// border-top: 1px dotted #9198C1;
		/// padding: 10px 0;
		/// text-align: left;
		/// }
		///
		/// table.compatibility caption select {
		/// width: 221px;
		/// margin-left: 5px;
		/// margin-right: 7px;
		/// border: 1px dotted #9198C1;
		/// }
		///
		/// tr {
		/// width: 100%;
		/// }
		///
		/// table.compatibility ul,table.compatibility ol {
		/// border: none;
		/// margin-bottom: 0;
		/// }
		///
		/// table.compatibility td {
		/// vertical-align: top;
		/// }
		///
		/// col {
		/// width: 2em;
		/// }
		///
		/// col[span="5"] {
		/// width: 2.5em;
		/// }
		///
		/// col[span="4"] {
		/// width: 3em;
		/// }
		///
		/// col[span="3"] {
		/// width: 4em;
		/// }
		///
		/// col[span="2"] {
		/// width: 6em;	
		/// }
		///
		/// col[span="1"] {
		/// width: 12em;
		/// }
		///
		/// tr.compheader {
		/// background-color: #F2F3EF;
		/// }
		///
		/// tr.compheader th {
		/// font-weight: normal;
		/// font-size: 80%;
		/// color: #666666;
		/// border-top: 1px solid #666666;
		/// }
		///
		/// tr.compheader th:first-child {
		/// text-align: right;
		/// padding: 1em;
		/// }
		///
		/// tr.compheader th[colspan] {
		/// text-align: center;
		/// }
		///
		/// tr.compheader:last-child th {
		/// border: none;
		/// }
		///
		/// td.header {
		/// background-color: #F2F3EF;
		/// padding: 0.3em;
		/// }
		///
		/// td.header h3,td.header h4 {
		/// margin-top: 0.5em;
		/// text-align: center;
		/// }
		///
		/// td.declaration {
		/// background-color: #F2F3EF;
		/// text-align: right;
		/// padding-right: 10px;
		/// color: #666666;
		/// width: 209px;
		/// }
		///
		/// td.declaration a {
		/// text-decoration: none;
		/// }
		///
		/// div.name {
		/// width: 209px;
		/// font-weight: bold;
		/// margin-bottom: 1em;
		/// margin-top: 1em;
		/// }
		///
		/// td.comp {
		/// font-family: verdana,sans-serif;
		/// font-size: 95%;
		/// text-transform: lowercase;
		/// text-align: center;
		/// height: 3em;
		/// vertical-align: middle !important;
		/// }
		///
		/// table.keepCaps td.comp {
		/// text-transform: none;
		/// }
		///
		/// td.yes {
		/// background-color: #00882D;
		/// color: #ffffff;
		/// }
		///
		/// td.almost {
		/// background-color: #40A662;
		/// color: #ffffff;
		/// }
		///
		/// td.incomplete {
		/// color: #00882D;
		/// border: 1px solid #00882D;
		/// }
		///
		/// td.alternative {
		/// color: #666666;
		/// border: 1px solid #666666;
		/// }
		///
		/// td.untestable {
		/// color: #006699;
		/// }
		///
		/// td.minimal {
		/// color: #CB000F;
		/// }
		///
		/// td.incorrect {
		/// color: #CB000F;
		/// border: 1px solid #CB000F;
		/// }
		///
		/// td.toomany {	/* for events comp table */
		/// background-color: #CCE7D5;
		/// }
		///
		/// td.buggy {
		/// background-color: #DA4C57;
		/// color: #ffffff;
		/// }
		///
		/// td.severebug {
		/// background-color: #82000A;
		/// color: #ffffff;
		/// }
		///
		/// td.no {
		/// background-color: #CB000F;
		/// color: #ffffff;
		/// }
		///
		/// td.crash {
		/// background-color: #535353;
		/// font-weight: bold;
		/// text-transform: uppercase;
		/// color: #ffffff;
		/// }
		///
		/// td.test {
		/// background-color: #bbbbbb;
		/// color: #ffffff;
		/// }
		///
		/// b.warning {
		/// display: block;
		/// color: #F2F3EF;
		/// padding: 0.5em;
		/// margin-right: -10px;
		/// margin-top: 0.5em;
		/// background-color: #999999;
		/// }
		///
		/// td pre {
		/// padding: 0;
		/// }
		///
		/// td pre + p {
		/// margin-top: 2px;
		/// }
		///
		/// td th,td td {
		/// padding: 1px !important;
		/// vertical-align: top;
		/// color: #666666;
		/// }
		///
		/// td th {
		/// text-align: left !important;
		/// width: 8em;
		/// }
		/// &lt;/style&gt;
		/// &lt;body&gt;
		/// &lt;table class="compatibility wide" cellspacing="5"&gt;
		///
		/// &lt;col /&gt;
		/// &lt;col span="5" class="IE" /&gt;
		/// &lt;col span="4" class="FF" /&gt;
		/// &lt;col span="2" class="Saf" /&gt;
		/// &lt;col span="2" class="Chrome" /&gt;
		/// &lt;col span="3" class="Op" /&gt;
		/// &lt;col span="1" class="Rest" /&gt;
		///
		/// &lt;tr class="compheader"&gt;
		/// 	&lt;th&gt;Selector&lt;/th&gt;
		/// 	&lt;th&gt;IE 5.5&lt;/th&gt;
		/// 	&lt;th&gt;IE 6&lt;/th&gt;
		/// 	&lt;th&gt;IE 7&lt;/th&gt;
		/// 	&lt;th&gt;IE8&lt;/th&gt;
		/// 	&lt;th&gt;IE9 pr3&lt;/th&gt;
		/// 	&lt;th&gt;FF 3.0&lt;/th&gt;
		/// 	&lt;th&gt;FF 3.5&lt;/th&gt;
		/// 	&lt;th&gt;FF 3.6&lt;/th&gt;
		/// 	&lt;th&gt;FF 4b1&lt;/th&gt;
		/// 	&lt;th&gt;Saf 4.0 Win&lt;/th&gt;
		/// 	&lt;th&gt;Saf 5.0 Win&lt;/th&gt;
		/// 	&lt;th&gt;Chrome 4&lt;/th&gt;
		/// 	&lt;th&gt;Chrome 5&lt;/th&gt;
		/// 	&lt;th&gt;Opera 10.10&lt;/th&gt;
		/// 	&lt;th&gt;Opera 10.53&lt;/th&gt;
		/// 	&lt;th&gt;Opera 10.60&lt;/th&gt;
		/// 	&lt;th&gt;Konqueror 4.x&lt;/th&gt;
		/// &lt;/tr&gt;
		///
		/// &lt;tr&gt;
		/// 	&lt;td class="declaration" rowspan="2"&gt;
		/// 		&lt;div class="name"&gt;&lt;a href="#block" class="page"&gt;block&lt;/a&gt;&lt;/div&gt;
		/// 	&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="5"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="4"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="2"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="2"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="3"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp test"&gt;To be tested&lt;/td&gt;
		/// &lt;/tr&gt;
		/// &lt;tr&gt;
		/// 	&lt;td colspan="17"&gt;&amp;nbsp;&lt;/td&gt;
		/// &lt;/tr&gt;
		/// &lt;tr&gt;
		/// 	&lt;td class="declaration" rowspan="2"&gt;
		/// 		&lt;div class="name"&gt;&lt;a href="#inline" class="page"&gt;inline&lt;/a&gt;&lt;/div&gt;
		/// 	&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="5"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="4"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="2"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="2"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="3"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp test"&gt;To be tested&lt;/td&gt;
		/// &lt;/tr&gt;
		/// &lt;tr&gt;
		/// 	&lt;td colspan="17"&gt;&amp;nbsp;&lt;/td&gt;
		/// &lt;/tr&gt;
		/// &lt;tr&gt;
		/// 	&lt;td class="declaration" rowspan="2"&gt;
		/// 		&lt;div class="name"&gt;&lt;a href="#none" class="page"&gt;none&lt;/a&gt;&lt;/div--&gt;
		/// 	&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="5"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="4"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="2"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="2"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="3"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp test"&gt;To be tested&lt;/td&gt;
		/// &lt;/tr&gt;
		/// &lt;tr&gt;
		/// 	&lt;td colspan="17"&gt;&amp;nbsp;&lt;/td&gt;
		/// &lt;/tr&gt;
		/// &lt;tr&gt;
		/// 	&lt;td class="declaration" rowspan="2"&gt;
		/// 		&lt;div class="name"&gt;&lt;a href="#inlineblock" class="page"&gt;inline-block&lt;/a&gt;&lt;/div&gt;
		/// 	&lt;/td&gt;
		/// 	&lt;td class="comp no"&gt;No&lt;/td&gt;
		/// 	&lt;td class="comp incomplete" colspan="2"&gt;Incom&lt;wbr /&gt;plete&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="2"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="4"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="2"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="2"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="3"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp test"&gt;To be tested&lt;/td&gt;
		/// &lt;/tr&gt;
		/// &lt;tr&gt;
		/// 	&lt;td colspan="17"&gt;&lt;ul&gt;
		/// 		&lt;li&gt;IE 6/7 accepts the value only on elements with a natural &lt;code&gt;display: inline&lt;/code&gt;.&lt;/li&gt;
		/// 	&lt;/ul&gt;
		/// 	&lt;/td&gt;
		/// &lt;/tr&gt;
		/// &lt;tr&gt;
		/// 	&lt;td class="declaration" rowspan="2"&gt;
		/// 		&lt;div class="name"&gt;&lt;a href="#listitem" class="page"&gt;list-item&lt;/a&gt;&lt;/div&gt;
		/// 	&lt;/td&gt;
		/// 	&lt;td class="comp no"&gt;No&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="4"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="4"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="2"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="2"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="3"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp test"&gt;To be tested&lt;/td&gt;
		/// &lt;/tr&gt;
		/// &lt;tr&gt;
		/// 	&lt;td colspan="17"&gt;&lt;/td&gt;
		/// &lt;/tr&gt;
		/// &lt;tr&gt;
		/// 	&lt;td class="declaration" rowspan="2"&gt;
		/// 		&lt;div class="name"&gt;&lt;a href="#runin" class="page"&gt;run-in&lt;/a&gt;&lt;/div&gt;
		/// 	&lt;/td&gt;
		/// 	&lt;td class="comp no" colspan="3"&gt;No&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="2"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp no" colspan="4"&gt;No&lt;/td&gt;
		/// 	&lt;td class="comp incorrect" colspan="1"&gt;Incor&lt;wbr&gt;rect&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="1"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="2"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="3"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp test"&gt;To be tested&lt;/td&gt;
		/// &lt;/tr&gt;
		/// &lt;tr&gt;
		/// 	&lt;td colspan="17"&gt;
		/// 	&lt;ul&gt;
		/// 	&lt;li&gt;Safari, Chrome and Konqueror also support run-in when it occurs before an element with display: inline.
		/// 	This should not happen.&lt;/li&gt;
		/// 	&lt;/ul&gt;
		/// 	&lt;/td&gt;
		/// &lt;/tr&gt;
		/// &lt;tr&gt;
		/// 	&lt;td class="declaration" rowspan="2"&gt;
		/// 		&lt;div class="name"&gt;&lt;a href="#table" class="page"&gt;table&lt;/a&gt;&lt;/div&gt;
		/// 	&lt;/td&gt;
		/// 	&lt;td class="comp no" colspan="3"&gt;No&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="2"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="4"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="2"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="2"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp yes" colspan="3"&gt;Yes&lt;/td&gt;
		/// 	&lt;td class="comp test"&gt;To be tested&lt;/td&gt;
		/// &lt;/tr&gt;
		/// &lt;tr&gt;
		/// 	&lt;td colspan="17"&gt;&lt;p&gt;Safari 3 and Chrome 1 require elements with &lt;code&gt;display: table&lt;/code&gt; and &lt;code&gt;display: table-row&lt;/code&gt; to show the
		/// 	cells correctly. The other browsers, including Safari 4 and Chrome 2, don't.&lt;/p&gt;&lt;/td&gt;
		/// &lt;/tr&gt;
		/// &lt;tr class="compheader"&gt;
		/// 	&lt;th&gt;Selector&lt;/th&gt;
		/// 	&lt;th&gt;IE 5.5&lt;/th&gt;
		/// 	&lt;th&gt;IE 6&lt;/th&gt;
		/// 	&lt;th&gt;IE 7&lt;/th&gt;
		/// 	&lt;th&gt;IE8&lt;/th&gt;
		/// 	&lt;th&gt;IE9 pr3&lt;/th&gt;
		/// 	&lt;th&gt;FF 3.0&lt;/th&gt;
		/// 	&lt;th&gt;FF 3.5&lt;/th&gt;
		/// 	&lt;th&gt;FF 3.6&lt;/th&gt;
		/// 	&lt;th&gt;FF 4b1&lt;/th&gt;
		/// 	&lt;th&gt;Saf 4.0 Win&lt;/th&gt;
		/// 	&lt;th&gt;Saf 5.0 Win&lt;/th&gt;
		/// 	&lt;th&gt;Chrome 4&lt;/th&gt;
		/// 	&lt;th&gt;Chrome 5&lt;/th&gt;
		/// 	&lt;th&gt;Opera 10.10&lt;/th&gt;
		/// 	&lt;th&gt;Opera 10.53&lt;/th&gt;
		/// 	&lt;th&gt;Opera 10.60&lt;/th&gt;
		/// 	&lt;th&gt;Konqueror 4.x&lt;/th&gt;
		/// &lt;/tr&gt;
		/// &lt;/table&gt;
		/// &lt;/body&gt;
		/// </code>
		/// <code lang="C#">
		/// using System;
		/// using System.IO;
		/// using System.Xml;
		/// using System.Drawing;
		/// using MailBee.Pdf;
		/// using MailBee.Mime;
		/// using MailBee.SmtpMail;
		/// using iTextSharp.text;
		/// using iTextSharp.text.pdf;
		///
		/// class Program
		/// {
		/// 	static IElement ProcessDelegate(XmlNode xmlNode, IElement pdfChunk)
		/// 	{
		/// 		if (pdfChunk is PdfPCell)
		/// 		{
		/// 			((PdfPCell)pdfChunk).BorderColor = iTextSharp.text.Color.WHITE;
		/// 			((PdfPCell)pdfChunk).BorderWidth = 2;
		///
		/// 			((PdfPCell)pdfChunk).VerticalAlignment = Element.ALIGN_MIDDLE;
		/// 			((PdfPCell)pdfChunk).HorizontalAlignment = Element.ALIGN_CENTER;
		///
		/// 			if (xmlNode.Attributes["rowspan"] != null &amp;&amp;
		/// 				xmlNode.Attributes["rowspan"].Value == "2")
		/// 			{
		/// 				((PdfPCell)pdfChunk).VerticalAlignment = Element.ALIGN_TOP;
		/// 				((PdfPCell)pdfChunk).BackgroundColor = new iTextSharp.text.Color(0xF2F3EF);
		/// 			}
		/// 			if (xmlNode.Name == "th")
		/// 			{
		/// 				((PdfPCell)pdfChunk).BackgroundColor = new iTextSharp.text.Color(0xF2F3EF);
		/// 			}
		/// 			else
		/// 			{
		/// 				((PdfPCell)pdfChunk).FixedHeight = 15f;
		///
		/// 				if (xmlNode.Attributes["colspan"] != null &amp;&amp;
		/// 					xmlNode.Attributes["colspan"].Value == "17")
		/// 				{
		/// 					((PdfPCell)pdfChunk).BackgroundColor = iTextSharp.text.Color.WHITE;
		/// 					((PdfPCell)pdfChunk).HorizontalAlignment = Element.ALIGN_LEFT;
		/// 				}
		/// 				else if (xmlNode.Attributes["class"] != null &amp;&amp;
		/// 					xmlNode.Attributes["class"].Value == "comp test")
		/// 				{
		/// 					((PdfPCell)pdfChunk).BackgroundColor = new iTextSharp.text.Color(0xBBBBBB);
		/// 				}
		/// 				else if (xmlNode.InnerText == "No")
		/// 				{
		/// 					((PdfPCell)pdfChunk).BackgroundColor = new iTextSharp.text.Color(0xCB000F);
		/// 				}
		/// 				else if (xmlNode.InnerText == "Yes")
		/// 				{
		/// 					((PdfPCell)pdfChunk).BackgroundColor = new iTextSharp.text.Color(0x00882D);
		/// 				}
		/// 				else if (xmlNode.InnerText.StartsWith("Incom"))
		/// 				{
		/// 					((PdfPCell)pdfChunk).BorderWidthLeft = 1;
		/// 					((PdfPCell)pdfChunk).BorderWidthRight = 2;
		/// 					((PdfPCell)pdfChunk).BorderWidthTop = 1;
		/// 					((PdfPCell)pdfChunk).BorderWidthBottom = 2;
		///
		/// 					((PdfPCell)pdfChunk).BorderColorLeft = new iTextSharp.text.Color(0x00882D);
		/// 					((PdfPCell)pdfChunk).BorderColorRight = new iTextSharp.text.Color(0x00882D);
		/// 					((PdfPCell)pdfChunk).BorderColorTop = new iTextSharp.text.Color(0x00882D);
		/// 					((PdfPCell)pdfChunk).BorderColorBottom = new iTextSharp.text.Color(0x00882D);
		/// 				}
		/// 				else if (xmlNode.InnerText.StartsWith("Incor"))
		/// 				{
		/// 					((PdfPCell)pdfChunk).BorderWidthLeft = 1;
		/// 					((PdfPCell)pdfChunk).BorderWidthRight = 2;
		/// 					((PdfPCell)pdfChunk).BorderWidthTop = 1;
		/// 					((PdfPCell)pdfChunk).BorderWidthBottom = 2;
		///
		/// 					((PdfPCell)pdfChunk).BorderColorLeft = new iTextSharp.text.Color(0xCB000F);
		/// 					((PdfPCell)pdfChunk).BorderColorRight = new iTextSharp.text.Color(0xCB000F);
		/// 					((PdfPCell)pdfChunk).BorderColorTop = new iTextSharp.text.Color(0xCB000F);
		/// 					((PdfPCell)pdfChunk).BorderColorBottom = new iTextSharp.text.Color(0xCB000F);
		/// 				}
		/// 			}
		/// 		}
		/// 		else if (pdfChunk is PdfPTable)
		/// 		{
		/// 			((PdfPTable)pdfChunk).SetWidthPercentage(new float[] {
		/// 																	 40, 20, 20, 20,
		/// 																	 20, 20, 20, 20,
		/// 																	 20, 20, 30, 30,
		/// 																	 30, 30, 30, 30,
		/// 																	 30, 50}, PageSize.A4);
		/// 		}
		/// 		else if (pdfChunk is Anchor)
		/// 		{
		/// 			((Anchor)pdfChunk).Font.Color = iTextSharp.text.Color.BLUE;
		/// 			((Anchor)pdfChunk).Font.SetStyle(iTextSharp.text.Font.BOLD | iTextSharp.text.Font.UNDERLINE);
		/// 		}
		///
		/// 		return pdfChunk;
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		HtmlToPdf conv = new HtmlToPdf();
		///
		/// 		conv.OnConvertXmlNodeToPdf = new ConvertXmlNodeToPdfDelegate(ProcessDelegate);
		///
		/// 		FontFactory.RegisterDirectory(Environment.SystemDirectory + @"\..\Fonts");
		/// 		conv.DefaultFont = FontFactory.GetFont("Arial", "windows-1252", true, 5, iTextSharp.text.Font.NORMAL);
		///
		/// 		// Uncomment to change page size from default A4 format.
		///
		/// 		//conv.PageRectangle = PageSize.A3;
		/// 		//conv.PageRectangle = new iTextSharp.text.Rectangle(500, 400);
		///
		/// 		// Save .pdf file to disk.
		/// 		conv.ConvertFile(@"C:\Temp\table1.html", @"C:\Temp\table1.pdf");
		///
		/// 		// To send .pdf file as message attachment uncomment the following block of code.
		///
		/// 		/*MemoryStream memStream = new MemoryStream();
		/// 		conv.ConvertFile(@"C:\Temp\table1.html", memStream);
		///
		/// 		MailMessage msg = new MailMessage();
		///
		/// 		msg.From = new EmailAddress("bill1@domain1.com", "Bill Goodwin");
		/// 		msg.To.AddFromString("John Smith &lt;john@host.com&gt;");
		/// 		msg.Subject = "Comparison table 1";
		/// 		msg.BodyPlainText = "See attached table";
		///
		/// 		memStream.Position = 0;
		/// 		msg.Attachments.Add(memStream, "table1.pdf", null, "application/pdf", null,
		/// 			NewAttachmentOptions.None, MailTransferEncoding.Base64);
		///
		/// 		Smtp mailer = new Smtp();
		///
		/// 		mailer.SmtpServers.Add("smtp.domain1.com", "jdoe", "secret");
		///
		/// 		mailer.Message = msg;
		///
		/// 		mailer.Send();*/
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System.IO
		/// Imports System.Xml
		/// Imports System.Drawing
		/// Imports MailBee.Pdf
		/// Imports MailBee.Mime
		/// Imports MailBee.SmtpMail
		/// Imports iTextSharp.text
		/// Imports iTextSharp.text.pdf
		///
		/// Class Program
		/// 	Private Shared Function ProcessDelegate(ByVal xmlNode As XmlNode, ByVal pdfChunk As IElement) As IElement
		/// 		If TypeOf pdfChunk Is PdfPCell Then
		/// 			DirectCast(pdfChunk, PdfPCell).BorderColor = iTextSharp.text.Color.WHITE
		/// 			DirectCast(pdfChunk, PdfPCell).BorderWidth = 2
		///
		/// 			DirectCast(pdfChunk, PdfPCell).VerticalAlignment = Element.ALIGN_MIDDLE
		/// 			DirectCast(pdfChunk, PdfPCell).HorizontalAlignment = Element.ALIGN_CENTER
		///
		/// 			If xmlNode.Attributes("rowspan") IsNot Nothing AndAlso xmlNode.Attributes("rowspan").Value = "2" Then
		/// 				DirectCast(pdfChunk, PdfPCell).VerticalAlignment = Element.ALIGN_TOP
		/// 				DirectCast(pdfChunk, PdfPCell).BackgroundColor = New iTextSharp.text.Color(&amp;HF2F3EF)
		/// 			End If
		/// 			If xmlNode.Name = "th" Then
		/// 				DirectCast(pdfChunk, PdfPCell).BackgroundColor = New iTextSharp.text.Color(&amp;HF2F3EF)
		/// 			Else
		/// 				DirectCast(pdfChunk, PdfPCell).FixedHeight = 15.0F
		///
		/// 				If xmlNode.Attributes("colspan") IsNot Nothing AndAlso xmlNode.Attributes("colspan").Value = "17" Then
		/// 					DirectCast(pdfChunk, PdfPCell).BackgroundColor = iTextSharp.text.Color.WHITE
		/// 					DirectCast(pdfChunk, PdfPCell).HorizontalAlignment = Element.ALIGN_LEFT
		/// 				ElseIf xmlNode.Attributes("class") IsNot Nothing AndAlso xmlNode.Attributes("class").Value = "comp test" Then
		/// 					DirectCast(pdfChunk, PdfPCell).BackgroundColor = New iTextSharp.text.Color(&amp;HBBBBBB)
		/// 				ElseIf xmlNode.InnerText = "No" Then
		/// 					DirectCast(pdfChunk, PdfPCell).BackgroundColor = New iTextSharp.text.Color(&amp;HCB000F)
		/// 				ElseIf xmlNode.InnerText = "Yes" Then
		/// 					DirectCast(pdfChunk, PdfPCell).BackgroundColor = New iTextSharp.text.Color(&amp;H882D)
		/// 				ElseIf xmlNode.InnerText.StartsWith("Incom") Then
		/// 					DirectCast(pdfChunk, PdfPCell).BorderWidthLeft = 1
		/// 					DirectCast(pdfChunk, PdfPCell).BorderWidthRight = 2
		/// 					DirectCast(pdfChunk, PdfPCell).BorderWidthTop = 1
		/// 					DirectCast(pdfChunk, PdfPCell).BorderWidthBottom = 2
		///
		/// 					DirectCast(pdfChunk, PdfPCell).BorderColorLeft = New iTextSharp.text.Color(&amp;H882D)
		/// 					DirectCast(pdfChunk, PdfPCell).BorderColorRight = New iTextSharp.text.Color(&amp;H882D)
		/// 					DirectCast(pdfChunk, PdfPCell).BorderColorTop = New iTextSharp.text.Color(&amp;H882D)
		/// 					DirectCast(pdfChunk, PdfPCell).BorderColorBottom = New iTextSharp.text.Color(&amp;H882D)
		/// 				ElseIf xmlNode.InnerText.StartsWith("Incor") Then
		/// 					DirectCast(pdfChunk, PdfPCell).BorderWidthLeft = 1
		/// 					DirectCast(pdfChunk, PdfPCell).BorderWidthRight = 2
		/// 					DirectCast(pdfChunk, PdfPCell).BorderWidthTop = 1
		/// 					DirectCast(pdfChunk, PdfPCell).BorderWidthBottom = 2
		///
		/// 					DirectCast(pdfChunk, PdfPCell).BorderColorLeft = New iTextSharp.text.Color(&amp;HCB000F)
		/// 					DirectCast(pdfChunk, PdfPCell).BorderColorRight = New iTextSharp.text.Color(&amp;HCB000F)
		/// 					DirectCast(pdfChunk, PdfPCell).BorderColorTop = New iTextSharp.text.Color(&amp;HCB000F)
		/// 					DirectCast(pdfChunk, PdfPCell).BorderColorBottom = New iTextSharp.text.Color(&amp;HCB000F)
		/// 				End If
		/// 			End If
		/// 		ElseIf TypeOf pdfChunk Is PdfPTable Then
		/// 			DirectCast(pdfChunk, PdfPTable).SetWidthPercentage(New Single() {40, 20, 20, 20, 20, 20, _
		/// 			 20, 20, 20, 20, 30, 30, _
		/// 			 30, 30, 30, 30, 30, 50}, PageSize.A4)
		/// 		ElseIf TypeOf pdfChunk Is Anchor Then
		/// 			DirectCast(pdfChunk, Anchor).Font.Color = iTextSharp.text.Color.BLUE
		/// 			DirectCast(pdfChunk, Anchor).Font.SetStyle(iTextSharp.text.Font.BOLD Or iTextSharp.text.Font.UNDERLINE)
		/// 		End If
		///
		/// 		Return pdfChunk
		/// 	End Function
		///
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim conv As New HtmlToPdf
		///
		/// 		conv.OnConvertXmlNodeToPdf = New ConvertXmlNodeToPdfDelegate(AddressOf ProcessDelegate)
		///
		/// 		FontFactory.RegisterDirectory(Environment.SystemDirectory &amp; "\..\Fonts")
		/// 		conv.DefaultFont = FontFactory.GetFont("Arial", "windows-1252", True, 5, iTextSharp.text.Font.NORMAL)
		///
		/// 		' Uncomment to change page size from default A4 format.
		///
		/// 		'conv.PageRectangle = PageSize.A3
		/// 		'conv.PageRectangle = New iTextSharp.text.Rectangle(500, 400)
		///
		/// 		' Save .pdf file to disk.
		/// 		conv.ConvertFile("C:\Temp\table1.html", "C:\Temp\table1.pdf")
		///
		/// 		' To send .pdf file as message attachment uncomment the following block of code.
		///
		/// 		'Dim memStream As New MemoryStream()
		/// 		'conv.ConvertFile("C:\Temp\table1.html", memStream)
		///
		/// 		'Dim msg As New MailMessage()
		///
		/// 		'msg.From = New EmailAddress("bill1@domain1.com", "Bill Goodwin")
		/// 		'msg.[To].AddFromString("John Smith &lt;john@host.com&gt;")
		/// 		'msg.Subject = "Comparison table 1"
		/// 		'msg.BodyPlainText = "See attached table"
		///
		/// 		'memStream.Position = 0
		/// 		'msg.Attachments.Add(memStream, "table1.pdf", Nothing, "application/pdf", Nothing, NewAttachmentOptions.None, _
		/// 		' MailTransferEncoding.Base64)
		///
		/// 		'Dim mailer As New Smtp()
		///
		/// 		'mailer.SmtpServers.Add("smtp.domain1.com", "jdoe", "secret")
		///
		/// 		'mailer.Message = msg
		///
		/// 		'mailer.Send()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x060000C0 RID: 192 RVA: 0x000066EB File Offset: 0x000056EB
		public HtmlToPdf()
			: this(null)
		{
		}

		/// <summary>
		/// Creates and unlocks an instance of <see cref="T:MailBee.Pdf.HtmlToPdf" /> class.
		/// </summary>
		/// <param name="licenseKey">The license key. Can be a null reference (<b>Nothing</b> in Visual Basic) in case
		/// if the product is already unlocked (the license key was specified in app.config, web.config, Windows registry, or
		/// in <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property).</param>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET PDF not licensed and the supplied license key is invalid.</exception>
		// Token: 0x060000C1 RID: 193 RVA: 0x000066F4 File Offset: 0x000056F4
		public HtmlToPdf(string licenseKey)
		{
			HtmlToPdf.a(licenseKey);
			this.a = new global::a.c.s();
		}

		/// <summary>Creates an instance of <see cref="T:MailBee.Pdf.HtmlToPdf" /> class for use with international charsets.</summary>
		/// <param name="autodetectSourceEncoding">
		/// If <b>true</b>, MailBee will try to detect the encoding of the source HTML input from META tag first;
		/// otherwise, MailBee will always use <paramref name="sourceEncoding" /> even if the encoding is specified
		/// directly in the source HTML with META tag.
		/// </param>
		/// <param name="sourceEncoding">
		/// Denotes the encoding of the input HTML or plain-text, or if a null reference (<b>Nothing</b> in Visual Basic),
		/// MailBee will use the default encoding of the current system. However, if <paramref name="autodetectSourceEncoding" /> set to <b>true</b>,
		/// MailBee will try to auto-detect the source encoding and will fall back to <paramref name="sourceEncoding" /> only if META tag
		/// is missing or does not contain charset declaration. 
		/// </param>
		/// <param name="pdfCharset">The charset name for the default output font. UTF-8, UTF-7 as long as any other Unicode charsets are <b>not</b> allowed.
		/// If a null reference, will detect the output charset from the input encoding (which in turn can be autodetected, can be system's default, or can be manually set).
		/// </param>
		/// <param name="systemFontsFolder">The path to the Windows fonts folder. If a null reference, system fonts won't be available.</param>
		/// <remarks>
		/// <para>This overload contains extra parameters which let you create PDF documents in non-English languages like Turkish, Hebrew, Cyrillic, and a few others.
		/// It also lets you use Windows fonts in addition to the built-in fonts which come with the library.</para>
		/// <para>The default built-in fonts support only "windows-1252" charset which covers English and other Western European languages.
		/// If you need more languages or more fonts, you'll need to enable Windows fonts. Make sure that your application has permissions to read the fonts folder.
		/// Because this folder resides in Windows folder (somewhat like "C:\WINDOWS\Fonts") and your application may have limited access to it, you may need
		/// to copy the fonts you need to a separate folder which your application can read. This may be especially important for web applications.</para>
		/// <para>To refer Windows fonts folder (assuming your application has permissions to read its contents), use <c>Environment.SystemDirectory + @"\..\Fonts"</c> in C# or
		/// <c>Environment.SystemDirectory &amp; "\..\Fonts"</c> in VB.</para>
		/// <para><paramref name="autodetectSourceEncoding" /> and <paramref name="sourceEncoding" /> parameters lets you specify the encoding of the source data or auto-detect it if possible.
		/// <paramref name="pdfCharset" /> parameter denotes the charset name of the encoding which will be used to produce the PDF document (such as "windows-1252", etc). Internally,
		/// this value is used to pick up the correct font to load. Currently, the component supports charsets specified as <c>windows-125x</c> (such as "windows-1251"). Charsets which cannot be specified this way
		/// are not yet supported (this includes Far East languages like Chinese and Japanese). Also, the component does not yet support right-to-left languages (Hebrew and Arabic).</para>
		/// <para>In fact, <paramref name="pdfCharset" /> and <paramref name="systemFontsFolder" /> parameters specify how <see cref="P:MailBee.Pdf.HtmlToPdf.DefaultFont" /> is created.
		/// MailBee uses <paramref name="systemFontsFolder" /> when calling <c>iTextSharp.text.FontFactory.RegisterDirectory</c> and passes
		/// <paramref name="pdfCharset" /> as second parameter when calling <c>iTextSharp.text.FontFactory.GetFont</c>.</para>
		/// <para>The <see cref="M:MailBee.Pdf.HtmlToPdf.#ctor">HtmlToPdf()</see> overload of this constructor is equivalent to <c>HtmlToPdf(true, Encoding.UTF8, null, null)</c> (in C# syntax).</para>
		/// <para>This overload requires the license key be already set (such as with <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property,
		/// app.config, web.config, or in Windows registry).</para>
		/// </remarks>
		/// <example>Examples are available in <see cref="M:MailBee.Pdf.HtmlToPdf.#ctor" /> topic.</example>
		// Token: 0x060000C2 RID: 194 RVA: 0x0000670D File Offset: 0x0000570D
		public HtmlToPdf(bool autodetectSourceEncoding, Encoding sourceEncoding, string pdfCharset, string systemFontsFolder)
		{
			HtmlToPdf.a(null);
			this.a = new global::a.c.s(autodetectSourceEncoding, sourceEncoding, pdfCharset, systemFontsFolder);
		}

		/// <summary>
		/// Gets or sets page size of .pdf document as <b>iTextSharp.text.Rectangle</b> object.
		/// </summary>
		/// <value>The default value is <b>iTextSharp.text.PageSize.A4</b>.</value>
		/// <remarks>This property can be assigned with either <b>iTextSharp.text.Rectangle</b> constructor
		/// or <b>iTextSharp.text.PageSize</b> predefined constants.
		/// </remarks>
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00006739 File Offset: 0x00005739
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x0000672B File Offset: 0x0000572B
		[CLSCompliant(false)]
		public Rectangle PageRectangle
		{
			get
			{
				return this.a.m();
			}
			set
			{
				this.a.a(value);
			}
		}

		/// <summary>
		/// Gets or sets default font for creating .pdf document with specified name or filename,
		/// encoding and size as <b>iTextSharp.text.Font</b> object.
		/// </summary>
		/// <value>The default font is "Helvetica" with size 8 and normal style.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="value" /> is a null reference (<b>Nothing</b> in Visual Basic).
		/// </exception>
		/// <remarks>
		/// <para>
		/// iTextSharp library contains the following fonts inside, which can be loaded by name:
		/// <ul>
		/// <li>Courier-Bold</li>
		/// <li>Courier-BoldOblique</li>
		/// <li>Courier-Oblique</li>
		/// <li>Courier</li>
		/// <li>Helvetica-Bold</li>
		/// <li>Helvetica-BoldOblique</li>
		/// <li>Helvetica-Oblique</li>
		/// <li>Helvetica</li>
		/// <li>Symbol</li>
		/// <li>Times-Bold</li>
		/// <li>Times-BoldItalic</li>
		/// <li>Times-Italic</li>
		/// <li>Times-Roman</li>
		/// <li>ZapfDingbats</li>
		/// </ul>
		/// </para>
		/// <para>The internal fonts do not support multi-language encoding and thus the user should load
		/// the font which has proper encoding manually.</para>
		/// <para>
		/// This property can be assigned in the following ways:
		/// </para>
		/// <code>
		/// DefaultFont = FontFactory.GetFont("Helvetica", _defaultFontSize, iTextSharp.text.Font.NORMAL);
		/// </code>
		/// or
		/// <code>
		/// FontFactory.RegisterDirectory(Environment.SystemDirectory + @"\..\Fonts");
		/// DefaultFont = FontFactory.GetFont("Arial", "windows-1255", <span style="color: blue;">true</span>, (<span style="color: blue;">float</span>)10, iTextSharp.text.Font.ITALIC);
		/// </code>
		/// or
		/// <code>
		/// BaseFont baseFont = BaseFont.CreateFont(@"C:\WINDOWS\Fonts\Arial.ttf", BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
		/// DefaultFont = <span style="color: blue;">new</span> iTextSharp.text.Font(baseFont, iTextSharp.text.Font.DEFAULTSIZE, iTextSharp.text.Font.NORMAL);
		/// </code>
		/// </remarks>
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00006746 File Offset: 0x00005746
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00006753 File Offset: 0x00005753
		[CLSCompliant(false)]
		public Font DefaultFont
		{
			get
			{
				return this.a.o();
			}
			set
			{
				this.a.b(value);
			}
		}

		/// <summary>
		/// Gets or sets font size for the internal default font.
		/// </summary>
		/// <value>The default value is 8.</value>
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x0000676F File Offset: 0x0000576F
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00006761 File Offset: 0x00005761
		[CLSCompliant(false)]
		public float DefaultFontSize
		{
			get
			{
				return this.a.b();
			}
			set
			{
				this.a.a(value);
			}
		}

		/// <summary>
		/// Gets or sets the application-supplied method for fine-tuning of source to PDF conversion.
		/// </summary>
		/// <value>The reference to the delegate to be called in case of source to PDF conversion (where the source is HTML, XHTML, plain-text),
		/// or a null reference (<b>Nothing</b> in Visual Basic) if the delegate is not set.</value>
		/// <remarks>
		/// <para>The ultimate source for the converter is XMLized XHTML as it's a well-structured XML document.
		/// For instance, when you convert HTML into PDF, the component first creates
		/// XML version of that HTML (actually, XHTML with XML headers) and then applies XML-to-PDF conversion. That XML is a tree of nodes which then get converted into PDF.</para>
		/// Whenever an XML node is about to be converted to PDF, this delegate is called so that you can
		/// adjust how the corresponding PDF node will be generated. Refer to <see cref="T:MailBee.Pdf.PdfSourceType" /> topic for details.</remarks>
		/// <example>See 2nd sample in <see cref="M:MailBee.Pdf.HtmlToPdf.#ctor" /> topic for example.</example>
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000CA RID: 202 RVA: 0x0000678A File Offset: 0x0000578A
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x0000677C File Offset: 0x0000577C
		[CLSCompliant(false)]
		public ConvertXmlNodeToPdfDelegate OnConvertXmlNodeToPdf
		{
			get
			{
				return this.a.h();
			}
			set
			{
				this.a.a(value);
			}
		}

		/// <summary>
		/// Gets or sets the application-supplied method for changing path or URI or URL to the image.
		/// </summary>
		/// <value>The reference to the delegate to be called in case of image processing,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if the delegate is not set.</value>
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000CC RID: 204 RVA: 0x000067A5 File Offset: 0x000057A5
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00006797 File Offset: 0x00005797
		public ProcessImagePathDelegate OnProcessImagePath
		{
			get
			{
				return this.a.r();
			}
			set
			{
				this.a.a(value);
			}
		}

		/// <summary>
		/// Enables conversion of colored HTML document to black and white PDF document.
		/// </summary>
		/// <value>
		/// <b>true</b> if the output .pdf file should be converted to black-and-white style;
		/// otherwise, <b>false</b>.
		/// The default value is <b>false</b>.
		/// </value>
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000CE RID: 206 RVA: 0x000067C0 File Offset: 0x000057C0
		// (set) Token: 0x060000CD RID: 205 RVA: 0x000067B2 File Offset: 0x000057B2
		public bool UseBlackAndWhiteStyle
		{
			get
			{
				return this.a.f();
			}
			set
			{
				this.a.a(value);
			}
		}

		/// <summary>
		/// Gets or sets the format of the input data for the conversion. 
		/// </summary>
		/// <value>The default value is <see cref="F:MailBee.Pdf.PdfSourceType.Html" />.</value>
		/// <remarks>
		/// <para>Set this property to <see cref="F:MailBee.Pdf.PdfSourceType.Text" /> if the input is plain-text.</para>
		/// <para>If this value is <see cref="F:MailBee.Pdf.PdfSourceType.Xhtml" />, you must guarantee that the input contains well-formed XHTML within XML container.
		/// HtmlAgilityPack will not be used to convert input HTML into XML with XHTML contents, and MailBee will directly pass this XML to
		/// the PDF generator. See <see cref="T:MailBee.Pdf.PdfSourceType" /> topic for details.</para>
		/// </remarks>
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x000067DB File Offset: 0x000057DB
		// (set) Token: 0x060000CF RID: 207 RVA: 0x000067CD File Offset: 0x000057CD
		public PdfSourceType SourceType
		{
			get
			{
				return this.a.q();
			}
			set
			{
				this.a.a(value);
			}
		}

		/// <overloads>Converts HTML or plain-text to the PDF format.</overloads>
		/// <summary>
		/// Writes an HTML or plain-text string into a stream in PDF format.
		/// <seealso cref="P:MailBee.Pdf.HtmlToPdf.SourceType" />
		/// </summary>
		/// <param name="source">The input string containing HTML or plain-text data.</param>
		/// <param name="outputStream">The output stream to write .pdf data into.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="source" /> or <paramref name="outputStream" />
		/// is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">A stream error occurred.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		/// <remarks>
		/// <para>If <see cref="P:MailBee.Pdf.HtmlToPdf.SourceType" /> is <see cref="F:MailBee.Pdf.PdfSourceType.Html" /> (default value),
		/// the input is considered HTML; if <see cref="P:MailBee.Pdf.HtmlToPdf.SourceType" /> is <see cref="F:MailBee.Pdf.PdfSourceType.Text" />
		/// the input is considered plain text; otherwise, XMLized XHTML.</para>
		/// <para>If your source is <see cref="P:MailBee.Mime.MailMessage.BodyHtmlText" /> and the message contains
		/// embedded pictures, you need to save them first (like in the example below).</para>
		/// </remarks>
		/// <example>
		/// This example loads an e-mail from file (we assume it's HTML e-mail), saves all embedded pictures (if any)
		/// into a temporary folder it creates, then generates a PDF file and removes the temp folder.
		/// <code lang="C#">
		/// using System;
		/// using System.IO;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.Pdf;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Temp\source.eml");
		/// 		HtmlToPdf htmlConv = new HtmlToPdf();
		/// 		FileStream fsPdf = new FileStream(@"C:\Temp\result.pdf", FileMode.Create);
		/// 		msg.Parser.WorkingFolder = System.IO.Path.GetTempPath();
		/// 		try
		/// 		{
		/// 			string htmlWithRealImgLinks = msg.GetHtmlAndSaveRelatedFiles(null, VirtualMappingType.NonWeb,
		/// 				MessageFolderBehavior.CreateAndDelete);
		/// 			htmlConv.Convert(htmlWithRealImgLinks, fsPdf);
		/// 		}
		/// 		finally
		/// 		{
		/// 			fsPdf.Close();
		/// 			msg.Dispose();
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System.IO
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.Pdf
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	Shared Sub Main(args As String())
		/// 		Dim msg As New MailMessage()
		/// 		msg.LoadMessage("C:\Temp\0.eml")
		/// 		Dim htmlConv As New HtmlToPdf()
		/// 		Dim fsPdf As New FileStream("C:\Temp\result.pdf", FileMode.Create)
		/// 		msg.Parser.WorkingFolder = System.IO.Path.GetTempPath()
		/// 		Try
		/// 			Dim htmlWithRealImgLinks As String = msg.GetHtmlAndSaveRelatedFiles(Nothing, _
		/// 				VirtualMappingType.NonWeb, MessageFolderBehavior.CreateAndDelete)
		/// 			htmlConv.Convert(htmlWithRealImgLinks, fsPdf)
		/// 		Finally
		/// 			fsPdf.Close()
		/// 			msg.Dispose()
		/// 		End Try
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x060000D1 RID: 209 RVA: 0x000067E8 File Offset: 0x000057E8
		public void Convert(string source, Stream outputStream)
		{
			this.a.b(source, outputStream);
		}

		/// <summary>
		/// Writes an HTML or plain-text string into the file in PDF format.
		/// <seealso cref="P:MailBee.Pdf.HtmlToPdf.SourceType" />
		/// </summary>
		/// <param name="source">The input string containing HTML or plain-text data.</param>
		/// <param name="pdfFile">The filename to write .pdf data into.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="source" /> or <paramref name="pdfFile" />
		/// is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">A stream error occurred.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		/// <remarks>
		/// <para>If <see cref="P:MailBee.Pdf.HtmlToPdf.SourceType" /> is <see cref="F:MailBee.Pdf.PdfSourceType.Html" /> (default value),
		/// the input is considered HTML; if <see cref="P:MailBee.Pdf.HtmlToPdf.SourceType" /> is <see cref="F:MailBee.Pdf.PdfSourceType.Text" />
		/// the input is considered plain-text; otherwise, XMLized XHTML.</para>
		/// <para>If your source is <see cref="P:MailBee.Mime.MailMessage.BodyHtmlText" /> and the message contains
		/// embedded pictures, you need to save them first (like in the example below).</para>
		/// </remarks>
		/// <example>
		/// This example loads an e-mail from file (we assume it's HTML e-mail), saves all embedded pictures (if any)
		/// into a temporary folder it creates, then generates a PDF file and removes the temp folder.
		/// <code lang="C#">
		/// using System;
		/// using System.IO;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.Pdf;
		/// using MailBee.SmtpMail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Temp\source.eml");
		/// 		HtmlToPdf htmlConv = new HtmlToPdf();
		/// 		msg.Parser.WorkingFolder = Path.GetTempPath();
		/// 		try
		/// 		{
		/// 			string htmlWithRealImgLinks = msg.GetHtmlAndSaveRelatedFiles(null, VirtualMappingType.NonWeb,
		/// 				MessageFolderBehavior.CreateAndDelete);
		/// 			htmlConv.Convert(htmlWithRealImgLinks, @"C:\Temp\result.pdf");
		/// 		}
		/// 		finally
		/// 		{
		/// 			msg.Dispose();
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System.IO
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.Pdf
		/// Imports MailBee.SmtpMail
		///
		/// Class Sample
		/// 	Shared Sub Main(args As String())
		/// 		Dim msg As New MailMessage()
		/// 		msg.LoadMessage("C:\Temp\source.eml")
		/// 		Dim htmlConv As New HtmlToPdf()
		/// 		msg.Parser.WorkingFolder = Path.GetTempPath()
		/// 		Try
		/// 			Dim htmlWithRealImgLinks As String = msg.GetHtmlAndSaveRelatedFiles(Nothing, _
		/// 				VirtualMappingType.NonWeb, MessageFolderBehavior.CreateAndDelete)
		/// 			htmlConv.Convert(htmlWithRealImgLinks, "C:\Temp\result.pdf")
		/// 		Finally
		/// 			msg.Dispose()
		/// 		End Try
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x060000D2 RID: 210 RVA: 0x000067F7 File Offset: 0x000057F7
		public void Convert(string source, string pdfFile)
		{
			this.a.b(source, pdfFile);
		}

		/// <summary>
		/// Writes an HTML or plain-text string into a stream in PDF format.
		/// <seealso cref="P:MailBee.Pdf.HtmlToPdf.SourceType" />
		/// </summary>
		/// <param name="sourceStream">The input stream containing HTML or plain-text data.</param>
		/// <param name="outputStream">The output stream to write .pdf data into.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="sourceStream" /> or <paramref name="outputStream" />
		/// is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">A stream error occurred.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		/// <remarks>If <see cref="P:MailBee.Pdf.HtmlToPdf.SourceType" /> is <see cref="F:MailBee.Pdf.PdfSourceType.Html" /> (default value),
		/// the input is considered HTML; if <see cref="P:MailBee.Pdf.HtmlToPdf.SourceType" /> is <see cref="F:MailBee.Pdf.PdfSourceType.Text" />
		/// the input is considered plain text; otherwise, XMLized XHTML.</remarks>
		/// <example>See <see cref="M:MailBee.Pdf.HtmlToPdf.#ctor" /> topic for examples.</example>
		// Token: 0x060000D3 RID: 211 RVA: 0x00006806 File Offset: 0x00005806
		public void Convert(Stream sourceStream, Stream outputStream)
		{
			this.a.a(sourceStream, outputStream);
		}

		/// <summary>
		/// Writes an HTML or plain-text string into the file in PDF format.
		/// <seealso cref="P:MailBee.Pdf.HtmlToPdf.SourceType" />
		/// </summary>
		/// <param name="sourceStream">The input stream containing HTML or plain-text data.</param>
		/// <param name="pdfFile">The filename to write .pdf data into.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="sourceStream" /> or <paramref name="pdfFile" />
		/// is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">A stream error occurred.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		/// <remarks>If <see cref="P:MailBee.Pdf.HtmlToPdf.SourceType" /> is <see cref="F:MailBee.Pdf.PdfSourceType.Html" /> (default value),
		/// the input is considered HTML; if <see cref="P:MailBee.Pdf.HtmlToPdf.SourceType" /> is <see cref="F:MailBee.Pdf.PdfSourceType.Text" />
		/// the input is considered plain text; otherwise, XMLized XHTML.</remarks>
		/// <example>See <see cref="M:MailBee.Pdf.HtmlToPdf.#ctor" /> topic for examples.</example>
		// Token: 0x060000D4 RID: 212 RVA: 0x00006815 File Offset: 0x00005815
		public void Convert(Stream sourceStream, string pdfFile)
		{
			this.a.a(sourceStream, pdfFile);
		}

		/// <summary>
		/// Converts HTML, plain text or XML document denoted by the specified URI into the stream in PDF format.
		/// <seealso cref="P:MailBee.Pdf.HtmlToPdf.SourceType" />
		/// </summary>
		/// <param name="sourceUri">An <see cref="T:System.Uri" /> object with address of web page
		/// containing HTML or plain-text data.</param>
		/// <param name="outputStream">The output stream to write .pdf data into.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="sourceUri" /> or <paramref name="outputStream" />
		/// is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">A stream error occurred.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		/// <exception cref="T:MailBee.MailBeeWebException">HTTP connection error occurred.</exception>
		/// <remarks>If <see cref="P:MailBee.Pdf.HtmlToPdf.SourceType" /> is <see cref="F:MailBee.Pdf.PdfSourceType.Html" /> (default value),
		/// the input is considered HTML; if <see cref="P:MailBee.Pdf.HtmlToPdf.SourceType" /> is <see cref="F:MailBee.Pdf.PdfSourceType.Text" />
		/// the input is considered plain text; otherwise, XMLized XHTML.</remarks>
		/// <example>See <see cref="M:MailBee.Pdf.HtmlToPdf.#ctor" /> topic for examples.</example>
		// Token: 0x060000D5 RID: 213 RVA: 0x00006824 File Offset: 0x00005824
		public void Convert(Uri sourceUri, Stream outputStream)
		{
			this.a.a(sourceUri, outputStream);
		}

		/// <summary>
		/// Converts HTML, plain text or XML document denoted by the specified URI into the file in PDF format.
		/// <seealso cref="P:MailBee.Pdf.HtmlToPdf.SourceType" />
		/// </summary>
		/// <param name="sourceUri">An <see cref="T:System.Uri" /> oject with address of web page
		/// containing HTML or plain-text data.</param>
		/// <param name="pdfFile">The filename to write .pdf data into.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="sourceUri" /> or <paramref name="pdfFile" />
		/// is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">A stream error occurred.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		/// <exception cref="T:MailBee.MailBeeWebException">HTTP connection error occurred.</exception>
		/// <remarks>If <see cref="P:MailBee.Pdf.HtmlToPdf.SourceType" /> is <see cref="F:MailBee.Pdf.PdfSourceType.Html" /> (default value),
		/// the input is considered HTML; if <see cref="P:MailBee.Pdf.HtmlToPdf.SourceType" /> is <see cref="F:MailBee.Pdf.PdfSourceType.Text" />
		/// the input is considered plain-text; otherwise, XMLized XHTML.</remarks>
		/// <example>See <see cref="M:MailBee.Pdf.HtmlToPdf.#ctor" /> topic for examples.</example>
		// Token: 0x060000D6 RID: 214 RVA: 0x00006833 File Offset: 0x00005833
		public void Convert(Uri sourceUri, string pdfFile)
		{
			this.a.a(sourceUri, pdfFile);
		}

		/// <overloads>Converts file with HTML or plain-text to the PDF format.</overloads>
		/// <summary>
		/// Writes the file with HTML or plain-text string into a stream in PDF format.
		/// <seealso cref="P:MailBee.Pdf.HtmlToPdf.SourceType" />
		/// </summary>
		/// <param name="sourceFile">The path to the file containing HTML or plain-text data.</param>
		/// <param name="outputStream">The output stream to write .pdf data into.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="sourceFile" /> or <paramref name="outputStream" />
		/// is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">A stream error occurred.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		/// <remarks>If <see cref="P:MailBee.Pdf.HtmlToPdf.SourceType" /> is <see cref="F:MailBee.Pdf.PdfSourceType.Html" /> (default value),
		/// the input is considered HTML; if <see cref="P:MailBee.Pdf.HtmlToPdf.SourceType" /> is <see cref="F:MailBee.Pdf.PdfSourceType.Text" />
		/// the input is considered plain-text; otherwise, XMLized XHTML.</remarks>
		/// <example>See <see cref="M:MailBee.Pdf.HtmlToPdf.#ctor" /> topic for examples.</example>
		// Token: 0x060000D7 RID: 215 RVA: 0x00006842 File Offset: 0x00005842
		public void ConvertFile(string sourceFile, Stream outputStream)
		{
			this.a.a(sourceFile, outputStream);
		}

		/// <summary>
		/// Writes the file with HTML or plain-text string into the file in PDF format.
		/// <seealso cref="P:MailBee.Pdf.HtmlToPdf.SourceType" />
		/// </summary>
		/// <param name="sourceFile">The path to the file containing HTML or plain-text data.</param>
		/// <param name="pdfFile">The filename to write .pdf data into.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="sourceFile" /> or <paramref name="pdfFile" />
		/// is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">A stream error occurred.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		/// <remarks>If <see cref="P:MailBee.Pdf.HtmlToPdf.SourceType" /> is <see cref="F:MailBee.Pdf.PdfSourceType.Html" /> (default value),
		/// the input is considered HTML; if <see cref="P:MailBee.Pdf.HtmlToPdf.SourceType" /> is <see cref="F:MailBee.Pdf.PdfSourceType.Text" />
		/// the input is considered plain text; otherwise, XMLized XHTML.</remarks>
		/// <example>See <see cref="M:MailBee.Pdf.HtmlToPdf.#ctor" /> topic for examples.</example>
		// Token: 0x060000D8 RID: 216 RVA: 0x00006851 File Offset: 0x00005851
		public void ConvertFile(string sourceFile, string pdfFile)
		{
			this.a.a(sourceFile, pdfFile);
		}

		// Token: 0x04000064 RID: 100
		private global::a.c.s a;
	}
}
