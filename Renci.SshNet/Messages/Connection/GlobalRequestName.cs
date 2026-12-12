using System;

namespace Renci.SshNet.Messages.Connection
{
	/// <summary>
	/// Specifies supported request names.
	/// </summary>
	// Token: 0x020000BC RID: 188
	public enum GlobalRequestName
	{
		/// <summary>
		/// tcpip-forward
		/// </summary>
		// Token: 0x0400035B RID: 859
		TcpIpForward,
		/// <summary>
		/// cancel-tcpip-forward
		/// </summary>
		// Token: 0x0400035C RID: 860
		CancelTcpIpForward
	}
}
