using System;
using System.Collections;
using System.Text;
using a;
using a.i;
using MailBee.Mime;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Represents an IMAP4 envelope of a mail message (including any other related information
	/// such as body structure, message flags, the mail message itself, etc).
	/// <seealso cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" />
	/// </summary>
	/// <remarks>
	/// <para>An instance of this class represents the information about the mail message returned by the IMAP4 server
	/// in a single FETCH response. This may contain information about an IMAP4 envelope (which is a collection
	/// of common properties of a mail message such as "Subject:", "From:", "To:", etc), a body structure of the mail
	/// message, the mail message itself, its flags, ordinal message number, UID, and size, the date when the message was received by the IMAP4 server,
	/// and other message attributes including user-specified ones.</para>
	/// <para>MailBee allows the developer to specify which attributes/parts of mail messages must be downloaded resulting in a greater
	/// flexibility and smaller network traffic (unnecessary items are not downloaded).</para>
	/// <para>All methods of <see cref="T:MailBee.ImapMail.Imap" /> object which return <see cref="T:MailBee.Mime.MailMessage" /> or
	/// <see cref="T:MailBee.Mime.MailMessageCollection" /> objects actually download envelopes and then extract mail messages from <see cref="P:MailBee.ImapMail.Envelope.MessagePreview" />
	/// property of <see cref="T:MailBee.ImapMail.Envelope" /> object.</para>
	/// <note>Due to complexity of the IMAP4 protocol, many IMAP4 server implementations cannot always produce
	/// correct FETCH responses. If MailBee detects the particular FETCH response cannot be parsed,
	/// it raises <see cref="E:MailBee.ImapMail.Imap.ErrorOccurred" /> event for this response, and sets <see cref="P:MailBee.ImapMail.Envelope.IsValid" /> property
	/// for the corresponding response to <b>false</b>. No exception is thrown, however.</note>
	/// Most fields of the envelope may be missing (if they were not requested from the server or they are missing in the message itself).
	/// For instance, if the message has no subject,
	/// <see cref="P:MailBee.ImapMail.Envelope.Subject" /> property may return a null reference (<b>Nothing</b> in Visual Basic). To make using
	/// <see cref="T:MailBee.ImapMail.Envelope" /> object easier, MailBee returns empty values instead of null references by default.
	/// To force MailBee return a null reference for a missing field, the developer should set <see cref="P:MailBee.ImapMail.Envelope.SafeMode" /> to <b>false</b>.
	/// </remarks>
	/// <example>
	/// This sample downloads essential information about the messages in the inbox (such as IMAP4 envelope,
	/// date of receiving by the server, flags, and size), and its body structure. The messages themselves are not downloaded.
	/// The body structure information is used to count attachments of the message (this approach is more reliable than downloading
	/// message header and relying on <see cref="P:MailBee.Mime.MailMessage.HasAttachments" /> property which might not be 100% correct).
	/// To notify user about particular envelopes which cannot be parsed, <see cref="E:MailBee.ImapMail.Imap.ErrorOccurred" /> event handler is used.
	/// <code lang="C#">
	/// using System;
	/// using MailBee;
	/// using MailBee.ImapMail;
	///
	/// class Sample
	/// {
	/// 	// ErrorOccurred event handler
	/// 	private static void OnErrorOccurred(object sender, ErrorEventArgs e)
	/// 	{
	/// 		// Filter only those errors which correspond to envelopes which cannot be parsed.
	/// 		MailBeeImapInvalidEnvelopeException ex =
	/// 			e.Reason as MailBeeImapInvalidEnvelopeException;
	///
	/// 		if (ex != null)
	/// 		{
	/// 			Console.WriteLine("WARNING: IMAP response for message #" +
	/// 				ex.InvalidEnvelope.MessageNumber + " is incorrect.");
	/// 		}
	/// }
	///
	/// 	// The actual code
	/// 	static void Main(string[] args)
	/// 	{
	/// 		Imap imp = new Imap();
	///
	/// 		// Attach ErrorOccurred event handler.
	/// 		imp.ErrorOccurred += new ErrorEventHandler(OnErrorOccurred);
	///
	/// 		// Get to inbox.
	/// 		imp.Connect("imap.domain.com");
	/// 		imp.Login("jdoe", "secret");
	/// 		imp.SelectFolder("Inbox");
	///
	/// 		// Get envelopes, body structures, message flags, etc for all messages in the inbox.
	/// 		EnvelopeCollection envelopes = imp.DownloadEnvelopes(
	/// 			Imap.AllMessages, false, EnvelopeParts.MailBeeEnvelope | EnvelopeParts.BodyStructure, 0);
	///
	/// 		// Demonstrate that we can work with downloaded envelopes even in offline mode.
	/// 		imp.Disconnect();
	///
	/// 		foreach (Envelope envelope in envelopes)
	/// 		{
	/// 			if (envelope.IsValid)
	/// 			{
	/// 				Console.WriteLine("Message #" + envelope.MessageNumber +
	/// 					", Received at: " + envelope.DateReceived + ", Created at: " + envelope.Date);
	/// 				Console.WriteLine("  Flags: " + envelope.Flags.ToString());
	/// 				Console.WriteLine("  From: " + envelope.From.ToString());
	/// 				Console.WriteLine("  To: " + envelope.To.ToString());
	/// 				Console.WriteLine("  Subject: " + envelope.Subject);
	/// 				System.Text.StringBuilder strBuffer = new System.Text.StringBuilder();
	/// 				ImapBodyStructureCollection parts = envelope.BodyStructure.GetAllParts();
	/// 				foreach (ImapBodyStructure part in parts)
	/// 				{
	/// 					// Detect if this part is attachment.
	/// 					if ((part.Disposition != null &amp;&amp; part.Disposition.ToLower() == "attachment") ||
	/// 						(part.Filename != null &amp;&amp; part.Filename != string.Empty) ||
	/// 						(part.ContentType != null &amp;&amp; part.ContentType.ToLower() == "message/rfc822"))
	/// 					{
	/// 						string filename;
	/// 						if (part.Filename != null &amp;&amp; part.Filename.Length &gt; 0)
	/// 						{
	/// 							filename = part.Filename;
	/// 						}
	/// 						else
	/// 						{
	/// 							filename = "untitled";
	/// 						}
	///
	/// 						// Important: Size property returns the length of part data in encoded form
	/// 						// (such as base64). There is no way to learn the exact length unless to
	/// 						// download the entire message. However, you may improve precision by examining
	/// 						// MailEncodingName property value. If it's "base64", decoded data is about 70%
	/// 						// in size of mail-encoded data. However, it's hard to estimate if it's
	/// 						// "quoted-printable" because decoded size/encoded size ratio highly depends on
	/// 						// the actual data contents in this case. Fortunately, "quoted-printable" is
	/// 						// quite rarely used for attachments. If MailEncodingName is "", "binary", "7bit",
	/// 						// or "8bit", then the data is not encoded, and Size property strictly matches
	/// 						// the actual data length.
	/// 						strBuffer.Append("[" + filename + " of approx. " + part.Size + " bytes]");
	/// 					}
	/// 				}
	/// 				if (strBuffer.Length &gt; 0)
	/// 				{
	/// 					Console.WriteLine("  Attachments: " + strBuffer.ToString());
	/// 				}
	/// 				else
	/// 				{
	/// 					Console.WriteLine("  Attachments: none");
	/// 				}
	/// 			}
	/// 			else
	/// 			{
	/// 				Console.WriteLine("Could not parse envelope for message #" + envelope.MessageNumber);
	/// 			}
	/// 		}
	/// 	}
	/// }
	/// </code>
	/// <code lang="VB">
	/// Imports System
	/// Imports MailBee
	/// Imports MailBee.ImapMail
	///
	/// Module Sample
	/// 	' ErrorOccurred event handler
	/// 	Private Sub OnErrorOccurred(ByVal sender As Object, ByVal e As ErrorEventArgs)
	/// 		' Filter only those errors which correspond to envelopes which cannot be parsed.
	/// 		Dim ex As MailBeeImapInvalidEnvelopeException = e.Reason
	///
	/// 		If Not ex Is Nothing Then
	/// 			Console.WriteLine("WARNING: IMAP response for message #" &amp; _
	/// 				ex.InvalidEnvelope.MessageNumber &amp; " is incorrect.")
	/// 		End If
	/// 	End Sub
	///
	/// 	' The actual code
	/// 	Sub Main(ByVal args As String())
	/// 		Dim imp As New Imap
	///
	/// 		' Attach ErrorOccurred event handler.
	/// 		AddHandler imp.ErrorOccurred, AddressOf OnErrorOccurred
	///
	/// 		' Get to inbox.
	/// 		imp.Connect("imap.domain.com")
	/// 		imp.Login("jdoe", "secret")
	/// 		imp.SelectFolder("Inbox")
	///
	/// 		' Get envelopes, body structures, message flags, etc for all messages in the inbox.
	/// 		Dim envelopes As EnvelopeCollection
	///
	/// 		envelopes = imp.DownloadEnvelopes(Imap.AllMessages, False, EnvelopeParts.MailBeeEnvelope _
	/// 			Or EnvelopeParts.BodyStructure, 0)
	///
	/// 		' Demonstrate that we can work with downloaded envelopes even in offline mode.
	/// 		imp.Disconnect()
	///
	/// 		For Each env As Envelope In envelopes
	/// 			If env.IsValid Then
	/// 				Console.WriteLine("Message #" &amp; env.MessageNumber &amp; ", Received at: " &amp; _
	/// 					env.DateReceived &amp; ", Created at: " &amp; env.Date)
	/// 				Console.WriteLine(" Flags: " &amp; env.Flags.ToString())
	/// 				Console.WriteLine(" From: " &amp; env.From.ToString())
	/// 				Console.WriteLine(" To: " &amp; env.To.ToString())
	/// 				Console.WriteLine(" Subject: " &amp; env.Subject)
	///
	/// 				Dim strBuffer As New System.Text.StringBuilder
	/// 				Dim parts As ImapBodyStructureCollection = env.BodyStructure.GetAllParts()
	///
	/// 				For Each part As ImapBodyStructure In parts
	/// 					' Detect if this part is attachment.
	/// 					If (Not part.Disposition Is Nothing AndAlso part.Disposition.ToLower() = "attachment") OrElse _
	/// 						(Not part.Filename Is Nothing AndAlso part.Filename &lt;&gt; String.Empty) OrElse _
	/// 						(Not part.ContentType Is Nothing AndAlso part.ContentType.ToLower() = "message/rfc822") Then
	///
	/// 						Dim filename As String
	///
	/// 						If (Not part.Filename Is Nothing) And (part.Filename.Length &gt; 0) Then
	/// 							filename = part.Filename
	/// 						Else
	/// 							filename = "untitled"
	/// 						End If
	///
	/// 						' Important: Size property returns the length of part data in encoded form
	/// 						' (such as base64). There is no way to learn the exact length unless to
	/// 						' download the entire message. However, you may improve precision by examining
	/// 						' MailEncodingName property value. If it's "base64", decoded data is about 70%
	/// 						' in size of mail-encoded data. However, it's hard to estimate if it's
	/// 						' "quoted-printable" because decoded size/encoded size ratio highly depends on
	/// 						' the actual data contents in this case. Fortunately, "quoted-printable" is
	/// 						' quite rarely used for attachments. If MailEncodingName is "", "binary", "7bit",
	/// 						' or "8bit", then the data is not encoded, and Size property strictly matches
	/// 						' the actual data length.
	/// 						strBuffer.Append("[" &amp; filename &amp; " of approx. " &amp; part.Size &amp; " bytes]")
	/// 					End If
	/// 				Next
	///
	/// 				If strBuffer.Length &gt; 0 Then
	/// 					Console.WriteLine(" Attachments: " &amp; strBuffer.ToString())
	/// 				Else
	/// 					Console.WriteLine(" Attachments: none")
	/// 				End If
	/// 			Else
	/// 				Console.WriteLine("Could not parse envelope for message #" &amp; env.MessageNumber)
	/// 			End If
	/// 		Next
	/// 	End Sub
	/// End Module
	/// </code>
	/// </example>
	// Token: 0x02000173 RID: 371
	public class Envelope
	{
		// Token: 0x06000C95 RID: 3221 RVA: 0x0003204C File Offset: 0x0003104C
		internal Envelope()
		{
			this.c = Global.DefaultEncoding;
			this.a = true;
			this.b = false;
			this.d = -1;
			this.o = DateTime.MinValue;
			this.p = null;
			this.q = null;
			this.r = null;
			this.s = null;
			this.t = null;
			this.u = null;
			this.v = null;
			this.w = null;
			this.x = null;
			this.y = false;
			this.e = new MessageFlagSet();
			this.f = DateTime.MinValue;
			this.g = -1;
			this.h = -1L;
			this.i = null;
			this.j = null;
			this.k = null;
			this.l = null;
			this.m = null;
			this.n = null;
			this.z = null;
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x00032128 File Offset: 0x00031128
		internal Envelope(DateTime A_0, string A_1, EmailAddress A_2, EmailAddress A_3, EmailAddressCollection A_4, EmailAddressCollection A_5, EmailAddressCollection A_6, EmailAddressCollection A_7, string A_8, string A_9, bool A_10)
		{
			this.a = true;
			this.b = false;
			this.d = -1;
			this.o = A_0;
			this.p = A_1;
			this.q = A_2;
			this.r = A_3;
			this.s = A_4;
			this.t = A_5;
			this.u = A_6;
			this.v = A_7;
			this.w = A_8;
			this.x = A_9;
			this.y = A_10;
			this.e = new MessageFlagSet();
			this.f = DateTime.MinValue;
			this.g = -1;
			this.h = -1L;
			this.i = null;
			this.j = null;
			this.k = null;
			this.l = null;
			this.m = null;
			this.n = null;
			this.z = null;
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x000321FB File Offset: 0x000311FB
		internal void a(Encoding A_0)
		{
			this.c = A_0;
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x00032204 File Offset: 0x00031204
		internal void a(int A_0)
		{
			this.d = A_0;
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x0003220D File Offset: 0x0003120D
		internal void a(string A_0, string A_1, string[] A_2)
		{
			this.i = A_0;
			this.j = A_1;
			this.k = A_2;
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x00032224 File Offset: 0x00031224
		internal void a(MessageFlagSet A_0, DateTime A_1, int A_2, long A_3)
		{
			this.e = A_0;
			this.f = A_1;
			this.g = A_2;
			this.h = A_3;
		}

		/// <summary>
		/// Gets or sets whether empty values instead of a null reference (<b>Nothing</b> in Visual Basic) should be
		/// returned when the corresponding fields are not available in the data received from the server.
		/// </summary>
		/// <value>If <b>true</b>, string properties of <see cref="T:MailBee.ImapMail.Envelope" /> object will return empty string
		/// and e-mail address and flags related properties will return
		/// empty objects when the corresponding information is not available in the envelope data; otherwise,
		/// a null reference will be returned in such cases. The default value is <b>true</b>.</value>
		/// <remarks>
		/// <para>The developer may set this property to <b>false</b> if the application needs to
		/// distinguish empty values from missing values.</para>
		/// <para>This property may affect return values of the following properties:
		/// <list type="bullet">
		/// <item><description><see cref="P:MailBee.ImapMail.Envelope.Bcc" /></description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.Envelope.Cc" /></description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.Envelope.Flags" /></description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.Envelope.From" /></description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.Envelope.InReplyTo" /></description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.Envelope.MessageID" /></description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.Envelope.ReplyTo" /></description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.Envelope.Sender" /></description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.Envelope.Subject" /></description></item>
		/// <item><description><see cref="P:MailBee.ImapMail.Envelope.To" /></description></item>
		/// </list>
		/// </para>
		/// <note>This property is not connected with <see cref="P:MailBee.Global.SafeMode">Global.SafeMode</see> property in any way.</note>
		/// </remarks>
		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000C9B RID: 3227 RVA: 0x00032243 File Offset: 0x00031243
		// (set) Token: 0x06000C9C RID: 3228 RVA: 0x0003224B File Offset: 0x0003124B
		public bool SafeMode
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
		/// Gets the ordinal number of the message in the folder.
		/// </summary>
		/// <value>A positive integer value representing the ordinal index of the message in the IMAP4 folder.</value>
		/// <remarks>Unlike <see cref="P:MailBee.ImapMail.Envelope.Uid" /> values, ordinal message numbers can change due to deleting and expunging
		/// messages from the folder.
		/// <note><see cref="P:MailBee.ImapMail.Envelope.MessageNumber" /> value is guaranteed to be correct even if the envelope
		/// could not be parsed (<see cref="P:MailBee.ImapMail.Envelope.IsValid" /> is <b>true</b>). Thus, the developer can always
		/// locate the message whose envelope could not be parsed and which needs to be examined in some other way.</note>
		/// </remarks>
		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000C9D RID: 3229 RVA: 0x00032254 File Offset: 0x00031254
		public int MessageNumber
		{
			get
			{
				return this.d;
			}
		}

		/// <summary>
		/// Gets <see cref="T:MailBee.ImapMail.MessageFlagSet" /> object containing system and custom flags of the message.
		/// </summary>
		/// <value>A reference to the <see cref="T:MailBee.ImapMail.MessageFlagSet" /> object containing system and custom flags of the message.</value>
		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000C9E RID: 3230 RVA: 0x0003225C File Offset: 0x0003125C
		public MessageFlagSet Flags
		{
			get
			{
				if (this.a && this.e == null)
				{
					return new MessageFlagSet();
				}
				return this.e;
			}
		}

		/// <summary>
		/// Indicates if MailBee should return date and time according to UTC standard.
		/// </summary>
		/// <value>If <b>true</b>, <see cref="P:MailBee.ImapMail.Envelope.Date" /> and <see cref="P:MailBee.ImapMail.Envelope.DateReceived" /> properties
		/// will return date and time according to UTC (GMT) standard;
		/// otherwise, the returned date is timezone-corrected to match local time of the computer running MailBee.
		/// The default value is <b>false</b>.</value>
		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000C9F RID: 3231 RVA: 0x0003227A File Offset: 0x0003127A
		// (set) Token: 0x06000CA0 RID: 3232 RVA: 0x00032282 File Offset: 0x00031282
		public bool DatesAsUtc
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
		/// Gets the date and time when the message was received by the mail server.
		/// </summary>
		/// <value>A <see cref="T:System.DateTime" /> value indicating when the message was received by the mail server, or <see cref="F:System.DateTime.MinValue" />
		/// if this information is not available.</value>
		/// <remarks>
		/// This value is obtained from INTERNALDATE field of IMAP4 FETCH response. This differs from
		/// behavior of <see cref="P:MailBee.Mime.MailMessage.DateReceived" /> property which determines this date from
		/// timestamps of the message (this allows <see cref="T:MailBee.Mime.MailMessage" /> object to determine
		/// receipt date even if the message was received from other source than IMAP4 server).
		/// <note><see cref="P:MailBee.ImapMail.Envelope.DatesAsUtc" /> property can be set to force this property return UTC (GMT) date.</note>
		/// </remarks>
		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000CA1 RID: 3233 RVA: 0x0003228B File Offset: 0x0003128B
		public DateTime DateReceived
		{
			get
			{
				if (this.f == DateTime.MinValue)
				{
					return DateTime.MinValue;
				}
				if (this.b)
				{
					return this.f;
				}
				return this.f.ToLocalTime();
			}
		}

		/// <summary>
		/// Gets the length of the entire message (in bytes) on the mail server.
		/// </summary>
		/// <value>The length of the entire message contents (in bytes) on the mail server, or -1 if this information is not available.</value>
		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000CA2 RID: 3234 RVA: 0x000322BF File Offset: 0x000312BF
		public int Size
		{
			get
			{
				return this.g;
			}
		}

		/// <summary>
		/// Gets UID (Unique-ID) assigned to the message in the folder on the mail server.
		/// </summary>
		/// <value>A positive 32-bit numeric value indicating UID of the message, or -1 if this information is not available.</value>
		/// <remarks>Unlike ordinal message numbers (<see cref="P:MailBee.ImapMail.Envelope.MessageNumber" /> property), UIDs persist
		/// between operations which re-order messages in a folder (such as deleting and expunging messages).
		/// Also, UIDs should persist between different IMAP sessions (some old IMAP4 implementations, however, may violate
		/// this rule, see <see cref="P:MailBee.ImapMail.Imap.UidValidity" /> topic for details).</remarks>
		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000CA3 RID: 3235 RVA: 0x000322C7 File Offset: 0x000312C7
		public long Uid
		{
			get
			{
				return this.h;
			}
		}

		/// <summary>
		/// Gets the Gmail-specific message-id.
		/// </summary>
		/// <value>A string containing a positive 64-bit number, or a null reference (<b>Nothing</b> in Visual Basic) in case if this value is not available
		/// (usually, if the server is not Gmail or <see cref="F:MailBee.ImapMail.EnvelopeParts.GmailMessageID" /> was not requested when downloading envelopes).</value>
		/// <remarks>Gmail provides a unique message ID for each email so that a unique message may be identified across multiple folders. To use this value, make sure
		/// the mail server is Gmail-compatible ("x-gm-ext-1" capability must be listed in <see cref="M:MailBee.ImapMail.Imap.GetExtensions" /> results).</remarks>
		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000CA4 RID: 3236 RVA: 0x000322CF File Offset: 0x000312CF
		public string GmailMessageID
		{
			get
			{
				return this.i;
			}
		}

		/// <summary>
		/// Gets the Gmail-specific thread-id.
		/// </summary>
		/// <value>A string containing a positive 64-bit number, or a null reference (<b>Nothing</b> in Visual Basic) in case if this value is not available
		/// (usually, if the server is not Gmail or <see cref="F:MailBee.ImapMail.EnvelopeParts.GmailThreadID" /> was not requested when downloading envelopes).</value>
		/// <remarks>Gmail provides a thread ID to associate groups of messages in the same manner as in the Gmail web interface. To use this value, make sure
		/// the mail server is Gmail-compatible ("x-gm-ext-1" capability must be listed in <see cref="M:MailBee.ImapMail.Imap.GetExtensions" /> results).</remarks>
		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x000322D7 File Offset: 0x000312D7
		public string GmailThreadID
		{
			get
			{
				return this.j;
			}
		}

		/// <summary>
		/// Gets the list of Gmail-specific labels associated with the message.
		/// </summary>
		/// <value>A string array containing Gmail labels of the message, or a null reference (<b>Nothing</b> in Visual Basic) in case if this value is not available
		/// (usually, if the server is not Gmail or <see cref="F:MailBee.ImapMail.EnvelopeParts.GmailLabels" /> was not requested when downloading envelopes).</value>
		/// <remarks>Gmail treats labels as folders for the purposes of IMAP. Thus, labels can be folder names but also
		/// there can be custom labels and therefore the message can have multiple labels attached while it cannot be in multiple folders.
		/// To use this value, make sure the mail server is Gmail-compatible ("x-gm-ext-1" capability must be listed in <see cref="M:MailBee.ImapMail.Imap.GetExtensions" /> results).
		/// <note>By default, labels names are UTF7M-encoded (for instance, when they contain international characters). To get human-readable version of these labels, use
		/// <see cref="M:MailBee.ImapMail.Envelope.GetUtf7DecodedGmailLabels" /> method.</note>
		/// </remarks>
		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000CA6 RID: 3238 RVA: 0x000322DF File Offset: 0x000312DF
		public string[] GmailLabels
		{
			get
			{
				return this.k;
			}
		}

		/// <summary>
		/// Gets the list of Gmail-specific labels of the message decoded from UTF-7M encoding.
		/// </summary>
		/// <returns>The list of strings, or or a null reference (<b>Nothing</b> in Visual Basic) in case if this value is not available
		/// (usually, if the server is not Gmail or <see cref="F:MailBee.ImapMail.EnvelopeParts.GmailLabels" /> was not requested when downloading envelopes).</returns>
		/// <remarks>This method does not change the value of <see cref="P:MailBee.ImapMail.Envelope.GmailLabels" />, it modifies only the returned copy.</remarks>
		// Token: 0x06000CA7 RID: 3239 RVA: 0x000322E8 File Offset: 0x000312E8
		public string[] GetUtf7DecodedGmailLabels()
		{
			if (this.k != null)
			{
				string[] array = new string[this.k.Length];
				for (int i = 0; i < this.k.Length; i++)
				{
					array[i] = ImapUtils.FromUtf7String(this.k[i]);
				}
				return array;
			}
			return null;
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x00032331 File Offset: 0x00031331
		internal void a(ImapBodyStructure A_0)
		{
			this.l = A_0;
		}

		/// <summary>
		/// Gets the information about structure of the message.
		/// </summary>
		/// <value>A reference to <see cref="T:MailBee.ImapMail.ImapBodyStructure" /> object containing the information about
		/// the message structure if it was requested, or a null reference (<b>Nothing</b> in Visual Basic) if this information is not available
		/// or was not requested.</value>
		/// <remarks>The common use of body structures is obtaining attachment names without downloading
		/// entire messages (see the code sample in <see cref="T:MailBee.ImapMail.Envelope" /> topic). Also, the body structure contains charset information of the message
		/// which is needed for correct parsing of envelopes of international messages.
		/// </remarks>
		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000CA9 RID: 3241 RVA: 0x0003233A File Offset: 0x0003133A
		public ImapBodyStructure BodyStructure
		{
			get
			{
				return this.l;
			}
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x00032342 File Offset: 0x00031342
		internal void a(HeaderCollection A_0)
		{
			this.m = A_0;
		}

		/// <summary>
		/// Gets a collection of additional message headers which have been explicitly requested from the server.
		/// </summary>
		/// <value>A reference to <see cref="T:MailBee.Mime.HeaderCollection" /> object containing extra headers of the message
		/// if they were requested, or a null reference (<b>Nothing</b> in Visual Basic) if this information is not available
		/// or was not requested.</value>
		/// <remarks>See <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> topic on how to obtain non-standard message headers within the envelope.</remarks>
		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000CAB RID: 3243 RVA: 0x0003234B File Offset: 0x0003134B
		public HeaderCollection ExtraHeaders
		{
			get
			{
				return this.m;
			}
		}

		/// <summary>
		/// Returns a reference to the specified item of the FETCH response.
		/// <seealso cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" />
		/// </summary>
		/// <param name="name">The name of the specified element of the response.</param>
		/// <param name="stringsAsBytes">If <b>true</b> and the specified item was not recognized
		/// by MailBee as predefined object, all strings within the item data will be returned as byte
		/// arrays; if <b>false</b>, all strings in a non-predefined object will be returned as <see cref="T:System.String" />.</param>
		/// <returns>If the specified item was found in the response data, the method returns
		/// a reference to the object representing this item; otherwise, the method returns a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="name" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// <para>
		/// This method can return objects of many different types depending on whether the specified item
		/// is predefined and whether it's a list of sub-items or a single item. In particular, if certain
		/// item is predefined (such as <i>BODYSTRUCTURE</i>, <i>UID</i>, <i>FLAGS</i>, <i>RFC822.SIZE</i>, etc) the corresponding
		/// object or value type will be returned (such as <see cref="T:MailBee.ImapMail.ImapBodyStructure" />, <see cref="T:System.Int64" />,
		/// <see cref="T:MailBee.ImapMail.MessageFlagSet" />, <see cref="T:System.Int32" />, etc).
		/// </para>
		/// <para>
		/// If <paramref name="name" /> is not recognized, the method returns <see cref="T:System.Collections.ArrayList" />
		/// object if the item is a list of sub-items, or byte[]/string depending on <paramref name="stringsAsBytes" /> value.
		/// In the case if <see cref="T:System.Collections.ArrayList" /> is returned, its sub-items will conform the same rule:
		/// if sub-item is a list, it will be returned as <see cref="T:System.Collections.ArrayList" />, otherwise, byte[] or string.
		/// Thus, <see cref="M:MailBee.ImapMail.Envelope.GetEnvelopeItem(System.String,System.Boolean)" /> method allows the developer to examine both simple FETCH items and complex
		/// nested structures with unlimited depth of hierarchy.
		/// </para>
		/// <para>
		/// The common use of setting <paramref name="stringsAsBytes" /> to <b>true</b> is when the application
		/// needs the item data as byte array. Otherwise, the developer should set <paramref name="stringsAsBytes" /> to <b>false</b>.
		/// </para>
		/// <para>The developer can use this method to obtain user-specified items of the FETCH response
		/// (for instance, the common use is getting certain MIME part of the message). To have the particular
		/// item listed in the FETCH response, the developer should first specify its key in <i>extraItems</i>
		/// parameter of <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> method.</para>
		/// <para>If you need to extract different items for different e-mails, you can either call <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> method multiple times specifying
		/// different items each time or use <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopesEx(System.Int64[],System.Boolean,MailBee.ImapMail.EnvelopeParts[],System.Int32[],System.String[][],System.String[][])" /> method. <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopesEx(System.Int64[],System.Boolean,MailBee.ImapMail.EnvelopeParts[],System.Int32[],System.String[][],System.String[][])" /> is faster as it
		/// executes as a single command (pipelining mode). The difference is especially noticable if you download many small items.</para>
		/// <note>Keys to be specified in <i>extraItems</i> parameters of <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> method
		/// can be different from their corresponding item names in FETCH responses. For instance,
		/// if <i>BODY.PEEK[1]</i> was requested, its name in the FETCH response would be <i>BODY[1]</i>.
		/// See IMAP4 protocol specification (RFC3501) for more information regarding FETCH requests and responses.</note>
		/// </remarks>
		/// <example>
		/// <para>
		/// This sample completely downloads all image files attached or embedded into the last message in the inbox,
		/// and saves them into C:\Temp folder. The IMAP4 server is queried twice: first, we download the body structure
		/// of the message to learn which parts as images, and then we download these parts. The entire message itself
		/// is not downloaded.
		/// </para>
		/// <para>To demonstrate that key names in FETCH requests and FETCH responses can be different,
		/// this sample downloads images in read-only mode (BODY.PEEK is used instead of BODY). Thus, running
		/// this sample won't cause the server to set "\Seen" flag for the message.</para>
		/// <para>This sample can extract items for one message per command  If you want to use it with multiple messages, see
		/// more advanced samples in <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopesEx(System.Int64[],System.Boolean,MailBee.ImapMail.EnvelopeParts[],System.Int32[],System.String[][],System.String[][])" /> and <see cref="M:MailBee.ImapMail.Imap.BeginDownloadEnvelopesEx(System.Int64[],System.Boolean,MailBee.ImapMail.EnvelopeParts[],System.Int32[],System.String[][],System.String[][],System.AsyncCallback,System.Object)" /> topics.
		/// Also, that advanced samples show how to extract text bodies (not only attachments).</para>
		/// <code lang="C#">
		/// using System;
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
		/// 		imp.Connect("imap.company.com");
		/// 		imp.Login("jdoe", "secret");
		/// 		imp.SelectFolder("INBOX");
		///
		/// 		// Download body structure.
		/// 		EnvelopeCollection envs = imp.DownloadEnvelopes(imp.MessageCount.ToString(), false,
		/// 			EnvelopeParts.BodyStructure, 0);
		///
		/// 		// The list of FETCH keys to request from the server.
		/// 		System.Collections.ArrayList fetchRequestKeys = new System.Collections.ArrayList();
		///
		/// 		// The list of FETCH keys to expect from the server in return to the request of
		/// 		// items listed in fetchRequestKeys.
		/// 		System.Collections.ArrayList fetchResponseKeys = new System.Collections.ArrayList();
		///
		/// 		// UID of the message for which we received the body structure.
		/// 		long uid = 0;
		///
		/// 		if (envs.Count &gt; 0)
		/// 		{
		/// 			Envelope env = envs[0];
		///
		/// 			// Get body structures of all MIME parts as flat list.
		/// 			ImapBodyStructureCollection parts = env.BodyStructure.GetAllParts();
		/// 			foreach (ImapBodyStructure part in parts)
		/// 			{
		/// 				if (part.ContentType.ToLower().IndexOf("image/") &gt; -1)
		/// 				{
		/// 					// For each image, we request its MIME part header and body
		/// 					// (the IMAP4 protocol does not support getting the entire MIME
		/// 					// part as a single block of data). Also note using .MIME instead of .HEADER
		/// 					// because some mail servers don't support .HEADER syntax.
		/// 					fetchRequestKeys.Add("BODY.PEEK[" + part.PartID + ".MIME]");
		/// 					fetchRequestKeys.Add("BODY.PEEK[" + part.PartID + "]");
		///
		/// 					// For BODY.PEEK[...] request the server will return BODY[...] response.
		/// 					fetchResponseKeys.Add("BODY[" + part.PartID + ".MIME]");
		/// 					fetchResponseKeys.Add("BODY[" + part.PartID + "]");
		/// 				}
		/// 			}
		///
		/// 			// Second time, we'll get message by its UID. This will avoid the situation
		/// 			// when new message arrives between two queries (and thus it could be possible
		/// 			// to download wrong message second time).
		/// 			uid = env.Uid;
		/// 		}
		///
		/// 		if (uid &gt; 0)
		/// 		{
		/// 			// Download images.
		/// 			envs = imp.DownloadEnvelopes(uid.ToString(), true,
		/// 				EnvelopeParts.Uid, 0, null,
		/// 				(string[])fetchRequestKeys.ToArray(typeof(string)));
		///
		/// 			if (envs.Count &gt; 0)
		/// 			{
		/// 				Envelope env = envs[0];
		///
		/// 				for (int i = 0; i &lt; fetchRequestKeys.Count; i += 2)
		/// 				{
		/// 					// Get MIME part header data.
		/// 					byte[] mimePartHeader = (byte[])env.GetEnvelopeItem(
		/// 						(string)fetchResponseKeys[i], true);
		///
		/// 					// Get MIME part body data.
		/// 					byte[] mimePartBody = (byte[])env.GetEnvelopeItem(
		/// 						(string)fetchResponseKeys[i + 1], true);
		///
		/// 					// Build MIME part data from header data and body data.
		/// 					byte[] mimePartData = new byte[mimePartHeader.Length + mimePartBody.Length];
		/// 					Buffer.BlockCopy(mimePartHeader, 0, mimePartData, 0, mimePartHeader.Length);
		/// 					Buffer.BlockCopy(mimePartBody, 0, mimePartData,
		/// 						mimePartHeader.Length, mimePartBody.Length);
		/// 					mimePartHeader = null;
		/// 					mimePartBody = null;
		///
		/// 					// Build Attachment object from the MIME part data.
		/// 					MimePart part = MimePart.Parse(mimePartData);
		/// 					Attachment picture = new Attachment(part);
		///
		/// 					// Save the image into C:\Temp folder.
		/// 					picture.SaveToFolder(@"C:\Temp", false);
		/// 				}
		/// 			}
		/// 		}
		///
		/// 		imp.Disconnect();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.ImapMail
		/// Imports MailBee.Mime
		///
		/// Module Sample
		/// 	Sub Main(ByVal args As String())
		/// 		Dim imp As New Imap
		///
		/// 		' Connect to the server, login and select inbox.
		/// 		imp.Connect("imap.company.com")
		/// 		imp.Login("jdoe", "secret")
		/// 		imp.SelectFolder("INBOX")
		///
		/// 		' Download body structure.
		/// 		Dim envs As EnvelopeCollection = imp.DownloadEnvelopes(imp.MessageCount.ToString(), _
		/// 			False, EnvelopeParts.BodyStructure, 0)
		///
		/// 		' The list of FETCH keys to request from the server.
		/// 		Dim fetchRequestKeys As New System.Collections.ArrayList
		///
		/// 		' The list of FETCH keys to expect from the server in return to the request of
		/// 		' items listed in fetchRequestKeys.
		/// 		Dim fetchResponseKeys As New System.Collections.ArrayList
		///
		/// 		' UID of the message for which we received the body structure.
		/// 		Dim uid As Long = 0
		/// 		If envs.Count &gt; 0 Then
		/// 			Dim env As Envelope = envs(0)
		///
		/// 			' Get body structures of all MIME parts as flat list.
		/// 			Dim parts As ImapBodyStructureCollection = env.BodyStructure.GetAllParts()
		/// 			For Each part As ImapBodyStructure In parts
		/// 				If part.ContentType.ToLower().IndexOf("image/") &gt; -1 Then
		/// 					' For each image, we request its MIME part header and body
		/// 					' (the IMAP4 protocol does not support getting the entire MIME
		/// 					' part as a single block of data). Also note using .MIME instead of .HEADER
		/// 					' because some mail servers don't support .HEADER syntax.
		/// 					fetchRequestKeys.Add("BODY.PEEK[" &amp; part.PartID &amp; ".MIME]")
		/// 					fetchRequestKeys.Add("BODY.PEEK[" &amp; part.PartID &amp; "]")
		///
		/// 					' For BODY.PEEK[...] request the server will return BODY[...] response.
		/// 					fetchResponseKeys.Add("BODY[" &amp; part.PartID &amp; ".MIME]")
		/// 					fetchResponseKeys.Add("BODY[" &amp; part.PartID &amp; "]")
		/// 				End If
		/// 			Next
		///
		/// 			' Second time, we'll get message by its UID. This will avoid the situation
		/// 			' when new message arrives between two queries (and thus it could be possible
		/// 			' to download wrong message second time).
		/// 			uid = env.Uid
		/// 		End If
		///
		/// 		If uid &gt; 0 Then
		/// 			' Download images.
		/// 			envs = imp.DownloadEnvelopes(uid.ToString(), True, EnvelopeParts.Uid, 0, _
		/// 				Nothing, CType(fetchRequestKeys.ToArray(GetType(String)), String()))
		///
		/// 			If envs.Count &gt; 0 Then
		/// 				Dim env As Envelope = envs(0)
		///
		/// 				Dim i As Integer
		/// 				For i = 0 To fetchRequestKeys.Count - 1 Step 2
		/// 					' Get MIME part header data.
		/// 					Dim mimePartHeader, mimePartBody As Byte()
		/// 					mimePartHeader = env.GetEnvelopeItem(CType(fetchResponseKeys(i), String), True)
		///
		/// 					' Get MIME part body data.
		/// 					mimePartBody = env.GetEnvelopeItem(CType(fetchResponseKeys(i + 1), String), True)
		///
		/// 					' Build MIME part data from header data and body data.
		/// 					Dim mimePartData As Byte()
		/// 					ReDim mimePartData(mimePartHeader.Length + mimePartBody.Length)
		/// 					Buffer.BlockCopy(mimePartHeader, 0, mimePartData, 0, mimePartHeader.Length)
		/// 					Buffer.BlockCopy(mimePartBody, 0, mimePartData, mimePartHeader.Length, mimePartBody.Length)
		/// 					mimePartHeader = Nothing
		/// 					mimePartBody = Nothing
		///
		/// 					' Build Attachment object from the MIME part data.
		/// 					Dim part As MimePart = MimePart.Parse(mimePartData)
		/// 					Dim picture As New Attachment(part)
		///
		/// 					' Save the image into C:\Temp folder.
		/// 					picture.SaveToFolder("C:\Temp", False)
		/// 				Next
		/// 			End If
		/// 		End If
		///
		/// 		imp.Disconnect()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000CAC RID: 3244 RVA: 0x00032354 File Offset: 0x00031354
		public object GetEnvelopeItem(string name, bool stringsAsBytes)
		{
			if (name == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			if (this.z == null)
			{
				return null;
			}
			name = name.ToUpper();
			object obj = this.z[name];
			if (obj == null)
			{
				return null;
			}
			return this.a(obj, stringsAsBytes, this.c);
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x0003239E File Offset: 0x0003139E
		internal void a(MailMessage A_0)
		{
			this.n = A_0;
		}

		/// <summary>
		/// Gets the entire or partial mail message.
		/// </summary>
		/// <value>A reference to <see cref="T:MailBee.Mime.MailMessage" /> object containing the entire message or its initial part (preview),
		/// or a null reference (<b>Nothing</b> in Visual Basic) if this information is not available
		/// or was not requested.
		/// </value>
		/// <remarks>
		/// Depending on parameter values of <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> method, this property may return
		/// the entire message, its header section, its header section + part of the body section, or a null reference.  
		/// See <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> topic on how to obtain the mail message within the envelope.
		/// <note>To obtain just mail messages or message headers (without flags, etc), it's convenient to use methods such as <see cref="M:MailBee.ImapMail.Imap.DownloadEntireMessage(System.Int64,System.Boolean)" />
		/// and <see cref="M:MailBee.ImapMail.Imap.DownloadMessageHeaders(System.String,System.Boolean)" />, which call <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> inside, filter
		/// the results, and return <see cref="T:MailBee.Mime.MailMessage" /> and <see cref="T:MailBee.Mime.MailMessageCollection" />
		/// objects.</note>
		/// </remarks>
		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000CAE RID: 3246 RVA: 0x000323A7 File Offset: 0x000313A7
		public MailMessage MessagePreview
		{
			get
			{
				return this.n;
			}
		}

		/// <summary>
		/// Gets the date and time when the message was composed.
		/// </summary>
		/// <value>A <see cref="T:System.DateTime" /> value indicating when the message was created, or <see cref="F:System.DateTime.MinValue" />
		/// if this information is not available.</value>
		/// <remarks>
		/// The server obtains this value from "Date:" header of the mail message.
		/// <note><see cref="P:MailBee.ImapMail.Envelope.DatesAsUtc" /> property can be set to force this property return UTC (GMT) date.</note>
		/// <para>In case if you encounter a message with invalid values in Date (for instance, 79 seconds while 59 is the maximum allowed limit),
		/// you can consider enabling <see cref="P:MailBee.Global.FixBadDates" /> to let MailBee tolerate such errors if they are not significant.</para>
		/// </remarks>
		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000CAF RID: 3247 RVA: 0x000323AF File Offset: 0x000313AF
		public DateTime Date
		{
			get
			{
				if (this.o == DateTime.MinValue)
				{
					return DateTime.MinValue;
				}
				if (this.b)
				{
					return this.o;
				}
				return this.o.ToLocalTime();
			}
		}

		/// <summary>
		/// Gets the subject line of the message.
		/// </summary>
		/// <value>The string containing the message subject.</value>
		/// <remarks>If the subject line is encoded, MailBee decodes it in human-readable form.</remarks>
		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000CB0 RID: 3248 RVA: 0x000323E3 File Offset: 0x000313E3
		public string Subject
		{
			get
			{
				if (this.a && this.p == null)
				{
					return string.Empty;
				}
				return this.p;
			}
		}

		/// <summary>
		/// Gets <see cref="T:MailBee.Mime.EmailAddress" /> object representing "From:" field of the message.
		/// </summary>
		/// <value>A reference to <see cref="T:MailBee.Mime.EmailAddress" /> object representing "From:" field of the message.</value>
		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x00032401 File Offset: 0x00031401
		public EmailAddress From
		{
			get
			{
				if (this.a && this.q == null)
				{
					return new EmailAddress();
				}
				return this.q;
			}
		}

		/// <summary>
		/// Gets <see cref="T:MailBee.Mime.EmailAddress" /> object representing the information about the actual sender of the message.
		/// </summary>
		/// <value>A reference to <see cref="T:MailBee.Mime.EmailAddress" /> object representing the information about the actual sender of the message.</value>
		/// <remarks>Usually, this property will return the same information as <see cref="P:MailBee.ImapMail.Envelope.From" /> property. However,
		/// if the message was sent from the address other than "From:", these properties will return different results.</remarks>
		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000CB2 RID: 3250 RVA: 0x0003241F File Offset: 0x0003141F
		public EmailAddress Sender
		{
			get
			{
				if (this.a && this.r == null)
				{
					return new EmailAddress();
				}
				return this.r;
			}
		}

		/// <summary>
		/// Gets <see cref="T:MailBee.Mime.EmailAddress" /> object representing "Reply-To:" field of the message.
		/// </summary>
		/// <value>A reference to <see cref="T:MailBee.Mime.EmailAddress" /> object representing "Reply-To:" field of the message.</value>
		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x0003243D File Offset: 0x0003143D
		public EmailAddressCollection ReplyTo
		{
			get
			{
				if (this.a && this.s == null)
				{
					return new EmailAddressCollection();
				}
				return this.s;
			}
		}

		/// <summary>
		/// Gets <see cref="T:MailBee.Mime.EmailAddressCollection" /> object representing "To:" recipients of the message.
		/// </summary>
		/// <value>A reference to <see cref="T:MailBee.Mime.EmailAddressCollection" /> object representing "To:" recipients of the message.</value>
		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000CB4 RID: 3252 RVA: 0x0003245B File Offset: 0x0003145B
		public EmailAddressCollection To
		{
			get
			{
				if (this.a && this.t == null)
				{
					return new EmailAddressCollection();
				}
				return this.t;
			}
		}

		/// <summary>
		/// Gets <see cref="T:MailBee.Mime.EmailAddressCollection" /> object representing "CC:" recipients of the message.
		/// </summary>
		/// <value>A reference to <see cref="T:MailBee.Mime.EmailAddressCollection" /> object representing "CC:" recipients of the message.</value>
		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000CB5 RID: 3253 RVA: 0x00032479 File Offset: 0x00031479
		public EmailAddressCollection Cc
		{
			get
			{
				if (this.a && this.u == null)
				{
					return new EmailAddressCollection();
				}
				return this.u;
			}
		}

		/// <summary>
		/// Gets <see cref="T:MailBee.Mime.EmailAddressCollection" /> object representing "BCC:" recipients of the message.
		/// </summary>
		/// <value>A reference to <see cref="T:MailBee.Mime.EmailAddressCollection" /> object representing "BCC:" recipients of the message.</value>
		/// <remarks>In most cases, this property will return empty <see cref="T:MailBee.Mime.EmailAddressCollection" /> object (or a null reference
		/// if <see cref="P:MailBee.ImapMail.Envelope.SafeMode" /> is <b>false</b>) because BCC information is usually stripped away from mail messages when they are sent.</remarks>
		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x00032497 File Offset: 0x00031497
		public EmailAddressCollection Bcc
		{
			get
			{
				if (this.a && this.v == null)
				{
					return new EmailAddressCollection();
				}
				return this.v;
			}
		}

		/// <summary>
		/// Returns the list of all recipients of the mail message.
		/// </summary>
		/// <returns>A reference to <see cref="T:MailBee.Mime.EmailAddressCollection" /> object containing
		/// all of the recipients of the mail message.</returns>
		/// <remarks>This method never returns a null reference (<b>Nothing</b> in Visual Basic), even
		/// if <see cref="P:MailBee.ImapMail.Envelope.SafeMode" /> is <b>false</b> and <see cref="P:MailBee.ImapMail.Envelope.To" />, <see cref="P:MailBee.ImapMail.Envelope.Cc" />, and <see cref="P:MailBee.ImapMail.Envelope.Bcc" />
		/// return a null reference.</remarks>
		// Token: 0x06000CB7 RID: 3255 RVA: 0x000324B8 File Offset: 0x000314B8
		public EmailAddressCollection GetAllRecipients()
		{
			EmailAddressCollection emailAddressCollection = new EmailAddressCollection();
			if (this.t != null)
			{
				emailAddressCollection.Add(this.t);
			}
			if (this.u != null)
			{
				emailAddressCollection.Add(this.u);
			}
			if (this.v != null)
			{
				emailAddressCollection.Add(this.v);
			}
			return emailAddressCollection;
		}

		/// <summary>
		/// Gets the value of "In-Reply-To" header of the message.
		/// </summary>
		/// <value>The string containing the value of "In-Reply-To" header of the message.</value>
		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000CB8 RID: 3256 RVA: 0x00032508 File Offset: 0x00031508
		public string InReplyTo
		{
			get
			{
				if (this.a && this.w == null)
				{
					return string.Empty;
				}
				return this.w;
			}
		}

		/// <summary>
		/// Gets the value of "Message-ID" header of the message.
		/// </summary>
		/// <value>The string containing the value of "Message-ID" header of the message.</value>
		/// <remarks>
		/// <para>The server obtains this value from the header section of the message. This is
		/// not Unique-ID value (<see cref="P:MailBee.ImapMail.Envelope.Uid" />) assigned by the server to each message in the folder.
		/// For instance, if the message is moved between folders, its UID changes while Message-ID does not.
		/// </para>
		/// <para>Usually, Message-ID is assigned to the message when it's composed. Thus, Message-ID identifies
		/// the message content. For instance, if the same message is placed into the IMAP4 folder twice, both
		/// copies will have the same Message-ID (while their <see cref="P:MailBee.ImapMail.Envelope.Uid" /> values will be different).</para>
		/// </remarks>
		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000CB9 RID: 3257 RVA: 0x00032526 File Offset: 0x00031526
		public string MessageID
		{
			get
			{
				if (this.a && this.x == null)
				{
					return string.Empty;
				}
				return this.x;
			}
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x00032544 File Offset: 0x00031544
		internal void a(bool A_0)
		{
			this.y = A_0;
		}

		/// <summary>
		/// Indicates if the envelope data has been successfully parsed.
		/// </summary>
		/// <value><b>true</b> if the envelope data requested from the server has been successfully parsed; otherwise, <b>false</b>.</value>
		/// <remarks>
		/// <para>This property exists for compatibility with not fully IMAP4-compliant servers. Due to complexity
		/// of IMAP4 responses, some implementation still fail to produce syntactically correct IMAP4 responses
		/// in some cases.
		/// </para>
		/// <para>The developer can use this property (or subscribe to <see cref="E:MailBee.ImapMail.Imap.ErrorOccurred" /> event,
		/// see code sample in <see cref="T:MailBee.ImapMail.Envelope" /> topic) to determine if all the data is correct. 
		/// </para>
		/// <note>This property (if <b>true</b>) does not indicate all properties of <see cref="T:MailBee.ImapMail.Envelope" /> object return
		/// actual values. It only relates to the properties for which the data was requested from the server.
		/// For instance, if <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> method was called with <i>parts</i>
		/// parameter set to <see cref="F:MailBee.ImapMail.EnvelopeParts.Uid" />, only <see cref="P:MailBee.ImapMail.Envelope.Uid" /> (and <see cref="P:MailBee.ImapMail.Envelope.MessageNumber" />,
		/// which is always available) properties will be set and <see cref="P:MailBee.ImapMail.Envelope.IsValid" /> will still return <b>true</b>.
		/// However, if UID value could not be parsed in the last case, <see cref="P:MailBee.ImapMail.Envelope.IsValid" /> would return <b>false</b>.
		/// </note>
		/// </remarks>
		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000CBB RID: 3259 RVA: 0x0003254D File Offset: 0x0003154D
		public bool IsValid
		{
			get
			{
				return this.y;
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x00032555 File Offset: 0x00031555
		// (set) Token: 0x06000CBD RID: 3261 RVA: 0x0003255D File Offset: 0x0003155D
		internal Hashtable KeyValueList
		{
			get
			{
				return this.z;
			}
			set
			{
				this.z = value;
			}
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x00032568 File Offset: 0x00031568
		internal static Envelope c(ArrayList A_0, Encoding A_1)
		{
			if (A_0 == null || A_0.Count < 10)
			{
				return null;
			}
			bool flag = true;
			DateTime dateTime = DateTime.MinValue;
			if (A_0[0] != null)
			{
				try
				{
					dateTime = global::a.i.k.a(((ao)A_0[0]).a(Encoding.GetEncoding(1252)), global::a.i.g.b);
				}
				catch
				{
					flag = false;
				}
			}
			string text = null;
			if (A_0[1] != null)
			{
				try
				{
					text = global::a.i.h.c(((ao)A_0[1]).a(A_1));
				}
				catch
				{
					flag = false;
				}
			}
			EmailAddressCollection emailAddressCollection;
			if (A_0[2] == null)
			{
				emailAddressCollection = null;
			}
			else
			{
				emailAddressCollection = Envelope.a(A_0[2] as ArrayList, A_1);
				if (emailAddressCollection == null)
				{
					flag = false;
				}
			}
			EmailAddress emailAddress = null;
			if (emailAddressCollection != null && emailAddressCollection.Count > 0)
			{
				emailAddress = emailAddressCollection[0];
			}
			if (A_0[3] != null)
			{
				emailAddressCollection = Envelope.a(A_0[3] as ArrayList, A_1);
				if (emailAddressCollection == null)
				{
					flag = false;
				}
			}
			EmailAddress emailAddress2 = null;
			if (emailAddressCollection != null && emailAddressCollection.Count > 0)
			{
				emailAddress2 = emailAddressCollection[0];
			}
			EmailAddressCollection emailAddressCollection2 = null;
			if (A_0[4] != null)
			{
				emailAddressCollection2 = Envelope.a(A_0[4] as ArrayList, A_1);
				if (emailAddressCollection2 == null)
				{
					flag = false;
				}
			}
			EmailAddressCollection emailAddressCollection3 = null;
			if (A_0[5] != null)
			{
				emailAddressCollection3 = Envelope.a(A_0[5] as ArrayList, A_1);
				if (emailAddressCollection3 == null)
				{
					flag = false;
				}
			}
			EmailAddressCollection emailAddressCollection4 = null;
			if (A_0[6] != null)
			{
				emailAddressCollection4 = Envelope.a(A_0[6] as ArrayList, A_1);
				if (emailAddressCollection4 == null)
				{
					flag = false;
				}
			}
			EmailAddressCollection emailAddressCollection5 = null;
			if (A_0[7] != null)
			{
				emailAddressCollection5 = Envelope.a(A_0[7] as ArrayList, A_1);
				if (emailAddressCollection5 == null)
				{
					flag = false;
				}
			}
			string text2 = null;
			if (A_0[8] != null)
			{
				try
				{
					text2 = ((ao)A_0[8]).a(A_1);
				}
				catch
				{
					flag = false;
				}
			}
			string text3 = null;
			if (A_0[9] != null)
			{
				try
				{
					text3 = ((ao)A_0[9]).a(Encoding.GetEncoding(1252));
				}
				catch
				{
					flag = false;
				}
			}
			return new Envelope(dateTime, text, emailAddress, emailAddress2, emailAddressCollection2, emailAddressCollection3, emailAddressCollection4, emailAddressCollection5, text2, text3, flag);
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x000327A0 File Offset: 0x000317A0
		private static EmailAddress b(ArrayList A_0, Encoding A_1)
		{
			if (A_0.Count < 4)
			{
				return null;
			}
			string text = null;
			string text2 = null;
			string text3 = null;
			if (A_0[0] != null)
			{
				try
				{
					text = global::a.i.h.c(((ao)A_0[0]).a(A_1));
				}
				catch
				{
					return null;
				}
			}
			if (A_0[2] != null)
			{
				try
				{
					text2 = ((ao)A_0[2]).a(A_1);
				}
				catch
				{
					return null;
				}
			}
			if (A_0[3] != null)
			{
				try
				{
					text3 = ((ao)A_0[3]).a(A_1);
				}
				catch
				{
					return null;
				}
			}
			if (text2 == null || text2 == string.Empty)
			{
				return null;
			}
			string text4;
			if (text3 == null || text3 == string.Empty)
			{
				text4 = text2;
			}
			else
			{
				text4 = text2 + "@" + text3;
			}
			return new EmailAddress(text4, text);
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x0003289C File Offset: 0x0003189C
		private static EmailAddressCollection a(ArrayList A_0, Encoding A_1)
		{
			if (A_0 == null)
			{
				return null;
			}
			EmailAddressCollection emailAddressCollection = new EmailAddressCollection();
			for (int i = 0; i < A_0.Count; i++)
			{
				ArrayList arrayList = A_0[i] as ArrayList;
				if (arrayList != null)
				{
					EmailAddress emailAddress = Envelope.b(arrayList, A_1);
					if (emailAddress != null)
					{
						emailAddressCollection.Add(emailAddress);
					}
				}
			}
			return emailAddressCollection;
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x000328E8 File Offset: 0x000318E8
		private object a(object A_0, bool A_1, Encoding A_2)
		{
			if (A_0 == null)
			{
				return null;
			}
			ArrayList arrayList = A_0 as ArrayList;
			if (arrayList != null)
			{
				for (int i = 0; i < arrayList.Count; i++)
				{
					arrayList[i] = this.a(arrayList[i], A_1, A_2);
				}
				return arrayList;
			}
			ao ao = A_0 as ao;
			if (ao == null)
			{
				return A_0;
			}
			if (A_1)
			{
				return ao.c();
			}
			return ao.a(A_2);
		}

		// Token: 0x040008A9 RID: 2217
		private bool a;

		// Token: 0x040008AA RID: 2218
		private bool b;

		// Token: 0x040008AB RID: 2219
		private Encoding c;

		// Token: 0x040008AC RID: 2220
		private int d;

		// Token: 0x040008AD RID: 2221
		private MessageFlagSet e;

		// Token: 0x040008AE RID: 2222
		private DateTime f;

		// Token: 0x040008AF RID: 2223
		private int g;

		// Token: 0x040008B0 RID: 2224
		private long h;

		// Token: 0x040008B1 RID: 2225
		private string i;

		// Token: 0x040008B2 RID: 2226
		private string j;

		// Token: 0x040008B3 RID: 2227
		private string[] k;

		// Token: 0x040008B4 RID: 2228
		private ImapBodyStructure l;

		// Token: 0x040008B5 RID: 2229
		private HeaderCollection m;

		// Token: 0x040008B6 RID: 2230
		private MailMessage n;

		// Token: 0x040008B7 RID: 2231
		private DateTime o;

		// Token: 0x040008B8 RID: 2232
		private string p;

		// Token: 0x040008B9 RID: 2233
		private EmailAddress q;

		// Token: 0x040008BA RID: 2234
		private EmailAddress r;

		// Token: 0x040008BB RID: 2235
		private EmailAddressCollection s;

		// Token: 0x040008BC RID: 2236
		private EmailAddressCollection t;

		// Token: 0x040008BD RID: 2237
		private EmailAddressCollection u;

		// Token: 0x040008BE RID: 2238
		private EmailAddressCollection v;

		// Token: 0x040008BF RID: 2239
		private string w;

		// Token: 0x040008C0 RID: 2240
		private string x;

		// Token: 0x040008C1 RID: 2241
		private bool y;

		// Token: 0x040008C2 RID: 2242
		private Hashtable z;
	}
}
