using System;
using System.Runtime.Serialization;
using a;

namespace MailBee.ImapMail
{
	/// <summary>
	/// The exception that is thrown when MailBee encounters FETCH response which could not be completely parsed.
	/// <seealso cref="T:MailBee.ImapMail.Envelope" />
	/// </summary>
	/// <remarks>
	/// <para>If this exception occurs, the <see cref="P:MailBee.ImapMail.Envelope.IsValid" /> property of the corresponding <see cref="T:MailBee.ImapMail.Envelope" /> object will be set to
	/// <b>false</b>. The common reason of occurrence of this exception is errors in the
	/// mail server implementation.
	/// </para>
	/// <para>This exception is thrown to the application code only when it occurs during execution of
	/// methods which return a single object (such as <see cref="M:MailBee.ImapMail.Imap.DownloadEntireMessage(System.Int64,System.Boolean)" />). Methods which
	/// return collections of objects (such as <see cref="M:MailBee.ImapMail.Imap.DownloadEntireMessages(System.String,System.Boolean)" />, <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" />, etc)
	/// only raise <see cref="E:MailBee.ImapMail.Imap.ErrorOccurred" /> event passing this exception as <see cref="P:MailBee.ErrorEventArgs.Reason" /> value.
	/// The execution then continues. This allows the application to skip the invalid envelope or message and proceed with subsequent messages if any.</para>
	/// </remarks>
	// Token: 0x02000191 RID: 401
	[Serializable]
	public class MailBeeImapInvalidEnvelopeException : MailBeeEmailProtocolException
	{
		// Token: 0x06000E67 RID: 3687 RVA: 0x00035A85 File Offset: 0x00034A85
		internal MailBeeImapInvalidEnvelopeException(int A_0, ai A_1, Envelope A_2)
			: base(MailBeeImapInvalidEnvelopeException.a(A_0, A_2), A_0, A_1)
		{
			this.m_invalidEnvelope = A_2;
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x00035A9D File Offset: 0x00034A9D
		protected MailBeeImapInvalidEnvelopeException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x00035AA7 File Offset: 0x00034AA7
		private static string a(int A_0, Envelope A_1)
		{
			return a5.a(A_0) + string.Format(Resources.Instance.ErrorDescSuffix_ImapInvalidEnvelopeMessageNumber0, A_1.MessageNumber);
		}

		/// <summary>
		/// Gets the invalid envelope which could not parsed.
		/// </summary>
		/// <value>A reference to the <see cref="T:MailBee.ImapMail.Envelope" /> object representing the FETCH
		/// response which could not be completely parsed.</value>
		/// <remarks>Methods which download mail messages (such as <see cref="M:MailBee.ImapMail.Imap.DownloadEntireMessages(System.String,System.Boolean)" />)
		/// internally call <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> to get envelopes, and then
		/// return mail messages by extracting them from <see cref="P:MailBee.ImapMail.Envelope.MessagePreview" />
		/// property of the <see cref="T:MailBee.ImapMail.Envelope" /> objects. Thus, <see cref="T:MailBee.ImapMail.MailBeeImapInvalidEnvelopeException" />
		/// can be thrown not only with <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean,MailBee.ImapMail.EnvelopeParts,System.Int32,System.String[],System.String[])" /> methods, but also with the methods
		/// which download entire messages or message headers, including <see cref="M:MailBee.ImapMail.Imap.DownloadEntireMessage(System.Int64,System.Boolean)" />,
		/// <see cref="M:MailBee.ImapMail.Imap.DownloadMessageHeaders(System.String,System.Boolean)" />, etc.</remarks>
		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000E6A RID: 3690 RVA: 0x00035ACE File Offset: 0x00034ACE
		public Envelope InvalidEnvelope
		{
			get
			{
				return this.m_invalidEnvelope;
			}
		}

		// Token: 0x04000943 RID: 2371
		private Envelope m_invalidEnvelope;
	}
}
