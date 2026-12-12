using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using a;
using a.i;

namespace MailBee.Mime
{
	/// <summary>
	/// Provides properties and methods for managing and examining the collection of <see cref="T:MailBee.Mime.Attachment" /> objects.
	/// </summary>
	/// <remarks>
	/// This collection represents all attachments of the mail message.
	/// It's available through <see cref="P:MailBee.Mime.MailMessage.Attachments" /> property of <see cref="T:MailBee.Mime.MailMessage" /> object.
	/// <see cref="M:MailBee.Mime.Attachment.GetAttachmentsFromTnef" /> method can also return <see cref="T:MailBee.Mime.AttachmentCollection" />.
	/// </remarks>
	/// <example>
	/// This sample loads the message from .EML file and saves all attachments to the disk.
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
	/// // For every attachment from the attachments collection...
	/// foreach (Attachment attach in msg.Attachments)
	/// {
	/// 	// Save the attachment to the file.
	/// 	attach.Save(@"C:\Temp\" + attach.Name, true);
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
	/// ' For every attachment from the attachments collection...
	/// For Each attach As Attachment In msg.Attachments
	/// 	' Save the attachment to the file.
	/// 	attach.Save("C:\Temp\" &amp; attach.Name, True)
	/// Next
	/// </code>
	/// </example>
	// Token: 0x0200052A RID: 1322
	public class AttachmentCollection : CollectionBase
	{
		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06002B9B RID: 11163 RVA: 0x000CDE26 File Offset: 0x000CCE26
		// (set) Token: 0x06002B9C RID: 11164 RVA: 0x000CDE2E File Offset: 0x000CCE2E
		internal bool NeedToRebuild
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
		/// Gets a numeric code of the last error.
		/// <seealso cref="T:MailBee.ErrorCodes" />
		/// <seealso cref="P:MailBee.Mime.AttachmentCollection.ThrowExceptions" />
		/// </summary>
		/// <value>
		/// A code number of the last occurred error.
		/// </value>
		/// <value>An integer value containing a numeric code of the last error. The default value is 0.</value>
		/// <example>The example is available in <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> property documentation.
		/// </example>
		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06002B9D RID: 11165 RVA: 0x000CDE37 File Offset: 0x000CCE37
		public int LastResult
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Returns the number of inline attachments in the collection.
		/// </summary>
		/// <value>The count of the attachments having <see cref="P:MailBee.Mime.Attachment.IsInline" /> set to <b>true</b>.</value>
		/// <remarks>To get the count of real (not inline) attachments, use <c>msg.Attachments.Count - msg.Attachments.InlineCount</c> </remarks>
		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06002B9E RID: 11166 RVA: 0x000CDE40 File Offset: 0x000CCE40
		public int InlineCount
		{
			get
			{
				int num = 0;
				using (IEnumerator enumerator = base.List.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (((Attachment)enumerator.Current).IsInline)
						{
							num++;
						}
					}
				}
				return num;
			}
		}

		// Token: 0x06002B9F RID: 11167 RVA: 0x000CDEA0 File Offset: 0x000CCEA0
		internal AttachmentCollection(MailMessage A_0)
		{
			this.c = A_0;
		}

		/// <summary>
		/// Gets or sets the <see cref="T:MailBee.Mime.Attachment" /> object at the specified zero-based index in the collection.
		/// <seealso cref="P:MailBee.Mime.AttachmentCollection.Item(System.String)" />
		/// </summary>
		/// <param name="index">The zero-based index number of the attachment in the collection.</param>
		/// <value>
		/// An <see cref="T:MailBee.Mime.Attachment" /> object having the specified zero-based index in the collection.
		/// </value>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// The specified index does not exist.
		/// </exception>
		/// <example>This sample loads the message from .EML file and saves the first attachment to disk.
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
		/// // When there are any attachments...
		/// if (msg.Attachments.Count &gt; 0)
		/// {
		/// 	// Get the attachment by its index.
		/// 	Attachment attach = msg.Attachments[0];
		///
		/// 	// Save the attachment to folder.
		/// 	attach.SaveToFolder(@"C:\Temp", true);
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
		/// ' When there are any attachments...
		/// If msg.Attachments.Count &gt; 0 Then
		/// 	' Get the attachment by its index.
		/// 	Dim attach As Attachment = msg.Attachments(0)
		///
		/// 	' Save the attachment to the folder.
		/// 	attach.SaveToFolder("C:\Temp", True)
		/// End If
		/// </code>
		/// </example>
		// Token: 0x170004EB RID: 1259
		public Attachment this[int index]
		{
			get
			{
				return (Attachment)base.List[index];
			}
			set
			{
				base.List[index] = value;
				if (this.c != null)
				{
					this.c.MimePart.NeedToRebuild = true;
				}
				this.a = true;
			}
		}

		/// <summary>
		/// Gets the <see cref="T:MailBee.Mime.Attachment" /> object in the collection by the specified filename.
		/// <seealso cref="P:MailBee.Mime.AttachmentCollection.Item(System.Int32)" />
		/// </summary>
		/// <param name="filename">The unique filename of the attachment in the collection (as returned by the <see cref="P:MailBee.Mime.Attachment.Filename" /> property).</param>
		/// <value>
		/// An <see cref="T:MailBee.Mime.Attachment" /> object having the specified unique filename, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if the attachment with the specified unique filename does not exist in the collection.
		/// </value>
		/// <example>This sample loads the message from .EML file and saves the specified attachment to disk.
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
		/// // Access the attachment in the collection by the unique name.
		/// Attachment attach = msg.Attachments["my_photo.jpg"];
		///
		/// // When there is an attachment...
		/// if (attach != null)
		/// {
		/// 	// Save the attachment to folder.
		/// 	attach.SaveToFolder(@"C:\Temp", true);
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
		/// ' Access the attachment in the collection by the unique name.
		/// Dim attach As Attachment = msg.Attachments("my_photo.jpg")
		///
		/// ' When there is an attachment...
		/// If Not attach Is Nothing Then
		/// 	' Save the attachment to the folder.
		/// 	attach.SaveToFolder("C:\Temp", True)
		/// End If
		/// </code>
		/// </example>
		// Token: 0x170004EC RID: 1260
		public Attachment this[string filename]
		{
			get
			{
				foreach (object obj in base.List)
				{
					Attachment attachment = (Attachment)obj;
					if (string.Compare(attachment.Filename, filename, true) == 0)
					{
						return attachment;
					}
				}
				return null;
			}
		}

