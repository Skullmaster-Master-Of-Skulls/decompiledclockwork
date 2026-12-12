using System;
using Microsoft.Web.Services3.Addressing;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000C7 RID: 199
	public abstract class SoapTcpInputChannel : SoapInputChannel
	{
		// Token: 0x0600064A RID: 1610 RVA: 0x0001A877 File Offset: 0x00019877
		protected SoapTcpInputChannel(EndpointReference endpoint, SoapTcpTransport transport)
			: base(endpoint)
		{
			this._transport = transport;
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0001A887 File Offset: 0x00019887
		public override void Close()
		{
			base.Close();
			this._transport.CloseInputChannel(this);
		}

		// Token: 0x04000514 RID: 1300
		private SoapTcpTransport _transport;
	}
}
