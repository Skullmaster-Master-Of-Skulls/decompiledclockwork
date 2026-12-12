using System;

namespace Renci.SshNet.Messages.Connection
{
	/// <summary>
	/// Represents SSH_MSG_CHANNEL_SUCCESS message.
	/// </summary>
	// Token: 0x020000B9 RID: 185
	[Message("SSH_MSG_CHANNEL_SUCCESS", 99)]
	public class ChannelSuccessMessage : ChannelMessage
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Messages.Connection.ChannelSuccessMessage" /> class.
		/// </summary>
		// Token: 0x06000890 RID: 2192 RVA: 0x0001DC2C File Offset: 0x0001BE2C
		public ChannelSuccessMessage()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Messages.Connection.ChannelSuccessMessage" /> class.
		/// </summary>
		/// <param name="localChannelNumber">The local channel number.</param>
		// Token: 0x06000891 RID: 2193 RVA: 0x0001DC34 File Offset: 0x0001BE34
		public ChannelSuccessMessage(uint localChannelNumber)
			: base(localChannelNumber)
		{
		}
	}
}
