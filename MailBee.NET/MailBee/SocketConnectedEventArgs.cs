using System;
using System.Net;
using a;

namespace MailBee
{
	/// <summary>
	/// Contains the event data for <b>SocketConnected</b> events (such as
	/// <see cref="E:MailBee.SmtpMail.Smtp.SocketConnected">Smtp.SocketConnected</see>,
	/// <see cref="E:MailBee.Pop3Mail.Pop3.SocketConnected">Pop3.SocketConnected</see> or
	/// <see cref="E:MailBee.ImapMail.Imap.SocketConnected">Imap.SocketConnected</see>).
	/// </summary>
	// Token: 0x0200003D RID: 61
	public class SocketConnectedEventArgs : CommonEventArgs
	{
		// Token: 0x0600018A RID: 394 RVA: 0x00007F51 File Offset: 0x00006F51
		internal SocketConnectedEventArgs(ai A_0, bc A_1)
			: base(A_1)
		{
			this.a = A_0;
		}

		/// <summary>
		/// Gets a reference to the end point of the remote host to which
		/// the connection was just established.
		/// </summary>
		/// <value>The end point which provides information about IP address and port of the
		/// connection with the remote host.</value>
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00007F61 File Offset: 0x00006F61
		public IPEndPoint RemoteEndPoint
		{
			get
			{
				return this.a.d();
			}
		}

		/// <summary>
		/// Gets the name of the remote host to which the connection was just established.
		/// </summary>
		/// <value>A string indicating the name of the remote host.</value>
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00007F6E File Offset: 0x00006F6E
		public string RemoteHostName
		{
			get
			{
				return this.a.b();
			}
		}

		/// <summary>
		/// Gets application-level protocol of the established connection.
		/// </summary>
		/// <value>The protocol of the established connection, or <see cref="F:MailBee.TopLevelProtocolType.Unknown" />
		/// if the protocol is unknown.</value>
		/// <remarks>This value indicates the protocol this connection will be used for.</remarks>
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00007F7B File Offset: 0x00006F7B
		public TopLevelProtocolType Protocol
		{
			get
			{
				return this.a.e();
			}
		}

		// Token: 0x0400015C RID: 348
		private ai a;
	}
}
