using System;
using Microsoft.Web.Services3.Addressing;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000B0 RID: 176
	public sealed class SoapHttpOutputChannel : SoapOutputChannel
	{
		// Token: 0x06000570 RID: 1392 RVA: 0x0001621C File Offset: 0x0001521C
		internal SoapHttpOutputChannel(EndpointReference endpoint, SoapHttpTransport transport)
			: base(endpoint)
		{
			this._transport = transport;
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0001622C File Offset: 0x0001522C
		public override void Send(SoapEnvelope message)
		{
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			this._transport.Send(message, this.RemoteEndpoint, this._options);
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000572 RID: 1394 RVA: 0x00016254 File Offset: 0x00015254
		public SoapHttpChannelOptions Options
		{
			get
			{
				if (this._options == null)
				{
					this._options = new SoapHttpChannelOptions();
				}
				return this._options;
			}
		}

		// Token: 0x040004CA RID: 1226
		private SoapHttpTransport _transport;

		// Token: 0x040004CB RID: 1227
		private SoapHttpChannelOptions _options;
	}
}
