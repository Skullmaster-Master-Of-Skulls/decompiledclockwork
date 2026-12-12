using System;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Defines message elements available for download using <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> method.
	/// <seealso cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" />
	/// <seealso cref="T:MailBee.ImapMail.Envelope" />
	/// </summary>
	/// <remarks>
	/// <para>In the IMAP4 protocol, all message related information is downloaded using FETCH command.
	/// <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> method issues FETCH command, processes its responses, and represents
	/// it to the application as the <see cref="T:MailBee.ImapMail.EnvelopeCollection" /> of <see cref="T:MailBee.ImapMail.Envelope" /> objects where
	/// each object represents a single FETCH response (one response corresponds to a single message).</para>
	/// <para>With FETCH commands, it's possible to download any parts or attributes of mail messages. The most common
	/// attribute is ENVELOPE (that's why MailBee's object which encapsulates FETCH response is called
	/// <see cref="T:MailBee.ImapMail.Envelope" />). However, with FETCH response, it's also possible to download any other elements
	/// of mail messages (and it's even not necessary to download ENVELOPE element itself).</para>
	/// <para>Depending on which elements of FETCH response were requested during <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" />
	/// method call, certain properties of the <see cref="T:MailBee.ImapMail.Envelope" /> objects within the returned collection may
	/// contain empty values or useful information. For instance, if only <see cref="F:MailBee.ImapMail.EnvelopeParts.Uid" /> was requested,
	/// the only property values which will be set in the <see cref="T:MailBee.ImapMail.Envelope" /> object are <see cref="P:MailBee.ImapMail.Envelope.Uid" /> and
	/// <see cref="P:MailBee.ImapMail.Envelope.MessageNumber" />.</para>
	/// <para><see cref="P:MailBee.ImapMail.Envelope.Uid" /> and <see cref="P:MailBee.ImapMail.Envelope.MessageNumber" /> property values are always available. To obtain
	/// other message-related information, the developer should request the corresponding items from the server
	/// when calling <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> method. The items to be downloaded need to be specified in <i>parts</i>
	/// parameter of <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> method.</para>
	/// <para>The following list shows relationships beetween <see cref="T:MailBee.ImapMail.EnvelopeParts" /> elements and <see cref="T:MailBee.ImapMail.Envelope" />
	/// object properties which are set when the corresponding elements have been requested during <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" />
	/// method call:
	/// <list type="table">
	/// <listheader><term><see cref="T:MailBee.ImapMail.EnvelopeParts" /> element</term><term><see cref="F:MailBee.ImapMail.EnvelopeParts.Envelope" /> property</term></listheader>
	/// <item><description><see cref="F:MailBee.ImapMail.EnvelopeParts.Flags" /></description><description><see cref="P:MailBee.ImapMail.Envelope.Flags" /></description></item>
	/// <item><description><see cref="F:MailBee.ImapMail.EnvelopeParts.InternalDate" /></description><description><see cref="P:MailBee.ImapMail.Envelope.DateReceived" /></description></item>
	/// <item><description><see cref="F:MailBee.ImapMail.EnvelopeParts.Rfc822Size" /></description><description><see cref="P:MailBee.ImapMail.Envelope.Size" /></description></item>
	/// <item><description><see cref="F:MailBee.ImapMail.EnvelopeParts.Envelope" /></description><description><see cref="P:MailBee.ImapMail.Envelope.Bcc" />, <see cref="P:MailBee.ImapMail.Envelope.Cc" />, <see cref="P:MailBee.ImapMail.Envelope.Date" />, <see cref="P:MailBee.ImapMail.Envelope.From" />, <see cref="P:MailBee.ImapMail.Envelope.InReplyTo" />, <see cref="P:MailBee.ImapMail.Envelope.MessageID" />, <see cref="P:MailBee.ImapMail.Envelope.ReplyTo" />, <see cref="P:MailBee.ImapMail.Envelope.Sender" />, <see cref="P:MailBee.ImapMail.Envelope.Subject" />, <see cref="P:MailBee.ImapMail.Envelope.To" /></description></item>
	/// <item><description><see cref="F:MailBee.ImapMail.EnvelopeParts.BodyStructure" /></description><description><see cref="P:MailBee.ImapMail.Envelope.BodyStructure" /></description></item>
	/// <item><description><see cref="F:MailBee.ImapMail.EnvelopeParts.MessagePreview" /></description><description><see cref="P:MailBee.ImapMail.Envelope.MessagePreview" /></description></item>
	/// <item><description><see cref="F:MailBee.ImapMail.EnvelopeParts.MailBeeEnvelope" /></description><description>Combination of effects of <see cref="F:MailBee.ImapMail.EnvelopeParts.Flags" />, <see cref="F:MailBee.ImapMail.EnvelopeParts.InternalDate" />, <see cref="F:MailBee.ImapMail.EnvelopeParts.Rfc822Size" />, and <see cref="F:MailBee.ImapMail.EnvelopeParts.Envelope" /></description></item>
	/// <item><description><see cref="F:MailBee.ImapMail.EnvelopeParts.All" /></description><description>Combination of effects of <see cref="F:MailBee.ImapMail.EnvelopeParts.MailBeeEnvelope" />, <see cref="F:MailBee.ImapMail.EnvelopeParts.BodyStructure" />, and <see cref="F:MailBee.ImapMail.EnvelopeParts.MessagePreview" /></description></item>
	/// <item><description>Gmail specific message-id, thread-id, label list</description><description>Can be used only with Gmail-compatible server (The mail server must support Gmail search syntax ("x-gm-ext-1" capability must be listed in <see cref="M:MailBee.ImapMail.Imap.GetExtensions" /> results).</description></item>
	/// </list>
	/// </para>
	/// <note><see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> method also allows the application to download FETCH items by their names. The developer
	/// can use this to download the specific MIME parts of the message, the specific headers, or if the particular server
	/// supports non-standard FETCH elements the developer interested in.</note>
	/// </remarks>
	// Token: 0x02000180 RID: 384
	[Flags]
	public enum EnvelopeParts
	{
		/// <summary>
		/// Request UID of the message. Since this value is 0, the UID is always requested. Also,
		/// the server always returns the ordinal number of the message in the folder (<see cref="P:MailBee.ImapMail.Envelope.MessageNumber" />).
		/// </summary>
		// Token: 0x04000925 RID: 2341
		Uid = 0,
		/// <summary>
		/// Request the message flags.
		/// </summary>
		// Token: 0x04000926 RID: 2342
		Flags = 1,
		/// <summary>
		/// Request the datetime value assigned by the server to message (usually, it's the date
		/// when the message was received by the server).
		/// </summary>
		// Token: 0x04000927 RID: 2343
		InternalDate = 2,
		/// <summary>
		/// Request the length of the entire message in bytes.
		/// </summary>
		// Token: 0x04000928 RID: 2344
		Rfc822Size = 4,
		/// <summary>
		/// Request the ENVELOPE information of the message.
		/// </summary>
		// Token: 0x04000929 RID: 2345
		Envelope = 8,
		/// <summary>
		/// Request the body structure of the message.
		/// </summary>
		// Token: 0x0400092A RID: 2346
		BodyStructure = 16,
		/// <summary>
		/// Request the message header or the entire message. This item can be used
		/// in conjunction with <i>bodyPreviewSize</i> parameter of <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> method.
		/// </summary>
		// Token: 0x0400092B RID: 2347
		MessagePreview = 32,
		/// <summary>
		/// The combination of <see cref="F:MailBee.ImapMail.EnvelopeParts.Flags" />, <see cref="F:MailBee.ImapMail.EnvelopeParts.InternalDate" />, <see cref="F:MailBee.ImapMail.EnvelopeParts.Rfc822Size" />, and <see cref="F:MailBee.ImapMail.EnvelopeParts.Envelope" />.
		/// </summary>
		// Token: 0x0400092C RID: 2348
		MailBeeEnvelope = 15,
		/// <summary>
		/// The combination of <see cref="F:MailBee.ImapMail.EnvelopeParts.MailBeeEnvelope" />, <see cref="F:MailBee.ImapMail.EnvelopeParts.BodyStructure" />, and <see cref="F:MailBee.ImapMail.EnvelopeParts.MessagePreview" />. Note that Gmail-specific fields are not included.
		/// </summary>
		// Token: 0x0400092D RID: 2349
		All = 63,
		/// <summary>
		/// Request the Gmail-specific message-id (with it, unique message may be identified across multiple folders). This message-id is a string containing 64-bit positive number.
		/// </summary>
		// Token: 0x0400092E RID: 2350
		GmailMessageID = 64,
		/// <summary>
		/// Request the Gmail-specific thread-id (with it, you can group multiple messages in conversations). This thread-id is a string containing 64-bit positive number.
		/// </summary>
		// Token: 0x0400092F RID: 2351
		GmailThreadID = 128,
		/// <summary>
		/// Request the Gmail-specific list of labels associated with the message.
		/// </summary>
		// Token: 0x04000930 RID: 2352
		GmailLabels = 256
	}
}
