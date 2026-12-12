using System;
using System.Threading;
using Renci.SshNet.Channels;
using Renci.SshNet.Common;
using Renci.SshNet.Messages;
using Renci.SshNet.Messages.Authentication;
using Renci.SshNet.Messages.Connection;

namespace Renci.SshNet
{
	/// <summary>
	/// Provides functionality to connect and interact with SSH server.
	/// </summary>
	// Token: 0x02000014 RID: 20
	internal interface ISession : IDisposable
	{
		/// <summary>
		/// Gets or sets the connection info.
		/// </summary>
		/// <value>The connection info.</value>
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000CC RID: 204
		IConnectionInfo ConnectionInfo { get; }

		/// <summary>
		/// Gets a value indicating whether the session is connected.
		/// </summary>
		/// <value>
		/// <c>true</c> if the session is connected; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000CD RID: 205
		bool IsConnected { get; }

		/// <summary>
		/// Gets the session semaphore that controls session channels.
		/// </summary>
		/// <value>
		/// The session semaphore.
		/// </value>
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000CE RID: 206
		SemaphoreLight SessionSemaphore { get; }

		/// <summary>
		/// Gets a <see cref="T:System.Threading.WaitHandle" /> that can be used to wait for the message listener loop to complete.
		/// </summary>
		/// <value>
		/// A <see cref="T:System.Threading.WaitHandle" /> that can be used to wait for the message listener loop to complete, or
		/// <c>null</c> when the session has not been connected.
		/// </value>
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000CF RID: 207
		WaitHandle MessageListenerCompleted { get; }

		/// <summary>
		/// Connects to the server.
		/// </summary>
		/// <exception cref="T:System.Net.Sockets.SocketException">Socket connection to the SSH server or proxy server could not be established, or an error occurred while resolving the hostname.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">SSH session could not be established.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshAuthenticationException">Authentication of SSH session failed.</exception>
		/// <exception cref="T:Renci.SshNet.Common.ProxyException">Failed to establish proxy connection.</exception>
		// Token: 0x060000D0 RID: 208
		void Connect();

		/// <summary>
		/// Create a new SSH session channel.
		/// </summary>
		/// <returns>
		/// A new SSH session channel.
		/// </returns>
		// Token: 0x060000D1 RID: 209
		IChannelSession CreateChannelSession();

		/// <summary>
		/// Create a new channel for a locally forwarded TCP/IP port.
		/// </summary>
		/// <returns>
		/// A new channel for a locally forwarded TCP/IP port.
		/// </returns>
		// Token: 0x060000D2 RID: 210
		IChannelDirectTcpip CreateChannelDirectTcpip();

		/// <summary>
		/// Creates a "forwarded-tcpip" SSH channel.
		/// </summary>
		/// <returns>
		/// A new "forwarded-tcpip" SSH channel.
		/// </returns>
		// Token: 0x060000D3 RID: 211
		IChannelForwardedTcpip CreateChannelForwardedTcpip(uint remoteChannelNumber, uint remoteWindowSize, uint remoteChannelDataPacketSize);

		/// <summary>
		/// Disconnects from the server.
		/// </summary>
		/// <remarks>
		/// This sends a <b>SSH_MSG_DISCONNECT</b> message to the server, waits for the
		/// server to close the socket on its end and subsequently closes the client socket.
		/// </remarks>
		// Token: 0x060000D4 RID: 212
		void Disconnect();

		/// <summary>
		/// Called when client is disconnecting from the server.
		/// </summary>
		// Token: 0x060000D5 RID: 213
		void OnDisconnecting();

		/// <summary>
		/// Registers SSH message with the session.
		/// </summary>
		/// <param name="messageName">The name of the message to register with the session.</param>
		// Token: 0x060000D6 RID: 214
		void RegisterMessage(string messageName);

		/// <summary>
		/// Sends a message to the server.
		/// </summary>
		/// <param name="message">The message to send.</param>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">The client is not connected.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshOperationTimeoutException">The operation timed out.</exception>
		/// <exception cref="T:System.InvalidOperationException">The size of the packet exceeds the maximum size defined by the protocol.</exception>
		// Token: 0x060000D7 RID: 215
		void SendMessage(Message message);

