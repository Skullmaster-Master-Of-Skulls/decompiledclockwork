using System;
using Renci.SshNet.Common;

namespace Renci.SshNet.Channels
{
	/// <summary>
	/// Represents SSH channel.
	/// </summary>
	// Token: 0x02000109 RID: 265
	internal interface IChannel : IDisposable
	{
		/// <summary>
		/// Occurs when <see cref="T:Renci.SshNet.Messages.Connection.ChannelDataMessage" /> is received.
		/// </summary>
		// Token: 0x1400004A RID: 74
		// (add) Token: 0x06000B43 RID: 2883
		// (remove) Token: 0x06000B44 RID: 2884
		event EventHandler<ChannelDataEventArgs> DataReceived;

		/// <summary>
		/// Occurs when an exception is thrown when processing channel messages.
		/// </summary>
		// Token: 0x1400004B RID: 75
		// (add) Token: 0x06000B45 RID: 2885
		// (remove) Token: 0x06000B46 RID: 2886
		event EventHandler<ExceptionEventArgs> Exception;

		/// <summary>
		/// Occurs when <see cref="T:Renci.SshNet.Messages.Connection.ChannelExtendedDataMessage" /> is received.
		/// </summary>
		// Token: 0x1400004C RID: 76
		// (add) Token: 0x06000B47 RID: 2887
		// (remove) Token: 0x06000B48 RID: 2888
		event EventHandler<ChannelExtendedDataEventArgs> ExtendedDataReceived;

		/// <summary>
		/// Occurs when <see cref="T:Renci.SshNet.Messages.Connection.ChannelRequestMessage" /> is received.
		/// </summary>
		// Token: 0x1400004D RID: 77
		// (add) Token: 0x06000B49 RID: 2889
		// (remove) Token: 0x06000B4A RID: 2890
		event EventHandler<ChannelRequestEventArgs> RequestReceived;

		/// <summary>
		/// Occurs when <see cref="T:Renci.SshNet.Messages.Connection.ChannelCloseMessage" /> is received.
		/// </summary>
		// Token: 0x1400004E RID: 78
		// (add) Token: 0x06000B4B RID: 2891
		// (remove) Token: 0x06000B4C RID: 2892
		event EventHandler<ChannelEventArgs> Closed;

		/// <summary>
		/// Gets the local channel number.
		/// </summary>
		/// <value>
		/// The local channel number.
		/// </value>
		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000B4D RID: 2893
		uint LocalChannelNumber { get; }

		/// <summary>
		/// Gets the maximum size of a packet.
		/// </summary>
		/// <value>
		/// The maximum size of a packet.
		/// </value>
		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000B4E RID: 2894
		uint LocalPacketSize { get; }

		/// <summary>
		/// Gets the maximum size of a data packet that can be sent using the channel.
		/// </summary>
		/// <value>
		/// The maximum size of data that can be sent using a <see cref="T:Renci.SshNet.Messages.Connection.ChannelDataMessage" />
		/// on the current channel.
		/// </value>
		/// <exception cref="T:System.InvalidOperationException">The channel has not been opened, or the open has not yet been confirmed.</exception>
		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000B4F RID: 2895
		uint RemotePacketSize { get; }

		/// <summary>
		/// Closes the channel.
		/// </summary>
		// Token: 0x06000B50 RID: 2896
		void Close();

		/// <summary>
		/// Gets a value indicating whether this channel is open.
		/// </summary>
		/// <value>
		/// <c>true</c> if this channel is open; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000B51 RID: 2897
		bool IsOpen { get; }

		/// <summary>
		/// Sends a SSH_MSG_CHANNEL_DATA message with the specified payload.
		/// </summary>
		/// <param name="data">The payload to send.</param>
		// Token: 0x06000B52 RID: 2898
		void SendData(byte[] data);

		/// <summary>
		/// Sends a SSH_MSG_CHANNEL_DATA message with the specified payload.
		/// </summary>
		/// <param name="data">An array of <see cref="T:System.Byte" /> containing the payload to send.</param>
		/// <param name="offset">The zero-based offset in <paramref name="data" /> at which to begin taking data from.</param>
		/// <param name="size">The number of bytes of <paramref name="data" /> to send.</param>
		/// <remarks>
		/// <para>
		/// When the size of the data to send exceeds the maximum packet size or the remote window
		/// size does not allow the full data to be sent, then this method will send the data in
		/// multiple chunks and will wait for the remote window size to be adjusted when it's zero.
		/// </para>
		/// <para>
		/// This is done to support SSH servers will a small window size that do not agressively
		/// increase their window size. We need to take into account that there may be SSH servers
		/// that only increase their window size when it has reached zero.
		/// </para>
		/// </remarks>
		// Token: 0x06000B53 RID: 2899
		void SendData(byte[] data, int offset, int size);

		/// <summary>
		/// Sends a SSH_MSG_CHANNEL_EOF message to the remote server.
		/// </summary>
		/// <exception cref="T:System.InvalidOperationException">The channel is closed.</exception>
		// Token: 0x06000B54 RID: 2900
		void SendEof();
	}
}
