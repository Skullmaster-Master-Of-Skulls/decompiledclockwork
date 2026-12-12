using System;
using System.Runtime.Remoting.Messaging;
using Microsoft.Web.Services3.Addressing;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000A5 RID: 165
	public abstract class SoapOutputChannel : SoapChannel, ISoapOutputChannel, ISoapChannel
	{
		// Token: 0x06000515 RID: 1301 RVA: 0x000148E4 File Offset: 0x000138E4
		protected SoapOutputChannel(EndpointReference endpoint)
		{
			if (endpoint == null)
			{
				throw new ArgumentNullException("endpoint");
			}
			this._endpoint = (EndpointReference)endpoint.Clone();
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00014911 File Offset: 0x00013911
		public virtual IAsyncResult BeginSend(SoapEnvelope message, AsyncCallback callback, object state)
		{
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			if (this.IsClosed)
			{
				throw new InvalidOperationException(SR.GetString("WSE801"));
			}
			return new SoapOutputChannel.SendDelegate(this.Send).BeginInvoke(message, callback, state);
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0001494E File Offset: 0x0001394E
		public virtual void EndSend(IAsyncResult result)
		{
			if (result == null)
			{
				throw new ArgumentNullException("result");
			}
			if (this.IsClosed)
			{
				throw new InvalidOperationException(SR.GetString("WSE801"));
			}
			((SoapOutputChannel.SendDelegate)((AsyncResult)result).AsyncDelegate).EndInvoke(result);
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x0001498C File Offset: 0x0001398C
		public virtual EndpointReference RemoteEndpoint
		{
			get
			{
				return this._endpoint;
			}
		}

		// Token: 0x06000519 RID: 1305
		public abstract void Send(SoapEnvelope message);

		// Token: 0x040004B4 RID: 1204
		private EndpointReference _endpoint;

		// Token: 0x020000A6 RID: 166
		// (Invoke) Token: 0x0600051B RID: 1307
		private delegate void SendDelegate(SoapEnvelope message);
	}
}
