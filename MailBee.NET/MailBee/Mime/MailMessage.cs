using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using a;
using a.i;
using MailBee.Security;
using MailBee.SmtpMail;

namespace MailBee.Mime
{
	/// <summary>
	/// Provides properties and methods for constructing and examining a single e-mail message.
	/// <seealso cref="T:MailBee.Mime.Attachment" />
	/// </summary>
	/// <remarks>
	/// <see cref="T:MailBee.Mime.MailMessage" /> is a standard container for e-mail messages.
	/// <list type="bullet">
	/// <item><description><see cref="T:MailBee.Pop3Mail.Pop3" /> and <see cref="T:MailBee.ImapMail.Imap" /> components return dowloaded e-mail messages as
	/// <see cref="T:MailBee.Mime.MailMessage" /> or <see cref="T:MailBee.Mime.MailMessageCollection" /> objects</description></item>
	/// <item><description><see cref="T:MailBee.ImapMail.Imap" /> component can also upload e-mail messages into a folder on the mail server</description></item>
	/// <item><description><see cref="T:MailBee.SmtpMail.Smtp" /> component sends e-mail messages</description></item>
	/// <item><description><see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" /> method loads an e-mail message from an array, stream or an .EML file</description></item>
	/// <item><description><see cref="M:MailBee.Mime.MailMessage.SaveMessage(System.String)" /> method saves the message into a stream or an .EML file</description></item>
	/// <item><description><see cref="M:MailBee.Mime.MailMessage.GetMessageRawData" /> method returns the message source as an array</description></item>
	/// <item><description><see cref="M:MailBee.Mime.MailMessage.ConvertToSystemNetMail" /> and <see cref="M:MailBee.Mime.MailMessage.ConvertFromSystemNetMail(System.Net.Mail.MailMessage)" /> methods allow for easy interoperability with <b>System.Net.Mail.MailMessage</b> class</description></item>
	/// </list>
	/// <para>Moreover <see cref="T:MailBee.Mime.MailMessage" /></para>
	/// <list type="bullet">
	/// <item><description>Gives access to all parts of the message such as headers, bodies, attachments, time stamps (Received headers), etc</description></item>
	/// <item><description>Has comprehensive facilities for message modification (such as HTML to plain-text conversion, preparing HTML with embedded pictures for dispaying, etc)</description></item>
	/// <item><description>Offers the full support of international charsets and e-mail addresses (IDN domains)</description></item>
	/// <item><description>Supports mail merge capabilitites, DomainKeys and DKIM, XML serialization, and much more</description></item>
	/// </list>
	/// </remarks>
	/// <example>This sample composes a mail message and saves it to disk using two methods: as .EML file and as .XML file.
	/// <code lang="C#">
	/// using System.Text;
	/// using MailBee;
	/// using MailBee.Mime;
	///
	/// class Sample
	/// {
	/// 	static void Main(string[] args)
	/// 	{
	/// 		MailMessage msg = new MailMessage();
	///
	/// 		// Set the recipient e-mail from string.
	/// 		msg.To.AddFromString("some_user@domain.com");
	///
	/// 		// Add more recipient e-mail's along with recipient
	/// 		// names and corresponding remarks.
	/// 		msg.To.Add("user1@domain.com", "User 1", "Remark");
	/// 		msg.To.Add("user2@domain.com", "User 2", "");
	///
	/// 		// Set the sender e-mail from string.
	/// 		msg.From.Email = "jdoe@domain.com";
	///
	/// 		// Set the friendly name of the message sender.
	/// 		msg.From.DisplayName = "John Doe";
	///
	/// 		// Set the subject of the message.
	/// 		msg.Subject = "Hello";
	///
	/// 		// Set Carbon Copy (CC) recipient e-mail along with
	/// 		// corresponding name and remarks.
	/// 		msg.Cc.Add("user3@domain.com", "User 3", "Remark");
	///
	/// 		// Set the plain-formatted body of the message.
	/// 		msg.BodyPlainText = "Hello, World!";
	///
	/// 		// Set the HTML-formatted body of the message.
	/// 		msg.BodyHtmlText = @"Hello, &lt;b&gt;World&lt;/b&gt;!&lt;br&gt;
	/// 			&lt;IMG alt="""" hspace=0 src=""cid:12345"" align=baseline border=0&gt;&lt;br&gt;
	/// 			&lt;IMG alt="""" hspace=0 src=""cid:67891"" align=baseline border=0&gt;";
	///
	/// 		// Specify the charset of the message.
	/// 		msg.Charset = "utf-8";
	///
	/// 		// Set the Quoted-Printable encoding for plain-formatted body.
	/// 		msg.MailTransferEncodingPlain = MailTransferEncoding.QuotedPrintable;
	///
	/// 		// Set the Quoted-Printable encoding for HTML-formatted body.
	/// 		msg.MailTransferEncodingHtml = MailTransferEncoding.QuotedPrintable;
	///
	/// 		// Add three different attachments to the message.
	/// 		msg.Attachments.Add(@"C:\Docs\new.gif", "1.gif", "12345");
	/// 		msg.Attachments.Add(@"C:\Docs\old.gif", "2.gif", "67891");
	/// 		msg.Attachments.Add(@"C:\Docs\2.jpg", "2.jpg");
	///
	/// 		// Encode all message headers into Base64 encoding.
	/// 		msg.EncodeAllHeaders(Encoding.Default, HeaderEncodingOptions.Base64);
	///
	/// 		// Set the unique message identifier.
	/// 		msg.SetUniqueMessageID("");
	///
	/// 		// Save message to the disk as .eml file.
	/// 		msg.SaveMessage(@"C:\Temp\TestMail.eml");
	///
	/// 		// Serialize message into .xml file on the disk.
	/// 		msg.Serialize(@"C:\Temp\TestMail.xml");
	/// 	}
	/// }
	/// </code>
	/// <code lang="VB">
	/// Imports System.Text
	/// Imports MailBee
	/// Imports MailBee.Mime
	///
	/// Module Sample
	/// 	Sub Main(ByVal args As String())
	/// 		Dim msg As New MailMessage
	///
	/// 		' Set the recipient e-mail from string.
	/// 		msg.To.AddFromString("some_user@domain.com")
	///
	/// 		' Add more recipient e-mail's along with recipient
	/// 		' names and corresponding remarks.
	/// 		msg.To.Add("user1@domain.com", "User 1", "Remark")
	/// 		msg.To.Add("user2@domain.com", "User 2", "")
	///
	/// 		' Set the sender e-mail from string.
	/// 		msg.From.Email = "jdoe@domain.com"
	///
	/// 		' Set the friendly name of the message sender.
	/// 		msg.From.DisplayName = "John Doe"
	///
	/// 		' Set the subject of the message.
	/// 		msg.Subject = "Hello"
	///
	/// 		' Set Carbon Copy (CC) recipient e-mail along with
	/// 		' corresponding name and remarks.
	/// 		msg.Cc.Add("user3@domain.com", "User 3", "Remark")
	///
	/// 		' Set the plain-formatted body of the message.
	/// 		msg.BodyPlainText = "Hello, World!"
	///
	/// 		' Set the HTML-formatted body of the message.
	/// 		msg.BodyHtmlText = "Hello, &lt;b&gt;World&lt;/b&gt;!&lt;br&gt;" &amp; _
	/// 			"&lt;IMG alt="""" hspace=0 src=""cid:12345"" align=baseline border=0&gt;&lt;br&gt;" &amp; _
	/// 			"&lt;IMG alt="""" hspace=0 src=""cid:67891"" align=baseline border=0&gt;"
	///
	/// 		' Specify the charset of the message.
	/// 		msg.Charset = "utf-8"
	///
	/// 		' Set the Quoted-Printable encoding for plain-formatted body.
	/// 		msg.MailTransferEncodingPlain = MailTransferEncoding.QuotedPrintable
	///
	/// 		' Set the Quoted-Printable encoding for HTML-formatted body.
	/// 		msg.MailTransferEncodingHtml = MailTransferEncoding.QuotedPrintable
	///
	/// 		' Add three different attachments to the message.
	/// 		msg.Attachments.Add("C:\Docs\new.gif", "1.gif", "12345")
	/// 		msg.Attachments.Add("C:\Docs\old.gif", "2.gif", "67891")
	/// 		msg.Attachments.Add("C:\Docs\2.jpg", "2.jpg")
	///
	/// 		' Encode all message headers into Base64 encoding.
	/// 		msg.EncodeAllHeaders(Encoding.Default, HeaderEncodingOptions.Base64)
	///
	/// 		' Set the unique message identifier.
	/// 		msg.SetUniqueMessageID("")
	///
	/// 		' Save message to disk as .eml file.
	/// 		msg.SaveMessage("C:\Temp\TestMail.eml")
	///
	/// 		' Serialize message into .xml file on disk.
	/// 		msg.Serialize("C:\Temp\TestMail.xml")
	/// 	End sub
	/// End Module
	/// </code>
	/// </example>
	// Token: 0x02000550 RID: 1360
	public class MailMessage : IDisposable
	{
		/// <summary>
		/// Exports the message to <see cref="T:System.Net.Mail.MailMessage">System.Net.Mail.MailMessage</see> object.
		/// </summary>
		/// <returns>A <see cref="T:System.Net.Mail.MailMessage">System.Net.Mail.MailMessage</see> object representing the current mail message.</returns>
		/// <exception cref="T:System.ArgumentException"><see cref="T:System.Net.Mail.MailMessage">System.Net.Mail.MailMessage</see> object has failed to parse some fields of the mail message.
		/// This exception is thrown by <see cref="T:System.Net.Mail.MailMessage">System.Net.Mail.MailMessage</see> object, not by MailBee.</exception>
		/// <remarks>
		/// The conversion may fail in case of unusual header values (such as X400 e-mail addresses) because <see cref="T:System.Net.Mail.MailMessage">System.Net.Mail.MailMessage</see> class does not support them.
		/// You can read such a mail message with MailBee but not with <see cref="T:System.Net.Mail.MailMessage">System.Net.Mail.MailMessage</see>. Thus, if your mail message contains elements which are not supported
		/// by <see cref="T:System.Net.Mail.MailMessage">System.Net.Mail.MailMessage</see>, you should remove or correct them prior to calling this method.
		/// </remarks>
		// Token: 0x06002C5C RID: 11356 RVA: 0x000D2DF8 File Offset: 0x000D1DF8
		public MailMessage ConvertToSystemNetMail()
		{
			this.Builder.Apply();
			MailMessage mailMessage = new MailMessage();
			if (this.Charset != string.Empty)
			{
				try
				{
					mailMessage.BodyEncoding = Encoding.GetEncoding(this.Charset);
				}
				catch (ArgumentException)
				{
				}
			}
			for (int i = 0; i < this.Headers.Count; i++)
			{
				string[] array = this.Headers[i].RawBody.c().Split(new char[] { ':' }, 2);
				if (array.Length == 2)
				{
					string text = array[1].Trim().Replace("\r", string.Empty).Replace("\n", string.Empty);
					try
					{
						if (text != string.Empty && this.Headers[i].Name.ToLower() != "content-type")
						{
							mailMessage.Headers.Add(this.Headers[i].Name, text);
						}
					}
					catch (FormatException)
					{
						if (this.Charset != string.Empty)
						{
							string text2 = global::a.i.h.a(string.Empty, text, MailTransferEncoding.Base64, this.Charset, HeaderEncodingOptions.None, true);
							mailMessage.Headers.Add(this.Headers[i].Name, text2);
						}
					}
				}
			}
			if (this.From != null)
			{
				try
				{
					mailMessage.From = new MailAddress(this.From.ToString());
				}
				catch (FormatException)
				{
				}
			}
			foreach (object obj in this.To)
			{
				EmailAddress emailAddress = (EmailAddress)obj;
				try
				{
					mailMessage.To.Add(emailAddress.ToString());
				}
				catch (FormatException)
				{
				}
			}
			foreach (object obj2 in this.Cc)
			{
				EmailAddress emailAddress2 = (EmailAddress)obj2;
				try
				{
					mailMessage.CC.Add(emailAddress2.ToString());
				}
				catch (FormatException)
				{
				}
			}
			foreach (object obj3 in this.Bcc)
			{
				EmailAddress emailAddress3 = (EmailAddress)obj3;
				try
				{
					mailMessage.Bcc.Add(emailAddress3.ToString());
				}
				catch (FormatException)
				{
				}
			}
			mailMessage.Subject = this.Subject.Replace("\n", "");
			switch (this.Priority)
			{
			case MailPriority.Highest:
			case MailPriority.High:
				mailMessage.Priority = MailPriority.High;
				break;
			case MailPriority.Normal:
				mailMessage.Priority = MailPriority.Normal;
				break;
			case MailPriority.Low:
			case MailPriority.Lowest:
				mailMessage.Priority = MailPriority.Low;
				break;
			}
			if (this.BodyHtmlText != string.Empty)
			{
				mailMessage.IsBodyHtml = true;
				mailMessage.Body = this.BodyHtmlText;
			}
			else if (this.BodyPlainText != string.Empty)
			{
				mailMessage.IsBodyHtml = false;
				mailMessage.Body = this.BodyPlainText;
			}
			foreach (object obj4 in this.Attachments)
			{
				Attachment attachment = (Attachment)obj4;
				Attachment attachment2 = new Attachment(new MemoryStream(attachment.GetData()), attachment.Name);
				try
				{
					attachment2.ContentType.Name = attachment.Name;
					attachment2.ContentType.MediaType = attachment.ContentType;
				}
				catch (FormatException)
				{
				}
				string[] array2 = attachment.Headers.a("Content-Type").RawBody.c().Split(new char[] { ':' }, 2);
				if (array2.Length > 1)
				{
					string text3 = array2[1].Trim();
					int num = text3.IndexOf("=?");
					if (num != -1)
					{
						int num2 = text3.Substring(num + 2).IndexOf('?');
						if (num2 != -1)
						{
							attachment2.NameEncoding = Encoding.GetEncoding(text3.Substring(num + 2, num2));
						}
					}
				}
				if (attachment.ContentID != string.Empty)
				{
					attachment2.ContentId = attachment.ContentID;
				}
				mailMessage.Attachments.Add(attachment2);
			}
			return mailMessage;
		}

		// Token: 0x06002C5D RID: 11357 RVA: 0x000D3358 File Offset: 0x000D2358
		private string a(MailMessage A_0, bool A_1)
		{
			string text = (A_1 ? "text/html" : "text/plain");
			foreach (AlternateView alternateView in A_0.AlternateViews)
			{
				if (alternateView.ContentType != null && alternateView.ContentType.MediaType != null && alternateView.ContentType.MediaType.ToLower() == text)
				{
					alternateView.ContentStream.Position = 0L;
					byte[] array = new byte[alternateView.ContentStream.Length];
					alternateView.ContentStream.Read(array, 0, array.Length);
					Encoding encoding = null;
					if (alternateView.ContentType.CharSet == null || alternateView.ContentType.CharSet == string.Empty)
					{
						encoding = Global.DefaultEncoding;
					}
					else
					{
						try
						{
							encoding = Encoding.GetEncoding(alternateView.ContentType.CharSet);
							this.Charset = alternateView.ContentType.CharSet;
						}
						catch (ArgumentException)
						{
							encoding = Global.DefaultEncoding;
						}
					}
					return encoding.GetString(array);
				}
			}
			return string.Empty;
		}

