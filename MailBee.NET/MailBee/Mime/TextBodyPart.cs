using System;
using System.Globalization;
using System.IO;
using a;

namespace MailBee.Mime
{
	/// <summary>
	/// Represents a text body of the message.
	/// <seealso cref="T:MailBee.Mime.Attachment" />
	/// <seealso cref="T:MailBee.Mime.MimePart" />
	/// </summary>
	/// <remarks>
	/// <para>The MIME parts of the message can include text parts and attachments.</para>
	/// <para>A MIME part is considered to be a text part if its <see cref="P:MailBee.Mime.MimePart.ContentType" /> starts with <i>text/</i> and this part is
	/// not attachment. For instance, MIME parts of the following content types are text parts:
	/// <list type="bullet">
	/// <item><description>text/plain</description></item>
	/// <item><description>text/html</description></item>
	/// <item><description>text/xml</description></item>
	/// <item><description>text/calendar</description></item>
	/// </list></para>
	/// <para>To get plain-text body of the message, use <see cref="P:MailBee.Mime.MailMessage.BodyPlainText" /> property.
	/// To get HTML body, use <see cref="P:MailBee.Mime.MailMessage.BodyHtmlText" /> property.</para>
	/// <para>To access all the text parts (in the case if you need specific part, such as XML body if any),
	/// use <see cref="P:MailBee.Mime.MailMessage.BodyParts" /> property.</para>
	/// </remarks>
	/// <example>
	/// The example is available in <see cref="T:MailBee.Mime.TextBodyPartCollection" /> topic.
	/// </example>
	// Token: 0x02000569 RID: 1385
	public class TextBodyPart
	{
		/// <summary>
		/// Gets the text part as <see cref="T:MailBee.Mime.MimePart" /> object.
		/// </summary>
		/// <value>
		/// A <see cref="T:MailBee.Mime.MimePart" /> object representing the text part as a MIME part.
		/// </value>
		/// <remarks>
		/// <para><see cref="T:MailBee.Mime.MimePart" /> corresponding to the given text part provides access to those properties that are not available 
		/// in <see cref="T:MailBee.Mime.TextBodyPart" /> but accessible in <see cref="T:MailBee.Mime.MimePart" /> only.</para>
		/// <para>To get the root part of the MIME parts tree of the message, use <see cref="P:MailBee.Mime.MailMessage.MimePartTree" /> property
		/// of <see cref="T:MailBee.Mime.MailMessage" /> object. <see cref="P:MailBee.Mime.MailMessage.MimePartTree" /> MIME part contains
		/// all the MIME parts of the message.</para>
		/// </remarks>
		/// <example>
		/// The example is available in  <see cref="T:MailBee.Mime.TextBodyPartCollection" /> topic.
		/// </example>
		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06002DE8 RID: 11752 RVA: 0x000DD7DD File Offset: 0x000DC7DD
		public MimePart AsMimePart
		{
			get
			{
				if (this.e != null && !this.a.n())
				{
					this.a.PartValueAsBytes = bb.a(this.Charset).GetBytes(this.e);
				}
				return this.a;
			}
		}

		/// <summary>
		/// Gets if this body part contains iCal data entry (like meeting request or event).
		/// </summary>
		/// <value><b>true</b> if this body part is an iCal data; otherwise, <b>false</b>.</value>
		/// <remarks>
		/// <para>You can use <see cref="M:MailBee.Mime.TextBodyPart.GetAsTextReader" /> method to get the contained iCal data
		/// in the form suitable for <a href="http://www.afterlogic.com/mailbee-net/icalvcard" target="_blank">ICalVCard</a> library.</para>
		/// <para>For sample code and further details, see <a href="ical_and_vcard.html">iCal and vCard Developer's Guide</a>.</para>
		/// </remarks>
		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06002DE9 RID: 11753 RVA: 0x000DD81B File Offset: 0x000DC81B
		public bool IsICalendar
		{
			get
			{
				return this.AsMimePart.ContentType != null && this.AsMimePart.ContentType.ToLower().StartsWith("text/calendar");
			}
		}