		/// <summary>
		/// Sends a message to the server.
		/// </summary>
		/// <param name="message">The message to send.</param>
		/// <returns>
		/// <c>true</c> if the message was sent to the server; otherwise, <c>false</c>.
		/// </returns>
		/// <exception cref="T:System.InvalidOperationException">The size of the packet exceeds the maximum size defined by the protocol.</exception>
		/// <remarks>
		/// This methods returns <c>false</c> when the attempt to send the message results in a
		/// <see cref="T:System.Net.Sockets.SocketException" /> or a <see cref="T:Renci.SshNet.Common.SshException" />.
		/// </remarks>
		// Token: 0x060000D8 RID: 216
		bool TrySendMessage(Message message);

		/// <summary>
		/// Unregister SSH message from the session.
		/// </summary>
		/// <param name="messageName">The name of the message to unregister with the session.</param>
		// Token: 0x060000D9 RID: 217
		void UnRegisterMessage(string messageName);

		/// <summary>
		/// Waits for the specified handle or the exception handle for the receive thread
		/// to signal within the connection timeout.
		/// </summary>
		/// <param name="waitHandle">The wait handle.</param>
		/// <exception cref="T:Renci.SshNet.Common.SshConnectionException">A received package was invalid or failed the message integrity check.</exception>
		/// <exception cref="T:Renci.SshNet.Common.SshOperationTimeoutException">None of the handles are signaled in time and the session is not disconnecting.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">A socket error was signaled while receiving messages from the server.</exception>
		/// <remarks>
		/// When neither handles are signaled in time and the session is not closing, then the
		/// session is disconnected.
		/// </remarks>
		// Token: 0x060000DA RID: 218
		void WaitOnHandle(WaitHandle waitHandle);

		/// <summary>
		/// Occurs when <see cref="T:Renci.SshNet.Messages.Connection.ChannelCloseMessage" /> message received
		/// </summary>
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060000DB RID: 219
		// (remove) Token: 0x060000DC RID: 220
		event EventHandler<MessageEventArgs<ChannelCloseMessage>> ChannelCloseReceived;

		/// <summary>
		/// Occurs when <see cref="T:Renci.SshNet.Messages.Connection.ChannelDataMessage" /> message received
		/// </summary>
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060000DD RID: 221
		// (remove) Token: 0x060000DE RID: 222
		event EventHandler<MessageEventArgs<ChannelDataMessage>> ChannelDataReceived;

		/// <summary>
		/// Occurs when <see cref="T:Renci.SshNet.Messages.Connection.ChannelEofMessage" /> message received
		/// </summary>
		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060000DF RID: 223
		// (remove) Token: 0x060000E0 RID: 224
		event EventHandler<MessageEventArgs<ChannelEofMessage>> ChannelEofReceived;

		/// <summary>
		/// Occurs when <see cref="T:Renci.SshNet.Messages.Connection.ChannelExtendedDataMessage" /> message received
		/// </summary>
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x060000E1 RID: 225
		// (remove) Token: 0x060000E2 RID: 226
		event EventHandler<MessageEventArgs<ChannelExtendedDataMessage>> ChannelExtendedDataReceived;

		/// <summary>
		/// Occurs when <see cref="T:Renci.SshNet.Messages.Connection.ChannelFailureMessage" /> message received
		/// </summary>
		// Token: 0x1400000A RID: 10
		// (add) Token: 0x060000E3 RID: 227
		// (remove) Token: 0x060000E4 RID: 228
		event EventHandler<MessageEventArgs<ChannelFailureMessage>> ChannelFailureReceived;

		/// <summary>
		/// Occurs when <see cref="T:Renci.SshNet.Messages.Connection.ChannelOpenConfirmationMessage" /> message received
		/// </summary>
		// Token: 0x1400000B RID: 11
		// (add) Token: 0x060000E5 RID: 229
		// (remove) Token: 0x060000E6 RID: 230
		event EventHandler<MessageEventArgs<ChannelOpenConfirmationMessage>> ChannelOpenConfirmationReceived;