		/// <summary>
		/// Gets or sets whether the object will throw exceptions on errors.
		/// <seealso cref="P:MailBee.Mime.AttachmentCollection.LastResult" />
		/// </summary>
		/// <value>
		/// <b>true</b> if the <see cref="T:MailBee.Mime.Attachment" /> object will throw exceptions on errors; otherwise, <b>false</b>.
		/// The default value is <i>true</i>.
		/// </value>
		/// <remarks>
		/// If this property is set to <b>true</b> and an error occurs, an exception derived from <see cref="T:MailBee.MailBeeException" /> is thrown.
		/// Otherwise, the last occurred error is contained in the <see cref="P:MailBee.Mime.AttachmentCollection.LastResult" /> property. The list of
		/// all error codes is available in the <see cref="T:MailBee.ErrorCodes" /> class overview.
		/// </remarks>
		/// <example><see cref="P:MailBee.Mime.MailMessage.ThrowExceptions">MailMessage.ThrowExceptions</see> topic.</example>
		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06002BA3 RID: 11171 RVA: 0x000CDF60 File Offset: 0x000CCF60
		public bool ThrowExceptions
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x170004EE RID: 1262
		// (set) Token: 0x06002BA4 RID: 11172 RVA: 0x000CDF68 File Offset: 0x000CCF68
		internal bool ThrowExceptionsInternal
		{
			set
			{
				this.d = value;
			}
		}

		/// <overloads>Adds an attachment to the collection.</overloads>
		/// <summary>
		/// Adds the specified <see cref="T:MailBee.Mime.Attachment" /> object to the collection.
		/// <seealso cref="T:MailBee.Mime.Attachment" />
		/// </summary>
		/// <param name="attach">The <see cref="T:MailBee.Mime.Attachment" /> object which should be added.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="attach" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <example>This sample loads two messages from .EML files, adds all attachments of the second message
		/// to the first message, and saves the first message (which now includes all the original plus added attachments) to disk.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// MailMessage msg1 = new MailMessage();
		/// msg1.LoadMessage(@"C:\Docs\TestMail1.eml");
		///
		/// MailMessage msg2 = new MailMessage();
		/// msg2.LoadMessage(@"C:\Docs\TestMail2.eml");
		///
		/// for (int i = 0; i &lt; msg2.Attachments.Count; i++)
		/// {
		/// 	msg1.Attachments.Add(msg2.Attachments[i]);
		/// }
		/// msg1.SaveMessage(@"C:\Temp\TestMail1.eml");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim msg1 As New MailMessage
		/// msg1.LoadMessage("C:\Docs\TestMail1.eml")
		///
		/// Dim msg2 As New MailMessage
		/// msg2.LoadMessage("C:\Docs\TestMail2.eml")
		///
		/// Dim i As Integer
		/// For i = 0 To msg2.Attachments.Count - 1
		/// 	msg1.Attachments.Add(msg2.Attachments(i))
		/// Next
		/// msg1.SaveMessage("C:\Temp\TestMail1.eml")
		/// </code>
		/// </example>
		// Token: 0x06002BA5 RID: 11173 RVA: 0x000CDF74 File Offset: 0x000CCF74
		public void Add(Attachment attach)
		{
			if (attach == null)
			{
				this.b = 21;
				throw new MailBeeInvalidArgumentException(this.b);
			}
			this.b = 0;
			this.a(attach, base.List.Count);
			attach.ThrowExceptionsInternal = this.d;
			base.List.Add(attach);
			attach.AsMimePart.ParentMessage = this.c;
			if (this.c != null && !this.c.MimeParts.c(attach.AsMimePart))
			{
				this.c.MimeParts.b(attach.AsMimePart);
			}
			this.a = true;
		}

		/// <summary>
		/// Adds the attachment from a file.
		/// <seealso cref="T:MailBee.Mime.Attachment" />
		/// </summary>
		/// <param name="filename">The absolute or relative path to the file which should be attached.</param>
		/// <returns><b>true</b> if the attachment was successfully added to the collection; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An error occurred and <see cref="P:MailBee.Mime.AttachmentCollection.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <example>This sample loads the message from .EML file and adds an attachment to this message.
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
		/// // Add the attachment to the message.
		/// msg.Attachments.Add(@"C:\Temp\my_photo.jpg");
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
		/// ' Add the attachment to the message.
		/// msg.Attachments.Add("C:\Temp\my_photo.jpg")
		/// </code>
		/// </example>
		// Token: 0x06002BA6 RID: 11174 RVA: 0x000CE019 File Offset: 0x000CD019
		public bool Add(string filename)
		{
			return this.Add(filename, null);
		}

		/// <summary>
		/// Adds the attachment from a file.
		/// <seealso cref="T:MailBee.Mime.Attachment" />
		/// </summary>
		/// <param name="filename">The absolute or relative path to the file which should be attached.</param>
		/// <param name="targetFilename">The filename of the attachment as it should appear in the mail message.
		/// If a null reference (<b>Nothing</b> in Visual Basic), MailBee will take it from <paramref name="filename" /> parameter value.
		/// If an empty string, the attachment will have no name.</param>
		/// <returns><b>true</b> if the attachment was successfully added; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An error occurred and <see cref="P:MailBee.Mime.AttachmentCollection.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// The <paramref name="targetFilename" /> parameter allows the developer to override the filename under which the attachment will be added to the collection.
		/// This is useful when the developer wants to add the attachment from a temporary file such as <i>ETQB4914.TMP</i> under meaningful name
		/// such as <i>report.doc</i>.
		/// </remarks>
		/// <example>This sample loads the message from .EML file and adds an attachment to this message.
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
		/// // Add the attachment to the message.
		/// msg.Attachments.Add(@"C:\Docs\pict1.tmp","map.jpg");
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
		/// ' Add the attachment to the message.
		/// msg.Attachments.Add("C:\Docs\pict1.tmp", "map.jpg")
		/// </code>
		/// </example>
		// Token: 0x06002BA7 RID: 11175 RVA: 0x000CE023 File Offset: 0x000CD023
		public bool Add(string filename, string targetFilename)
		{
			return this.Add(filename, targetFilename, null);
		}

		/// <summary>
		/// Adds the attachment from a file.
		/// <seealso cref="T:MailBee.Mime.Attachment" />
		/// </summary>
		/// <param name="filename">The absolute or relative path to the file which should be attached.</param>
		/// <param name="targetFilename">The filename of the attachment as it should appear in the mail message.
		/// If a null reference (<b>Nothing</b> in Visual Basic), MailBee will take it from <paramref name="filename" /> parameter value.
		/// If an empty string, the attachment will have no name.</param>
		/// <param name="contentID">The content identifier (CID) of the attachment (for inline attachments), or empty string
		/// if the attachment is not inline.</param>
		/// <returns><b>true</b> if the attachment was successfully added; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An error occurred and <see cref="P:MailBee.Mime.AttachmentCollection.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// The <paramref name="targetFilename" /> parameter allows the developer to override the filename under which the attachment will be added to the collection.
		/// This is useful when the developer wants to add the attachment from a temporary file such as <i>ETQB4914.TMP</i> under meaningful name
		/// such as <i>report.doc</i>.
		/// </remarks>
		/// <example>This sample creates a new message and adds an attachment to this message.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // Create a new MailMessage object.
		/// MailMessage msg = new MailMessage();
		///
		/// // Add the attachment to the message.
		/// msg.Attachments.Add(@"C:\Temp\mypic.gif", "my.gif","&lt;00s4a8m8918c$5664i1b1$iw671781@tlffmdqjobxj&gt;");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' Create a new MailMessage object.
		/// Dim msg As New MailMessage
		///
		/// ' Add the attachment to the message.
		/// msg.Attachments.Add("C:\Temp\mypic.gif", "my.gif", "&lt;00s4a8m8918c$5664i1b1$iw671781@tlffmdqjobxj&gt;")
		/// </code>
		/// </example>
		// Token: 0x06002BA8 RID: 11176 RVA: 0x000CE030 File Offset: 0x000CD030
		public bool Add(string filename, string targetFilename, string contentID)
		{
			return this.b(filename, targetFilename, contentID, null, null, NewAttachmentOptions.None, MailTransferEncoding.Base64, true);
		}

