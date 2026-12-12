using System;
using Microsoft.Web.Services3.Addressing;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x02000097 RID: 151
	public interface ISoapInputChannel : ISoapChannel
	{
		// Token: 0x060004CF RID: 1231
		IAsyncResult BeginReceive(AsyncCallback callback, object state);

		// Token: 0x060004D0 RID: 1232
		SoapEnvelope EndReceive(IAsyncResult result);

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060004D1 RID: 1233
		EndpointReference LocalEndpoint { get; }

		// Token: 0x060004D2 RID: 1234
		SoapEnvelope Receive();
	}
}
