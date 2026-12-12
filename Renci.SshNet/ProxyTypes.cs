using System;

namespace Renci.SshNet
{
	/// <summary>
	/// Specifies the type of proxy client will use to connect to server.
	/// </summary>
	// Token: 0x02000022 RID: 34
	public enum ProxyTypes
	{
		/// <summary>No proxy server.</summary>
		// Token: 0x04000074 RID: 116
		None,
		/// <summary>A SOCKS4 proxy server.</summary>
		// Token: 0x04000075 RID: 117
		Socks4,
		/// <summary>A SOCKS5 proxy server.</summary>
		// Token: 0x04000076 RID: 118
		Socks5,
		/// <summary>A HTTP proxy server.</summary>
		// Token: 0x04000077 RID: 119
		Http
	}
}
