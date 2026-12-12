using System;
using Microsoft.Web.Services3.Addressing;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000CA RID: 202
	public sealed class SoapTcpOutputChannel : SoapOutputChannel
	{
		// Token: 0x0600064F RID: 1615 RVA: 0x0001A8BE File Offset: 0x000198BE
		internal SoapTcpOutputChannel(EndpointReference endpoint, SoapTcpTransport transport)
			: base(endpoint)
		{
			this._transport = transport;
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0001A8CE File Offset: 0x000198CE
		public override void Send(SoapEnvelope message)
		{
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			this._transport.Send(message, this.RemoteEndpoint);
		}

		// Token: 0x04000516 RID: 1302
		private SoapTcpTransport _transport;
	}
}
