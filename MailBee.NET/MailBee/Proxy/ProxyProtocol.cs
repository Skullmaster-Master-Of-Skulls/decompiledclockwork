using System;

namespace MailBee.Proxy
{
	/// <summary>
	/// Defines the available modes of establishing connection with a mail server via a proxy server.
	/// </summary>
	// Token: 0x02000506 RID: 1286
	public enum ProxyProtocol
	{
		/// <summary>
		/// Do not use a proxy server and connect directly to a mail server.
		/// </summary>
		// Token: 0x04001D86 RID: 7558
		NoProxy,
		/// <summary>
		/// Connect through a SOCK4 proxy server.
		/// </summary>
		// Token: 0x04001D87 RID: 7559
		Socks4,
		/// <summary>
		/// Connect through a SOCK5 proxy server.
		/// </summary>
		// Token: 0x04001D88 RID: 7560
		Socks5,
		/// <summary>
		/// Connect through an HTTP proxy server.
		/// </summary>
		// Token: 0x04001D89 RID: 7561
		Http
	}
}
