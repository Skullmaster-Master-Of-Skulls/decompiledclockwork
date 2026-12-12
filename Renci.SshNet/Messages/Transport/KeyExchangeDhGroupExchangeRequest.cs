using System;

namespace Renci.SshNet.Messages.Transport
{
	/// <summary>
	/// Represents SSH_MSG_KEX_DH_GEX_REQUEST message.
	/// </summary>
	// Token: 0x020000D6 RID: 214
	[Message("SSH_MSG_KEX_DH_GEX_REQUEST", 34)]
	internal class KeyExchangeDhGroupExchangeRequest : Message, IKeyExchangedAllowed
	{
		/// <summary>
		/// Gets or sets the minimal size in bits of an acceptable group.
		/// </summary>
		/// <value>
		/// The minimum.
		/// </value>
		// Token: 0x17000261 RID: 609
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x0001FD5E File Offset: 0x0001DF5E
		// (set) Token: 0x0600094F RID: 2383 RVA: 0x0001FD66 File Offset: 0x0001DF66
		public uint Minimum { get; private set; }

		/// <summary>
		/// Gets or sets the preferred size in bits of the group the server will send.
		/// </summary>
		/// <value>
		/// The preferred.
		/// </value>
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x0001FD6F File Offset: 0x0001DF6F
		// (set) Token: 0x06000951 RID: 2385 RVA: 0x0001FD77 File Offset: 0x0001DF77
		public uint Preferred { get; private set; }

		/// <summary>
		/// Gets or sets the maximal size in bits of an acceptable group.
		/// </summary>
		/// <value>
		/// The maximum.
		/// </value>
		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000952 RID: 2386 RVA: 0x0001FD80 File Offset: 0x0001DF80
		// (set) Token: 0x06000953 RID: 2387 RVA: 0x0001FD88 File Offset: 0x0001DF88
		public uint Maximum { get; private set; }

		/// <summary>
		/// Gets the size of the message in bytes.
		/// </summary>
		/// <value>
		/// The size of the messages in bytes.
		/// </value>
		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x0001FD91 File Offset: 0x0001DF91
		protected override int BufferCapacity
		{
			get
			{
				return base.BufferCapacity + 4 + 4 + 4;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Messages.Transport.KeyExchangeDhGroupExchangeRequest" /> class.
		/// </summary>
		/// <param name="minimum">The minimum.</param>
		/// <param name="preferred">The preferred.</param>
		/// <param name="maximum">The maximum.</param>
		// Token: 0x06000955 RID: 2389 RVA: 0x0001FD9F File Offset: 0x0001DF9F
		public KeyExchangeDhGroupExchangeRequest(uint minimum, uint preferred, uint maximum)
		{
			this.Minimum = minimum;
			this.Preferred = preferred;
			this.Maximum = maximum;
		}

		/// <summary>
		/// Called when type specific data need to be loaded.
		/// </summary>
		// Token: 0x06000956 RID: 2390 RVA: 0x0001FDBC File Offset: 0x0001DFBC
		protected override void LoadData()
		{
			this.Minimum = base.ReadUInt32();
			this.Preferred = base.ReadUInt32();
			this.Maximum = base.ReadUInt32();
		}

		/// <summary>
		/// Called when type specific data need to be saved.
		/// </summary>
		// Token: 0x06000957 RID: 2391 RVA: 0x0001FDE2 File Offset: 0x0001DFE2
		protected override void SaveData()
		{
			base.Write(this.Minimum);
			base.Write(this.Preferred);
			base.Write(this.Maximum);
		}

		// Token: 0x040003A2 RID: 930
		internal const byte MessageNumber = 34;
	}
}
