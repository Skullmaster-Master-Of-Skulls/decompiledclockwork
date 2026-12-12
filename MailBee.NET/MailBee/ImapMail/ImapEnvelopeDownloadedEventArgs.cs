using System;
using a;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Contains the event data for <see cref="E:MailBee.ImapMail.Imap.EnvelopeDownloaded" /> event.
	/// </summary>
	// Token: 0x02000182 RID: 386
	public class ImapEnvelopeDownloadedEventArgs : CommonEventArgs
	{
		// Token: 0x06000E2E RID: 3630 RVA: 0x00035812 File Offset: 0x00034812
		internal ImapEnvelopeDownloadedEventArgs(int A_0, int A_1, Envelope A_2, bc A_3)
			: base(A_3)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
		}

		/// <summary>
		/// Gets the message number (ordinal position in the folder) of the downloaded envelope.
		/// </summary>
		/// <value>An integer value in the range 1 to <see cref="P:MailBee.ImapMail.Imap.MessageCount" />,
		/// representing the message number of the downloaded envelope.</value>
		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06000E2F RID: 3631 RVA: 0x00035831 File Offset: 0x00034831
		public int MessageNumber
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets the length (in bytes) of the FETCH response containing the downloaded envelope data.
		/// </summary>
		/// <value>The length (in bytes) of the server response containing the downloaded envelope data.</value>
		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000E30 RID: 3632 RVA: 0x00035839 File Offset: 0x00034839
		public int DataLength
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets or sets the envelope which had been downloaded.
		/// </summary>
		/// <value>A reference to the mail message envelope which had been just downloaded, or a null reference
		/// (<b>Nothing</b> in Visual Basic) if there had been no message data in the server response.</value>
		/// <remarks>
		/// <para>When this property value is a null reference, this usually means the mail server replied with
		/// a response which could not be completely parsed (i.e. the mail server produces incorrect IMAP4 responses). In this case, the correspodning method
		/// of <see cref="T:MailBee.ImapMail.Imap" /> class which had been used to download message(s) will throw an exception after the method has
		/// finished receiving data from the IMAP4 server.</para>
		/// <para>The developer can also manually set this property value to a null reference to avoid
		/// inclusion of this envelope into the resulting <see cref="T:MailBee.ImapMail.EnvelopeCollection" />. For methods returning a single envelope
		/// (such as <see cref="M:MailBee.ImapMail.Imap.DownloadEntireMessage(System.Int64,System.Boolean)" />), the result will be a null reference.</para>
		/// <para>Setting this property to a null reference is also useful for downloading very large number of messages at once
		/// (when they won't fit in memory). In this case, the developer can save each message to database/disk in <see cref="E:MailBee.ImapMail.Imap.EnvelopeDownloaded" />
		/// event handler and then set <see cref="P:MailBee.ImapMail.ImapEnvelopeDownloadedEventArgs.DownloadedEnvelope" /> to a null reference to free the resources. This is efficient
		/// and memory conservative appoach.</para>
		/// </remarks>
		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000E31 RID: 3633 RVA: 0x00035841 File Offset: 0x00034841
		// (set) Token: 0x06000E32 RID: 3634 RVA: 0x00035849 File Offset: 0x00034849
		public Envelope DownloadedEnvelope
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

		// Token: 0x04000931 RID: 2353
		private int a;

		// Token: 0x04000932 RID: 2354
		private int b;

		// Token: 0x04000933 RID: 2355
		private Envelope c;
	}
}