		/// <summary>
		/// Loads the message from <see cref="T:System.Net.Mail.MailMessage">System.Net.Mail.MailMessage</see> object.
		/// </summary>
		/// <param name="msg">A <see cref="T:System.Net.Mail.MailMessage">System.Net.Mail.MailMessage</see> object to load the message from.</param>
		// Token: 0x06002C5E RID: 11358 RVA: 0x000D349C File Offset: 0x000D249C
		public void ConvertFromSystemNetMail(MailMessage msg)
		{
			for (int i = this.Headers.Count - 1; i >= 0; i--)
			{
				this.Headers.RemoveAt(i);
			}
			for (int j = this.Attachments.Count - 1; j >= 0; j--)
			{
				this.Attachments.RemoveAt(j);
			}
			if (msg.Headers.Count > 0)
			{
				for (int k = 0; k < msg.Headers.Count; k++)
				{
					string key = msg.Headers.GetKey(k);
					foreach (string text in msg.Headers.GetValues(k))
					{
						this.Headers.Add(key, text, true);
					}
				}
			}
			else
			{
				if (msg.From != null)
				{
					this.From.AsString = msg.From.ToString();
				}
				this.To.AsString = msg.To.ToString();
				this.Cc.AsString = msg.CC.ToString();
				this.Bcc.AsString = msg.Bcc.ToString();
				this.Subject = msg.Subject;
				switch (msg.Priority)
				{
				case MailPriority.Normal:
					this.Priority = MailPriority.Normal;
					break;
				case MailPriority.Low:
					this.Priority = MailPriority.Low;
					break;
				case MailPriority.High:
					this.Priority = MailPriority.High;
					break;
				default:
					this.Priority = MailPriority.None;
					break;
				}
			}
			this.Charset = global::a.i.h.b(msg.BodyEncoding);
			if (msg.IsBodyHtml)
			{
				if (msg.Body == null || msg.Body == string.Empty)
				{
					this.BodyHtmlText = this.a(msg, true);
				}
				else
				{
					this.BodyHtmlText = msg.Body;
				}
			}
			else if (msg.Body == null || msg.Body == string.Empty)
			{
				this.BodyPlainText = this.a(msg, false);
			}
			else
			{
				this.BodyPlainText = msg.Body;
			}
			foreach (Attachment attachment in msg.Attachments)
			{
				this.Attachments.Add(attachment.ContentStream, attachment.Name, null, attachment.ContentType.MediaType, null, NewAttachmentOptions.None, MailTransferEncoding.Base64);
			}
			if (this.Headers["MIME-Version"] == null)
			{
				this.Headers.Add("MIME-Version", "1.0", true);
			}
			if (this.Headers["X-Mailer"] == null)
			{
				this.Headers.Add("X-Mailer", string.Format(CultureInfo.InvariantCulture, "MailBee.NET {0}", new object[] { this.Version }), true);
			}
			if (this.Headers["Content-Type"] == null)
			{
				if (this.BodyHtmlText != null && this.BodyHtmlText != string.Empty && this.p["text/html"] == null)
				{
					this.Headers.Add("Content-Type", "text/html", true);
					return;
				}
				this.Headers.Add("Content-Type", "text/plain", true);
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06002C5F RID: 11359 RVA: 0x000D37D4 File Offset: 0x000D27D4
		// (set) Token: 0x06002C60 RID: 11360 RVA: 0x000D37DC File Offset: 0x000D27DC
		internal string FolderToDelete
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

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06002C61 RID: 11361 RVA: 0x000D37E5 File Offset: 0x000D27E5
		// (set) Token: 0x06002C62 RID: 11362 RVA: 0x000D37ED File Offset: 0x000D27ED
		internal bool FolderToDeleteCreated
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

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06002C63 RID: 11363 RVA: 0x000D37F8 File Offset: 0x000D27F8
		// (set) Token: 0x06002C64 RID: 11364 RVA: 0x000D384B File Offset: 0x000D284B
		internal bool NeedToRebuild
		{
			get
			{
				if (this.o.NeedToRebuild)
				{
					this.i = true;
				}
				if ((!this.i || this.m == null) && this.m != null && this.m.NeedToRebuild)
				{
					this.i = true;
				}
				return this.i;
			}
			set
			{
				this.o.NeedToRebuild = value;
				this.m.NeedToRebuild = value;
				this.i = value;
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06002C65 RID: 11365 RVA: 0x000D386C File Offset: 0x000D286C
		// (set) Token: 0x06002C66 RID: 11366 RVA: 0x000D3874 File Offset: 0x000D2874
		internal bool NeedToReparse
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

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06002C67 RID: 11367 RVA: 0x000D387D File Offset: 0x000D287D
		// (set) Token: 0x06002C68 RID: 11368 RVA: 0x000D3885 File Offset: 0x000D2885
		internal ao RawBody
		{
			get
			{
				return this.k;
			}
			set
			{
				this.k = value;
				this.i = true;
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06002C69 RID: 11369 RVA: 0x000D3895 File Offset: 0x000D2895
		internal MimePart MimePart
		{
			get
			{
				this.i();
				return this.l;
			}
		}

		/// <summary>
		/// Gets the root MIME part of the message.  
		/// <seealso cref="M:MailBee.Mime.MimePart.GetAllParts" />
		/// </summary>
		/// <value>
		/// A <see cref="T:MailBee.Mime.MimePart" /> object containing the root MIME part of the message.
		/// </value>
		/// <remarks>
		/// <para>A mail message can be represented as a set of MIME parts which have headers, body, or sub-parts (if
		/// this MIME part is multi-part). For instance, a message which consists of the plain text only can be represented
		/// as a single MIME part (without any sub-parts).</para>
		/// <para>On the other hand, complex messages having attachments or alternative bodies can be represented as a tree structure.
		/// In this case, the given property gets the root MIME part which is associated with the message itself.</para>
		/// <para>To get all MIME parts of the message as an array rather than a tree, call <c>msg.MimePartTree.GetAllParts()</c> (assuming <c>msg</c>
		/// is <see cref="T:MailBee.Mime.MailMessage" /> instance).</para>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and displays the size of the root MIME part of the message in bytes.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load the message from file.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Docs\TestMail.eml");
		///
		/// 		// Display the size of root MIME part in bytes.
		/// 		Console.WriteLine(msg.MimePartTree.Size.ToString());
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Load the message from file.
		/// 		Dim msg As New MailMessage
		/// 		msg.LoadMessage("C:\Docs\TestMail.eml")
		///
		/// 		' Display the size of root MIME part in bytes.
		/// 		Console.WriteLine(msg.MimePartTree.Size.ToString())
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06002C6A RID: 11370 RVA: 0x000D38A3 File Offset: 0x000D28A3
		public MimePart MimePartTree
		{
			get
			{
				this.i();
				return this.l;
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06002C6B RID: 11371 RVA: 0x000D38B1 File Offset: 0x000D28B1
		internal MimePartCollection MimeParts
		{
			get
			{
				this.i();
				return this.m;
			}
		}

		/// <summary>
		/// Gets or sets the list of blind carbon copy (BCC) recipients of the message.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.QuickDownloadMessage(System.String,System.String,System.String,System.Int32,System.Int32)" />
		/// <seealso cref="P:MailBee.Mime.MailMessage.Cc" />
		/// </summary>
		/// <value>
		/// An <see cref="T:MailBee.Mime.EmailAddressCollection" /> object containing a collection of e-mail addresses
		/// of blind carbon copy recipients of the message. The default value is an empty collection.
		/// </value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// <para>To specify it as a string, set <c>msg.Bcc.AsString</c> value 
		/// (assuming <c>msg</c> is <see cref="T:MailBee.Mime.MailMessage" /> instance).
		/// Thus you can construct a list of BCC recipients as a string delimited with comma or semicolon.</para>
		/// Although the message is sent to all recipients which are set in <see cref="P:MailBee.Mime.MailMessage.Bcc" /> property,
		/// <i>BCC</i> field will not be included in the message header unless 
		/// <see cref="P:MailBee.Mime.MessageBuilderConfig.RemoveBccOnSend">MailMessage.Builder.RemoveBccOnSend</see> property is set to <b>false</b>.
		/// </remarks>
		/// <example>This sample loads the message from .EML file and displays the e-mail addresses of BCC recipients.
		/// <code lang="C#">
		/// using System;
		/// using MailBee.Mime;
		/// using MailBee.Pop3Mail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Quickly download the first message from the specified POP3 account
		/// 		MailMessage msg = Pop3.QuickDownloadMessage("pop3.mail.com", "dan_brown", "password", 1);
		///
		/// 		Console.WriteLine("The list of BCC recipients of the message:");
		///
		/// 		// For each BCC recipient...
		/// 		foreach (EmailAddress adr in msg.Bcc)
		/// 		{
		/// 			// ...show its e-mail address.
		/// 			Console.WriteLine(adr.Email);
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee.Mime
		/// Imports MailBee.Pop3Mail
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Quickly download the first message from the specified POP3 account
		/// 		Dim msg As MailMessage = Pop3.QuickDownloadMessage("pop3.mail.com", "dan_brown", "password", 1)
		///
		/// 		Console.WriteLine("The list of BCC recipients of the message:")
		///
		/// 		' For each BCC recipient...
		/// 		For Each adr As EmailAddress In msg.Bcc
		/// 			' ...show its e-mail address.
		/// 			Console.WriteLine(adr.Email)
		/// 		Next
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06002C6C RID: 11372 RVA: 0x000D38C0 File Offset: 0x000D28C0
		// (set) Token: 0x06002C6D RID: 11373 RVA: 0x000D3934 File Offset: 0x000D2934
		public EmailAddressCollection Bcc
		{
			get
			{
				this.i();
				Header header = this.Headers.a("Bcc");
				if (header == null)
				{
					header = new Header("Bcc", string.Empty);
					this.Headers.b(header);
				}
				if (header.AddressCollection == null)
				{
					header.AddressCollection = EmailAddressCollection.Parse(header.ValueRawBody.c());
					header.AddressCollection.RecipientsHeader = header;
				}
				return header.AddressCollection;
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				this.i();
				Header header = this.Headers.a("Bcc");
				if (header != null)
				{
					header.Value = value.ToString();
				}
				else
				{
					header = new Header("Bcc", value.ToString());
					this.Headers.b(header);
					header.AddressCollection = value;
					value.RecipientsHeader = header;
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Gets or sets the list of carbon copy (CC) recipients of the message.
		/// <seealso cref="T:MailBee.Mime.EmailAddressCollection" />
		/// <seealso cref="P:MailBee.Mime.MailMessage.Bcc" />
		/// </summary>
		/// <value>
		/// An <see cref="T:MailBee.Mime.EmailAddressCollection" /> object containing a collection of e-mail addresses
		/// of carbon copy recipients of the message. The default value is an empty collection.
		/// </value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// To specify <see cref="P:MailBee.Mime.MailMessage.Cc" /> as a string, set <c>msg.Cc.AsString</c> value 
		/// (assuming <c>msg</c> is <see cref="T:MailBee.Mime.MailMessage" /> instance).
		/// <para>If it's necessary to add some hidden recipients that should not be displayed in the mail message,
		/// the developer should use the <see cref="P:MailBee.Mime.MailMessage.Bcc" /> property.</para>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and displays the e-mail addresses of CC recipients.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load the message from file.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Docs\TestMail.eml");
		///
		/// 		Console.WriteLine("The list of CC recipients of the message:");
		///
		/// 		// For each carbon copy recipient...
		/// 		foreach (EmailAddress adr in msg.Cc)
		/// 		{
		/// 			// ...show e-mail address.
		/// 			Console.WriteLine(adr.Email);
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Load the message from file.
		/// 		Dim msg As New MailMessage
		/// 		msg.LoadMessage("C:\Docs\TestMail.eml")
		///
		/// 		Console.WriteLine("The list of CC recipients of the message:")
		///
		/// 		' For each carbon copy recipient...
		/// 		For Each adr As EmailAddress In msg.Cc
		/// 			' ...show e-mail address.
		/// 			Console.WriteLine(adr.Email)
		/// 		Next
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06002C6E RID: 11374 RVA: 0x000D39A8 File Offset: 0x000D29A8
		// (set) Token: 0x06002C6F RID: 11375 RVA: 0x000D3A1C File Offset: 0x000D2A1C
		public EmailAddressCollection Cc
		{
			get
			{
				this.i();
				Header header = this.Headers.a("Cc");
				if (header == null)
				{
					header = new Header("Cc", string.Empty);
					this.Headers.b(header);
				}
				if (header.AddressCollection == null)
				{
					header.AddressCollection = EmailAddressCollection.Parse(header.ValueRawBody.c());
					header.AddressCollection.RecipientsHeader = header;
				}
				return header.AddressCollection;
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				this.i();
				Header header = this.Headers.a("Cc");
				if (header != null)
				{
					header.Value = value.ToString();
				}
				else
				{
					header = new Header("Cc", value.ToString());
					this.Headers.b(header);
					header.AddressCollection = value;
					value.RecipientsHeader = header;
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Gets or sets the e-mail address of an entity which should receive the read confirmation message.
		/// <seealso cref="P:MailBee.Mime.MailMessage.ConfirmReceipt" />
		/// </summary>
		/// <value>
		/// A string containing the e-mail address of the entity which should receive the read confirmation message, or an
		/// empty string if no read confirmation is set.
		/// </value>
		/// <remarks>
		/// <p>
		/// The value of this property is taken from Disposition-Notification-To header. Usually it will contain the same e-mail address 
		/// as <see cref="P:MailBee.Mime.MailMessage.From" /> or <see cref="P:MailBee.Mime.MailMessage.ReplyTo" /> field.
		/// </p>
		/// <note>This property will not have effect if the e-mail client software of the recipient does not support this feature.</note>
		/// <p>
		/// To get or set the delivery confirmation, the developer should use <see cref="P:MailBee.Mime.MailMessage.ConfirmReceipt" /> property.
		/// </p>
		/// </remarks>
		/// <example>This sample downloads the first message from the specified POP3 account and displays the
		/// e-mail address of read confirmation recipient if any.
		/// <code lang="C#">
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		/// using System;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		///
		/// 		// Download the first mail message from the specified POP3 account.
		/// 		MailMessage msg = Pop3.QuickDownloadMessage("pop3.mail.com", "kathy1981", "password", 1);
		///
		/// 		// Show the e-mail address of recipient of the read confirmation message.
		/// 		if (msg.ConfirmRead != String.Empty)
		/// 		{
		/// 			Console.WriteLine("Send read confirmation to " + msg.ConfirmRead);
		/// 		}
		/// 		else
		/// 		{
		/// 			Console.WriteLine("There is no read confirmation recipient available");
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.Pop3Mail
		/// Imports System
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Download the first mail message from the specified POP3 account.
		/// 		Dim msg As MailMessage = Pop3.QuickDownloadMessage("pop3.mail.com", "kathy1981", "password", 1)
		///
		/// 		' Show the e-mail address of recipient of the read confirmation message.
		/// 		If msg.ConfirmRead &lt;&gt; String.Empty Then
		/// 			Console.WriteLine("Send read confirmation to " &amp; msg.ConfirmRead)
		/// 		Else
		/// 			Console.WriteLine("There is no read confirmation recipient available")
		/// 		End If
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06002C70 RID: 11376 RVA: 0x000D3A90 File Offset: 0x000D2A90
		// (set) Token: 0x06002C71 RID: 11377 RVA: 0x000D3AEC File Offset: 0x000D2AEC
		public string ConfirmRead
		{
			get
			{
				this.i();
				Header header = this.Headers.a("Disposition-Notification-To");
				if (header != null)
				{
					return this.f(header.Value);
				}
				header = this.Headers.a("X-Confirm-Reading-To");
				if (header != null)
				{
					return this.f(header.Value);
				}
				return string.Empty;
			}
			set
			{
				this.i();
				Header header = this.Headers.a("Disposition-Notification-To");
				if (header != null)
				{
					header.Value = value;
				}
				else
				{
					header = Header.a(string.Format("{0}: {1}", "Disposition-Notification-To", value));
					header.NeedToRebuild = true;
					this.Headers.b(header);
				}
				header = this.Headers.a("X-Confirm-Reading-To");
				if (header != null)
				{
					header.Value = value;
				}
				else
				{
					header = Header.a(string.Format("{0}: {1}", "X-Confirm-Reading-To", value));
					header.NeedToRebuild = true;
					this.Headers.b(header);
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Gets or sets the e-mail address of an entity which should receive the delivery confirmation message 
		/// (when the message gets into mailbox of the server).
		/// <seealso cref="P:MailBee.Mime.MailMessage.ConfirmRead" />
		/// <seealso cref="P:MailBee.SmtpMail.DeliveryNotificationOptions.NotifyCondition" />
		/// </summary>
		/// <value>
		/// A string containing the e-mail address of a person which should receive the delivery confirmation message, or an
		/// empty string if no delivery confirmation is set.
		/// </value>
		/// <remarks>
		/// <p>
		/// The value of this property is taken from Return-Receipt-To header. Usually (if set) it will contain the same e-mail address 
		/// as <see cref="P:MailBee.Mime.MailMessage.From" /> or <see cref="P:MailBee.Mime.MailMessage.ReplyTo" /> field.
		/// </p>
		/// <note>This property will not have effect if the e-mail server software of the recipient does not support this feature.</note>
		/// <para>Another method of requesting delivery receipt is using <c>mailer.DeliveryNotification.NotifyCondition = DsnNotifyCondition.Always</c> 
		/// (assuming <c>mailer</c> is an instance of <see cref="T:MailBee.SmtpMail.Smtp" /> class).</para>
		/// To get or set the read confirmation, the developer should use <see cref="P:MailBee.Mime.MailMessage.ConfirmRead" /> property.
		/// </remarks>
		/// <example>This sample creates new mail message, sets the e-mail address of delivery confirmation
		/// message recipient, and saves this message to disk.
		/// <code lang="C#">
		/// using MailBee;
		/// using MailBee.Mime;
		/// using System;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		MailMessage msg = new MailMessage();
		///
		/// 		// Set the e-mail address of confirmation message recipient.
		/// 		msg.ConfirmReceipt = "jdoe@domain.com";
		///
		/// 		// Save message to the specified .eml file.
		/// 		msg.SaveMessage(@"C:\Temp\MyMail.eml");
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports System
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Dim msg As New MailMessage
		///
		/// 		' Set the e-mail address of confirmation message recipient.
		/// 		msg.ConfirmReceipt = "jdoe@domain.com"
		///
		/// 		' Save message to the specified .eml file.
		/// 		msg.SaveMessage("C:\Temp\MyMail.eml")
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06002C72 RID: 11378 RVA: 0x000D3B94 File Offset: 0x000D2B94
		// (set) Token: 0x06002C73 RID: 11379 RVA: 0x000D3BD0 File Offset: 0x000D2BD0
		public string ConfirmReceipt
		{
			get
			{
				this.i();
				Header header = this.Headers.a("Return-Receipt-To");
				if (header != null)
				{
					return this.f(header.Value);
				}
				return string.Empty;
			}
			set
			{
				this.i();
				Header header = this.Headers.a("Return-Receipt-To");
				if (header != null)
				{
					header.Value = value;
				}
				else
				{
					header = Header.a(string.Format("{0}: {1}", "Return-Receipt-To", value));
					header.NeedToRebuild = true;
					this.Headers.b(header);
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Gets the content type of the message.
		/// </summary>
		/// <value>
		/// A string containing the content type of the mail message. The default value for a new message is <i>text/plain</i>.
		/// </value>
		/// <remarks>
		/// <para>The value of this property is taken from the <i>Content-Type</i> header.
		/// The typical content types are:
		/// <list type="bullet">
		/// <item><description>text/plain</description></item>
		/// <item><description>text/html</description></item>
		/// <item><description>text/calendar</description></item>
		/// <item><description>multipart/alternative</description></item>
		/// <item><description>multipart/mixed</description></item>
		/// <item><description>application/x-zip-compressed</description></item>
		/// </list>
		/// If the content-type is missing in the message being parsed, this property will return an empty string.</para>
		/// <para>You do not need to manually set the content-type of the message. It will be set automatically depending
		/// on the structure of the message (e.g. its text bodies and attachments).</para>
		/// </remarks>
		/// <example>This sample downloads the first message from the specified POP3 account and displays the content type
		/// of the message.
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
		/// 		// Quickly download the first message from the specified POP3 account
		/// 		MailMessage msg = Pop3.QuickDownloadMessage("pop3.mail.com", "dan_brown", "password", 1);
		///
		/// 		// Show the content type of the message.
		/// 		Console.WriteLine("Content type is " + msg.ContentType);
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Quickly download the first message from the specified POP3 account
		/// 		Dim msg As MailMessage = Pop3.QuickDownloadMessage("pop3.mail.com", "dan_brown", "password", 1)
		///
		/// 		' Show the content type of the message.
		/// 		Console.WriteLine("Content type is " &amp; msg.ContentType)
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06002C74 RID: 11380 RVA: 0x000D3C34 File Offset: 0x000D2C34
		public string ContentType
		{
			get
			{
				this.i();
				Header header = this.Headers.a("Content-Type");
				if (header != null)
				{
					return this.f(header.Value);
				}
				return string.Empty;
			}
		}

		/// <summary>
		/// Gets or sets the date and the time when the mail message was composed.
		/// <seealso cref="P:MailBee.Mime.MailMessage.DateReceived" />
		/// <seealso cref="M:MailBee.Mime.MailMessage.SetDateFromString(System.String)" />
		/// <seealso cref="P:MailBee.Mime.MessageBuilderConfig.SetDateOnSend" />
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeDateParsingException">A date parsing error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <value>
		/// The date when the mail message was composed. The default value is <see cref="F:System.DateTime.MinValue" />.
		/// </value>
		/// <remarks>
		/// <para>In the case when an existing message gets parsed, the value of this property is taken from Date header.</para>
		/// <para>
		/// Otherwise, if a new message is being sent or submitted to the pickup folder and <see cref="P:MailBee.Mime.MessageBuilderConfig.SetDateOnSend" />
		/// property is <b>true</b>, <see cref="P:MailBee.Mime.MailMessage.Date" /> value will be set to <see cref="P:System.DateTime.Now" /> directly at the moment of sending.
		/// </para>
		/// <para>
		/// On other hand, if <see cref="P:MailBee.Mime.MessageBuilderConfig.SetDateOnSend" /> property is set to <b>false</b>, the existing value of
		/// <see cref="P:MailBee.Mime.MailMessage.Date" /> header will be used. If it's <see cref="F:System.DateTime.MinValue" />, Date header will not be added to the message.
		/// </para>
		/// <para>When the message gets built without sending (for instance, when you save it into a file), <see cref="P:MailBee.Mime.MailMessage.Date" /> value is not changed.
		/// Thus, if you did not set it manually, no Date header will present in the resulting message.
		/// </para>
		/// <para>
		/// To set the date to the current date and time, you can use <c>msg.Date=DateTime.Now</c> (assuming <c>msg</c> is <see cref="T:MailBee.Mime.MailMessage" /> instance).
		/// </para>
		/// <para>
		/// You can also use <see cref="M:MailBee.Mime.MailMessage.SetDateFromString(System.String)" /> method to set Date header value from a string.
		/// </para>
		/// <para>
		/// To get the date when the message was delivered to the mailbox (rather than composed), use <see cref="P:MailBee.Mime.MailMessage.DateReceived" /> property.
		/// </para>
		/// <note>By default, all dates are adjusted to local timezone. To adjust to GMT (UTC) time, set <see cref="P:MailBee.Mime.MessageParserConfig.DatesAsUtc" />
		/// property of <see cref="P:MailBee.Mime.MailMessage.Parser" /> object to <b>true</b>.</note>
		/// <para>Reading this property by default won't allow out-of-range values in Date header (for instance, 79 seconds while 59 is the maximum for a valid value).
		/// You can, however, enable <see cref="P:MailBee.Global.FixBadDates" /> to let MailBee tolerate some not significant errors (can be useful if you sometimes get e-mails created
		/// by poorly-written mail programs or spam software).</para>
		/// </remarks>
		/// <example>
		/// <para>This sample loads the message from .EML file and changes the date and time when
		/// the message was composed. In the modified message, it will appear that the message was
		/// composed earlier today at midnight, not at the current moment.</para>
		/// <para>Then, the sample suppresses automatic setting the date and time to <see cref="P:System.DateTime.Now" />
		/// during sending, and sends the message.</para>
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load the message from file.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Docs\TestMail.eml");
		///
		/// 		// Set the date to the current date and 00-00 time.
		/// 		msg.Date = DateTime.Today;
		///
		/// 		// Suppress automatic setting Date to the current datetime
		/// 		// when the message gets sent.
		/// 		msg.Builder.SetDateOnSend = false;
		///
		/// 		// Send it.
		/// 		Smtp.QuickSend(msg);
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Load the message from file.
		/// 		Dim msg As New MailMessage
		/// 		msg.LoadMessage("C:\Docs\TestMail.eml")
		///
		/// 		' Set the date to the current date and 00-00 time.
		/// 		msg.Date = DateTime.Today
		///
		/// 		' Suppress automatic setting Date to the current datetime
		/// 		' when the message gets sent.
		/// 		msg.Builder.SetDateOnSend = False
		///
		/// 		' Send it.
		/// 		Smtp.QuickSend(msg)
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06002C75 RID: 11381 RVA: 0x000D3C70 File Offset: 0x000D2C70
		// (set) Token: 0x06002C76 RID: 11382 RVA: 0x000D3CF8 File Offset: 0x000D2CF8
		public DateTime Date
		{
			get
			{
				this.i();
				Header header = this.Headers.a("Date");
				if (header != null)
				{
					try
					{
						if (this.ab.DatesAsUtc)
						{
							return global::a.i.k.a(header.Value, global::a.i.g.b);
						}
						return global::a.i.k.a(header.Value, global::a.i.g.a);
					}
					catch (MailBeeDateParsingException ex)
					{
						this.y = ex.ErrorCode;
						if (this.ae)
						{
							throw;
						}
						return DateTime.MinValue;
					}
				}
				return DateTime.MinValue;
			}
			set
			{
				this.i();
				Header header = this.Headers.a("Date");
				if (header != null)
				{
					header.Value = global::a.i.k.a(value);
				}
				else
				{
					this.Headers.Add("Date", global::a.i.k.a(value), false);
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Gets or sets the date and the time when the mail message was sent.
		/// <seealso cref="P:MailBee.Mime.MailMessage.DateReceived" />
		/// <seealso cref="P:MailBee.Mime.MailMessage.Date" />
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeDateParsingException">A date parsing error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <value>
		/// The date when the mail message was sent. The default value is <see cref="F:System.DateTime.MinValue" />.
		/// </value>
		/// <remarks>This value is taken from "X-Date-Sent" header. It's not a standard header and most e-mails won't have it set.
		/// However, MailBee sets this header when you convert an e-mail from Outlook .MSG format into .EML format (using <see cref="T:MailBee.Outlook.MsgConvert" /> class).
		/// The same way, if you set this header, "Date Sent" value will appear in the resulting .MSG if you're doing .EML-to-.MSG conversion.</remarks>
		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06002C77 RID: 11383 RVA: 0x000D3D4C File Offset: 0x000D2D4C
		// (set) Token: 0x06002C78 RID: 11384 RVA: 0x000D3DD4 File Offset: 0x000D2DD4
		public DateTime DateSent
		{
			get
			{
				this.i();
				Header header = this.Headers.a("X-Date-Sent");
				if (header != null)
				{
					try
					{
						if (this.ab.DatesAsUtc)
						{
							return global::a.i.k.a(header.Value, global::a.i.g.b);
						}
						return global::a.i.k.a(header.Value, global::a.i.g.a);
					}
					catch (MailBeeDateParsingException ex)
					{
						this.y = ex.ErrorCode;
						if (this.ae)
						{
							throw;
						}
						return DateTime.MinValue;
					}
				}
				return DateTime.MinValue;
			}
			set
			{
				this.i();
				Header header = this.Headers.a("X-Date-Sent");
				if (header != null)
				{
					header.Value = global::a.i.k.a(value);
				}
				else
				{
					this.Headers.Add("X-Date-Sent", global::a.i.k.a(value), false);
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Gets or sets the Message-ID header of the message.
		/// <seealso cref="P:MailBee.Mime.MessageBuilderConfig.SetMessageIDOnSend" />
		/// </summary>
		/// <value>
		/// A string containing the Message-ID. For newly created messages,
		/// it's an empty string; for existing messages (received from mail servers, loaded from disk, etc),
		/// it's set from the Message-ID header value during parsing the message. 
		/// </value>
		/// <remarks>
		/// During sending the message or submitting it to the pickup folder, this property is set to
		/// a new unique value (unless <see cref="P:MailBee.Mime.MessageBuilderConfig.SetMessageIDOnSend">MailMessage.Builder.SetMessageIDOnSend</see> is <b>false</b>).
		/// <para>You can also set Message-ID manually using <see cref="M:MailBee.Mime.MailMessage.SetUniqueMessageID(System.String)" /> method.</para>
		/// <para>In MIME, Message-ID value is enclosed in angle brackets (&lt;&gt;). This property returns Message-ID value with angle brackets.
		/// Also, if you assign a new value without trailing angle brackets, they will be added to <see cref="P:MailBee.Mime.MailMessage.MessageID" /> value automatically.</para>
		/// <note>
		/// Message-ID (MID) is NOT the same as Unique-ID (UID) which is assigned to each message in the mailbox
		/// by the POP3 or IMAP4 server.
		/// </note>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and displays the Message-ID of this message.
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
		/// // Show the Message-ID.
		/// Console.WriteLine("The message ID is " + msg.MessageID);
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
		/// ' Show the Message-ID.
		/// Console.WriteLine("The message ID is " &amp; msg.MessageID)
		/// </code>
		/// </example>
		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06002C79 RID: 11385 RVA: 0x000D3E28 File Offset: 0x000D2E28
		// (set) Token: 0x06002C7A RID: 11386 RVA: 0x000D3E64 File Offset: 0x000D2E64
		public string MessageID
		{
			get
			{
				this.i();
				Header header = this.Headers.a("Message-ID");
				if (header != null)
				{
					return this.f(header.Value);
				}
				return string.Empty;
			}
			set
			{
				this.i();
				string text = value;
				if (!text.StartsWith("<") || !text.EndsWith(">"))
				{
					text = string.Format(CultureInfo.InvariantCulture, "<{0}>", new object[] { text });
				}
				Header header = this.Headers.a("Message-ID");
				if (header != null)
				{
					header.Value = text;
				}
				else
				{
					this.Headers.Add("Message-ID", text, false);
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Gets or sets the name of organization to which the sender of the message belongs.
		/// </summary>
		/// <value>
		/// A string containing the value of Organization header of the message. The default value is an empty string.
		/// </value>
		/// <example>This sample loads the message from .EML file and displays the name of the
		/// organization which sent this message.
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
		/// 		// Download the first mail message from the specified POP3 account.
		/// 		MailMessage msg = Pop3.QuickDownloadMessage("pop3.mail.com", "kathy1981", "password", 1);
		///
		/// 		// Display the name of organization which have sent the message.
		/// 		if (msg.Organization != String.Empty)
		/// 		{
		/// 			Console.WriteLine("The message was sent by " + msg.Organization);
		/// 		}
		/// 		else
		/// 		{
		/// 			Console.WriteLine("The message was sent by unknown organization or by person.");
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Download the first mail message from the specified POP3 account.
		/// 		Dim msg As MailMessage = Pop3.QuickDownloadMessage("pop3.mail.com", "kathy1981", "password", 1)
		///
		/// 		' Display the name of organization which have sent the message.
		/// 		If msg.Organization &lt;&gt; String.Empty Then
		/// 			Console.WriteLine("The message was sent by " &amp; msg.Organization)
		/// 		Else
		/// 			Console.WriteLine("The message was sent by unknown organization or by person.")
		/// 		End If
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06002C7B RID: 11387 RVA: 0x000D3EE4 File Offset: 0x000D2EE4
		// (set) Token: 0x06002C7C RID: 11388 RVA: 0x000D3F20 File Offset: 0x000D2F20
		public string Organization
		{
			get
			{
				this.i();
				Header header = this.Headers.a("Organization");
				if (header != null)
				{
					return this.f(header.Value);
				}
				return string.Empty;
			}
			set
			{
				this.i();
				Header header = this.Headers.a("Organization");
				if (header != null)
				{
					header.Value = value;
				}
				else
				{
					this.Headers.Add("Organization", value, false);
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Gets or sets the value of Sender header.
		/// </summary>
		/// <value>A string containing the value of Sender header of the message. The default value is an empty string.</value>
		/// <remarks>This is an optional header. It's sometimes used as an alternative to From in case
		/// if the message was sent from the address which differs from From address. If you want to specify the real sender's address,
		/// you can set this property for that.</remarks>
		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06002C7D RID: 11389 RVA: 0x000D3F6C File Offset: 0x000D2F6C
		// (set) Token: 0x06002C7E RID: 11390 RVA: 0x000D3FA8 File Offset: 0x000D2FA8
		public string Sender
		{
			get
			{
				this.i();
				Header header = this.Headers.a("Sender");
				if (header != null)
				{
					return this.f(header.Value);
				}
				return string.Empty;
			}
			set
			{
				this.i();
				Header header = this.Headers.a("Sender");
				if (header != null)
				{
					header.Value = value;
				}
				else
				{
					this.Headers.Add("Sender", value, false);
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Gets or sets the priority of the message.
		/// <seealso cref="P:MailBee.Mime.MailMessage.Importance" />
		/// </summary>
		/// <value>The message priority level, or <see cref="F:MailBee.Mime.MailPriority.None" /> if not set. The default value is <see cref="F:MailBee.Mime.MailPriority.None" />.</value>
		/// <remarks>
		/// <para>
		/// Different mail clients may set or interpret the priority settings differently while some of them may
		/// ignore it.
		/// </para>
		/// <para>
		/// The value of this property is taken from the X-Priority and X-MSMail-Priority headers.
		/// </para>
		/// </remarks>
		/// <example>This sample loads the message from .EML file, sets <see cref="F:MailBee.Mime.MailPriority.High" /> priority level for it, and sends this message.
		/// <code lang="C#">
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load the message from file.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Docs\TestMail.eml");
		///
		/// 		// Set the High priority level for the message.
		/// 		msg.Priority = MailPriority.High;
		///
		/// 		// Send it.
		/// 		Smtp.QuickSend(msg);
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Load the message from file.
		/// 		Dim msg As New MailMessage
		/// 		msg.LoadMessage("C:\Docs\TestMail.eml")
		///
		/// 		' Set the High priority level for the message.
		/// 		msg.Priority = MailPriority.High
		///
		/// 		' Send it.
		/// 		Smtp.QuickSend(msg)
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06002C7F RID: 11391 RVA: 0x000D3FF4 File Offset: 0x000D2FF4
		// (set) Token: 0x06002C80 RID: 11392 RVA: 0x000D4028 File Offset: 0x000D3028
		public MailPriority Priority
		{
			get
			{
				this.i();
				Header header = this.Headers.a("X-Priority");
				if (header != null)
				{
					return global::a.i.k.b(header.Value);
				}
				return MailPriority.None;
			}
			set
			{
				this.i();
				Header header = this.Headers.a("X-Priority");
				if (header != null)
				{
					header.Value = global::a.i.k.a(value, true);
				}
				else
				{
					this.Headers.Add("X-Priority", global::a.i.k.a(value, true), false);
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Gets the value of Return-Path header.
		/// <seealso cref="P:MailBee.Mime.MailMessage.TimeStamps" />
		/// </summary>
		/// <value>
		/// A string containing the e-mail address of the actual sender of the message.
		/// The default value is an empty string.
		/// </value>
		/// <remarks>
		/// <para>The mail server which transmitted the message may add this header to specify the email address of the original sender of the mail message.
		/// If the message was never sent, this property will contain an empty string. With <see cref="P:MailBee.Mime.MailMessage.TimeStamps" /> property (which represents Received headers),
		/// <see cref="P:MailBee.Mime.MailMessage.ReturnPath" /> provides trace route information about the message.</para>
		/// <para>You cannot set <see cref="P:MailBee.Mime.MailMessage.ReturnPath" /> directly (because it's set by the mail server, not by MailBee).
		/// However, if you need to send a message from the address different from <see cref="P:MailBee.Mime.MailMessage.From" /> address, you can
		/// pass it as <i>senderEmail</i> parameter value of <see cref="M:MailBee.SmtpMail.Smtp.Send(System.String,System.String)" /> method.
		/// In this case, the mail server will set Return-Path header to <i>senderEmail</i> value, not to
		/// <see cref="P:MailBee.Mime.MailMessage.From" /> value.</para>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and displays the email address of the originator of this message.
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
		/// // Show the return path of the message.
		/// Console.WriteLine("The return path is " + msg.ReturnPath);		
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
		/// ' Show the return path of the message.
		/// Console.WriteLine("The return path is " &amp; msg.ReturnPath)		
		/// </code>
		/// </example>
		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06002C81 RID: 11393 RVA: 0x000D4080 File Offset: 0x000D3080
		public string ReturnPath
		{
			get
			{
				this.i();
				Header header = this.Headers.a("Return-Path");
				if (header != null)
				{
					return this.f(header.Value);
				}
				return string.Empty;
			}
		}

		/// <summary>
		/// Gets or sets the subject of the message.
		/// </summary>
		/// <value>
		/// A string containing the subject of the message. The default value is an empty string.
		/// </value>
		/// <remarks>This value is taken from Subject header of the message.</remarks>
		/// <example>
		/// The sample is available in <see cref="T:MailBee.Mime.MailMessage" /> topic.
		/// </example>
		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06002C82 RID: 11394 RVA: 0x000D40BC File Offset: 0x000D30BC
		// (set) Token: 0x06002C83 RID: 11395 RVA: 0x000D40F8 File Offset: 0x000D30F8
		public string Subject
		{
			get
			{
				this.i();
				Header header = this.Headers.a("Subject");
				if (header != null)
				{
					return this.f(header.Value);
				}
				return string.Empty;
			}
			set
			{
				this.i();
				Header header = this.Headers.a("Subject");
				if (header != null)
				{
					header.Value = value;
				}
				else
				{
					this.Headers.Add("Subject", value, false);
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Gets or sets the e-mail addresses of the primary recipients of the mail message.
		/// </summary>
		/// <value>A reference to the collection of the e-mail addresses of the primary recipients of the mail message. The default value is an empty collection.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// <para>To specify this property as a string, set <c>msg.To.AsString</c> value (assuming <c>msg</c> is <see cref="T:MailBee.Mime.MailMessage" /> instance).</para>
		/// <para>To send a message, you should specify at least one recipient's e-mail address in <see cref="P:MailBee.Mime.MailMessage.To" />, <see cref="P:MailBee.Mime.MailMessage.Cc" />, or <see cref="P:MailBee.Mime.MailMessage.Bcc" /> property.
		/// It's possible, however, to send a mail message even if no recipients specified in the message itself using
		/// <see cref="M:MailBee.SmtpMail.Smtp.Send(System.String,System.String)">Smtp.Send</see> method.</para>
		/// <para>If you need to deal with international e-mail addresses (IDN domains), use <see cref="M:MailBee.Mime.EmailAddressCollection.FromIdnAddress" /> and <see cref="M:MailBee.Mime.EmailAddressCollection.ToIdnAddress" /> methods
		/// to convert e-mail addresses between human-readable and SMTP-safe formats.</para>
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Mime.MailMessage" /> topic.
		/// </example>
		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06002C84 RID: 11396 RVA: 0x000D4144 File Offset: 0x000D3144
		// (set) Token: 0x06002C85 RID: 11397 RVA: 0x000D41B8 File Offset: 0x000D31B8
		public EmailAddressCollection To
		{
			get
			{
				this.i();
				Header header = this.Headers.a("To");
				if (header == null)
				{
					header = new Header("To", string.Empty);
					this.Headers.b(header);
				}
				if (header.AddressCollection == null)
				{
					header.AddressCollection = EmailAddressCollection.Parse(header.ValueRawBody.c());
					header.AddressCollection.RecipientsHeader = header;
				}
				return header.AddressCollection;
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				this.i();
				Header header = this.Headers.a("To");
				if (header != null)
				{
					header.Value = value.ToString();
				}
				else
				{
					header = new Header("To", value.ToString());
					this.Headers.b(header);
					header.AddressCollection = value;
					value.RecipientsHeader = header;
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Gets or sets the details about the software which was used to create the message.
		/// </summary>
		/// <value>
		/// A string containing the information about the software which was used to create the message.
		/// By default, it's <i>MailBee.NET N</i>, where <i>N</i> - is <see cref="P:MailBee.Mime.MailMessage.Version" />.
		/// </value>
		/// <example>This sample loads the message from .EML file and displays the details of the software, which were used to create the message.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load the message from file.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Docs\TestMail.eml");
		///
		/// 		// Show the details of software which was used
		/// 		// to compose the message.
		/// 		Console.WriteLine("The mailer is " + msg.XMailer);
		/// 	}
		///
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Load the message from file.
		/// 		Dim msg As New MailMessage
		/// 		msg.LoadMessage("C:\Docs\TestMail.eml")
		///
		/// 		' Show the details of software which was used
		/// 		' to compose the message.
		/// 		Console.WriteLine("The mailer is " &amp; msg.XMailer)
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06002C86 RID: 11398 RVA: 0x000D422C File Offset: 0x000D322C
		// (set) Token: 0x06002C87 RID: 11399 RVA: 0x000D4268 File Offset: 0x000D3268
		public string XMailer
		{
			get
			{
				this.i();
				Header header = this.Headers.a("X-Mailer");
				if (header != null)
				{
					return this.f(header.Value);
				}
				return string.Empty;
			}
			set
			{
				this.i();
				Header header = this.Headers.a("X-Mailer");
				if (header != null)
				{
					header.Value = value;
				}
				else
				{
					this.Headers.Add("X-Mailer", value, false);
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Gets the actual message size on the mail server.
		/// <seealso cref="P:MailBee.Mime.MailMessage.Size" />
		/// </summary>
		/// <value>
		/// The actual message size in bytes.
		/// </value>
		/// <remarks>
		/// This property indicates the actual message size and may not be equal to the value
		/// of <see cref="P:MailBee.Mime.MailMessage.Size" /> property, which indicates the size of the received message.
		/// For instance, if only the message headers were received from mail server, <see cref="P:MailBee.Mime.MailMessage.Size" />
		/// property will contain the size of the message headers.
		/// However, <see cref="P:MailBee.Mime.MailMessage.SizeOnServer" /> property will still return
		/// the size of the entire message.
		/// </remarks>
		/// <example>
		/// The sample is available in <see cref="P:MailBee.Mime.MailMessage.Size" /> property overview.
		/// </example>
		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06002C88 RID: 11400 RVA: 0x000D42B2 File Offset: 0x000D32B2
		public int SizeOnServer
		{
			get
			{
				return this.n;
			}
		}

		// Token: 0x06002C89 RID: 11401 RVA: 0x000D42BA File Offset: 0x000D32BA
		internal void b(int A_0)
		{
			this.n = A_0;
		}

		/// <summary>
		/// Gets the <see cref="T:MailBee.Mime.AttachmentCollection" /> object containing the attachments of the mail message.
		/// </summary>
		/// <value>
		/// An <see cref="T:MailBee.Mime.AttachmentCollection" /> object containing all the attachments of the mail message. The default value is an empty collection.
		/// </value>
		/// <remarks>
		/// <para>Although <see cref="P:MailBee.Mime.MailMessage.Attachments" /> property itself is read-only, the collection it returns can be modified through its 
		/// <see cref="M:MailBee.Mime.AttachmentCollection.Add(MailBee.Mime.Attachment)" />, <see cref="M:MailBee.Mime.AttachmentCollection.Clear" />, 
		/// <see cref="M:MailBee.Mime.AttachmentCollection.Remove(System.String)" />, <see cref="M:MailBee.Mime.AttachmentCollection.RemoveAt(System.Int32)" /> and other methods.
		/// </para>
		/// The developer can iterate through this collection using <c>foreach</c> operator (<c>For Each</c> in Visual Basic), 
		/// access individual attachments using <see cref="P:MailBee.Mime.AttachmentCollection.Item(System.Int32)" /> property, or use <see cref="M:MailBee.Mime.AttachmentCollection.SaveAll(System.String)" /> 
		/// method to save all attachments into a folder with a single method call.
		/// </remarks>
		/// <example>
		/// The example is available in <see cref="T:MailBee.Mime.AttachmentCollection" /> topic.
		/// </example>
		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06002C8A RID: 11402 RVA: 0x000D42C3 File Offset: 0x000D32C3
		public AttachmentCollection Attachments
		{
			get
			{
				this.i();
				return this.o;
			}
		}

		/// <summary>
		/// Gets or sets the transfer encoding of the HTML body of the message.
		/// <seealso cref="M:MailBee.Mime.MailMessage.EncodeAllHeaders(System.Text.Encoding,MailBee.Mime.HeaderEncodingOptions)" />
		/// </summary>
		/// <value>The mail encoding (like Base64, 7-bit, etc) of the HTML body of the message.
		/// The default value for new messages is <see cref="F:MailBee.Mime.MailTransferEncoding.QuotedPrintable" />.</value>
		/// <example>The example is available in <see cref="T:MailBee.Mime.MailMessage" /> topic.
		/// </example>
		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06002C8B RID: 11403 RVA: 0x000D42D1 File Offset: 0x000D32D1
		// (set) Token: 0x06002C8C RID: 11404 RVA: 0x000D42F8 File Offset: 0x000D32F8
		public MailTransferEncoding MailTransferEncodingHtml
		{
			get
			{
				this.i();
				if (this.p.Html != null)
				{
					return this.p.Html.TransferEncoding;
				}
				return MailTransferEncoding.QuotedPrintable;
			}
			set
			{
				this.i();
				if (this.p.Html != null)
				{
					this.p.Html.TransferEncoding = value;
					if (this.m["text/html"] != null && this.m["text/html"].Headers["Content-Transfer-Encoding"] != null)
					{
						this.m["text/html"].Headers.a("Content-Transfer-Encoding").Value = global::a.i.h.a(this.p["text/html"].TransferEncoding);
					}
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Gets or sets the transfer encoding of the plain-text body of the message.
		/// <seealso cref="M:MailBee.Mime.MailMessage.EncodeAllHeaders(System.Text.Encoding,MailBee.Mime.HeaderEncodingOptions)" />
		/// </summary>
		/// <value>The mail encoding (like Base64, 7-bit, etc) of the plain-text body of the message.
		/// The default value for new messages is <see cref="F:MailBee.Mime.MailTransferEncoding.QuotedPrintable" />.</value>
		/// <example>The example is available in <see cref="T:MailBee.Mime.MailMessage" /> topic.
		/// </example>
		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06002C8D RID: 11405 RVA: 0x000D43A4 File Offset: 0x000D33A4
		// (set) Token: 0x06002C8E RID: 11406 RVA: 0x000D43CC File Offset: 0x000D33CC
		public MailTransferEncoding MailTransferEncodingPlain
		{
			get
			{
				this.i();
				if (this.p.Plain != null)
				{
					return this.p.Plain.TransferEncoding;
				}
				return MailTransferEncoding.QuotedPrintable;
			}
			set
			{
				this.i();
				if (this.p.Plain != null)
				{
					this.p.Plain.TransferEncoding = value;
					if (this.m["text/plain"] != null && this.m["text/plain"].Headers["Content-Transfer-Encoding"] != null)
					{
						this.m["text/plain"].Headers.a("Content-Transfer-Encoding").Value = global::a.i.h.a(this.p["text/plain"].TransferEncoding);
					}
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Gets or sets the HTML body of the message.
		/// <seealso cref="P:MailBee.Mime.MailMessage.BodyPlainText" />
		/// </summary>
		/// <value>
		/// A string containing the HTML body of the message, or an empty string if the message does not have an HTML body.
		/// </value>
		/// <remarks>
		/// If the mail message doesn't contain HTML-formatted body and it's desired to get it from plain text, 
		/// you should set <see cref="P:MailBee.Mime.MessageParserConfig.PlainToHtmlMode">MailMessage.Parser.PlainToHtmlMode</see> to <see cref="F:MailBee.Mime.PlainToHtmlAutoConvert.IfNoHtml" /> value.
		/// MailBee will generate HTML body automatically and you can then get it from <see cref="P:MailBee.Mime.MailMessage.BodyHtmlText" /> property as usually.
		/// <note><see cref="P:MailBee.Mime.MessageParserConfig.PlainToHtmlMode">MailMessage.Parser.PlainToHtmlMode</see> should be set before any property of <see cref="T:MailBee.Mime.MailMessage" /> object gets accessed and
		/// the message gets parsed. If message was already parsed, you will have to call <see cref="M:MailBee.Mime.MessageParserConfig.Apply">MailMessage.Parser.Apply</see> method to reparse it.</note>
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Mime.MailMessage" /> topic.
		/// </example>
		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06002C8F RID: 11407 RVA: 0x000D4478 File Offset: 0x000D3478
		// (set) Token: 0x06002C90 RID: 11408 RVA: 0x000D44AC File Offset: 0x000D34AC
		public string BodyHtmlText
		{
			get
			{
				this.i();
				if (this.p.Html != null)
				{
					return this.f(this.p.Html.Text);
				}
				return string.Empty;
			}
			set
			{
				this.i();
				if (this.p.Html == null)
				{
					this.p.Add(new TextBodyPart("text/html"));
					this.p.Html.TransferEncoding = MailTransferEncoding.QuotedPrintable;
				}
				this.p.Html.Text = value;
				this.p.Html.NeedToRebuild = true;
				this.i = true;
			}
		}

		/// <summary>
		/// Gets or sets the plain-text body of the message.
		/// <seealso cref="P:MailBee.Mime.MailMessage.BodyHtmlText" />
		/// </summary>
		/// <value>
		/// A string containing the plain-text message body, or an empty string if the message does not have a plain text body.
		/// </value>
		/// <remarks>
		/// In the case when mail message does not have plain-text body, you can generate it from 
		/// the HTML body using <see cref="M:MailBee.Mime.MailMessage.MakePlainBodyFromHtmlBody" /> method.
		/// <para>
		/// Alternatively, to make plain-text version of HTML body of an existing message, you should 
		/// set <see cref="P:MailBee.Mime.MessageParserConfig.HtmlToPlainMode">MailMessage.Parser.HtmlToPlainMode</see> property to <see cref="F:MailBee.Mime.HtmlToPlainAutoConvert.IfNoPlain" /> value. This property must be set
		/// BEFORE any property of the <see cref="T:MailBee.Mime.MailMessage" /> gets accessed.
		/// </para>
		/// <para>
		/// Or, for a new message (the one you're composing), to make the outgoing message contain the plain-text body,
		/// set <see cref="P:MailBee.Mime.MessageBuilderConfig.HtmlToPlainMode">MailMessage.Builder.HtmlToPlainMode</see>
		/// to <see cref="F:MailBee.Mime.HtmlToPlainAutoConvert.IfNoPlain" /> value. This property must be set BEFORE the message gets sent or saved to disk.
		/// </para>
		/// <para>If you deal with plain-text messages with no quoted-printable or base64 encoding and experience issues with
		/// wrapping long text lines, consider setting <see cref="P:MailBee.Global.UnwrappedLineLengthLimit" /> property to a bigger value.</para>
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Mime.MailMessage" /> topic.
		/// </example>
		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06002C91 RID: 11409 RVA: 0x000D451C File Offset: 0x000D351C
		// (set) Token: 0x06002C92 RID: 11410 RVA: 0x000D4550 File Offset: 0x000D3550
		public string BodyPlainText
		{
			get
			{
				this.i();
				if (this.p.Plain != null)
				{
					return this.f(this.p.Plain.Text);
				}
				return string.Empty;
			}
			set
			{
				this.i();
				if (this.p.Plain == null)
				{
					this.p.c(new TextBodyPart("text/plain"));
					this.p["text/plain"].TransferEncoding = MailTransferEncoding.QuotedPrintable;
				}
				this.p.Plain.Text = value;
				this.p.Plain.NeedToRebuild = true;
				this.i = true;
			}
		}

		/// <summary>
		/// Gets all the text bodies of the message.
		/// <seealso cref="P:MailBee.Mime.MailMessage.MimePartTree" />
		/// <seealso cref="P:MailBee.Mime.MailMessage.Attachments" />
		/// </summary>
		/// <value>A reference to the collection containing all the text parts of the message. The default value is an empty collection.</value>		
		/// <remarks>
		/// <para>All the MIME parts of the message (except of multipart parts which are just containers of another parts)
		/// either fall into <see cref="P:MailBee.Mime.MailMessage.Attachments" /> or <see cref="P:MailBee.Mime.MailMessage.BodyParts" /> collections.</para>
		/// <para>If <see cref="P:MailBee.Mime.MimePart.ContentType" /> of certain MIME part contains <i>text</i> string
		/// (for instance, it is <i>text/plain</i> or <i>text/html</i>) and this part is not attachment,
		/// this part of the message is considered to be a text part.</para>
		/// <para>If you need to get the list or the hierarchy of all MIME parts of the message, use
		/// <see cref="P:MailBee.Mime.MailMessage.MimePartTree" /> property.</para>
		/// </remarks>
		/// <example>
		/// The example is available in <see cref="T:MailBee.Mime.TextBodyPartCollection" /> topic.
		/// </example>
		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06002C93 RID: 11411 RVA: 0x000D45C5 File Offset: 0x000D35C5
		public TextBodyPartCollection BodyParts
		{
			get
			{
				this.i();
				return this.p;
			}
		}

		/// <summary>
		/// Gets or sets the name of the charset which was used to compose the message.
		/// <seealso cref="P:MailBee.Mime.TextBodyPart.Charset" />
		/// </summary>
		/// <value>A string containing the name of the charset which was used to compose the message, or an empty string
		/// if the charset is not specified. The default value for new messages is <i>utf-8</i>.</value>
		/// <remarks>
		/// <para>Every part of an e-mail message may have its own charset (although it's not recommended). E-mails composed with MailBee have the same
		/// charset value across the message (unless you manually specified different charsets of text parts using <see cref="P:MailBee.Mime.TextBodyPart.Charset">TextBodyPart.Charset</see> property).
		/// If text parts of the message (originally composed with another program and being parsed with MailBee now)
		/// have different charsets, <see cref="P:MailBee.Mime.MailMessage.Charset" /> property will return charset of the last text part of this message.</para>
		/// <para>For existing e-mail messages being parsed (rather than for new messages being composed) <see cref="P:MailBee.Mime.MailMessage.Charset" /> property value is not important
		/// for the developer because MailBee automatically converts the message content accordingly the charset information in the message and the application
		/// receives the already decoded content. In this case, <see cref="P:MailBee.Mime.MailMessage.Charset" /> property value has the informative feature only.</para>
		/// <para>However, when composing a new message (with international characters), you should specify the charset using <see cref="P:MailBee.Mime.MailMessage.Charset" /> property in case if you don't want UTF-8 encoding.
		/// Or, in rare cases, you will use <see cref="P:MailBee.Mime.TextBodyPart.Charset">TextBodyPart.Charset</see> property if you need different charset settings for different text parts.</para>
		/// <para>If <see cref="P:MailBee.Mime.MailMessage.Charset" /> is not specified, MailBee will use the following properties to determine encoding for string-to-byte and byte-to-string conversions:
		/// <list type="bullet">
		/// <item><description><see cref="P:MailBee.Mime.MessageParserConfig.EncodingDefault">MailMessage.Parser.EncodingDefault</see> property when parsing e-mail messages
		/// (received from the mail server, loaded from disk or memory, etc)</description></item>
		/// <item><description><see cref="P:MailBee.Mime.TextBodyPart.Charset">TextBodyPart.Charset</see> property when composing an e-mail message and building its source in MIME format</description></item>
		/// </list></para>
		/// <para>Setting <see cref="P:MailBee.Mime.MailMessage.Charset" /> property will overwrite <see cref="P:MailBee.Mime.TextBodyPart.Charset">TextBodyPart.Charset</see> values for all text parts of the message.
		/// But if you specified <see cref="P:MailBee.Mime.TextBodyPart.Charset">TextBodyPart.Charset</see> value for a certain text part AFTER <see cref="P:MailBee.Mime.MailMessage.Charset" /> had been set, that text part
		/// will retain the specified <see cref="P:MailBee.Mime.TextBodyPart.Charset">TextBodyPart.Charset</see> in the resulting message (while <see cref="P:MailBee.Mime.MailMessage.Charset" /> will be used for other text parts of the message).</para>
		/// <note>If any characters of the message contents are not defined in the specified charset, they will be replaced with "?" characters.</note>
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Mime.MailMessage" /> topic.
		/// </example>
		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06002C94 RID: 11412 RVA: 0x000D45D3 File Offset: 0x000D35D3
		// (set) Token: 0x06002C95 RID: 11413 RVA: 0x000D45E4 File Offset: 0x000D35E4
		public string Charset
		{
			get
			{
				this.i();
				return this.q;
			}
			set
			{
				this.i();
				if (value == null)
				{
					value = string.Empty;
				}
				this.q = value;
				foreach (object obj in this.p)
				{
					((TextBodyPart)obj).CharsetInternal = value;
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Gets the date and the time when the message was received by the server.
		/// <seealso cref="P:MailBee.Mime.MailMessage.Date" />
		/// </summary>
		/// <value>
		/// A <see cref="T:System.DateTime" /> value containing the date and time when the message was delivered into the mailbox (obtained from Received header) or <see cref="F:System.DateTime.MinValue" /> if no Received header is available in the message.
		/// The default value is <see cref="F:System.DateTime.MinValue" />.
		/// </value>
		/// <remarks>
		/// <para>
		/// For an existing message, this property value is taken from Received headers of this message. When a new message is created using MailBee or
		/// if the existing message does not contain any Received headers, this property will return <see cref="F:System.DateTime.MinValue" />.
		/// If the e-mail message contains several Received headers, then the most recent one will be used to obtain <see cref="P:MailBee.Mime.MailMessage.DateReceived" /> value.
		/// </para>
		/// <para>When downloading messages from IMAP server, it's more reliable to use
		/// <see cref="P:MailBee.ImapMail.Envelope.DateReceived">Envelope.DateReceived</see> instead.
		/// Date information is always available in an IMAP envelope while Received header may be missing in a message.</para>
		/// <para>
		/// To get or set the date when the message was composed, use <see cref="P:MailBee.Mime.MailMessage.Date" /> property.
		/// </para>
		/// <note>By default, all dates are adjusted to UTC (GMT) timezone. To adjust to local time, set <see cref="P:MailBee.Mime.MessageParserConfig.DatesAsUtc" />
		/// property of <see cref="P:MailBee.Mime.MailMessage.Parser" /> object to <b>true</b>.</note>
		/// </remarks>
		/// <example>This sample downloads the first message from the specified POP3 account and displays
		/// the date and time when this message was received by the POP3 server.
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
		/// 		// Download the first mail message from the specified POP3 account.
		/// 		MailMessage msg = Pop3.QuickDownloadMessage("mail.company.com", "bill", "secret", 1);
		///
		/// 		Console.WriteLine("This message was received at " + msg.DateReceived.ToString());
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Download the first mail message from the specified POP3 account.
		/// 		Dim msg As MailMessage = Pop3.QuickDownloadMessage("mail.company.com", "bill", "secret", 1)
		///
		/// 		Console.WriteLine("This message was received at " &amp; msg.DateReceived.ToString())
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06002C96 RID: 11414 RVA: 0x000D465C File Offset: 0x000D365C
		public DateTime DateReceived
		{
			get
			{
				this.i();
				if (this.af.Count > 0)
				{
					return this.af[0].Date;
				}
				return DateTime.MinValue;
			}
		}

		/// <summary>
		/// Gets or sets the e-mail address of the message sender.
		/// </summary>
		/// <value>An <see cref="T:MailBee.Mime.EmailAddress" /> object containing the e-mail address of the message sender.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// The value of this property is taken from From header.
		/// <para>To specify it as a string, set <c>msg.From.AsString</c> value (assuming <c>msg</c> is <see cref="T:MailBee.Mime.MailMessage" /> instance).</para>
		/// <para>If you need to deal with international e-mail addresses (IDN domains), use <see cref="M:MailBee.Mime.EmailAddress.FromIdnAddress" /> and <see cref="M:MailBee.Mime.EmailAddress.ToIdnAddress" /> methods
		/// to convert e-mail addresses between human-readable and SMTP-safe formats.</para>
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Mime.MailMessage" /> topic.
		/// </example>
		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06002C97 RID: 11415 RVA: 0x000D468C File Offset: 0x000D368C
		// (set) Token: 0x06002C98 RID: 11416 RVA: 0x000D4720 File Offset: 0x000D3720
		public EmailAddress From
		{
			get
			{
				this.i();
				Header header = this.Headers.a("From");
				if (header == null)
				{
					header = new Header("From", string.Empty);
					this.Headers.b(header);
				}
				if (header.Address == null)
				{
					EmailAddressCollection emailAddressCollection = EmailAddressCollection.Parse(header.ValueRawBody.c());
					if (emailAddressCollection.Count > 0)
					{
						header.Address = emailAddressCollection[0];
					}
					else
					{
						header.Address = new EmailAddress();
					}
					header.Address.EmailAddressHeader = header;
				}
				return header.Address;
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				this.i();
				Header header = this.Headers.a("From");
				if (header != null)
				{
					header.Value = value.ToString();
				}
				else
				{
					header = new Header("From", value.ToString());
					this.Headers.b(header);
					header.Address = value;
					value.EmailAddressHeader = header;
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Indicates if the message has any attachments.
		/// </summary>
		/// <value>
		/// <b>true</b> if the message has at least one attachment; otherwise, <b>false</b>.
		/// </value>
		/// <remarks>
		/// If only the headers of the message were received from the mail server, this property may not be 100% accurate.
		/// The developer should download the entire message to be sure if it really has any attachments or not.
		/// </remarks>
		/// <example>This sample downloads the message from the specified POP3 account and displays the number of
		/// the message attachments.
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
		/// 		// Download the first mail message from the specified POP3 account.
		/// 		MailMessage msg = Pop3.QuickDownloadMessage("pop3.mail.com", "kathy1981", "password", 1);
		///
		/// 		// Check if the mail message has any attachments and display the corresponding message.
		/// 		if (msg.HasAttachments)
		/// 		{
		/// 			Console.WriteLine("This message has " + msg.Attachments.Count.ToString() + " attachments");
		/// 		}
		/// 		else
		/// 		{
		/// 			Console.WriteLine("This message does not have any attachments");
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Download the first mail message from the specified POP3 account.
		/// 		Dim msg As MailMessage = Pop3.QuickDownloadMessage("pop3.mail.com", "kathy1981", "password", 1)
		///
		/// 		' Check if the mail message has any attachments and display the corresponding message.
		/// 		If msg.HasAttachments Then
		/// 			Console.WriteLine("This message has " &amp; msg.Attachments.Count.ToString() &amp; " attachments")
		/// 		Else
		/// 			Console.WriteLine("This message does not have any attachments")
		/// 		End If
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06002C99 RID: 11417 RVA: 0x000D4794 File Offset: 0x000D3794
		public bool HasAttachments
		{
			get
			{
				this.i();
				if (this.u)
				{
					return this.o.Count > 0;
				}
				return this.ContentType.ToLower().IndexOf("multipart/") != -1 && string.Compare(this.ContentType, "multipart/alternative", true) != 0;
			}
		}

		/// <summary>
		/// Gets or sets the importance of the message.
		/// <seealso cref="P:MailBee.Mime.MailMessage.Priority" />
		/// </summary>
		/// <value>
		/// The importance of the message, or <see cref="P:MailBee.Mime.MailMessage.Priority">None</see> if not specified. The default value is <see cref="P:MailBee.Mime.MailMessage.Priority">None</see>.
		/// </value>
		/// <remarks>
		/// <para>
		/// The importance of the message is taken from Importance header.
		/// </para>
		/// <para>
		/// To get or set the message priority (rather than the message importance), use
		/// <see cref="P:MailBee.Mime.MailMessage.Priority" /> property. It's common practice to set both <see cref="P:MailBee.Mime.MailMessage.Priority" /> and <see cref="P:MailBee.Mime.MailMessage.Importance" />
		/// properties. Some e-mail clients do not support Importance or Priority but still support
		/// one of these fields. Thus, if you specify both, all e-mail clients will be able to understand at least
		/// one of the fields.
		/// </para>
		/// </remarks>
		/// <example>This sample sends a message only if it's very important.
		/// <code lang="C#">
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load the message from file.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Docs\TestMail.eml");
		///
		/// 		// Send the message if it's very important.
		/// 		if (msg.Importance == MailPriority.Highest)
		/// 		{
		/// 			Smtp.QuickSend(msg);
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Load the message from file.
		/// 		Dim msg As New MailMessage
		/// 		msg.LoadMessage("C:\Docs\TestMail.eml")
		///
		/// 		' Send the message if it's very important.
		/// 		If msg.Importance = MailPriority.Highest Then
		/// 			Smtp.QuickSend(msg)
		/// 		End If
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06002C9A RID: 11418 RVA: 0x000D47F0 File Offset: 0x000D37F0
		// (set) Token: 0x06002C9B RID: 11419 RVA: 0x000D4824 File Offset: 0x000D3824
		public MailPriority Importance
		{
			get
			{
				this.i();
				Header header = this.Headers.a("Importance");
				if (header != null)
				{
					return global::a.i.k.b(header.Value);
				}
				return MailPriority.None;
			}
			set
			{
				this.i();
				Header header = this.Headers.a("Importance");
				if (header != null)
				{
					header.Value = global::a.i.k.a(value, false);
				}
				else
				{
					this.Headers.Add("Importance", global::a.i.k.a(value, false), false);
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Gets the index of the mail message stored on the mail server.
		/// </summary>
		/// <value>Gets the ordinal position of the mail message in the mailbox on the mail server (starting from 1),
		/// or 0 if this message was created from another source rather than received from the mail server.</value>
		/// <remarks>Use <see cref="P:MailBee.Mime.MailMessage.UidOnServer" /> property if you need to determine Unique-ID of the message rather
		/// than its ordinal position in the mailbox.</remarks>
		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06002C9C RID: 11420 RVA: 0x000D487A File Offset: 0x000D387A
		public int IndexOnServer
		{
			get
			{
				return this.s;
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06002C9D RID: 11421 RVA: 0x000D4882 File Offset: 0x000D3882
		// (set) Token: 0x06002C9E RID: 11422 RVA: 0x000D488A File Offset: 0x000D388A
		internal int IndexOnServerInternal
		{
			get
			{
				return this.s;
			}
			set
			{
				this.s = value;
			}
		}

		/// <summary>
		/// Gets Unique-ID (UID) of the message in the mailbox on the server.
		/// </summary>
		/// <value>
		/// Returns a null reference (<b>Nothing</b> in Visual Basic) if the message was not received from the mail server;
		/// if received from IMAP4 server, returns a long value (<see cref="T:System.Int64" />) containing positive 32bit value of
		/// IMAP4 UID, or -1 if UID could not be retrieved;
		/// if received from POP3 server, returns a string containing POP3 UID of this message, or a null reference if the UID value
		/// is not available.
		/// </value>
		/// <remarks>By default, MailBee does not download the list of POP3 UIDs unless any method which accesses UIDs
		/// (such as <see cref="M:MailBee.Pop3Mail.Pop3.GetMessageUids" />) is called. To make sure UIDs are downloaded,
		/// set <see cref="F:MailBee.Pop3Mail.Pop3InboxPreloadOptions.Uidl" /> flag in <see cref="P:MailBee.Pop3Mail.Pop3.InboxPreloadOptions" />
		/// property value prior to connecting to the POP3 server. However, some old POP3 servers do not support UIDs, and thus this property
		/// will still return null if UIDs are not supported by the server.
		/// <note>The developer should use type casting from <see cref="T:System.Object" /> when using this property.</note>
		/// </remarks>
		/// <example>
		/// This sample shows how to obtain UID values of two messages (one received from POP3 server while another - from IMAP4 server).
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // Assume msgPop3 and msgImap are MailMessage objects which already
		/// // have been received from POP3 and IMAP4 servers.
		/// string pop3Uid = (string)msgPop3.UidOnServer;
		/// long imapUid = (long)msgImap.UidOnServer;
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' Assume msgPop3 and msgImap are MailMessage objects which already
		/// ' have been received from POP3 and IMAP4 servers.
		/// Dim pop3UID As String = CType(msgPop3.UidOnServer, String)
		/// Dim imapUid As Long = CType(msgImap.UidOnServer, Long)
		/// </code>
		/// </example>
		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06002C9F RID: 11423 RVA: 0x000D4893 File Offset: 0x000D3893
		public object UidOnServer
		{
			get
			{
				return this.t;
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06002CA0 RID: 11424 RVA: 0x000D489B File Offset: 0x000D389B
		// (set) Token: 0x06002CA1 RID: 11425 RVA: 0x000D48A3 File Offset: 0x000D38A3
		internal object UidOnServerInternal
		{
			get
			{
				return this.t;
			}
			set
			{
				this.t = value;
			}
		}

		/// <summary>
		/// Indicates if the message is encrypted.
		/// <seealso cref="P:MailBee.Mime.MailMessage.IsSigned" />
		/// </summary>
		/// <value>
		/// <b>true</b> if the message is encrypted; otherwise, <b>false</b>.
		/// </value>
		/// <remarks>
		/// <para>Messages can also be signed with a digital signature. To check if a message is signed or not,
		/// use <see cref="P:MailBee.Mime.MailMessage.IsSigned" /> property. Note that you may also need to check <see cref="P:MailBee.Mime.MailMessage.IsSigned" /> property of the decrypted message
		/// because the original message will have only <see cref="P:MailBee.Mime.MailMessage.IsEncrypted" /> set but not <see cref="P:MailBee.Mime.MailMessage.IsSigned" /> in case if the signature is within
		/// the encrypted data (thus, it's required to decrypt the message first in order to tell if it has a digital signature).</para>
		/// <para>To operate with <see cref="P:MailBee.Mime.MailMessage.IsEncrypted" /> or <see cref="P:MailBee.Mime.MailMessage.IsSigned" /> messages, use <see cref="T:MailBee.Security.Smime" /> object.</para>
		/// </remarks>
		/// <example>This sample downloads a message from the POP3 server and reports whether this message is encrypted.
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
		/// 		// Download the first mail message from the specified POP3 account.
		/// 		MailMessage msg = Pop3.QuickDownloadMessage("pop3.mail.com", "kathy1981", "password", 1);
		///
		/// 		// Display the subject of the message if it's not encrypted.
		/// 		if (msg.IsEncrypted)
		/// 		{
		/// 			Console.WriteLine("The subject can not be displayed because the message is encrypted.");
		/// 		}
		/// 		else
		/// 		{
		/// 			Console.WriteLine("The message has the following subject:\r\n" + msg.Subject);
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Download the first mail message from the specified POP3 account.
		/// 		Dim msg As MailMessage = Pop3.QuickDownloadMessage("pop3.mail.com", "kathy1981", "password", 1)
		///
		/// 		' Display the subject of the message if it's not encrypted.
		/// 		If msg.IsEncrypted Then
		/// 			Console.WriteLine("The subject can not be displayed because the message is encrypted.")
		/// 		Else
		/// 			Console.WriteLine("The message has the following subject:" &amp; vbCrLf &amp; msg.Subject)
		/// 		End If
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06002CA2 RID: 11426 RVA: 0x000D48AC File Offset: 0x000D38AC
		public bool IsEncrypted
		{
			get
			{
				this.i();
				Header header = this.Headers.a("Content-Type");
				if (header != null && header.HeaderParameters != null)
				{
					global::a.i.n n = header.HeaderParameters.b("smime-type");
					if (n != null)
					{
						return n.c().ToLower() == "enveloped-data";
					}
				}
				string text = this.ContentType.ToLower();
				return text == "application/pkcs7-mime" || text == "application/x-pkcs7-mime";
			}
		}

		/// <summary>
		/// Indicates if the message was received completely.
		/// <seealso cref="P:MailBee.Mime.MailMessage.PartIndex" />
		/// <seealso cref="P:MailBee.Mime.MailMessage.PartCount" />
		/// <seealso cref="M:MailBee.Mime.MailMessage.AppendPartialMessage(MailBee.Mime.MailMessage)" />
		/// </summary>
		/// <value>
		/// <b>true</b> if the message is complete; otherwise, <b>false</b>.
		/// </value>
		/// <remarks>
		/// <para>If the e-mail message is not entire, the developer can use <see cref="P:MailBee.Mime.MailMessage.PartCount" /> property to examine whether the e-mail message
		/// is composite (i.e. actually consists of several messages which must be joined to get the complete message).
		/// To get the index of the part the message represents, use <see cref="P:MailBee.Mime.MailMessage.PartIndex" /> property.</para>
		/// <para>However, the message may be incomplete even if it's a normal message. For instance, if you downloaded only a message header
		/// from the mail server, the message will be incomplete too (you'll need to download the entire message to get it completely).</para>
		/// </remarks>
		/// <example>This sample gets the headers of the message and the first 10 lines of its body message from the POP3 server and determines whatever the message is entire, partial or
		/// incomplete. It will be partial if it's a composite message split into smaller ones, or it will be entire if the entire message body fits into 10 lines,
		/// or it will be incomplete if its body does not fit into 10 lines which have been downloaded.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.Pop3Mail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Download the first mail message from the specified POP3 account.
		/// 		MailMessage msg = Pop3.QuickDownloadMessage("mail.domain.com", "jdoe", "password", 1, 10);
		///
		/// 		// Check whatever the message is entire, partial,
		/// 		// or it was received incompletely.
		/// 		if (msg.IsEntire)
		/// 		{
		/// 			Console.WriteLine("The message was completely received");
		/// 		}
		/// 		else if (msg.PartCount &gt; 1)
		/// 		{
		/// 			Console.WriteLine(@"The message is partial (part index is " + 
		/// 				msg.PartIndex + ")");
		/// 		}
		/// 		else
		/// 		{
		/// 			Console.WriteLine(@"The message was not completely received 
		/// 				(the body is larger than 10 lines downloaded)");
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.Pop3Mail
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Download the first mail message from the specified POP3 account.
		/// 		Dim msg As MailMessage = Pop3.QuickDownloadMessage("mail.domain.com", "jdoe", "password", 1, 10)
		///
		/// 		' Check whatever the message is entire, partial,
		/// 		' or it was received incompletely.
		/// 		If msg.IsEntire Then
		/// 			Console.WriteLine("The message was completely received")
		/// 		ElseIf msg.PartCount &gt; 1 Then
		/// 			Console.WriteLine("The message is partial (part index is " &amp; _
		/// 				msg.PartIndex.ToString &amp; ")")
		/// 		Else
		/// 			Console.WriteLine("The message was not completely received " &amp; _
		/// 				"(the body is larger than 10 lines downloaded)")
		/// 		End If
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06002CA3 RID: 11427 RVA: 0x000D4937 File Offset: 0x000D3937
		public bool IsEntire
		{
			get
			{
				this.i();
				return this.u;
			}
		}

		// Token: 0x17000531 RID: 1329
		// (set) Token: 0x06002CA4 RID: 11428 RVA: 0x000D4945 File Offset: 0x000D3945
		internal bool IsEntireInternal
		{
			set
			{
				this.u = value;
			}
		}

		/// <summary>
		/// Indicates if the message has a digital signature.
		/// <seealso cref="P:MailBee.Mime.MailMessage.IsEncrypted" />
		/// </summary>
		/// <value>
		/// <b>true</b> if the message is signed with a digital signature; otherwise, <b>false</b>.
		/// </value>
		/// <remarks>
		/// If the message is also encrypted (<see cref="P:MailBee.Mime.MailMessage.IsEncrypted" /> is <b>true</b>), you can't usually tell if it's signed before you decrypt it.
		/// Thus, even if <see cref="P:MailBee.Mime.MailMessage.IsSigned" /> is <b>false</b>, you should decrypt the message first and then check <see cref="P:MailBee.Mime.MailMessage.IsSigned" /> of the decrypted message
		/// (available through <see cref="P:MailBee.Security.SmimeResult.DecryptedMessage" /> property of the <see cref="T:MailBee.Security.SmimeResult" /> object returned by <see cref="M:MailBee.Security.Smime.Decrypt(MailBee.Mime.MailMessage)" />
		/// or by <see cref="M:MailBee.Security.Smime.DecryptAndVerify(MailBee.Mime.MailMessage,MailBee.Security.MessageVerificationFlags)" /> method).
		/// </remarks>
		/// <example>This sample loads the message from .EML file and reports
		/// whether the message is signed.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		///
		/// 		// Load the message from file.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Docs\TestMail1.eml");
		///
		/// 		if (msg.IsSigned)
		/// 		{
		/// 			Console.WriteLine("The message is signed.");
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		///
		/// 		' Load the message from file.
		/// 		Dim msg As New MailMessage
		/// 		msg.LoadMessage("C:\Docs\TestMail1.eml")
		///
		/// 		If msg.IsSigned Then
		/// 			Console.WriteLine("The message is signed.")
		/// 		End If
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06002CA5 RID: 11429 RVA: 0x000D494E File Offset: 0x000D394E
		public bool IsSigned
		{
			get
			{
				if (this.v)
				{
					return true;
				}
				this.i();
				return Smime.b(this) || Smime.c(this);
			}
		}

		// Token: 0x06002CA6 RID: 11430 RVA: 0x000D4975 File Offset: 0x000D3975
		internal void z()
		{
			this.v = true;
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06002CA7 RID: 11431 RVA: 0x000D497E File Offset: 0x000D397E
		// (set) Token: 0x06002CA8 RID: 11432 RVA: 0x000D4986 File Offset: 0x000D3986
		internal bool AttachedSignatureVerified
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

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06002CA9 RID: 11433 RVA: 0x000D498F File Offset: 0x000D398F
		// (set) Token: 0x06002CAA RID: 11434 RVA: 0x000D4997 File Offset: 0x000D3997
		internal MessageVerificationFlags AttachedSignatureVerificationResult
		{
			get
			{
				return this.x;
			}
			set
			{
				this.x = value;
			}
		}

		/// <summary>
		/// Gets the code of the last occurred error.
		/// <seealso cref="T:MailBee.ErrorCodes" />
		/// <seealso cref="P:MailBee.Mime.MailMessage.ThrowExceptions" />
		/// </summary>
		/// <value>
		/// An integer value containing a numeric code of the last error, or the <see cref="F:MailBee.ErrorCodes.OK" />
		/// value if no errors occurred. The default value is <see cref="F:MailBee.ErrorCodes.OK" />.
		/// </value>
		/// <remarks>
		/// This property always contains the code of last occurred error (even if <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" />
		/// property is set to <b>true</b>).
		/// </remarks>
		/// <example>
		/// The example is available in <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> topic.
		/// </example>
		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06002CAB RID: 11435 RVA: 0x000D49A0 File Offset: 0x000D39A0
		public int LastResult
		{
			get
			{
				return this.y;
			}
		}

		/// <summary>
		/// Gets the <see cref="T:MailBee.Mime.MailMerge" /> object which can be used to perform mail merge using the current e-mail message as a template.
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)" />
		/// </summary>
		/// <value>
		/// A <see cref="T:MailBee.Mime.MailMerge" /> object which can be used to perform mail merge of the given <see cref="T:MailBee.Mime.MailMessage" /> object (acting as a template) with actual data.
		/// </value>
		/// <remarks>If you need to perform mail merge over database, it's easier to use <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)">Smtp.SendMailMerge</see> method.</remarks>
		/// <example>
		/// The example is available in <see cref="T:MailBee.Mime.MailMerge" /> topic.
		/// </example>
		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06002CAC RID: 11436 RVA: 0x000D49A8 File Offset: 0x000D39A8
		public MailMerge Merge
		{
			get
			{
				return this.z;
			}
		}

		/// <summary>
		/// Gets or sets the options which affect how the mail message is built by MailBee.
		/// <seealso cref="P:MailBee.Mime.MailMessage.Parser" />
		/// </summary>
		/// <value>
		/// A <see cref="T:MailBee.Mime.MessageBuilderConfig" /> object containing the options which affect how the mail message is built by MailBee.
		/// </value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// This property returns a reference to the instance of configuration class which allows the developer
		/// to tune how the mail message is being produced from the current values of the <see cref="T:MailBee.Mime.MailMessage" /> object
		/// into MIME format. Using this property, you can, for example, tell MailBee to automatically
		/// generate plain-text version of the message body if you supplied only the HTML version.
		/// </remarks>
		/// <example>
		/// The example is available in <see cref="T:MailBee.Mime.MessageBuilderConfig" /> topic.
		/// </example>
		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06002CAD RID: 11437 RVA: 0x000D49B0 File Offset: 0x000D39B0
		// (set) Token: 0x06002CAE RID: 11438 RVA: 0x000D49B8 File Offset: 0x000D39B8
		public MessageBuilderConfig Builder
		{
			get
			{
				return this.aa;
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				this.aa = value;
			}
		}

		/// <summary>
		/// Gets or sets the options which affect how the <see cref="T:MailBee.Mime.MailMessage" /> object is parsed.
		/// <seealso cref="P:MailBee.Mime.MailMessage.Builder" />
		/// </summary>
		/// <value>A <see cref="T:MailBee.Mime.MessageParserConfig" /> object containing the options which affect how the <see cref="T:MailBee.Mime.MailMessage" /> object is parsed.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// <para>
		/// This property provides access to such features as automatic creation of plain-text or HTML parts
		/// of the message, automatic saving of the message to disk, converting URLs to HTML links, etc.
		/// </para>
		/// <para>
		/// To set options which affect how the mail message is being built (for instance, when it gets sent or saved to disk),
		/// use the <see cref="P:MailBee.Mime.MailMessage.Builder" /> property.
		/// </para>
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Mime.MessageParserConfig" /> topic.</example>
		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06002CAF RID: 11439 RVA: 0x000D49CC File Offset: 0x000D39CC
		// (set) Token: 0x06002CB0 RID: 11440 RVA: 0x000D49D4 File Offset: 0x000D39D4
		public MessageParserConfig Parser
		{
			get
			{
				return this.ab;
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				this.ab = value;
				this.ab.Message = this;
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06002CB1 RID: 11441 RVA: 0x000D49F4 File Offset: 0x000D39F4
		internal string MessageFolder
		{
			get
			{
				return this.ab.WorkingFolder;
			}
		}

		/// <summary>
		/// Gets the number of parts of the composite message which is split into the several smaller mail messages.
		/// <seealso cref="P:MailBee.Mime.MailMessage.IsEntire" />
		/// <seealso cref="P:MailBee.Mime.MailMessage.PartIndex" />
		/// <seealso cref="M:MailBee.Mime.MailMessage.AppendPartialMessage(MailBee.Mime.MailMessage)" />
		/// </summary>
		/// <value>
		/// The number of parts of the composite message which is split into the several smaller mail messages.
		/// If the message is not split, the return value is 1. 
		/// </value>
		/// <remarks>
		/// <para>
		/// Splitting the messages into the several smaller parts is a common way of transmitting large messages which exceed
		/// the maximum message size that is allowed by the mail server. The developer can use the <see cref="M:MailBee.Mime.MailMessage.AppendPartialMessage(MailBee.Mime.MailMessage)" /> method
		/// to restore the entire original message from its smaller parts.
		/// </para>
		/// <para>
		/// Besides that, the developer can use the <see cref="P:MailBee.Mime.MailMessage.IsEntire" /> property to determine whatever a message was
		/// received completely and the <see cref="P:MailBee.Mime.MailMessage.PartIndex" /> property to get the index of partial message.
		/// </para>
		/// </remarks>
		/// <example>
		/// The example is available in <see cref="P:MailBee.Mime.MailMessage.IsEntire" /> property overview.
		/// </example>
		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06002CB2 RID: 11442 RVA: 0x000D4A01 File Offset: 0x000D3A01
		public int PartCount
		{
			get
			{
				this.i();
				return this.ac;
			}
		}

		/// <summary>
		/// Gets the index of the current part in the sequence of parts of a composite message.
		/// <seealso cref="P:MailBee.Mime.MailMessage.PartCount" />
		/// <seealso cref="P:MailBee.Mime.MailMessage.IsEntire" />
		/// <seealso cref="M:MailBee.Mime.MailMessage.AppendPartialMessage(MailBee.Mime.MailMessage)" />
		/// </summary>
		/// <value>
		/// The index of the current sub-message in the sequence of sub-messages of a composite message,
		/// which is split into several smaller ones. If the message is not a part of the composite message,
		/// the return value is 1. 
		/// </value>
		/// <remarks>
		/// The developer can use the <see cref="P:MailBee.Mime.MailMessage.PartCount" /> property to examine whatever mail message is composite
		/// or not and the <see cref="P:MailBee.Mime.MailMessage.IsEntire" /> property to determine if a message was received completely.
		/// </remarks>
		/// <example>
		/// The example is available in <see cref="P:MailBee.Mime.MailMessage.IsEntire" /> property overview.
		/// </example>
		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06002CB3 RID: 11443 RVA: 0x000D4A0F File Offset: 0x000D3A0F
		public int PartIndex
		{
			get
			{
				this.i();
				return this.ad;
			}
		}

		/// <summary>
		/// Gets the message header section exactly as it is contained in the message.
		/// <seealso cref="M:MailBee.Mime.MailMessage.GetMessageRawData" />
		/// </summary>
		/// <value>
		/// A string containing the full header of the message.
		/// </value>
		/// <remarks>
		/// To get the entire source of the message including its header and body sections, use <see cref="M:MailBee.Mime.MailMessage.GetMessageRawData" /> method.
		/// <note>In MIME, the header of the message constists of name-value pairs which are also called headers. <see cref="P:MailBee.Mime.MailMessage.RawHeader" />
		/// refers to the former (also known as "full header"). Similar reusage of the same term takes place for a body. In MIME, a body section
		/// is the remaining part of the message after the header section. It includes attachments and text bodies of a message.
		/// The entire source of the message (the header section and the body section) is often called raw body.
		/// </note>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and displays the raw header of this message.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// // Load the message from file.
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail1.eml");
		///
		/// Console.WriteLine(msg.RawHeader);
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
		/// msg.LoadMessage("C:\Docs\TestMail1.eml")
		///
		/// Console.WriteLine(msg.RawHeader)
		/// </code>
		/// </example>
		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06002CB4 RID: 11444 RVA: 0x000D4A20 File Offset: 0x000D3A20
		public string RawHeader
		{
			get
			{
				this.i();
				if (this.ab.HeadersAsHtml)
				{
					return global::a.i.b.k(this.f(this.Headers.RawHeaders.c()));
				}
				return this.f(this.Headers.RawHeaders.c());
			}
		}

		/// <summary>
		/// Gets or sets the references of the message.
		/// </summary>
		/// <value>
		/// A string containing the references of the message. The default value is an empty string.
		/// </value>
		/// <remarks>
		/// <para>The value of this property is taken from References header.</para>
		/// <para>This header usually contains a space-separated list of Message-ID values
		/// of all messages in a thread. However, building message threads using this header is not reliable
		/// since many e-mail clients do not support this mechanism.</para>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and displays the references of the message.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Data\example.eml");
		/// Console.WriteLine(msg.References);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Data\example.eml")
		/// Console.WriteLine(msg.References)
		/// </code>
		/// </example>
		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06002CB5 RID: 11445 RVA: 0x000D4A74 File Offset: 0x000D3A74
		// (set) Token: 0x06002CB6 RID: 11446 RVA: 0x000D4AB0 File Offset: 0x000D3AB0
		public string References
		{
			get
			{
				this.i();
				Header header = this.Headers.a("References");
				if (header != null)
				{
					return this.f(header.Value);
				}
				return string.Empty;
			}
			set
			{
				this.i();
				Header header = this.Headers.a("References");
				if (header != null)
				{
					header.Value = value;
				}
				else
				{
					this.Headers.Add("References", value, false);
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Gets or sets the list of the e-mail addresses where to send a reply to this message.
		/// <seealso cref="P:MailBee.Mime.MailMessage.ConfirmReceipt" />
		/// </summary>
		/// <value>
		/// A reference to the collection of e-mail addresses which are intended recipients of a reply to this message.
		/// The default value is an empty collection.
		/// </value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// <para>To specify it as a string, set <c>msg.ReplyTo.AsString</c> value (assuming <c>msg</c> is <see cref="T:MailBee.Mime.MailMessage" /> instance).</para>
		/// <para>This value is obtained from Reply-To header of the message. If you need to reply to a message which does not contain Reply-To header,
		/// send the reply to <see cref="P:MailBee.Mime.MailMessage.From" /> address.</para>
		/// </remarks>
		/// <example>This sample gets a message from POP3 server and sends autoresponse to its Reply-To address.
		/// <code lang="C#">
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Download the first mail message from the specified POP3 account.
		/// 		MailMessage msg = Pop3.QuickDownloadMessage("mail.company.com", "bill", "password", 1);
		///
		/// 		// Send the autoresponse message.
		/// 		Smtp.QuickSend("bill@company.com", msg.ReplyTo.ToString(), "Warning notification",
		/// 			"Since I'm currently on vacations, I'll reply your message after 01/08/06.");
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Download the first mail message from the specified POP3 account.
		/// 		Dim msg As MailMessage = Pop3.QuickDownloadMessage("mail.company.com", "bill", "password", 1)
		///
		/// 		' Send the autoresponse message.
		/// 		Smtp.QuickSend("bill@company.com", msg.ReplyTo.ToString, "Warning notification", _
		/// 			"Since I'm currently on vacations, I'll reply your message after 01/08/06.")
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06002CB7 RID: 11447 RVA: 0x000D4AFC File Offset: 0x000D3AFC
		// (set) Token: 0x06002CB8 RID: 11448 RVA: 0x000D4B70 File Offset: 0x000D3B70
		public EmailAddressCollection ReplyTo
		{
			get
			{
				this.i();
				Header header = this.Headers.a("Reply-To");
				if (header == null)
				{
					header = new Header("Reply-To", string.Empty);
					this.Headers.b(header);
				}
				if (header.AddressCollection == null)
				{
					header.AddressCollection = EmailAddressCollection.Parse(header.ValueRawBody.c());
					header.AddressCollection.RecipientsHeader = header;
				}
				return header.AddressCollection;
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				this.i();
				Header header = this.Headers.a("Reply-To");
				if (header != null)
				{
					header.Value = value.ToString();
				}
				else
				{
					header = new Header("Reply-To", value.ToString());
					this.Headers.b(header);
					header.AddressCollection = value;
					value.RecipientsHeader = header;
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Gets or sets the sensitivity of the message.
		/// </summary>
		/// <value>
		/// The sensitivity of the message, or <see cref="F:MailBee.Mime.MailSensitivity.None" /> if not set. The default value is <see cref="F:MailBee.Mime.MailSensitivity.None" />.
		/// </value>
		/// <remarks>
		/// <remarks>
		/// The value of this property is taken from Sensitivity header.
		/// </remarks>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and sets the private level of sensitivity of this message.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// ' Load the message from file.
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail1.eml");
		///
		/// msg.Sensitivity = MailSensitivity.Private;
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
		/// msg.LoadMessage("C:\Docs\TestMail1.eml")
		///
		/// msg.Sensitivity = MailSensitivity.Private
		/// </code>
		/// </example>
		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06002CB9 RID: 11449 RVA: 0x000D4BE4 File Offset: 0x000D3BE4
		// (set) Token: 0x06002CBA RID: 11450 RVA: 0x000D4C18 File Offset: 0x000D3C18
		public MailSensitivity Sensitivity
		{
			get
			{
				this.i();
				Header header = this.Headers.a("Sensitivity");
				if (header != null)
				{
					return global::a.i.k.c(header.Value);
				}
				return MailSensitivity.None;
			}
			set
			{
				this.i();
				Header header = this.Headers.a("Sensitivity");
				if (header != null)
				{
					header.Value = global::a.i.k.a(value);
				}
				else
				{
					this.Headers.Add("Sensitivity", global::a.i.k.a(value), false);
				}
				this.i = true;
			}
		}

		/// <summary>
		/// Gets the size of the message in bytes.
		/// <seealso cref="P:MailBee.Mime.MailMessage.SizeOnServer" />
		/// </summary>
		/// <value>
		/// The size of the message in bytes.
		/// </value>
		/// <remarks>
		/// If only the message headers were received from mail server, this property contains the size of these
		/// headers, but not of the entire message.
		/// To get the size of the entire message, use <see cref="P:MailBee.Mime.MailMessage.SizeOnServer" /> property.
		/// </remarks>
		/// <example>This sample downloads the message from the mail server (only the header and the first 10 lines of the body are downloaded)
		/// and checks if the message was received completely (and thus its body fits into 10 lines). 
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
		/// 		// Download the first mail message from the specified POP3 account.
		/// 		MailMessage msg = Pop3.QuickDownloadMessage("mail.domain.com", "jdoe", "password", 1, 10);
		///
		/// 		if (msg.Size == msg.SizeOnServer)
		/// 		{
		/// 			Console.WriteLine("The message was received completely");
		/// 		}
		/// 		else
		/// 		{
		/// 			Console.WriteLine(@"The message was not received completely
		/// 				(maybe only the message headers were received)");
		/// 		}
		/// 	}
		///
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Download the first mail message from the specified POP3 account.
		/// 		Dim msg As MailMessage = Pop3.QuickDownloadMessage("mail.domain.com", "jdoe", "password", 1, 10)
		///
		/// 		If msg.Size = msg.SizeOnServer Then
		/// 			Console.WriteLine("The message was received completely")
		/// 		Else
		/// 			Console.WriteLine("The message was not received completely" &amp; _
		/// 				"(maybe only the message headers were received)")
		/// 		End If
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06002CBB RID: 11451 RVA: 0x000D4C6C File Offset: 0x000D3C6C
		public int Size
		{
			get
			{
				this.h();
				return this.k.e();
			}
		}

		/// <summary>
		/// Gets or sets whether the <see cref="T:MailBee.Mime.MailMessage" /> object will throw exceptions on errors.
		/// <seealso cref="T:MailBee.MailBeeException" />
		/// <seealso cref="P:MailBee.Mime.MailMessage.LastResult" />
		/// </summary>
		/// <value>
		/// <b>true</b> if <see cref="T:MailBee.Mime.MailMessage" /> object will throw exceptions on errors; otherwise, <b>false</b>.
		/// The default value is <b>true</b>.
		/// </value>
		/// <remarks>
		/// <para>
		/// If this property is set to <b>true</b> and an error occurs, an exception derived from <see cref="T:MailBee.MailBeeException" /> is thrown.
		/// </para>
		/// <note>
		/// The code of the last occurred error is always contained in <see cref="P:MailBee.Mime.MailMessage.LastResult" /> property.
		/// The list of all error codes is available in <see cref="T:MailBee.ErrorCodes" /> class overview.
		/// <para>Even if this property is set to false, the exceptions which occur due to errors in MailBee usage 
		/// will still be thrown. Typical example of such errors is passing invalid arguments to methods.</para>
		/// </note>
		/// </remarks>
		/// <example>This sample simulates an error and exception by attempting to load a file with non-existent name.
		/// The first attempt is made with exceptions turned off, the second - with exceptions turned on.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		MailMessage msg = new MailMessage();
		///
		/// 		// Turn off exception handling.
		/// 		msg.ThrowExceptions = false;
		///
		/// 		// Generate an error.
		/// 		if (!msg.LoadMessage("Wrong Path"))
		/// 		{
		/// 			Console.WriteLine("Error occurred. Error code is " + msg.LastResult.ToString());
		/// 		}
		///
		/// 		// Turn on exception handling.
		/// 		msg.ThrowExceptions = true;
		///
		/// 		// The code below will throw an exception.
		/// 		try
		/// 		{
		/// 			msg.LoadMessage("Wrong Path");
		/// 		}
		/// 		catch (MailBeeException ex)
		/// 		{
		/// 			// But we catch it. We display the type of the exception. In your app,
		/// 			// you can check other useful properties such as Message or ErrorCode.
		/// 			Console.WriteLine("\r\nThe following exception was thrown:\r\n" + ex.GetType().ToString());
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Dim msg As New MailMessage
		///
		/// 		' Turn off exception handling.
		/// 		msg.ThrowExceptions = False
		///
		/// 		' Generate an error.
		/// 		If Not msg.LoadMessage("Wrong Path") Then
		/// 			Console.WriteLine("Error occurred. Error code is " &amp; msg.LastResult.ToString())
		/// 		End If
		///
		/// 		' Turn on exception handling.
		/// 		msg.ThrowExceptions = True
		///
		/// 		' Throw an exception.
		/// 		Try
		/// 			msg.LoadMessage("Wrong Path")
		/// 		Catch ex As MailBeeException
		/// 			' But we catch it. We display the type of the exception. In your app,
		/// 			' you can check other useful properties such as Message or ErrorCode.
		/// 			Console.WriteLine(vbCrLf &amp; "The following exception was thrown:" &amp; vbCrLf &amp; _
		/// 				ex.GetType().ToString())
		/// 		End Try
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06002CBC RID: 11452 RVA: 0x000D4C7F File Offset: 0x000D3C7F
		// (set) Token: 0x06002CBD RID: 11453 RVA: 0x000D4C87 File Offset: 0x000D3C87
		public bool ThrowExceptions
		{
			get
			{
				return this.ae;
			}
			set
			{
				this.ae = value;
				this.o.ThrowExceptionsInternal = value;
			}
		}

		/// <summary>
		/// Gets the collection of which represents the trace route of the message.
		/// <seealso cref="T:MailBee.Mime.TimeStamp" />
		/// </summary>
		/// <value>
		/// A reference to the collection which contains the list of entries added to the message
		/// by all mail gateways the message has passed through while being delivered. The default value is an empty collection.
		/// </value>
		/// <remarks>
		/// This collection is populated from Received headers of the message. They represent the route of delivery of the
		/// message from the sender to the recipient.
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Mime.TimeStamp" /> topic.
		/// </example>
		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06002CBE RID: 11454 RVA: 0x000D4C9C File Offset: 0x000D3C9C
		public TimeStampCollection TimeStamps
		{
			get
			{
				this.i();
				return this.af;
			}
		}

		/// <summary>
		/// Gets the current version of MailBee.NET Objects.
		/// <seealso cref="T:MailBee.Mime.MailMessage" />
		/// </summary>
		/// <value>
		/// A string containing the current version of MailBee.NET Objects (such as
		/// <i>major.minor.build.revision</i>).
		/// </value>
		/// <example>This sample creates the new message and displays the version of MailBee.NET Objects.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		MailMessage msg = new MailMessage();
		/// 		Console.WriteLine("You are using MailBee.NET Objects v" + msg.Version);
		/// 	}
		///
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Dim msg As New MailMessage
		/// 		Console.WriteLine("You are using MailBee.NET Objects v" &amp; msg.Version)
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06002CBF RID: 11455 RVA: 0x000D4CAA File Offset: 0x000D3CAA
		public string Version
		{
			get
			{
				return Global.Version;
			}
		}

		/// <summary>
		/// Gets the collection of the message headers.
		/// <seealso cref="P:MailBee.Mime.MailMessage.RawHeader" />
		/// </summary>
		/// <value>
		/// A <see cref="T:MailBee.Mime.HeaderCollection" /> object containing the headers of the message.
		/// </value>
		/// <remarks>
		/// <para>This property allows the developer to access any headers of the message, add new headers, or modify/delete existing ones.</para>
		/// <para>Use <see cref="P:MailBee.Mime.MailMessage.RawHeader" /> property to get the header section of the message as a string.</para>
		/// </remarks>
		/// <example>
		/// The example is available in <see cref="T:MailBee.Mime.Header" /> topic.
		/// </example>
		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06002CC0 RID: 11456 RVA: 0x000D4CB1 File Offset: 0x000D3CB1
		public HeaderCollection Headers
		{
			get
			{
				this.i();
				return this.l.Headers;
			}
		}

		/// <summary>
		/// Removes the temporary folders and files that are associated with the mail message.
		/// </summary>
		/// <remarks>
		/// If the <see cref="F:MailBee.Mime.MessageFolderBehavior.CreateAndDelete" /> option was turned on when the
		/// <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles" /> method was used, all temporary folders and files associated with the mail message
		/// will automatically be removed when <see cref="M:MailBee.Mime.MailMessage.Dispose" /> method gets called. Otherwise, nothing will happen.
		/// </remarks>
		// Token: 0x06002CC1 RID: 11457 RVA: 0x000D4CC4 File Offset: 0x000D3CC4
		public void Dispose()
		{
			this.b(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002CC2 RID: 11458 RVA: 0x000D4CD3 File Offset: 0x000D3CD3
		private void b(bool A_0)
		{
			if (!this.r)
			{
				this.a(A_0);
			}
			this.r = true;
		}

		// Token: 0x06002CC3 RID: 11459 RVA: 0x000D4CEE File Offset: 0x000D3CEE
		public MailMessage()
		{
			this.Reset();
		}

		// Token: 0x06002CC4 RID: 11460 RVA: 0x000D4D24 File Offset: 0x000D3D24
		internal MailMessage(byte[] A_0)
		{
			this.a(new ao(A_0));
		}

		// Token: 0x06002CC5 RID: 11461 RVA: 0x000D4D60 File Offset: 0x000D3D60
		internal MailMessage(ao A_0)
		{
			this.a(A_0);
		}

		// Token: 0x06002CC6 RID: 11462 RVA: 0x000D4D98 File Offset: 0x000D3D98
		internal MailMessage(ao A_0, bool A_1)
		{
			this.ab = new MessageParserConfig(this);
			this.Parser.ParseHeaderOnly = A_1;
			this.a(A_0);
		}

		// Token: 0x06002CC7 RID: 11463 RVA: 0x000D4DF4 File Offset: 0x000D3DF4
		~MailMessage()
		{
			this.b(false);
		}

		/// <summary>
		/// Adds a block of bytes to the source of the message.
		/// <seealso cref="M:MailBee.Mime.MailMessage.AppendPartialMessage(MailBee.Mime.MailMessage)" />
		/// </summary>
		/// <param name="nextChunk">A reference to the byte array containing a portion of message data.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="nextChunk" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// <para>This method can be used to assemble a message from smaller memory blocks (for instance, if the message is being
		/// read from the resource which cannot return all the data at once). However, since this method recreates the internal message data buffer on each call,
		/// it should be used only if the size of the data is not known until all the data received. If the size of the data is known
		/// from the very beginning, it's more effective to create a memory array of the required length, fill it with the data and then pass this array
		/// to <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.Byte[])" /> method. Or, if you're using streams, use <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.IO.Stream)" /> overload.</para>
		/// <para>To assembly a message which naturally comes as a series of smaller e-mail messages (also called partial messages), use
		/// <see cref="M:MailBee.Mime.MailMessage.AppendPartialMessage(MailBee.Mime.MailMessage)" /> method.</para>
		/// </remarks>
		/// <example>This sample demonstrates loading 1000 bytes of the message data from a file using a buffer of a fixed length (100 bytes). It's assumed the file
		/// is at least 1000 bytes in size.
		/// <note>
		/// <para>In real world applications, it's easier to load a message from a file/stream/memory using <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" /> method and its overloads.</para>
		/// <para>Also, real world apps shouldn't rely on the fact that <see cref="M:System.IO.FileStream.Read(System.Byte[],System.Int32,System.Int32)">FileStream.Read</see> method of .NET framework always returns the requested number of bytes.
		/// They should rather check its return value and repeat reading attempt if the number of bytes read was less than requested. The code snippet in
		/// <see cref="M:System.IO.FileStream.Read(System.Byte[],System.Int32,System.Int32)">FileStream.Read</see> topic in MSDN shows how this can be done.</para>
		/// </note>
		/// <code lang="C#">
		/// using System;
		/// using System.IO;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		MailMessage msg = new MailMessage();
		/// 		string filename = @"C:\Docs\TestMail.eml";
		///
		/// 		// Open the file for reading.
		/// 		using (FileStream fs = new FileStream(filename, FileMode.Open))
		/// 		{
		/// 			// Create a 100 bytes buffer.
		/// 			byte[] bytes = new byte[100];
		///
		/// 			for (int i = 0; i &lt; 10; i++)
		/// 			{
		/// 				// Read a portion of data (100 bytes) from the file and append it to the message source.
		/// 				fs.Read(bytes, i * bytes.Length, bytes.Length);
		/// 				msg.AppendChunk(bytes);
		/// 			}
		/// 		}
		///
		/// 		// The message will be parsed at this point (when we access any of its properties).
		/// 		Console.WriteLine(msg.Subject);
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports System.IO
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Dim msg = New MailMessage
		/// 		Dim filename As String = "C:\Docs\TestMail1.eml"
		///
		/// 		Dim fs As FileStream
		/// 		Try
		/// 			' Open the file for reading.
		/// 			fs = New FileStream(filename, FileMode.Open)
		///
		/// 			' Create a 100 bytes buffer.
		/// 			Dim bytes As Byte()
		/// 			ReDim bytes(100)
		///
		/// 			For i As Integer = 1 To 10
		/// 				' Read a portion of data (100 bytes) from the file and append it to the message source.
		/// 				fs.Read(bytes, i * bytes.Length, bytes.Length)
		/// 				msg.AppendChunk(bytes)
		/// 			Next
		/// 		Finally
		/// 			If Not fs Is Nothing Then
		/// 				fs.Close()
		/// 			End If
		/// 		End Try
		///
		/// 		' The message will be parsed at this point (when we access any of its properties).
		/// 		Console.WriteLine(msg.Subject)
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06002CC8 RID: 11464 RVA: 0x000D4E24 File Offset: 0x000D3E24
		public void AppendChunk(byte[] nextChunk)
		{
			if (nextChunk == null)
			{
				this.y = 21;
				throw new MailBeeInvalidArgumentException(this.y);
			}
			this.y = 0;
			this.NeedToRebuild = false;
			byte[] array = new byte[this.k.e() + nextChunk.Length];
			Buffer.BlockCopy(this.k.c(), 0, array, 0, this.k.e());
			Buffer.BlockCopy(nextChunk, 0, array, this.k.e(), nextChunk.Length);
			this.k = new ao(array);
			this.j = true;
		}

		/// <summary>
		/// Adds the specified partial message to this message.
		/// <seealso cref="P:MailBee.Mime.MailMessage.PartIndex" />
		/// <seealso cref="P:MailBee.Mime.MailMessage.PartCount" />
		/// <seealso cref="P:MailBee.Mime.MailMessage.IsEntire" />
		/// </summary>
		/// <param name="nextPart">A portion of the message as another <see cref="T:MailBee.Mime.MailMessage" /> object.</param>
		/// <returns><b>true</b> if the partial message which was appended was the last one required; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="nextPart" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic) or not a partial message.</exception>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">The message is not partial, so another partial message can't be added to it.</exception>
		/// <remarks>
		/// <para>Some mail client programs can split large messages into a number of smaller messages before sending
		/// and then send these smaller e-mails separately. This technique was used to overcome limitations of
		/// maximum size of a message which existed on some mail servers. Nowadays, this practice is not used but MailBee is still capable
		/// of parsing such messages. To assembly a message from its parts (they have <i>message/partial</i> in their <see cref="P:MailBee.Mime.MailMessage.ContentType" />),
		/// you should get the first part (having <see cref="P:MailBee.Mime.MailMessage.PartIndex" /> set to 1), and append the remaining messages in the correct
		/// order (with <see cref="P:MailBee.Mime.MailMessage.PartIndex" /> set to 2, 3, etc) using <see cref="M:MailBee.Mime.MailMessage.AppendPartialMessage(MailBee.Mime.MailMessage)" /> until it returns <b>true</b>.
		/// <see cref="M:MailBee.Mime.MailMessage.AppendPartialMessage(MailBee.Mime.MailMessage)" /> returns <b>true</b> when you append a message having <see cref="P:MailBee.Mime.MailMessage.PartIndex" /> equal to <see cref="P:MailBee.Mime.MailMessage.PartCount" />.</para>
		/// <para>Use <see cref="P:MailBee.Mime.MailMessage.PartCount" /> property to determine if the mail message is split
		/// (and so it's needed to get the remaining parts and join them with <see cref="M:MailBee.Mime.MailMessage.AppendPartialMessage(MailBee.Mime.MailMessage)" /> method).</para>
		/// <para>
		/// Use <see cref="P:MailBee.Mime.MailMessage.PartIndex" /> property to obtain the index of the message so that you would be able to pass
		/// the messages to be appended by <see cref="M:MailBee.Mime.MailMessage.AppendPartialMessage(MailBee.Mime.MailMessage)" /> method in proper order (from 1 to <see cref="P:MailBee.Mime.MailMessage.PartCount" />).
		/// </para>
		/// </remarks>
		/// <example>This sample assemblies the message from 4 partial messages. It loads the first portion
		/// and then calls <see cref="M:MailBee.Mime.MailMessage.AppendPartialMessage(MailBee.Mime.MailMessage)" /> for the remaining 3 portions.
		/// <code lang="C#">
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		MailMessage newMsg = new MailMessage();
		/// 		MailMessage partialMsg = new MailMessage();
		/// 		newMsg.LoadMessage(@"C:\Docs\splitmail\1of4.eml");
		///
		/// 		// Append 3 partial messages that are loaded from disk.
		/// 		for (int i = 2; i &lt;= 4; i++)
		/// 		{
		/// 			partialMsg.LoadMessage(string.Format(@"C:\Docs\splitmail\{0}of4.eml", i));
		/// 			newMsg.AppendPartialMessage(partialMsg);
		/// 		}
		///
		/// 		// Save the entire message to disk.
		/// 		newMsg.SaveMessage(@"C:\Temp\entire.eml");
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Dim newMsg = New MailMessage
		/// 		Dim partialMsg = New MailMessage
		/// 		newMsg.LoadMessage("C:\Docs\splitmail\1of4.eml")
		///
		/// 		' Append 3 partial messages that are loaded from disk.
		/// 		For i As Integer = 2 To 4
		/// 			partialMsg.LoadMessage(String.Format("C:\Docs\splitmail\{0}of4.eml", i))
		/// 			newMsg.AppendPartialMessage(partialMsg)
		/// 		Next
		///
		/// 		' Save the entire message to disk.
		/// 		newMsg.SaveMessage("C:\Temp\entire.eml")
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06002CC9 RID: 11465 RVA: 0x000D4EB4 File Offset: 0x000D3EB4
		public bool AppendPartialMessage(MailMessage nextPart)
		{
			if (nextPart == null)
			{
				this.y = 21;
				throw new MailBeeInvalidArgumentException(this.y);
			}
			if (string.Compare(nextPart.ContentType, "message/partial", true) != 0)
			{
				this.y = 20;
				throw new MailBeeInvalidArgumentException(this.y);
			}
			if (string.Compare(this.ContentType, "message/partial", true) != 0)
			{
				this.y = 11;
				throw new MailBeeInvalidStateException(this.y);
			}
			this.y = 0;
			this.AppendChunk(nextPart.MimePartTree.PartValueAsBytes);
			this.ad = nextPart.PartIndex;
			this.ac = nextPart.PartCount;
			if (this.ad == this.ac)
			{
				this.a(MimePart.a(this.RawBody, this).PartValue);
				return true;
			}
			return false;
		}

		/// <summary>
		/// Removes the specified elements from the message.
		/// <seealso cref="M:MailBee.Mime.MailMessage.Reset" />
		/// </summary>
		/// <param name="elements">A set of <see cref="T:MailBee.Mime.MessageElements" /> flags specifying which elements should be removed from the message.</param>
		/// <remarks>
		/// <para>To clear the entire message (i.e. to reset all its properties to default values), the developer should use <see cref="M:MailBee.Mime.MailMessage.Reset" /> method.</para>
		/// <para>To clear raw body of the message, you can use <c>Msg.Clear(MessageElements.RawBody)</c> call. This is useful if you already received an e-mail and parsed it.
		/// If you have no plans to further access the raw data of the e-mail (e.g. write the e-mail into .EML file), you do not need the raw body data
		/// (which might be very large), and can free it. However, if you then call and method or property which operates on the raw body (such as <see cref="P:MailBee.Mime.MailMessage.Size" /> property),
		/// the message will be rebuilt and the raw body regenerated. Be sure to call all such properties and methods BEFORE clearing the raw body.</para>
		/// <para>Another purpose of <c>Msg.Clear(MessageElements.RawBody)</c> is after sending a very large e-mail. For instance, you're sending multiple very large e-mails
		/// and want to have as much free memory as possible before every e-mail gets built to avoid out-of-memory issues. You can use <see cref="M:MailBee.Mime.MailMessage.Reset" /> method and then call
		/// <see cref="M:System.GC.Collect(System.Int32)" /> (<c>GC.Collect</c>) but this will also remove all the attachments and other parts of the message. In case if you want to send the same attachments
		/// in multiple e-mails, this would degrade performance. With <c>Msg.Clear(MessageElements.RawBody)</c> you can preserve the attachments already loaded
		/// and free only the generated raw message data.</para>
		/// </remarks>
		/// <example>This sample downloads the message from the specified POP3 account, removes all message attachments and recipients
		/// (other data is not removed), and saves this message to disk.
		/// <code lang="C#">
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Download the first mail message from the specified POP3 account.
		/// 		MailMessage msg = Pop3.QuickDownloadMessage("pop.mail.com", "kathy", "password", 1);
		///
		/// 		// Remove all attachments and recipients from the message and save this message to disk.
		/// 		msg.Clear(MessageElements.Attachments | MessageElements.Recipients);
		/// 		msg.SaveMessage(@"C:\Temp\msg.eml");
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
		/// 		' Download the first mail message from the specified POP3 account.
		/// 		Dim msg As MailMessage = Pop3.QuickDownloadMessage("pop.mail.com", "kathy", "password", 1)
		///
		/// 		' Remove all attachments and recipients from the message and save this message to disk.
		/// 		msg.Clear(MessageElements.Attachments Or MessageElements.Recipients)
		/// 		msg.SaveMessage("C:\Temp\msg.eml")
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06002CCA RID: 11466 RVA: 0x000D4F80 File Offset: 0x000D3F80
		public void Clear(MessageElements elements)
		{
			this.y = 0;
			this.i();
			if ((elements & MessageElements.Attachments) == MessageElements.Attachments)
			{
				this.o.Clear();
			}
			if ((elements & MessageElements.CustomHeaders) == MessageElements.CustomHeaders)
			{
				this.Headers.RemoveCustomHeaders();
			}
			if ((elements & MessageElements.Recipients) == MessageElements.Recipients)
			{
				Header header = this.Headers.a("To");
				if (header != null && header.AddressCollection != null)
				{
					header.AddressCollection.Clear();
				}
				header = this.Headers.a("Bcc");
				if (header != null && header.AddressCollection != null)
				{
					header.AddressCollection.Clear();
				}
				header = this.Headers.a("Cc");
				if (header != null && header.AddressCollection != null)
				{
					header.AddressCollection.Clear();
				}
			}
			if ((elements & MessageElements.RouteHeaders) == MessageElements.RouteHeaders)
			{
				this.Headers.RemoveRouteHeaders();
			}
			if ((elements & MessageElements.RawBody) == MessageElements.RawBody)
			{
				this.k = new ao(new byte[0]);
				this.NeedToRebuild = true;
			}
		}

		/// <summary>
		/// Creates a copy of the message.
		/// </summary>
		/// <returns>A <see cref="T:MailBee.Mime.MailMessage" /> object which represents the cloned message.</returns>
		/// <remarks>
		/// The deep clone is performed, that means the fully independent copy of the message is created and there
		/// are no shared objects between the original message and its copy.
		/// </remarks>
		/// <example>This sample demostrates that the message copy created by this method has its own copies of all internal objects.
		/// For instance, their <see cref="P:MailBee.Mime.MailMessage.Attachments" /> collections are another objects, not just two references to the same object.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load the message from file.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Docs\TestMail.eml");
		///
		/// 		MailMessage newMsg = msg;
		/// 		MailMessage clonedMsg = msg.Clone();
		///
		/// 		// Check if the attachments of two messages are equal
		/// 		// and display the corresponding notification.
		/// 		if (msg.Attachments == newMsg.Attachments)
		/// 		{
		/// 			Console.WriteLine("Equals");
		/// 		}
		/// 		else
		/// 		{
		/// 			Console.WriteLine("Not equals");
		/// 		}
		///
		/// 		// Check if the attachments of two messages are equal
		/// 		// and display the corresponding notification.
		/// 		if (msg.Attachments == clonedMsg.Attachments)
		/// 		{
		/// 			Console.WriteLine("Equals");
		/// 		}
		/// 		else
		/// 		{
		/// 			Console.WriteLine("Not equals");
		/// 		}
		/// 	}
		/// }
		///
		/// // Output:
		/// // Equals
		/// // Not equals
		/// </code>
		/// <code lang="VB">
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Load the message from file.
		/// 		Dim msg As New MailMessage
		/// 		msg.LoadMessage("C:\Docs\TestMail.eml")
		///
		/// 		Dim newMsg = msg
		/// 		Dim cloneMsg = msg.Clone()
		///
		/// 		' Check if the attachments of two messages are equal
		/// 		' and display the corresponding notification.
		/// 		If msg.Attachments Is newMsg.Attachments Then
		/// 			Console.WriteLine("Equals")
		/// 		Else
		/// 			Console.WriteLine("Not equals")
		/// 		End If
		///
		/// 		' Check if the attachments of two messages are equal
		/// 		' and display the corresponding notification.
		/// 		If msg.Attachments Is cloneMsg.Attachments Then
		/// 			Console.WriteLine("Equals")
		/// 		Else
		/// 			Console.WriteLine("Not equals")
		/// 		End If
		/// 	End Sub
		/// End Module
		///
		/// ' Output:
		/// ' Equals
		/// ' Not equals
		/// </code>
		/// </example>
		// Token: 0x06002CCB RID: 11467 RVA: 0x000D5068 File Offset: 0x000D4068
		public MailMessage Clone()
		{
			this.y = 0;
			this.h();
			MailMessage mailMessage = new MailMessage();
			byte[] array = new byte[this.k.e()];
			Buffer.BlockCopy(this.k.c(), 0, array, 0, array.Length);
			mailMessage.RawBody = new ao(array);
			mailMessage.b = this.b;
			mailMessage.c = this.c;
			mailMessage.s = this.s;
			mailMessage.z = this.z.a(mailMessage);
			mailMessage.aa = this.aa.a(mailMessage);
			mailMessage.ab = this.ab.a(mailMessage);
			mailMessage.n = this.n;
			mailMessage.ae = this.ae;
			mailMessage.t = this.t;
			mailMessage.Parser.Apply();
			return mailMessage;
		}

		// Token: 0x06002CCC RID: 11468 RVA: 0x000D5148 File Offset: 0x000D4148
		internal MailMessage w()
		{
			MailMessage mailMessage = new MailMessage();
			if (this.Headers.Count > 0)
			{
				mailMessage.Headers.Clear();
			}
			foreach (object obj in this.Headers)
			{
				Header header = (Header)obj;
				string text = header.Name.ToLower();
				if (text == "from")
				{
					mailMessage.From = this.From;
				}
				else
				{
					mailMessage.Headers.b(header.i());
				}
			}
			mailMessage.q = this.q;
			if (this.BodyParts.Count > 0)
			{
				mailMessage.BodyParts.Clear();
			}
			mailMessage.BodyPlainText = this.BodyPlainText;
			mailMessage.BodyHtmlText = this.BodyHtmlText;
			if (this.Attachments.Count > 0)
			{
				mailMessage.Attachments.Clear();
			}
			foreach (object obj2 in this.Attachments)
			{
				Attachment attachment = (Attachment)obj2;
				mailMessage.Attachments.Add(attachment.a());
			}
			mailMessage.b = this.b;
			mailMessage.c = this.c;
			mailMessage.s = this.s;
			mailMessage.z = this.z.a(mailMessage);
			mailMessage.aa = this.aa.a(mailMessage);
			mailMessage.ab = this.ab.a(mailMessage);
			mailMessage.n = this.n;
			mailMessage.ae = this.ae;
			mailMessage.t = this.t;
			return mailMessage;
		}

		/// <summary>
		/// Loads a message from XML stream using the specified <see cref="T:System.Xml.XmlReader" /> object. 
		/// </summary>
		/// <param name="xmlReader">An <see cref="T:System.Xml.XmlReader" /> object.</param>
		/// <returns>
		/// <b>true</b> if the message was successfully loaded from the XML stream; otherwise, <b>false</b>.
		/// </returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="xmlReader" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred and the <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> property is <b>true</b>.</exception>
		/// <remarks>
		/// This method can loada a message which was previously serialized using <see cref="M:MailBee.Mime.MailMessage.Serialize(System.Xml.XmlWriter)" /> method. Be sure to disable white-space handling when using this method.
		/// </remarks>
		/// <example>This sample loads the message from .EML file, saves it into .XML file, and then loads
		/// this message back from the .XML file.
		/// <code lang="C#">
		/// using System;
		/// using System.Xml;
		/// using System.IO;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load the message from file.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Docs\msg.eml");
		///
		/// 		// Display the subject of the message and
		/// 		// save this message to .XML file.
		/// 		Console.WriteLine(msg.Subject);
		/// 		msg.Serialize(@"C:\Temp\msg.xml");
		///
		/// 		XmlTextReader reader = null;
		/// 		try
		/// 		{
		/// 			// Open .XML file for reading.
		/// 			reader = new XmlTextReader(File.OpenRead(@"C:\Temp\msg.xml"));
		/// 			reader.WhitespaceHandling = WhitespaceHandling.None;
		///
		/// 			// Load the message from .XML file.
		/// 			MailMessage newMsg = new MailMessage();
		/// 			newMsg.Deserialize(reader);
		///
		/// 			// Display the subject of the message.
		/// 			Console.WriteLine(newMsg.Subject);
		/// 		}
		/// 		finally
		/// 		{
		/// 			if (reader != null) reader.Close();
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports System.IO
		/// Imports System.Xml
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Load the message from file.
		/// 		Dim msg As New MailMessage
		/// 		msg.LoadMessage("C:\Docs\msg.eml")
		///
		/// 		' Display the subject of the message and
		/// 		' save this message to .XML file.
		/// 		Console.WriteLine(msg.Subject)
		/// 		msg.Serialize("C:\Temp\msg.xml")
		///
		/// 		Dim reader As XmlTextReader = Nothing
		/// 		Try
		/// 			' Open .xml file for reading.
		/// 			reader = New XmlTextReader(File.OpenRead("C:\Temp\msg.xml"))
		/// 			reader.WhitespaceHandling = WhitespaceHandling.None
		///
		/// 			' Load the message from .XML file.
		/// 			Dim newMsg As New MailMessage
		/// 			newMsg.Deserialize(reader)
		///
		/// 			' Display the subject of the message.
		/// 			Console.WriteLine(newMsg.Subject)
		/// 		Finally
		/// 			If Not reader Is Nothing Then reader.Close()
		/// 		End Try
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06002CCD RID: 11469 RVA: 0x000D5324 File Offset: 0x000D4324
		public bool Deserialize(XmlReader xmlReader)
		{
			if (xmlReader == null)
			{
				this.y = 21;
				throw new MailBeeInvalidArgumentException(this.y);
			}
			this.y = 0;
			this.Reset();
			try
			{
				xmlReader.MoveToContent();
				xmlReader.ReadStartElement("MailMessage");
				this.l = MimePart.b(xmlReader, this);
				xmlReader.ReadEndElement();
				this.NeedToRebuild = true;
				this.f();
			}
			catch (XmlException ex)
			{
				this.y = 33;
				if (this.ae)
				{
					throw new MailBeeIOException(33, ex);
				}
				return false;
			}
			return true;
		}

		/// <overloads>Loads the message from the specified .XML file or from XML stream.</overloads>
		/// <summary>
		/// Loads a message from the specified .XML file.
		/// </summary>
		/// <param name="filename">A string containing the name of the .XML file.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// This method can load a message which was previously saved using <see cref="M:MailBee.Mime.MailMessage.Serialize(System.String)" /> method.
		/// </remarks>
		/// <returns>
		/// <b>true</b> if the message was successfully loaded from .XML file; otherwise, <b>false</b>.
		/// </returns>
		/// <example>This sample loads the message from .EML file, saves it to .XML file, and loads this message back from .XML file.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load the message from file.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Docs\TestMail.eml");
		///
		/// 		// Display the subject of this message.
		/// 		Console.WriteLine(msg.Subject);
		///
		/// 		// Save the message to .XML file.
		/// 		msg.Serialize(@"C:\Temp\msg.xml");
		///
		/// 		// Load the message from .XML file and display
		/// 		// the subject of this message.
		/// 		MailMessage newMsg = new MailMessage();
		/// 		newMsg.Deserialize(@"C:\Temp\msg.xml");
		/// 		Console.WriteLine(newMsg.Subject);
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Load the message from file.
		/// 		Dim msg As New MailMessage
		/// 		msg.LoadMessage("C:\Docs\TestMail.eml")
		///
		/// 		' Display the subject of this message.
		/// 		Console.WriteLine(msg.Subject)
		///
		/// 		' Save the message to .XML file.
		/// 		msg.Serialize("C:\Temp\msg.xml")
		///
		/// 		' Load the message from .XML file and display
		/// 		' the subject of this message.
		/// 		Dim newMsg As New MailMessage
		/// 		newMsg.Deserialize("C:\Temp\msg.xml")
		/// 		Console.WriteLine(newMsg.Subject)
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06002CCE RID: 11470 RVA: 0x000D53BC File Offset: 0x000D43BC
		public bool Deserialize(string filename)
		{
			if (filename == null || filename == string.Empty)
			{
				this.y = 22;
				throw new MailBeeInvalidArgumentException(this.y);
			}
			this.y = 0;
			bool flag = false;
			XmlReader xmlReader = null;
			try
			{
				xmlReader = XmlReader.Create(filename, new XmlReaderSettings
				{
					IgnoreWhitespace = true
				});
				flag = this.Deserialize(xmlReader);
			}
			catch (XmlException ex)
			{
				this.y = 33;
				if (this.ae)
				{
					throw new MailBeeIOException(33, ex);
				}
				return false;
			}
			finally
			{
				if (xmlReader != null)
				{
					xmlReader.Close();
				}
			}
			return flag;
		}

		/// <summary>
		/// Encodes all message headers into the specified encoding.
		/// <seealso cref="T:MailBee.Mime.HeaderEncodingOptions" />
		/// </summary>
		/// <param name="targetEncoding">The charset which is used to encode the value of the specified header.</param>
		/// <param name="options">The additional options which affect how the message headers are encoded.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="targetEncoding" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// <para>The developer should use this method before saving or sending an e-mail message if any message headers or
		/// attachment names contain international characters.</para>
		/// <para>The developer can also encode custom header names using <see cref="M:MailBee.Mime.MailMessage.GetEncodedHeaderValue(System.String,System.String,System.Text.Encoding,MailBee.Mime.HeaderEncodingOptions)" /> method.</para>
		/// </remarks>
		/// <example>This sample loads the message from .EML file, encodes it, and saves this message to disk.
		/// <code lang="C#">
		/// // To use the code below, import the following namespaces at the top of your code.
		/// using System.Text;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\source.eml");
		/// msg.EncodeAllHeaders(Encoding.UTF8, HeaderEncodingOptions.Base64);
		/// msg.SaveMessage(@"C:\Temp\result.eml");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import the following namespaces at the top of your code.
		/// Imports System.Text
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\source.eml")
		/// msg.EncodeAllHeaders(Encoding.UTF8, HeaderEncodingOptions.Base64)
		/// msg.SaveMessage("C:\Temp\result.eml")
		/// </code>
		/// </example>
		// Token: 0x06002CCF RID: 11471 RVA: 0x000D5460 File Offset: 0x000D4460
		public void EncodeAllHeaders(Encoding targetEncoding, HeaderEncodingOptions options)
		{
			if (targetEncoding == null)
			{
				this.y = 21;
				throw new MailBeeInvalidArgumentException(this.y);
			}
			this.y = 0;
			this.i();
			global::a.i.h.a(this.m, options, global::a.i.h.b(targetEncoding), global::a.i.k.a(this.aa.AddressDelimeter));
		}

		/// <summary>
		/// Forwards a mail message as attached .EML file.
		/// </summary>
		/// <returns>
		/// A new <see cref="T:MailBee.Mime.MailMessage" /> object containing the message as attached .EML file.
		/// </returns>
		/// <remarks>
		/// This method constructs a new e-mail message and adds original message as an attachment, all other fields of the new message remain empty (such as Subject, Body, To, Cc and Bcc fields, etc).
		/// </remarks>
		/// <example>This sample loads the message from .EML file, forwards it as attachment and sends the resulting message out.
		/// <code lang="C#">
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load the message from file.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Docs\msg.eml");
		///
		/// 		// Create a new message having the forwarded message as attachment.
		/// 		MailMessage newMsg = msg.ForwardAsAttachment();
		///
		/// 		// Set up other fields of the envelope message.
		/// 		newMsg.From.AsString = "John Doe &lt;jdoe@domain.com&gt;";
		/// 		newMsg.To.AsString = "Alice &lt;al@company.com&gt;";
		/// 		newMsg.Subject = "Forwarded message";
		/// 		newMsg.BodyPlainText = "The message is attached.";
		///
		/// 		// Send it.
		/// 		Smtp.QuickSend(newMsg);
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Load the message from file.
		/// 		Dim msg As New MailMessage
		/// 		msg.LoadMessage("C:\Docs\msg.eml")
		///
		/// 		' Create a new message having the forwarded message as attachment.
		/// 		Dim newMsg As MailMessage = msg.ForwardAsAttachment()
		///
		/// 		' Set up other fields of the envelope message.
		/// 		newMsg.From.AsString = "John Doe &lt;jdoe@domain.com&gt;"
		/// 		newMsg.To.AsString = "Alice &lt;al@company.com&gt;"
		/// 		newMsg.Subject = "Forwarded message"
		/// 		newMsg.BodyPlainText = "The message is attached."
		///
		/// 		' Send it.
		/// 		Smtp.QuickSend(newMsg)
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06002CD0 RID: 11472 RVA: 0x000D54B4 File Offset: 0x000D44B4
		public MailMessage ForwardAsAttachment()
		{
			this.y = 0;
			this.h();
			return new MailMessage
			{
				Attachments = { 
				{
					this.k.c(),
					this.Subject + ".eml",
					null,
					"message/rfc822",
					null,
					NewAttachmentOptions.Inline,
					MailTransferEncoding.None
				} }
			};
		}

		/// <summary>
		/// Gets the <see cref="T:MailBee.Mime.EmailAddressCollection" /> object containing the e-mail addresses of all message recipients.
		/// </summary>
		/// <returns>
		/// An <see cref="T:MailBee.Mime.EmailAddressCollection" /> object containing the e-mail addresses of all message recipients.
		/// </returns>
		/// <remarks>
		/// The entire collection of the message recipients consists of the e-mail addresses that are contained in the <see cref="P:MailBee.Mime.MailMessage.To" />, <see cref="P:MailBee.Mime.MailMessage.Cc" /> and <see cref="P:MailBee.Mime.MailMessage.Bcc" /> fields.
		/// </remarks>
		/// <example>
		/// This sample loads the message from .EML file and displays the e-mail addresses of all message recipients.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load the message from file.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Docs\TestMail.eml");
		///
		/// 		// Display the e-mail address of each message recipient.
		/// 		Console.WriteLine("The message has the following recipient(s):");
		/// 		foreach (EmailAddress adr in msg.GetAllRecipients())
		/// 		{
		/// 			Console.WriteLine(adr.Email);
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Load the message from file.
		/// 		Dim msg As New MailMessage
		/// 		msg.LoadMessage("C:\Docs\TestMail.eml")
		///
		/// 		' Display the e-mail address of each message recipient.
		/// 		Console.WriteLine("The message has the following recipient(s):")
		/// 		For Each adr As EmailAddress In msg.GetAllRecipients()
		/// 			Console.WriteLine(adr.Email)
		/// 		Next
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06002CD1 RID: 11473 RVA: 0x000D5504 File Offset: 0x000D4504
		public EmailAddressCollection GetAllRecipients()
		{
			this.y = 0;
			this.i();
			EmailAddressCollection emailAddressCollection = new EmailAddressCollection();
			Header header = this.Headers.a("To");
			if (header != null)
			{
				if (header.AddressCollection == null)
				{
					header.AddressCollection = EmailAddressCollection.Parse(header.Value);
					header.AddressCollection.RecipientsHeader = header;
				}
				foreach (object obj in header.AddressCollection)
				{
					EmailAddress emailAddress = (EmailAddress)obj;
					emailAddressCollection.Add(emailAddress);
				}
			}
			header = this.Headers.a("Cc");
			if (header != null)
			{
				if (header.AddressCollection == null)
				{
					header.AddressCollection = EmailAddressCollection.Parse(header.Value);
					header.AddressCollection.RecipientsHeader = header;
				}
				foreach (object obj2 in header.AddressCollection)
				{
					EmailAddress emailAddress2 = (EmailAddress)obj2;
					emailAddressCollection.Add(emailAddress2);
				}
			}
			header = this.Headers.a("Bcc");
			if (header != null)
			{
				if (header.AddressCollection == null)
				{
					header.AddressCollection = EmailAddressCollection.Parse(header.Value);
					header.AddressCollection.RecipientsHeader = header;
				}
				foreach (object obj3 in header.AddressCollection)
				{
					EmailAddress emailAddress3 = (EmailAddress)obj3;
					emailAddressCollection.Add(emailAddress3);
				}
			}
			return emailAddressCollection;
		}

		/// <summary>
		/// Encodes the value of the specified header.
		/// <seealso cref="T:MailBee.Mime.HeaderEncodingOptions" />
		/// </summary>
		/// <param name="headerName">The name of the header.</param>
		/// <param name="headerValue">The value of the header.</param>
		/// <param name="targetEncoding">The charset which is used to encode the value of the specified header.</param>
		/// <param name="options">The additional options which affect how the header is encoded.</param>
		/// <returns>A string containing the encoded value of the header.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="headerName" /> or <paramref name="headerValue" /> or <paramref name="targetEncoding" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <example>This sample encodes Subject header into UTF-8 (Quoted-Printable version) and save the message into a file.
		/// <code lang="C#">
		/// // To use the code below, import the following namespaces at the top of your code.
		/// using System.Text;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// MailMessage msg = new MailMessage();
		/// msg.Subject = MailMessage.GetEncodedHeaderValue("Subject", "Any text here", Encoding.UTF8, HeaderEncodingOptions.ForceEncoding | HeaderEncodingOptions.Base64);
		/// msg.SaveMessage(@"C:\Temp\msg.eml");
		/// </code>
		/// <code lang="Visual basic">
		/// ' To use the code below, import the following namespaces at the top of your code.
		/// Imports System.Text
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Dim msg As New MailMessage
		/// msg.Subject = MailMessage.GetEncodedHeaderValue("Subject", "Any text here", Encoding.UTF8, HeaderEncodingOptions.ForceEncoding Or HeaderEncodingOptions.Base64)
		/// msg.SaveMessage("C:\Temp\msg.eml")
		/// </code>
		/// </example>
		// Token: 0x06002CD2 RID: 11474 RVA: 0x000D56BC File Offset: 0x000D46BC
		public static string GetEncodedHeaderValue(string headerName, string headerValue, Encoding targetEncoding, HeaderEncodingOptions options)
		{
			if (headerName == null || headerValue == null || targetEncoding == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			MailTransferEncoding mailTransferEncoding = MailTransferEncoding.QuotedPrintable;
			if ((options & HeaderEncodingOptions.Base64) == HeaderEncodingOptions.Base64)
			{
				mailTransferEncoding = MailTransferEncoding.Base64;
			}
			return global::a.i.h.a(headerName, headerValue, mailTransferEncoding, global::a.i.h.b(targetEncoding), options, true);
		}

		/// <overloads>Extracts the HTML body of the message and saves the attached inline pictures and other related
		/// files to disk, replaces their Content-ID's with file paths in the temporary location where they were saved, and returns the modified HTML
		/// body as a string.</overloads>
		/// <summary>
		/// Extracts the HTML body of the message, saves the attached inline pictures and other related files to disk, and return the modified HTML body.
		/// <seealso cref="M:MailBee.Mime.MailMessage.GetHtmlWithBase64EncodedRelatedFiles" />
		/// </summary>
		/// <returns>
		/// A string containing the HTML body which is altered in such a way so that all Content-ID references (<i>cid:</i>) are replaced with
		/// paths to the related files as they were saved by this method.
		/// </returns>
		/// <remarks>
		/// <para>
		/// The inline objects referenced in the HTML body of the message (i.e. embedded objects) are saved into a sub-folder in a folder denoted by
		/// <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder">MailMessage.Parser.WorkingFolder</see> property.
		/// The links to the embedded objects in the returned HTML data are corrected automatically. The value of <see cref="P:MailBee.Mime.MailMessage.BodyHtmlText" /> property
		/// is left intact.
		/// </para>
		/// <para>This overload creates a message folder in <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder">MailMessage.Parser.WorkingFolder</see> but does not delete it
		/// when this <see cref="T:MailBee.Mime.MailMessage" /> object gets disposed. If this is not what you want, you can use
		/// <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles(System.String,MailBee.Mime.VirtualMappingType,MailBee.Mime.MessageFolderBehavior)">GetHtmlAndSaveRelatedFiles(string, VirtualMappingType, MessageFolderBehavior)</see>
		/// overload to specify another <see cref="T:MailBee.Mime.MessageFolderBehavior" /> mode OR just remove the message folder when it's no longer needed. For the latter, you need to know the filepath
		/// of the message folder. To get it, call <see cref="M:MailBee.Mime.MessageParserConfig.GetMessageFolder">MailMessage.Parser.GetMessageFolder</see> method after the message folder
		/// has been created during <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles(System.String,MailBee.Mime.VirtualMappingType,MailBee.Mime.MessageFolderBehavior)" /> method call.</para>
		/// <para>If you're saving the resulting HTML file NOT in the current folder, it's strongly recommended to explicitly set <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder">MailMessage.Parser.WorkingFolder</see> prior to calling this method.
		/// Otherwise, you won't get embedded images displayed as relative paths in the saved HTML file and on the filesystem won't match. Or, just use <see cref="M:MailBee.Mime.MailMessage.SaveHtmlAndRelatedFiles(System.String)" /> method.</para>
		/// <note>You may consider much simpler way of showing HTML e-mails with embedded images by direct base64 embedding of these images into the HTML.
		/// Use <see cref="M:MailBee.Mime.MailMessage.GetHtmlWithBase64EncodedRelatedFiles" /> method for that.</note>
		/// </remarks>
		/// <example>This sample creates an HTML file from the e-mail message. The related files will also be saved into the same location.
		/// <note>You can also use <see cref="M:MailBee.Mime.MailMessage.SaveHtmlAndRelatedFiles(System.String)" /> method to save messages as HTML pages.</note>
		/// <code lang="C#">
		/// using System.IO;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load the message from file.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Docs\TestMail.eml");
		///
		/// 		// Set the folder where all related files should be saved.
		/// 		msg.Parser.WorkingFolder = @"C:\Temp";
		///
		/// 		// Generate an HTML file.
		/// 		using (StreamWriter sw = new StreamWriter(@"C:\Temp\web_page.htm", false))
		/// 		{
		/// 			sw.Write(msg.GetHtmlAndSaveRelatedFiles());
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System.IO
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Load the message from file.
		/// 		Dim msg As New MailMessage
		/// 		msg.LoadMessage("C:\Docs\TestMail.eml")
		///
		/// 		' Set the folder where all related files should be saved.
		/// 		msg.Parser.WorkingFolder = "C:\Temp"
		///
		/// 		' Generate an HTML file.
		/// 		Dim sw As StreamWriter
		/// 		Try
		/// 			sw = New StreamWriter("C:\Temp\web_page.htm", False)
		/// 			sw.Write(msg.GetHtmlAndSaveRelatedFiles())
		/// 		Finally
		/// 			If Not sw Is Nothing Then
		/// 				sw.Close()
		/// 			End If
		/// 		End Try
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06002CD3 RID: 11475 RVA: 0x000D56F4 File Offset: 0x000D46F4
		public string GetHtmlAndSaveRelatedFiles()
		{
			this.y = 0;
			return global::a.i.e.b(this.ab.WorkingFolder, VirtualMappingType.NonWeb, MessageFolderBehavior.CreateOnly, this, this.ab, false);
		}

		/// <summary>
		/// Gets the HTML body with all related files being embedded directly in the HTML body as base64 chunks.
		/// </summary>
		/// <returns>
		/// A string containing the HTML body which is altered in such a way so that all Content-ID references (<i>cid:</i>) are replaced with
		/// base64 chunks with the contents of the related files.
		/// </returns>
		/// <remarks>
		/// <para>This method does not save anything to disk and no I/O activity of any kind occurs (hence no async version). It's easier to use it than methods which save related file to disk.
		/// The drawback is when the message has very large images (the resulting HTML string can grow large as well). In practice, this is usually not a concern so using this method is recommended
		/// whenever possible.</para>
		/// </remarks>
		/// <example>
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.ImapMail;
		///
		/// // The actual code (put it into a method of your class).
		/// Imap imp = new Imap();
		///
		/// // Log if useful for debugging.
		/// imp.Log.Enabled = true;
		/// imp.Log.Filename = @"C:\Temp\log.txt";
		/// imp.Log.Clear();
		///
		/// imp.Connect("mail.domain.com");
		/// imp.Login("test@domain.com", "secret");
		/// imp.SelectFolder("Inbox");
		///
		/// // Download the last e-mail in Inbox.
		/// MailMessage msg = imp.DownloadEntireMessage(imp.MessageCount, false);
		/// string html = msg.GetHtmlWithBase64EncodedRelatedFiles();
		/// imp.Disconnect();
		/// // You can now load 'html' in WebBrowser control, etc.
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports System;
		/// Imports MailBee;
		/// Imports MailBee.Mime;
		/// Imports MailBee.ImapMail;
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim imp As New Imap()
		///
		/// ' Log if useful for debugging.
		/// imp.Log.Enabled = True
		/// imp.Log.Filename = "C:\Temp\log.txt"
		/// imp.Log.Clear()
		///
		/// imp.Connect("mail.domain.com")
		/// imp.Login("test@domain.com", "secret")
		/// imp.SelectFolder("Inbox")
		///
		/// ' Download the last e-mail in Inbox.
		/// Dim msg As MailMessage = imp.DownloadEntireMessage(imp.MessageCount, False)
		/// Dim html As String = msg.GetHtmlWithBase64EncodedRelatedFiles()
		/// imp.Disconnect()
		///
		/// ' You can now load 'html' in WebBrowser control, etc.
		/// </code>
		/// </example>
		// Token: 0x06002CD4 RID: 11476 RVA: 0x000D5717 File Offset: 0x000D4717
		public string GetHtmlWithBase64EncodedRelatedFiles()
		{
			this.y = 0;
			return global::a.i.e.b(this.ab.WorkingFolder, VirtualMappingType.Base64, MessageFolderBehavior.CreateOnly, this, this.ab, false);
		}

		/// <summary>
		/// Prepares the HTML body of the message for displaying in a web application: saves all embedded objects to a temporary location,
		/// replaces their Content-ID's with their virtual paths in the temporary location, and returns the modified HTML body as a string.
		/// <seealso cref="M:MailBee.Mime.MailMessage.SaveHtmlAndRelatedFiles(System.String)" />
		/// <seealso cref="M:MailBee.Mime.MailMessage.GetHtmlWithBase64EncodedRelatedFiles" />
		/// <seealso cref="P:MailBee.Mime.MessageParserConfig.PlainToHtmlMode" />
		/// <seealso cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder" />
		/// </summary>
		/// <param name="virtualPath">The virtual path to the <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder">MailMessage.Parser.WorkingFolder</see> of the message. 
		/// If <paramref name="mappingType" /> is <see cref="F:MailBee.Mime.VirtualMappingType.NonWeb" />, this
		/// parameter value is ignored, and the developer can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <param name="mappingType">The mode of mapping physical paths to virtual paths.</param>
		/// <param name="folderMode">Specifies whether to create and use a unique message folder in the <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder">MailMessage.Parser.WorkingFolder</see>. Ignored when
		/// <paramref name="mappingType" /> value is <see cref="F:MailBee.Mime.VirtualMappingType.Base64" /> or <see cref="F:MailBee.Mime.VirtualMappingType.StaticInMemory" />.</param>
		/// <returns>
		/// A string containing the HTML body which is altered in such a way so that all Content-ID references (<i>cid:</i>) are replaced with
		/// paths to the related files as they were saved by this method.
		/// </returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="virtualPath" /> is a null reference (<b>Nothing</b> in Visual Basic) and <paramref name="mappingType" /> is not <see cref="F:MailBee.Mime.VirtualMappingType.NonWeb" />.</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// This method can be used by the web application developer to display an HTML-formatted mail message with embedded pictures
		/// in the browser. In addition to the basic functionality provided by <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles" /> overload,
		/// this method is also capable of:
		/// <list type="number">
		/// <item><description>Using virtual paths instead of physical paths when referencing embedded objects in HTML body. This is important for
		/// web applications where files are saved to disk using physical paths but referenced in HTML body using virtual paths.</description></item>
		/// <item><description>Creating a unique message folder in <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder">MailMessage.Parser.WorkingFolder</see> and storing all message files there
		/// instead of placing all the files into <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder">MailMessage.Parser.WorkingFolder</see> itself. This is important when multiple clients
		/// can use the system simultaneously and thus multiple messages can be stored in <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder">MailMessage.Parser.WorkingFolder</see> at the same time.
		/// The name of this folder is an SHA1 digest of <see cref="P:MailBee.Mime.MailMessage.MessageID" /> of the message. Since Message-ID's are unique, any particular
		/// message folder name is unique as well. Having unique subfolder for each message guarantees there will be no any collisions in multi-user environment.
		/// <note>
		/// If <paramref name="folderMode" /> is <see cref="F:MailBee.Mime.MessageFolderBehavior.CreateOnly" />,
		/// the unique folder will be created and filled with the message files, but not deleted after the
		/// <see cref="T:MailBee.Mime.MailMessage" /> object destruction. This is useful in web applications where all objects get automatically deleted once a response to
		/// the client has been generated. In this case, the message files/folder must retain after <see cref="T:MailBee.Mime.MailMessage" /> destruction, and should only be deleted
		/// when the user has finished viewing the message (the user requested another page or the current
		/// session timed out). To remember which temporary folder to delete later, the application should save
		/// the names of the created unique folder in Session, database, or any other store which retains its data between round-trips to the server.
		/// To get this name, the developer can call <see cref="M:MailBee.Mime.MessageParserConfig.GetMessageFolder">MailMessage.Parser.GetMessageFolder</see> method after the unique folder
		/// has been created during <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles(System.String,MailBee.Mime.VirtualMappingType,MailBee.Mime.MessageFolderBehavior)" /> method call.
		/// </note>
		/// </description></item>
		/// <item><description>Direct base64 embedding of images into the HTML body. This is the simplest method because you don't have to worry about temporary folderss, virtual paths and so on.
		/// Set <paramref name="mappingType" /> to <see cref="F:MailBee.Mime.VirtualMappingType.Base64" /> to activate this mode (other parameters will be ignored) or just use <see cref="M:MailBee.Mime.MailMessage.GetHtmlWithBase64EncodedRelatedFiles" /> method instead.
		/// </description></item>
		/// </list>
		/// <para>
		/// <paramref name="mappingType" /> specifies how physical paths to embedded pictures (and other
		/// inline attachments related in an HTML body and saved into temporary location by this method)
		/// are mapped into URI's placed into SRC elements of corresponding HTML tags.
		/// </para>
		/// <para>For instance, if there is an HTML message with the following properties:
		/// <list type="bullet">
		/// <item><description>the HTML body contains <i>&lt;IMG SRC="cid:pic1"&gt;</i></description></item>
		/// <item><description>the message contains the inline attachment <i>picture.gif</i>
		/// with <see cref="P:MailBee.Mime.Attachment.ContentID" /> (CID) <i>pic1</i></description></item>
		/// <item><description>the <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder" /> is <i>C:\Inetpub\wwwroot</i></description></item>
		/// <item><description>the <see cref="P:MailBee.Mime.MailMessage.MessageID" /> is <i>&lt;576201c5f939$0bfb96cb$19d717af@domain.com&gt;</i></description></item>
		/// </list>
		/// then <c>GetHtmlAndSaveRelatedFiles("http://www.domain.com/", mappingType, MessageFolderBehavior.DoNotCreate)</c> method call will replace
		/// <i>cid:pic1</i> with the following value:
		/// <list type="table">
		/// <listheader><term>mappingType</term><term>IMG SRC value</term></listheader>
		/// <item><description><b>NonWeb</b></description><description>C:\Inetpub\wwwroot\picture.gif</description></item>
		/// <item><description><b>Static</b></description><description>http://www.domain.com/picture.gif</description></item>
		/// <item><description><b>Dynamic</b></description><description>See description below</description></item>
		/// <item><description><b>StaticInMemory</b></description><description>http://www.domain.com/1 (2, 3, etc)</description></item>
		/// </list>
		/// </para>
		/// <para>
		/// If <paramref name="mappingType" /> is <see cref="F:MailBee.Mime.VirtualMappingType.Dynamic" />, the <i>virtualPath</i> parameter must point to a downloader page.
		/// Downloader page is a dynamic web page (such as an ASP.NET script) which should accept <i>message_id</i> and <i>file_id</i> parameters,
		/// grab <i>file_id</i> file in <i>message_id</i> folder and send its binary contents to the client. This allows the developer
		/// to save all inline attachments in the folder which is not directly visible from the web, and use the downloader script to push the file
		/// contents to the client. The downloader script can also check user credentials or SessionID to validate the user and do not return
		/// the attachment content if the user does not pass the authentication or session check.
		/// </para>
		/// <para><i>message_id</i> folder is the name of a unique message folder where all the files of the mail message are saved.
		/// If <i>folderMode</i> is <see cref="F:MailBee.Mime.MessageFolderBehavior.DoNotCreate" />, the message files are saved directly in <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder" />, and
		/// <i>message_id</i> is an empty string.
		/// </para>
		/// <para><i>file_id</i> is a <see cref="P:MailBee.Mime.Attachment.Filename" /> of the inline attachment being referenced.</para>
		/// <para>Thus, in <see cref="F:MailBee.Mime.VirtualMappingType.Dynamic" /> mode, MailBee replaces Content-ID (CID) with:<br />
		/// <i>virtualPath + "message_id=" + SHA1Digest(Message-ID) + "&amp;file_id=" + InlineAttachmentFilename</i>.</para>
		/// <para>For instance, <c>GetHtmlAndSaveRelatedFiles("http://www.domain.com/download.aspx?session_id=12345&amp;", VirtualMappingType.Dynamic, MessageFolderBehavior.CreateOnly)</c>
		/// method call will replace <i>cid:pic1</i> with <i>http://www.domain.com/download.aspx?session_id=12345&amp;message_id=D41D8CD98F00B204E9800998ECF8427E&amp;file_id=picture.gif</i>.</para>
		/// <para>For more info on <seealso cref="F:MailBee.Mime.VirtualMappingType.StaticInMemory" />, refer to <seealso cref="M:MailBee.Mime.MailMessage.GetHtmlAndRelatedFilesInMemory(System.String)" /> method.</para>
		/// </remarks>
		/// <example>This sample saves the email message as HTML file along with its related files (if any).
		/// <note><para>You can also use <see cref="M:MailBee.Mime.MailMessage.SaveHtmlAndRelatedFiles(System.String)" /> method to save messages as HTML pages.</para>
		/// <para>URI is a synonym of an URL.</para>
		/// </note>
		/// <code lang="C#">
		/// using System.IO;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load the message from file.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Docs\TestMail.eml");
		///
		/// 		// Set the folder where all related files should be saved.
		/// 		msg.Parser.WorkingFolder = @"C:\Temp";
		///
		/// 		// Generate a web page at the specified location.
		/// 		using (StreamWriter sw = new StreamWriter(@"C:\Temp\web_page.htm", false))
		/// 		{
		/// 			sw.Write(msg.GetHtmlAndSaveRelatedFiles(@"C:\Temp",
		/// 				VirtualMappingType.NonWeb, MessageFolderBehavior.CreateAndDelete));
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System.IO
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Load the message from file.
		/// 		Dim msg As New MailMessage
		/// 		msg.LoadMessage("C:\Docs\TestMail.eml")
		///
		/// 		' Set the folder where all related files should be saved.
		/// 		msg.Parser.WorkingFolder = "C:\Temp"
		///
		/// 		' Generate a web page at the specified location.
		/// 		Dim sw As StreamWriter
		/// 		Try
		/// 			sw = New StreamWriter("C:\Temp\web_page.htm", False)
		/// 			sw.Write(msg.GetHtmlAndSaveRelatedFiles("C:\Temp", _
		/// 				VirtualMappingType.NonWeb, MessageFolderBehavior.CreateAndDelete))
		/// 		Finally
		/// 			If Not sw Is Nothing Then
		/// 				sw.Close()
		/// 			End If
		/// 		End Try
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06002CD5 RID: 11477 RVA: 0x000D573A File Offset: 0x000D473A
		public string GetHtmlAndSaveRelatedFiles(string virtualPath, VirtualMappingType mappingType, MessageFolderBehavior folderMode)
		{
			if (mappingType == VirtualMappingType.NonWeb)
			{
				virtualPath = this.ab.WorkingFolder;
			}
			else if (virtualPath == null)
			{
				this.y = 21;
				throw new MailBeeInvalidArgumentException(this.y);
			}
			this.y = 0;
			return this.b(virtualPath, mappingType, folderMode, false);
		}

		// Token: 0x06002CD6 RID: 11478 RVA: 0x000D5778 File Offset: 0x000D4778
		private string b(string A_0, VirtualMappingType A_1, MessageFolderBehavior A_2, bool A_3)
		{
			bool headersAsHtml = this.ab.HeadersAsHtml;
			this.ab.HeadersAsHtmlInternal = false;
			string text = null;
			try
			{
				text = global::a.i.e.b(A_0, A_1, A_2, this, this.ab, A_3);
			}
			finally
			{
				this.ab.HeadersAsHtmlInternal = headersAsHtml;
			}
			return text;
		}

		/// <summary>
		/// Gets HTML body with references to all inline attachments being replaced with user-defined indexed paths.
		/// <seealso cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles(System.String,MailBee.Mime.VirtualMappingType,MailBee.Mime.MessageFolderBehavior)" />
		/// </summary>
		/// <param name="virtualPathPrefix">The prefix to prepend to each inline attachment index.</param>
		/// <returns>The value of <see cref="P:MailBee.Mime.MailMessage.BodyHtmlText" /> property with inline attachment CIDs replaced with user-defined paths.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="virtualPathPrefix" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// <para>This method is useful if you want to store inline attachments on an external storage or in database (i.e. not on the local filesystem). It does not save anything to disk,
		/// just replaces content-id references in the HTML body with a provided path and auto-incrementing index. However, for each inline attachment in <see cref="P:MailBee.Mime.MailMessage.Attachments" /> collection,
		/// its <see cref="P:MailBee.Mime.Attachment.SavedAs" /> value is still set (you can use it to find out which value was assigned to each particular inline attachment). Non-inline attachments are not touched
		/// and their <see cref="P:MailBee.Mime.Attachment.SavedAs" /> remains an empty string.</para>
		/// <para>You can then access binary content of each inline attachment with <see cref="M:MailBee.Mime.Attachment.GetData" /> method.</para>
		/// <para>This method is a shortcut for <c>GetHtmlAndSaveRelatedFiles(virtualPathPrefix, VirtualMappingType.StaticInMemory, MessageFolderBehavior.DoNotCreate)</c>.</para>
		/// </remarks>
		/// <example>
		/// This sample loads an e-mail from a file (you can load it from a mail server or elsewhere), replaces CIDs and then processes inline attachments. It's assumed you'll provide your own
		/// implementation of this processing (e.g. uploading files to a cloud storage or CDN).
		/// <code lang="C#">
		/// using System;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void UploadToExternalStorage(string webPath, byte[] bytes)
		/// 	{
		/// 		// This method must upload 'bytes' to some location which is also visible via web as 'webPath'.
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load the message from file.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.LoadMessage(@"C:\Temp\test.eml");
		///
		/// 		// You'll then pass 'body' value to some kind of a browser or webview control.
		/// 		// 'body' will have links like &lt;IMG SRC="cid:my_first_img"&gt; and &lt;IMG SRC="cid:my_second_img"&gt;
		/// 		// look like &lt;IMG SRC="https://domain.com/attach_1"&gt; and &lt;IMG SRC="https://domain.com/attach_2"&gt;
		/// 		string body = msg.GetHtmlAndRelatedFilesInMemory("https://domain.com/attach_");
		///
		/// 		foreach (Attachment attach in msg.Attachments)
		/// 		{
		/// 			if (!string.IsNullOrEmpty(attach.SavedAs))
		/// 			{
		/// 				string webPath = attach.SavedAs; // e.g. https://domain.com/attach_1
		/// 				byte[] bytes = attach.GetData();
		///
		/// 				UploadToExternalStorage(webPath, bytes);
		/// 			}
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee.Mime
		///
		/// Class Sample
		/// 	Shared Sub UploadToExternalStorage(ByVal webPath As String, ByVal bytes As Byte())
		/// 		' This method must upload 'bytes' to some location which is also visible via web as 'webPath'.
		/// 	End Sub
		///
		/// 	Shared Sub Main(ByVal args As String())
		/// 		' Load the message from file.
		/// 		Dim msg As New MailMessage()
		/// 		msg.LoadMessage("C:\Temp\test.eml")
		///
		/// 		' You'll then pass 'body' value to some kind of a browser or webview control.
		/// 		' 'body' will have links like &lt;IMG SRC="cid:my_first_img"&gt; and &lt;IMG SRC="cid:my_second_img"&gt;
		/// 		' look like &lt;IMG SRC="https://domain.com/attach_1"&gt; and &lt;IMG SRC="https://domain.com/attach_2"&gt;
		/// 		Dim body As String = msg.GetHtmlAndRelatedFilesInMemory("https://domain.com/attach_")
		///
		/// 		For Each attach As Attachment In msg.Attachments
		/// 			If Not String.IsNullOrEmpty(attach.SavedAs) Then
		/// 				Dim webPath As String = attach.SavedAs
		/// 				' e.g. https://domain.com/attach_1
		/// 				Dim bytes As Byte() = attach.GetData()
		///
		/// 				UploadToExternalStorage(webPath, bytes)
		/// 			End If
		/// 		Next
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06002CD7 RID: 11479 RVA: 0x000D57D4 File Offset: 0x000D47D4
		public string GetHtmlAndRelatedFilesInMemory(string virtualPathPrefix)
		{
			return this.GetHtmlAndSaveRelatedFiles(virtualPathPrefix, VirtualMappingType.StaticInMemory, MessageFolderBehavior.DoNotCreate);
		}

		/// <summary>
		/// Gets the source of the message as a byte array.
		/// </summary>
		/// <returns>
		/// A byte array representing the MIME source of the message.
		/// </returns>
		/// <remarks>
		/// To get only a header section of the message, use <see cref="P:MailBee.Mime.MailMessage.RawHeader" /> property.
		/// To save the message to disk or into a stream, use <see cref="M:MailBee.Mime.MailMessage.SaveMessage(System.String)" /> method.
		/// </remarks>
		/// <example>This sample saves the MIME source of the message into .EML file for demonstration purposes only.
		/// Real-world applications should use <see cref="M:MailBee.Mime.MailMessage.SaveMessage(System.String)" /> method for this.
		/// <code lang="C#">
		/// using System.IO;
		/// using MailBee;
		/// using MailBee.Pop3Mail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Download the first mail message from the specified POP3 account.
		/// 		MailMessage msg = Pop3.QuickDownloadMessage("mail.company.com", "jdoe", "password", 1);
		///
		/// 		// Save message as .EML file.
		/// 		using (BinaryWriter bw = new BinaryWriter(File.Open(@"C:\Temp\msg.eml",
		/// 			FileMode.Create)))
		/// 		{
		/// 			bw.Write(msg.GetMessageRawData());
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System.IO
		/// Imports MailBee
		/// Imports MailBee.Pop3Mail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Download the first mail message from the specified POP3 account.
		/// 		Dim msg As MailMessage = Pop3.QuickDownloadMessage("mail.company.com", "jdoe", "password", 1)
		///
		/// 		' Save message as .EML file.
		/// 		Dim bw As BinaryWriter
		/// 		Try
		/// 			bw = New BinaryWriter(File.Open("C:\Temp\msg.eml", FileMode.Create))
		/// 			bw.Write(msg.GetMessageRawData())
		/// 		Finally
		/// 			If Not bw Is Nothing Then
		/// 				bw.Close()
		/// 			End If
		/// 		End Try
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06002CD8 RID: 11480 RVA: 0x000D57DF File Offset: 0x000D47DF
		public byte[] GetMessageRawData()
		{
			this.y = 0;
			this.h();
			return this.k.c();
		}

		// Token: 0x06002CD9 RID: 11481 RVA: 0x000D57F9 File Offset: 0x000D47F9
		internal ao n()
		{
			this.y = 0;
			this.h();
			return this.k;
		}

		/// <summary>
		/// Adds all the related files (referenced in HTML part of the message) as inline attachments.
		/// <seealso cref="T:MailBee.Mime.ImportRelatedFilesOptions" />
		/// <seealso cref="M:MailBee.Mime.MailMessage.LoadBodyText(System.String,MailBee.Mime.MessageBodyType,System.Text.Encoding,MailBee.Mime.ImportBodyOptions)" />
		/// </summary>
		/// <param name="options">The additional options which affect how the files related to the HTML body are added to the message.</param>
		/// <returns>
		/// <b>true</b> if the related files were successfully added as inline attachments; otherwise, <b>false</b>.
		/// </returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>All links to the related files (external documents which are referenced in <see cref="P:MailBee.Mime.MailMessage.BodyHtmlText" />) are
		/// replaced with Content-IDs generated for these files when they were attached.</para>
		/// <para>To detect which URIs in the HTML body reference resources which can be added as related
		/// files to the message, MailBee examines each URI and checks if it's a web resource or local file system resource.
		/// Web resources are ignored unless <see cref="F:MailBee.Mime.ImportRelatedFilesOptions.ImportFromUris" /> option is specified.
		/// If the URI contains absolute path on the filesystem, this path is used to load the file.
		/// If the URI contains relative path, MailBee by gets the file from
		/// <see cref="P:MailBee.Mime.MessageBuilderConfig.RelatedFilesFolder">MailMessage.Builder.RelatedFilesFolder</see> location.
		/// If MailBee was unable to find a resource based on the denoted by the given URIs, such URI is left intact and
		/// the inline attachment for that URI is not added.
		/// </para>
		/// <para><see cref="P:MailBee.Mime.MessageBuilderConfig.OnReplaceUriWithCid" /> delegate provides an additional control on which referenced resources get imported and which are not.</para>
		/// </remarks>
		/// <example>This sample generates a new mail message from HTML file and sends it.
		/// <code lang="C#">
		/// using System.IO;
		/// using MailBee;
		/// using MailBee.SmtpMail;
		/// using MailBee.Mime;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load the HTML content from the specified file.
		/// 		string textHtml = string.Empty;
		/// 		using (StreamReader sr = new StreamReader(@"C:\Temp\web_page.htm"))
		/// 		{
		/// 			textHtml = sr.ReadToEnd();
		/// 		}
		///
		/// 		// Create a new message and set HTML body of this message.
		/// 		MailMessage msg = new MailMessage();
		/// 		msg.BodyHtmlText = textHtml;
		///
		/// 		// Import all related files from URIs and then send the message.
		/// 		msg.ImportRelatedFiles(ImportRelatedFilesOptions.ImportFromUris);
		/// 		Smtp.QuickSend(msg);
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System.IO
		/// Imports MailBee
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		' Load the HTML content from the specified file.
		/// 		Dim textHtml As String = String.Empty
		/// 		Dim sr As StreamReader
		/// 		Try
		/// 			sr = New StreamReader("C:\Temp\web_page.htm")
		/// 			textHtml = sr.ReadToEnd()
		/// 		Finally
		/// 			If Not sr Is Nothing Then
		/// 				sr.Close()
		/// 			End If
		/// 		End Try
		///
		/// 		' Create a new message and set HTML body of this message.
		/// 		Dim msg As New MailMessage
		/// 		msg.BodyHtmlText = textHtml
		///
		/// 		' Import all related files from URIs and then send the message.
		/// 		msg.ImportRelatedFiles(ImportRelatedFilesOptions.ImportFromUris)
		/// 		Smtp.QuickSend(msg)
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06002CDA RID: 11482 RVA: 0x000D5810 File Offset: 0x000D4810
		public bool ImportRelatedFiles(ImportRelatedFilesOptions options)
		{
			this.y = 0;
			try
			{
				bool flag = false;
				string bodyHtmlText = this.BodyHtmlText;
				if ((options & ImportRelatedFilesOptions.ImportFromUris) == ImportRelatedFilesOptions.ImportFromUris)
				{
					flag = true;
				}
				foreach (object obj in global::a.i.b.a(ref bodyHtmlText, this.aa.RelatedFilesFolder, flag, this.aa.OnReplaceUriWithCid))
				{
					global::a.i.a a = (global::a.i.a)obj;
					string text = ((a.d() != null) ? ap.f(a.d()) : ap.f(Path.GetFileName(ap.g(a.c()))));
					this.Attachments.Add(a.b(), text, a.a(), global::a.i.k.e(Path.GetExtension(text)), null, NewAttachmentOptions.Inline, MailTransferEncoding.Base64);
				}
				this.BodyHtmlText = bodyHtmlText;
			}
			catch (MailBeeException ex)
			{
				this.y = ex.ErrorCode;
				if (this.ae)
				{
					throw;
				}
				return false;
			}
			return true;
		}

		/// <summary>
		/// Indicates if the body of the specified format is present in the message.
		/// <seealso cref="P:MailBee.Mime.MailMessage.BodyParts" />
		/// <seealso cref="P:MailBee.Mime.MailMessage.Parser" />
		/// </summary>
		/// <param name="bodyFormat">The content type of the body to be searched (e.g. <i>text/plain</i>).</param>
		/// <param name="originalBodyOnly">Indicates if only the original parts of the message should be processed.</param>
		/// <returns>
		/// <b>true</b> if the body of specified format is present in the message; otherwise, <b>false</b>.
		/// </returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="bodyFormat" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// <para>A message may contain original MIME parts (they had already been present in the existing message when it was parsed)
		/// and MIME parts added by MailBee (for instance, they may appear when the existing message gets parsed by MailBee
		/// and MailBee automatically creates plain-text part if only HTML part is available in the message).</para>
		/// <para>To access text bodies of the message, you can use <see cref="P:MailBee.Mime.MailMessage.BodyPlainText" />, <see cref="P:MailBee.Mime.MailMessage.BodyHtmlText" />,
		/// and <see cref="P:MailBee.Mime.MailMessage.BodyParts" /> properties.</para>
		/// <para>To make the plain-text body be automatically created from the HTML body if the plain-text body is missing,
		/// set <see cref="P:MailBee.Mime.MessageParserConfig.HtmlToPlainMode" /> property to <see cref="F:MailBee.Mime.HtmlToPlainAutoConvert.IfNoPlain" /> value.
		/// See <see cref="P:MailBee.Mime.MailMessage.BodyPlainText" /> and <see cref="P:MailBee.Mime.MailMessage.BodyHtmlText" /> topics for more information.</para>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and checks if it has an XML body.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		/// if (msg.IsBodyAvail("text/xml", false))
		/// {
		/// 	Console.WriteLine("Message does contain XML body.");
		/// }
		/// else
		/// {
		/// 	Console.WriteLine("Message does not contain XML body.");
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		/// If msg.IsBodyAvail("text/html", False) Then
		/// 	Console.WriteLine("Message does contain XML body.")
		/// Else
		/// 	Console.WriteLine("Message does not contain XML body.")
		/// End If
		/// </code>
		/// </example>
		// Token: 0x06002CDB RID: 11483 RVA: 0x000D5928 File Offset: 0x000D4928
		public bool IsBodyAvail(string bodyFormat, bool originalBodyOnly)
		{
			if (bodyFormat == null)
			{
				this.y = 21;
				throw new MailBeeInvalidArgumentException(this.y);
			}
			this.y = 0;
			this.i();
			bool flag = false;
			foreach (object obj in this.p)
			{
				TextBodyPart textBodyPart = (TextBodyPart)obj;
				if ((textBodyPart.IsOriginal || !originalBodyOnly) && string.Compare(textBodyPart.Headers["Content-Type"], bodyFormat, true) == 0)
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		/// <overloads>Loads the contents of the specified file (or URI) into HTML or plain-text body.</overloads>
		/// <summary>
		/// Loads the contents of the specified file or web page into HTML or plain-text body of the message,
		/// also attaching related objects such as inline images if necessary.
		/// <seealso cref="M:MailBee.Mime.MailMessage.ImportRelatedFiles(MailBee.Mime.ImportRelatedFilesOptions)" />
		/// <seealso cref="P:MailBee.Mime.MailMessage.Builder" />
		/// </summary>
		/// <param name="path">The path to the file containing the text to be loaded into the message body. This path can be an URI (such as web page URL
		/// or file path specified as <i>file:///</i>) if <paramref name="options" /> value includes <see cref="F:MailBee.Mime.ImportBodyOptions.PathIsUri" /> flag.</param>
		/// <param name="bodyType">Denotes whether to load the data into HTML body or into plain-text body.</param>
		/// <param name="sourceEncoding">The charset of the data in the file being loaded. If a null reference (<b>Nothing</b> in Visual Basic), <see cref="P:MailBee.Global.DefaultEncoding" /> will be assumed (unless
		/// the charset information is available in META tag of the HTML data being loaded).</param>
		/// <param name="options">A set of flags which affect how the data is loaded from the file into the message body and whether (and how) the related objects should be attached.</param>
		/// <returns><b>true</b> if succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="path" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeWebException">A downloading error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>When <paramref name="bodyType" /> is <see cref="F:MailBee.Mime.MessageBodyType.Plain" />, this method loads the data into <see cref="P:MailBee.Mime.MailMessage.BodyPlainText" />.</para>
		/// <para>When <paramref name="bodyType" /> is <see cref="F:MailBee.Mime.MessageBodyType.Html" />, this method loads the data into <see cref="P:MailBee.Mime.MailMessage.BodyHtmlText" /> and optionally
		/// adds all related files (objects referenced in the HTML body) as inline attachments. Automatic attaching of related files can be enabled
		/// with <see cref="F:MailBee.Mime.ImportBodyOptions.ImportRelatedFiles" /> flag specified in <paramref name="options" /> parameter.</para>
		/// <para>To embed related files if the HTML body is not available as a file (for instance, if it's taken from database or created in memory),
		/// use <see cref="M:MailBee.Mime.MailMessage.ImportRelatedFiles(MailBee.Mime.ImportRelatedFilesOptions)" /> method. The current method simply loads the data from the file (or URL) and then calls <see cref="M:MailBee.Mime.MailMessage.ImportRelatedFiles(MailBee.Mime.ImportRelatedFilesOptions)" />.
		/// <see cref="M:MailBee.Mime.MailMessage.ImportRelatedFiles(MailBee.Mime.ImportRelatedFilesOptions)" /> topic also describes advanced topics of embedding related files into the message.</para>
		/// <para><see cref="P:MailBee.Mime.MessageBuilderConfig.OnReplaceUriWithCid" /> delegate provides an additional control on which referenced resources get imported and which are not.</para>
		/// </remarks>
		/// <example>This sample creates a new message, loads HTML body from .HTM file, and adds all files referenced in this body as attachments.
		/// Although the .HTM file itself it taken from disk (not from web location), we use <see cref="F:MailBee.Mime.ImportBodyOptions.ImportRelatedFilesFromUris" /> flag
		/// to make related files be attached to the message even if they are not on the local filesystem but on the web. For instance,
		/// if the .HTM file being loaded contains <i>&lt;IMG SRC="http://www.company.com/logo.gif"&gt;</i>, the resulting HTML body
		/// will have this text replaced with something like <i>&lt;IMG SRC="cid:de78fa3042283932f4e2"&gt;</i> and the <i>logo.gif</i> file
		/// will be embedded as inline attachment into the message.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// MailMessage msg = new MailMessage();
		///
		/// msg.LoadBodyText(@"C:\Temp\report.htm", MessageBodyType.Html, System.Text.Encoding.Default,
		/// 	ImportBodyOptions.ImportRelatedFiles | ImportBodyOptions.ImportRelatedFilesFromUris);
		///
		/// msg.SaveMessage(@"C:\Temp\msg.eml");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Dim msg As New MailMessage
		///
		/// msg.LoadBodyText("C:\Temp\report.htm", MessageBodyType.Html, System.Text.Encoding.Default, _
		/// 	ImportBodyOptions.ImportRelatedFiles Or ImportBodyOptions.ImportRelatedFilesFromUris)
		///
		/// msg.SaveMessage("C:\Temp\msg.eml")
		/// </code>
		/// </example>
		// Token: 0x06002CDC RID: 11484 RVA: 0x000D59CC File Offset: 0x000D49CC
		public bool LoadBodyText(string path, MessageBodyType bodyType, Encoding sourceEncoding, ImportBodyOptions options)
		{
			if (path == null || path == string.Empty)
			{
				this.y = 22;
				throw new MailBeeInvalidArgumentException(this.y);
			}
			this.y = 0;
			global::a.i.i i = new global::a.i.i();
			bool flag = false;
			if ((options & ImportBodyOptions.PathIsUri) == ImportBodyOptions.PathIsUri)
			{
				try
				{
					i.a(global::a.i.b.d(path));
					goto IL_009E;
				}
				catch (MailBeeWebException ex)
				{
					this.y = ex.ErrorCode;
					if (this.ae)
					{
						throw;
					}
					return false;
				}
			}
			try
			{
				i.a(ap.b(path, true, 0).c());
			}
			catch (MailBeeIOException ex2)
			{
				this.y = ex2.ErrorCode;
				if (this.ae)
				{
					throw;
				}
				return false;
			}
			IL_009E:
			if ((options & ImportBodyOptions.Append) == ImportBodyOptions.Append)
			{
				flag = true;
			}
			if (bodyType != MessageBodyType.Plain)
			{
				if (bodyType == MessageBodyType.Html)
				{
					if (sourceEncoding == null || (options & ImportBodyOptions.PreferCharsetFromMetaTag) > ImportBodyOptions.None)
					{
						Encoding encoding = bb.b(i.c());
						if (encoding == null)
						{
							if (sourceEncoding == null)
							{
								sourceEncoding = Global.DefaultEncoding;
							}
						}
						else
						{
							sourceEncoding = encoding;
						}
					}
					if (sourceEncoding != Global.DefaultEncoding)
					{
						i.a(sourceEncoding.GetString(i.g(), 0, i.g().Length));
					}
					this.BodyHtmlText = (flag ? (this.BodyHtmlText + i.c()) : i.c());
					this.BodyParts.Html.Charset = global::a.i.h.b(sourceEncoding);
				}
			}
			else
			{
				if (sourceEncoding == null)
				{
					sourceEncoding = Global.DefaultEncoding;
				}
				if (sourceEncoding != Global.DefaultEncoding)
				{
					i.a(sourceEncoding.GetString(i.g(), 0, i.g().Length));
				}
				this.BodyPlainText = (flag ? (this.BodyPlainText + i.c()) : i.c());
				this.BodyParts.Plain.Charset = global::a.i.h.b(sourceEncoding);
			}
			ImportRelatedFilesOptions importRelatedFilesOptions = ImportRelatedFilesOptions.None;
			if ((options & ImportBodyOptions.ImportRelatedFilesFromUris) == ImportBodyOptions.ImportRelatedFilesFromUris)
			{
				importRelatedFilesOptions = ImportRelatedFilesOptions.ImportFromUris;
			}
			if (this.aa.RelatedFilesFolder == null || this.aa.RelatedFilesFolder.Length == 0)
			{
				if ((options & ImportBodyOptions.PathIsUri) > ImportBodyOptions.None)
				{
					this.aa.RelatedFilesFolder = MailMessage.c(path);
				}
				else
				{
					this.aa.RelatedFilesFolder = Path.GetDirectoryName(path);
				}
			}
			return (options & ImportBodyOptions.ImportRelatedFiles) <= ImportBodyOptions.None || this.ImportRelatedFiles(importRelatedFilesOptions);
		}

		/// <summary>
		/// Loads the contents of the specified file into HTML or plain-text body of the message.
		/// <seealso cref="M:MailBee.Mime.MailMessage.ImportRelatedFiles(MailBee.Mime.ImportRelatedFilesOptions)" />
		/// <seealso cref="P:MailBee.Mime.MailMessage.Builder" />
		/// </summary>
		/// <param name="filename">The absolute or relative path to the file containing the text to be imported.</param>
		/// <param name="bodyType">Denotes whether to load the data into HTML body or into plain-text body.</param>
		/// <returns>
		/// <b>true</b> if the text was successfully imported; otherwise, <b>false</b>.
		/// </returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>This method does not automatically attach pictures and other files referenced in the HTML content being imported. Use
		/// <see cref="M:MailBee.Mime.MailMessage.ImportRelatedFiles(MailBee.Mime.ImportRelatedFilesOptions)" /> method or <see cref="M:MailBee.Mime.MailMessage.LoadBodyText(System.String,MailBee.Mime.MessageBodyType,System.Text.Encoding,MailBee.Mime.ImportBodyOptions)" />
		/// for this. The latter can also be used to load HTML body from a web location rather than from local filesystem.</remarks>
		/// <example>This sample creates a new message and loads HTML body from .HTM file.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// MailMessage msg = new MailMessage();
		/// msg.LoadBodyText(@"C:\Temp\web_page.htm", MessageBodyType.Html);
		/// msg.SaveMessage(@"C:\Temp\msg.eml");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// Dim msg As New MailMessage
		/// msg.LoadBodyText("C:\Temp\web_page.htm", MessageBodyType.Html)
		/// msg.SaveMessage("C:\Temp\msg.eml")
		/// </code>
		/// </example>
		// Token: 0x06002CDD RID: 11485 RVA: 0x000D5C04 File Offset: 0x000D4C04
		public bool LoadBodyText(string filename, MessageBodyType bodyType)
		{
			return this.LoadBodyText(filename, bodyType, null, ImportBodyOptions.None);
		}

		/// <summary>
		/// Loads the message from the specified file.
		/// <seealso cref="M:MailBee.Mime.MailMessage.SaveMessage(System.String)" />
		/// </summary>
		/// <param name="filename">The path to the file containing the message in MIME format. The common extension of MIME files is <i>.EML</i>.</param>
		/// <returns>
		/// <b>true</b> if the message was successfully loaded; otherwise, <b>false</b>.
		/// </returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <exception cref="T:MailBee.MailBeeDataParsingException">Outlook .MSG file is being loaded instead of MIME (.EML) and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>To save a message into a file, use <see cref="M:MailBee.Mime.MailMessage.SaveMessage(System.String)" /> method.</remarks>
		/// <example>This sample loads the message from .EML file and displays the subject of the message.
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
		/// Console.WriteLine(msg.Subject);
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
		/// Console.WriteLine(msg.Subject)
		/// </code>
		/// </example>
		// Token: 0x06002CDE RID: 11486 RVA: 0x000D5C10 File Offset: 0x000D4C10
		public bool LoadMessage(string filename)
		{
			if (filename == null || filename == string.Empty)
			{
				this.y = 22;
				throw new MailBeeInvalidArgumentException(this.y);
			}
			this.y = 0;
			return this.e(filename);
		}

		/// <overloads>Loads the message from a byte array, a stream, or a file.</overloads>
		/// <summary>
		/// Loads the message from a byte array.
		/// <seealso cref="M:MailBee.Mime.MailMessage.GetMessageRawData" />
		/// </summary>
		/// <param name="rawData">The byte array containing the MIME source of the message.</param>
		/// <returns>
		/// <b>true</b> if the message was successfully loaded; otherwise, <b>false</b>.
		/// </returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="rawData" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeDataParsingException">Outlook .MSG file is being loaded instead of MIME (.EML) and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>The MIME source of the message is the contents of .EML file (which you can import with <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" /> method).</para>
		/// <para>To get an existing message as a byte array, use <see cref="M:MailBee.Mime.MailMessage.GetMessageRawData" /> method.</para>
		/// <note>This method can change the contents of the source byte array. This may only occur in extremely rare case when line endings in there are
		/// single CR characters rather than CRLF pairs (correct endings) or single LF characters (incorrect but widely used). In this case,
		/// MailBee normalizes the data by replacing single CRs with LFs (not changing the length of the array). If for some reason you want to preserve the source data intact,
		/// make a copy of the source array before passing it to this method. To avoid unnecessary memory consumption, you can first check if
		/// the message data indeed contains CR line endings, and make a copy of the data only in this rare case.</note>
		/// </remarks>
		/// <example>This sample loads the message from a byte array and displays the subject of the message.
		/// Reading from a stream is used for demonstration purposes only. In real-world apps, it's easier to
		/// use <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" /> method to load a message from a file.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System.IO;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// byte[] msgBytes = null;
		/// using (BinaryReader br = new BinaryReader(File.OpenRead(@"C:\Docs\TestMail.eml")))
		/// {
		/// 	FileInfo fi = new FileInfo(@"C:\Docs\TestMail.eml");
		/// 	msgBytes = br.ReadBytes((int)fi.Length);
		/// }
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(msgBytes);
		/// Console.WriteLine(msg.Subject);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code.
		/// Imports System.IO
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msgBytes As Byte() = Nothing
		///
		/// Dim br As BinaryReader
		/// Try
		/// 	br = New BinaryReader(File.OpenRead("C:\Docs\TestMail.eml"))
		/// 	Dim fi As New FileInfo("C:\Docs\TestMail.eml")
		/// 	msgBytes = br.ReadBytes(fi.Length)
		/// Finally
		/// 	If Not br Is Nothing Then
		/// 		br.Close()
		/// 	End If
		/// End Try
		///
		/// Dim msg As New MailMessage
		/// msg.LoadMessage(msgBytes)
		/// Console.WriteLine(msg.Subject)
		/// </code>
		/// </example>
		// Token: 0x06002CDF RID: 11487 RVA: 0x000D5C44 File Offset: 0x000D4C44
		public bool LoadMessage(byte[] rawData)
		{
			if (rawData == null)
			{
				this.y = 21;
				throw new MailBeeInvalidArgumentException(this.y);
			}
			this.y = 0;
			ao ao = new ao(rawData);
			if (!this.b(ao))
			{
				return false;
			}
			this.a(ao);
			return true;
		}

		/// <summary>
		/// Loads the message from a stream.
		/// <seealso cref="M:MailBee.Mime.MailMessage.SaveMessage(System.IO.Stream)" />
		/// </summary>
		/// <param name="stream">The stream containing the MIME source of the message.</param>
		/// <returns><b>true</b> if the message was successfully loaded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="stream" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">A stream error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <exception cref="T:MailBee.MailBeeDataParsingException">Outlook .MSG file is being loaded instead of MIME (.EML) and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>To save a message into a stream, use <see cref="M:MailBee.Mime.MailMessage.SaveMessage(System.IO.Stream)" /> method.</remarks>
		/// <example>This sample loads the message from the stream and displays the subject of the message.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System.IO;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// using (FileStream fs = new FileStream(@"C:\Docs\TestMail.eml", FileMode.Open))
		/// {
		/// 	MailMessage msg = new MailMessage();
		/// 	msg.LoadMessage(fs);
		///
		/// 	Console.WriteLine(msg.Subject);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code.
		/// Imports System.IO
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// Dim fs As FileStream
		/// Try
		/// 	fs = New FileStream("C:\Docs\TestMail.eml", FileMode.Open)
		/// 	msg.LoadMessage(fs)
		/// 	Console.WriteLine(msg.Subject)
		/// Finally
		/// 	If Not fs Is Nothing Then
		/// 		fs.Close()
		/// 	End If
		/// End Try
		/// </code>
		/// </example>
		// Token: 0x06002CE0 RID: 11488 RVA: 0x000D5C8C File Offset: 0x000D4C8C
		public bool LoadMessage(Stream stream)
		{
			this.y = 0;
			if (stream == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			if (stream.CanRead)
			{
				ao ao = null;
				this.ag = null;
				try
				{
					if (this.ab.ParseHeaderOnly)
					{
						ao = ap.g(stream);
					}
					else
					{
						ao = ap.e(stream);
					}
				}
				catch (IOException ex)
				{
					this.y = 30;
					if (this.ae)
					{
						throw new MailBeeStreamException(30, ex);
					}
					return false;
				}
				if (!this.b(ao))
				{
					return false;
				}
				if (ao != null)
				{
					this.a(ao);
				}
				return true;
			}
			this.y = 40;
			if (this.ae)
			{
				throw new MailBeeStreamException(40);
			}
			return false;
		}

		/// <summary>
		/// Gets the filename of the file this message was loaded from.
		/// </summary>
		/// <value>The <i>filename</i> value of <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" /> method call used to load this message from the file,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if this message was not loaded from a file.</value>
		/// <remarks>
		/// <para>This property is especially useful if this <see cref="T:MailBee.Mime.MailMessage" /> object was created by MailBee itself, not by your code,
		/// and you need to somehow link the filename you supplied to MailBee and the actual <see cref="T:MailBee.Mime.MailMessage" /> object which was created
		/// by loading the message from that file.</para>
		/// <para>Imagine you used <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,System.Boolean,System.String,MailBee.Mime.EmailAddressCollection)" />
		/// method to create multiple send mail jobs from filenames of your stored .EML files. You then subscribed to some events of
		/// <see cref="T:MailBee.SmtpMail.Smtp" /> object, started processing enqueued send mail jobs, got an event triggered for certain
		/// <see cref="T:MailBee.Mime.MailMessage" /> object (like <see cref="E:MailBee.SmtpMail.Smtp.MessageSent" /> event) and want to know from which file
		/// the particular <see cref="T:MailBee.Mime.MailMessage" /> was loaded. <see cref="P:MailBee.Mime.MailMessage.Filename" /> property gives you the name of that file.</para>
		/// </remarks>
		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06002CE1 RID: 11489 RVA: 0x000D5D3C File Offset: 0x000D4D3C
		public string Filename
		{
			get
			{
				return this.ag;
			}
		}

		// Token: 0x06002CE2 RID: 11490 RVA: 0x000D5D44 File Offset: 0x000D4D44
		private bool e(string A_0)
		{
			this.ag = null;
			try
			{
				ao ao;
				if (this.ab.ParseHeaderOnly)
				{
					ao = ap.d(A_0);
				}
				else
				{
					ao = ap.b(A_0, true, 4096);
				}
				if (!this.b(ao))
				{
					return false;
				}
				this.a(ao);
				this.d(A_0);
				this.ag = A_0;
			}
			catch (MailBeeException ex)
			{
				this.y = ex.ErrorCode;
				if (this.ae)
				{
					throw;
				}
				return false;
			}
			return true;
		}

		// Token: 0x06002CE3 RID: 11491 RVA: 0x000D5DD0 File Offset: 0x000D4DD0
		private void d(string A_0)
		{
			if (string.Compare(Path.GetExtension(A_0), ".mht", true) == 0)
			{
				MimePart mimePart = this.MimeParts["text/html"];
				if (mimePart != null)
				{
					mimePart.Headers.Remove("Content-Disposition");
					string text = mimePart.Headers["Content-Location"];
					if (text != null)
					{
						int num = text.LastIndexOf('/');
						if (num > 0)
						{
							text = text.Substring(0, num + 1);
						}
						string bodyHtmlText = this.BodyHtmlText;
						foreach (object obj in this.Attachments)
						{
							Attachment attachment = (Attachment)obj;
							global::a.i.e.a(text, attachment, ref bodyHtmlText);
						}
						this.BodyHtmlText = bodyHtmlText;
					}
				}
			}
		}

		// Token: 0x06002CE4 RID: 11492 RVA: 0x000D5EB0 File Offset: 0x000D4EB0
		private bool b(ao A_0)
		{
			if (!global::a.i.k.b(A_0))
			{
				return true;
			}
			this.y = 44;
			if (this.ae)
			{
				throw new MailBeeDataParsingException(44);
			}
			return false;
		}

		// Token: 0x06002CE5 RID: 11493 RVA: 0x000D5ED5 File Offset: 0x000D4ED5
		private void a(ao A_0)
		{
			A_0 = global::a.i.k.a(A_0);
			this.Reset();
			this.NeedToRebuild = false;
			this.k = A_0;
			this.j = true;
		}

		/// <summary>
		/// Creates a plain text body from the existing HTML body of the message.
		/// <seealso cref="P:MailBee.Mime.MailMessage.Builder" />
		/// </summary>
		/// <returns>
		/// <b>true</b> if the plain-text body was successfully generated from the HTML body; <b>false</b> if the message
		/// did not have an HTML body.
		/// </returns>
		/// <remarks>
		/// <para>This method overwrites the original value of <see cref="P:MailBee.Mime.MailMessage.BodyPlainText" /> property if any.
		/// <see cref="P:MailBee.Mime.MailMessage.BodyHtmlText" /> is left intact (i.e. this method does not replace HTML body with plain-text body,
		/// it rather adds alternative plain-text version of the HTML body to the message).</para>
		/// <para>To make plain-text body be generated automatically when the message contains only HTML body,
		/// set <c>msg.<b>Builder</b>.HtmlToPlainMode = HtmlToPlainAutoConvert.IfNoPlain</c> prior to sending the message (assuming <c>msg</c>
		/// is <see cref="T:MailBee.Mime.MailMessage" /> instance).</para>
		/// <para>If you are parsing an existing message (received from the mail server, loaded from file, etc) rather than composing a new one,
		/// set <c>msg.<b>Parser</b>.HtmlToPlainMode = HtmlToPlainAutoConvert.IfNoPlain</c> instead.</para>
		/// </remarks>
		/// <example>This sample creates the HTML body of the message from .HTM file and converts it into the
		/// plain text body. Reading from stream and using <see cref="M:MailBee.Mime.MailMessage.MakePlainBodyFromHtmlBody" /> is for demonstration purposes only.
		/// In real world apps, it's easier to use <see cref="M:MailBee.Mime.MailMessage.LoadBodyText(System.String,MailBee.Mime.MessageBodyType,System.Text.Encoding,MailBee.Mime.ImportBodyOptions)" /> method to load the file and
		/// <see cref="P:MailBee.Mime.MessageBuilderConfig.HtmlToPlainMode">MailMessage.Builder.HtmlToPlainMode</see> property
		/// to enable automatic creating plain-text version of the HTML body.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System.IO;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// using (StreamReader sr = new StreamReader(@"C:\Temp\doc.htm"))
		/// {
		/// 	MailMessage msg = new MailMessage();
		/// 	msg.BodyHtmlText = sr.ReadToEnd();
		/// 	msg.MakePlainBodyFromHtmlBody();
		///
		/// 	Console.WriteLine(msg.BodyPlainText);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code.
		/// Imports System.IO
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// Dim sr As StreamReader
		/// Try
		/// 	sr = New StreamReader("C:\Temp\doc.htm")
		/// 	msg.BodyHtmlText = sr.ReadToEnd()
		/// 	msg.MakePlainBodyFromHtmlBody()
		///
		/// 	Console.WriteLine(msg.BodyPlainText)
		/// Finally
		/// 	If Not sr Is Nothing Then
		/// 		sr.Close()
		/// 	End If
		/// End Try
		/// </code>
		/// </example>
		// Token: 0x06002CE6 RID: 11494 RVA: 0x000D5EFC File Offset: 0x000D4EFC
		public bool MakePlainBodyFromHtmlBody()
		{
			this.y = 0;
			this.i();
			if (this.p["text/html"] != null)
			{
				this.BodyPlainText = global::a.i.b.a(this.p["text/html"].Text, this.aa.HtmlToPlainOptions, false);
				return true;
			}
			this.y = 318;
			return false;
		}

		/// <summary>
		/// Resets all the properties of the <see cref="T:MailBee.Mime.MailMessage" /> object to the default values.
		/// <seealso cref="M:MailBee.Mime.MailMessage.Clear(MailBee.Mime.MessageElements)" />
		/// </summary>
		/// <remarks>
		/// <para>This method allows processing multiple messages without re-creating <see cref="T:MailBee.Mime.MailMessage" /> object for every message.</para>
		/// <para>All information contained in the fields of the <see cref="T:MailBee.Mime.MailMessage" /> object will be lost after using this method.
		/// Also, this method will delete any temporary files which could have been earlier created for this <see cref="T:MailBee.Mime.MailMessage" /> object: although MailBee parses messages in memory,
		/// the developer may explicitly request automatic saving of the message as HTML file with <see cref="P:MailBee.Mime.MessageParserConfig.AutoSaveHtmlMode">MailMessage.Parser.AutoSaveHtmlMode</see> property or
		/// using <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles(System.String,MailBee.Mime.VirtualMappingType,MailBee.Mime.MessageFolderBehavior)" /> method.
		/// Such temporary files are deleted by the object destructor and by <see cref="M:MailBee.Mime.MailMessage.Reset" /> and <see cref="M:MailBee.Mime.MailMessage.Dispose" /> methods.</para>
		/// </remarks>
		/// <example> This sample loads the message from .EML file, shows its subject, resets the message and displays the subject again (it will be empty value second time).
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		/// Console.WriteLine(msg.Subject);
		/// msg.Reset();
		/// Console.WriteLine(msg.Subject);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		/// Console.WriteLine(msg.Subject)
		/// msg.Reset()
		/// Console.WriteLine(msg.Subject)
		/// </code>
		/// </example>
		// Token: 0x06002CE7 RID: 11495 RVA: 0x000D5F64 File Offset: 0x000D4F64
		public void Reset()
		{
			if (this.ab == null)
			{
				this.ab = new MessageParserConfig(this);
			}
			if (this.aa == null)
			{
				this.aa = new MessageBuilderConfig(this);
			}
			this.z = new MailMerge(this);
			this.q = "utf-8";
			this.l = new MimePart(this);
			this.s = 0;
			this.t = null;
			this.h = false;
			this.u = true;
			this.d = false;
			this.g = false;
			this.ah = null;
			this.y = 0;
			this.e = 0;
			this.f = "";
			this.i = false;
			this.j = false;
			this.ac = 1;
			this.ad = 1;
			this.k = new ao(new byte[0]);
			this.v = false;
			this.w = false;
			this.x = MessageVerificationFlags.None;
			this.n = 0;
			this.af = new TimeStampCollection();
			this.Headers.Add("MIME-Version", "1.0", false);
			this.Headers.Add("Content-Type", "text/plain", false);
			this.Headers.Add("X-Mailer", string.Format(CultureInfo.InvariantCulture, "MailBee.NET {0}", new object[] { this.Version }), false);
			this.Headers.Add("Content-Transfer-Encoding", "quoted-printable", false);
			this.m = new MimePartCollection();
			this.m.b(this.l);
			this.o = new AttachmentCollection(this);
			this.p = new TextBodyPartCollection(this);
			this.p.Add(new TextBodyPart(this.l));
			this.a(true);
			this.b = string.Empty;
			this.c = false;
			this.ag = null;
		}

		/// <summary>
		/// Saves the HTML body of the message and all inline pictures and other inline objects to disk.
		/// <seealso cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles" />
		/// </summary>
		/// <param name="filename">The HTML file to be written to.</param>
		/// <returns>
		/// <b>true</b> if the body was successfully saved; otherwise, <b>false</b>.
		/// </returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>All links to the embedded objects (pictures, CSS tables, etc) contained in the generated HTML file
		/// are automatically corrected to match the filenames assigned to these files when they were saved to disk.</para>
		/// <para>By default, embedded objects are saved in the same folder where the HTML file resides. To store related files in another folder,
		/// set <c>msg.Parser.WorkingFolder</c> property prior to calling any method which can save related files.</para>
		/// <para>Seting <c>msg.Parser.WorkingFolder</c> property value to some absolute path is mandatory in case if the HMTL in the e-mail message contains BASE tag
		/// (relative paths in URLs won't work correctly when BASE tag is present). Luckily, BASE tag is commonly not used in e-mail nowadays.</para>
		/// <para>You can also tell MailBee to automatically save the message as HTML file to disk when the message gets parsed
		/// by setting <c>msg.Parser.AutoSaveHtmlMode = HtmlMessageAutoSaving.SaveMessageHtmAndRelatedFiles</c>
		/// (assuming <c>msg</c> is <see cref="T:MailBee.Mime.MailMessage" /> instance). Another option is using <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles" /> method and its overloads.</para>
		/// <para>If you're getting non-Latin characters not being displayed correctly in resulting HTML files, consider setting <see cref="P:MailBee.Mime.MessageParserConfig.WriteUtf8ByteOrderMark" />
		/// to <b>true</b> (like in the sample code below).</para>
		/// <note>You may consider much simpler way of showing HTML e-mails with embedded images by direct base64 embedding of these images into the HTML.
		/// Use <see cref="M:MailBee.Mime.MailMessage.GetHtmlWithBase64EncodedRelatedFiles" /> method for that. You can then save its result into an HTML file.</note>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and generates HTML file containing the HTML body of this message.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		/// msg.Parser.WriteUtf8ByteOrderMark = true;
		/// msg.SaveHtmlAndRelatedFiles(@"C:\Temp\doc.htm");
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		/// msg.Parser.WriteUtf8ByteOrderMark = True
		/// msg.SaveHtmlAndRelatedFiles("C:\Temp\doc.htm")
		/// </code>
		/// </example>
		// Token: 0x06002CE8 RID: 11496 RVA: 0x000D613C File Offset: 0x000D513C
		public bool SaveHtmlAndRelatedFiles(string filename)
		{
			if (filename == null || filename == string.Empty)
			{
				this.y = 22;
				throw new MailBeeInvalidArgumentException(this.y);
			}
			this.y = 0;
			try
			{
				string text = this.ab.WorkingFolder;
				if (text == null)
				{
					text = Path.GetTempPath();
				}
				else if (text == string.Empty)
				{
					text = Directory.GetParent(filename).FullName.ToString();
				}
				if (File.Exists(filename))
				{
					ap.c(filename);
				}
				string text2 = this.b(text, VirtualMappingType.NonWeb, MessageFolderBehavior.DoNotCreate, true);
				Encoding encoding;
				if (this.Charset == null || this.Charset == string.Empty)
				{
					encoding = this.ab.EncodingDefault;
				}
				else
				{
					encoding = bb.a(this.Charset);
				}
				byte[] bytes = encoding.GetBytes(text2);
				byte[] array = ((encoding == Encoding.UTF8 && this.ab.WriteUtf8ByteOrderMark) ? global::a.i.k.a(bytes) : null);
				ap.b(filename, bytes, array);
			}
			catch (MailBeeIOException ex)
			{
				this.y = ex.ErrorCode;
				if (this.ae)
				{
					throw;
				}
				return false;
			}
			return true;
		}

		/// <summary>
		/// Saves a message into the specified file.
		/// <seealso cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" />
		/// </summary>
		/// <param name="filename">The name of the file where it should be saved.</param>
		/// <returns>
		/// <b>true</b> if the message was successfully saved; otherwise, <b>false</b>.
		/// </returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>
		/// The common file extension of e-mails in MIME format is .EML. If you need to produce an .MSG file which can be opened by MS Outlook, use methods of <see cref="T:MailBee.Outlook.MsgConvert" /> class.
		/// </para>
		/// <para>
		/// The developer can use <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" /> method to load the previously saved message.
		/// </para>
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Mime.MailMessage" /> class overview.
		/// </example>
		// Token: 0x06002CE9 RID: 11497 RVA: 0x000D625C File Offset: 0x000D525C
		public bool SaveMessage(string filename)
		{
			if (filename == null || filename == string.Empty)
			{
				this.y = 22;
				throw new MailBeeInvalidArgumentException(this.y);
			}
			this.y = 0;
			this.h();
			try
			{
				if (File.Exists(filename))
				{
					ap.c(filename);
				}
				ap.b(filename, this.k.d(), this.k.b(), this.k.e(), null);
			}
			catch (MailBeeIOException ex)
			{
				this.y = ex.ErrorCode;
				if (this.ae)
				{
					throw;
				}
				return false;
			}
			return true;
		}

		/// <overloads>Saves a message into the specified file or stream.</overloads>
		/// <summary>
		/// Saves a message into the specified stream.
		/// <seealso cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" />
		/// </summary>
		/// <param name="stream">The stream where the message should be saved.</param>
		/// <returns>
		/// <b>true</b> if the message was successfully saved; otherwise, <b>false</b>.
		/// </returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="stream" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">The given stream does not support writing or stream I/O error occurred, and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is true.</exception>
		/// <remarks>
		/// <para>
		/// The stream should already be opened for reading before this method can be called.
		/// </para>
		/// <para>
		/// The developer can use <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.IO.Stream)" /> method to load the previously saved message.
		/// </para>
		/// <para>If you need to produce a stream in .MSG format (which can then be opened in MS Outlook), use methods of <see cref="T:MailBee.Outlook.MsgConvert" /> class.</para>
		/// </remarks>
		/// <example>This sample loads the message from .EML file and saves it into the stream.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System.IO;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		/// using (FileStream fs = new FileStream(@"C:\Temp\msg.eml", FileMode.CreateNew))
		/// {
		/// 	msg.SaveMessage(fs);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code.
		/// Imports System.IO
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		/// Dim fs As FileStream
		/// Try
		/// 	fs = New FileStream("C:\Temp\msg.eml", FileMode.CreateNew)
		/// 	msg.SaveMessage(fs)
		/// Finally
		/// 	If Not fs Is Nothing Then
		/// 		fs.Close()
		/// 	End If
		/// End Try
		/// </code>
		/// </example>
		// Token: 0x06002CEA RID: 11498 RVA: 0x000D6304 File Offset: 0x000D5304
		public bool SaveMessage(Stream stream)
		{
			if (stream == null)
			{
				this.y = 21;
				throw new MailBeeInvalidArgumentException(this.y);
			}
			if (stream.CanWrite)
			{
				this.y = 0;
				this.h();
				try
				{
					stream.Write(this.k.c(), 0, this.k.e());
				}
				catch (IOException ex)
				{
					this.y = 30;
					if (this.ae)
					{
						throw new MailBeeStreamException(30, ex);
					}
					return false;
				}
				return true;
			}
			this.y = 41;
			if (this.ae)
			{
				throw new MailBeeStreamException(this.y);
			}
			return false;
		}

		/// <summary>
		/// Sets the date of the message creation as a string.
		/// <seealso cref="P:MailBee.Mime.MailMessage.Date" />
		/// </summary>
		/// <param name="date">A string in RFC822 data format containing the date and time of the moment when the message was composed.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="date" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// <para>This method sets the value of Date header of the message. The value should be in RFC822 format (like <i>Tue, 09 Oct 2007 12:36:00 -0300</i>),
		/// but this method allows setting any value except a null reference. If you specify it as an empty string,
		/// Date header will not be added to the message at all.</para>
		/// <para>This method by default won't allow out-of-range values in date parts (for instance, 79 seconds while 59 is the maximum allowed value). You can, however,
		/// enable <see cref="P:MailBee.Global.FixBadDates" /> to let MailBee tolerate some not significant errors (although this is not recommended).</para>
		/// <para>To set this date as <see cref="T:System.DateTime" /> value, use <see cref="P:MailBee.Mime.MailMessage.Date" /> property.</para>
		/// <note>MailBee sets the date automatically to the current datetime when the message gets
		/// sent or submitted to the pickup folder. To suppress this, set <c>msg.Builder.SetDateOnSend = false</c> (assuming <c>msg</c> is
		/// <see cref="T:MailBee.Mime.MailMessage" /> instance) prior to sending the message.</note>
		/// </remarks>
		/// <example>This sample creates a new message and sets the the date when it was composed.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class).
		/// MailMessage msg = new MailMessage();
		/// Console.WriteLine(msg.Date.ToString());
		/// msg.SetDateFromString("Thu, 31 Mar 2005 17:34:25 -0400");
		/// Console.WriteLine(msg.Date.ToString());
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim msg As New MailMessage
		/// Console.WriteLine(msg.Date.ToString())
		/// msg.SetDateFromString("Thu, 31 Mar 2005 17:34:25 -0400")
		/// Console.WriteLine(msg.Date.ToString())
		/// </code>
		/// </example>
		// Token: 0x06002CEB RID: 11499 RVA: 0x000D63AC File Offset: 0x000D53AC
		public void SetDateFromString(string date)
		{
			if (date == null)
			{
				this.y = 21;
				throw new MailBeeInvalidArgumentException(this.y);
			}
			this.y = 0;
			this.i();
			Header header = this.Headers.a("Date");
			if (header != null)
			{
				header.Value = date;
			}
			else
			{
				this.Headers.Add("Date", date, false);
			}
			this.i = true;
		}

		/// <summary>
		/// Saves the message into XML stream using the specified <see cref="T:System.Xml.XmlWriter" /> object.
		/// </summary>
		/// <param name="xmlWriter">An <see cref="T:System.Xml.XmlWriter" /> object.</param>
		/// <returns>
		/// <b>true</b> if the message was successfully saved to .XML file; otherwise, <b>false</b>.
		/// </returns>
		/// <remarks>
		/// The saved message can be loaded back from .XML file using the <see cref="M:MailBee.Mime.MailMessage.Deserialize(System.Xml.XmlReader)" /> method.
		/// </remarks>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="xmlWriter" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <example>This sample loads the message from .EML file and saves this message to .XML file.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using System.Xml;
		/// using System.Text;
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		/// MailMessage msg = new MailMessage();
		/// msg.LoadMessage(@"C:\Docs\TestMail.eml");
		/// XmlTextWriter xtw = null;
		/// try
		/// {
		/// 	xtw = new XmlTextWriter(@"C:\Temp\msg.xml", Encoding.UTF8);
		/// 	msg.Serialize(xtw);
		/// }
		/// finally
		/// {
		/// 	if (xtw != null) xtw.Close();
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code.
		/// Imports System.Xml
		/// Imports System.Text
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		/// Dim msg As New MailMessage
		/// msg.LoadMessage("C:\Docs\TestMail.eml")
		/// Dim xtw As XmlTextWriter = Nothing
		/// Try
		/// 	xtw = New XmlTextWriter("C:\Temp\msg.xml", Encoding.UTF8)
		/// 	msg.Serialize(xtw)
		/// Finally
		/// 	If Not xtw Is Nothing Then
		/// 		xtw.Close()
		/// 	End If
		/// End Try
		/// </code>
		/// </example>
		// Token: 0x06002CEC RID: 11500 RVA: 0x000D6414 File Offset: 0x000D5414
		public bool Serialize(XmlWriter xmlWriter)
		{
			if (xmlWriter == null)
			{
				this.y = 21;
				throw new MailBeeInvalidArgumentException(this.y);
			}
			this.y = 0;
			if (this.NeedToRebuild)
			{
				this.aa.Apply();
			}
			this.ab.Apply();
			xmlWriter.WriteStartDocument();
			xmlWriter.WriteStartElement("MailMessage");
			this.MimePartTree.a(xmlWriter);
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndDocument();
			return true;
		}

		/// <overloads>Saves the message into the specified .XML file or XML stream.</overloads>
		/// <summary>
		/// Saves the message into the specified .XML file.
		/// <seealso cref="M:MailBee.Mime.MailMessage.Deserialize(System.Xml.XmlReader)" />
		/// </summary>
		/// <param name="filename">The path to the .XML file to be saved.</param>
		/// <returns>
		/// <b>true</b> if the message was successfully saved to .XML file; otherwise, <b>false</b>.
		/// </returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// The saved message can be loaded back with <see cref="M:MailBee.Mime.MailMessage.Deserialize(System.String)" /> method.
		/// </remarks>
		/// <example>The example is available in <see cref="M:MailBee.Mime.MailMessage.Deserialize(System.Xml.XmlReader)" /> method documentation.
		/// </example>
		// Token: 0x06002CED RID: 11501 RVA: 0x000D6488 File Offset: 0x000D5488
		public bool Serialize(string filename)
		{
			if (filename == null || filename == string.Empty)
			{
				this.y = 22;
				throw new MailBeeInvalidArgumentException(this.y);
			}
			this.y = 0;
			if (this.NeedToRebuild)
			{
				this.aa.Apply();
			}
			this.ab.Apply();
			bool flag = false;
			XmlWriter xmlWriter = null;
			FileStream fileStream = null;
			try
			{
				fileStream = new FileStream(filename, FileMode.Create, FileAccess.Write);
				xmlWriter = XmlWriter.Create(fileStream, new XmlWriterSettings
				{
					Encoding = Encoding.UTF8,
					Indent = true
				});
				flag = this.Serialize(xmlWriter);
			}
			catch (UnauthorizedAccessException ex)
			{
				this.y = 32;
				if (this.ae)
				{
					throw new MailBeeIOException(32, ex);
				}
				return false;
			}
			catch (IOException ex2)
			{
				this.y = 30;
				if (this.ae)
				{
					throw new MailBeeIOException(30, ex2);
				}
				return false;
			}
			finally
			{
				if (xmlWriter != null)
				{
					xmlWriter.Close();
				}
				if (fileStream != null)
				{
					fileStream.Close();
				}
			}
			return flag;
		}

		/// <summary>
		/// Sets a new unique value of Message-ID header and returns it.
		/// </summary>
		/// <param name="domain">The domain name to be put in the <see cref="P:MailBee.Mime.MailMessage.MessageID" /> field. 
		/// If a null reference or an empty string, the local computer name is used.</param>
		/// <returns>
		/// A string containing the new unique value Message-ID value (with angle brackets).
		/// </returns>
		/// <remarks>
		/// <para>
		/// Message-ID value is composed of the current thread ID + "." + the random string + "@" + the domain name.
		/// This value is then enclosed in angle brackets (&lt;&gt;) and assigned to <see cref="P:MailBee.Mime.MailMessage.MessageID" /> property.
		/// </para>
		/// <para>You can set Message-ID value manually using <see cref="P:MailBee.Mime.MailMessage.MessageID" /> property.</para>
		/// <note>MailBee automatically sets unique Message-ID value when the mail message is being sent (or submitted to the pickup folder)
		/// unless <see cref="P:MailBee.Mime.MessageBuilderConfig.SetMessageIDOnSend">MailMessage.Builder.SetMessageIDOnSend</see> property is set to <b>false</b>.</note>
		/// </remarks>
		/// <example>This sample creates a new message and sets its Message-ID.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.Mime;
		///
		/// // The actual code (put it into a method of your class)
		/// MailMessage msg = new MailMessage();
		/// Console.WriteLine(msg.MessageID);
		/// msg.SetUniqueMessageID("afterlogic.com");
		/// Console.WriteLine(msg.MessageID);
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.Mime
		///
		/// ' The actual code (put it into a method of your class)
		/// Dim msg As New MailMessage
		/// Console.WriteLine(msg.MessageID)
		/// msg.SetUniqueMessageID("afterlogic.com")
		/// Console.WriteLine(msg.MessageID)
		/// </code>
		/// </example>
		// Token: 0x06002CEE RID: 11502 RVA: 0x000D6598 File Offset: 0x000D5598
		public string SetUniqueMessageID(string domain)
		{
			this.y = 0;
			this.i();
			if (domain == null || domain.Length == 0)
			{
				domain = Dns.GetHostName();
			}
			string text = string.Format(CultureInfo.InvariantCulture, "<{0}.{1}@{2}>", new object[]
			{
				Thread.GetDomainID().ToString(CultureInfo.InvariantCulture),
				global::a.i.k.a(),
				domain
			});
			if (this.Headers.c(this.Headers.a("Message-ID")))
			{
				this.Headers.a("Message-ID").Value = text;
			}
			else
			{
				this.Headers.b(new Header("Message-ID", text));
			}
			return text;
		}

		// Token: 0x06002CEF RID: 11503 RVA: 0x000D6648 File Offset: 0x000D5648
		private void i()
		{
			if (this.j)
			{
				this.ab.Apply();
			}
		}

		// Token: 0x06002CF0 RID: 11504 RVA: 0x000D6660 File Offset: 0x000D5660
		internal string f(string A_0)
		{
			if (this.ab.CharsetConverter.ConversionMode == StringConversionMode.NoConversion)
			{
				return A_0;
			}
			string text2;
			try
			{
				string text = ((this.Charset == null || this.Charset.Length == 0) ? Global.DefaultEncoding.HeaderName : this.Charset);
				text2 = global::a.i.l.a(A_0, this.ab.CharsetConverter.ConversionMode, bb.a(text), this.ab.CharsetConverter.DestinationEncoding, this.ab.CharsetConverter.CustomByteEncoding);
			}
			catch
			{
				text2 = A_0;
			}
			return text2;
		}

		// Token: 0x06002CF1 RID: 11505 RVA: 0x000D6700 File Offset: 0x000D5700
		private void h()
		{
			if (this.NeedToRebuild || this.aa.NeedToRebuild)
			{
				TextBodyPart textBodyPart = this.p["text/html"];
				TextBodyPart textBodyPart2 = this.p["text/plain"];
				if (this.aa.HtmlToPlainMode == HtmlToPlainAutoConvert.IfHtml)
				{
					if (textBodyPart != null && textBodyPart.Text != null && textBodyPart.Text.Length != 0)
					{
						this.BodyPlainText = global::a.i.b.a(textBodyPart.Text, this.aa.HtmlToPlainOptions, false);
						this.BodyParts.Plain.CharsetInternal = this.BodyParts.Html.CharsetInternal;
					}
				}
				else if (this.aa.HtmlToPlainMode == HtmlToPlainAutoConvert.IfNoPlain && textBodyPart != null && textBodyPart.Text != null && textBodyPart.Text.Length > 0 && (textBodyPart2 == null || textBodyPart2.Text == null || textBodyPart2.Text.Length == 0))
				{
					this.BodyPlainText = global::a.i.b.a(textBodyPart.Text, this.aa.HtmlToPlainOptions, false);
					this.BodyParts.Plain.CharsetInternal = this.BodyParts.Html.CharsetInternal;
				}
				MimePart mimePart = this.e();
				mimePart = this.g(mimePart);
				this.l = mimePart;
				bool headersAsHtml = this.ab.HeadersAsHtml;
				this.ab.HeadersAsHtmlInternal = false;
				try
				{
					this.k = this.l.a(this.g());
				}
				finally
				{
					this.ab.HeadersAsHtmlInternal = headersAsHtml;
				}
				this.NeedToRebuild = false;
				this.aa.NeedToRebuild = false;
			}
		}

		// Token: 0x06002CF2 RID: 11506 RVA: 0x000D68A8 File Offset: 0x000D58A8
		private ao g()
		{
			if (this.aa.BuildHeaderOnly)
			{
				return this.k;
			}
			int num = 4096;
			foreach (object obj in this.p)
			{
				TextBodyPart textBodyPart = (TextBodyPart)obj;
				num += 1024;
				if (textBodyPart.TransferEncoding == MailTransferEncoding.Base64)
				{
					num += global::a.i.h.a(textBodyPart.Text.Length, Global.UnwrappedLineLengthLimit, 1.2f);
				}
				else if (textBodyPart.TransferEncoding == MailTransferEncoding.QuotedPrintable)
				{
					num += textBodyPart.Text.Length * 3;
				}
				else
				{
					num += textBodyPart.Text.Length;
				}
			}
			foreach (object obj2 in this.o)
			{
				Attachment attachment = (Attachment)obj2;
				num += 1024;
				if (attachment.AsMimePart != null)
				{
					if (attachment.AsMimePart.MimePartTransferEncoding == MailTransferEncoding.Base64)
					{
						num += global::a.i.h.a(attachment.Size, Global.UnwrappedLineLengthLimit, 1.2f);
					}
					else if (attachment.AsMimePart.MimePartTransferEncoding == MailTransferEncoding.QuotedPrintable)
					{
						num += attachment.Size * 3;
					}
					else
					{
						num += attachment.Size;
					}
				}
				else
				{
					num += global::a.i.h.a(attachment.Size, Global.UnwrappedLineLengthLimit, 1.2f);
				}
			}
			return new ao(new byte[num], 0);
		}

		// Token: 0x06002CF3 RID: 11507 RVA: 0x000D6A40 File Offset: 0x000D5A40
		internal void r()
		{
			if (this.k.e() < this.n)
			{
				this.u = false;
			}
			global::a.i.k.c(this.k);
			this.l = MimePart.a(this.k, this);
			this.f();
		}

		// Token: 0x06002CF4 RID: 11508 RVA: 0x000D6A80 File Offset: 0x000D5A80
		private void f()
		{
			this.m.b();
			this.h(this.l);
			this.q = string.Empty;
			foreach (object obj in this.m)
			{
				MimePart mimePart = (MimePart)obj;
				if (MimePart.b(mimePart) && (this.q == null || this.q.Length == 0))
				{
					this.q = mimePart.CharsetInternal;
					break;
				}
			}
			if (this.q == null || this.q.Length == 0)
			{
				foreach (object obj2 in this.m)
				{
					MimePart mimePart2 = (MimePart)obj2;
					if (MimePart.b(mimePart2) && mimePart2.ContentType.ToLower() == "text/html")
					{
						string text = global::a.i.e.a(mimePart2.PartValueAsString);
						if (text != null)
						{
							this.q = text.Split(new char[] { '=' })[1];
							break;
						}
					}
				}
			}
			if (this.q != null && this.q.Length > 0)
			{
				foreach (object obj3 in this.m)
				{
					MimePart mimePart3 = (MimePart)obj3;
					if (MimePart.b(mimePart3) && (mimePart3.Charset == null || mimePart3.Charset == string.Empty))
					{
						mimePart3.a(this.q, false);
					}
				}
			}
			if (this.ab.EncodingOverride == null && this.q != null && this.q.Length != 0 && !global::a.i.h.a(bb.a(this.q)))
			{
				foreach (object obj4 in this.m)
				{
					MimePart mimePart4 = (MimePart)obj4;
					for (int i = 0; i < mimePart4.Headers.Count; i++)
					{
						Header header = mimePart4.Headers[i];
						if (string.Compare(header.Name, "Subject", true) == 0 || string.Compare(header.Name, "Content-Type", true) == 0 || string.Compare(header.Name, "To", true) == 0 || string.Compare(header.Name, "Cc", true) == 0 || string.Compare(header.Name, "Bcc", true) == 0 || string.Compare(header.Name, "Reply-To", true) == 0 || string.Compare(header.Name, "From", true) == 0 || string.Compare(header.Name, "Content-Disposition", true) == 0)
						{
							string text2;
							if (string.Compare(header.Name, "Subject", true) == 0 || string.Compare(header.Name, "To", true) == 0 || string.Compare(header.Name, "Cc", true) == 0 || string.Compare(header.Name, "Bcc", true) == 0 || string.Compare(header.Name, "Reply-To", true) == 0 || string.Compare(header.Name, "From", true) == 0)
							{
								text2 = bb.a(this.q).GetString(header.RawBody.g(), 0, header.RawBody.g().Length);
							}
							else
							{
								text2 = header.a(MailTransferEncoding.QuotedPrintable, this.q);
							}
							header = Header.a(text2);
							if (header != null)
							{
								mimePart4.Headers[i] = header;
								mimePart4.Headers[i].ParentCollection = mimePart4.Headers;
							}
						}
					}
				}
			}
			this.b();
			this.a(this.l.Headers);
		}

		// Token: 0x06002CF5 RID: 11509 RVA: 0x000D6EE4 File Offset: 0x000D5EE4
		private void h(MimePart A_0)
		{
			this.m.b(A_0);
			if (A_0.SubParts != null)
			{
				foreach (object obj in A_0.SubParts)
				{
					MimePart mimePart = (MimePart)obj;
					this.h(mimePart);
				}
			}
			this.m.NeedToRebuild = false;
		}

		// Token: 0x06002CF6 RID: 11510 RVA: 0x000D6F60 File Offset: 0x000D5F60
		private MimePart g(MimePart A_0)
		{
			HeaderCollection headerCollection = new HeaderCollection();
			foreach (object obj in A_0.Headers)
			{
				Header header = (Header)obj;
				headerCollection.b(header);
			}
			for (int i = this.Headers.Count - 1; i >= 0; i--)
			{
				Header header2 = this.Headers[i];
				if (header2.Value != null && header2.Value.Length != 0 && (!(header2.Name.ToLower() == "content-disposition") || !(header2.Value.ToLower() == "attachment") || A_0.SubParts == null || A_0.SubParts.Count <= 0) && (!(header2.Name.ToLower() == "content-transfer-encoding") || A_0.SubParts == null || A_0.SubParts.Count <= 0) && !headerCollection.Exists(header2.Name))
				{
					A_0.Headers.a(0, header2);
				}
			}
			int j = 0;
			while (j < A_0.Headers.Count)
			{
				if (A_0.Headers[j].Value == null || A_0.Headers[j].Value.Length == 0)
				{
					A_0.Headers.RemoveAt(j);
				}
				else
				{
					j++;
				}
			}
			return A_0;
		}

		// Token: 0x06002CF7 RID: 11511 RVA: 0x000D70F4 File Offset: 0x000D60F4
		private MimePart e()
		{
			MimePart mimePart = new MimePart(this);
			if (this.aa.BuildHeaderOnly)
			{
				return mimePart;
			}
			if (this.m.NeedToRebuild)
			{
				if (this.m.Count > 1 && this.m["text/plain"] == null && this.m["text/html"] == null)
				{
					this.BodyPlainText = null;
				}
				HeaderCollection headerCollection = new HeaderCollection();
				this.d();
				if (this.m["text/plain"] != null)
				{
					headerCollection.a(global::a.i.k.b(this.m["text/plain"].Headers));
				}
				if (this.m["text/html"] != null)
				{
					headerCollection.a(global::a.i.k.b(this.m["text/html"].Headers));
				}
				mimePart = this.c();
				headerCollection.a(global::a.i.k.b(mimePart.Headers));
				mimePart = this.f(mimePart);
				headerCollection.a(global::a.i.k.b(mimePart.Headers));
				mimePart = this.e(mimePart);
				headerCollection.a(global::a.i.k.b(mimePart.Headers));
				mimePart = this.d(mimePart);
				headerCollection.a(global::a.i.k.b(mimePart.Headers));
				mimePart = this.c(mimePart);
				headerCollection.a(global::a.i.k.b(mimePart.Headers));
				mimePart.Headers = global::a.i.k.a(headerCollection, mimePart.Headers);
			}
			else
			{
				this.d();
				mimePart = this.c();
				mimePart = this.f(mimePart);
				mimePart = this.e(mimePart);
				mimePart = this.d(mimePart);
				mimePart = this.c(mimePart);
			}
			return mimePart;
		}

		// Token: 0x06002CF8 RID: 11512 RVA: 0x000D7290 File Offset: 0x000D6290
		private void d()
		{
			this.h = false;
			if (this.BodyParts.Count > 1)
			{
				int num = 0;
				foreach (object obj in this.BodyParts)
				{
					TextBodyPart textBodyPart = (TextBodyPart)obj;
					if (textBodyPart.Text != null && textBodyPart.Text.Length > 0)
					{
						num++;
					}
				}
				if (num > 1)
				{
					this.h = true;
				}
			}
			this.g = false;
			this.d = false;
			using (IEnumerator enumerator = this.Attachments.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (((Attachment)enumerator.Current).IsRelated)
					{
						this.g = true;
					}
					else
					{
						this.d = true;
					}
				}
			}
		}

		// Token: 0x06002CF9 RID: 11513 RVA: 0x000D7384 File Offset: 0x000D6384
		private MimePart c()
		{
			MimePart mimePart = new MimePart(this);
			if (this.h)
			{
				mimePart = this.m["multipart/alternative"];
				if (mimePart == null || mimePart.NeedToRebuild || this.p.NeedToRebuild)
				{
					HeaderCollection headerCollection = new HeaderCollection();
					byte[] array = new byte[0];
					bool flag = false;
					if (mimePart != null)
					{
						headerCollection = mimePart.Headers;
						array = mimePart.PartValueAsBytes;
						flag = true;
						this.m.a(mimePart);
					}
					mimePart = new MimePart(this);
					this.m.b(mimePart);
					if (flag)
					{
						mimePart.Headers = headerCollection;
						mimePart.PartValueAsBytes = array;
					}
					else
					{
						Header header = new Header("Content-Type", "multipart/alternative");
						header.HeaderParameters = new global::a.i.j();
						global::a.i.n n = new global::a.i.n("boundary", this.x());
						header.HeaderParameters.c(n);
						mimePart.Headers.b(header);
					}
					if (!Global.PreserveMimePartOrder)
					{
						if (this.p.Plain != null && this.p.Plain.Text != null && this.p.Plain.Text.Length != 0)
						{
							mimePart.SubPartsInternal.b(this.p.Plain.AsMimePart);
						}
						if (this.p.Html != null && this.p.Html.Text != null && this.p.Html.Text.Length != 0)
						{
							mimePart.SubPartsInternal.b(this.p.Html.AsMimePart);
						}
					}
					using (IEnumerator enumerator = this.p.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							TextBodyPart textBodyPart = (TextBodyPart)obj;
							if (textBodyPart.Text != null && textBodyPart.Text.Length != 0 && !mimePart.SubPartsInternal.c(textBodyPart.AsMimePart))
							{
								mimePart.SubPartsInternal.b(textBodyPart.AsMimePart);
							}
						}
						return mimePart;
					}
				}
				return mimePart;
			}
			if (this.p.Count <= 0)
			{
				return this.l;
			}
			if (this.p[0] != null)
			{
				MimePart mimePart2 = null;
				for (int i = 0; i < this.p.Count; i++)
				{
					if (this.p[i] != null && this.p[i].Text != null && this.p[i].Text != string.Empty)
					{
						mimePart2 = this.p[i].AsMimePart;
					}
				}
				if (mimePart2 == null)
				{
					mimePart2 = this.p[0].AsMimePart;
				}
				return mimePart2;
			}
			return mimePart;
		}

		// Token: 0x06002CFA RID: 11514 RVA: 0x000D7664 File Offset: 0x000D6664
		private MimePart f(MimePart A_0)
		{
			MimePart mimePart = new MimePart(this);
			if (!this.g || A_0.IsSigned)
			{
				return A_0;
			}
			mimePart = this.m["multipart/related"];
			if (mimePart == null || mimePart.NeedToRebuild || this.p.NeedToRebuild || this.o.NeedToRebuild)
			{
				HeaderCollection headerCollection = new HeaderCollection();
				byte[] array = new byte[0];
				bool flag = false;
				if (mimePart != null)
				{
					headerCollection = mimePart.Headers;
					array = mimePart.PartValueAsBytes;
					flag = true;
					this.m.a(mimePart);
				}
				mimePart = new MimePart(this);
				this.m.b(mimePart);
				if (flag)
				{
					mimePart.Headers = headerCollection;
					mimePart.PartValueAsBytes = array;
				}
				else
				{
					Header header = new Header("Content-Type", "multipart/related");
					header.HeaderParameters = new global::a.i.j();
					global::a.i.n n = new global::a.i.n("boundary", this.x());
					header.HeaderParameters.c(n);
					mimePart.Headers.b(header);
				}
				MimePart mimePart2 = MimePart.a(A_0, "multipart/alternative");
				if (mimePart2 != null)
				{
					mimePart.SubPartsInternal.b(mimePart2);
				}
				else
				{
					mimePart.SubPartsInternal.b(A_0);
				}
				return this.b(mimePart);
			}
			return mimePart;
		}

		// Token: 0x06002CFB RID: 11515 RVA: 0x000D77A4 File Offset: 0x000D67A4
		private MimePart e(MimePart A_0)
		{
			MimePart mimePart = new MimePart(this);
			if ((!this.d && string.IsNullOrEmpty(this.ah)) || A_0.IsSigned)
			{
				return A_0;
			}
			bool flag = !string.IsNullOrEmpty(this.ah);
			mimePart = (flag ? this.m["multipart/report"] : this.m["multipart/mixed"]);
			if (mimePart == null || mimePart.NeedToRebuild || this.p.NeedToRebuild || this.o.NeedToRebuild)
			{
				HeaderCollection headerCollection = new HeaderCollection();
				byte[] array = new byte[0];
				bool flag2 = false;
				if (mimePart != null)
				{
					headerCollection = mimePart.Headers;
					array = mimePart.PartValueAsBytes;
					flag2 = true;
					this.m.a(mimePart);
				}
				mimePart = new MimePart(this);
				this.m.b(mimePart);
				if (flag2)
				{
					mimePart.Headers = headerCollection;
					mimePart.PartValueAsBytes = array;
				}
				else
				{
					Header header = new Header("Content-Type", flag ? "multipart/report" : "multipart/mixed");
					header.HeaderParameters = new global::a.i.j();
					global::a.i.n n = new global::a.i.n("boundary", this.x());
					if (flag)
					{
						global::a.i.n n2 = new global::a.i.n("report-type", this.ah);
						header.HeaderParameters.c(n2);
					}
					header.HeaderParameters.c(n);
					mimePart.Headers.b(header);
				}
				if (!MimePart.c(A_0) && A_0.ContentType.ToLower() != "multipart/mixed")
				{
					mimePart.SubPartsInternal.b(A_0);
				}
				return this.a(mimePart);
			}
			return mimePart;
		}

		// Token: 0x06002CFC RID: 11516 RVA: 0x000D7944 File Offset: 0x000D6944
		private MimePart d(MimePart A_0)
		{
			MimePart mimePart = new MimePart(this);
			if (!this.IsSigned || A_0.IsSigned)
			{
				return A_0;
			}
			mimePart = this.m["multipart/signed"];
			if (mimePart != null && mimePart.SubParts != null && (this.p.NeedToRebuild || this.o.NeedToRebuild))
			{
				mimePart.SubParts.a(0);
				mimePart.SubParts.a(0, A_0);
				return mimePart;
			}
			if (mimePart != null)
			{
				return mimePart;
			}
			return A_0;
		}

		// Token: 0x06002CFD RID: 11517 RVA: 0x000D79C4 File Offset: 0x000D69C4
		private MimePart c(MimePart A_0)
		{
			MimePart mimePart = new MimePart(this);
			if (this.IsEncrypted)
			{
				mimePart = this.m["application/pkcs7-mime"];
				if (mimePart != null)
				{
					return mimePart;
				}
				mimePart = this.m["application/x-pkcs7-mime"];
				if (mimePart != null)
				{
					return mimePart;
				}
			}
			return A_0;
		}

		// Token: 0x06002CFE RID: 11518 RVA: 0x000D7A10 File Offset: 0x000D6A10
		private MimePart b(MimePart A_0)
		{
			foreach (object obj in this.Attachments)
			{
				Attachment attachment = (Attachment)obj;
				if (attachment.IsRelated)
				{
					A_0.SubPartsInternal.b(attachment.AsMimePart);
				}
			}
			return A_0;
		}

		// Token: 0x06002CFF RID: 11519 RVA: 0x000D7A80 File Offset: 0x000D6A80
		private MimePart a(MimePart A_0)
		{
			foreach (object obj in this.Attachments)
			{
				Attachment attachment = (Attachment)obj;
				if (!attachment.IsRelated && string.Compare(attachment.FilenameOriginalInternal, "smime.p7s", true) != 0)
				{
					A_0.SubPartsInternal.b(attachment.AsMimePart);
				}
			}
			return A_0;
		}

		// Token: 0x06002D00 RID: 11520 RVA: 0x000D7B04 File Offset: 0x000D6B04
		private void a(HeaderCollection A_0)
		{
			foreach (object obj in A_0)
			{
				Header header = (Header)obj;
				string text = header.Name.ToLower();
				if (!(text == "content-type"))
				{
					if (text == "received")
					{
						TimeStamp timeStamp = TimeStamp.a(header.ValueRawBody.c(), header);
						this.af.a(timeStamp);
					}
				}
				else
				{
					text = this.ContentType.ToLower();
					if (!(text == "multipart/alternative"))
					{
						if (!(text == "multipart/related"))
						{
							if (!(text == "multipart/mixed"))
							{
								if (!(text == "message/partial"))
								{
									if (!(text == "multipart/report"))
									{
										continue;
									}
								}
								else
								{
									this.u = false;
									if (header.HeaderParameters == null)
									{
										continue;
									}
									global::a.i.n n = header.HeaderParameters.b("total");
									if (n != null)
									{
										try
										{
											this.ac = int.Parse(n.c(), CultureInfo.InvariantCulture);
										}
										catch
										{
											this.ac = -1;
										}
									}
									global::a.i.n n2 = header.HeaderParameters.b("number");
									if (n2 == null || n2.c() == null)
									{
										continue;
									}
									try
									{
										this.ad = int.Parse(n2.c(), CultureInfo.InvariantCulture);
										continue;
									}
									catch
									{
										this.ad = -1;
										continue;
									}
								}
								if (header.HeaderParameters != null)
								{
									global::a.i.n n3 = header.HeaderParameters.b("report-type");
									if (n3 != null)
									{
										this.ah = n3.c();
									}
								}
							}
							else
							{
								this.d = true;
							}
						}
						else
						{
							this.g = true;
						}
					}
					else
					{
						this.h = true;
					}
				}
			}
		}

		// Token: 0x06002D01 RID: 11521 RVA: 0x000D7D14 File Offset: 0x000D6D14
		internal void k()
		{
			foreach (object obj in this.l.Headers)
			{
				Header header = (Header)obj;
				string text = header.Name.ToLower();
				if (text == "received")
				{
					TimeStamp timeStamp = TimeStamp.a((header.ValueRawBody.c() == string.Empty) ? header.Value : header.ValueRawBody.c(), header);
					this.af.a(timeStamp);
				}
			}
		}

		// Token: 0x06002D02 RID: 11522 RVA: 0x000D7DC4 File Offset: 0x000D6DC4
		private bool a(bool A_0)
		{
			if (A_0 && this.ab != null)
			{
				this.ab.MessageFolderInternal = null;
			}
			if (this.c && Directory.Exists(this.b))
			{
				try
				{
					Directory.Delete(this.b, true);
					this.b = string.Empty;
					this.c = false;
				}
				catch (UnauthorizedAccessException ex)
				{
					this.y = 32;
					if (this.ae)
					{
						throw new MailBeeIOException(32, ex);
					}
					return false;
				}
				catch (IOException ex2)
				{
					this.y = 30;
					if (this.ae)
					{
						throw new MailBeeIOException(30, ex2);
					}
					return false;
				}
				return true;
			}
			return true;
		}

		// Token: 0x06002D03 RID: 11523 RVA: 0x000D7E78 File Offset: 0x000D6E78
		private void b()
		{
			this.o.Clear();
			this.p.Clear();
			MimePart mimePart = this.m["multipart/alternative"];
			if (mimePart == null)
			{
				mimePart = this.m["multipart/related"];
			}
			MimePart mimePart2 = null;
			MimePart mimePart3 = null;
			if (!Global.PreserveMimePartOrder && mimePart != null && mimePart.SubParts != null)
			{
				mimePart2 = mimePart.SubParts["text/plain"];
				if (mimePart2 != null && !MimePart.c(mimePart2))
				{
					TextBodyPart textBodyPart = new TextBodyPart(mimePart2, true);
					this.BodyParts.Add(textBodyPart);
					this.BodyParts.NeedToRebuild = false;
				}
				else
				{
					mimePart2 = null;
				}
				mimePart3 = mimePart.SubParts["text/html"];
				if (mimePart3 != null && !MimePart.c(mimePart3))
				{
					TextBodyPart textBodyPart2 = new TextBodyPart(mimePart3, true);
					this.BodyParts.Add(textBodyPart2);
					this.BodyParts.NeedToRebuild = false;
				}
				else
				{
					mimePart3 = null;
				}
			}
			foreach (object obj in this.m)
			{
				MimePart mimePart4 = (MimePart)obj;
				if (Global.PreserveMimePartOrder || (mimePart4 != mimePart2 && mimePart4 != mimePart3))
				{
					if (mimePart4 == this.l && MimePart.b(mimePart4) && !MimePart.c(mimePart4))
					{
						TextBodyPart textBodyPart3 = new TextBodyPart(mimePart4, true);
						this.BodyParts.Add(textBodyPart3);
						this.BodyParts.NeedToRebuild = false;
					}
					else if (MimePart.c(mimePart4))
					{
						Attachment attachment = new Attachment(mimePart4);
						this.Attachments.Add(attachment);
						this.Attachments.NeedToRebuild = false;
					}
					else if (MimePart.b(mimePart4))
					{
						TextBodyPart textBodyPart4 = new TextBodyPart(mimePart4, true);
						this.BodyParts.Add(textBodyPart4);
						this.BodyParts.NeedToRebuild = false;
					}
					else if (!MimePart.a(mimePart4))
					{
						Attachment attachment2 = new Attachment(mimePart4);
						this.Attachments.Add(attachment2);
						this.Attachments.NeedToRebuild = false;
					}
				}
			}
		}

		// Token: 0x06002D04 RID: 11524 RVA: 0x000D80A8 File Offset: 0x000D70A8
		internal string x()
		{
			string text = global::a.i.k.a();
			string text2 = global::a.i.k.a();
			string text3 = global::a.i.k.a();
			string text4 = "----=_NextPart_{0}_{1}_{2}.{3}";
			object[] array = new object[4];
			int num = 0;
			int num2 = this.e;
			this.e = num2 + 1;
			array[num] = num2.ToString("d3").ToUpper();
			array[1] = text.Substring(0, 4).ToUpper();
			array[2] = text2.Substring(0, 8).ToUpper();
			array[3] = text3.Substring(0, 8).ToUpper();
			this.f = string.Format(text4, array);
			return this.f;
		}

		// Token: 0x06002D05 RID: 11525 RVA: 0x000D8138 File Offset: 0x000D7138
		private string a(string A_0, string A_1, string A_2, out string A_3, ref string A_4)
		{
			bool flag;
			do
			{
				if (A_2 == null || A_2 == string.Empty)
				{
					if (A_4 == string.Empty || A_4 == this.a)
					{
						A_4 = global::a.i.k.a();
					}
					this.a = A_4;
					A_2 = string.Format("{0}{1}", A_4, this.GetHashCode().ToString());
					A_2 = global::a.i.k.b(new SHA1CryptoServiceProvider().ComputeHash(Encoding.Default.GetBytes(A_2)));
					A_2 = string.Format("{0}.eml", A_2);
				}
				A_3 = ap.a(A_0, ap.g(A_2));
				if (A_1 == null && File.Exists(A_3))
				{
					A_2 = string.Empty;
					A_4 = string.Empty;
					flag = false;
				}
				else
				{
					flag = true;
				}
			}
			while (!flag);
			return A_2;
		}

		// Token: 0x06002D06 RID: 11526 RVA: 0x000D8208 File Offset: 0x000D7208
		private void a(string A_0, EmailAddressCollection A_1)
		{
			Header header = new Header("x-sender", A_0);
			header.Address = new EmailAddress(A_0);
			this.Headers.a(0, header);
			foreach (object obj in A_1)
			{
				EmailAddress emailAddress = (EmailAddress)obj;
				header = new Header("x-receiver", emailAddress.Email);
				this.Headers.a(1, header);
			}
		}

		// Token: 0x06002D07 RID: 11527 RVA: 0x000D8298 File Offset: 0x000D7298
		private void a()
		{
			this.Headers.Remove("x-sender");
			this.Headers.Remove("x-receiver");
		}

		// Token: 0x06002D08 RID: 11528 RVA: 0x000D82BC File Offset: 0x000D72BC
		internal string a(string A_0, string A_1, string A_2, EmailAddressCollection A_3, bool A_4)
		{
			if (A_0 == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			string text = A_1;
			string empty = string.Empty;
			string messageID = this.MessageID;
			this.a(A_2, A_3);
			try
			{
				text = this.a(A_0, A_1, text, out empty, ref messageID);
				int num = 3;
				byte[] messageRawData = this.GetMessageRawData();
				for (int i = 0; i < num; i++)
				{
					try
					{
						if (A_4)
						{
							ap.b(empty, messageRawData, 0, messageRawData.Length);
						}
						else
						{
							ap.b(empty, messageRawData, 0, messageRawData.Length, null);
						}
						break;
					}
					catch (MailBeeIOException)
					{
						if (i == num - 1)
						{
							throw;
						}
					}
				}
			}
			finally
			{
				this.a();
			}
			return text;
		}

		// Token: 0x06002D09 RID: 11529 RVA: 0x000D836C File Offset: 0x000D736C
		private static string c(string A_0)
		{
			string text = string.Format("{0}/", A_0);
			Stream stream = null;
			try
			{
				stream = new WebClient().OpenRead(text);
			}
			catch (Exception)
			{
				int num = A_0.LastIndexOf('/');
				return A_0.Substring(0, num);
			}
			finally
			{
				if (stream != null)
				{
					stream.Close();
				}
			}
			return text;
		}

		/// <summary>
		/// Signs the current e-mail message with DKIM and classic DomainKeys signatures.
		/// <seealso cref="T:MailBee.Security.DomainKeys" />
		/// </summary>
		/// <param name="isWebApp">Must be <b>true</b> for ASP.NET applications, <b>false</b> otherwise.</param>
		/// <param name="headersToSign">The array of the names of the headers to be included
		/// in the signature, or a null reference (<b>Nothing</b> in Visual Basic) if all the message
		/// headers should be included in the signature.</param>
		/// <param name="privateKeyStr">The contents or the filename of the DomainKeys/DKIM private key.</param>
		/// <param name="isFilename">If <b>true</b>, <paramref name="privateKeyStr" /> denotes the private key filename; otherwise, the contents.</param>
		/// <param name="selector">The prefix of the sub-domain serving DomainKeys/DKIM for the sender domain.</param>
		/// <param name="dkTypes">Specifies which signatures to create (classic DK, newer DKIM, or both).</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="privateKeyStr" /> or <paramref name="selector" /> is a null reference (<b>Nothing</b> in Visual Basic)
		/// or the message to be signed does not include the header specifying the sender (<i>Sender</i> or <i>From</i> header) or <paramref name="headersToSign" /> array (if not null) does not list the name of that header
		/// or the sender's e-mail address domain is empty.</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>If you need more advanced level of DomainKeys/DKIM signing or additional information on private keys, certificates and so on,
		/// refer to <see cref="T:MailBee.Security.DomainKeys" /> class.</para>
		/// <para>Moreover, in ideal case it should be your your mail server's job to sign outgoing e-mails with DomainKeys/DKIM signatures. Use
		/// MailBee only if you cannot enable this feature on your mail server.</para>
		/// <note>Be sure to enable <see cref="P:MailBee.Global.FipsMode" /> if the current system is FIPS-compliant.</note>
		/// </remarks>
		/// <example>
		/// This sample composes a simple e-mail, signs it with DomainKeys and DKIM signatures and sends it out.
		/// We assume the private certificate is in <i>"C:\Temp\rsa512.private"</i> file and the domain selector is <i>"dk"</i>.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.SmtpMail;
		/// using MailBee.Security;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Initialize mailer.
		/// 		Smtp mailer = new Smtp();
		///
		/// 		// Set the message properties.
		/// 		mailer.Message.From.Email = "john.doe@company.com";
		/// 		mailer.Message.To.Add("jane.doe@example.com");
		/// 		mailer.Message.Subject = "Hello";
		/// 		mailer.Message.BodyPlainText = "Hello, Jane, can we meet today?";
		///
		/// 		// Sign the message with DomainKeys and DKIM.
		/// 		mailer.Message.DomainKeysSign(false, null, @"C:\Temp\rsa512.private", true, "dk", DomainKeysTypes.Both);
		///
		/// 		// Send the message via SMTP server (authentication is used in this sample).
		/// 		mailer.SmtpServers.Add("mail.company.com", "john.doe@company.com", "secret");
		/// 		mailer.Send();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.SmtpMail
		/// Imports MailBee.Security
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		' Initialize mailer.
		/// 		Dim mailer As Smtp = New Smtp() 
		///
		/// 		' Set the message properties.
		/// 		mailer.Message.From.Email = "john.doe@company.com"
		/// 		mailer.Message.To.Add("jane.doe@example.com"")
		/// 		mailer.Message.Subject = "Hello"
		/// 		mailer.Message.BodyPlainText = "Hello, Jane, can we meet today?"
		///
		/// 		' Sign the message with DomainKeys and DKIM.
		/// 		mailer.Message.DomainKeysSign(False, Nothing, "C:\Temp\rsa512.private", True, "dk", DomainKeysTypes.Both)
		///
		/// 		' Send the message via SMTP server (authentication is used in this sample).
		/// 		mailer.SmtpServers.Add("mail.company.com", "john.doe@company.com", "secret")
		/// 		mailer.Send()
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06002D0A RID: 11530 RVA: 0x000D83D4 File Offset: 0x000D73D4
		public void DomainKeysSign(bool isWebApp, string[] headersToSign, string privateKeyStr, bool isFilename, string selector, DomainKeysTypes dkTypes)
		{
			new DomainKeys(isWebApp)
			{
				ThrowExceptions = this.ThrowExceptions
			}.a(this, false, headersToSign, privateKeyStr, isFilename, selector, dkTypes);
		}

		/// <summary>
		/// Verifies DKIM and classic DomainKeys signatures of the current e-mail message.
		/// <seealso cref="T:MailBee.Security.DomainKeys" />
		/// </summary>
		/// <returns>The result of the verification.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>If the message contains only one signature (e.g. only DomainKeys or only DKIM), this method will still succeed
		/// (provided that this signature is valid).</para>
		/// <para>If you need more advanced level of DomainKeys/DKIM verification (for instance, check multiple DKIM signatures in the same message), use <see cref="T:MailBee.Security.DomainKeys" /> class.</para>
		/// <note>If the current system is FIPS-compliant and runs .NET 2.0/3.5 and the message contains only DKIM signature created using SHA256 algorithm,
		/// the method will return <see cref="F:MailBee.Security.DomainKeysVerifyResult.Sha256NotSupported" />
		/// or throw an exception if <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is enabled.
		/// This can only occur with older .NET versions (before 4.0) because there was no FIPS-certified SHA256 implementation at that time.
		/// On a FIPS system, use MailBee.NET.dll for .NET 4.0+ to avoid these issues.
		/// See <see cref="P:MailBee.Global.FipsMode" /> and <see cref="T:MailBee.Security.DomainKeysVerifyResult" /> topics for details.</note>
		/// <para>This method needs to make queries to a DNS server. For that, it executes <see cref="M:MailBee.DnsMX.DnsServerCollection.Autodetect" /> method. On some platforms like Xamarin
		/// autodetection may not work. You can manually populate <see cref="P:MailBee.Global.DnsServers" /> collection to workaround this.</para>
		/// </remarks>
		/// <example>
		/// This example displays the status of DomainKeys/DKIM signature of the last e-mail in the inbox.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.Mime;
		/// using MailBee.Security;
		/// using MailBee.Pop3Mail;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Download the last e-mail in inbox.
		/// 		MailMessage msg = Pop3.QuickDownloadMessage(
		/// 			"mail.company.com", "alex@company.com", "secret", -1);
		///
		/// 		// Display the result of DomainKeys/DKIM verification.
		/// 		Console.WriteLine(msg.DomainKeysVerify().ToString());
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.Mime
		/// Imports MailBee.Security
		/// Imports MailBee.Pop3Mail
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		' Download the last e-mail in inbox.
		/// 		Dim msg As MailMessage = Pop3.QuickDownloadMessage( _
		/// 			"mail.company.com", "alex@company.com", "secret", -1)
		///
		/// 		' Display the result of DomainKeys/DKIM verification.
		/// 		Console.WriteLine(msg.DomainKeysVerify().ToString())
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06002D0B RID: 11531 RVA: 0x000D83F8 File Offset: 0x000D73F8
		public DomainKeysVerifyResult DomainKeysVerify()
		{
			DomainKeys domainKeys = new DomainKeys();
			domainKeys.ThrowExceptions = this.ThrowExceptions;
			Smtp smtp = new Smtp(null, true);
			if (!smtp.DnsServers.Autodetect())
			{
				throw new MailBeeSystemSettingsException(214);
			}
			return domainKeys.Verify(this, smtp, DomainKeysTypes.Both);
		}

		/// <summary>
		/// Gets or sets report-type value for Message Disposition Notification (MDN) messages.
		/// </summary>
		/// <value>The value of report-type parameter of Content-Type header if this message is MDN. If this value is a null reference (<b>Nothing</b> in Visual Basic) or an empty
		/// string, the message is not MDN. The default value is a null reference.</value>
		/// <remarks>
		/// <para>For MDNs, typical values can be "delivery-status" or "disposition-notification". When this value is set and the message has attachments, MailBee will generate
		/// "multipart/report" Content-Type instead of "multipart/mixed".</para>
		/// <para>To parse MDNs (such as bounced messages), you can use <see cref="T:MailBee.BounceMail.DeliveryStatusParser" /> class.</para>
		/// </remarks>
		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06002D0C RID: 11532 RVA: 0x000D843E File Offset: 0x000D743E
		// (set) Token: 0x06002D0D RID: 11533 RVA: 0x000D844C File Offset: 0x000D744C
		public string MdnReportType
		{
			get
			{
				this.i();
				return this.ah;
			}
			set
			{
				this.i();
				this.ah = value;
				this.i = true;
			}
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.MailMessage.ImportRelatedFiles(MailBee.Mime.ImportRelatedFilesOptions)" />.
		/// </summary>
		/// <param name="options">The additional options which affect how the files related to the HTML body are added to the message.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the related files were successfully added as inline attachments; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002D0E RID: 11534 RVA: 0x000D8464 File Offset: 0x000D7464
		public Task<bool> ImportRelatedFilesAsync(ImportRelatedFilesOptions options)
		{
			MailMessage.i i;
			i.c = this;
			i.d = options;
			i.b = AsyncTaskMethodBuilder<bool>.Create();
			i.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = i.b;
			asyncTaskMethodBuilder.Start<MailMessage.i>(ref i);
			return i.b.Task;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.MailMessage.LoadBodyText(System.String,MailBee.Mime.MessageBodyType)" />.
		/// </summary>
		/// <param name="filename">The absolute or relative path to the file containing the text to be imported.</param>
		/// <param name="bodyType">Denotes whether to load the data into HTML body or into plain-text body.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the text was successfully imported; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002D0F RID: 11535 RVA: 0x000D84B1 File Offset: 0x000D74B1
		public Task<bool> LoadBodyTextAsync(string filename, MessageBodyType bodyType)
		{
			return this.LoadBodyTextAsync(filename, bodyType, null, ImportBodyOptions.None);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.MailMessage.LoadBodyText(System.String,MailBee.Mime.MessageBodyType,System.Text.Encoding,MailBee.Mime.ImportBodyOptions)" />.
		/// </summary>
		/// <param name="path">The path to the file containing the text to be loaded into the message body. This path can be an URI (such as web page URL
		/// or file path specified as <i>file:///</i>) if <paramref name="options" /> value includes <see cref="F:MailBee.Mime.ImportBodyOptions.PathIsUri" /> flag.</param>
		/// <param name="bodyType">Denotes whether to load the data into HTML body or into plain-text body.</param>
		/// <param name="sourceEncoding">The charset of the data in the file being loaded. If a null reference (<b>Nothing</b> in Visual Basic), <see cref="P:MailBee.Global.DefaultEncoding" /> will be assumed (unless
		/// the charset information is available in META tag of the HTML data being loaded).</param>
		/// <param name="options">A set of flags which affect how the data is loaded from the file into the message body and whether (and how) the related objects should be attached.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="path" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeWebException">A downloading error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002D10 RID: 11536 RVA: 0x000D84C0 File Offset: 0x000D74C0
		public Task<bool> LoadBodyTextAsync(string path, MessageBodyType bodyType, Encoding sourceEncoding, ImportBodyOptions options)
		{
			MailMessage.m m;
			m.d = this;
			m.c = path;
			m.g = bodyType;
			m.h = sourceEncoding;
			m.e = options;
			m.b = AsyncTaskMethodBuilder<bool>.Create();
			m.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = m.b;
			asyncTaskMethodBuilder.Start<MailMessage.m>(ref m);
			return m.b.Task;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.MailMessage.DomainKeysVerify" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is the result of the verification.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002D11 RID: 11537 RVA: 0x000D8528 File Offset: 0x000D7528
		public Task<DomainKeysVerifyResult> DomainKeysVerifyAsync()
		{
			DomainKeys domainKeys = new DomainKeys();
			domainKeys.ThrowExceptions = this.ThrowExceptions;
			Smtp smtp = new Smtp(null, true);
			if (!smtp.DnsServers.Autodetect())
			{
				throw new MailBeeSystemSettingsException(214);
			}
			return domainKeys.VerifyAsync(this, smtp, DomainKeysTypes.Both);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.MailMessage.Deserialize(System.String)" />.
		/// </summary>
		/// <param name="filename">A string containing the name of the .XML file.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the message was successfully loaded from .XML file; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002D12 RID: 11538 RVA: 0x000D8570 File Offset: 0x000D7570
		public Task<bool> DeserializeAsync(string filename)
		{
			MailMessage.a a;
			a.d = this;
			a.c = filename;
			a.b = AsyncTaskMethodBuilder<bool>.Create();
			a.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = a.b;
			asyncTaskMethodBuilder.Start<MailMessage.a>(ref a);
			return a.b.Task;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.MailMessage.Deserialize(System.Xml.XmlReader)" />.
		/// </summary>
		/// <param name="xmlReader">An <see cref="T:System.Xml.XmlReader" /> object.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the message was successfully loaded from the XML stream; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="xmlReader" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred and the <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> property is <b>true</b>.</exception>
		/// <remarks>
		/// Be sure to enable <see cref="P:System.Xml.XmlReaderSettings.Async" /> when creating <see cref="T:System.Xml.XmlReader" /> instance.
		/// </remarks>
		// Token: 0x06002D13 RID: 11539 RVA: 0x000D85C0 File Offset: 0x000D75C0
		public Task<bool> DeserializeAsync(XmlReader xmlReader)
		{
			MailMessage.j j;
			j.d = this;
			j.c = xmlReader;
			j.b = AsyncTaskMethodBuilder<bool>.Create();
			j.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = j.b;
			asyncTaskMethodBuilder.Start<MailMessage.j>(ref j);
			return j.b.Task;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.MailMessage.Serialize(System.Xml.XmlWriter)" />.
		/// </summary>
		/// <param name="xmlWriter">An <see cref="T:System.Xml.XmlWriter" /> object.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the message was successfully saved to .XML file; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="xmlWriter" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// Be sure to enable <see cref="P:System.Xml.XmlReaderSettings.Async" /> when creating <see cref="T:System.Xml.XmlReader" /> instance.
		/// </remarks>
		// Token: 0x06002D14 RID: 11540 RVA: 0x000D8610 File Offset: 0x000D7610
		public Task<bool> SerializeAsync(XmlWriter xmlWriter)
		{
			MailMessage.l l;
			l.d = this;
			l.c = xmlWriter;
			l.b = AsyncTaskMethodBuilder<bool>.Create();
			l.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = l.b;
			asyncTaskMethodBuilder.Start<MailMessage.l>(ref l);
			return l.b.Task;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.MailMessage.Serialize(System.String)" />.
		/// </summary>
		/// <param name="filename">The path to the .XML file to be saved.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the message was successfully saved to .XML file; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002D15 RID: 11541 RVA: 0x000D8660 File Offset: 0x000D7660
		public Task<bool> SerializeAsync(string filename)
		{
			MailMessage.n n;
			n.d = this;
			n.c = filename;
			n.b = AsyncTaskMethodBuilder<bool>.Create();
			n.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = n.b;
			asyncTaskMethodBuilder.Start<MailMessage.n>(ref n);
			return n.b.Task;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles" />.
		/// </summary>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is a string containing the HTML body which is altered in such a way so that all Content-ID references (<i>cid:</i>) are replaced with
		/// paths to the related files as they were saved by this method.</returns>
		// Token: 0x06002D16 RID: 11542 RVA: 0x000D86AD File Offset: 0x000D76AD
		public Task<string> GetHtmlAndSaveRelatedFilesAsync()
		{
			this.y = 0;
			return global::a.i.e.a(this.ab.WorkingFolder, VirtualMappingType.NonWeb, MessageFolderBehavior.CreateOnly, this, this.ab, false);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.MailMessage.GetHtmlAndSaveRelatedFiles(System.String,MailBee.Mime.VirtualMappingType,MailBee.Mime.MessageFolderBehavior)" />.
		/// </summary>
		/// <param name="virtualPath">The virtual path to the <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder">MailMessage.Parser.WorkingFolder</see> of the message. 
		/// If <paramref name="mappingType" /> is <see cref="F:MailBee.Mime.VirtualMappingType.NonWeb" />, this
		/// parameter value is ignored, and the developer can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <param name="mappingType">The mode of mapping physical paths to virtual paths.</param>
		/// <param name="folderMode">Specifies whether to create and use a unique message folder in the <see cref="P:MailBee.Mime.MessageParserConfig.WorkingFolder">MailMessage.Parser.WorkingFolder</see>.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is a string containing the HTML body which is altered in such a way so that all Content-ID references (<i>cid:</i>) are replaced with
		/// paths to the related files as they were saved by this method.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="virtualPath" /> is a null reference (<b>Nothing</b> in Visual Basic) and <paramref name="mappingType" /> is not <see cref="F:MailBee.Mime.VirtualMappingType.NonWeb" />.</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002D17 RID: 11543 RVA: 0x000D86D0 File Offset: 0x000D76D0
		public Task<string> GetHtmlAndSaveRelatedFilesAsync(string virtualPath, VirtualMappingType mappingType, MessageFolderBehavior folderMode)
		{
			if (mappingType == VirtualMappingType.NonWeb)
			{
				virtualPath = this.ab.WorkingFolder;
			}
			else if (virtualPath == null)
			{
				this.y = 21;
				throw new MailBeeInvalidArgumentException(this.y);
			}
			this.y = 0;
			return this.a(virtualPath, mappingType, folderMode, false);
		}

		// Token: 0x06002D18 RID: 11544 RVA: 0x000D870C File Offset: 0x000D770C
		private Task<string> a(string A_0, VirtualMappingType A_1, MessageFolderBehavior A_2, bool A_3)
		{
			MailMessage.e e;
			e.c = this;
			e.d = A_0;
			e.e = A_1;
			e.f = A_2;
			e.g = A_3;
			e.b = AsyncTaskMethodBuilder<string>.Create();
			e.a = -1;
			AsyncTaskMethodBuilder<string> asyncTaskMethodBuilder = e.b;
			asyncTaskMethodBuilder.Start<MailMessage.e>(ref e);
			return e.b.Task;
		}

		// Token: 0x06002D19 RID: 11545 RVA: 0x000D8774 File Offset: 0x000D7774
		private static Task<string> b(string A_0)
		{
			MailMessage.k k;
			k.c = A_0;
			k.b = AsyncTaskMethodBuilder<string>.Create();
			k.a = -1;
			AsyncTaskMethodBuilder<string> asyncTaskMethodBuilder = k.b;
			asyncTaskMethodBuilder.Start<MailMessage.k>(ref k);
			return k.b.Task;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.String)" />.
		/// </summary>
		/// <param name="filename">The path to the file containing the message in MIME format. The common extension of MIME files is <i>.EML</i>.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the message was successfully loaded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <exception cref="T:MailBee.MailBeeDataParsingException">Outlook .MSG file is being loaded instead of MIME (.EML) and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002D1A RID: 11546 RVA: 0x000D87B9 File Offset: 0x000D77B9
		public Task<bool> LoadMessageAsync(string filename)
		{
			if (filename == null || filename == string.Empty)
			{
				this.y = 22;
				throw new MailBeeInvalidArgumentException(this.y);
			}
			this.y = 0;
			return this.a(filename);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.MailMessage.LoadMessage(System.IO.Stream)" />.
		/// </summary>
		/// <param name="stream">The stream containing the MIME source of the message.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the message was successfully loaded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="stream" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">A stream error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <exception cref="T:MailBee.MailBeeDataParsingException">Outlook .MSG file is being loaded instead of MIME (.EML) and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002D1B RID: 11547 RVA: 0x000D87F0 File Offset: 0x000D77F0
		public Task<bool> LoadMessageAsync(Stream stream)
		{
			MailMessage.b b;
			b.c = this;
			b.d = stream;
			b.b = AsyncTaskMethodBuilder<bool>.Create();
			b.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = b.b;
			asyncTaskMethodBuilder.Start<MailMessage.b>(ref b);
			return b.b.Task;
		}

		// Token: 0x06002D1C RID: 11548 RVA: 0x000D8840 File Offset: 0x000D7840
		private Task<bool> a(string A_0)
		{
			MailMessage.c c;
			c.c = this;
			c.d = A_0;
			c.b = AsyncTaskMethodBuilder<bool>.Create();
			c.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = c.b;
			asyncTaskMethodBuilder.Start<MailMessage.c>(ref c);
			return c.b.Task;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.MailMessage.SaveHtmlAndRelatedFiles(System.String)" />.
		/// </summary>
		/// <param name="filename">The HTML file to be written to.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the body was successfully saved; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002D1D RID: 11549 RVA: 0x000D8890 File Offset: 0x000D7890
		public Task<bool> SaveHtmlAndRelatedFilesAsync(string filename)
		{
			MailMessage.g g;
			g.d = this;
			g.c = filename;
			g.b = AsyncTaskMethodBuilder<bool>.Create();
			g.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = g.b;
			asyncTaskMethodBuilder.Start<MailMessage.g>(ref g);
			return g.b.Task;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.MailMessage.SaveMessage(System.String)" />.
		/// </summary>
		/// <param name="filename">The name of the file where it should be saved.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the message was successfully saved; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002D1E RID: 11550 RVA: 0x000D88E0 File Offset: 0x000D78E0
		public Task<bool> SaveMessageAsync(string filename)
		{
			MailMessage.f f;
			f.d = this;
			f.c = filename;
			f.b = AsyncTaskMethodBuilder<bool>.Create();
			f.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = f.b;
			asyncTaskMethodBuilder.Start<MailMessage.f>(ref f);
			return f.b.Task;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.MailMessage.SaveMessage(System.IO.Stream)" />.
		/// </summary>
		/// <param name="stream">The stream where the message should be saved.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is <b>true</b> if the message was successfully saved; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="stream" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">The given stream does not support writing or stream I/O error occurred, and <see cref="P:MailBee.Mime.MailMessage.ThrowExceptions" /> is true.</exception>
		// Token: 0x06002D1F RID: 11551 RVA: 0x000D8930 File Offset: 0x000D7930
		public Task<bool> SaveMessageAsync(Stream stream)
		{
			MailMessage.h h;
			h.d = this;
			h.c = stream;
			h.b = AsyncTaskMethodBuilder<bool>.Create();
			h.a = -1;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = h.b;
			asyncTaskMethodBuilder.Start<MailMessage.h>(ref h);
			return h.b.Task;
		}

		// Token: 0x06002D20 RID: 11552 RVA: 0x000D8980 File Offset: 0x000D7980
		internal Task<string> b(string A_0, string A_1, string A_2, EmailAddressCollection A_3, bool A_4)
		{
			MailMessage.d d;
			d.e = this;
			d.c = A_0;
			d.d = A_1;
			d.f = A_2;
			d.g = A_3;
			d.h = A_4;
			d.b = AsyncTaskMethodBuilder<string>.Create();
			d.a = -1;
			AsyncTaskMethodBuilder<string> asyncTaskMethodBuilder = d.b;
			asyncTaskMethodBuilder.Start<MailMessage.d>(ref d);
			return d.b.Task;
		}

		// Token: 0x04001EDC RID: 7900
		private string a = string.Empty;

		// Token: 0x04001EDD RID: 7901
		private string b = string.Empty;

		// Token: 0x04001EDE RID: 7902
		private bool c;

		// Token: 0x04001EDF RID: 7903
		private bool d;

		// Token: 0x04001EE0 RID: 7904
		private int e;

		// Token: 0x04001EE1 RID: 7905
		private string f = "";

		// Token: 0x04001EE2 RID: 7906
		private bool g;

		// Token: 0x04001EE3 RID: 7907
		private bool h;

		// Token: 0x04001EE4 RID: 7908
		private bool i;

		// Token: 0x04001EE5 RID: 7909
		private bool j;

		// Token: 0x04001EE6 RID: 7910
		private ao k;

		// Token: 0x04001EE7 RID: 7911
		private MimePart l;

		// Token: 0x04001EE8 RID: 7912
		private MimePartCollection m;

		// Token: 0x04001EE9 RID: 7913
		private int n;

		// Token: 0x04001EEA RID: 7914
		private AttachmentCollection o;

		// Token: 0x04001EEB RID: 7915
		private TextBodyPartCollection p;

		// Token: 0x04001EEC RID: 7916
		private string q;

		// Token: 0x04001EED RID: 7917
		private bool r;

		// Token: 0x04001EEE RID: 7918
		private int s;

		// Token: 0x04001EEF RID: 7919
		private object t;

		// Token: 0x04001EF0 RID: 7920
		private bool u;

		// Token: 0x04001EF1 RID: 7921
		private bool v;

		// Token: 0x04001EF2 RID: 7922
		private bool w;

		// Token: 0x04001EF3 RID: 7923
		private MessageVerificationFlags x;

		// Token: 0x04001EF4 RID: 7924
		private int y;

		// Token: 0x04001EF5 RID: 7925
		private MailMerge z;

		// Token: 0x04001EF6 RID: 7926
		private MessageBuilderConfig aa;

		// Token: 0x04001EF7 RID: 7927
		private MessageParserConfig ab;

		// Token: 0x04001EF8 RID: 7928
		private int ac;

		// Token: 0x04001EF9 RID: 7929
		private int ad;

		// Token: 0x04001EFA RID: 7930
		private bool ae = true;

		// Token: 0x04001EFB RID: 7931
		private TimeStampCollection af;

		// Token: 0x04001EFC RID: 7932
		private string ag;

		// Token: 0x04001EFD RID: 7933
		private string ah;
	}
}