		/// <summary>
		/// Returns <see cref="T:System.IO.StringReader" /> initialized with the text contents of this body part.
		/// <seealso cref="P:MailBee.Mime.TextBodyPart.IsICalendar" />
		/// </summary>
		/// <returns><see cref="T:System.IO.StringReader" /> object.</returns>
		/// <remarks>
		/// <para>This helper method allows for using <a href="http://www.afterlogic.com/mailbee-net/icalvcard" target="_blank">ICalVCard</a> library to parse iCal data.</para>
		/// <para>See <see cref="P:MailBee.Mime.TextBodyPart.IsICalendar" /> topic for details.</para>
		/// </remarks>
		// Token: 0x06002DEA RID: 11754 RVA: 0x000DD846 File Offset: 0x000DC846
		public TextReader GetAsTextReader()
		{
			return new StringReader(this.Text);
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06002DEB RID: 11755 RVA: 0x000DD853 File Offset: 0x000DC853
		// (set) Token: 0x06002DEC RID: 11756 RVA: 0x000DD85B File Offset: 0x000DC85B
		internal bool IsCollectionMember
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		/// <summary>
		/// Indicates if the text part came with the message or it was
		/// added automatically during parsing the message.
		/// <seealso cref="P:MailBee.Mime.MailMessage.Parser" />
		/// </summary>
		/// <value>
		/// <b>true</b> if the text part is the original part of the message; otherwise, <b>false</b>.
		/// </value>
		/// <remarks>
		/// <para>If the message does not have plain-text or HTML body,
		/// <see cref="P:MailBee.Mime.MailMessage.Parser" /> object can be configured to tell MailBee to generate such a body
		/// (in fact, create the corresponding <see cref="T:MailBee.Mime.TextBodyPart" />) during parsing.
		/// MailBee will place automatically created parts of the message into <see cref="P:MailBee.Mime.MailMessage.BodyParts" /> collection.</para>
		/// <para>Also, the developer can manually add a text part into <see cref="P:MailBee.Mime.MailMessage.BodyParts" /> collection using its methods.</para>
		/// <para>The scenarios listed above will produce <see cref="T:MailBee.Mime.TextBodyPart" /> objects having <see cref="P:MailBee.Mime.TextBodyPart.IsOriginal" /> set to <b>false</b>.</para>
		/// </remarks>
		/// <example> This sample loads the message from .EML file, generates HTML body from the plain-text body,
		/// and reports whether HTML and plain-text parts are original.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Load plain-text message and make HTML body automatically.
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\PlainTextEmail.eml");
		/// msg.Parser.PlainToHtmlMode = PlainToHtmlAutoConvert.IfPlain;
		///
		/// // Report plain-text and HTML parts origin.
		/// Console.WriteLine("Plain part IsOriginal = " + msg.BodyParts.Plain.IsOriginal.ToString());
		/// Console.WriteLine("HTML part IsOriginal = " + msg.BodyParts.Html.IsOriginal.ToString());
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Load plain-text message and make HTML body automatically.
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\PlainTextEmail.eml")
		/// msg.Parser.PlainToHtmlMode = PlainToHtmlAutoConvert.IfPlain
		///
		/// ' Report plain-text and HTML parts origin.
		/// Console.WriteLine("Plain part IsOriginal = " &amp; msg.BodyParts.Plain.IsOriginal.ToString())
		/// Console.WriteLine("HTML part IsOriginal = " &amp; msg.BodyParts.Html.IsOriginal.ToString())
		/// </code>
		/// </example>
		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06002DED RID: 11757 RVA: 0x000DD864 File Offset: 0x000DC864
		public bool IsOriginal
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06002DEE RID: 11758 RVA: 0x000DD86C File Offset: 0x000DC86C
		// (set) Token: 0x06002DEF RID: 11759 RVA: 0x000DD874 File Offset: 0x000DC874
		internal TextBodyPartCollection RootCollection
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		/// <summary>
		/// Gets or sets the charset of the text part contents.
		/// <seealso cref="P:MailBee.Mime.MailMessage.Charset" />
		/// </summary>
		/// <value>
		/// <value>A string containing the name of the charset of the text body part contents, or an empty string
		/// if the charset is not specified in the message.</value>
		/// </value>
		/// <remarks>
		/// <para>When composing a message, you can use this property to set different charsets for different text parts of the message.</para>
		/// <para>It has no effect on parsing messages. To set the encoding to be used during parsing messages, use
		/// <see cref="P:MailBee.Mime.MessageParserConfig.EncodingDefault" /> or <see cref="P:MailBee.Mime.MessageParserConfig.EncodingOverride" /> properties.</para>
		/// </remarks>
		/// <example>This sample creates a new message with HTML and plain-text bodies, sets different charsets for these bodies, and save the message to disk.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.BodyHtmlText = "&lt;b&gt;Hello&lt;/b&gt;, &lt;i&gt;World&lt;/i&gt;!";
		/// msg.BodyParts.Html.Charset = "utf-8";
		/// msg.BodyPlainText = "Hello, World!";
		/// msg.BodyParts.Plain.Charset = "us-ascii";
		/// msg.SaveMessage(@"C:\Docs\TestMail.eml");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// msg.BodyHtmlText = "&lt;b&gt;Hello&lt;/b&gt;, &lt;i&gt;World&lt;/i&gt;!"
		/// msg.BodyParts.Html.Charset = "utf-8"
		/// msg.BodyPlainText = "Hello, World!"
		/// msg.BodyParts.Plain.Charset = "us-ascii"
		/// msg.SaveMessage("C:\Docs\TestMail.eml")
		/// </code>
		/// </example>
		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06002DF0 RID: 11760 RVA: 0x000DD87D File Offset: 0x000DC87D
		// (set) Token: 0x06002DF1 RID: 11761 RVA: 0x000DD885 File Offset: 0x000DC885
		public string Charset
		{
			get
			{
				return this.CharsetInternal;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.CharsetInternal = value;
			}
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06002DF2 RID: 11762 RVA: 0x000DD898 File Offset: 0x000DC898
		// (set) Token: 0x06002DF3 RID: 11763 RVA: 0x000DD8A5 File Offset: 0x000DC8A5
		internal string CharsetInternal
		{
			get
			{
				return this.a.CharsetInternal;
			}
			set
			{
				this.a.CharsetInternal = value;
				this.a.d();
			}
		}

		/// <summary>
		/// Gets or sets the mail transfer encoding of the text part contents.
		/// <seealso cref="P:MailBee.Mime.MailMessage.MailTransferEncodingHtml" />
		/// <seealso cref="P:MailBee.Mime.MailMessage.MailTransferEncodingPlain" />
		/// </summary>
		/// <value>
		/// The mail transfer encoding of the text part contents.
		/// The default value for new messages is <see cref="F:MailBee.Mime.MailTransferEncoding.QuotedPrintable" />.
		/// </value>
		/// <remarks>
		/// <para>When parsing existing messages, the mail transfer encoding is taken from Content-Transfer-Encoding header. If the text part does not
		/// contain this header, the value will be <see cref="F:MailBee.Mime.MailTransferEncoding.None" />. However,
		/// MailBee always decodes messages automatically so this property is just for information purposes only.</para>
		/// <para>When composing new messages, you use this property to set mail transfer encoding to non-<see cref="F:MailBee.Mime.MailTransferEncoding.QuotedPrintable" />
		/// value. However, this can be useful under special circumstances only. Anyway, to change mail transfer encoding
		/// of HTML or plain-text parts of the message, it's easier to use <seealso cref="P:MailBee.Mime.MailMessage.MailTransferEncodingHtml" /> and
		/// <seealso cref="P:MailBee.Mime.MailMessage.MailTransferEncodingPlain" /> properties of the <see cref="T:MailBee.Mime.MailMessage" /> itself.</para>
		/// </remarks>
		/// <example>This sample creates a new message with HTML body, sets the mail transfer encoding for the XML part to
		/// <see cref="F:MailBee.Mime.MailTransferEncoding.Base64" />, and saves it to disk. In real-world app, it would be a bit easier
		/// to use <seealso cref="P:MailBee.Mime.MailMessage.MailTransferEncodingHtml" /> property to achieve the same effect.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.BodyHtmlText = "&lt;b&gt;Hello&lt;/b&gt;, &lt;i&gt;World&lt;/i&gt;!";
		/// msg.BodyParts.Html.TransferEncoding = MailTransferEncoding.Base64;
		/// msg.SaveMessage(@"C:\Docs\TestMail.eml");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// msg.BodyHtmlText = "&lt;b&gt;Hello&lt;/b&gt;, &lt;i&gt;World&lt;/i&gt;!"
		/// msg.BodyParts.Html.TransferEncoding = MailTransferEncoding.Base64
		/// msg.SaveMessage("C:\Docs\TestMail.eml")
		/// </code>
		/// </example>
		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06002DF4 RID: 11764 RVA: 0x000DD8BE File Offset: 0x000DC8BE
		// (set) Token: 0x06002DF5 RID: 11765 RVA: 0x000DD8CB File Offset: 0x000DC8CB
		public MailTransferEncoding TransferEncoding
		{
			get
			{
				return this.a.MimePartTransferEncoding;
			}
			set
			{
				this.a.MimePartTransferEncoding = value;
			}
		}

		/// <summary>
		/// Gets the collection of the text part headers.
		/// <seealso cref="T:MailBee.Mime.Header" />
		/// </summary>
		/// <value>
		/// A <see cref="T:MailBee.Mime.HeaderCollection" /> object containing the headers of the text part.
		/// </value>
		/// <example>This sample loads the message from .EML file and displays the values of headers of each text part of the message.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Load the message from file.
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		///
		/// // For every text part...
		/// foreach (TextBodyPart part in msg.BodyParts)
		/// {
		/// 	// Show the type of the text part.
		/// 	Console.WriteLine(string.Format("Text part {0} headers values:", part.AsMimePart.ContentType));
		///
		/// 	// For every header...
		/// 	foreach (Header hdr in part.Headers)
		/// 	{
		/// 		// Show the value of the header.
		/// 		Console.WriteLine(hdr.Value);
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Load the message from file.
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		///
		/// Dim part As TextBodyPart
		/// Dim hdr As Header
		///
		/// ' For every text part...
		/// For Each part In msg.BodyParts
		/// 	' Show the type of the text part.
		/// 	Console.WriteLine(String.Format("Text part {0} headers values:", part.AsMimePart.ContentType))
		///
		/// 	' For every header...
		/// 	For Each hdr In part.Headers
		/// 		' Show the value of the header.
		/// 		Console.WriteLine(hdr.Value)
		/// 	Next
		/// Next
		/// </code>
		/// </example>
		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06002DF6 RID: 11766 RVA: 0x000DD8D9 File Offset: 0x000DC8D9
		public HeaderCollection Headers
		{
			get
			{
				return this.a.Headers;
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06002DF7 RID: 11767 RVA: 0x000DD8E6 File Offset: 0x000DC8E6
		// (set) Token: 0x06002DF8 RID: 11768 RVA: 0x000DD8F3 File Offset: 0x000DC8F3
		internal bool NeedToRebuild
		{
			get
			{
				return this.a.NeedToRebuild;
			}
			set
			{
				this.a.NeedToRebuild = value;
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06002DF9 RID: 11769 RVA: 0x000DD904 File Offset: 0x000DC904
		internal bool IsPlain
		{
			get
			{
				string text = this.AsMimePart.ContentType;
				if (text != null)
				{
					text = text.ToLower();
				}
				return text == "text/plain";
			}
		}

		/// <summary>
		/// Gets or sets the contents of the text part as a string.
		/// </summary>
		/// <value>
		/// A string containing the actual contents of the text part.
		/// </value>
		/// <example>The example is available in <see cref="T:MailBee.Mime.TextBodyPartCollection" /> topic.</example>
		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06002DFA RID: 11770 RVA: 0x000DD932 File Offset: 0x000DC932
		// (set) Token: 0x06002DFB RID: 11771 RVA: 0x000DD954 File Offset: 0x000DC954
		public string Text
		{
			get
			{
				if (this.e == null)
				{
					this.e = this.a.PartValueAsString;
				}
				return this.e;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				if (!this.b && this.d != null)
				{
					if (this.IsPlain)
					{
						this.d.c(this);
					}
					else
					{
						this.d.Add(this);
					}
				}
				this.e = value;
				this.a.d();
				this.NeedToRebuild = true;
			}
		}

		// Token: 0x06002DFC RID: 11772 RVA: 0x000DD9B8 File Offset: 0x000DC9B8
		internal void a(byte[] A_0)
		{
			this.a.PartValueAsBytes = A_0;
		}

		// Token: 0x06002DFD RID: 11773 RVA: 0x000DD9C6 File Offset: 0x000DC9C6
		internal TextBodyPart(string A_0)
			: this(A_0, null, false)
		{
		}

		// Token: 0x06002DFE RID: 11774 RVA: 0x000DD9D4 File Offset: 0x000DC9D4
		internal TextBodyPart(string A_0, HeaderCollection A_1, bool A_2)
		{
			this.a = new MimePart(null);
			if (this.a.Headers["Content-Type"] == null)
			{
				Header header = Header.a(string.Format(CultureInfo.InvariantCulture, "{0}: {1}", new object[] { "Content-Type", A_0 }));
				if (header != null)
				{
					this.a.Headers.b(header);
				}
			}
			else
			{
				this.a.ContentTypeHeader.Value = A_0;
			}
			if (this.a.Headers["Content-Transfer-Encoding"] == null)
			{
				this.a.Headers.Add("Content-Transfer-Encoding", "quoted-printable", false);
				this.a.MimePartTransferEncoding = MailTransferEncoding.QuotedPrintable;
			}
			if (A_2)
			{
				this.a.Headers.Clear();
			}
			if (A_1 != null)
			{
				this.a.Headers.a(A_1);
			}
		}

		// Token: 0x06002DFF RID: 11775 RVA: 0x000DDABF File Offset: 0x000DCABF
		internal TextBodyPart(MimePart A_0, bool A_1)
		{
			if (A_0 == null)
			{
				throw new ArgumentNullException("part == null");
			}
			this.a = A_0;
			this.c = A_1;
		}

		/// <summary>
		/// Creates a new instance of <see cref="T:MailBee.Mime.TextBodyPart" /> object from the specified <see cref="T:MailBee.Mime.MimePart" /> object.
		/// <seealso cref="T:MailBee.Mime.MimePart" />
		/// </summary>
		/// <param name="src">The <see cref="T:MailBee.Mime.MimePart" /> object from which to create the text part.</param>
		/// <example>A similar example (creating attachments from MIME parts) is available in <see cref="M:MailBee.ImapMail.Envelope.GetEnvelopeItem(System.String,System.Boolean)" />
		/// method documentation.</example>
		// Token: 0x06002E00 RID: 11776 RVA: 0x000DDAE3 File Offset: 0x000DCAE3
		public TextBodyPart(MimePart src)
			: this(src, false)
		{
		}

		// Token: 0x06002E01 RID: 11777 RVA: 0x000DDAF0 File Offset: 0x000DCAF0
		internal TextBodyPart d()
		{
			TextBodyPart textBodyPart = new TextBodyPart(this.Headers["Content-Type"], null, true);
			foreach (object obj in this.Headers)
			{
				Header header = (Header)obj;
				textBodyPart.Headers.b(header);
			}
			textBodyPart.Charset = this.Charset;
			textBodyPart.Text = this.Text;
			textBodyPart.TransferEncoding = this.TransferEncoding;
			return textBodyPart;
		}

		// Token: 0x04001FAA RID: 8106
		private MimePart a;

		// Token: 0x04001FAB RID: 8107
		private bool b;

		// Token: 0x04001FAC RID: 8108
		private bool c;

		// Token: 0x04001FAD RID: 8109
		private TextBodyPartCollection d;

		// Token: 0x04001FAE RID: 8110
		private string e;
	}
}
