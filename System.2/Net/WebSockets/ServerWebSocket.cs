using System;
using System.IO;
using System.Runtime.InteropServices;

namespace System.Net.WebSockets
{
	// Token: 0x0200022E RID: 558
	internal sealed class ServerWebSocket : WebSocketBase
	{
		// Token: 0x0600149C RID: 5276 RVA: 0x0006C5DC File Offset: 0x0006A7DC
		public ServerWebSocket(Stream innerStream, string subProtocol, int receiveBufferSize, TimeSpan keepAliveInterval, ArraySegment<byte> internalBuffer)
			: base(innerStream, subProtocol, keepAliveInterval, WebSocketBuffer.CreateServerBuffer(internalBuffer, receiveBufferSize))
		{
			this.m_Properties = base.InternalBuffer.CreateProperties(false);
			this.m_SessionHandle = this.CreateWebSocketHandle();
			if (this.m_SessionHandle == null || this.m_SessionHandle.IsInvalid)
			{
				WebSocketHelpers.ThrowPlatformNotSupportedException_WSPC();
			}
			base.StartKeepAliveTimer();
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x0600149D RID: 5277 RVA: 0x0006C639 File Offset: 0x0006A839
		internal override SafeHandle SessionHandle
		{
			get
			{
				return this.m_SessionHandle;
			}
		}

		// Token: 0x0600149E RID: 5278 RVA: 0x0006C644 File Offset: 0x0006A844
		private SafeHandle CreateWebSocketHandle()
		{
			SafeWebSocketHandle safeWebSocketHandle;
			WebSocketProtocolComponent.WebSocketCreateServerHandle(this.m_Properties, this.m_Properties.Length, out safeWebSocketHandle);
			return safeWebSocketHandle;
		}

		// Token: 0x0400163A RID: 5690
		private readonly SafeHandle m_SessionHandle;

		// Token: 0x0400163B RID: 5691
		private readonly WebSocketProtocolComponent.Property[] m_Properties;
	}
}
