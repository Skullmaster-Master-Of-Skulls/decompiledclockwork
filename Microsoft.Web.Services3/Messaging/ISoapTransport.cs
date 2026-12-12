using System;
using Microsoft.Web.Services3.Addressing;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x0200009C RID: 156
	public interface ISoapTransport
	{
		// Token: 0x060004DB RID: 1243
		ISoapInputChannel GetInputChannel(EndpointReference endpoint, SoapChannelCapabilities capabilities);

		// Token: 0x060004DC RID: 1244
		ISoapOutputChannel GetOutputChannel(EndpointReference endpoint, SoapChannelCapabilities capabilities);

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060004DD RID: 1245
		string SoapBindingTransportUri { get; }
	}
}
