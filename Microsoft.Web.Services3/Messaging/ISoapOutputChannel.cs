using System;
using Microsoft.Web.Services3.Addressing;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x02000098 RID: 152
	public interface ISoapOutputChannel : ISoapChannel
	{
		// Token: 0x060004D3 RID: 1235
		IAsyncResult BeginSend(SoapEnvelope message, AsyncCallback callback, object state);

		// Token: 0x060004D4 RID: 1236
		void EndSend(IAsyncResult result);

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060004D5 RID: 1237
		EndpointReference RemoteEndpoint { get; }

		// Token: 0x060004D6 RID: 1238
		void Send(SoapEnvelope message);
	}
}
