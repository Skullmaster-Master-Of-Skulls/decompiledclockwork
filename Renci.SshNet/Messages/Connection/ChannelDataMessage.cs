using System;

namespace Renci.SshNet.Messages.Connection
{
	/// <summary>
	/// Represents SSH_MSG_CHANNEL_DATA message.
	/// </summary>
	// Token: 0x0200009B RID: 155
	[Message("SSH_MSG_CHANNEL_DATA", 94)]
	public class ChannelDataMessage : ChannelMessage
	{
		/// <summary>
		/// Gets or sets message data.
		/// </summary>
		/// <value>
		/// The data.
		/// </value>
		/// <remarks>
		/// The actual data to read or write depends on the <see cref="P:Renci.SshNet.Messages.Connection.ChannelDataMessage.Offset" /> and <see cref="P:Renci.SshNet.Messages.Connection.ChannelDataMessage.Size" />.
		/// </remarks>
		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x0001DC3D File Offset: 0x0001BE3D
		// (set) Token: 0x06000793 RID: 1939 RVA: 0x0001DC45 File Offset: 0x0001BE45
		public byte[] Data { get; private set; }

		/// <summary>
		/// Gets the zero-based offset in <see cref="P:Renci.SshNet.Messages.Connection.ChannelDataMessage.Data" /> at which the data begins.
		/// </summary>
		/// <value>
		/// The zero-based offset in <see cref="P:Renci.SshNet.Messages.Connection.ChannelDataMessage.Data" /> at which the data begins.
		/// </value>
		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x0001DC4E File Offset: 0x0001BE4E
		// (set) Token: 0x06000795 RID: 1941 RVA: 0x0001DC56 File Offset: 0x0001BE56
		public int Offset { get; set; }

		/// <summary>
		/// Gets the number of bytes of <see cref="P:Renci.SshNet.Messages.Connection.ChannelDataMessage.Data" /> to read or write.
		/// </summary>
		/// <value>
		/// The number of bytes of <see cref="P:Renci.SshNet.Messages.Connection.ChannelDataMessage.Data" /> to read or write.
		/// </value>
		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x0001DC5F File Offset: 0x0001BE5F
		// (set) Token: 0x06000797 RID: 1943 RVA: 0x0001DC67 File Offset: 0x0001BE67
		public int Size { get; set; }

		/// <summary>
		/// Gets the size of the message in bytes.
		/// </summary>
		/// <value>
		/// The size of the messages in bytes.
		/// </value>
		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000798 RID: 1944 RVA: 0x0001DC70 File Offset: 0x0001BE70
		protected override int BufferCapacity
		{
			get
			{
				return base.BufferCapacity + 4 + this.Size;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Messages.Connection.ChannelDataMessage" /> class.
		/// </summary>
		// Token: 0x06000799 RID: 1945 RVA: 0x0001DC2C File Offset: 0x0001BE2C
		public ChannelDataMessage()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Messages.Connection.ChannelDataMessage" /> class.
		/// </summary>
		/// <param name="localChannelNumber">The local channel number.</param>
		/// <param name="data">Message data.</param>
		// Token: 0x0600079A RID: 1946 RVA: 0x0001DC81 File Offset: 0x0001BE81
		public ChannelDataMessage(uint localChannelNumber, byte[] data)
			: base(localChannelNumber)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			this.Data = data;
			this.Offset = 0;
			this.Size = data.Length;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Messages.Connection.ChannelDataMessage" /> class.
		/// </summary>
		/// <param name="localChannelNumber">The local channel number.</param>
		/// <param name="data">The message data.</param>
		/// <param name="offset">The zero-based byte offset in <paramref name="data" /> at which to begin reading or writing data from.</param>
		/// <param name="size">The number of bytes of <paramref name="data" /> to read or write.</param>
		// Token: 0x0600079B RID: 1947 RVA: 0x0001DCAF File Offset: 0x0001BEAF
		public ChannelDataMessage(uint localChannelNumber, byte[] data, int offset, int size)
			: base(localChannelNumber)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			this.Data = data;
			this.Offset = offset;
			this.Size = size;
		}

		/// <summary>
		/// Loads the data.
		/// </summary>
		// Token: 0x0600079C RID: 1948 RVA: 0x0001DCDC File Offset: 0x0001BEDC
		protected override void LoadData()
		{
			base.LoadData();
			this.Data = base.ReadBinary();
			this.Offset = 0;
			this.Size = this.Data.Length;
		}

		/// <summary>
		/// Saves the data.
		/// </summary>
		// Token: 0x0600079D RID: 1949 RVA: 0x0001DD05 File Offset: 0x0001BF05
		protected override void SaveData()
		{
			base.SaveData();
			base.WriteBinary(this.Data, this.Offset, this.Size);
		}

		// Token: 0x040002FD RID: 765
		internal const byte MessageNumber = 94;
	}
}