		/// <summary>
		/// Adds the attachment from a byte array.
		/// <seealso cref="T:MailBee.Mime.Attachment" />
		/// </summary>
		/// <param name="data">The binary content of the attachment represented as a byte array.</param>
		/// <param name="targetFilename">The filename under which to add the attachment into the collection. If an empty string, the attachment will have no name.</param>
		/// <param name="contentID">The content identifier (CID) of the attachment (for inline attachments), or empty string
		/// if the attachment is not inline.</param>
		/// <param name="contentType">The content type of the attachment, or a null reference (<b>Nothing</b> in Visual Basic) to let MailBee
		/// detect the content type automatically.</param>
		/// <param name="customHeaders">The collection of the headers which should be included into the header section in additon to the standard attachment headers.
		/// If a null reference (<b>Nothing</b> in Visual Basic), no custom headers will be added.</param>
		/// <param name="options">The options which affect how the attachment is added.</param>
		/// <param name="mailEnc">The mail encoding to use when placing the attachment data into the message.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="data" /> or <paramref name="targetFilename" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <example>This sample reads a file into memory buffer and adds it as attachment to the message.
		/// <note>In real-world apps, it's easier to use <see cref="M:MailBee.Mime.AttachmentCollection.Add(System.String)" /> overload to add an attachment from a file.</note>
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System.IO;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // Create new data buffer as binary array.
		/// byte[] fileData = null;
		///
		/// // Open a file for reading.
		/// using (FileStream fs = new FileStream(@"C:\Temp\1.gif", FileMode.Open))
		/// {
		/// 	// Set the size of the buffer.
		/// 	fileData = new byte[fs.Length];
		///
		/// 	// Create new BinaryReader object.
		/// 	BinaryReader br = new BinaryReader(fs);
		///
		/// 	// Read binary data from file to buffer.
		/// 	br.Read(fileData, 0, fileData.Length);
		/// }
		///
		/// // Create a new MailMessage object.
		/// MailMessage msg = new MailMessage();
		///
		/// // Add an attachment to the message.
		/// msg.Attachments.Add(fileData, "my.gif", "&lt;12s4a8a8778c$5664i1b1$ir671781@tlffmdqjobxj&gt;", "image/gif", null, NewAttachmentOptions.None, MailTransferEncoding.Base64);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code.
		/// Imports System.IO
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' Create new data buffer as binary array.
		/// Dim fileData As Byte() = Nothing
		///
		/// ' Open file for read.
		/// Dim fs As FileStream
		/// Try
		/// 	fs = New FileStream("C:\Temp\1.gif", System.IO.FileMode.Open)
		///
		/// 	' Set the size of the buffer.
		/// 	ReDim fileData(fs.Length)
		///
		/// 	' Create new BinaryReader object.
		/// 	Dim br As New BinaryReader(fs)
		///
		/// 	' Read binary data from file to buffer.
		/// 	br.Read(fileData, 0, fileData.Length)
		/// Finally
		/// 	If Not fs Is Nothing Then fs.Close()
		/// End Try
		///
		/// ' Create new MailMessage object.
		/// Dim msg As New MailMessage
		///
		/// ' Add an attachment to the message.
		/// msg.Attachments.Add(fileData, "my.gif", "&lt;12s4a8a8778c$5664i1b1$ir671781@tlffmdqjobxj&gt;", "image/gif", Nothing, NewAttachmentOptions.None, MailTransferEncoding.Base64)
		/// </code>
		/// </example>
		// Token: 0x06002BA9 RID: 11177 RVA: 0x000CE04C File Offset: 0x000CD04C
		public void Add(byte[] data, string targetFilename, string contentID, string contentType, HeaderCollection customHeaders, NewAttachmentOptions options, MailTransferEncoding mailEnc)
		{
			this.a(data, targetFilename, contentID, contentType, customHeaders, options, mailEnc, false);
		}

		// Token: 0x06002BAA RID: 11178 RVA: 0x000CE06C File Offset: 0x000CD06C
		private void a(byte[] A_0, string A_1, string A_2, string A_3, HeaderCollection A_4, NewAttachmentOptions A_5, MailTransferEncoding A_6, bool A_7)
		{
			if (A_0 == null || A_1 == null)
			{
				this.b = 21;
				throw new MailBeeInvalidArgumentException(this.b);
			}
			A_1 = ap.f(A_1);
			this.b = 0;
			if (A_3 == null)
			{
				A_3 = global::a.i.k.e(Path.GetExtension(A_1));
			}
			if (A_2 == null)
			{
				A_2 = string.Empty;
			}
			MimePart mimePart = new MimePart(this.c);
			Header header = new Header("Content-Type", A_3);
			mimePart.Headers.b(header);
			header.HeaderParameters = new global::a.i.j();
			header.HeaderParameters.c(new global::a.i.n("name", A_1));
			string text = "attachment";
			if (A_2 != null && A_2.Length != 0)
			{
				mimePart.Headers.Add("Content-ID", global::a.i.k.f(A_2), false);
				text = "inline";
			}
			if ((A_5 & NewAttachmentOptions.Inline) == NewAttachmentOptions.Inline)
			{
				text = "inline";
			}
			if (text == "inline" && (A_5 & NewAttachmentOptions.NoContentDispositionForInline) > NewAttachmentOptions.None)
			{
				text = null;
			}
			if (text != null)
			{
				Header header2 = new Header("Content-Disposition", text);
				mimePart.Headers.b(header2);
				header2.HeaderParameters = new global::a.i.j();
				header2.HeaderParameters.c(new global::a.i.n("filename", A_1));
			}
			if ((A_5 & NewAttachmentOptions.NoDefaultHeaders) == NewAttachmentOptions.NoDefaultHeaders)
			{
				mimePart.Headers.Clear();
			}
			if (A_4 != null)
			{
				foreach (object obj in A_4)
				{
					Header header3 = (Header)obj;
					mimePart.Headers.b(header3);
				}
			}
			bool flag = global::a.i.n.a(A_3, '/').a() == "message";
			if (A_6 != MailTransferEncoding.None)
			{
				if (!flag || !A_7)
				{
					mimePart.MimePartTransferEncoding = A_6;
				}
			}
			else if (!flag)
			{
				mimePart.MimePartTransferEncoding = MailTransferEncoding.Base64;
			}
			if ((A_5 & NewAttachmentOptions.ReplaceIfExists) == NewAttachmentOptions.ReplaceIfExists)
			{
				Attachment attachment = this[A_1];
				if (attachment != null)
				{
					this.b(attachment);
				}
			}
			mimePart.PartValueAsBytes = A_0;
			Attachment attachment2 = new Attachment(mimePart);
			this.Add(attachment2);
		}

