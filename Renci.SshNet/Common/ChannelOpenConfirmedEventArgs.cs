using System;

namespace Renci.SshNet.Common
{
	/// <summary>
	/// Provides data for <see cref="E:Renci.SshNet.Channels.ClientChannel.OpenConfirmed" /> event.
	/// </summary>
	// Token: 0x020000EF RID: 239
	internal class ChannelOpenConfirmedEventArgs : ChannelEventArgs
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.ChannelOpenConfirmedEventArgs" /> class.
		/// </summary>
		/// <param name="remoteChannelNumber">The remote channel number.</param>
		/// <param name="initialWindowSize">The initial window size.</param>
		/// <param name="maximumPacketSize">The maximum packet size.</param>
		// Token: 0x06000A7C RID: 2684 RVA: 0x000240D2 File Offset: 0x000222D2
		public ChannelOpenConfirmedEventArgs(uint remoteChannelNumber, uint initialWindowSize, uint maximumPacketSize)
			: base(remoteChannelNumber)
		{
			this.InitialWindowSize = initialWindowSize;
			this.MaximumPacketSize = maximumPacketSize;
		}

		/// <summary>
		/// Gets the initial size of the window.
		/// </summary>
		/// <value>
		/// The initial size of the window.
		/// </value>
		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x000240E9 File Offset: 0x000222E9
		// (set) Token: 0x06000A7E RID: 2686 RVA: 0x000240F1 File Offset: 0x000222F1
		public uint InitialWindowSize { get; private set; }

		/// <summary>
		/// Gets the maximum size of the packet.
		/// </summary>
		/// <value>
		/// The maximum size of the packet.
		/// </value>
		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000A7F RID: 2687 RVA: 0x000240FA File Offset: 0x000222FA
		// (set) Token: 0x06000A80 RID: 2688 RVA: 0x00024102 File Offset: 0x00022302
		public uint MaximumPacketSize { get; private set; }
	}
}
