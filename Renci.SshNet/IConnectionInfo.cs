using System;
using System.Collections.Generic;
using System.Text;
using Renci.SshNet.Common;
using Renci.SshNet.Messages.Connection;

namespace Renci.SshNet
{
	/// <summary>
	/// Represents remote connection information.
	/// </summary>
	// Token: 0x02000011 RID: 17
	internal interface IConnectionInfo
	{
		/// <summary>
		/// Gets the supported channel requests for this connection.
		/// </summary>
		/// <value>
		/// The supported channel requests for this connection.
		/// </value>
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000BE RID: 190
		IDictionary<string, RequestInfo> ChannelRequests { get; }

		/// <summary>
		/// Gets the character encoding.
		/// </summary>
		/// <value>
		/// The character encoding.
		/// </value>
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000BF RID: 191
		Encoding Encoding { get; }

		/// <summary>
		/// Gets the number of retry attempts when session channel creation failed.
		/// </summary>
		/// <value>
		/// The number of retry attempts when session channel creation failed.
		/// </value>
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000C0 RID: 192
		int RetryAttempts { get; }

		/// <summary>
		/// Gets or sets connection timeout.
		/// </summary>
		/// <value>
		/// The connection timeout. The default value is 30 seconds.
		/// </value>
		/// <example>
		///   <code source="..\..\src\Renci.SshNet.Tests\Classes\SshClientTest.cs" region="Example SshClient Connect Timeout" language="C#" title="Specify connection timeout" />
		/// </example>
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000C1 RID: 193
		TimeSpan Timeout { get; }

		/// <summary>
		/// Occurs when authentication banner is sent by the server.
		/// </summary>
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060000C2 RID: 194
		// (remove) Token: 0x060000C3 RID: 195
		event EventHandler<AuthenticationBannerEventArgs> AuthenticationBanner;
	}
}