		/// <summary>
		/// Adds the attachment from a file.
		/// <seealso cref="T:MailBee.Mime.Attachment" />
		/// </summary>
		/// <param name="filename">The absolute or relative path to the file which should be attached.</param>
		/// <param name="targetFilename">The filename of the attachment as it should appear in the mail message.
		/// If a null reference (<b>Nothing</b> in Visual Basic), MailBee will take it from <paramref name="filename" /> parameter value.
		/// If an empty string, the attachment will have no name.</param>
		/// <param name="contentID">The content identifier (CID) of the attachment (for inline attachments), or empty string
		/// if the attachment is not inline.</param>
		/// <param name="contentType">The content type of the attachment, or a null reference (<b>Nothing</b> in Visual Basic) to let MailBee
		/// detect the content type automatically.</param>
		/// <param name="customHeaders">The collection of the headers which should be included into the header section in additon to the standard attachment headers.
		/// If a null reference (<b>Nothing</b> in Visual Basic), no custom headers will be added.</param>
		/// <param name="options">The options which affect how the attachment is added.</param>
		/// <param name="mailEnc">The mail encoding to use when placing the attachment data into the message.</param>
		/// <returns><b>true</b> if the attachment was successfully added to the collection; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An error occurred and <see cref="P:MailBee.Mime.AttachmentCollection.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// The <paramref name="targetFilename" /> parameter allows the developer to override the filename under which the attachment will be added to the collection.
		/// This is useful when the developer wants to add the attachment from a temporary file such as <i>ETQB4914.TMP</i> under meaningful name
		/// such as <i>report.doc</i>.
		/// </remarks>
		/// <example>This sample creates a new message and adds an attachment to this message.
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
		/// // Add the attachment to the message.
		/// msg.Attachments.Add(@"C:\Docs\mypic.gif", "my.gif", "&lt;00s4a8m8918c$5664i1b1$iw671781@tlffmdqjobxj&gt;", "image/gif", null, NewAttachmentOptions.None, MailTransferEncoding.Base64);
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
		/// ' Add the attachment to the message.
		/// msg.Attachments.Add("C:\Docs\mypic.gif", "my.gif", "&lt;00s4a8m8918c$5664i1b1$iw671781@tlffmdqjobxj&gt;", "image/gif", Nothing, NewAttachmentOptions.None, MailTransferEncoding.Base64)
		/// </code>
		/// </example>
		// Token: 0x06002BAB RID: 11179 RVA: 0x000CE274 File Offset: 0x000CD274
		public bool Add(string filename, string targetFilename, string contentID, string contentType, HeaderCollection customHeaders, NewAttachmentOptions options, MailTransferEncoding mailEnc)
		{
			return this.b(filename, targetFilename, contentID, contentType, customHeaders, options, mailEnc, false);
		}

