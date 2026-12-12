using System;

namespace Renci.SshNet.Channels
{
	/// <summary>
	/// Lists channel types as defined by the protocol.
	/// </summary>
	// Token: 0x02000111 RID: 273
	internal enum ChannelTypes
	{
		/// <summary>
		/// session
		/// </summary>
		// Token: 0x04000478 RID: 1144
		Session,
		/// <summary>
		/// x11
		/// </summary>
		// Token: 0x04000479 RID: 1145
		X11,
		/// <summary>
		/// forwarded-tcpip
		/// </summary>
		// Token: 0x0400047A RID: 1146
		ForwardedTcpip,
		/// <summary>
		/// direct-tcpip
		/// </summary>
		// Token: 0x0400047B RID: 1147
		DirectTcpip
	}
}
