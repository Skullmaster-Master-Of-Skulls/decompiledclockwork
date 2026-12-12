using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using a.i;

namespace MailBee.Mime
{
	/// <summary>
	/// Provides properties and methods which affect how the mail message is being parsed 
	/// from the raw data (MIME source) into the <see cref="T:MailBee.Mime.MailMessage" /> object properties and collections.
	/// <seealso cref="P:MailBee.Mime.MailMessage.Parser" />
	/// <seealso cref="P:MailBee.Mime.MailMessage.Builder" />
	/// </summary>
	/// <remarks>
	/// <para>The properties and methods of this object allow you to fine-tune the process of parsing the message,
	/// processing HTML body, creating plain-text from HTML, saving embedded pictures, etc.</para>
	/// <note><see cref="T:MailBee.Mime.MessageParserConfig" /> object cannot be used on its own. To access its members, the developer should use <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.</note>
	/// <para>If you need more advanced methods to post-process HTML body (such as to remove or block unsafe content like Javascript or external images),
	/// consider using <see cref="T:MailBee.Html.Processor" /> class and HTML processing rules (for instance, <see cref="M:MailBee.Html.RuleSet.GetSafeHtmlRules" />).</para>
	/// </remarks>
	/// <example>
	/// This sample creates a new message, tells MailBee parser to save the message as message.htm file (and related files if any)
	/// during parsing the message, and parses the message to make message.htm be saved.
	/// <note>The message will be parsed automatically if it was not yet parsed and the application requested any item of the message
	/// which can be obtained from parsed message only. For instance, reading <see cref="P:MailBee.Mime.MailMessage.Subject" /> property or accessing
	/// <see cref="P:MailBee.Mime.MailMessage.Attachments" /> collection will trigger the parser if the message was not parsed yet.
	/// However, in this sample we do not need any values of <see cref="T:MailBee.Mime.MailMessage" /> properties and thus we request parsing explicitly
	/// using <see cref="M:MailBee.Mime.MessageParserConfig.Apply" /> method.</note>
	/// <code lang="C#">
	/// using System;
	/// using MailBee;
	/// using MailBee.Pop3Mail;
	/// using MailBee.Mime;
	///
	/// class Sample
	/// {
	/// 	static void Main(string[] args)
	/// 	{
	/// 		// Download the first message from the mail server.
	/// 		MailMessage msg = Pop3.QuickDownloadMessage("mail.domain.com", "jdoe", "secret", 1);
	///
	/// 		// By default, MailBee does not store anything to disk during parsing messages.
	/// 		// Tell MailBee parser to save the message as message.htm file during parsing.
	/// 		msg.Parser.AutoSaveHtmlMode = HtmlMessageAutoSaving.SaveMessageHtmAndRelatedFiles;
	///
	/// 		// By default, MailBee does not create HTML version for plain-text messages. To
	/// 		// make sure the created message.htm will not be empty in the case of plain-text
	/// 		// message, tell MailBee to create HTML version (which will then be saved as
	/// 		// message.htm file). Thus, if the message does contain HTML version, it will be
	/// 		// used. If not, MailBee will generate it.
	/// 		msg.Parser.PlainToHtmlMode = PlainToHtmlAutoConvert.IfNoHtml;
	///
	/// 		// By default, message.htm would be saved in the current folder of the application.
	/// 		// Tell MailBee to save message.htm and related files into another location.
	/// 		msg.Parser.WorkingFolder = @"C:\Docs";
	///
	/// 		// Apply parsing and make message.htm file be saved. Alternatively, we could have
	/// 		// just called reading msg.Subject or similar property to trigger the parser.
	/// 		// However, it would not be elegant approach. Also, Apply method will make the
	/// 		// message get reparsed if it was already parsed. This is not used in the current
	/// 		// sample but can be helpful if you need to apply different parsing settings to
	/// 		// the same message.
	/// 		msg.Parser.Apply();
	///
	/// 		// Show the path of the folder where message.htm was saved.
	/// 		Console.WriteLine(msg.Parser.GetMessageFolder());
	/// 	}
	/// }
	/// </code>
	/// <code lang="VB">
	/// Imports System
	/// Imports MailBee
	/// Imports MailBee.Pop3Mail
	/// Imports MailBee.Mime
	///
	/// Class Sample
	/// 	Shared Sub Main(ByVal args() As String)
	/// 		' Download the first message from the mail server.
	/// 		Dim msg As MailMessage = Pop3.QuickDownloadMessage("mail.domain.com", "jdoe", "secret", 1)
	///
	/// 		' By default, MailBee does not store anything to disk during parsing messages.
	/// 		' Tell MailBee parser to save the message as message.htm file during parsing.
	/// 		msg.Parser.AutoSaveHtmlMode = HtmlMessageAutoSaving.SaveMessageHtmAndRelatedFiles
	///
	/// 		' By default, MailBee does not create HTML version for plain-text messages. To
	/// 		' make sure the created message.htm will not be empty in the case of plain-text
	/// 		' message, tell MailBee to create HTML version (which will then be saved as
	/// 		' message.htm file). Thus, if the message does contain HTML version, it will be
	/// 		' used. If not, MailBee will generate it.
	/// 		msg.Parser.PlainToHtmlMode = PlainToHtmlAutoConvert.IfNoHtml
	///
	/// 		' By default, message.htm would be saved in the current folder of the application.
	/// 		' Tell MailBee to save message.htm and related files into another location.
	/// 		msg.Parser.WorkingFolder = "C:\Docs"
	///
	/// 		' Apply parsing and make message.htm file be saved. Alternatively, we could have
	/// 		' just called reading msg.Subject or similar property to trigger the parser.
	/// 		' However, it would not be elegant approach. Also, Apply method will make the
	/// 		' message get reparsed if it was already parsed. This is not used in the current
	/// 		' sample but can be helpful if you need to apply different parsing settings to
	/// 		' the same message.
	/// 		msg.Parser.Apply()
	///
	/// 		' Show the path of the folder where message.htm was saved.
	/// 		Console.WriteLine(msg.Parser.GetMessageFolder())
	/// 	End Sub
	/// End Class
	/// </code>
	/// </example>
	// Token: 0x02000562 RID: 1378
	public class MessageParserConfig
	{
		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06002D5E RID: 11614 RVA: 0x000DAE80 File Offset: 0x000D9E80
		// (set) Token: 0x06002D5F RID: 11615 RVA: 0x000DAE88 File Offset: 0x000D9E88
		internal MailMessage Message
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		/// <summary>
		/// Gets or sets the options of processing &lt;A HREF&gt; tags in the HTML body.
		/// <seealso cref="P:MailBee.Mime.MessageParserConfig.AHRefSuffix" />
		/// <seealso cref="T:MailBee.Html.Processor" />
		/// </summary>
		/// <value>
		/// A set of flags specifying the attributes which should be removed from all &lt;A HREF&gt; tags.
		/// The default value is <see cref="F:MailBee.Mime.AHRefTagAttributes.None" />.
		/// </value>
		/// <remarks>
		/// <para>You can use this and <see cref="P:MailBee.Mime.MessageParserConfig.AHRefSuffix" /> properties together to decorate &lt;A HREF&gt; tags,
		/// for instance, remove <see cref="F:MailBee.Mime.AHRefTagAttributes.Target" /> attribute and add <i>target=_blank</i> to every
		/// &lt;A HREF&gt; tag to make links open in a new window.</para>
		/// <note><see cref="T:MailBee.Mime.MessageParserConfig" /> object cannot be used on its own. To access its members, the developer should use <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.</note>
		/// <para>If you need more advanced methods to post-process HTML body (such as to remove or block unsafe content like Javascript or external images),
		/// consider using <see cref="T:MailBee.Html.Processor" /> class and HTML processing rules (for instance, <see cref="M:MailBee.Html.RuleSet.GetSafeHtmlRules" />).</para>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and removes all <see cref="F:MailBee.Mime.AHRefTagAttributes.Onclick" /> attributes from
		/// all &lt;A HREF&gt; tags.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		/// msg.Parser.AHRefCleanup = AHRefTagAttributes.Onclick;
		/// msg.Parser.Apply();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		/// msg.Parser.AHRefCleanup = AHRefTagAttributes.Onclick
		/// msg.Parser.Apply()
		/// </code>
		/// </example>
		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06002D60 RID: 11616 RVA: 0x000DAE91 File Offset: 0x000D9E91
		// (set) Token: 0x06002D61 RID: 11617 RVA: 0x000DAE99 File Offset: 0x000D9E99
		public AHRefTagAttributes AHRefCleanup
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
				this.b = true;
			}
		}

		/// <summary>
		/// Gets or sets a string which should be added to all &lt;A HREF&gt; tags as their attribute.
		/// <seealso cref="P:MailBee.Mime.MessageParserConfig.AHRefCleanup" />
		/// </summary>
		/// <value>
		/// A string to be added to all &lt;A HREF&gt; tags as their attribute. The default value is an empty string
		/// (nothing gets added).
		/// </value>
		/// <remarks>
		/// <para>This and <see cref="P:MailBee.Mime.MessageParserConfig.AHRefCleanup" /> properties are usually used together.</para>
		/// <note><see cref="T:MailBee.Mime.MessageParserConfig" /> object cannot be used on its own. To access its members, the developer should use <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.</note>
		/// </remarks>
		/// <example>This sample loads the message from .EML file, removes <see cref="F:MailBee.Mime.AHRefTagAttributes.Target" /> attributes from
		/// all &lt;A HREF&gt; tags, and adds <i>target=_blank</i> instead. This will make all the links open in a new window.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		/// msg.Parser.AHRefCleanup = AHRefTagAttributes.Target;
		/// msg.Parser.AHRefSuffix = "target=_blank";
		/// msg.Parser.Apply();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		/// msg.Parser.AHRefCleanup = AHRefTagAttributes.Target
		/// msg.Parser.AHRefSuffix = "target=_blank"
		/// msg.Parser.Apply()
		/// </code>
		/// </example>
		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06002D62 RID: 11618 RVA: 0x000DAEA9 File Offset: 0x000D9EA9
		// (set) Token: 0x06002D63 RID: 11619 RVA: 0x000DAEB1 File Offset: 0x000D9EB1
		public string AHRefSuffix
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
				this.b = true;
			}
		}

		/// <summary>
		/// Gets or sets if (and how) the HTML body of the message should be saved to disk.
		/// <seealso cref="P:MailBee.Mime.MessageParserConfig.PlainToHtmlMode" />
		/// </summary>
		/// <value>
		/// The method of saving the HTML body of the message to disk during parsing the message.
		/// The default value is <see cref="F:MailBee.Mime.HtmlMessageAutoSaving.NoAutoSave" />.
		/// </value>
		/// <remarks>
		/// <para>This property makes it easier to get any HTML message as a file. You can also save the message as HTML file
		/// using <see cref="M:MailBee.Mime.MailMessage.SaveHtmlAndRelatedFiles(System.String)" /> method.</para>
		/// <para>To make plain-text messages be saved as HTML files as well, you should also set
		/// <see cref="P:MailBee.Mime.MessageParserConfig.PlainToHtmlMode" /> property value to <see cref="F:MailBee.Mime.PlainToHtmlAutoConvert.IfNoHtml" />.</para>
		/// <note><see cref="T:MailBee.Mime.MessageParserConfig" /> object cannot be used on its own. To access its members, the developer 
		/// should use <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.</note>
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Mime.MessageParserConfig" /> topic.
		/// </example>
		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06002D64 RID: 11620 RVA: 0x000DAEC1 File Offset: 0x000D9EC1
		// (set) Token: 0x06002D65 RID: 11621 RVA: 0x000DAEC9 File Offset: 0x000D9EC9
		public HtmlMessageAutoSaving AutoSaveHtmlMode
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
				this.b = true;
			}
		}

		/// <summary>
		/// Gets the object which controls charset conversions of string values of
		/// <see cref="T:MailBee.Mime.MailMessage" /> properties when these values are returned to the application.
		/// </summary>
		/// <value>A reference to the <see cref="T:MailBee.Mime.StringConversionConfig" /> instance which provides access to the settings
		/// which controls charset conversions of string values of
		/// <see cref="T:MailBee.Mime.MailMessage" /> properties when these values are returned to the application.</value>
		/// <remarks>
		/// <para>This property is for advanced use.</para>
		/// <para>
		/// By default, all returned strings are Unicode. This property allows the developer to make returned
		/// strings be represented in any charset. This may be useful for web applications which do not use UTF-8.
		/// WinForms and console applications (and UTF-8 web applications) do not need to use this property.</para>
		/// <note><see cref="T:MailBee.Mime.MessageParserConfig" /> object cannot be used on its own. To access its members, the developer 
		/// should use <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.</note>
		/// </remarks>
		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06002D66 RID: 11622 RVA: 0x000DAED9 File Offset: 0x000D9ED9
		public StringConversionConfig CharsetConverter
		{
			get
			{
				return this.f;
			}
		}

		/// <summary>
		/// Gets or sets if (and how) &lt;META&gt; tags should be processed.
		/// </summary>
		/// <value>
		/// The method of processing &lt;META&gt; tags which contain charset information.
		/// The default value is <see cref="F:MailBee.Mime.CharsetMetaTagProcessing.DoNothing" />.
		/// </value>
		/// <remarks>
		/// <para>This property can be used to enable modification of &lt;META&gt; containing the charset specification of the HTML body.
		/// HTML messages often contain tags like <i>&lt;META content="xxxxxx; charset=xxxxxx"&gt;</i>. However, if the application displays everything
		/// in another charset (usually, UTF-8), this charset specification will no longer be valid. It's recommended to remove
		/// it from the body by setting <see cref="P:MailBee.Mime.MessageParserConfig.CharsetMetaTagMode" /> to <see cref="F:MailBee.Mime.CharsetMetaTagProcessing.RemoveCharsetMetaTag" />
		/// before the message gets parsed. When no charset is specified in &lt;META&gt; tag, the client browser will obtain it from the web page
		/// header where it will already be correctly specified by ASP.NET engine.</para>
		/// <note><see cref="T:MailBee.Mime.MessageParserConfig" /> object cannot be used on its own. To access its members, the developer should use <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.</note>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and sets the correct charset in META tag of the HTML body.
		/// Because it's not yet known which charset will be used to print the HTML body contents on the web page,
		/// <i>&lt;META content="xxxxxx; charset=xxxxxx"&gt;</i> tag will be simply removed. This is usually OK since the correct
		/// charset information will be available in the web page header.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		/// msg.Parser.CharsetMetaTagMode = CharsetMetaTagProcessing.SetCorrectCharset;
		/// msg.Parser.Apply();
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		/// msg.Parser.CharsetMetaTagMode = CharsetMetaTagProcessing.SetCorrectCharset
		/// msg.Parser.Apply()
		/// </code>
		/// </example>
		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06002D67 RID: 11623 RVA: 0x000DAEE1 File Offset: 0x000D9EE1
		// (set) Token: 0x06002D68 RID: 11624 RVA: 0x000DAEE9 File Offset: 0x000D9EE9
		public CharsetMetaTagProcessing CharsetMetaTagMode
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
				this.b = true;
			}
		}

		/// <summary>
		/// Enables MailBee to replace single Lf characters with CrLf when extracting the plain-text body during parsing the message.
		/// </summary>
		/// <value>If <b>true</b>, MailBee will replace single Lf (#10) with CrLf (#13#10); if <b>false</b>, MailBee will do not perform such replacement.
		/// The default value is <b>false</b>.</value>
		/// <remarks>
		/// <para>This is a resource-consuming operation. Enable this property only if you often get e-mails with Lf instead of CrLf and
		/// the container where you display the plain-text data does not understand Lf as a line break. For instance, the standard 
		/// control does not break the line when it encounters Lf without preceeding Cr, while <see cref="T:System.Windows.Forms.RichTextBox" /> does.</para>
		/// <para>If you know you need this conversion enabled, be sure to enable it BEFORE accessing any properties or methods of the downloaded message
		/// (i.e. before the message got parsed).</para>
		/// <para>This property affects only plain-text body. For HTML, the exact format of line breaks is not important.</para>
		/// <note><see cref="T:MailBee.Mime.MessageParserConfig" /> object cannot be used on its own. To access its members, the developer should use <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.</note>
		/// </remarks>
		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06002D69 RID: 11625 RVA: 0x000DAEF9 File Offset: 0x000D9EF9
		// (set) Token: 0x06002D6A RID: 11626 RVA: 0x000DAF01 File Offset: 0x000D9F01
		public bool FixCrLf
		{
			get
			{
				return this.h;
			}
			set
			{
				this.h = value;
			}
		}

		/// <summary>
		/// Indicates whether MailBee should return datetime values adjusted to UTC (GMT) timezone.
		/// </summary>
		/// <value>If <b>true</b>, all date properties such as <see cref="P:MailBee.Mime.MailMessage.Date" />, <see cref="P:MailBee.Mime.MailMessage.DateReceived" />, etc
		/// will return datetime values as UTC (GMT) time; if <b>false</b>, MailBee will return datetime values as local time.
		/// The default value is <b>false</b>.</value>
		/// <remarks>
		/// <para>If this property is set to <b>true</b>, all dates specified in mail message are returned as UTC.
		/// Otherwise, all dates are timezone-corrected to match local time of the computer running MailBee.</para>
		/// <para>This property has immediate effect. There is no need to re-parse the message (i.e. no need to call <see cref="M:MailBee.Mime.MessageParserConfig.Apply" /> method).</para>
		/// <note><see cref="T:MailBee.Mime.MessageParserConfig" /> object cannot be used on its own. To access its members, the developer should use <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.</note>
		/// </remarks>
		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06002D6B RID: 11627 RVA: 0x000DAF0A File Offset: 0x000D9F0A
		// (set) Token: 0x06002D6C RID: 11628 RVA: 0x000DAF12 File Offset: 0x000D9F12
		public bool DatesAsUtc
		{
			get
			{
				return this.i;
			}
			set
			{
				this.i = value;
			}
		}

		/// <summary>
		/// Gets or sets <see cref="T:System.Text.Encoding" /> to use when the charset is not specified in the e-mail message.
		/// </summary>
		/// <value>
		/// An <see cref="T:System.Text.Encoding" /> object specifying the charset to use
		/// during parsing the message for decoding message bytes into strings if the charset is not specifed in the message.
		/// The default value is <see cref="P:MailBee.Global.DefaultEncoding">Global.DefaultEncoding</see>.
		/// </value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><i>value</i> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// <see cref="T:MailBee.Mime.MessageParserConfig" /> object cannot be used on its own. To access its members, the developer should use <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.
		/// </remarks>
		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06002D6D RID: 11629 RVA: 0x000DAF1B File Offset: 0x000D9F1B
		// (set) Token: 0x06002D6E RID: 11630 RVA: 0x000DAF23 File Offset: 0x000D9F23
		public Encoding EncodingDefault
		{
			get
			{
				return this.j;
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				this.j = value;
			}
		}

		/// <summary>
		/// Gets or sets <see cref="T:System.Text.Encoding" /> to use for decoding the message headers and text body parts from bytes to strings.
		/// <seealso cref="P:MailBee.Global.DefaultEncoding" />
		/// </summary>
		/// <value>
		/// A <see cref="T:System.Text.Encoding" /> object specifying the charset to be used when decoding headers
		/// and text parts of the message from bytes to strings, or a null reference (<b>Nothing</b> in Visual Basic) 
		/// if the charset settings should be obtained from the message (if it contains the charset information) 
		/// or from <see cref="P:MailBee.Mime.MessageParserConfig.EncodingDefault" /> property (if the charset information is missing in the message).
		/// The default value is a null reference.
		/// </value>
		/// <remarks>
		/// If this property is not null, MailBee will use the specified encoding instead of the charset specified in the message
		/// or in <see cref="P:MailBee.Mime.MessageParserConfig.EncodingDefault" /> property. This can be useful if the charset information in the message is incorrect
		/// and the developer needs to manually override the charset specification.
		/// <note><see cref="T:MailBee.Mime.MessageParserConfig" /> object cannot be used on its own. To access its members, the developer should use <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.</note>
		/// </remarks>
		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06002D6F RID: 11631 RVA: 0x000DAF37 File Offset: 0x000D9F37
		// (set) Token: 0x06002D70 RID: 11632 RVA: 0x000DAF3F File Offset: 0x000D9F3F
		public Encoding EncodingOverride
		{
			get
			{
				return this.k;
			}
			set
			{
				this.k = value;
			}
		}

		/// <summary>
		/// Gets or sets whether the message headers should be returned as HTML.
		/// </summary>
		/// <value>
		/// <b>true</b> if the message headers should be returned in HTML-encoded form; <b>false</b> if they should be returned as-is.
		/// The default value is <b>false</b>.
		/// </value>
		/// <remarks>
		/// <para>
		/// If this property is set to <b>true</b>, all <see cref="T:MailBee.Mime.MailMessage" /> properties representing the message headers 
		/// (like <see cref="P:MailBee.Mime.MailMessage.RawHeader" />, <see cref="P:MailBee.Mime.MailMessage.To" />, <see cref="P:MailBee.Mime.MailMessage.From" />, <see cref="P:MailBee.Mime.MailMessage.Subject" />, etc)
		/// will return their values HTML encoded. For instance, <i>"&gt;"</i> will be returned as <i>"&amp;gt;"</i>.</para>
		/// <para>This can be useful when printing values of <see cref="T:MailBee.Mime.MailMessage" /> properties into HTML container (such as browser).</para>
		/// <para>This property has immediate effect. There is no need to ever call <see cref="M:MailBee.Mime.MessageParserConfig.Apply" /> after changing its value.</para>
		/// <note><see cref="T:MailBee.Mime.MessageParserConfig" /> object cannot be used on its own. To access its members, the developer should use <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.</note>
		/// </remarks>
		/// <example>This sample creates a new message, sets To field and displays its value both HTML-encoded and as-is.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.To.AsString = "John Doe &lt;jdoe@domain.com&gt;";
		/// Console.WriteLine("HTML Encoding off: " + msg.To.ToString());
		/// msg.Parser.HeadersAsHtml = true;
		/// Console.WriteLine("HTML Encoding on: " + msg.To.ToString());
		/// </code>
		/// <code lang="VB">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// msg.To.AsString = "John Doe &lt;jdoe@domain.com&gt;"
		/// Console.WriteLine("HTML Encoding off: " &amp; msg.To.ToString())
		/// msg.Parser.HeadersAsHtml = True
		/// Console.WriteLine("HTML Encoding on: " &amp; msg.To.ToString())
		/// </code>
		/// </example>
		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06002D71 RID: 11633 RVA: 0x000DAF48 File Offset: 0x000D9F48
		// (set) Token: 0x06002D72 RID: 11634 RVA: 0x000DAF50 File Offset: 0x000D9F50
		public bool HeadersAsHtml
		{
			get
			{
				return this.l;
			}
			set
			{
				this.l = value;
				this.b = true;
			}
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06002D73 RID: 11635 RVA: 0x000DAF60 File Offset: 0x000D9F60
		// (set) Token: 0x06002D74 RID: 11636 RVA: 0x000DAF68 File Offset: 0x000D9F68
		internal bool HeadersAsHtmlInternal
		{
			get
			{
				return this.l;
			}
			set
			{
				this.l = value;
			}
		}

		/// <summary>
		/// Gets or sets the mode which specifies if the HTML body should be automatically converted into the plain text.
		/// <seealso cref="T:MailBee.Mime.HtmlToPlainConvertOptions" />
		/// <seealso cref="T:MailBee.Mime.MailMessage" />
		/// </summary>
		/// <value>
		/// The mode which specifies the condition which triggers automatic conversion of HTML body into plain-text body during parsing the message.
		/// The default value is <see cref="F:MailBee.Mime.HtmlToPlainAutoConvert.Never" />.
		/// </value>
		/// <remarks>
		/// <para>Set this property value to <see cref="F:MailBee.Mime.HtmlToPlainAutoConvert.IfNoPlain" /> to tell MailBee to automatically generate plain-text version
		/// of HTML body if it's not available in the message.</para>
		/// <para>To set additional options of converting HTML into plain text, use <see cref="P:MailBee.Mime.MessageParserConfig.HtmlToPlainOptions" /> property.</para>
		/// <note><see cref="T:MailBee.Mime.MessageParserConfig" /> object cannot be used on its own. To access its members, the developer should use <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.</note>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and tells MailBee to automatically create plain-text version from HTML version if no plain-text version is available.
		/// Also, the conversion process is tuned so that the contents of ALT attributes of &lt;IMG&gt; tags would appear in the generated plain text.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		/// msg.Parser.HtmlToPlainMode = HtmlToPlainAutoConvert.IfNoPlain;
		/// msg.Parser.HtmlToPlainOptions = HtmlToPlainConvertOptions.AddImgAltText;
		/// Console.WriteLine(msg.BodyPlainText);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		/// msg.Parser.HtmlToPlainMode = HtmlToPlainAutoConvert.IfNoPlain
		/// msg.Parser.HtmlToPlainOptions = HtmlToPlainConvertOptions.AddImgAltText
		/// Console.WriteLine(msg.BodyPlainText)
		/// </code>
		/// </example>
		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06002D75 RID: 11637 RVA: 0x000DAF71 File Offset: 0x000D9F71
		// (set) Token: 0x06002D76 RID: 11638 RVA: 0x000DAF79 File Offset: 0x000D9F79
		public HtmlToPlainAutoConvert HtmlToPlainMode
		{
			get
			{
				return this.m;
			}
			set
			{
				this.m = value;
				this.b = true;
			}
		}

		/// <summary>
		/// Gets or sets the options which affect how the HTML body of the message gets converted into plain text.
		/// <seealso cref="P:MailBee.Mime.MessageParserConfig.HtmlToPlainMode" />
		/// </summary>
		/// <value>
		/// A set of flags which affect how the HTML body of the message gets converted into plain text.
		/// The default value is <see cref="F:MailBee.Mime.HtmlToPlainConvertOptions.None" />.
		/// </value>
		/// <remarks>
		/// Usually this property is used together with <see cref="P:MailBee.Mime.MessageParserConfig.HtmlToPlainMode" /> property.
		/// <note><see cref="T:MailBee.Mime.MessageParserConfig" /> object cannot be used on its own. To access its members, the developer should use 
		/// <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.</note>
		/// </remarks>
		/// <example>The example is available in <see cref="P:MailBee.Mime.MessageParserConfig.HtmlToPlainMode" /> topic.
		/// </example>
		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06002D77 RID: 11639 RVA: 0x000DAF89 File Offset: 0x000D9F89
		// (set) Token: 0x06002D78 RID: 11640 RVA: 0x000DAF91 File Offset: 0x000D9F91
		public HtmlToPlainConvertOptions HtmlToPlainOptions
		{
			get
			{
				return this.n;
			}
			set
			{
				this.n = value;
				this.b = true;
			}
		}

		/// <summary>
		/// Gets or sets the mode which specifies when the HTML part of the message should be converted into simple HTML (plain text converted into HTML).
		/// <seealso cref="P:MailBee.Mime.MessageParserConfig.HtmlToPlainMode" />
		/// </summary>
		/// <value>
		/// The mode specifying the condition which triggers automatic conversion of the HTML part of the message into simple HTML during parsing the message.
		/// The default value is <see cref="F:MailBee.Mime.HtmlToSimpleHtmlAutoConvert.Never" />.
		/// </value>
		/// <remarks>
		/// Simple HTML represenation can be useful if it's required to get plain-text version of HTML body but display this plain text
		/// in HTML container (such as browser). See <see cref="T:MailBee.Mime.HtmlToSimpleHtmlAutoConvert" /> topic for details.
		/// <note><see cref="T:MailBee.Mime.MessageParserConfig" /> object cannot be used on its own. To access its members, the developer should use <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.</note>
		/// </remarks>
		/// <example>This sample loads the message from .EML file, converts HTML body into simple HTML format,
		/// and displays it.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		/// msg.Parser.HtmlToSimpleHtmlMode = HtmlToSimpleHtmlAutoConvert.IfHtml;
		/// msg.Parser.HtmlToSimpleHtmlOptions = HtmlToSimpleHtmlConvertOptions.AddImgAltText;
		/// Console.WriteLine(msg.BodyHtmlText);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		/// msg.Parser.HtmlToSimpleHtmlMode = HtmlToSimpleHtmlAutoConvert.IfHtml
		/// msg.Parser.HtmlToSimpleHtmlOptions = HtmlToSimpleHtmlConvertOptions.AddImgAltText
		/// Console.WriteLine(msg.BodyHtmlText)
		/// </code>
		/// </example>
		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06002D79 RID: 11641 RVA: 0x000DAFA1 File Offset: 0x000D9FA1
		// (set) Token: 0x06002D7A RID: 11642 RVA: 0x000DAFA9 File Offset: 0x000D9FA9
		public HtmlToSimpleHtmlAutoConvert HtmlToSimpleHtmlMode
		{
			get
			{
				return this.o;
			}
			set
			{
				this.o = value;
				this.b = true;
			}
		}

		/// <summary>
		/// Gets or sets the options which affect how the HTML part of the message gets converted into simple HTML.
		/// <seealso cref="P:MailBee.Mime.MessageParserConfig.HtmlToSimpleHtmlMode" />
		/// </summary>
		/// <value>
		/// A set of flags which affect how the HTML part of the message gets converted into simple HTML.
		/// The default value is <see cref="F:MailBee.Mime.HtmlToSimpleHtmlConvertOptions.None" />.
		/// </value>
		/// <remarks>
		/// Usually, this property is used together with <see cref="P:MailBee.Mime.MessageParserConfig.HtmlToSimpleHtmlMode" /> property.
		/// <note><see cref="T:MailBee.Mime.MessageParserConfig" /> object cannot be used on its own. To access its members, the developer should use <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.</note>
		/// </remarks>
		/// <example>The example is available in <see cref="P:MailBee.Mime.MessageParserConfig.HtmlToSimpleHtmlMode" /> topic.
		/// </example>
		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06002D7B RID: 11643 RVA: 0x000DAFB9 File Offset: 0x000D9FB9
		// (set) Token: 0x06002D7C RID: 11644 RVA: 0x000DAFC1 File Offset: 0x000D9FC1
		public HtmlToSimpleHtmlConvertOptions HtmlToSimpleHtmlOptions
		{
			get
			{
				return this.p;
			}
			set
			{
				this.p = value;
				this.b = true;
			}
		}

		/// <summary>
		/// Gets or sets if only the headers of the message should be parsed.
		/// <seealso cref="P:MailBee.Mime.MailMessage.RawHeader" />
		/// </summary>
		/// <value>
		/// <b>true</b> if only the headers of the message should be parsed; otherwise, the entire message will be parsed.
		/// The default value is <b>false</b>.
		/// </value>
		/// <remarks>
		/// <para>Parsing the message header only can save resources and improve performance in the case if only the headers
		/// is everything needed at the current moment. When downloading the message from the mail server, you can use methods which
		/// get just message headers. But when loading the message from a file or any other source which is not a mail server,
		/// you should use <see cref="P:MailBee.Mime.MessageParserConfig.ParseHeaderOnly" /> for that.</para>
		/// <para>Unlike other properties of <see cref="T:MailBee.Mime.MessageParserConfig" /> object which can be set both before and after calling <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" />
		/// method, effect of <see cref="P:MailBee.Mime.MessageParserConfig.ParseHeaderOnly" /> differs depending on whether you called it BEFORE loading the message from a file (or stream) or AFTER.
		/// If you set <see cref="P:MailBee.Mime.MessageParserConfig.ParseHeaderOnly" /> BEFORE loading the message, the loading routine will not even load everything but the header from the file (or stream).
		/// If you set <see cref="P:MailBee.Mime.MessageParserConfig.ParseHeaderOnly" /> AFTER loading the message (but before accessing any of its properties which may trigger the parsing), the loading routine
		/// will already be completed to this moment and the entire message source will be read from the file (or stream); in this case, only the header of this message source will be parsed
		/// but the message source itself will be complete. For instance, you can then change <see cref="P:MailBee.Mime.MessageParserConfig.ParseHeaderOnly" /> value back to <b>false</b> and call <see cref="M:MailBee.Mime.MessageParserConfig.Apply" />
		/// to re-parse this message completely this time. For instance, you can use this approach to preview messages during search: you read a message completely but parse
		/// only its header. If the header contains certain data (let's say, <see cref="P:MailBee.Mime.MailMessage.Subject" /> of certain kind), you then reparse it completely and get the data you need.
		/// If <see cref="P:MailBee.Mime.MailMessage.Subject" /> does not contain the required string, you discard the message and proceed to another one.
		/// </para>
		/// <note><see cref="T:MailBee.Mime.MessageParserConfig" /> object cannot be used on its own. To access its members, the developer
		/// should use <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.</note>
		/// </remarks>
		/// <example>This sample loads the message header from .EML file and displays the subject of this message.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.Parser.ParseHeaderOnly = true;
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		/// Console.WriteLine(msg.Subject);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// msg.Parser.ParseHeaderOnly = True
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		/// Console.WriteLine(msg.Subject)
		/// </code>
		/// </example>
		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06002D7D RID: 11645 RVA: 0x000DAFD1 File Offset: 0x000D9FD1
		// (set) Token: 0x06002D7E RID: 11646 RVA: 0x000DAFD9 File Offset: 0x000D9FD9
		public bool ParseHeaderOnly
		{
			get
			{
				return this.q;
			}
			set
			{
				this.q = value;
			}
		}

		/// <summary>
		/// Gets or sets if the plain-text body of the message should be automatically converted into HTML.
		/// <seealso cref="P:MailBee.Mime.MessageParserConfig.PlainToHtmlOptions" />
		/// </summary>
		/// <value>
		/// The mode specifying the condition which triggers automatic conversion the plain-text body of the message into HTML.
		/// The default value is <see cref="F:MailBee.Mime.PlainToHtmlAutoConvert.Never" />.
		/// </value>
		/// <remarks>
		/// <para>You may need to set this property in order to display plain-text message in an HTML container (such as browser).</para>
		/// <para>To set additional options for coverting plain text into HTML, use <see cref="P:MailBee.Mime.MessageParserConfig.HtmlToPlainOptions" /> property.</para>
		/// <note><see cref="T:MailBee.Mime.MessageParserConfig" /> object cannot be used on its own. To access its members, the developer should use <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.</note>
		/// </remarks>
		/// <example>This sample loads the message from .EML file, converts its plain-text body into HTML if the HTML body is not available in the message,
		/// and displays the HTML body.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		/// msg.Parser.PlainToHtmlMode = PlainToHtmlAutoConvert.IfNoHtml;
		/// msg.Parser.PlainToHtmlOptions = PlainToHtmlConvertOptions.UriToLink;
		/// Console.WriteLine(msg.BodyHtmlText);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		/// msg.Parser.PlainToHtmlMode = PlainToHtmlAutoConvert.IfNoHtml
		/// msg.Parser.PlainToHtmlOptions = PlainToHtmlConvertOptions.UriToLink
		/// Console.WriteLine(msg.BodyHtmlText)
		/// </code>
		/// </example>
		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06002D7F RID: 11647 RVA: 0x000DAFE2 File Offset: 0x000D9FE2
		// (set) Token: 0x06002D80 RID: 11648 RVA: 0x000DAFEA File Offset: 0x000D9FEA
		public PlainToHtmlAutoConvert PlainToHtmlMode
		{
			get
			{
				return this.r;
			}
			set
			{
				this.r = value;
				this.b = true;
			}
		}

		/// <summary>
		/// Gets or sets options which affect how the plain-text message body gets converted into HTML.
		/// <seealso cref="P:MailBee.Mime.MessageParserConfig.PlainToHtmlMode" />
		/// </summary>
		/// <value>
		/// A set of flags which affect how the plain-text message body gets converted into HTML. 
		/// The default value is <see cref="F:MailBee.Mime.PlainToHtmlConvertOptions.None" />.
		/// </value>
		/// <remarks>
		/// Usually this property is used together with <see cref="P:MailBee.Mime.MessageParserConfig.PlainToHtmlMode" /> property. 
		/// <note><see cref="T:MailBee.Mime.MessageParserConfig" /> object cannot be used on its own. To access its members, the developer should use <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.</note>
		/// </remarks>
		/// <example>The example is available in <see cref="P:MailBee.Mime.MessageParserConfig.PlainToHtmlMode" /> topic.
		/// </example>
		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06002D81 RID: 11649 RVA: 0x000DAFFA File Offset: 0x000D9FFA
		// (set) Token: 0x06002D82 RID: 11650 RVA: 0x000DB002 File Offset: 0x000DA002
		public PlainToHtmlConvertOptions PlainToHtmlOptions
		{
			get
			{
				return this.s;
			}
			set
			{
				this.s = value;
				this.b = true;
			}
		}

		/// <summary>
		/// Gets or sets the string containing the tag to be used for highlighting quotations in the message.
		/// <seealso cref="P:MailBee.Mime.MessageParserConfig.PlainToHtmlMode" />
		/// </summary>
		/// <value>
		/// A string containing the quoting tag (like <i>&lt;...&gt;</i>). The default value is an empty string.
		/// </value>
		/// <remarks>
		/// Usually this property is used in plain-text reply messages. If it's set to non-empty string,
		/// then the following activities are also performed during converting plain-text into HTML:
		/// <list type="bullet">
		/// <item><description>To determine the quotation sign, the alphanumeric string (without spaces) ending with "&gt;" will be
		/// searched on every line of the plain-text body</description></item>
		/// <item><description>Then the entire quotation will be highlighted in the finished HTML text</description></item>
		/// </list>
		/// Closing tags are generated automatically. For instance, if <see cref="P:MailBee.Mime.MessageParserConfig.PlainToHtmlQuotationTag" /> is <i>&lt;font color=red&gt;</i>,
		/// MailBee will automatically finish every quoted line with <i>&lt;/font&gt;</i>.
		/// <note><see cref="T:MailBee.Mime.MessageParserConfig" /> object cannot be used on its own. To access its members, the developer should
		/// use <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.</note>
		/// </remarks>
		/// <example>This sample loads the message from .EML file, sets the quoting tag and tells MailBee to generate HTML version of the plain-text
		/// body even if the HTML body is available (this is required since we're not interested in HTML body in this sample), and displays the
		/// generated HTML body with quotations high-lighted.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		/// msg.Parser.PlainToHtmlMode = PlainToHtmlAutoConvert.IfPlain;
		/// msg.Parser.PlainToHtmlOptions = PlainToHtmlConvertOptions.UriToLink;
		/// msg.Parser.PlainToHtmlQuotationTag = "&lt;font color=red&gt;";
		/// Console.WriteLine(msg.BodyHtmlText);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		/// msg.Parser.PlainToHtmlMode = PlainToHtmlAutoConvert.IfPlain
		/// msg.Parser.PlainToHtmlOptions = PlainToHtmlConvertOptions.UriToLink
		/// msg.Parser.PlainToHtmlQuotationTag = "&lt;font color=red&gt;"
		/// Console.WriteLine(msg.BodyHtmlText)
		/// </code>
		/// </example>
		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06002D83 RID: 11651 RVA: 0x000DB012 File Offset: 0x000DA012
		// (set) Token: 0x06002D84 RID: 11652 RVA: 0x000DB01A File Offset: 0x000DA01A
		public string PlainToHtmlQuotationTag
		{
			get
			{
				return this.t;
			}
			set
			{
				this.t = value;
				this.b = true;
			}
		}

		/// <summary>
		/// Gets or sets the path to the temporary folder where the files related to the message should be stored.
		/// <seealso cref="M:MailBee.Mime.MessageParserConfig.GetMessageFolder" />
		/// </summary>
		/// <value>
		/// A string containing the path to the temporary folder where the related files should be stored, or an empty string if they should be stored
		/// in the current folder or a null reference if they should be stored in the system temporary folder of the currently logged user. The default value is an empty
		/// string.
		/// </value>
		/// <remarks>
		/// <para>If this property is an empty string (the default value), the related files will be saved to the current folder
		/// during call of <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles" /> method; in the case of <see cref="M:MailBee.Mime.MailMessage.SaveHtmlAndRelatedFiles(System.String)" /> method,
		/// they will be saved into the same folder where the HTML file denoted by <i>filename</i> parameter will be saved to.</para>
		/// <para>If the message parser was configured to automatically save related files and optionally message.htm file during parsing the message (<see cref="P:MailBee.Mime.MessageParserConfig.AutoSaveHtmlMode" /> is <see cref="F:MailBee.Mime.HtmlMessageAutoSaving.SaveMessageHtmAndRelatedFiles" />
		/// or <see cref="F:MailBee.Mime.HtmlMessageAutoSaving.AlterHtmlBody" />), the effect of setting <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder" /> will be the same as for <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles" /> method. Thus, if <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder" /> is an empty
		/// string, related files and message.htm file will be saved in the current folder.</para>
		/// <para>If <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles(System.String,MailBee.Mime.VirtualMappingType,MailBee.Mime.MessageFolderBehavior)" /> method was used to save related files and
		/// <i>folderMode</i> parameter value was NOT <see cref="F:MailBee.Mime.MessageFolderBehavior.DoNotCreate" />, related files will be stored not directly in <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder" /> but
		/// in its sub-folder which will be created specially for this message with unique name. This makes it possible to use the same <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder" /> for processing
		/// multiple messages simultaneously without the risk of mixing files belonging to different messages.</para>
		/// <note><see cref="T:MailBee.Mime.MessageParserConfig" /> object cannot be used on its own. To access its members, the developer should use <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.</note>
		/// <para>In case of UWP apps, this path must be accessible to the application. E.g. <c>ApplicationData.Current.LocalFolder.Path</c>.</para>
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Mime.MessageParserConfig" /> topic.
		/// </example>
		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06002D85 RID: 11653 RVA: 0x000DB02A File Offset: 0x000DA02A
		// (set) Token: 0x06002D86 RID: 11654 RVA: 0x000DB032 File Offset: 0x000DA032
		public string WorkingFolder
		{
			get
			{
				return this.u;
			}
			set
			{
				this.u = value;
				this.b = true;
			}
		}

		// Token: 0x06002D87 RID: 11655 RVA: 0x000DB044 File Offset: 0x000DA044
		internal MessageParserConfig(MailMessage A_0)
		{
			this.a = A_0;
		}

		/// <summary>
		/// Applies the current parsing options and re-parses the message.
		/// </summary>
		/// <remarks>
		/// <para>A mail message does not get parsed until any of its properties which requires parsing has been accessed.
		/// For instance, if you just received a message from the mail server, it does not get parsed as this point. You may set the required
		/// parsing options at this point and then access any of the properties or methods of this message which make it get parsed.
		/// No need to call <see cref="M:MailBee.Mime.MessageParserConfig.Apply" /> methods in this case.</para>
		/// <para>However, you may need to call this method if the parsing settings have changed
		/// after the message has already been parsed (for instance, you accessed the property which made the message get parsed and from this property value
		/// you found out that you need to reparse the message with different setting). See <see cref="P:MailBee.Mime.MessageParserConfig.ParseHeaderOnly" /> topic for more information.</para>
		/// </remarks>
		/// <example>The example is available int <see cref="T:MailBee.Mime.MessageParserConfig" /> topic.
		/// </example>
		// Token: 0x06002D88 RID: 11656 RVA: 0x000DB0AC File Offset: 0x000DA0AC
		public void Apply()
		{
			this.a.NeedToReparse = false;
			if (this.a.RawBody.e() <= 0)
			{
				return;
			}
			this.a.r();
			this.a.NeedToRebuild = this.b;
			this.b = false;
			global::a.i.e.a(this.m, this.n, this.a);
			global::a.i.e.a(this.o, this.p, this.a);
			if (this.o == HtmlToSimpleHtmlAutoConvert.Never || (this.o == HtmlToSimpleHtmlAutoConvert.IfHtml && this.a.BodyHtmlText != null && this.a.BodyHtmlText.Length == 0))
			{
				global::a.i.e.a(this.r, this.s, this.a, this.t);
			}
			global::a.i.e.a(this.c, this.d, this.a);
			global::a.i.e.a(this.a, this.g);
			global::a.i.e.a(this.e, this.a, this);
			if ((this.a.MimePart.SubParts == null || this.a.MimePart.SubParts.Count == 0) && this.a.MimePart.Headers["Content-Type"] == null)
			{
				string text = this.a.MimePart.PartValueAsString;
				Regex regex = global::a.i.m.h;
				Regex regex2 = global::a.i.m.i;
				Match match = null;
				Match match2 = regex.Match(text);
				int num = 0;
				if (match2.Success)
				{
					this.a.MimePart.Headers.Add("Content-Type", "text/plain", false);
					this.a.MimePart.PartValueAsString = string.Empty;
					while (match2.Success)
					{
						MimePart mimePart = this.a.MimePart;
						mimePart.PartValueAsString += text.Substring(num, match2.Index - num);
						match = regex2.Match(text, match2.Index + match2.Length);
						if (!match.Success)
						{
							string text2 = text.Substring(match2.Index + match2.Length + 2);
							byte[] array = global::a.i.h.a(MailTransferEncoding.Uue, Encoding.ASCII.GetBytes(text2));
							string value = match2.Groups["filename"].Value;
							this.a.Attachments.Add(array, value, null, global::a.i.k.e(Path.GetExtension(value)), null, NewAttachmentOptions.None, MailTransferEncoding.Base64);
							break;
						}
						string text3 = text.Substring(match2.Index + match2.Length + 2, match.Index - (match2.Index + match2.Length + 2));
						byte[] array2 = global::a.i.h.a(MailTransferEncoding.Uue, Encoding.ASCII.GetBytes(text3));
						string value2 = match2.Groups["filename"].Value;
						this.a.Attachments.Add(array2, value2, null, global::a.i.k.e(Path.GetExtension(value2)), null, NewAttachmentOptions.None, MailTransferEncoding.Base64);
						num = match.Index + match.Length;
						match2 = match2.NextMatch();
					}
					if (match.Success)
					{
						MimePart mimePart2 = this.a.MimePart;
						mimePart2.PartValueAsString += text.Substring(num);
					}
				}
			}
			foreach (string text4 in new string[] { "Bcc", "Cc", "Reply-To", "To" })
			{
				HeaderCollection headerCollection = this.a.Headers.Items(text4);
				if (headerCollection != null && headerCollection.Count > 1 && headerCollection[0].AddressCollection != null)
				{
					for (int j = 1; j < headerCollection.Count; j++)
					{
						if (headerCollection[j].AddressCollection != null)
						{
							headerCollection[0].AddressCollection.Add(headerCollection[j].AddressCollection);
							this.a.Headers.a(headerCollection[j]);
						}
					}
				}
			}
		}

		// Token: 0x17000567 RID: 1383
		// (set) Token: 0x06002D89 RID: 11657 RVA: 0x000DB4BF File Offset: 0x000DA4BF
		internal string MessageFolderInternal
		{
			set
			{
				this.v = value;
			}
		}

		/// <summary>
		/// Returns the full path to the folder where the message files were saved by
		/// <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles" /> or <see cref="M:MailBee.Mime.MailMessage.SaveHtmlAndRelatedFiles(System.String)" /> method calls
		/// or by enabled message autosave mechanism.
		/// <seealso cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder" />
		/// </summary>
		/// <returns>A string containing the full path to the folder where the message files were saved due to calling
		/// <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles" /> or or <see cref="M:MailBee.Mime.MailMessage.SaveHtmlAndRelatedFiles(System.String)" /> methods or due to parsing the message
		/// with enabled autosave mechanism, or a null reference (<b>Nothing</b> in Visual Basic) if no files have been saved yet (the methods above have not been called yet,
		/// the message with enabled autosave mechanism was not parsed yet, or the files saved by these methods have already been deleted on <see cref="M:MailBee.Mime.MessageParserConfig.Reset" /> or <see cref="M:MailBee.Mime.MailMessage.Dispose" />
		/// call).</returns>
		/// <remarks>
		/// <para>For example, this method is useful when the message files were saved into the unique folder (created in <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder" /> by
		/// <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles(System.String,MailBee.Mime.VirtualMappingType,MailBee.Mime.MessageFolderBehavior)" /> method with <i>folderMode</i> parameter
		/// set to <see cref="F:MailBee.Mime.MessageFolderBehavior.CreateOnly" />). In this case, the unique folder is created but not automatically deleted
		/// when the <see cref="T:MailBee.Mime.MailMessage" /> object gets destroyed. The developer can call this method to get the unique folder path, save it somewhere
		/// (such as ASP.NET Session) and then use this path to delete the folder later.</para>
		/// <para>If <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles(System.String,MailBee.Mime.VirtualMappingType,MailBee.Mime.MessageFolderBehavior)" /> was called with <i>folderMode</i>
		/// set to <see cref="F:MailBee.Mime.MessageFolderBehavior.DoNotCreate" /> (or parameterless overload of <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles" /> was used),
		/// no unique folder is created, all message files are stored directly in <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder" />, and <see cref="M:MailBee.Mime.MessageParserConfig.GetMessageFolder" /> method
		/// returns the same value as <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder" /> property.</para>
		/// <para>Automatic saving of the message files during parsing the message can be enabled with <see cref="P:MailBee.Mime.MessageParserConfig.AutoSaveHtmlMode" /> if required. By default,
		/// MailBee does not write anything to disk during parsing.</para>
		/// <para>When <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder" /> is a null reference,
		/// it's internally assumed that <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder" /> specifies the system temporary folder of the current user.
		/// Thus, <see cref="M:MailBee.Mime.MessageParserConfig.GetMessageFolder" /> value will be different from <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder" /> (which is a null reference)
		/// but the behaviour will be the same as described above (for instance, in regard to whether to create unique message sub-folders in the specified folder, etc).</para>
		/// </remarks>
		/// <example>This sample demonstrates how to get the path of the folder with the message files if MailBee is configured to create
		/// unique folder specially for this message within the specified folder.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		/// msg.Parser.WorkingFolder = @"C:\Temp";
		/// Console.WriteLine(msg.GetHtmlAndSaveRelatedFiles(@"C:\Temp",
		/// 	VirtualMappingType.NonWeb,
		/// 	MessageFolderBehavior.CreateAndDelete));
		/// Console.WriteLine(msg.Parser.GetMessageFolder());
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// ' Load the message from file.
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		/// msg.Parser.WorkingFolder = "C:\Temp"
		/// Console.WriteLine(msg.GetHtmlAndSaveRelatedFiles("C:\Temp", _
		/// 	VirtualMappingType.NonWeb, _
		/// 	MessageFolderBehavior.CreateAndDelete))
		/// Console.WriteLine(msg.Parser.GetMessageFolder())
		/// </code>
		/// </example>
		// Token: 0x06002D8A RID: 11658 RVA: 0x000DB4C8 File Offset: 0x000DA4C8
		public string GetMessageFolder()
		{
			return this.v;
		}

		/// <summary>
		/// Returns SHA1 hash of the specified value, or SHA1 hash of the <see cref="P:MailBee.Mime.MailMessage.MessageID" /> if no value specified.
		/// <seealso cref="M:MailBee.Mime.MessageParserConfig.GetMessageFolder" />
		/// </summary>
		/// <param name="messageID">A string to generate SHA1 hash for, or a null reference
		/// (<b>Nothing</b> in Visual Basic) to generate the hash for <see cref="P:MailBee.Mime.MailMessage.MessageID" /> value of the owner.</param>
		/// <returns>A string value containing the SHA1 hash in uppercase.</returns>
		/// <remarks>By default, when you save HTML message with linked resources (like embedded pictures), MailBee creates a folder where to
		/// put them. The name is generated as SHA1Hash(Message-ID). You can also use <see cref="M:MailBee.Mime.MessageParserConfig.GetMessageIDHash(System.String)" /> manually. For instance,
		/// if you need to get a unique name for a message folder but you don't need to save HTML with embedded pictures. An example is when
		/// you want to save the message attachments.</remarks>
		// Token: 0x06002D8B RID: 11659 RVA: 0x000DB4D0 File Offset: 0x000DA4D0
		public string GetMessageIDHash(string messageID)
		{
			if (messageID == null)
			{
				messageID = this.a.MessageID;
			}
			return global::a.i.e.b(messageID);
		}

		/// <summary>
		/// Resets the parsing settings to the default values.
		/// </summary>
		// Token: 0x06002D8C RID: 11660 RVA: 0x000DB4E8 File Offset: 0x000DA4E8
		public void Reset()
		{
			this.c = AHRefTagAttributes.None;
			this.d = string.Empty;
			this.e = HtmlMessageAutoSaving.NoAutoSave;
			this.f = new StringConversionConfig();
			this.g = CharsetMetaTagProcessing.SetCorrectCharset;
			this.h = false;
			this.l = false;
			this.m = HtmlToPlainAutoConvert.IfNoPlain;
			this.n = HtmlToPlainConvertOptions.None;
			this.o = HtmlToSimpleHtmlAutoConvert.Never;
			this.p = HtmlToSimpleHtmlConvertOptions.None;
			this.q = false;
			this.r = PlainToHtmlAutoConvert.IfNoHtml;
			this.s = PlainToHtmlConvertOptions.None;
			this.t = string.Empty;
			this.u = string.Empty;
		}

		/// <summary>
		/// Configures the parser to prepare the message for displaying in HTML container (such as browser).
		/// <seealso cref="M:MailBee.Mime.MessageParserConfig.Apply" />
		/// <seealso cref="M:MailBee.Mime.MessageParserConfig.SetPlainOutputMode" />
		/// </summary>
		/// <remarks>
		/// This method configures the parser as follows:
		/// <list type="bullet">
		/// <item><description><c>PlainToHtmlMode=PlainToHtmlAutoConvert.IfNoHtml;</c></description></item>
		/// <item><description><c>HtmlToPlainMode=HtmlToPlainAutoConvert.Never;</c></description></item>
		/// <item><description><c>HtmlToSimpleHtmlMode=HtmlToSimpleHtmlAutoConvert.Never;</c></description></item>
		/// <item><description><c>HeadersAsHtml=true;</c></description></item>
		/// </list>
		/// You should call this method before the message gets parsed. If you called it after, you should reparse it with <see cref="M:MailBee.Mime.MessageParserConfig.Apply" /> method.
		/// </remarks>
		// Token: 0x06002D8D RID: 11661 RVA: 0x000DB575 File Offset: 0x000DA575
		public void SetHtmlOutputMode()
		{
			this.r = PlainToHtmlAutoConvert.IfNoHtml;
			this.m = HtmlToPlainAutoConvert.Never;
			this.o = HtmlToSimpleHtmlAutoConvert.Never;
			this.l = true;
		}

		/// <summary>
		/// Configures the parser to prepare the message for displaying in plain-text container (such as a TextBox control in WinForms application or the console).
		/// <seealso cref="M:MailBee.Mime.MessageParserConfig.Apply" />
		/// <seealso cref="M:MailBee.Mime.MessageParserConfig.SetHtmlOutputMode" />
		/// </summary>
		/// <remarks>
		/// This method configures the parser as follows:
		/// <list type="bullet">
		/// <item><description><c>PlainToHtmlMode=PlainToHtmlAutoConvert.Never;</c></description></item>
		/// <item><description><c>HtmlToPlainMode=HtmlToPlainAutoConvert.IfNoPlain</c></description></item>
		/// <item><description><c>HtmlToSimpleHtmlMode=HtmlToSimpleHtmlAutoConvert.Never;</c></description></item>
		/// <item><description><c>HeadersAsHtml=false;</c></description></item>
		/// </list>
		/// To specify an output message in HTML text mode, use <see cref="M:MailBee.Mime.MessageParserConfig.SetPlainOutputMode" /> property.
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Mime.MessageParserConfig" /> class overview.
		/// </example>
		// Token: 0x06002D8E RID: 11662 RVA: 0x000DB593 File Offset: 0x000DA593
		public void SetPlainOutputMode()
		{
			this.r = PlainToHtmlAutoConvert.Never;
			this.m = HtmlToPlainAutoConvert.IfNoPlain;
			this.o = HtmlToSimpleHtmlAutoConvert.Never;
			this.l = false;
		}

		// Token: 0x06002D8F RID: 11663 RVA: 0x000DB5B4 File Offset: 0x000DA5B4
		internal MessageParserConfig a(MailMessage A_0)
		{
			return new MessageParserConfig(A_0)
			{
				c = this.c,
				d = this.d,
				e = this.e,
				f = this.f.a(),
				g = this.g,
				i = this.i,
				j = this.j,
				k = this.k,
				l = this.l,
				m = this.m,
				n = this.n,
				o = this.o,
				p = this.p,
				v = this.v,
				q = this.q,
				r = this.r,
				s = this.s,
				t = this.t,
				u = this.u
			};
		}

		/// <summary>
		/// Gets or sets if MailBee should add UTF-8 BOM when saving HTML files in UTF-8 encoding.
		/// </summary>
		/// <value>If <b>true</b>, MailBee will prepend UTF-8 output in an HTML file being written to with a 3-byte Byte-Order-Mark (if BOM is not already in the source HTML);
		/// if <b>false</b>, no BOM will be added (the default value).</value>
		/// <remarks>
		/// <para>This property affects how <see cref="M:MailBee.Mime.MailMessage.SaveHtmlAndRelatedFiles(System.String)" /> method and <see cref="P:MailBee.Mime.MessageParserConfig.AutoSaveHtmlMode" /> property (when it's configured to save HTML files).
		/// You can set it to <b>true</b> to make it easier for web browsers to understand that the file contents is encoded in UTF-8 (when it's so). This property has no effect when the HTML
		/// being writtein is not UTF-8 encoded or BOM is already there.</para>
		/// <para>Setting this property to <b>true</b> often helps if special or non-Latin characters look incorrect when viewing saved HTML files.</para>
		/// </remarks>
		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06002D90 RID: 11664 RVA: 0x000DB6B0 File Offset: 0x000DA6B0
		// (set) Token: 0x06002D91 RID: 11665 RVA: 0x000DB6B8 File Offset: 0x000DA6B8
		public bool WriteUtf8ByteOrderMark
		{
			get
			{
				return this.w;
			}
			set
			{
				this.w = value;
			}
		}

		// Token: 0x04001F73 RID: 8051
		private MailMessage a;

		// Token: 0x04001F74 RID: 8052
		private bool b;

		// Token: 0x04001F75 RID: 8053
		private AHRefTagAttributes c;

		// Token: 0x04001F76 RID: 8054
		private string d = string.Empty;

		// Token: 0x04001F77 RID: 8055
		private HtmlMessageAutoSaving e;

		// Token: 0x04001F78 RID: 8056
		private StringConversionConfig f = new StringConversionConfig();

		// Token: 0x04001F79 RID: 8057
		private CharsetMetaTagProcessing g;

		// Token: 0x04001F7A RID: 8058
		private bool h;

		// Token: 0x04001F7B RID: 8059
		private bool i;

		// Token: 0x04001F7C RID: 8060
		private Encoding j = Global.DefaultEncoding;

		// Token: 0x04001F7D RID: 8061
		private Encoding k;

		// Token: 0x04001F7E RID: 8062
		private bool l;

		// Token: 0x04001F7F RID: 8063
		private HtmlToPlainAutoConvert m = HtmlToPlainAutoConvert.Never;

		// Token: 0x04001F80 RID: 8064
		private HtmlToPlainConvertOptions n;

		// Token: 0x04001F81 RID: 8065
		private HtmlToSimpleHtmlAutoConvert o = HtmlToSimpleHtmlAutoConvert.Never;

		// Token: 0x04001F82 RID: 8066
		private HtmlToSimpleHtmlConvertOptions p;

		// Token: 0x04001F83 RID: 8067
		private bool q;

		// Token: 0x04001F84 RID: 8068
		private PlainToHtmlAutoConvert r = PlainToHtmlAutoConvert.Never;

		// Token: 0x04001F85 RID: 8069
		private PlainToHtmlConvertOptions s;

		// Token: 0x04001F86 RID: 8070
		private string t = string.Empty;

		// Token: 0x04001F87 RID: 8071
		private string u = string.Empty;

		// Token: 0x04001F88 RID: 8072
		private string v;

		// Token: 0x04001F89 RID: 8073
		private bool w;
	}
}
