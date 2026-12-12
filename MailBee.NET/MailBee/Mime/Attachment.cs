using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using a;
using a.h;
using a.i;
using MailBee.Tnef;

namespace MailBee.Mime
{
	/// <summary>
	/// Provides properties and methods for constructing or examining a single attachment to the mail message.
	/// <seealso cref="T:MailBee.Mime.AttachmentCollection" />
	/// </summary>
	/// <remarks>
	/// <para>All the attachments to the message (including embedded pictures) are stored in <see cref="P:MailBee.Mime.MailMessage.Attachments" /> collection of the <see cref="T:MailBee.Mime.MailMessage" /> object.</para>
	/// <para>You can also create MDN attachments (deliver-status reports). See <see cref="M:MailBee.Mime.AttachmentCollection.Add(System.String,System.String,MailBee.Mime.HeaderCollection,MailBee.Mime.MailTransferEncoding)" /> for details.</para>
	/// </remarks>
	/// <example>
	/// This sample loads the message from .EML file and displays filenames of all attachments to this message.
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
	/// // For every attachment...
	/// foreach (Attachment attach in msg.Attachments)
	/// {
	/// 	// ...show the filename of the attachment.
	/// 	Console.WriteLine("Attachment name is " + attach.Filename);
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
	/// ' For every attachment...
	/// For Each attach As Attachment In msg.Attachments
	/// 	' ...show the filename of the attachment.
	/// 	Console.WriteLine("Attachment name is " &amp; attach.Filename)
	/// Next
	/// </code>
	/// </example>
	// Token: 0x02000527 RID: 1319
	public class Attachment
	{
		/// <summary>
		/// Gets the attachment as <see cref="T:MailBee.Mime.MimePart" /> object.
		/// </summary>
		/// <value>
		/// A <see cref="T:MailBee.Mime.MimePart" /> object representing the attachment of the mail message as a MIME part.
		/// </value>
		/// <remarks>
		/// <para><see cref="T:MailBee.Mime.MimePart" /> corresponding to the given attachment provides access to those properties that are not available 
		/// in <see cref="T:MailBee.Mime.Attachment" /> but accessible in <see cref="T:MailBee.Mime.MimePart" /> only.</para>
		/// <para>To get the root part of the MIME parts tree of the message, use <see cref="P:MailBee.Mime.MailMessage.MimePartTree" /> property
		/// of <see cref="T:MailBee.Mime.MailMessage" /> object. <see cref="P:MailBee.Mime.MailMessage.MimePartTree" /> MIME part contains
		/// all the MIME parts of the message.</para>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and displays Content-Disposition of all attachments
		/// of this message. Content-Disposition value is not available in <see cref="T:MailBee.Mime.Attachment" /> object but can be retrieved
		/// using <see cref="T:MailBee.Mime.MimePart" /> object.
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
		/// // For every attachment...
		/// foreach (Attachment attach in msg.Attachments)
		/// {
		/// 	// ...show the filename and content-disposition of the attachment.
		/// 	Console.WriteLine("Attachment name: " + attach.Filename);
		/// 	Console.WriteLine("Disposition: " + attach.AsMimePart.Disposition);
		/// 	Console.WriteLine();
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
		/// ' For every attachment...
		/// For Each attach As Attachment In msg.Attachments
		/// 	' ...show the filename and content-disposition of the attachment.
		/// 	Console.WriteLine("Attachment name: " &amp; attach.Filename)
		/// 	Console.WriteLine("Disposition: " &amp; attach.AsMimePart.Disposition)
		/// 	Console.WriteLine()
		/// Next
		/// </code>
		/// </example>
		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06002B6C RID: 11116 RVA: 0x000CCD33 File Offset: 0x000CBD33
		public MimePart AsMimePart
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets the Content-ID value of the attachment.
		/// <seealso cref="P:MailBee.Mime.Attachment.ContentLocation" />
		/// <seealso cref="P:MailBee.Mime.Attachment.IsInline" />
		/// </summary>
		/// <value>
		/// A string containing the Content-ID (CID) value of the attachment, or an empty string if the attachment has no Content-ID.
		/// </value>
		/// <remarks>
		/// <para>
		/// Each attachment which is referenced in the message body (e.g. a picture in HTML body) usually has a
		/// Content-ID header which is used to reference this attachment from the message body. 
		/// </para>
		/// <para>
		/// For instance, if the HTML body contains <i>&lt;IMG SRC="cid:picture1"&gt;</i>, it's expected there is an attached image with
		/// Content-ID <i>picture1</i>. This image must be displayed in place of <i>&lt;IMG SRC="cid:picture1"&gt;</i> tag when the HTML
		/// body is being rendered.
		/// </para>
		/// <note>MailBee.NET has special features for displaying HTML body with embedded pictures. See <see cref="M:MailBee.Mime.MailMessage.SaveHtmlAndRelatedFiles(System.String)" />
		/// and <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles" /> methods for more information.</note>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and displays CIDs of each attachment.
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
		/// // For every attachment...
		/// foreach (Attachment attach in msg.Attachments)	
		/// {
		/// 	// ...show the attachment identifier.
		/// 	Console.WriteLine("CID is " + attach.ContentID);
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
		/// ' For every attachment...
		/// For Each attach As Attachment In msg.Attachments
		/// 	' ...show the attachment identifier.
		/// 	Console.WriteLine("CID is " &amp; attach.ContentID)
		/// Next
		/// </code>
		/// </example>
		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06002B6D RID: 11117 RVA: 0x000CCD3C File Offset: 0x000CBD3C
		public string ContentID
		{
			get
			{
				char[] array = new char[] { ' ', '<', '>' };
				if (this.a != null && this.a.Headers != null)
				{
					Header header = this.a.Headers.a("Content-ID");
					if (header != null)
					{
						if (this.a.ParentMessage != null)
						{
							return this.a.ParentMessage.f(header.Value.Trim(array));
						}
						return header.Value.Trim(array);
					}
				}
				return string.Empty;
			}
		}

		/// <summary>
		/// Gets the content location of the attachment.
		/// <seealso cref="P:MailBee.Mime.Attachment.ContentID" />
		/// <seealso cref="P:MailBee.Mime.Attachment.Headers" />
		/// </summary>
		/// <value>
		/// A string containing the attachment's content location taken from Content-Location header,
		/// or an empty string if Content-Location header is not set.
		/// </value>
		/// <remarks><see cref="P:MailBee.Mime.Attachment.ContentLocation" />, if present, is typically a URL to the resource
		/// (where resource is the attachment data). Some mail clients, however,
		/// place Content-ID value in <see cref="P:MailBee.Mime.Attachment.ContentLocation" />. Thus, if Content-ID is expected
		/// and <see cref="P:MailBee.Mime.Attachment.ContentID" /> header is missing while <see cref="P:MailBee.Mime.Attachment.ContentLocation" /> is present,
		/// MailBee uses its value as Content-ID of the resource.</remarks>
		/// <example>This sample loads the message from .EML file and displays content location of each attachment of the message.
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
		/// // For every attachment...
		/// foreach (Attachment attach in msg.Attachments)			 
		/// {
		/// 	// ...show attachment content location.
		/// 	Console.WriteLine("The location is " + attach.ContentLocation);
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
		/// ' For every attachment...
		/// For Each attach As Attachment In msg.Attachments
		/// 	' ...show attachment content location.
		/// 	Console.WriteLine("The location is " &amp; attach.ContentLocation)
		/// Next
		/// </code>
		/// </example>
		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06002B6E RID: 11118 RVA: 0x000CCDC8 File Offset: 0x000CBDC8
		public string ContentLocation
		{
			get
			{
				if (this.a != null && this.a.Headers != null)
				{
					Header header = this.a.Headers.a("Content-Location");
					if (header != null)
					{
						if (this.a.ParentMessage != null)
						{
							return this.a.ParentMessage.f(header.Value);
						}
						return header.Value;
					}
				}
				return string.Empty;
			}
		}

		/// <summary>
		/// Gets the content type of the attachment.
		/// <seealso cref="P:MailBee.Mime.Attachment.Headers" />
		/// </summary>
		/// <value>
		/// A string containing the attachment's content type taken from Content-Type header,
		/// or an empty string if the content type is not set.
		/// </value>
		/// <remarks>
		/// Some examples of attachment content types:
		/// <list type="bullet">
		/// <item><description>text/plain</description></item>
		/// <item><description>text/html</description></item>
		/// <item><description>text/calendar</description></item>
		/// <item><description>multipart/related</description></item>
		/// <item><description>multipart/alternative</description></item>
		/// <item><description>multipart/mixed</description></item>
		/// <item><description>application/x-zip-compressed</description></item>
		/// <item><description>application/msword</description></item>
		/// </list>
		/// <para>When adding an attachment to the e-mail message (for instance, using <see cref="M:MailBee.Mime.AttachmentCollection.Add(System.String)" /> method 
		/// of <see cref="T:MailBee.Mime.AttachmentCollection" />) and the content type is not specified, MailBee automatically determines its content type
		/// according to the file extension.
		/// </para>   
		/// </remarks>
		/// <example>This sample loads the message from .EML file and displays the content type of each attachment.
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
		/// // For every attachment...
		/// foreach (Attachment attach in msg.Attachments)			 
		/// {
		/// 	// ...show attachment type.
		/// 	Console.WriteLine("The type is " + attach.ContentType);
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
		/// ' For every attachment...
		/// For Each attach As Attachment In msg.Attachments
		/// 	' ...show attachment type.
		/// 	Console.WriteLine("The type is " &amp; attach.ContentType)
		/// Next
		/// </code>
		/// </example>
		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06002B6F RID: 11119 RVA: 0x000CCE34 File Offset: 0x000CBE34
		public string ContentType
		{
			get
			{
				if (this.a != null)
				{
					Header header = this.a.Headers.a("content-type");
					if (header != null)
					{
						if (this.a != null && this.a.ParentMessage != null)
						{
							return this.a.ParentMessage.f(header.Value);
						}
						return header.Value;
					}
				}
				return string.Empty;
			}
		}

