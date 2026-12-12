using System;

namespace Renci.SshNet.Messages.Connection
{
	/// <summary>
	/// Represents SSH_MSG_REQUEST_FAILURE message.
	/// </summary>
	// Token: 0x020000BD RID: 189
	[Message("SSH_MSG_REQUEST_FAILURE", 82)]
	public class RequestFailureMessage : Message
	{
		/// <summary>
		/// Called when type specific data need to be loaded.
		/// </summary>
		// Token: 0x060008A5 RID: 2213 RVA: 0x0000262A File Offset: 0x0000082A
		protected override void LoadData()
		{
		}

		/// <summary>
		/// Called when type specific data need to be saved.
		/// </summary>
		// Token: 0x060008A6 RID: 2214 RVA: 0x0000262A File Offset: 0x0000082A
		protected override void SaveData()
		{
		}
	}
}
