using System;
using System.Net;
using System.Net.Sockets;
using a;

namespace MailBee
{
	/// <summary>
	/// Contains the event data for <b>SocketCreating</b> events (such as
	/// <see cref="E:MailBee.SmtpMail.Smtp.SocketCreating">Smtp.SocketCreating</see>,
	/// <see cref="E:MailBee.Pop3Mail.Pop3.SocketCreating">Pop3.SocketCreating</see> or
	/// <see cref="E:MailBee.ImapMail.Imap.SocketCreating">Imap.SocketCreating</see>).
	/// </summary>
	// Token: 0x0200003B RID: 59
	public class SocketCreatingEventArgs : CommonEventArgs
	{
		// Token: 0x06000180 RID: 384 RVA: 0x00007EF8 File Offset: 0x00006EF8
		internal SocketCreatingEventArgs(ac A_0, ai A_1, bc A_2)
			: base(A_2)
		{
			this.a = A_1;
			this.b = A_0;
		}

		/// <summary>
		/// Gets a reference to the end point of the remote host to which
		/// the connection will be established.
		/// </summary>
		/// <value>The end point which provides information about IP address and port of the
		/// connection with the remote host.</value>
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000181 RID: 385 RVA: 0x00007F0F File Offset: 0x00006F0F
		public IPEndPoint RemoteEndPoint
		{
			get
			{
				return this.a.d();
			}
		}

		/// <summary>
		/// Gets the name of the remote host to which the connection will be established.
		/// </summary>
		/// <value>A string indicating the name of the remote host.</value>
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00007F1C File Offset: 0x00006F1C
		public string RemoteHostName
		{
			get
			{
				return this.a.b();
			}
		}

		/// <summary>
		/// Gets application-level protocol of the to-be-established connection.
		/// </summary>
		/// <value>The protocol of the to-be-established connection, or <see cref="F:MailBee.TopLevelProtocolType.Unknown" />
		/// if the protocol is unknown.</value>
		/// <remarks>This value indicates the protocol this connection will be used for.</remarks>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000183 RID: 387 RVA: 0x00007F29 File Offset: 0x00006F29
		public TopLevelProtocolType Protocol
		{
			get
			{
				return this.a.e();
			}
		}

		/// <summary>
		/// Gets or sets the socket object which will be used to establish the connection.
		/// </summary>
		/// <value>The <see cref="T:System.Net.Sockets.Socket" /> object to be used for making the connection, or a null reference (<b>Nothing</b> in Visual Basic) to
		/// let MailBee create the socket. The default value is null reference.</value>
		/// <remarks>
		/// You can set this property to provide your own (such as specially configured) socket object.
		/// <note>You must be prepared to the situation when multiple sockets are requested for the same connection (for instance,
		/// the previous attempt failed because IPv6 endpoint was provided or more than one SMTP server was provided and several were tried, etc).
		/// You need to provide fresh socket object each time because sockets cannot be reused no matter if the connection attempt failed or not.
		/// </note>
		/// In case of UWP edition, this property has <b>StreamSocket</b> type.
		/// </remarks>
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00007F36 File Offset: 0x00006F36
		// (set) Token: 0x06000185 RID: 389 RVA: 0x00007F43 File Offset: 0x00006F43
		public Socket NewSocket
		{
			get
			{
				return this.b.a();
			}
			set
			{
				this.b.a(value);
			}
		}

		// Token: 0x0400015A RID: 346
		private ai a;

		// Token: 0x0400015B RID: 347
		private ac b;
	}
}
