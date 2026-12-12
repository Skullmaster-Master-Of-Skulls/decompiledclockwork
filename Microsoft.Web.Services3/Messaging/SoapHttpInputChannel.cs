using System;
using Microsoft.Web.Services3.Addressing;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000AE RID: 174
	public sealed class SoapHttpInputChannel : SoapInputChannel
	{
		// Token: 0x0600056E RID: 1390 RVA: 0x00016204 File Offset: 0x00015204
		internal SoapHttpInputChannel(EndpointReference endpoint, SoapHttpTransport transport)
			: base(endpoint)
		{
			this._transport = transport;
		}

		// Token: 0x040004C9 RID: 1225
		private SoapHttpTransport _transport;
	}
}
