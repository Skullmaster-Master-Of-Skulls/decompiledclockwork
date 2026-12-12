using System;

namespace System.Net.Sockets
{
	// Token: 0x02000377 RID: 887
	internal class ConnectAsyncResult : ContextAwareResult
	{
		// Token: 0x06002118 RID: 8472 RVA: 0x0009ECDF File Offset: 0x0009CEDF
		internal ConnectAsyncResult(object myObject, EndPoint endPoint, object myState, AsyncCallback myCallBack)
			: base(myObject, myState, myCallBack)
		{
			this.m_EndPoint = endPoint;
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06002119 RID: 8473 RVA: 0x0009ECF2 File Offset: 0x0009CEF2
		internal EndPoint RemoteEndPoint
		{
			get
			{
				return this.m_EndPoint;
			}
		}

		// Token: 0x04001E4A RID: 7754
		private EndPoint m_EndPoint;
	}
}