		/// <summary>
		/// Gets the description of the attachment.
		/// <seealso cref="P:MailBee.Mime.Attachment.Headers" />
		/// </summary>
		/// <value>
		/// A string containing the attachment description taken from Content-Description header, or an empty string if Content-Description header is not set.
		/// The default value is an empty string.
		/// </value>
		/// <example>This sample loads the message from .EML file and displays the content description of each attachment.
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
		/// // For every attachment...
		/// foreach (Attachment attach in msg.Attachments)			 
		/// {
		/// 	// ...show the attachment description.
		/// 	Console.WriteLine("Description is " + attach.Description);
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
		/// ' For every attachment...
		/// For Each attach As Attachment In msg.Attachments
		/// 	' ...show the attachment description.
		/// 	Console.WriteLine("Description is " &amp; attach.Description)
		/// Next
		/// </code>
		/// </example>
		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06002B70 RID: 11120 RVA: 0x000CCE9C File Offset: 0x000CBE9C
		public string Description
		{
			get
			{
				if (this.a != null && this.a.Headers != null)
				{
					Header header = this.a.Headers.a("Description");
					if (header != null)
					{
						if (this.a.ParentMessage != null)
						{
							return this.a.ParentMessage.f(header.Value);
						}
						return header.Value;
					}
				}
				return string.Empty;
			}
		}

