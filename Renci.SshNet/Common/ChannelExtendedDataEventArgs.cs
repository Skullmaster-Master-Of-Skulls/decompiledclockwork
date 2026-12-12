using System;

namespace Renci.SshNet.Common
{
	/// <summary>
	/// Provides data for <see cref="E:Renci.SshNet.Channels.Channel.ExtendedDataReceived" /> events.
	/// </summary>
	// Token: 0x020000EE RID: 238
	internal class ChannelExtendedDataEventArgs : ChannelDataEventArgs
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Common.ChannelExtendedDataEventArgs" /> class.
		/// </summary>
		/// <param name="channelNumber">Channel number.</param>
		/// <param name="data">Channel data.</param>
		/// <param name="dataTypeCode">Channel data type code.</param>
		// Token: 0x06000A79 RID: 2681 RVA: 0x000240B0 File Offset: 0x000222B0
		public ChannelExtendedDataEventArgs(uint channelNumber, byte[] data, uint dataTypeCode)
			: base(channelNumber, data)
		{
			this.DataTypeCode = dataTypeCode;
		}

		/// <summary>
		/// Gets the data type code.
		/// </summary>
		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000A7A RID: 2682 RVA: 0x000240C1 File Offset: 0x000222C1
		// (set) Token: 0x06000A7B RID: 2683 RVA: 0x000240C9 File Offset: 0x000222C9
		public uint DataTypeCode { get; private set; }
	}
}
