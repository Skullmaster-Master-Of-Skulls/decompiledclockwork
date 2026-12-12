using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Provides properties and methods which affect how the mail message is being built from 
	/// the <see cref="T:MailBee.Mime.MailMessage" /> object properties and collections into the message raw data (in MIME format). 
	/// <seealso cref="T:MailBee.Mime.MailMessage" />
	/// <seealso cref="P:MailBee.Mime.MailMessage.Builder" />
	/// <seealso cref="P:MailBee.Mime.MailMessage.Parser" />
	/// </summary>
	/// <remarks>
	/// <para>This class allows the developer to tune how a new mail message will be generated
	/// from <see cref="T:MailBee.Mime.MailMessage" /> properties and collections. This may include
	/// automatic creation of plain-text version of the HTML body, setting <see cref="P:MailBee.Mime.MailMessage.Date" /> and <see cref="P:MailBee.Mime.MailMessage.MessageID" />
	/// values, and much more. A new mail message is a message created with MailBee.</para>
	/// <para>To tune how an existing mail message should be being parsed, use <see cref="P:MailBee.Mime.MailMessage.Parser">MailMessage.Parser</see> property.
	/// An existing mail message is a message received from another source (such as file, stream, mail server, etc).</para>
	/// <para>A message can be both existing and new. For instance, if you have received a message from the mail server (this makes this message existing),
	/// modified it and are re-sending it again. This will produce a new message (although it's based on another existing message).</para>
	/// <note><see cref="T:MailBee.Mime.MessageBuilderConfig" /> object cannot be used on its own. To access its members,
	/// use <see cref="P:MailBee.Mime.MailMessage.Builder">MailMessage.Builder</see> property.</note>
	/// </remarks>
	/// <example>
	/// The sample creates a new message, enables automatic creation of the plain-text version of the HTML body,
	/// and saves the message to disk.
	/// <code lang="C#">
	/// // To use the code below, import MailBee namespaces at the top of your code.
	/// using MailBee;
	/// using MailBee.Mime;
	///
	/// // Create a new MailMessage object.
	/// MailMessage msg = new MailMessage();
	///
	/// // Tell MailBee to create plain-text version of the HMTL body.
	/// msg.Builder.HtmlToPlainMode = HtmlToPlainAutoConvert.IfNoPlain;
	///
	/// // Set the HTML body contents.
	/// msg.BodyHtmlText = @"&lt;html&gt;&lt;b&gt;Hello&lt;/b&gt;, &lt;i&gt;World&lt;/i&gt;!&lt;/html&gt;";
	///
	/// // Save the message into a folder. The plain-text version will be
	/// // created at this point along with generating MIME source of the message.
	/// msg.SaveMessage(@"C:\Temp\TestMail.eml");
	/// </code>
	/// <code lang="VB">
	/// ' To use the code below, import MailBee namespaces at the top of your code.
	/// Imports MailBee
	/// Imports MailBee.Mime
	///
	/// ' Create a new MailMessage object.
	/// Dim msg As New MailMessage
	///
	/// ' Tell MailBee to create plain-text version of the HMTL body.
	/// msg.Builder.HtmlToPlainMode = HtmlToPlainAutoConvert.IfNoPlain
	///
	/// ' Set the HTML body contents.
	/// msg.BodyHtmlText = "&lt;html&gt;&lt;b&gt;Hello&lt;/b&gt;, &lt;i&gt;World&lt;/i&gt;!&lt;/html&gt;"
	///
	/// ' Save the message into a folder. The plain-text version will be
	/// ' created at this point along with generating MIME source of the message.
	/// msg.SaveMessage("C:\Temp\TestMail.eml")
	/// </code>
	/// </example>
	// Token: 0x02000561 RID: 1377
	public class MessageBuilderConfig
	{
		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06002D47 RID: 11591 RVA: 0x000DAD15 File Offset: 0x000D9D15
		// (set) Token: 0x06002D48 RID: 11592 RVA: 0x000DAD1D File Offset: 0x000D9D1D
		internal bool NeedToRebuild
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
		/// Gets or sets the delegate to be called whenever MailBee tries to import the resource referenced in the HTML body and replace it with CID.
		/// </summary>
		/// <value>The default value is a null reference (<b>Nothing</b> in Visual Basic).</value>
		/// <remarks>Setting this property only makes sense before calling <see cref="M:MailBee.Mime.MailMessage.LoadBodyText(System.String,MailBee.Mime.MessageBodyType,System.Text.Encoding,MailBee.Mime.ImportBodyOptions)" /> or
		/// <see cref="M:MailBee.Mime.MailMessage.ImportRelatedFiles(MailBee.Mime.ImportRelatedFilesOptions)" /> methods. See <see cref="T:MailBee.Mime.ReplaceUriWithCidHandler" /> topic for details.</remarks>
		/// <example>
		/// This sample loads some HTML from a file including referenced images. However, images from "https" resources
		/// are not imported and their &lt;IMG SRC&gt; remain intact.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static bool SkipSecureResources(string uri)
		/// 	{
		/// 		if (uri.ToLower().StartsWith("https:"))
		/// 		{
		/// 			return false;
		/// 		}
		/// 		return true;
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		MailMessage msg = new MailMessage();
		///
		/// 		// Set the delegate and import HTML with related resources. All the references starting with "https:"
		/// 		// will be left intact. Other references will be replaced with CIDs generated by MailBee and the files
		/// 		// mentioned by these references will be attaced to the message. Each attachment will have Content-ID
		/// 		// equal to the corresponding CID in the HTML body.
		/// 		msg.Builder.OnReplaceUriWithCid = new ReplaceUriWithCidHandler(SkipSecureResources);
		/// 		msg.LoadBodyText(@"C:\Temp\test.html", MessageBodyType.Html, null,
		/// 			ImportBodyOptions.ImportRelatedFiles | ImportBodyOptions.ImportRelatedFilesFromUris);
		///
		/// 		msg.SaveMessage(@"C:\Temp\test.eml");
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Class Sample
		/// 	Shared Function SkipSecureResources(ByVal uri As String) As Boolean
		/// 		If uri.ToLower().StartsWith("https:") Then
		/// 			Return False
		/// 		End If
		/// 		Return True
		/// 	End Function
		///
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim msg As MailMessage = New MailMessage() 
		///
		/// 		' Set the delegate and import HTML with related resources. All the references starting with "https:"
		/// 		' will be left intact. Other references will be replaced with CIDs generated by MailBee and the files
		/// 		' mentioned by these references will be attaced to the message. Each attachment will have Content-ID
		/// 		' equal to the corresponding CID in the HTML body.
		/// 		msg.Builder.OnReplaceUriWithCid = AddressOf SkipSecureResources
		/// 		msg.LoadBodyText("C:\Temp\test.html", MessageBodyType.Html, Nothing, _
		/// 			ImportBodyOptions.ImportRelatedFiles Or ImportBodyOptions.ImportRelatedFilesFromUris)
		///
		/// 		msg.SaveMessage("C:\Temp\test.eml")
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06002D49 RID: 11593 RVA: 0x000DAD26 File Offset: 0x000D9D26
		// (set) Token: 0x06002D4A RID: 11594 RVA: 0x000DAD2E File Offset: 0x000D9D2E
		public ReplaceUriWithCidHandler OnReplaceUriWithCid
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		/// <summary>
		/// Gets or sets the character to be used as a delimiter for e-mail addresses.
		/// <seealso cref="T:MailBee.Mime.MailMessage" />
		/// </summary>
		/// <value>An <see cref="T:MailBee.Mime.AddressDelimeterChar" /> value representing the delimiter character.</value>
		/// <remarks>
		/// <para>This property allows the developer to select a comma (",") or semicolon (";") character to be used
		/// as a delimiter for e-mail addresses when composing e-mail address strings consisting of multiple e-mail addresses.
		/// The default value is <see cref="F:MailBee.Mime.AddressDelimeterChar.Comma" />.</para>
		/// <para>This property has no effect on parsing e-mail address strings. During parsing, MailBee accepts both comma and semicolon
		/// as valid delimiters.</para>
		/// <note><see cref="T:MailBee.Mime.MessageBuilderConfig" /> object cannot be used on its own. To access its members,
		/// the developer should use <see cref="P:MailBee.Mime.MailMessage.Builder">MailMessage.Builder</see> property.</note>
		/// </remarks>
		/// <example>
		/// The sample creates a new message, sets two recipient e-mail addresses, and demonstrates the effect of changing the delimiter character.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // Create a new MailMessage object.
		/// MailMessage msg = new MailMessage();
		///
		/// // Add message recipients.
		/// msg.To.Add("jdoe@domain.com");
		/// msg.To.Add("bill@domain.com");
		///
		/// // Set semicolon as a delimiter character.
		/// msg.Builder.AddressDelimeter = AddressDelimeterChar.Semicolon;
		///
		/// Console.WriteLine(msg.To.AsString);
		///
		/// // Set comma as a delimiter character.
		/// msg.Builder.AddressDelimeter = AddressDelimeterChar.Comma;
		///
		/// Console.WriteLine(msg.To.AsString);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' Create a new MailMessage object.
		/// Dim msg As New MailMessage
		///
		/// ' Add message recipients.
		/// msg.To.Add("jdoe@domain.com")
		/// msg.To.Add("bill@domain.com")
		///
		/// ' Set semicolon as a delimiter character.
		/// msg.Builder.AddressDelimeter = AddressDelimeterChar.Semicolon
		///
		/// Console.WriteLine(msg.To.AsString)
		///
		/// ' Set comma as a delimiter character.
		/// msg.Builder.AddressDelimeter = AddressDelimeterChar.Comma
		///
		/// Console.WriteLine(msg.To.AsString)
		/// </code>
		/// </example>
		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06002D4B RID: 11595 RVA: 0x000DAD37 File Offset: 0x000D9D37
		// (set) Token: 0x06002D4C RID: 11596 RVA: 0x000DAD3F File Offset: 0x000D9D3F
		public AddressDelimeterChar AddressDelimeter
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
		/// Gets or sets the condition which triggers automatic conversion of the HTML body of the message into plain-text.
		/// <seealso cref="T:MailBee.Mime.MailMessage" />
		/// </summary>
		/// <value>
		/// An <see cref="T:MailBee.Mime.HtmlToPlainAutoConvert" /> value which specifies when the HTML body of the message should be
		/// automatically converted into the plain-text body. The default value is <see cref="F:MailBee.Mime.HtmlToPlainAutoConvert.IfNoPlain" />.
		/// </value>
		/// <remarks>
		/// This property controls the condition of automatic converting of the HTML body of the message into plain-text. The original HTML version
		/// will not be removed anyway, the plain-text version will be added as alternative body.
		/// <note><see cref="T:MailBee.Mime.MessageBuilderConfig" /> object cannot be used on its own. To access its members, 
		/// the developer should use <see cref="P:MailBee.Mime.MailMessage.Builder">MailMessage.Builder</see> property.</note>
		/// </remarks>
		/// <example>
		/// The example is available in <see cref="T:MailBee.Mime.MessageBuilderConfig" /> topic.
		/// </example>
		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06002D4D RID: 11597 RVA: 0x000DAD4F File Offset: 0x000D9D4F
		// (set) Token: 0x06002D4E RID: 11598 RVA: 0x000DAD57 File Offset: 0x000D9D57
		public HtmlToPlainAutoConvert HtmlToPlainMode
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
		/// Gets or sets the options which affect automatic conversion of the HTML body into plain-text.
		/// <seealso cref="P:MailBee.Mime.MessageBuilderConfig.HtmlToPlainMode" />
		/// </summary>
		/// <value>
		/// A set of flags affecting how the HTML body of the message is
		/// converted into plain-text. The default value is <see cref="F:MailBee.Mime.HtmlToPlainConvertOptions.None" />.
		/// </value>
		/// <remarks>
		/// This property is usually used in conjunction with <see cref="P:MailBee.Mime.MessageBuilderConfig.HtmlToPlainMode" /> property.
		/// <note><see cref="T:MailBee.Mime.MessageBuilderConfig" /> object cannot be used on its own. To access its members,
		/// the developer should use <see cref="P:MailBee.Mime.MailMessage.Builder">MailMessage.Builder</see> property.</note>
		/// </remarks>
		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06002D4F RID: 11599 RVA: 0x000DAD67 File Offset: 0x000D9D67
		// (set) Token: 0x06002D50 RID: 11600 RVA: 0x000DAD6F File Offset: 0x000D9D6F
		public HtmlToPlainConvertOptions HtmlToPlainOptions
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
				this.b = true;
			}
		}

		/// <summary>
		/// Gets or sets the path to the folder from which to take the files related to the message.
		/// <seealso cref="M:MailBee.Mime.MailMessage.LoadBodyText(System.String,MailBee.Mime.MessageBodyType,System.Text.Encoding,MailBee.Mime.ImportBodyOptions)" />
		/// <seealso cref="M:MailBee.Mime.MailMessage.ImportRelatedFiles(MailBee.Mime.ImportRelatedFilesOptions)" />
		/// </summary>
		/// <value>
		/// A string containing the path to the folder containing the files related to the message.
		/// The default value is an empty string which means the files will be searched in the
		/// current folder or in the folder where the HTML file being imported resides.
		/// </value>
		/// <remarks>
		/// <para>MailBee uses this property value when importing files denoted by relative paths only.
		/// For absolute paths, this property is NOT used. For instance,
		/// if certain &lt;IMG&gt; tag looks like <i>&lt;IMG SRC="C:\Pictures\1.jpg"&gt;</i>, <i>&lt;IMG SRC="file:///C:/Docs/picture.gif"&gt;</i> or
		/// <i>&lt;IMG SRC="http://www.company.com/logo.png"&gt;</i>, it contains absolute path, not relative. Examples of relative paths are
		/// <i>&lt;IMG SRC="logo.png"&gt;</i>, <i>&lt;IMG SRC="/picture.gif"&gt;</i>, <i>&lt;IMG SRC="subfolder\logo.png"&gt;</i>. In other words, a relative path
		/// does not contain the entire path. To constuct the entire path, the relative path needs to be prepended with certain base path.
		/// If this base path is not the current folder in your case, you need to specify it in this property.</para>
		/// <para><see cref="P:MailBee.Mime.MessageBuilderConfig.RelatedFilesFolder" /> may contain an URI (URL) as well as a local filesystem path.
		/// In this case, MailBee will assume that relative paths lead to the resources located on the web.</para>
		/// <para><see cref="P:MailBee.Mime.MessageBuilderConfig.RelatedFilesFolder" /> property will have effect only if it is set BEFORE related files get imported. The methods which may import them are
		/// <see cref="M:MailBee.Mime.MailMessage.LoadBodyText(System.String,MailBee.Mime.MessageBodyType,System.Text.Encoding,MailBee.Mime.ImportBodyOptions)" /> and <see cref="M:MailBee.Mime.MailMessage.ImportRelatedFiles(MailBee.Mime.ImportRelatedFilesOptions)" />.</para>
		/// <note><see cref="T:MailBee.Mime.MessageBuilderConfig" /> object cannot be used on its own. To access its members, 
		/// the developer should use <see cref="P:MailBee.Mime.MailMessage.Builder">MailMessage.Builder</see> property.</note>
		/// </remarks>
		/// <example>
		/// This sample creates a new mail message and loads the message body from HTML file.
		/// The body charset is set to <i>Windows-1252</i> and it's allowed to import related files from the local filesystem and from the web.
		/// For relative paths, <i>C:\Temp</i> location on the local filesystem will be used as a base path.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System.Text;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// MailMessage newMsg = new MailMessage();
		/// newMsg.Builder.RelatedFilesFolder = @"C:\Temp";
		/// newMsg.LoadBodyText(@"C:\Docs\TestMail.htm",
		/// 	MessageBodyType.Html,
		/// 	Encoding.GetEncoding("Windows-1252"),
		/// 	ImportBodyOptions.ImportRelatedFiles | 
		/// 	ImportBodyOptions.ImportRelatedFilesFromUris);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code.
		/// Imports System.Text
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Dim newMsg As New MailMessage
		/// newMsg.Builder.RelatedFilesFolder = "C:\Temp"
		/// newMsg.LoadBodyText("C:\Docs\TestMail.htm", _
		/// 	MessageBodyType.Html, _
		/// 	Encoding.GetEncoding("Windows-1252"), _
		/// 	ImportBodyOptions.ImportRelatedFiles Or _
		/// 	ImportBodyOptions.ImportRelatedFilesFromUris)
		/// </code>
		/// </example>
		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06002D51 RID: 11601 RVA: 0x000DAD7F File Offset: 0x000D9D7F
		// (set) Token: 0x06002D52 RID: 11602 RVA: 0x000DAD87 File Offset: 0x000D9D87
		public string RelatedFilesFolder
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		/// <summary>
		/// Indicates whether BCC header should be removed from the message when it gets sent or submitted to the pickup folder.
		/// <seealso cref="P:MailBee.Mime.MailMessage.Bcc" />
		/// </summary>
		/// <value>
		/// <b>true</b> if BCC header should be removed before sending the message; otherwise, <b>false</b>.
		/// The default value is <b>true</b>.
		/// </value>
		/// <remarks>
		/// The message will be delivered to BCC recipients in any case (regardless of <see cref="P:MailBee.Mime.MessageBuilderConfig.RemoveBccOnSend" /> value).
		/// <note><see cref="T:MailBee.Mime.MessageBuilderConfig" /> object cannot be used on its own. To access its members,
		/// the developer should use <see cref="P:MailBee.Mime.MailMessage.Builder">MailMessage.Builder</see> property.</note>
		/// <note>This property is ignored when the message is being sent via EWS rather than SMTP (EWS limitation). Exchange server always removes BCC.</note>
		/// </remarks>
		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06002D53 RID: 11603 RVA: 0x000DAD90 File Offset: 0x000D9D90
		// (set) Token: 0x06002D54 RID: 11604 RVA: 0x000DAD98 File Offset: 0x000D9D98
		public bool RemoveBccOnSend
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
		/// Indicates whether the current date and time should be added to the message at the moment of sending or submitting to the pickup folder.
		/// <seealso cref="P:MailBee.Mime.MailMessage.Date" />
		/// </summary>
		/// <value>
		/// <b>true</b> if the current date and time should be put into Date header of the message
		/// at the very moment of sending or submitting to the pickup folder;
		/// otherwise, <b>false</b>. The default value is <b>true</b>.
		/// </value>
		/// <remarks>
		/// <see cref="T:MailBee.Mime.MessageBuilderConfig" /> object cannot be used on its own. To access its members, 
		/// the developer should use <see cref="P:MailBee.Mime.MailMessage.Builder">MailMessage.Builder</see> property.
		/// <note>When submitting messages to the pickup folder, you may want to set this property to <b>false</b>
		/// and make the actual SMTP agent (like MailBee.NET Queue) set this value when connecting to the SMTP server.
		/// Otherwise, if e-mails are generated and delivered at a different time, the spam filter on the recipient's end
		/// may consider your e-mails spam. This is because it's common for spam e-mails to have different creation and delivery dates.</note>
		/// <note>This property is ignored when the message is being sent via EWS rather than SMTP (EWS limitation).</note>
		/// </remarks>
		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06002D55 RID: 11605 RVA: 0x000DADA1 File Offset: 0x000D9DA1
		// (set) Token: 0x06002D56 RID: 11606 RVA: 0x000DADA9 File Offset: 0x000D9DA9
		public bool SetDateOnSend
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
		/// Indicates if Message-ID header should be set to a new unique value and added to the message at the moment of sending or submitting to the pickup folder.
		/// <seealso cref="P:MailBee.Mime.MailMessage.MessageID" />
		/// </summary>
		/// <value>
		/// <b>true</b> if a new unique Message-ID should be added to the message at the moment of sending or submitting to the pickup folder;
		/// otherwise, <b>false</b>. The default value is <b>true</b>.
		/// </value>
		/// <remarks>
		/// <see cref="T:MailBee.Mime.MessageBuilderConfig" /> object cannot be used on its own.
		/// To access its members, the developer should use <see cref="P:MailBee.Mime.MailMessage.Builder">MailMessage.Builder</see> property.
		/// </remarks>
		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06002D57 RID: 11607 RVA: 0x000DADB2 File Offset: 0x000D9DB2
		// (set) Token: 0x06002D58 RID: 11608 RVA: 0x000DADBA File Offset: 0x000D9DBA
		public bool SetMessageIDOnSend
		{
			get
			{
				return this.j;
			}
			set
			{
				this.j = value;
			}
		}

		// Token: 0x06002D59 RID: 11609 RVA: 0x000DADC3 File Offset: 0x000D9DC3
		internal MessageBuilderConfig(MailMessage A_0)
		{
			this.a = A_0;
		}

		/// <summary>
		/// Rebuilds the message accordingly the current settings.
		/// <seealso cref="T:MailBee.Mime.MailMessage" />
		/// </summary>
		/// <remarks>
		/// <para>The <see cref="P:MailBee.Mime.MailMessage.Builder" /> properties which affect building the message should be set BEFORE
		/// using this method. Otherwise, these options won't take effect.</para>
		/// <para>Normally, there is no need to call this method since MailBee automatically applies the current
		/// <see cref="P:MailBee.Mime.MailMessage.Builder" /> settings when building the MIME source of the message from its properties and collections.
		/// You should, however, call this method if you need to get the results of buiding the message without saving it into a file, sending it, etc.
		/// For instance, if you configured MailBee to generate plain-text version of the HTML body during building the message
		/// (actually, this convesion is turned on by default), you may want to get this plain-text version for some reason
		/// (i.e. you are not going to send the message now, you need this plain-text version itself). In this case, it's enough to call
		/// <see cref="M:MailBee.Mime.MessageBuilderConfig.Apply" /> method.</para>
		/// <para>Internally, <see cref="M:MailBee.Mime.MessageBuilderConfig.Apply" /> method just calls <see cref="M:MailBee.Mime.MailMessage.GetMessageRawData" /> method of the parent <see cref="T:MailBee.Mime.MailMessage" />
		/// object but does not return any value.</para>
		/// </remarks>
		/// <example>This sample creates a new message, loads HTML message body from HTML file,
		/// and generates plain-text body from the HTML body. The sample demonstrates that the plain-text body
		/// won't be generated until the message gets built (which occurs either when the MIME source of the message
		/// needs to be generated or when <see cref="M:MailBee.Mime.MessageBuilderConfig.Apply" /> method is called).
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Load the message body from HTML file.
		/// MailMessage msg = new MailMessage();
		/// msg.LoadBodyText(@"C:\Docs\index.htm", MessageBodyType.Html);
		///
		/// // Show the empty plain-text message body.
		/// Console.WriteLine(msg.BodyPlainText);
		/// Console.WriteLine("---------------------------------------");
		///
		/// // Build the message. Plain-text version will be created at this moment.
		/// msg.Builder.Apply();
		///
		/// // Show the generated plain-text message body.
		/// Console.WriteLine(msg.BodyPlainText);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Load the message body from HTML file.
		/// Dim msg As New MailMessage
		/// msg.LoadBodyText("C:\Docs\index.htm", MessageBodyType.Html)
		///
		/// ' Show the empty plain-text message body.
		/// Console.WriteLine(msg.BodyPlainText)
		/// Console.WriteLine("---------------------------------------")
		///
		/// ' Build the message. Plain-text version will be created at this moment.
		/// msg.Builder.Apply()
		///
		/// ' Show the generated plain-text message body.
		/// Console.WriteLine(msg.BodyPlainText)
		/// </code>
		/// </example>
		// Token: 0x06002D5A RID: 11610 RVA: 0x000DADF2 File Offset: 0x000D9DF2
		public void Apply()
		{
			if (this.a != null)
			{
				this.a.GetMessageRawData();
			}
		}

		// Token: 0x06002D5B RID: 11611 RVA: 0x000DAE08 File Offset: 0x000D9E08
		internal MessageBuilderConfig a(MailMessage A_0)
		{
			return new MessageBuilderConfig(A_0)
			{
				d = this.d,
				e = this.e,
				f = this.f,
				g = this.g,
				h = this.h,
				i = this.i,
				j = this.j
			};
		}

		/// <summary>
		/// Forces MailBee to build only the message header and leave the body section intact.
		/// </summary>
		/// <value>If <b>true</b>, MailBee recreates the header section and appends the existing body section without rebuilding it. If <b>false</b>,
		/// the entire message gets rebuilt. The default value is <b>false</b>.</value>
		/// <remarks>
		/// <para>You can use this property if you have an existing message and want to modify it by altering its headers only.</para>
		/// <note><see cref="T:MailBee.Mime.MessageBuilderConfig" /> object cannot be used on its own.
		/// To access its members, the developer should use <see cref="P:MailBee.Mime.MailMessage.Builder">MailMessage.Builder</see> property.
		/// </note>
		/// </remarks>
		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06002D5C RID: 11612 RVA: 0x000DAE6F File Offset: 0x000D9E6F
		// (set) Token: 0x06002D5D RID: 11613 RVA: 0x000DAE77 File Offset: 0x000D9E77
		public bool BuildHeaderOnly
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

		// Token: 0x04001F68 RID: 8040
		private MailMessage a;

		// Token: 0x04001F69 RID: 8041
		private bool b;

		// Token: 0x04001F6A RID: 8042
		private ReplaceUriWithCidHandler c;

		// Token: 0x04001F6B RID: 8043
		private AddressDelimeterChar d;

		// Token: 0x04001F6C RID: 8044
		private HtmlToPlainAutoConvert e;

		// Token: 0x04001F6D RID: 8045
		private HtmlToPlainConvertOptions f;

		// Token: 0x04001F6E RID: 8046
		private string g = string.Empty;

		// Token: 0x04001F6F RID: 8047
		private bool h = true;

		// Token: 0x04001F70 RID: 8048
		private bool i = true;

		// Token: 0x04001F71 RID: 8049
		private bool j = true;

		// Token: 0x04001F72 RID: 8050
		private bool k;
	}
}
