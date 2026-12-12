using System;

namespace Renci.SshNet.Messages.Connection
{
	/// <summary>
	/// List channel open failure reasons defined by the protocol.
	/// </summary>
	// Token: 0x020000A2 RID: 162
	internal enum ChannelOpenFailureReasons : uint
	{
		/// <summary>
		/// SSH_OPEN_ADMINISTRATIVELY_PROHIBITED
		/// </summary>
		// Token: 0x0400030F RID: 783
		AdministativelyProhibited = 1U,
		/// <summary>
		/// SSH_OPEN_CONNECT_FAILED
		/// </summary>
		// Token: 0x04000310 RID: 784
		ConnectFailed,
		/// <summary>
		/// SSH_OPEN_UNKNOWN_CHANNEL_TYPE
		/// </summary>
		// Token: 0x04000311 RID: 785
		UnknownChannelType,
		/// <summary>
		/// SSH_OPEN_RESOURCE_SHORTAGE
		/// </summary>
		// Token: 0x04000312 RID: 786
		ResourceShortage
	}
}
