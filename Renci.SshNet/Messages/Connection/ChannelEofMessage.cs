using System;

namespace Renci.SshNet.Messages.Connection
{
	/// <summary>
	/// Represents SSH_MSG_CHANNEL_EOF message.
	/// </summary>
	// Token: 0x0200009C RID: 156
	[Message("SSH_MSG_CHANNEL_EOF", 96)]
	public class ChannelEofMessage : ChannelMessage
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Messages.Connection.ChannelEofMessage" /> class.
		/// </summary>
		// Token: 0x0600079E RID: 1950 RVA: 0x0001DC2C File Offset: 0x0001BE2C
		public ChannelEofMessage()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Messages.Connection.ChannelEofMessage" /> class.
		/// </summary>
		/// <param name="localChannelNumber">The local channel number.</param>
		// Token: 0x0600079F RID: 1951 RVA: 0x0001DC34 File Offset: 0x0001BE34
		public ChannelEofMessage(uint localChannelNumber)
			: base(localChannelNumber)
		{
		}
	}
}
