using System;
using System.Collections;

namespace System.Runtime.Remoting.Channels.Tcp
{
	// Token: 0x0200003F RID: 63
	internal class TcpClientTransportSinkProvider : IClientChannelSinkProvider
	{
		// Token: 0x06000209 RID: 521 RVA: 0x0000A30B File Offset: 0x0000930B
		internal TcpClientTransportSinkProvider(IDictionary properties)
		{
			this._prop = properties;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000A31C File Offset: 0x0000931C
		public IClientChannelSink CreateSink(IChannelSender channel, string url, object remoteChannelData)
		{
			TcpClientTransportSink tcpClientTransportSink = new TcpClientTransportSink(url, (TcpClientChannel)channel);
			if (this._prop != null)
			{
				foreach (object obj in this._prop.Keys)
				{
					tcpClientTransportSink[obj] = this._prop[obj];
				}
			}
			return tcpClientTransportSink;
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600020B RID: 523 RVA: 0x0000A398 File Offset: 0x00009398
		// (set) Token: 0x0600020C RID: 524 RVA: 0x0000A39B File Offset: 0x0000939B
		public IClientChannelSinkProvider Next
		{
			get
			{
				return null;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x0400016A RID: 362
		private IDictionary _prop;
	}
}
