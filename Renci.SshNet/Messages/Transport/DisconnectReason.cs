using System;

namespace Renci.SshNet.Messages.Transport
{
	/// <summary>
	/// Provides list of disconnect reason as specified by the protocol.
	/// </summary>
	// Token: 0x020000D1 RID: 209
	public enum DisconnectReason
	{
		/// <summary>
		/// Disconnect reason is not provided.
		/// </summary>
		// Token: 0x04000388 RID: 904
		None,
		/// <summary>
		/// SSH_DISCONNECT_HOST_NOT_ALLOWED_TO_CONNECT
		/// </summary>
		// Token: 0x04000389 RID: 905
		HostNotAllowedToConnect,
		/// <summary>
		/// SSH_DISCONNECT_PROTOCOL_ERROR
		/// </summary>
		// Token: 0x0400038A RID: 906
		ProtocolError,
		/// <summary>
		/// SSH_DISCONNECT_KEY_EXCHANGE_FAILED
		/// </summary>
		// Token: 0x0400038B RID: 907
		KeyExchangeFailed,
		/// <summary>
		/// SSH_DISCONNECT_RESERVED
		/// </summary>
		// Token: 0x0400038C RID: 908
		Reserved,
		/// <summary>
		/// SSH_DISCONNECT_MAC_ERROR
		/// </summary>
		// Token: 0x0400038D RID: 909
		MacError,
		/// <summary>
		/// SSH_DISCONNECT_COMPRESSION_ERROR
		/// </summary>
		// Token: 0x0400038E RID: 910
		CompressionError,
		/// <summary>
		/// SSH_DISCONNECT_SERVICE_NOT_AVAILABLE
		/// </summary>
		// Token: 0x0400038F RID: 911
		ServiceNotAvailable,
		/// <summary>
		/// SSH_DISCONNECT_PROTOCOL_VERSION_NOT_SUPPORTED
		/// </summary>
		// Token: 0x04000390 RID: 912
		ProtocolVersionNotSupported,
		/// <summary>
		/// SSH_DISCONNECT_HOST_KEY_NOT_VERIFIABLE
		/// </summary>
		// Token: 0x04000391 RID: 913
		HostKeyNotVerifiable,
		/// <summary>
		/// SSH_DISCONNECT_CONNECTION_LOST
		/// </summary>
		// Token: 0x04000392 RID: 914
		ConnectionLost,
		/// <summary>
		/// SSH_DISCONNECT_BY_APPLICATION
		/// </summary>
		// Token: 0x04000393 RID: 915
		ByApplication,
		/// <summary>
		/// SSH_DISCONNECT_TOO_MANY_CONNECTIONS
		/// </summary>
		// Token: 0x04000394 RID: 916
		TooManyConnections,
		/// <summary>
		/// SSH_DISCONNECT_AUTH_CANCELLED_BY_USER
		/// </summary>
		// Token: 0x04000395 RID: 917
		AuthenticationCanceledByUser,
		/// <summary>
		/// SSH_DISCONNECT_NO_MORE_AUTH_METHODS_AVAILABLE
		/// </summary>
		// Token: 0x04000396 RID: 918
		NoMoreAuthenticationMethodsAvailable,
		/// <summary>
		/// SSH_DISCONNECT_ILLEGAL_USER_NAME
		/// </summary>
		// Token: 0x04000397 RID: 919
		IllegalUserName
	}
}
