using System;
using Renci.SshNet.Messages.Connection;

namespace Renci.SshNet.Channels
{
	// Token: 0x02000113 RID: 275
	internal abstract class ServerChannel : Channel
	{
		/// <summary>
		/// Initializes a new <see cref="T:Renci.SshNet.Channels.ServerChannel" /> instance.
		/// </summary>
		/// <param name="session">The session.</param>
		/// <param name="localChannelNumber">The local channel number.</param>
		/// <param name="localWindowSize">Size of the window.</param>
		/// <param name="localPacketSize">Size of the packet.</param>
		/// <param name="remoteChannelNumber">The remote channel number.</param>
		/// <param name="remoteWindowSize">The window size of the remote party.</param>
		/// <param name="remotePacketSize">The maximum size of a data packet that we can send to the remote party.</param>
		// Token: 0x06000BF7 RID: 3063 RVA: 0x000270D3 File Offset: 0x000252D3
		protected ServerChannel(ISession session, uint localChannelNumber, uint localWindowSize, uint localPacketSize, uint remoteChannelNumber, uint remoteWindowSize, uint remotePacketSize)
			: base(session, localChannelNumber, localWindowSize, localPacketSize)
		{
			base.InitializeRemoteInfo(remoteChannelNumber, remoteWindowSize, remotePacketSize);
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x000270EC File Offset: 0x000252EC
		protected void SendMessage(ChannelOpenConfirmationMessage message)
		{
			base.Session.SendMessage(message);
			base.IsOpen = true;
		}
	}
}
