using System;

namespace Renci.SshNet.Messages.Connection
{
	/// <summary>
	/// Represents "keepalive@openssh.com" type channel request information
	/// </summary>
	// Token: 0x020000B0 RID: 176
	public class KeepAliveRequestInfo : RequestInfo
	{
		/// <summary>
		/// Gets the name of the request.
		/// </summary>
		/// <value>
		/// The name of the request.
		/// </value>
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x0001E9D1 File Offset: 0x0001CBD1
		public override string RequestName
		{
			get
			{
				return "keepalive@openssh.com";
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Messages.Connection.EndOfWriteRequestInfo" /> class.
		/// </summary>
		// Token: 0x06000841 RID: 2113 RVA: 0x0001E69A File Offset: 0x0001C89A
		public KeepAliveRequestInfo()
		{
			base.WantReply = false;
		}

		/// <summary>
		/// Channel request name
		/// </summary>
		// Token: 0x0400033B RID: 827
		public const string Name = "keepalive@openssh.com";
	}
}
