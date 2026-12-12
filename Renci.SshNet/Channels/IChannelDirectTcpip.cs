using System;
using System.Net.Sockets;
using Renci.SshNet.Common;

namespace Renci.SshNet.Channels
{
	/// <summary>
	/// A "direct-tcpip" SSH channel.
	/// </summary>
	// Token: 0x0200010A RID: 266
	internal interface IChannelDirectTcpip : IDisposable
	{
		/// <summary>
		/// Occurs when an exception is thrown while processing channel messages.
		/// </summary>
		// Token: 0x1400004F RID: 79
		// (add) Token: 0x06000B55 RID: 2901
		// (remove) Token: 0x06000B56 RID: 2902
		event EventHandler<ExceptionEventArgs> Exception;

		/// <summary>
		/// Gets a value indicating whether this channel is open.
		/// </summary>
		/// <value>
		/// <c>true</c> if this channel is open; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000B57 RID: 2903
		bool IsOpen { get; }

		/// <summary>
		/// Gets the local channel number.
		/// </summary>
		/// <value>
		/// The local channel number.
		/// </value>
		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000B58 RID: 2904
		uint LocalChannelNumber { get; }

		/// <summary>
		/// Opens a channel for a locally forwarded TCP/IP port.
		/// </summary>
		/// <param name="remoteHost">The name of the remote host to forward to.</param>
		/// <param name="port">The port of the remote hosts to forward to.</param>
		/// <param name="forwardedPort">The forwarded port for which the channel is opened.</param>
		/// <param name="socket">The socket to receive requests from, and send responses from the remote host to.</param>
		// Token: 0x06000B59 RID: 2905
		void Open(string remoteHost, uint port, IForwardedPort forwardedPort, Socket socket);

		/// <summary>
		/// Binds the channel to the remote host.
		/// </summary>
		// Token: 0x06000B5A RID: 2906
		void Bind();

		/// <summary>
		/// Closes the channel.
		/// </summary>
		// Token: 0x06000B5B RID: 2907
		void Close();
	}
}
