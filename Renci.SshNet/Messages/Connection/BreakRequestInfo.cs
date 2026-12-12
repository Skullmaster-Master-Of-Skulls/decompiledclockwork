using System;

namespace Renci.SshNet.Messages.Connection
{
	/// <summary>
	/// Represents "break" type channel request information
	/// </summary>
	// Token: 0x020000A9 RID: 169
	internal class BreakRequestInfo : RequestInfo
	{
		/// <summary>
		/// Gets the name of the request.
		/// </summary>
		/// <value>
		/// The name of the request.
		/// </value>
		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x0001E55C File Offset: 0x0001C75C
		public override string RequestName
		{
			get
			{
				return "break";
			}
		}

		/// <summary>
		/// Gets break length in milliseconds.
		/// </summary>
		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000807 RID: 2055 RVA: 0x0001E563 File Offset: 0x0001C763
		// (set) Token: 0x06000808 RID: 2056 RVA: 0x0001E56B File Offset: 0x0001C76B
		public uint BreakLength { get; private set; }

		/// <summary>
		/// Gets the size of the message in bytes.
		/// </summary>
		/// <value>
		/// The size of the messages in bytes.
		/// </value>
		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x0001E574 File Offset: 0x0001C774
		protected override int BufferCapacity
		{
			get
			{
				return base.BufferCapacity + 4;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Messages.Connection.ExecRequestInfo" /> class.
		/// </summary>
		// Token: 0x0600080A RID: 2058 RVA: 0x0001E57E File Offset: 0x0001C77E
		public BreakRequestInfo()
		{
			base.WantReply = true;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Messages.Connection.ExecRequestInfo" /> class.
		/// </summary>
		/// <param name="breakLength">Length of the break.</param>
		// Token: 0x0600080B RID: 2059 RVA: 0x0001E58D File Offset: 0x0001C78D
		public BreakRequestInfo(uint breakLength)
			: this()
		{
			this.BreakLength = breakLength;
		}

		/// <summary>
		/// Called when type specific data need to be loaded.
		/// </summary>
		// Token: 0x0600080C RID: 2060 RVA: 0x0001E59C File Offset: 0x0001C79C
		protected override void LoadData()
		{
			base.LoadData();
			this.BreakLength = base.ReadUInt32();
		}

		/// <summary>
		/// Called when type specific data need to be saved.
		/// </summary>
		// Token: 0x0600080D RID: 2061 RVA: 0x0001E5B0 File Offset: 0x0001C7B0
		protected override void SaveData()
		{
			base.SaveData();
			base.Write(this.BreakLength);
		}

		/// <summary>
		/// Channel request name
		/// </summary>
		// Token: 0x04000328 RID: 808
		public const string Name = "break";
	}
}