		/// <summary>
		/// Occurs when <see cref="T:Renci.SshNet.Messages.Connection.ChannelOpenFailureMessage" /> message received
		/// </summary>
		// Token: 0x1400000C RID: 12
		// (add) Token: 0x060000E7 RID: 231
		// (remove) Token: 0x060000E8 RID: 232
		event EventHandler<MessageEventArgs<ChannelOpenFailureMessage>> ChannelOpenFailureReceived;

		/// <summary>
		/// Occurs when <see cref="T:Renci.SshNet.Messages.Connection.ChannelOpenMessage" /> message received
		/// </summary>
		// Token: 0x1400000D RID: 13
		// (add) Token: 0x060000E9 RID: 233
		// (remove) Token: 0x060000EA RID: 234
		event EventHandler<MessageEventArgs<ChannelOpenMessage>> ChannelOpenReceived;

		/// <summary>
		/// Occurs when <see cref="T:Renci.SshNet.Messages.Connection.ChannelRequestMessage" /> message received
		/// </summary>
		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060000EB RID: 235
		// (remove) Token: 0x060000EC RID: 236
		event EventHandler<MessageEventArgs<ChannelRequestMessage>> ChannelRequestReceived;

		/// <summary>
		/// Occurs when <see cref="T:Renci.SshNet.Messages.Connection.ChannelSuccessMessage" /> message received
		/// </summary>
		// Token: 0x1400000F RID: 15
		// (add) Token: 0x060000ED RID: 237
		// (remove) Token: 0x060000EE RID: 238
		event EventHandler<MessageEventArgs<ChannelSuccessMessage>> ChannelSuccessReceived;

		/// <summary>
		/// Occurs when <see cref="T:Renci.SshNet.Messages.Connection.ChannelWindowAdjustMessage" /> message received
		/// </summary>
		// Token: 0x14000010 RID: 16
		// (add) Token: 0x060000EF RID: 239
		// (remove) Token: 0x060000F0 RID: 240
		event EventHandler<MessageEventArgs<ChannelWindowAdjustMessage>> ChannelWindowAdjustReceived;

		/// <summary>
		/// Occurs when session has been disconnected from the server.
		/// </summary>
		// Token: 0x14000011 RID: 17
		// (add) Token: 0x060000F1 RID: 241
		// (remove) Token: 0x060000F2 RID: 242
		event EventHandler<EventArgs> Disconnected;

		/// <summary>
		/// Occurs when an error occurred.
		/// </summary>
		// Token: 0x14000012 RID: 18
		// (add) Token: 0x060000F3 RID: 243
		// (remove) Token: 0x060000F4 RID: 244
		event EventHandler<ExceptionEventArgs> ErrorOccured;

		/// <summary>
		/// Occurs when host key received.
		/// </summary>
		// Token: 0x14000013 RID: 19
		// (add) Token: 0x060000F5 RID: 245
		// (remove) Token: 0x060000F6 RID: 246
		event EventHandler<HostKeyEventArgs> HostKeyReceived;

		/// <summary>
		/// Occurs when <see cref="T:Renci.SshNet.Messages.Connection.RequestSuccessMessage" /> message received
		/// </summary>
		// Token: 0x14000014 RID: 20
		// (add) Token: 0x060000F7 RID: 247
		// (remove) Token: 0x060000F8 RID: 248
		event EventHandler<MessageEventArgs<RequestSuccessMessage>> RequestSuccessReceived;

		/// <summary>
		/// Occurs when <see cref="T:Renci.SshNet.Messages.Connection.RequestFailureMessage" /> message received
		/// </summary>
		// Token: 0x14000015 RID: 21
		// (add) Token: 0x060000F9 RID: 249
		// (remove) Token: 0x060000FA RID: 250
		event EventHandler<MessageEventArgs<RequestFailureMessage>> RequestFailureReceived;

		/// <summary>
		/// Occurs when <see cref="T:Renci.SshNet.Messages.Authentication.BannerMessage" /> message is received from the server.
		/// </summary>
		// Token: 0x14000016 RID: 22
		// (add) Token: 0x060000FB RID: 251
		// (remove) Token: 0x060000FC RID: 252
		event EventHandler<MessageEventArgs<BannerMessage>> UserAuthenticationBannerReceived;
	}
}