		/// <summary>
		/// Gets the original filename of the attachment.
		/// <seealso cref="P:MailBee.Mime.Attachment.Name" />
		/// <seealso cref="P:MailBee.Mime.Attachment.Filename" />
		/// <seealso cref="P:MailBee.Mime.Attachment.SavedAs" />
		/// </summary>
		/// <value>
		/// A string containing the original filename of the attachment.
		/// </value>
		/// <remarks>
		/// <para>The value of this property is taken from <i>filename</i> parameter of <i>Content-Disposition</i> header.</para>
		/// <para>If <i>Content-Disposition</i> header or <i>filename</i> parameter is missing, <see cref="P:MailBee.Mime.Attachment.FilenameOriginal" /> property will contain
		/// an empty string, while <see cref="P:MailBee.Mime.Attachment.Filename" /> property will be set to non-empty value (taken from other headers or autogenerated by MailBee).</para>
		/// <para>
		/// The developer can use <see cref="P:MailBee.Mime.Attachment.FilenameOriginal" /> to get the real name of the attached file as it was specified in the e-mail.
		/// To get the unique filename of the attachment within the <see cref="P:MailBee.Mime.MailMessage.Attachments" /> collection,
		/// use <see cref="P:MailBee.Mime.Attachment.Filename" /> property.
		/// </para>
		/// <para>For instance, when two files with equal filenames <i>cat.jpg</i> are attached to the message, their original filenames
		/// will be <i>cat.jpg</i> for both the files, but their <see cref="P:MailBee.Mime.Attachment.Filename" /> values will be <i>cat.jpg</i> and <i>cat[1].jpg</i>.
		/// </para>
		/// Thus, <see cref="P:MailBee.Mime.Attachment.Filename" /> is usually equal to <see cref="P:MailBee.Mime.Attachment.FilenameOriginal" /> of the same attachment, but it may be different sometimes.
		/// </remarks>
		/// <example>This sample loads the message from .EML file and displays the original filename of each attachment.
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
		/// // For every attachment...
		/// foreach (Attachment attach in msg.Attachments)			 
		/// {
		/// 	// ...show the original filename of the attachment.
		/// 	Console.WriteLine("Filename is " + attach.FilenameOriginal);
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
		/// ' For every attachment...
		/// For Each attach As Attachment In msg.Attachments
		/// 	' ...show the original filename of the attachment.
		/// 	Console.WriteLine("Filename is " &amp; attach.FilenameOriginal)
		/// Next
		/// </code>
		/// </example>
		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06002B71 RID: 11121 RVA: 0x000CCF08 File Offset: 0x000CBF08
		public string FilenameOriginal
		{
			get
			{
				if (this.a != null && this.a.ParentMessage != null && this.a.ParentMessage.Parser != null && this.a.ParentMessage.Parser.HeadersAsHtml)
				{
					return global::a.i.b.j(this.FilenameOriginalInternal);
				}
				return this.FilenameOriginalInternal;
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06002B72 RID: 11122 RVA: 0x000CCF68 File Offset: 0x000CBF68
		internal string FilenameOriginalInternal
		{
			get
			{
				if (this.a != null && this.a.Headers != null)
				{
					Header header = this.a.Headers.a("Content-Disposition");
					if (header != null && header.HeaderParameters != null)
					{
						foreach (object obj in header.HeaderParameters)
						{
							global::a.i.n n = (global::a.i.n)obj;
							if (string.Compare(n.a(), "filename", true) == 0)
							{
								return (this.a.ParentMessage != null) ? this.a.ParentMessage.f(n.c()) : n.c();
							}
						}
					}
				}
				return string.Empty;
			}
		}

		// Token: 0x06002B73 RID: 11123 RVA: 0x000CD044 File Offset: 0x000CC044
		internal void c(string A_0)
		{
			this.b = A_0;
		}

		/// <summary>
		/// Gets the full path to the attachment which was saved to disk.
		/// <seealso cref="P:MailBee.Mime.Attachment.Name" />
		/// <seealso cref="P:MailBee.Mime.Attachment.Filename" />
		/// <seealso cref="P:MailBee.Mime.Attachment.FilenameOriginal" />
		/// </summary>
		/// <value>
		/// A string containing the full path to the attachment which was saved to disk, or empty string if the attachment
		/// was not saved to disk yet.
		/// </value>
		/// <remarks>
		/// <para>This property is especially useful when the attachment was saved to disk implicitly (for instance, when all embedded pictures/files
		/// referenced in the HTML body were saved to disk by <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles" /> method call, and the developer
		/// wants to know the exact paths to the saved files).</para>
		/// <para>Filenames of such files depend on the way they were saved. Usually attachments are saved under the path specified by the developer
		/// if saving was explicit (e.g. with <see cref="M:MailBee.Mime.Attachment.Save(System.String,System.Boolean)" /> method); or if saving was implicit (e.g. with <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles" /> method), 
		/// attachments are saved to <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder">MailMessage.Parser.WorkingFolder</see>.</para>
		/// </remarks>
		/// <example>This sample loads the message from .EML file, saves every attachment to disk specifying only the folder,
		/// and displays the full path to each saved file.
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
		/// // For every attachment...
		/// foreach (Attachment attach in msg.Attachments)			 
		/// {
		/// 	// ...save the attachment into the specified folder overwriting the existing file if necessary,
		/// 	attach.SaveToFolder(@"C:\Temp\", true);
		///
		/// 	// and show the full path to the saved file.
		/// 	Console.WriteLine("The path is " + attach.SavedAs);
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
		/// ' For every attachment...
		/// For Each attach As Attachment In msg.Attachments
		/// 	' ...save the attachment into the specified folder overwriting the existing file if necessary,
		/// 	attach.SaveToFolder("C:\Temp\", True)
		///
		/// 	' and show the full path to the saved file.
		/// 	Console.WriteLine("The path is " &amp; attach.SavedAs)
		/// Next
		/// </code>
		/// </example>
		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06002B74 RID: 11124 RVA: 0x000CD050 File Offset: 0x000CC050
		public string SavedAs
		{
			get
			{
				if (this.a == null || this.a.ParentMessage == null)
				{
					return this.b;
				}
				if (this.a.ParentMessage.Parser != null && this.a.ParentMessage.Parser.HeadersAsHtml)
				{
					return global::a.i.b.j(this.b);
				}
				return this.a.ParentMessage.f(this.b);
			}
		}

		/// <summary>
		/// Gets the filename of the attachment.
		/// <seealso cref="P:MailBee.Mime.Attachment.Name" />
		/// <seealso cref="P:MailBee.Mime.Attachment.SavedAs" />
		/// <seealso cref="P:MailBee.Mime.Attachment.FilenameOriginal" />
		/// </summary>
		/// <value>
		/// A string containing the filename of the attachment. The value is NEVER an empty string.
		/// </value>
		/// <remarks>
		/// <para>Within the <see cref="P:MailBee.Mime.MailMessage.Attachments" /> collection, every attachment has the unique <see cref="P:MailBee.Mime.Attachment.Filename" />.</para>
		/// <para><see cref="P:MailBee.Mime.Attachment.Filename" /> property value is set accordingly the following considerations:
		/// <list type="bullet">
		/// <item><description>If <i>filename</i> parameter of <i>Content-Disposition</i> header is set,
		/// its value is passed to this property</description></item>
		/// <item><description>If <i>filename</i> parameter of <i>Content-Disposition</i> header is missing,
		/// <i>name</i> parameter of <i>Content-Type</i> header is used</description></item>
		/// <item><description>If the value obtained from the previous steps is an empty string,
		/// <see cref="P:MailBee.Mime.MailMessage.Subject" /> of the message is used</description></item>
		/// <item><description>If the value obtained from the previous steps is not a unique name
		/// (i.e. <see cref="P:MailBee.Mime.MailMessage.Attachments" /> collection already contains another
		/// attachment with the same <see cref="P:MailBee.Mime.Attachment.Filename" />), this value is extended with <i>[i]</i>
		/// where <i>i</i> is a unique number (1, 2, 3, etc). For instance, <i>picture.gif</i> becomes
		/// <i>picture[2].gif</i> if <see cref="P:MailBee.Mime.MailMessage.Attachments" /> collection already contains
		/// <i>picture.gif</i> and <i>picture[1].gif</i>.</description></item>
		/// </list>
		/// </para>
		/// <para>To get the real name of the attached file (as it appears in the e-mail message),
		/// use <see cref="P:MailBee.Mime.Attachment.FilenameOriginal" /> property.
		/// </para>
		/// <para>Thus, <see cref="P:MailBee.Mime.Attachment.Filename" /> is usually equal to <see cref="P:MailBee.Mime.Attachment.FilenameOriginal" /> of the same attachment, but it may be different sometimes.</para>
		/// <para>Other useful properties are <see cref="P:MailBee.Mime.Attachment.Name" /> (gets the friendly name of the attachment if available)
		/// and <see cref="P:MailBee.Mime.Attachment.SavedAs" /> (gets the full path to the file if the attachment was saved to disk).</para>
		/// </remarks>
		/// <example>This sample creates a new message, attaches 3 files, and displays the unique filename for
		/// each attached file. The sample demonstrates attaching files which will have the same filenames in the e-mail message
		/// (although their source locations are different). The message will have <i>1.jpg</i>, <i>1.jpg</i> and <i>2.jpg</i>
		/// attachments (these will be their <see cref="P:MailBee.Mime.Attachment.FilenameOriginal" /> values) while their unqiue <see cref="P:MailBee.Mime.Attachment.Filename" /> values
		/// will be <i>1.jpg</i>, <i>1[1].jpg</i> and <i>2.jpg</i>.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Create a new MailMessage object.
		/// MailMessage msg = new MailMessage();
		///
		/// // Attach some files.
		/// msg.Attachments.Add(@"C:\Temp\My_Images\1.jpg", "1.jpg");
		/// msg.Attachments.Add(@"C:\Temp\My_Images\2.jpg", "1.jpg");
		/// msg.Attachments.Add(@"C:\Temp\Other_Images\1.jpg", "2.jpg");
		///
		/// // For every attachment...
		/// foreach (Attachment attach in msg.Attachments)
		/// {
		/// 	// ...show the unique filename of the attachment.
		/// 	Console.WriteLine("Unique filename is " + attach.Filename);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Create a new MailMessage object.
		/// Dim msg As New MailMessage
		///
		/// ' Attach some files.
		/// msg.Attachments.Add("C:\Temp\My_Images\1.jpg", "1.jpg")
		/// msg.Attachments.Add("C:\Temp\My_Images\2.jpg", "1.jpg")
		/// msg.Attachments.Add("C:\Temp\Other_Images\1.jpg", "2.jpg")
		///
		/// ' For every attachment...
		/// For Each attach As Attachment In msg.Attachments
		/// 	' ...show the unique filename of the attachment.
		/// 	Console.WriteLine("Unique filename is " &amp; attach.Filename)
		/// Next
		/// </code>		
		/// Running the code above produces the following results:
		/// <code>
		/// 1.jpg
		/// 1[1].jpg
		/// 2.jpg
		/// </code>
		/// </example>
		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06002B75 RID: 11125 RVA: 0x000CD0C4 File Offset: 0x000CC0C4
		public string Filename
		{
			get
			{
				if (this.a == null || this.a.ParentMessage == null)
				{
					return this.c;
				}
				if (this.a.ParentMessage.Parser != null && this.a.ParentMessage.Parser.HeadersAsHtml)
				{
					return global::a.i.b.j(this.c);
				}
				return this.a.ParentMessage.f(this.c);
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (set) Token: 0x06002B76 RID: 11126 RVA: 0x000CD138 File Offset: 0x000CC138
		internal string FilenameInternal
		{
			set
			{
				this.c = value;
			}
		}

		/// <summary>
		/// Gets the collection of the attachment headers.
		/// <seealso cref="P:MailBee.Mime.Attachment.RawHeader" />
		/// </summary>
		/// <value>
		/// A <see cref="T:MailBee.Mime.HeaderCollection" /> object containing the headers of the attachment.
		/// </value>
		/// <remarks>
		/// <para>This property allows the developer to access any headers of the attachment, add new headers, or modify/delete existing ones.</para>
		/// <para>Use <see cref="P:MailBee.Mime.Attachment.RawHeader" /> property to get the header section of the attachment as a string.</para>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and displays the headers of each attachment.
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
		/// // For every attachment...
		/// foreach (Attachment attach in msg.Attachments)
		/// {
		/// 	// ...show the name of the attachment and iterate through its headers.
		/// 	Console.WriteLine("Headers of " + attach.Filename + " attachment:");
		///
		/// 	// For every header...
		/// 	foreach (Header hdr in attach.Headers)
		/// 	{
		/// 		// ...show the header name and value.
		/// 		Console.WriteLine(hdr.Name + ": " + hdr.Value);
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
		/// ' For every attachment...
		/// For Each attach As Attachment In msg.Attachments
		/// 	' ...show the name of the attachment and iterate through its headers.
		/// 	Console.WriteLine("Headers of " &amp; attach.Name &amp; " attachment:")
		///
		/// 	' For every header...
		/// 	For Each hdr As Header In attach.Headers
		/// 		' ...show the header name and value.
		/// 		Console.WriteLine(hdr.Name &amp; ": " &amp; hdr.Value)
		/// 	Next
		/// Next
		/// </code>
		/// </example>
		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06002B77 RID: 11127 RVA: 0x000CD141 File Offset: 0x000CC141
		public HeaderCollection Headers
		{
			get
			{
				if (this.a != null)
				{
					return this.a.Headers;
				}
				return null;
			}
		}

		/// <summary>
		/// Indicates if the attachment is a file.
		/// <seealso cref="P:MailBee.Mime.Attachment.IsInline" />
		/// </summary>
		/// <value>
		/// <b>true</b> if the attachment is a file; otherwise, <b>false</b>.
		/// </value>
		/// <remarks>
		/// If the <i>filename</i> parameter of Content-Disposition header is not empty,
		/// attachment is considered to be a file. Some attachments, however, are not files:
		/// for instance, antivirus program may add some textual information as an attachment to the message,
		/// but this attachment has no filename and is not intended for saving to disk.
		/// </remarks>
		/// <example>This sample loads the message from .EML file and displays filenames of all files attached to this message.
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
		/// // For every attachment...
		/// foreach (Attachment attach in msg.Attachments)
		/// {
		/// 	// ...when it's a file...
		/// 	if (attach.IsFile)
		/// 	{
		/// 		// ...then show its filename.
		/// 		Console.WriteLine("Attachment " + attach.Filename + " is a file.");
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
		/// ' For every attachment...
		/// For Each attach As Attachment In msg.Attachments
		/// 	' ...when it's a file...
		/// 	If attach.IsFile Then
		/// 		' ...then show its filename.
		/// 		Console.WriteLine("Attachment " &amp; attach.Filename &amp; " is a file.")
		/// 	End If
		/// Next
		/// </code>	
		/// </example>
		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06002B78 RID: 11128 RVA: 0x000CD158 File Offset: 0x000CC158
		public bool IsFile
		{
			get
			{
				return this.d;
			}
		}

		/// <summary>
		/// Indicates if the attachment is inline.
		/// <seealso cref="P:MailBee.Mime.Attachment.ContentID" />
		/// </summary>
		/// <value>
		/// <b>true</b> if the attachment is inline; otherwise, <b>false</b>.
		/// </value>
		/// <remarks>
		/// Attachment is considered inline when it should be rendered along with the message body.
		/// For instance, images and sounds in an HTML message are inline attachments while .zip archives
		/// are not. Inline attachments often have non-empty <see cref="P:MailBee.Mime.Attachment.ContentID" /> value which is used
		/// to reference such attachments within HTML body of the message.
		/// </remarks>
		/// <example>This sample loads the message from .EML file and displays the filenames of all inline attachments.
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
		/// // For every attachment...
		/// foreach (Attachment attach in msg.Attachments)
		/// {
		/// 	// ...when attachment is inline...
		/// 	if (attach.IsInline)
		/// 	{
		/// 		// ...then show its filename.
		/// 		Console.WriteLine("Attachment " + attach.Filename + " is inline.");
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
		/// ' For every attachment...
		/// For Each attach As Attachment In msg.Attachments
		/// 	' ...when attachment is inline...
		/// 	If attach.IsInline Then
		/// 		' ...then show its filename.
		/// 		Console.WriteLine("Attachment " &amp; attach.Filename &amp; " is inline.")
		/// 	End If
		/// Next
		/// </code>	
		/// </example>
		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06002B79 RID: 11129 RVA: 0x000CD160 File Offset: 0x000CC160
		public bool IsInline
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06002B7A RID: 11130 RVA: 0x000CD168 File Offset: 0x000CC168
		internal bool IsRelated
		{
			get
			{
				return !this.f && ((this.ContentID != null && this.ContentID.Length > 0) || (this.ContentLocation != null && this.ContentLocation.Length > 0));
			}
		}

		/// <summary>
		/// Indicates if the attachment contains a mail message.
		/// <seealso cref="M:MailBee.Mime.Attachment.GetEncapsulatedMessage" />
		/// <seealso cref="T:MailBee.Mime.MailMessage" />
		/// </summary>
		/// <value>
		/// <b>true</b> if the attachment is a mail message; otherwise, <b>false</b>.
		/// </value>
		/// <remarks>
		/// For instance, if the mail message was forwarded as attachment to another message,
		/// the developer can use this property to determine whether the attachment contains the forwarded message.
		/// If it does, <see cref="M:MailBee.Mime.Attachment.GetEncapsulatedMessage" /> method can be used to extract the encapsulated <see cref="T:MailBee.Mime.MailMessage" />
		/// object from the attachment.
		/// </remarks>
		/// <example>This sample loads the message from .EML file and displays subjects of all attached e-mails.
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
		/// // For every attachment...
		/// foreach (Attachment attach in msg.Attachments)
		/// {
		/// 	// ...when the attachment is an e-mail message...
		/// 	if (attach.IsMessageInside)
		/// 	{
		/// 		// ...then extract the e-mail message from the attachment...
		/// 		MailMessage attachedMsg = attach.GetEncapsulatedMessage();
		///
		/// 		// and show its Subject field.
		/// 		Console.WriteLine("Forwarded message subject is " + attachedMsg.Subject);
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
		/// ' For every attachment...
		/// For Each attach As Attachment In msg.Attachments
		/// 	' ...when the attachment is an e-mail message...
		/// 	If attach.IsMessageInside Then
		/// 		' ...then extract the e-mail message from the attachment...
		/// 		Dim attachedMsg As MailMessage = attach.GetEncapsulatedMessage()
		///
		/// 		' and show its Subject field.
		/// 		Console.WriteLine("Forwarded message subject is " &amp; attachedMsg.Subject)
		/// 	End If
		/// Next
		/// </code>
		/// </example>
		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06002B7B RID: 11131 RVA: 0x000CD1A4 File Offset: 0x000CC1A4
		public bool IsMessageInside
		{
			get
			{
				return this.g;
			}
		}

		/// <summary>
		/// Indicates if the attachment is MS-TNEF (winmail.dat) container which can have other attachments inside.
		/// <seealso cref="M:MailBee.Mime.Attachment.GetAttachmentsFromTnef" />
		/// </summary>
		/// <value>
		/// <b>true</b> if the attachment has MS-TNEF format; otherwise, <b>false</b>.
		/// </value>
		/// <remarks>
		/// <para>Transport Neutral Encapsulation Format or TNEF is a Microsoft data format used by Microsoft Outlook and Microsoft Exchange Server.
		/// TNEF attachments are usually named <i>winmail.dat</i> or <i>win.dat</i>.
		/// </para>
		/// <para>TNEF is not a common standard so that most mail clients do not natively support it.
		/// However, MailBee allows the developer to extract attachments from TNEF containers into <see cref="T:MailBee.Mime.AttachmentCollection" />
		/// using <see cref="M:MailBee.Mime.Attachment.GetAttachmentsFromTnef" /> method and then treat them like any other attachments.
		/// </para>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and saves all TNEF-formatted attachments to disk (if any).
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Load the message from file.
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\mstnef.eml");
		///
		/// // For every attachment...
		/// foreach (Attachment attach in msg.Attachments)
		/// {
		/// 	// ...when the attachment is TNEF...
		/// 	if (attach.IsTnef)
		/// 	{
		/// 		// ...extract all the files from it and save them to the folder.
		/// 		attach.GetAttachmentsFromTnef().SaveAll(@"C:\Temp");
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
		/// msg.LoadMessage("C:\Docs\mstnef.eml")
		///
		/// ' For every attachment...
		/// For Each attach As Attachment In msg.Attachments
		/// 	' ...when the attachment is TNEF...
		/// 	If (attach.IsTnef) Then
		/// 		' ...extract all the files from it and save them to the folder.
		/// 		attach.GetAttachmentsFromTnef().SaveAll("C:\Temp")
		/// 	End If
		/// Next
		/// </code>
		/// </example>
		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06002B7C RID: 11132 RVA: 0x000CD1AC File Offset: 0x000CC1AC
		public bool IsTnef
		{
			get
			{
				return global::a.h.f.b(this.ContentType);
			}
		}

		/// <summary>
		/// Indicates if the attachment is a vCard profile.
		/// </summary>
		/// <value>
		/// <b>true</b> if the attachment has vCard profile inside; otherwise, <b>false</b>.
		/// </value>
		/// <remarks>
		/// <para>The samples below utilize vCard functionality provided by a separate .DLL. To proceed,
		/// you should add a reference to <b>ICalVCard.dll</b> to your project.</para>
		/// <para>You can find ICalVCard.dll in the same folder as MailBee.NET.dll (such as "C:\Program Files\MailBee.NET Objects\2.0").</para>
		/// <para>To read more on ICalVCard.dll, view or download its documentation or source code, navigate to <a href="http://www.afterlogic.com/mailbee-net/icalvcard" target="_blank">http://www.afterlogic.com/mailbee-net/icalvcard</a>.</para>
		/// <para>You can also refer to <a href="ical_and_vcard.html">iCal and vCard Developer's Guide</a> for sample code and further explanations.</para>
		/// <para>You do not need any license keys to use ICalVCard.dll, it's a free library. Moreover, the full source code is available.</para>
		/// </remarks>
		/// <example>
		/// <para>This topic contains several examples.</para>
		/// <para>The first sample loads the message from an .EML file (it's assumed the message has a vCard attachment) and
		/// displays several fields from the vCard user profile.</para>
		/// <code lang="C#">
		/// using System;
		/// using MailBee.Mime;
		/// using vCards;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Docs\vcard.eml");
		///
		/// 		foreach (Attachment attach in msg.Attachments)
		/// 		{
		/// 			if (attach.IsVCard)
		/// 			{
		/// 				vCard crd = new vCard(attach.GetData());
		///
		/// 				Console.WriteLine("Name: " + crd.FormattedName);
		/// 				Console.WriteLine("Title: " + crd.Title);
		/// 				Console.WriteLine("BirthDate: " + crd.BirthDate);
		/// 				Console.WriteLine("Organization: " + crd.Organization);
		///
		/// 				foreach (vCardPhone phone in crd.Phones)
		/// 				{
		/// 					if (phone.IsCellular)
		/// 					{
		/// 						Console.WriteLine("Cellular phone number: " + phone.FullNumber);
		/// 					}
		/// 					else if (phone.IsHome)
		/// 					{
		/// 						Console.WriteLine("Home phone number: " + phone.FullNumber);
		/// 					}
		/// 					else if (phone.IsWork)
		/// 					{
		/// 						Console.WriteLine("Work phone number: " + phone.FullNumber);
		/// 					}
		/// 					else if (phone.IsFax)
		/// 					{
		/// 						Console.WriteLine("Fax number: " + phone.FullNumber);
		/// 					}
		/// 				}
		/// 			}
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee.Mime
		/// Imports vCards
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim msg As MailMessage = New MailMessage
		/// 		msg.LoadMessage("C:\Docs\vcard.eml")
		///
		/// 		Dim attach As Attachment
		/// 		For Each attach In msg.Attachments
		/// 			If attach.IsVCard Then
		/// 				Dim crd As vCard = New vCard(attach.GetData())
		///
		/// 				Console.WriteLine("Name: " &amp; crd.FormattedName)
		/// 				Console.WriteLine("Title: " &amp; crd.Title)
		/// 				Console.WriteLine("BirthDate: " &amp; crd.BirthDate)
		/// 				Console.WriteLine("Organization: " &amp; crd.Organization)
		///
		/// 				Dim phone As vCardPhone
		/// 				For Each phone In crd.Phones
		/// 					If phone.IsCellular Then
		/// 						Console.WriteLine("Cellular phone number: " &amp; phone.FullNumber)
		/// 					ElseIf phone.IsHome Then
		/// 						Console.WriteLine("Home phone number: " &amp; phone.FullNumber)
		/// 					ElseIf phone.IsWork Then
		/// 						Console.WriteLine("Work phone number: " &amp; phone.FullNumber)
		/// 					ElseIf phone.IsFax Then
		/// 						Console.WriteLine("Fax number: " &amp; phone.FullNumber)
		/// 					End If
		/// 				Next
		/// 			End If
		/// 		Next
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		/// <example>The next sample creates a vCard user profile with a photo and sends it to a recipient.
		/// The sample does not set any body in the message but you can add it if you need to.
		/// <code lang="C#">
		/// using System;
		/// using System.IO;
		/// using System.Text;
		/// using MailBee.Mime;
		/// using MailBee.SmtpMail;
		/// using vCards;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Create a new user profile.
		/// 		vCard crd = new vCard();
		///
		/// 		crd.GivenName = "John";
		/// 		crd.FamilyName = "Smith";
		///
		/// 		crd.Gender = vCardGender.Male;
		/// 		crd.BirthDate = new DateTime(1980, 3, 2);
		///
		/// 		crd.Phones.Add(new vCardPhone("123-456-789", vCardPhoneTypes.Cellular));
		/// 		crd.Phones.Add(new vCardPhone("893-111-789", vCardPhoneTypes.Home));
		/// 		crd.Phones.Add(new vCardPhone("222-555-333", vCardPhoneTypes.Work));
		///
		/// 		vCardPhoto photo = new vCardPhoto(@"C:\Docs\john_smith.jpg");
		///
		/// 		crd.Photos.Add(photo);
		///
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.From.AsString = "user@mail.com";
		/// 		msg.To.Add("newuser@mail.com");
		/// 		msg.Subject = "See attached vCard";
		///
		/// 		vCardStandardWriter wrt = new vCardStandardWriter();
		///
		/// 		StringWriter sw = new StringWriter();
		///
		/// 		// Specify charset to encode non-ascii strings.
		/// 		wrt.Write(crd, sw, "windows-1252");
		///
		/// 		// Add vCard as attachment.
		/// 		msg.Attachments.Add(
		/// 			Encoding.GetEncoding("windows-1252").GetBytes(sw.ToString()),
		/// 			"John Smith.vcf", null, "application/octet-stream", null,
		/// 			NewAttachmentOptions.None, MailTransferEncoding.QuotedPrintable);
		///
		/// 		// And send it.
		/// 		Smtp.QuickSend(msg);
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System.IO
		/// Imports System.Text
		/// Imports MailBee.Mime
		/// Imports MailBee.SmtpMail
		/// Imports vCards
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		' Create a new user profile.
		/// 		Dim crd As vCard = New vCard
		///
		/// 		crd.GivenName = "John"
		/// 		crd.FamilyName = "Smith"
		///
		/// 		crd.Gender = vCardGender.Male
		/// 		crd.BirthDate = New DateTime(1980, 3, 2)
		///
		/// 		crd.Phones.Add(New vCardPhone("123-456-789", vCardPhoneTypes.Cellular))
		/// 		crd.Phones.Add(New vCardPhone("893-111-789", vCardPhoneTypes.Home))
		/// 		crd.Phones.Add(New vCardPhone("222-555-333", vCardPhoneTypes.Work))
		///
		/// 		Dim photo As vCardPhoto = New vCardPhoto("C:\Docs\john_smith.jpg")
		///
		/// 		crd.Photos.Add(photo)
		///
		/// 		Dim msg As MailMessage = New MailMessage
		/// 		msg.From.AsString = "user@mail.com"
		/// 		msg.To.Add("newuser@mail.com")
		/// 		msg.Subject = "See attached vCard"
		///
		/// 		Dim wrt As vCardStandardWriter = New vCardStandardWriter
		///
		/// 		Dim sw As StringWriter = New StringWriter
		///
		/// 		' Specify charset to encode non-ascii strings.
		/// 		wrt.Write(crd, sw, "windows-1252")
		///
		/// 		' Add vCard as attachment.
		/// 		msg.Attachments.Add( _
		/// 				Encoding.GetEncoding("windows-1252").GetBytes(sw.ToString()), _
		/// 				"John Smith.vcf", Nothing, "application/octet-stream", Nothing, _
		/// 				NewAttachmentOptions.None, MailTransferEncoding.QuotedPrintable)
		///
		/// 		' And send it.
		/// 		Smtp.QuickSend(msg)
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		/// <example>The following code shows how to display Name and Surname with photo from vCard in a simple Windows
		/// Forms application. You should add two Labels on the form for text output and a PictureBox control to display
		/// the image.
		/// <code lang="C#">
		/// using MailBee.Mime;
		/// using vCards;
		///
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\vCardWithPhoto.eml");
		///
		/// foreach (Attachment attach in msg.Attachments)
		/// {
		/// 	if (attach.IsVCard)
		/// 	{
		/// 		vCard crd = new vCard(attach.GetData());
		///
		/// 		label1.Text = crd.GivenName;
		/// 		label2.Text = crd.FamilyName;
		///
		/// 		pictureBox1.Image = Image.FromStream(
		/// 			new MemoryStream(crd.Photos[0].GetBytes()));
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports MailBee.Mime
		/// Imports vCards
		///
		/// Dim msg As MailMessage = New MailMessage
		/// msg.LoadMessage("C:\Docs\vCardWithPhoto.eml")
		///
		/// Dim attach As Attachment
		/// For Each attach In msg.Attachments
		/// 	If attach.IsVCard Then
		/// 		Dim crd As vCard = New vCard(attach.GetData())
		///
		/// 		label1.Text = crd.GivenName
		/// 		label2.Text = crd.FamilyName
		///
		/// 		pictureBox1.Image = Image.FromStream( _
		/// 			New MemoryStream(crd.Photos(0).GetBytes()))
		/// 	End If
		/// Next
		/// </code>
		/// </example>
		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06002B7D RID: 11133 RVA: 0x000CD1BC File Offset: 0x000CC1BC
		public bool IsVCard
		{
			get
			{
				if (this.ContentType != null)
				{
					if (this.ContentType.ToLower().StartsWith("text/x-vcard") || this.ContentType.ToLower().StartsWith("text/directory"))
					{
						return true;
					}
					if (this.ContentType.ToLower().StartsWith("application/octet-stream"))
					{
						string text = "BEGIN:VCARD";
						return this.Size >= text.Length && text == Encoding.ASCII.GetString(this.GetData(0, text.Length), 0, text.Length).ToUpper();
					}
				}
				return false;
			}
		}

		/// <summary>
		/// Indicates if the attachment is a zip archive.
		/// <seealso cref="P:MailBee.Mime.Attachment.FilenameOriginal" />
		/// </summary>
		/// <value>
		/// <b>true</b> if the attachment filename has .ZIP extension; otherwise, <b>false</b>.
		/// </value>
		/// <example>This sample loads the message from .EML file and displays the filenames of all attached zip files.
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
		/// // For every attachment...
		/// foreach (Attachment attach in msg.Attachments)
		/// {
		/// 	// ...when the attachment is a zip file...
		/// 	if (attach.IsZip)
		/// 	{
		/// 		// ...show its filename.
		/// 		Console.WriteLine("Attachment " + attach.Filename + " is a zip archive.");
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
		/// ' For every attachment...
		/// For Each attach As Attachment In msg.Attachments
		/// 	' ...when the attachment is a zip file...
		/// 	If attach.IsZip Then
		/// 		' ...show its filename.
		/// 		Console.WriteLine("Attachment " &amp; attach.Filename &amp; " is zip archive.")
		/// 	End If
		/// Next
		/// </code>
		/// </example>
		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06002B7E RID: 11134 RVA: 0x000CD25C File Offset: 0x000CC25C
		public bool IsZip
		{
			get
			{
				return this.h;
			}
		}

		/// <summary>
		/// Gets a numeric code of the last error.
		/// <seealso cref="T:MailBee.ErrorCodes" />
		/// <seealso cref="P:MailBee.Mime.Attachment.ThrowExceptions" />
		/// </summary>
		/// <value>An integer value containing a numeric code of the last error. The default value is 0.</value>
		/// <remarks>The error code is one of constants defined in <see cref="T:MailBee.ErrorCodes" /> class.</remarks>
		/// <example>The example is available in <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> property documentation.
		/// </example>
		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06002B7F RID: 11135 RVA: 0x000CD264 File Offset: 0x000CC264
		public int LastResult
		{
			get
			{
				return this.i;
			}
		}

		/// <summary>
		/// Gets the friendly name of the attachment.
		/// <seealso cref="P:MailBee.Mime.Attachment.FilenameOriginal" />
		/// <seealso cref="P:MailBee.Mime.Attachment.Filename" />
		/// <seealso cref="P:MailBee.Mime.Attachment.SavedAs" />
		/// </summary>
		/// <value>
		/// A string containing the "friendly name" (or "display name") of the attachment, or an empty string if the friendly name
		/// is not available.
		/// </value>
		/// <remarks>
		/// This property contains the attachment friendly name which is taken from <i>name</i> parameter of Content-Type header of the attachment.
		/// An attachment friendly name is usually equal to its <see cref="P:MailBee.Mime.Attachment.FilenameOriginal" />, but it may be different sometimes. To obtain the original filename 
		/// of the attached file, use <see cref="P:MailBee.Mime.Attachment.FilenameOriginal" /> property. 
		/// <note>Since <see cref="P:MailBee.Mime.Attachment.Name" /> value can be empty, it's usually more convenient to use <see cref="P:MailBee.Mime.Attachment.Filename" /> value instead.</note>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and displays the friendly names of all attachments.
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
		/// // For every attachment...
		/// foreach (Attachment attach in msg.Attachments)
		/// {
		/// 	// ...show its friendly name.
		/// 	Console.WriteLine("Name is " + attach.Name);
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
		/// ' For every attachment...
		/// For Each attach As Attachment In msg.Attachments
		/// 	' ...show its friendly name.
		/// 	Console.WriteLine("Name is " &amp; attach.Name)
		/// Next
		/// </code>
		/// </example>
		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06002B80 RID: 11136 RVA: 0x000CD26C File Offset: 0x000CC26C
		public string Name
		{
			get
			{
				if (this.a != null && this.a.ParentMessage != null && this.a.ParentMessage.Parser != null && this.a.ParentMessage.Parser.HeadersAsHtml)
				{
					return global::a.i.b.j(this.NameInternal);
				}
				return this.NameInternal;
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06002B81 RID: 11137 RVA: 0x000CD2CC File Offset: 0x000CC2CC
		internal string NameInternal
		{
			get
			{
				if (this.a != null && this.a.Headers != null)
				{
					Header header = this.a.Headers.a("Content-Type");
					if (header != null && header.HeaderParameters != null)
					{
						foreach (object obj in header.HeaderParameters)
						{
							global::a.i.n n = (global::a.i.n)obj;
							if (string.Compare(n.a(), "name", true) == 0)
							{
								return (this.a.ParentMessage != null) ? this.a.ParentMessage.f(n.c()) : n.c();
							}
						}
					}
				}
				return string.Empty;
			}
		}

		/// <summary>
		/// Gets a string containing the header section of the attachment in the original form.
		/// <seealso cref="P:MailBee.Mime.Attachment.Headers" />
		/// </summary>
		/// <value>
		/// A string containing the attachment header section as it came with the message, or an empty
		/// string if the attachment was added by the application rather than extracted from the message.
		/// </value>
		/// <example>This sample loads the message from .EML file and displays the raw header of each attachment.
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
		/// // For every attachment...
		/// foreach (Attachment attach in msg.Attachments)
		/// {
		/// 	// ...show its header section.
		/// 	Console.WriteLine(attach.RawHeader);
		/// 	Console.WriteLine();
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
		/// ' For every attachment...
		/// For Each attach As Attachment In msg.Attachments
		/// 	' ...show its header section.
		/// 	Console.WriteLine(attach.RawHeader)
		/// 	Console.WriteLine()
		/// Next
		/// </code>
		/// </example>
		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06002B82 RID: 11138 RVA: 0x000CD3A8 File Offset: 0x000CC3A8
		public string RawHeader
		{
			get
			{
				if (this.a == null || this.a.ParentMessage == null)
				{
					return string.Empty;
				}
				if (this.a.ParentMessage.Parser != null && this.a.ParentMessage.Parser.HeadersAsHtml)
				{
					return global::a.i.b.j(this.a.ParentMessage.f(this.a.RawHeader));
				}
				return this.a.ParentMessage.f(this.a.RawHeader);
			}
		}

		/// <summary>
		/// Gets the length of the binary content of the attachment.
		/// <seealso cref="M:MailBee.Mime.Attachment.GetData" />
		/// </summary>
		/// <value>
		/// The length of the binary content of the message attachment in bytes. 
		/// </value>
		/// <remarks>
		/// This property contains the length of the attachment's content in decoded form (after the mail message has already been parsed
		/// and all MIME parts have been decoded from base64, quoted-printable, etc).
		/// </remarks>
		/// <example>This sample loads the message from .EML file and displays the size of each attachment's data.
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
		/// // For every attachment...
		/// foreach (Attachment attach in msg.Attachments)
		/// {
		/// 	// ...show the length of the attachment data in bytes.
		/// 	Console.WriteLine("The size is " + attach.Size.ToString());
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
		/// ' For every attachment...
		/// For Each attach As Attachment In msg.Attachments
		/// 	' ...show the length of the attachment data in bytes.
		/// 	Console.WriteLine("The size is " &amp; attach.Size.ToString())
		/// Next
		/// </code>
		/// </example>
		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06002B83 RID: 11139 RVA: 0x000CD435 File Offset: 0x000CC435
		public int Size
		{
			get
			{
				if (this.a != null && this.a.PartValue != null)
				{
					return this.a.PartValue.e();
				}
				return 0;
			}
		}

		/// <summary>
		/// Gets or sets whether the object will throw exceptions on errors.
		/// <seealso cref="P:MailBee.Mime.Attachment.LastResult" />
		/// </summary>
		/// <value>
		/// <b>true</b> if the <see cref="T:MailBee.Mime.Attachment" /> object will throw exceptions on errors; otherwise, <b>false</b>.
		/// The default value is <b>true</b>.
		/// </value>
		/// <remarks>
		/// If this property is set to <b>true</b> and an error occurs, an exception derived from <see cref="T:MailBee.MailBeeException" /> is thrown.
		/// Otherwise, the exception will not occur but the method which caused will report error (returning <b>false</b>, null reference, etc).
		/// Anyway, the code of the last occurred error will be contained in the <see cref="P:MailBee.Mime.Attachment.LastResult" /> property. The list of
		/// all error codes is available in <see cref="T:MailBee.ErrorCodes" /> class overview.
		/// </remarks>
		/// <example>The example is available in <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions">MailMessage.ThrowExceptions</see> topic.</example>
		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06002B84 RID: 11140 RVA: 0x000CD45E File Offset: 0x000CC45E
		public bool ThrowExceptions
		{
			get
			{
				return this.j;
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (set) Token: 0x06002B85 RID: 11141 RVA: 0x000CD466 File Offset: 0x000CC466
		internal bool ThrowExceptionsInternal
		{
			set
			{
				this.j = value;
			}
		}

		// Token: 0x06002B86 RID: 11142 RVA: 0x000CD46F File Offset: 0x000CC46F
		internal Attachment(bool A_0)
		{
			this.j = A_0;
		}

		/// <summary>
		/// Creates a new instance of <see cref="T:MailBee.Mime.Attachment" /> object from the specified <see cref="T:MailBee.Mime.MimePart" /> object.
		/// <seealso cref="T:MailBee.Mime.MimePart" />
		/// </summary>
		/// <param name="src">The <see cref="T:MailBee.Mime.MimePart" /> object from which to create the attachment.</param>
		/// <example>The example is available in <see cref="M:MailBee.ImapMail.Envelope.GetEnvelopeItem(System.String,System.Boolean)" />
		/// method documentation.</example>
		// Token: 0x06002B87 RID: 11143 RVA: 0x000CD4B0 File Offset: 0x000CC4B0
		public Attachment(MimePart src)
		{
			this.a = src;
			this.a(src);
		}

		// Token: 0x06002B88 RID: 11144 RVA: 0x000CD504 File Offset: 0x000CC504
		private void a(MimePart A_0)
		{
			if (A_0 == null)
			{
				return;
			}
			if (A_0 != null && A_0.ParentMessage != null && A_0.ParentMessage.MimeParts != null)
			{
				MimePart mimePart = A_0.ParentMessage.MimeParts["multipart/mixed"];
				if (mimePart != null && mimePart.SubParts != null && mimePart.SubParts.d(this.a) >= 0)
				{
					this.f = true;
				}
			}
			this.a(A_0.Headers);
		}

		// Token: 0x06002B89 RID: 11145 RVA: 0x000CD578 File Offset: 0x000CC578
		private void a(HeaderCollection A_0)
		{
			foreach (object obj in A_0)
			{
				Header header = (Header)obj;
				string text = header.Name.ToLower();
				if (!(text == "content-type"))
				{
					if (text == "content-disposition")
					{
						if (string.Compare(header.Value, "attachment", true) == 0)
						{
							this.d = true;
							this.e = false;
						}
						if (header.HeaderParameters != null && header.HeaderParameters.b("filename") != null)
						{
							this.d = true;
						}
						try
						{
							if (string.Compare(Path.GetExtension(this.FilenameOriginalInternal), ".zip", true) == 0)
							{
								this.h = true;
							}
						}
						catch (ArgumentException)
						{
						}
					}
				}
				else if (string.Compare(header.Value, "message/rfc822", true) == 0)
				{
					this.g = true;
				}
			}
		}

		/// <overloads>Extracts all the files and optionally the RTF message body from
		/// TNEF container and returns the result as <see cref="T:MailBee.Mime.AttachmentCollection" />.</overloads>
		/// <summary>
		/// Extracts all the files from TNEF container and returns them as <see cref="T:MailBee.Mime.AttachmentCollection" />.
		/// <seealso cref="P:MailBee.Mime.Attachment.IsTnef" />
		/// </summary>
		/// <returns>
		/// An <see cref="T:MailBee.Mime.AttachmentCollection" /> object representing the collection of
		/// attachments extracted from TNEF, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if the attachment is not a valid TNEF container.
		/// </returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Mime.Attachment.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>Prior to calling this method, check <see cref="P:MailBee.Mime.Attachment.IsTnef" /> property value to determine
		/// whether the attachment is TNEF or not.</para>
		/// <para>This overload does not extract RFT message body from TNEF.
		/// Use <see cref="M:MailBee.Mime.Attachment.GetAttachmentsFromTnef(MailBee.Mime.TnefExtractionOptions)" /> overload for that.</para>
		/// <para>If winmail.dat contains nested winmail.dat files, they will be decoded as well as "message/rfc822" attachments. To process them,
		/// check <see cref="P:MailBee.Mime.Attachment.IsMessageInside" /> property and <see cref="M:MailBee.Mime.Attachment.GetEncapsulatedMessage" /> method to get internal <see cref="T:MailBee.Mime.MailMessage" /> object. For that
		/// object, you can then iterate through <see cref="P:MailBee.Mime.MailMessage.Attachments" /> collection to get its contents. You no longer need to call
		/// <see cref="M:MailBee.Mime.Attachment.GetAttachmentsFromTnef" /> for nested objects. Single <see cref="M:MailBee.Mime.Attachment.GetAttachmentsFromTnef" /> call
		/// extracts contents from all winmail.dat files on all levels.</para>
		/// </remarks>
		/// <example>The example is available in <see cref="P:MailBee.Mime.Attachment.IsTnef" /> topic.
		/// Advanced examples are available in <see cref="M:MailBee.Mime.Attachment.GetAttachmentsFromTnef(MailBee.Mime.TnefExtractionOptions)" /> and <see cref="T:MailBee.Tnef.TnefParser" /> topics.</example>
		// Token: 0x06002B8A RID: 11146 RVA: 0x000CD688 File Offset: 0x000CC688
		public AttachmentCollection GetAttachmentsFromTnef()
		{
			return this.GetAttachmentsFromTnef(TnefExtractionOptions.ExtractAttachments);
		}

		/// <summary>
		/// Extracts items of the specified kinds from TNEF container and returns them as <see cref="T:MailBee.Mime.AttachmentCollection" />.
		/// <seealso cref="P:MailBee.Mime.Attachment.IsTnef" />
		/// </summary>
		/// <param name="options">Specifies which kinds of items (attachments and/or RTF message body) to extract from TNEF.</param>
		/// <returns>
		/// An <see cref="T:MailBee.Mime.AttachmentCollection" /> object representing the collection of
		/// the requested items extracted from TNEF, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if the attachment is not a valid TNEF container.
		/// </returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Mime.Attachment.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>Prior to calling this method, check <see cref="P:MailBee.Mime.Attachment.IsTnef" /> property value to determine
		/// whether the attachment is TNEF or not.</para>
		/// <para>If winmail.dat contains nested winmail.dat files, they will be decoded as well as "message/rfc822" attachments. To process them,
		/// check <see cref="P:MailBee.Mime.Attachment.IsMessageInside" /> property and <see cref="M:MailBee.Mime.Attachment.GetEncapsulatedMessage" /> method to get internal <see cref="T:MailBee.Mime.MailMessage" /> object. For that
		/// object, you can then iterate through <see cref="P:MailBee.Mime.MailMessage.Attachments" /> collection to get its contents. You no longer need to call
		/// <see cref="M:MailBee.Mime.Attachment.GetAttachmentsFromTnef" /> for nested objects. Single <see cref="M:MailBee.Mime.Attachment.GetAttachmentsFromTnef" /> call
		/// extracts contents from all winmail.dat files on all levels. See <see cref="T:MailBee.Tnef.TnefParser" /> topic for example
		/// (it, however, extracts data from a standalone winmail.dat file but it's all the same for a winmail.dat attachment to an e-mail).</para>
		/// </remarks>
		/// <example>This example downloads the last e-mail in IMAP inbox, extracts all attachments and RTF body from the TNEF (if any),
		/// saves the attachments to disk and displays the contents of the RTF body in the console.
		/// <code lang="C#">
		/// using System;
		/// using System.Collections;
		/// using System.Text;
		/// using MailBee;
		/// using MailBee.ImapMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		Imap imp = new Imap();
		///
		/// 		// Connect to the server, login and select inbox.
		/// 		imp.Connect("imap.domain.com");
		/// 		imp.Login("user", "password");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Download the last e-mail in the inbox.
		/// 		// We assume that e-mail includes winmail.dat attachment.
		/// 		MailMessage msg = imp.DownloadEntireMessage(imp.MessageCount, false);
		///
		/// 		bool tnefFound = false;
		/// 		bool rtfFound = false;
		///
		/// 		foreach (Attachment attach in msg.Attachments)
		/// 		{
		/// 			// Check if it's MS-TNEF (e.g. winmail.dat).
		/// 			if (attach.IsTnef)
		/// 			{
		/// 				tnefFound = true;
		///
		/// 				// Extract all the attachments and RTF body.
		/// 				AttachmentCollection tnefItems = attach.GetAttachmentsFromTnef(
		/// 					TnefExtractionOptions.ExtractAttachments | TnefExtractionOptions.ExtractRtfBody);
		///
		/// 				// If RTF body exists, it's the last item in the collection with name "richbody.rtf".
		/// 				if (tnefItems.Count &gt; 0 &amp;&amp; tnefItems[tnefItems.Count - 1].Filename == "richbody.rtf")
		/// 				{
		/// 					rtfFound = true;
		/// 					Attachment rtfBody = tnefItems[tnefItems.Count - 1];
		///
		/// 					// Print the RTF contents to the console.
		/// 					Console.WriteLine(Global.DefaultEncoding.GetString(rtfBody.GetData()));
		///
		/// 					// Remove the RTF from the collection. But if you wish to have the RTF body saved
		/// 					// with all the attachments, comment this line out.
		/// 					tnefItems.RemoveAt(tnefItems.Count - 1);
		/// 				}
		///
		/// 				// Save everything in a folder. If you commented out the removal of RTF (see above),
		/// 				// RTF will be saved as well, with "richbody.rtf" filename.
		/// 				tnefItems.SaveAll(@"C:\Temp");
		/// 				Console.WriteLine();
		/// 				Console.WriteLine(tnefItems.Count.ToString() + " item(s) saved");
		/// 			}
		/// 		}
		///
		/// 		if (!tnefFound)
		/// 		{
		/// 			Console.WriteLine("No TNEF found");
		/// 		}
		/// 		else if (!rtfFound)
		/// 		{
		/// 			Console.WriteLine("No RTF found in TNEF");
		/// 		}
		///
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports System.Collections
		/// Imports System.Text
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim imp As Imap = New Imap
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("imap.domain.com")
		/// 		imp.Login("user", "password")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Download the last e-mail in the inbox.
		/// 		' We assume that e-mail includes winmail.dat attachment.
		/// 		Dim msg As MailMessage = imp.DownloadEntireMessage(imp.MessageCount, False)
		///
		/// 		Dim tnefFound As Boolean = False
		/// 		Dim rtfFound As Boolean = False
		///
		/// 		Dim attach As Attachment
		/// 		For Each attach In msg.Attachments
		/// 			' Check if it's MS-TNEF (e.g. winmail.dat).
		/// 			If attach.IsTnef Then
		/// 				tnefFound = True
		///
		/// 				' Extract all the attachments and RTF body.
		/// 				Dim tnefItems As AttachmentCollection = attach.GetAttachmentsFromTnef( _
		/// 				 TnefExtractionOptions.ExtractAttachments + TnefExtractionOptions.ExtractRtfBody)
		///
		/// 				' If RTF body exists, it's the last item in the collection with name "richbody.rtf".
		/// 				If (tnefItems.Count &gt; 0 AndAlso tnefItems(tnefItems.Count - 1).Filename = "richbody.rtf") Then
		/// 					rtfFound = True
		/// 					Dim rtfBody As Attachment = tnefItems(tnefItems.Count - 1)
		///
		/// 					' Print the RTF contents to the console.
		/// 					Console.WriteLine(Global.DefaultEncoding.GetString(rtfBody.GetData()))
		///
		/// 					' Remove the RTF from the collection. But if you wish to have the RTF body saved
		/// 					' with all the attachments, comment this line out.
		/// 					tnefItems.RemoveAt(tnefItems.Count - 1)
		/// 				End If
		///
		/// 				' Save everything in a folder. If you commented out the removal of RTF (see above),
		/// 				' RTF will be saved as well, with "richbody.rtf" filename.
		/// 				tnefItems.SaveAll("C:\Temp")
		/// 				Console.WriteLine()
		/// 				Console.WriteLine(tnefItems.Count.ToString() + " item(s) saved")
		/// 			End If
		/// 		Next
		///
		/// 		If (Not tnefFound) Then
		/// 			Console.WriteLine("No TNEF found")
		/// 		ElseIf (Not rtfFound) Then
		/// 			Console.WriteLine("No RTF found in TNEF")
		/// 		End If
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06002B8B RID: 11147 RVA: 0x000CD691 File Offset: 0x000CC691
		public AttachmentCollection GetAttachmentsFromTnef(TnefExtractionOptions options)
		{
			return TnefParser.a(this.a.PartValueAsBytes, options, this.j);
		}

		/// <summary>
		/// Gets the actual content of the attachment as a byte array.
		/// <seealso cref="M:MailBee.Mime.Attachment.Save(System.String,System.Boolean)" />
		/// <seealso cref="P:MailBee.Mime.Attachment.Size" />
		/// </summary>
		/// <returns>A byte array containing the actual content of the attachment.</returns>
		/// <remarks>
		/// To get a certain portion of the attachment's content (rather than the entire data),
		/// use <see cref="M:MailBee.Mime.Attachment.GetData(System.Int32,System.Int32)" /> overload.
		/// </remarks>
		/// <example>This sample loads the message from .EML file and saves the first attachment to disk
		/// using <see cref="M:MailBee.Mime.Attachment.GetData" /> method and streams.
		/// <note>In real-world apps, it's easier to use <see cref="M:MailBee.Mime.Attachment.Save(System.String,System.Boolean)" />
		/// or <see cref="M:MailBee.Mime.Attachment.SaveToFolder(System.String,System.Boolean)" /> methods to save an attachment to disk.</note>
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System.IO;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Load the message from file.
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		///
		/// // When there is any attachment...
		/// if (msg.Attachments.Count &gt; 0)
		/// {
		/// 	// ...then open a file for writing...
		/// 	using (BinaryWriter bw = new BinaryWriter(File.OpenWrite(@"C:\Temp\" + msg.Attachments[0].Filename)))
		/// 	{
		/// 		// ...and write the attachment's content to the file.
		/// 		bw.Write(msg.Attachments[0].GetData());
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code.
		/// Imports System.IO
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Load the message from file.
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		///
		/// ' When there is any attachment...
		/// If msg.Attachments.Count &gt; 0 Then
		/// 	' ...then open a file for writing...
		/// 	Dim bw As BinaryWriter
		/// 	Try
		/// 		bw = New BinaryWriter(File.OpenWrite("C:\Temp\" &amp; msg.Attachments(0).Filename))
		///
		/// 		' ...and write the attachment's content to the file.
		/// 		bw.Write(msg.Attachments(0).GetData())
		/// 	Finally
		/// 		If Not bw Is Nothing Then
		/// 			bw.Close()
		/// 		End If
		/// 	End Try
		/// End If
		/// </code>
		/// </example>
		// Token: 0x06002B8C RID: 11148 RVA: 0x000CD6AA File Offset: 0x000CC6AA
		public byte[] GetData()
		{
			return this.GetData(0, -1);
		}

		/// <summary>
		/// Gets the specified portion of the actual content of the attachment as a byte array.
		/// <seealso cref="M:MailBee.Mime.Attachment.Save(System.String,System.Boolean)" />
		/// <seealso cref="P:MailBee.Mime.Attachment.Size" />
		/// </summary>
		/// <param name="offset">The number of bytes which should be skipped before starting reading the attachment content.</param>
		/// <param name="size">The number of bytes which should be read. If -1, the content will be read from the <i>offset</i> position till the end of the data.</param>
		/// <returns>The specified portion of the actual content of the attachment as a byte array.</returns>
		/// <example>This sample loads the message from .EML file and saves the first attachment to disk using
		/// <see cref="T:System.IO.BinaryWriter" /> object.
		/// <note>In real-world apps, it's easier to use <see cref="M:MailBee.Mime.Attachment.Save(System.String,System.Boolean)" />
		/// or <see cref="M:MailBee.Mime.Attachment.SaveToFolder(System.String,System.Boolean)" /> methods to save an attachment to disk.</note>
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System.IO;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Load the message from file.
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		///
		/// // When there is any attachment...
		/// if (msg.Attachments.Count &gt; 0)
		/// {
		/// 	// ...open a file for writing...
		/// 	using (BinaryWriter bw = new BinaryWriter(File.OpenWrite(@"C:\Temp\" + msg.Attachments[0].Filename)))
		/// 	{
		/// 		// ...and write the attachment content to the file.
		/// 		bw.Write(msg.Attachments[0].GetData(0, -1));
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code.
		/// Imports System.IO
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Load the message from file.
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		///
		/// ' When there is any attachment...
		/// If msg.Attachments.Count &gt; 0 Then
		/// 	' ...open a file for writing...
		/// 	Dim bw As BinaryWriter
		/// 	Try
		/// 		bw = New BinaryWriter(System.IO.File.OpenWrite("C:\Temp\" &amp; msg.Attachments(0).Filename))
		///
		/// 		' ...and write the attachment content to the file.
		/// 		bw.Write(msg.Attachments(0).GetData(0, -1))
		/// 	Finally
		/// 		If Not bw Is Nothing Then
		/// 			bw.Close()
		/// 		End If	
		/// 	End Try
		/// End If
		/// </code>
		/// </example>
		// Token: 0x06002B8D RID: 11149 RVA: 0x000CD6B4 File Offset: 0x000CC6B4
		public byte[] GetData(int offset, int size)
		{
			this.i = 0;
			byte[] array = new byte[0];
			if (this.a != null)
			{
				if (offset < 0 || offset > this.a.PartValueAsBytes.Length)
				{
					throw new MailBeeInvalidArgumentException(23);
				}
				if (size < -1 || size > this.a.PartValueAsBytes.Length)
				{
					throw new MailBeeInvalidArgumentException(23);
				}
				if (size == -1)
				{
					size = this.a.PartValueAsBytes.Length - offset;
				}
				array = new byte[size];
				Buffer.BlockCopy(this.a.PartValueAsBytes, offset, array, 0, size);
			}
			return array;
		}

		/// <summary>
		/// Gets the encapsulated e-mail message as a <see cref="T:MailBee.Mime.MailMessage" /> object.
		/// <seealso cref="T:MailBee.Mime.MailMessage" />
		/// <seealso cref="P:MailBee.Mime.Attachment.IsMessageInside" />
		/// </summary>
		/// <returns>
		/// A <see cref="T:MailBee.Mime.MailMessage" /> object containing the encapsulated e-mail message, or a null reference
		/// (<b>Nothing</b> in Visual Basic) if the attachment is not an e-mail message.
		/// </returns>
		/// <remarks>
		/// This method extracts the encapsulated e-mail message from the attachment content, and represents it as
		/// a <see cref="T:MailBee.Mime.MailMessage" /> object for any further use. The extracted message can then be easily examined,
		/// resent, replied, saved to disk, or processed in any other way.
		/// <note>
		/// To detect if the attachment is an e-mail message, the developer can use <see cref="P:MailBee.Mime.Attachment.IsMessageInside" /> property.
		/// </note>
		/// </remarks>
		/// <example>This sample loads the message from .EML file, extracts the encapsulated message, and displays
		/// all headers of the encapsulated message.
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
		/// MailMessage attachedMsg = null;
		///
		/// // For every attachment...
		/// foreach (Attachment attach in msg.Attachments)
		/// {
		/// 	// ...get the inner e-mail from the attachment.
		/// 	attachedMsg = attach.GetEncapsulatedMessage();
		///
		/// 	// When there is any inner e-mail...
		/// 	if (attachedMsg != null)
		/// 	{
		/// 		// ...show the header section of that e-mail.
		/// 		Console.WriteLine(attachedMsg.RawHeader);
		/// 		Console.WriteLine();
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
		/// Dim attachedMsg As MailMessage = Nothing
		///
		/// ' For every attachment...
		/// For Each attach As Attachment In msg.Attachments
		/// 	' ...get the inner e-mail from the attachment.
		/// 	attachedMsg = attach.GetEncapsulatedMessage()
		///
		/// 	' When there is any inner e-mail...
		/// 	If Not attachedMsg Is Nothing Then
		/// 		' ...show the header section of that e-mail.
		/// 		Console.WriteLine(attachedMsg.RawHeader)
		/// 		Console.WriteLine()
		/// 	End If
		/// Next
		/// </code>
		/// </example>
		// Token: 0x06002B8E RID: 11150 RVA: 0x000CD740 File Offset: 0x000CC740
		public MailMessage GetEncapsulatedMessage()
		{
			return this.b(false);
		}

		// Token: 0x06002B8F RID: 11151 RVA: 0x000CD74C File Offset: 0x000CC74C
		internal MailMessage b(bool A_0)
		{
			this.i = 0;
			MailMessage mailMessage = null;
			if (string.Compare(this.ContentType, "message/rfc822", true) == 0)
			{
				if (this.a != null)
				{
					mailMessage = new MailMessage(new ao(this.a.PartValueAsBytes), A_0);
				}
				else
				{
					mailMessage.LoadMessage(this.GetData());
				}
			}
			return mailMessage;
		}

		/// <summary>
		/// Saves the content of the attachment into the specified file.
		/// <seealso cref="M:MailBee.Mime.Attachment.SaveToFolder(System.String,System.Boolean)" />
		/// </summary>
		/// <param name="filename">The absolute or relative path under which to save the attachment.</param>
		/// <param name="overwrite">Denotes if the file must be overwritten if it already exists.</param>
		/// <returns><b>true</b> if the attachment was successfully saved to disk; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeIOException">An error occurred and <see cref="P:MailBee.Mime.Attachment.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// The developer can use <see cref="M:MailBee.Mime.Attachment.SaveToFolder(System.String,System.Boolean)" /> method to save the attachment
		/// into specified folder under the actual filename of the attachment.
		/// <note>If <paramref name="overwrite" /> is <b>false</b> and the file with the same filename already exists, the attachment will be saved
		/// under another name. For instance, if <i>cat.gif</i> is being saved and such file already exists, it will be actually saved
		/// as <i>cat[1].gif</i>. The developer can use <see cref="P:MailBee.Mime.Attachment.SavedAs" /> property to obtain the filename of the saved file.</note>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and saves all the attachments to disk.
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
		/// // For every attachment...
		/// foreach (Attachment attach in msg.Attachments)
		/// {
		/// 	// ...save it to disk.
		/// 	attach.Save(@"C:\Temp\" + attach.Filename, true);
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
		/// ' For every attachment... 
		/// For Each attach As Attachment In msg.Attachments
		/// 	' ...save it to disk.
		/// 	attach.Save("C:\Temp\" &amp; attach.Filename, True)
		/// Next
		/// </code>
		/// </example>
		// Token: 0x06002B90 RID: 11152 RVA: 0x000CD7A4 File Offset: 0x000CC7A4
		public bool Save(string filename, bool overwrite)
		{
			this.i = 0;
			if (filename == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			filename = this.a(filename, overwrite);
			try
			{
				if (this.a != null)
				{
					ap.b(filename, this.a.PartValue.d(), this.a.PartValue.b(), this.a.PartValue.e(), null);
				}
			}
			catch (MailBeeIOException ex)
			{
				this.i = ex.ErrorCode;
				if (this.j)
				{
					throw;
				}
				return false;
			}
			this.b = Path.GetFullPath(filename);
			return true;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.Attachment.Save(System.String,System.Boolean)" />.
		/// </summary>
		/// <param name="filename">The absolute or relative path under which to save the attachment.</param>
		/// <param name="overwrite">Denotes if the file must be overwritten if it already exists.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the attachment was successfully saved to disk; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeIOException">An error occurred and <see cref="P:MailBee.Mime.Attachment.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002B91 RID: 11153 RVA: 0x000CD84C File Offset: 0x000CC84C
		public Task<bool> SaveAsync(string filename, bool overwrite)
		{
			Attachment.b b;
			b.c = this;
			b.d = filename;
			b.e = overwrite;
			b.b = AsyncTaskMethodBuilder<bool>.Create();
			b.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = b.b;
			asyncTaskMethodBuilder.Start<Attachment.b>(ref b);
			return b.b.Task;
		}

		// Token: 0x06002B92 RID: 11154 RVA: 0x000CD8A4 File Offset: 0x000CC8A4
		private string a(string A_0, bool A_1)
		{
			if (File.Exists(A_0) && !A_1)
			{
				int num = 1;
				string text = A_0;
				try
				{
					while (File.Exists(text))
					{
						string directoryName = Path.GetDirectoryName(A_0);
						string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(A_0);
						string extension = Path.GetExtension(A_0);
						text = string.Format(Global.DefaultCulture, "{0}[{1}]{2}", new object[]
						{
							ap.f(fileNameWithoutExtension),
							num,
							extension
						});
						text = ap.a(directoryName, text);
						num++;
					}
				}
				catch (ArgumentException)
				{
				}
				A_0 = text;
			}
			return A_0;
		}

		/// <summary>
		/// Saves the content of the attachment into a file in the specified folder.
		/// <seealso cref="M:MailBee.Mime.Attachment.Save(System.String,System.Boolean)" />
		/// </summary>
		/// <param name="folderName">The absolute or relative path to the folder where the attachment file should be saved.</param>
		/// <param name="overwrite">Specifies if the file must be overwritten if it already exists.</param>
		/// <returns><b>true</b> if the attachment was successfully saved to disk; otherwise, <b>false</b>.</returns>
		/// <remarks>
		/// This method saves the attachment content to the folder under the actual filename of the attachment (which is taken from <see cref="P:MailBee.Mime.Attachment.Filename" /> property).
		/// To save the attachment under another filename, use the <see cref="M:MailBee.Mime.Attachment.Save(System.String,System.Boolean)" /> method.
		/// <note>If <paramref name="overwrite" /> is <b>false</b> and the file with the same filename already exists, the attachment will be saved
		/// under another name. For instance, if <i>cat.gif</i> is being saved and such file already exists, it will be actually saved
		/// as <i>cat[1].gif</i>. The developer can use <see cref="P:MailBee.Mime.Attachment.SavedAs" /> property to obtain the filename of the saved file.</note>
		/// </remarks>
		/// <exception cref="T:MailBee.MailBeeIOException">An error occurred and <see cref="P:MailBee.Mime.Attachment.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <example>This sample downloads the message from POP3 account and saves all the message attachments into the specified folder. ,
		/// <note><see cref="M:MailBee.Mime.Attachment.SaveToFolder(System.String,System.Boolean)" /> method is used for demonstration purposes only.
		/// Real-world applications can use the <see cref="M:MailBee.Mime.AttachmentCollection.SaveAll(System.String)" /> method to
		/// save all the message attachments into the specified folder with a single method call.</note>
		/// <code lang="C#">
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Quickly download the first message from the specified POP3 account.
		/// 		MailMessage msg = Pop3.QuickDownloadMessage("pop3.mail.com", "jdoe", "password", 1);
		///
		/// 		// For every attachment...
		/// 		foreach (Attachment attach in msg.Attachments)
		/// 		{
		/// 			// ...save it into the specified folder.
		/// 			attach.SaveToFolder(@"C:\Temp\", true);
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Quickly download the first message from the specified POP3 account.
		/// 		Dim msg As MailMessage = Pop3.QuickDownloadMessage("pop3.mail.com", "jdoe", "password", 1)
		///
		/// 		' For every attachment...
		/// 		For Each attach As Attachment In msg.Attachments
		/// 			' ...save it into the specified folder.
		/// 			attach.SaveToFolder("C:\Temp\", True)
		/// 		Next
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06002B93 RID: 11155 RVA: 0x000CD934 File Offset: 0x000CC934
		public bool SaveToFolder(string folderName, bool overwrite)
		{
			string text = this.a(folderName);
			return text != null && this.Save(text, overwrite);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.Attachment.SaveToFolder(System.String,System.Boolean)" />.
		/// </summary>
		/// <param name="folderName">The absolute or relative path to the folder where the attachment file should be saved.</param>
		/// <param name="overwrite">Specifies if the file must be overwritten if it already exists.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the attachment was successfully saved to disk; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeIOException">An error occurred and <see cref="P:MailBee.Mime.Attachment.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002B94 RID: 11156 RVA: 0x000CD958 File Offset: 0x000CC958
		public Task<bool> SaveToFolderAsync(string folderName, bool overwrite)
		{
			Attachment.a a;
			a.c = this;
			a.d = folderName;
			a.e = overwrite;
			a.b = AsyncTaskMethodBuilder<bool>.Create();
			a.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = a.b;
			asyncTaskMethodBuilder.Start<Attachment.a>(ref a);
			return a.b.Task;
		}

		// Token: 0x06002B95 RID: 11157 RVA: 0x000CD9B0 File Offset: 0x000CC9B0
		private string a(string A_0)
		{
			this.i = 0;
			if (A_0 == null)
			{
				A_0 = string.Empty;
			}
			string text = string.Empty;
			try
			{
				if (A_0.Length > 0 && !Directory.Exists(A_0))
				{
					Directory.CreateDirectory(A_0);
				}
				if (this.FilenameOriginalInternal != null && this.FilenameOriginalInternal.Length != 0)
				{
					text = ap.a(A_0, ap.f(this.FilenameOriginalInternal));
				}
				else if (this.NameInternal != null && this.NameInternal.Length != 0)
				{
					text = ap.a(A_0, ap.f(this.NameInternal));
				}
				else if (this.Filename != null && this.Filename.Length == 0)
				{
					text = ap.a(A_0, string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[]
					{
						global::a.i.k.a(),
						global::a.i.k.d(this.ContentType)
					}));
				}
				else
				{
					string text2 = ap.f(this.Filename);
					if (text2.Length > 127)
					{
						string text3 = text2.Substring(text2.LastIndexOf('.'));
						text2 = text2.Substring(0, 127 - text3.Length) + text3;
					}
					text = ap.a(A_0, text2);
				}
			}
			catch (ArgumentException ex)
			{
				this.i = 32;
				if (this.j)
				{
					throw new MailBeeIOException(20, ex);
				}
				return null;
			}
			catch (UnauthorizedAccessException ex2)
			{
				this.i = 32;
				if (this.j)
				{
					throw new MailBeeIOException(32, ex2);
				}
				return null;
			}
			catch (IOException ex3)
			{
				this.i = 30;
				if (this.j)
				{
					throw new MailBeeIOException(30, ex3);
				}
				return null;
			}
			return text;
		}

		// Token: 0x06002B96 RID: 11158 RVA: 0x000CDB60 File Offset: 0x000CCB60
		internal Attachment a()
		{
			return new Attachment(this.a.g());
		}

		// Token: 0x04001DED RID: 7661
		private MimePart a = new MimePart(null);

		// Token: 0x04001DEE RID: 7662
		private string b = string.Empty;

		// Token: 0x04001DEF RID: 7663
		private string c = string.Empty;

		// Token: 0x04001DF0 RID: 7664
		private bool d;

		// Token: 0x04001DF1 RID: 7665
		private bool e = true;

		// Token: 0x04001DF2 RID: 7666
		private bool f;

		// Token: 0x04001DF3 RID: 7667
		private bool g;

		// Token: 0x04001DF4 RID: 7668
		private bool h;

		// Token: 0x04001DF5 RID: 7669
		private int i;

		// Token: 0x04001DF6 RID: 7670
		private bool j = true;
	}
}
