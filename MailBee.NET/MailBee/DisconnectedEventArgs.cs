using System;
using System.Net;
using a;

namespace MailBee
{
	/// <summary>
	/// Contains the event data for <b>Disconnected</b> events (such as
	/// <see cref="E:MailBee.SmtpMail.Smtp.Disconnected">Smtp.Disconnected</see>,
	/// <see cref="E:MailBee.Pop3Mail.Pop3.Disconnected">Pop3.Disconnected</see> or
	/// <see cref="E:MailBee.ImapMail.Imap.Disconnected">Imap.Disconnected</see>).
	/// </summary>
	// Token: 0x0200005C RID: 92
	public class DisconnectedEventArgs : CommonEventArgs
	{
		// Token: 0x0600037B RID: 891 RVA: 0x00008E42 File Offset: 0x00007E42
		internal DisconnectedEventArgs(bool A_0, ai A_1, bc A_2)
			: base(A_2)
		{
			this.a = A_0;
			this.b = A_1;
		}

		/// <summary>
		/// Indicates whether this event occurred as a result of calling <b>Disconnect</b> method
		/// so that the proper logout command was issued to the server, or the connection was terminated.
		/// </summary>
		/// <value><b>true</b> if logout command (such as <i>QUIT</i> for POP3 and SMTP protocols or <i>LOGOUT</i> for IMAP4)
		/// has been successfully issued prior to actual disconnecting from the server;
		/// otherwise, <b>false</b>.</value>
		/// <remarks>You can use this property value to learn whether the connection was
		/// closed properly or not. This is especially important in the case of
		/// <see cref="E:MailBee.Pop3Mail.Pop3.Disconnected">Pop3.Disconnected</see> event, since
		/// the POP3 server will not actually delete messages flagged for deletion during the POP3 session
		/// if the connection was terminated rather than properly closed.
		/// </remarks>
		// Token: 0x1700020F RID: 527
		// (get) Token: 0x0600037C RID: 892 RVA: 0x00008E59 File Offset: 0x00007E59
		public bool IsNormalShutdown
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets a reference to the end point of the remote host to which
		/// the connection was closed.
		/// </summary>
		/// <value>The end point which provides information about IP address and port of the
		/// connection which was just closed.</value>
		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00008E61 File Offset: 0x00007E61
		public IPEndPoint RemoteEndPoint
		{
			get
			{
				return this.b.d();
			}
		}

		/// <summary>
		/// Gets the name of the remote host to which the connection was closed.
		/// </summary>
		/// <value>A string indicating the name of the remote host.</value>
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600037E RID: 894 RVA: 0x00008E6E File Offset: 0x00007E6E
		public string RemoteHostName
		{
			get
			{
				return this.b.b();
			}
		}

		/// <summary>
		/// Gets application-level protocol of the closed connection.
		/// </summary>
		/// <value>The protocol which has been used with the connection until it was closed, or <see cref="F:MailBee.TopLevelProtocolType.Unknown" />
		/// if the protocol is unknown.</value>
		/// <remarks>This value indicates the protocol this connection was used for.</remarks>
		// Token: 0x17000212 RID: 530
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00008E7B File Offset: 0x00007E7B
		public TopLevelProtocolType Protocol
		{
			get
			{
				return this.b.e();
			}
		}

		// Token: 0x04000166 RID: 358
		private bool a;

		// Token: 0x04000167 RID: 359
		private ai b;
	}
}
