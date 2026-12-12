using System;
using System.Net;
using Microsoft.Web.Services3.Addressing;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000C8 RID: 200
	public sealed class SoapTcpActiveInputChannel : SoapTcpInputChannel
	{
		// Token: 0x0600064C RID: 1612 RVA: 0x0001A89B File Offset: 0x0001989B
		internal SoapTcpActiveInputChannel(EndpointReference endpoint, IPEndPoint localEP, SoapTcpTransport transport)
			: base(endpoint, transport)
		{
			this._localEP = localEP;
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x0001A8AC File Offset: 0x000198AC
		internal IPEndPoint LocalEP
		{
			get
			{
				return this._localEP;
			}
		}

		// Token: 0x04000515 RID: 1301
		private IPEndPoint _localEP;
	}
}