		// Token: 0x06002BAC RID: 11180 RVA: 0x000CE294 File Offset: 0x000CD294
		private bool b(string A_0, string A_1, string A_2, string A_3, HeaderCollection A_4, NewAttachmentOptions A_5, MailTransferEncoding A_6, bool A_7)
		{
			if (A_0 == null || A_0 == string.Empty)
			{
				throw new MailBeeInvalidArgumentException(22);
			}
			this.b = 0;
			byte[] array = null;
			if ((A_5 & NewAttachmentOptions.PathIsUri) == NewAttachmentOptions.PathIsUri)
			{
				try
				{
					array = global::a.i.b.d(A_0);
					goto IL_0071;
				}
				catch (MailBeeWebException ex)
				{
					this.b = ex.ErrorCode;
					if (this.d)
					{
						throw;
					}
					return false;
				}
			}
			try
			{
				array = ap.e(A_0);
			}
			catch (MailBeeIOException ex2)
			{
				this.b = ex2.ErrorCode;
				if (this.d)
				{
					throw;
				}
				return false;
			}
			IL_0071:
			if (A_1 == null)
			{
				A_1 = Path.GetFileName(A_0);
			}
			this.a(array, A_1, A_2, A_3, A_4, A_5, A_6, A_7);
			return true;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.AttachmentCollection.Add(System.String)" />.
		/// </summary>
		/// <param name="filename">The absolute or relative path to the file which should be attached.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the attachment was successfully added to the collection; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An error occurred and <see cref="P:MailBee.Mime.AttachmentCollection.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002BAD RID: 11181 RVA: 0x000CE350 File Offset: 0x000CD350
		public Task<bool> AddAsync(string filename)
		{
			return this.AddAsync(filename, null);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.AttachmentCollection.Add(System.String,System.String)" />.
		/// </summary>
		/// <param name="filename">The absolute or relative path to the file which should be attached.</param>
		/// <param name="targetFilename">The filename of the attachment as it should appear in the mail message.
		/// If a null reference (<b>Nothing</b> in Visual Basic), MailBee will take it from <paramref name="filename" /> parameter value.
		/// If an empty string, the attachment will have no name.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the attachment was successfully added; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An error occurred and <see cref="P:MailBee.Mime.AttachmentCollection.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002BAE RID: 11182 RVA: 0x000CE35A File Offset: 0x000CD35A
		public Task<bool> AddAsync(string filename, string targetFilename)
		{
			return this.AddAsync(filename, targetFilename, null);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.AttachmentCollection.Add(System.String,System.String,System.String)" />.
		/// </summary>
		/// <param name="filename">The absolute or relative path to the file which should be attached.</param>
		/// <param name="targetFilename">The filename of the attachment as it should appear in the mail message.
		/// If a null reference (<b>Nothing</b> in Visual Basic), MailBee will take it from <paramref name="filename" /> parameter value.
		/// If an empty string, the attachment will have no name.</param>
		/// <param name="contentID">The content identifier (CID) of the attachment (for inline attachments), or empty string
		/// if the attachment is not inline.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the attachment was successfully added; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An error occurred and <see cref="P:MailBee.Mime.AttachmentCollection.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002BAF RID: 11183 RVA: 0x000CE368 File Offset: 0x000CD368
		public Task<bool> AddAsync(string filename, string targetFilename, string contentID)
		{
			return this.a(filename, targetFilename, contentID, null, null, NewAttachmentOptions.Inline, MailTransferEncoding.Base64, true);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.AttachmentCollection.Add(System.String,System.String,System.String,System.String,MailBee.Mime.HeaderCollection,MailBee.Mime.NewAttachmentOptions,MailBee.Mime.MailTransferEncoding)" />.
		/// </summary>
		/// <param name="filename">The absolute or relative path to the file which should be attached.</param>
		/// <param name="targetFilename">The filename of the attachment as it should appear in the mail message.
		/// If a null reference (<b>Nothing</b> in Visual Basic), MailBee will take it from <paramref name="filename" /> parameter value.
		/// If an empty string, the attachment will have no name.</param>
		/// <param name="contentID">The content identifier (CID) of the attachment (for inline attachments), or empty string
		/// if the attachment is not inline.</param>
		/// <param name="contentType">The content type of the attachment, or a null reference (<b>Nothing</b> in Visual Basic) to let MailBee
		/// detect the content type automatically.</param>
		/// <param name="customHeaders">The collection of the headers which should be included into the header section in additon to the standard attachment headers.
		/// If a null reference (<b>Nothing</b> in Visual Basic), no custom headers will be added.</param>
		/// <param name="options">The options which affect how the attachment is added.</param>
		/// <param name="mailEnc">The mail encoding to use when placing the attachment data into the message.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the attachment was successfully added to the collection; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An error occurred and <see cref="P:MailBee.Mime.AttachmentCollection.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002BB0 RID: 11184 RVA: 0x000CE384 File Offset: 0x000CD384
		public Task<bool> AddAsync(string filename, string targetFilename, string contentID, string contentType, HeaderCollection customHeaders, NewAttachmentOptions options, MailTransferEncoding mailEnc)
		{
			return this.a(filename, targetFilename, contentID, contentType, customHeaders, options, mailEnc, false);
		}

		// Token: 0x06002BB1 RID: 11185 RVA: 0x000CE3A4 File Offset: 0x000CD3A4
		private Task<bool> a(string A_0, string A_1, string A_2, string A_3, HeaderCollection A_4, NewAttachmentOptions A_5, MailTransferEncoding A_6, bool A_7)
		{
			AttachmentCollection.b b;
			b.d = this;
			b.c = A_0;
			b.f = A_1;
			b.h = A_2;
			b.i = A_3;
			b.j = A_4;
			b.e = A_5;
			b.k = A_6;
			b.l = A_7;
			b.b = AsyncTaskMethodBuilder<bool>.Create();
			b.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = b.b;
			asyncTaskMethodBuilder.Start<AttachmentCollection.b>(ref b);
			return b.b.Task;
		}

		/// <summary>
		/// Adds the specified the <see cref="T:MailBee.Mime.MailMessage" /> as attachment (i.e. forwards that message as attachment).
		/// <seealso cref="T:MailBee.Mime.Attachment" />
		/// <seealso cref="T:MailBee.Mime.MailMessage" />
		/// </summary>
		/// <param name="message">The mail message to be added as attachment.</param>
		/// <param name="targetFilename">The filename under which to add the attachment into the collection.
		/// If a null reference (<b>Nothing</b> in Visual Basic), MailBee will take it from the <see cref="P:MailBee.Mime.MailMessage.Subject" />
		/// of the message being attached. If an empty string, the attachment will have no name.</param>
		/// <param name="contentID">The content identifier (CID) of the attachment (for inline attachments), or empty string
		/// if the attachment is not inline.</param>
		/// <param name="contentType">The content type of the attachment. If a null reference (<b>Nothing</b> in Visual Basic), <i>message/rfc822</i> value is used.</param>
		/// <param name="customHeaders">The collection of the headers which should be included into the header section in additon to the standard attachment headers.
		/// If a null reference (<b>Nothing</b> in Visual Basic), no custom headers will be added.</param>
		/// <param name="options">The options which affect how the attachment is added.</param>
		/// <param name="mailEnc">The mail encoding to use when placing the attachment data into the message.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="message" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// This method can be used to forward mail messages with another mail message. To forward a single message,
		/// it's easier to use <see cref="M:MailBee.Mime.MailMessage.ForwardAsAttachment" /> method.
		/// </remarks>
		/// <example>The following example demonstrates how a mail message can be attached to another mail message.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Load the message from file.
		/// MailMessage messageToAttach = new MailMessage();
		/// messageToAttach.LoadMessage(@"C:\Docs\TestMail.eml");
		///
		/// // Create new MailMessage object.
		/// MailMessage msg = new MailMessage();
		///
		/// // Set plain text body of the message.
		/// msg.BodyPlainText = "Hello, World!";
		///
		/// // Add the attachment to the message.
		/// msg.Attachments.Add(messageToAttach, "original.eml", "", "message/rfc822", null, NewAttachmentOptions.Inline, MailTransferEncoding.None);
		///
		/// // Save message to disk.
		/// msg.SaveMessage(@"C:\Temp\forwarded.eml");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Load the message from file.
		/// Dim messageToAttach As New MailMessage
		/// messageToAttach.LoadMessage("C:\Docs\TestMail.eml")
		///
		/// ' Create new MailMessage object.
		/// Dim msg As New MailMessage
		///
		/// ' Set plain text body of the message.
		/// msg.BodyPlainText = "Hello, World!"
		///
		/// ' Add the attachment to the message.
		/// msg.Attachments.Add(messageToAttach, "original.eml", "", "message/rfc822", Nothing, NewAttachmentOptions.Inline, MailTransferEncoding.None)
		///
		/// ' Save message to disk.
		/// msg.SaveMessage("C:\Temp\forwarded.eml")
		/// </code>
		/// </example>
		// Token: 0x06002BB2 RID: 11186 RVA: 0x000CE430 File Offset: 0x000CD430
		public void Add(MailMessage message, string targetFilename, string contentID, string contentType, HeaderCollection customHeaders, NewAttachmentOptions options, MailTransferEncoding mailEnc)
		{
			if (message == null)
			{
				this.b = 21;
				throw new MailBeeInvalidArgumentException(this.b);
			}
			this.b = 0;
			if (contentType == null)
			{
				contentType = "message/rfc822";
			}
			if (targetFilename == null)
			{
				if (message.Subject.Length > 0)
				{
					targetFilename = string.Format(Global.DefaultCulture, "{0}.eml", new object[] { message.Subject });
				}
				else
				{
					targetFilename = string.Empty;
				}
			}
			byte[] messageRawData = message.GetMessageRawData();
			this.a(messageRawData, targetFilename, contentID, contentType, customHeaders, options, mailEnc, false);
		}

		/// <summary>
		/// Adds the attachment from a stream.
		/// <seealso cref="T:MailBee.Mime.Attachment" />
		/// </summary>
		/// <param name="stream">The data stream from which to read the binary content of the attachment.</param>
		/// <param name="targetFilename">The filename under which to add the attachment into the collection.</param>
		/// <param name="contentID">The content identifier (CID) of the attachment (for inline attachments), or empty string
		/// if the attachment is not inline.</param>
		/// <param name="contentType">The content type of the attachment, or a null reference (<b>Nothing</b> in Visual Basic) to let MailBee
		/// detect the content type automatically.</param>
		/// <param name="customHeaders">The collection of the headers which should be included into the header section in additon to the standard attachment headers.
		/// If a null reference (<b>Nothing</b> in Visual Basic), no custom headers will be added.</param>
		/// <param name="options">The options which affect how the attachment is added.</param>
		/// <param name="mailEnc">The mail encoding to use when placing the attachment data into the message.</param>
		/// <returns><b>true</b> if the attachment was successfully added to the collection; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="stream" /> or <paramref name="targetFilename" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">An error occurred and <see cref="P:MailBee.Mime.AttachmentCollection.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// The <paramref name="targetFilename" /> parameter allows the developer to override the filename under which the attachment will be added to the collection.
		/// This is useful if the attachment is being added from a temporary file such as <i>ETQB4914.TMP</i> under meaningful name
		/// such as <i>report.doc</i>.
		/// </remarks>
		/// <example>This sample opens a file stream, reads the file into the stream, adds the attachment from the stream, and saves the message to disk.
		/// <note>In real-world apps, it's easier to use <see cref="M:MailBee.Mime.AttachmentCollection.Add(System.String)" /> overload to add an attachment from a file.</note>
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System.IO;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Open the file as stream for reading.
		/// using (FileStream fs = new FileStream(@"C:\Docs\1.gif", FileMode.Open))
		/// {
		/// 	// Create new MailMessage object.
		/// 	MailMessage msg = new MailMessage();
		///
		/// 	// Set plain text body of the message.
		/// 	msg.BodyPlainText = "Hello, World!";
		///
		/// 	// Add the attachment to the message.
		/// 	msg.Attachments.Add(fs, "pic1.gif", "&lt;12s4a8a8778c$5664i1b1$ir671781@tlffmdqjobxj&gt;", "image/gif", null, NewAttachmentOptions.None, MailTransferEncoding.Base64);
		///
		/// 	// Save message to disk.
		/// 	msg.SaveMessage(@"C:\Temp\SavedMessage.eml");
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
		/// ' Open the file as stream for reading.
		/// Dim fs As FileStream
		/// fs = Nothing
		/// Try
		/// 	fs = New FileStream("C:\Docs\1.gif", FileMode.Open)
		///
		/// 	' Create new MailMessage object.
		/// 	Dim msg As New MailMessage
		///
		/// 	' Set plain text body of the message.
		/// 	msg.BodyPlainText = "Hello, World!"
		///
		/// 	' Add the attachment to the message.
		/// 	msg.Attachments.Add(fs, "pic1.gif", "&lt;12s4a8a8778c$5664i1b1$ir671781@tlffmdqjobxj&gt;", "image/gif", Nothing, NewAttachmentOptions.None, MailTransferEncoding.None)
		///
		/// 	' Save message to disk.
		/// 	msg.SaveMessage("C:\Temp\SavedMessage.eml")
		/// Finally
		/// 	If Not fs Is Nothing Then fs.Close()
		/// End Try
		/// </code>
		/// </example>
		// Token: 0x06002BB3 RID: 11187 RVA: 0x000CE4BC File Offset: 0x000CD4BC
		public bool Add(Stream stream, string targetFilename, string contentID, string contentType, HeaderCollection customHeaders, NewAttachmentOptions options, MailTransferEncoding mailEnc)
		{
			if (stream == null || targetFilename == null)
			{
				this.b = 21;
				throw new MailBeeInvalidArgumentException(this.b);
			}
			this.b = 0;
			byte[] array = null;
			try
			{
				array = ap.f(stream);
			}
			catch (IOException ex)
			{
				this.b = 30;
				if (this.d)
				{
					throw new MailBeeStreamException(30, ex);
				}
				return false;
			}
			this.a(array, targetFilename, contentID, contentType, customHeaders, options, mailEnc, false);
			return true;
		}

		/// <summary>
		/// Adds text-only part with the specified content-type.
		/// </summary>
		/// <param name="data">Text to be inserted as part's body.</param>
		/// <param name="contentType">Content-Type of the part being added.</param>
		/// <param name="customHeaders">The collection of the headers which should be included into the header section in additon to the Content-Type.
		/// If a null reference (<b>Nothing</b> in Visual Basic), no custom headers will be added.</param>
		/// <param name="mailEnc">The content-transfer encoding to be used. Usually, <see cref="F:MailBee.Mime.MailTransferEncoding.None" />.</param>
		/// <remarks>
		/// <para>This overload can typically be used to add such MIME parts as delivery-status reports (Message Disposition Notification, MDN).
		/// For MDNs, you usually supply <c>"message/delivery-status"</c> as <paramref name="contentType" /> value and <see cref="F:MailBee.Mime.MailTransferEncoding.None" /> as
		/// <paramref name="mailEnc" /> value.</para>
		/// <para>The only mandatory header which will be added is Content-Type (unless you added some custom headers). No "attachment" marker will be added.</para>
		/// <note>Text lines in <paramref name="data" /> which have more than 76 chars will be explicitly wrapped by defaut (unless <see cref="F:MailBee.Mime.MailTransferEncoding.QuotedPrintable" />
		/// or <see cref="F:MailBee.Mime.MailTransferEncoding.Base64" /> is selected, they can handle wrapping internally). You can adjust this behavior by increasing <see cref="P:MailBee.Global.UnwrappedLineLengthLimit" /> property value.</note>
		/// </remarks>
		/// <example>
		/// This sample prepares a Message Disposition Notification e-mail.
		/// <code lang="C#">
		/// MailMessage msg = new MailMessage();
		/// string mdnBody = @"Reporting-MTA: dns;mx.company.com
		/// Received-From-MTA: dns;servo01.domain.net
		/// Arrival-Date: Wed, 18 May 2016 08:28:53 +0000
		///
		/// Original-Recipient: rfc822;jdoe@company.com
		/// Final-Recipient: rfc822;jdoe@company.com
		/// Action: failed
		/// Status: 5.1.10
		/// Diagnostic-Code: smtp;550 5.1.10 RESOLVER.ADR.RecipientNotFound;
		///  Recipient not found by SMTP address lookup
		/// ";
		/// msg.Attachments.Add(mdnBody, "message/delivery-status", null, MailTransferEncoding.None);
		/// msg.MdnReportType = "delivery-status";
		/// msg.From.AsString = "Internet Mail Delivery &lt;postmaster@company.com&gt;";
		/// msg.Subject = "Delivery Notification: Delivery has failed";
		/// msg.To.Add("sender@domain.net");
		/// msg.BodyPlainText = @"Your message to jdoe@company.com couldn't be delivered.
		/// jdoe@company.com wasn't found at company.com.
		/// ";
		/// msg.SaveMessage(@"C:\Temp\mdn.eml"); // Or assign msg to Message property of Smtp object to send it out.
		/// </code>
		/// <code lang="VB">
		/// </code>
		/// Dim msg As New MailMessage()
		/// Dim mdnBody As String = "Reporting-MTA: dns;mx.company.com" &amp; vbCrLf &amp; _
		///   "Received-From-MTA: dns;servo01.domain.net" &amp; vbCrLf &amp; _
		///   "Arrival-Date: Wed, 18 May 2016 08:28:53 +0000" &amp; vbCrLf &amp; vbCrLf &amp; _
		///   "Original-Recipient: rfc822;jdoe@company.com" &amp; vbCrLf &amp; _
		///   "Final-Recipient: rfc822;jdoe@company.com" &amp; vbCrLf &amp; _
		///   "Action: failed" &amp; vbCrLf &amp; _
		///   "Status: 5.1.10" &amp; vbCrLf &amp; _
		///   "Diagnostic-Code: smtp;550 5.1.10 RESOLVER.ADR.RecipientNotFound;" &amp; vbCrLf &amp; _
		///   " Recipient not found by SMTP address lookup" &amp; vbCrLf
		/// msg.Attachments.Add(mdnBody, "message/delivery-status", Nothing, MailTransferEncoding.None)
		/// msg.MdnReportType = "delivery-status"
		/// msg.From.AsString = "Internet Mail Delivery &lt;postmaster@company.com&gt;"
		/// msg.Subject = "Delivery Notification: Delivery has failed"
		/// msg.To.Add("sender@domain.net")
		/// msg.BodyPlainText = "Your message to jdoe@company.com couldn't be delivered." &amp; vbCrLf &amp; vbCrLf &amp; _
		///   "jdoe@company.com wasn't found at company.com." &amp; vbCrLf
		/// msg.MailTransferEncodingPlain = MailTransferEncoding.None
		/// msg.SaveMessage("C:\Temp\mdn.eml") ' Or assign msg to Message property of Smtp object to send it out.
		/// </example>
		// Token: 0x06002BB4 RID: 11188 RVA: 0x000CE538 File Offset: 0x000CD538
		public void Add(string data, string contentType, HeaderCollection customHeaders, MailTransferEncoding mailEnc)
		{
			Encoding encoding = ((this.c == null) ? Global.DefaultEncoding : bb.a(this.c.Charset));
			this.Add(encoding.GetBytes(data), string.Empty, null, contentType, customHeaders, NewAttachmentOptions.Inline | NewAttachmentOptions.NoContentDispositionForInline, mailEnc);
		}

		// Token: 0x06002BB5 RID: 11189 RVA: 0x000CE580 File Offset: 0x000CD580
		internal void b(Attachment A_0)
		{
			if (A_0 == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			base.List.Remove(A_0);
			if (this.c != null && this.c.MimeParts.c(A_0.AsMimePart))
			{
				MimePart.a(this.c.MimePart, A_0.AsMimePart);
			}
			this.a = true;
		}

		/// <summary>
		/// Removes the attachment with the specified index from the collection.
		/// <seealso cref="M:MailBee.Mime.AttachmentCollection.Remove(System.String)" />
		/// </summary>
		/// <param name="index">The zero-based index of the attachment to be removed.</param>
		/// <returns>
		/// <b>true</b> if the specified attachment was successfully removed from the collection; otherwise, <b>false</b>.
		/// </returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index does not exist.</exception>
		/// <example>This sample loads the message from .EML file and removes the first attachment from the message.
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
		/// // Remove the first attachment from the collection.
		/// msg.Attachments.RemoveAt(0);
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
		/// ' Remove the first attachment from the collection.
		/// msg.Attachments.RemoveAt(0)
		/// </code>
		/// </example>
		// Token: 0x06002BB6 RID: 11190 RVA: 0x000CE5E4 File Offset: 0x000CD5E4
		public new void RemoveAt(int index)
		{
			Attachment attachment = (Attachment)base.List[index];
			this.b(attachment);
		}

		/// <summary>
		/// Clears the attachments collection.
		/// <seealso cref="T:MailBee.Mime.Attachment" />
		/// </summary>
		/// <remarks>
		/// All <see cref="T:MailBee.Mime.Attachment" /> objects contained in the collection will be removed from the mail message.
		/// </remarks>
		/// <example>This sample loads the message from .EML file and clears the attachment collection.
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
		/// // Remove all the attachments from the message.
		/// msg.Attachments.Clear();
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
		/// ' Remove all the attachments from the message.
		/// msg.Attachments.Clear()
		/// </code>
		/// </example>
		// Token: 0x06002BB7 RID: 11191 RVA: 0x000CE60C File Offset: 0x000CD60C
		public new void Clear()
		{
			this.b = 0;
			foreach (object obj in base.List)
			{
				Attachment attachment = (Attachment)obj;
				if (this.c != null && this.c.MimeParts.c(attachment.AsMimePart))
				{
					MimePart.a(this.c.MimePart, attachment.AsMimePart);
				}
			}
			base.List.Clear();
			this.a = true;
		}

		/// <summary>
		/// Removes the attachment having the specified unique name from the collection.
		/// <seealso cref="T:MailBee.Mime.Attachment" />
		/// </summary>
		/// <param name="filename">The unique name of the attachment (as returned by <see cref="P:MailBee.Mime.Attachment.Filename" /> property) to be removed.</param>
		/// <returns><b>true</b> if the specified attachment was successfully removed; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// The developer can also use <see cref="M:MailBee.Mime.AttachmentCollection.RemoveAt(System.Int32)" /> method to remove the attachment by its integer zero-based index in the collection.
		/// </remarks>
		/// <example>This sample loads the message from .EML file and removes the attachment with <i>me.jpg</i> filename.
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
		/// // Remove the specified attachment from the collection.
		/// msg.Attachments.Remove("me.jpg");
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
		/// ' Remove the specified attachment from the collection.
		/// msg.Attachments.Remove("me.jpg")
		/// </code>
		/// </example>
		// Token: 0x06002BB8 RID: 11192 RVA: 0x000CE6B0 File Offset: 0x000CD6B0
		public bool Remove(string filename)
		{
			if (filename == null)
			{
				this.b = 21;
				throw new MailBeeInvalidArgumentException(this.b);
			}
			this.b = 0;
			Attachment attachment = this[filename];
			if (attachment != null)
			{
				this.b(attachment);
				return true;
			}
			return false;
		}

		// Token: 0x06002BB9 RID: 11193 RVA: 0x000CE6F0 File Offset: 0x000CD6F0
		internal bool a(Attachment A_0)
		{
			return base.List.Contains(A_0);
		}

		/// <summary>
		/// Saves all attachments of the message to the specified folder.
		/// <seealso cref="T:MailBee.Mime.Attachment" />
		/// </summary>
		/// <param name="folderName">The absolute or relative path to the folder where to save the attachments.</param>
		/// <returns><b>true</b> if all attachments were successfully saved; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="folderName" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An error occurred and <see cref="P:MailBee.Mime.AttachmentCollection.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>If the specified folder does not exist, MailBee will try to create it first.</para>
		/// <para>
		/// Attachments having duplicate filenames will be renamed and then saved.
		/// For instance, if there are three attachments with <i>my_cat.jpg</i> file name, they will be saved to
		/// disk under the following filenames:
		/// <list type="bullet">
		/// <item><description>my_cat.jpg</description></item>
		/// <item><description>my_cat[1].jpg</description></item>
		/// <item><description>my_cat[2].jpg</description></item>
		/// </list>
		/// For each attachment, <see cref="P:MailBee.Mime.Attachment.SavedAs" /> property can be examined to get the actual file path
		/// each file was saved under.
		/// </para>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and saves all attachments into the specified folder.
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
		/// // Save all attachments into the folder.
		/// msg.Attachments.SaveAll(@"C:\Temp");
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
		/// ' Save all attachments into the folder.
		/// msg.Attachments.SaveAll("C:\Temp")
		/// </code>
		/// </example>
		// Token: 0x06002BBA RID: 11194 RVA: 0x000CE6FE File Offset: 0x000CD6FE
		public bool SaveAll(string folderName)
		{
			return this.SaveAll(folderName, false);
		}

		/// <summary>
		/// Saves real (and, optionally, inline) attachments.
		/// <seealso cref="T:MailBee.Mime.Attachment" />
		/// </summary>
		/// <param name="folderName">The absolute or relative path to the folder where to save the attachments.</param>
		/// <param name="ignoreInlineAttachments">If <b>true</b>, only real attachments (not inline) will be saved;
		/// otherwise, both inline and not inline attachments will be saved.</param>
		/// <returns><b>true</b> if all attachments were successfully saved; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="folderName" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An error occurred and <see cref="P:MailBee.Mime.AttachmentCollection.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>If the specified folder does not exist, MailBee will try to create it first.</para>
		/// <para>
		/// Attachments having duplicate filenames will be renamed and then saved.
		/// For instance, if there are three attachments with <i>my_cat.jpg</i> filename, they will be saved to
		/// disk under the following filenames:
		/// <list type="bullet">
		/// <item><description>my_cat.jpg</description></item>
		/// <item><description>my_cat[1].jpg</description></item>
		/// <item><description>my_cat[2].jpg</description></item>
		/// </list>
		/// For each attachment, <see cref="P:MailBee.Mime.Attachment.SavedAs" /> property can be examined to get the actual file path
		/// each file was saved under.
		/// </para>
		/// <note>
		/// Inline attachments are usually used in the process of rendering the HTML body of the message. Thus,
		/// they are usually saved to disk by methods like <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles" />.
		/// The current method, on other hand, is useful when the developer wants to
		/// save only real attachments (files which were explicitly attached to the message by the sender) and skip
		/// any files which have already been rendered with the message body.
		/// </note>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and saves all attachments to the specified folder.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// ' Load the message from file.
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		///
		/// // Save all attachments to folder.
		/// msg.Attachments.SaveAll(@"C:\Temp", false);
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
		/// ' Save all attachments to folder.
		/// msg.Attachments.SaveAll("C:\Temp", False)
		/// </code>
		/// </example>
		// Token: 0x06002BBB RID: 11195 RVA: 0x000CE708 File Offset: 0x000CD708
		public bool SaveAll(string folderName, bool ignoreInlineAttachments)
		{
			if (folderName == null || folderName == string.Empty)
			{
				this.b = 22;
				throw new MailBeeInvalidArgumentException(this.b);
			}
			this.b = 0;
			try
			{
				foreach (object obj in base.List)
				{
					Attachment attachment = (Attachment)obj;
					if (!attachment.IsInline || !ignoreInlineAttachments)
					{
						attachment.SaveToFolder(folderName, false);
					}
				}
			}
			catch (IOException ex)
			{
				this.b = 30;
				if (this.d)
				{
					throw new MailBeeIOException(30, ex);
				}
				return false;
			}
			return true;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.AttachmentCollection.SaveAll(System.String)" />.
		/// </summary>
		/// <param name="folderName">The absolute or relative path to the folder where to save the attachments.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if all attachments were successfully saved; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="folderName" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An error occurred and <see cref="P:MailBee.Mime.AttachmentCollection.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002BBC RID: 11196 RVA: 0x000CE7CC File Offset: 0x000CD7CC
		public Task<bool> SaveAllAsync(string folderName)
		{
			return this.SaveAllAsync(folderName, false);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.AttachmentCollection.SaveAll(System.String,System.Boolean)" />.
		/// </summary>
		/// <param name="folderName">The absolute or relative path to the folder where to save the attachments.</param>
		/// <param name="ignoreInlineAttachments">If <b>true</b>, only real attachments (not inline) will be saved;
		/// otherwise, both inline and not inline attachments will be saved.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if all attachments were successfully saved; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="folderName" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An error occurred and <see cref="P:MailBee.Mime.AttachmentCollection.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002BBD RID: 11197 RVA: 0x000CE7D8 File Offset: 0x000CD7D8
		public Task<bool> SaveAllAsync(string folderName, bool ignoreInlineAttachments)
		{
			AttachmentCollection.a a;
			a.d = this;
			a.c = folderName;
			a.e = ignoreInlineAttachments;
			a.b = AsyncTaskMethodBuilder<bool>.Create();
			a.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = a.b;
			asyncTaskMethodBuilder.Start<AttachmentCollection.a>(ref a);
			return a.b.Task;
		}

		// Token: 0x06002BBE RID: 11198 RVA: 0x000CE830 File Offset: 0x000CD830
		internal void a(Attachment A_0, int A_1)
		{
			string text = global::a.i.k.a(A_0, (this.c == null || !A_0.IsMessageInside) ? null : this.c.Subject);
			foreach (object obj in base.List)
			{
				Attachment attachment = (Attachment)obj;
				if (attachment.Filename == text || attachment.NameInternal == text)
				{
					text = AttachmentCollection.a(text, A_1);
					break;
				}
			}
			A_0.FilenameInternal = text;
		}

		// Token: 0x06002BBF RID: 11199 RVA: 0x000CE8D4 File Offset: 0x000CD8D4
		private static string a(string A_0, int A_1)
		{
			return string.Format(Global.DefaultCulture, "{0}[{1}]{2}", new object[]
			{
				Path.GetFileNameWithoutExtension(A_0),
				A_1.ToString(CultureInfo.InvariantCulture),
				Path.GetExtension(A_0)
			});
		}

		// Token: 0x04001E03 RID: 7683
		private bool a;

		// Token: 0x04001E04 RID: 7684
		private int b;

		// Token: 0x04001E05 RID: 7685
		private MailMessage c;

		// Token: 0x04001E06 RID: 7686
		private bool d = true;
	}
}
