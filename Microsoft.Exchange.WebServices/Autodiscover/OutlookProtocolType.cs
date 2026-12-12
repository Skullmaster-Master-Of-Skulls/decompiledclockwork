using System;

namespace Microsoft.Exchange.WebServices.Autodiscover
{
	/// <summary>
	/// Defines supported Outlook protocls.
	/// </summary>
	// Token: 0x02000226 RID: 550
	internal enum OutlookProtocolType
	{
		/// <summary>
		/// The Remote Procedure Call (RPC) protocol.
		/// </summary>
		// Token: 0x04000EFD RID: 3837
		Rpc,
		/// <summary>
		/// The Remote Procedure Call (RPC) over HTTP protocol.
		/// </summary>
		// Token: 0x04000EFE RID: 3838
		RpcOverHttp,
		/// <summary>
		/// The Web protocol.
		/// </summary>
		// Token: 0x04000EFF RID: 3839
		Web,
		/// <summary>
		/// The protocol is unknown.
		/// </summary>
		// Token: 0x04000F00 RID: 3840
		Unknown
	}
}
