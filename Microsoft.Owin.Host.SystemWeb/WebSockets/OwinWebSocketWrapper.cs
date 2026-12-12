using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;

namespace Microsoft.Owin.Host.SystemWeb.WebSockets
{
	// Token: 0x02000039 RID: 57
	internal class OwinWebSocketWrapper : IDisposable
	{
		// Token: 0x06000256 RID: 598 RVA: 0x0000C9B0 File Offset: 0x0000ABB0
		internal OwinWebSocketWrapper(WebSocketContext context)
		{
			this._trace = TraceFactory.Create("Microsoft.Owin.Host.SystemWeb.WebSockets.OwinWebSocketWrapper");
			this._context = context;
			this._cancellationTokenSource = new CancellationTokenSource();
			this._environment = new ConcurrentDictionary<string, object>();
			this._environment["websocket.SendAsync"] = new Func<ArraySegment<byte>, int, bool, CancellationToken, Task>(this.SendAsync);
			this._environment["websocket.ReceiveAsync"] = new Func<ArraySegment<byte>, CancellationToken, Task<Tuple<int, bool, int>>>(this.ReceiveAsync);
			this._environment["websocket.CloseAsync"] = new Func<int, string, CancellationToken, Task>(this.CloseAsync);
			this._environment["websocket.CallCancelled"] = this._cancellationTokenSource.Token;
			this._environment["websocket.Version"] = "1.0";
			this._environment[typeof(WebSocketContext).FullName] = this._context;
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000CA99 File Offset: 0x0000AC99
		internal IDictionary<string, object> Environment
		{
			get
			{
				return this._environment;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000258 RID: 600 RVA: 0x0000CAA1 File Offset: 0x0000ACA1
		private WebSocket WebSocket
		{
			get
			{
				return this._context.WebSocket;
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000CAAE File Offset: 0x0000ACAE
		internal Task SendAsync(ArraySegment<byte> buffer, int messageType, bool endOfMessage, CancellationToken cancel)
		{
			if (messageType == 8)
			{
				return this.RedirectSendToCloseAsync(buffer, cancel);
			}
			if (messageType == 9 || messageType == 10)
			{
				return Utils.CompletedTask;
			}
			return this.WebSocket.SendAsync(buffer, OwinWebSocketWrapper.OpCodeToEnum(messageType), endOfMessage, cancel);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000CC8C File Offset: 0x0000AE8C
		internal async Task<Tuple<int, bool, int>> ReceiveAsync(ArraySegment<byte> buffer, CancellationToken cancel)
		{
			WebSocketReceiveResult nativeResult = await this.WebSocket.ReceiveAsync(buffer, cancel).ConfigureAwait(false);
			if (nativeResult.MessageType == WebSocketMessageType.Close)
			{
				this._environment["websocket.ClientCloseStatus"] = (int)(nativeResult.CloseStatus ?? WebSocketCloseStatus.NormalClosure);
				this._environment["websocket.ClientCloseDescription"] = nativeResult.CloseStatusDescription ?? string.Empty;
			}
			return new Tuple<int, bool, int>(OwinWebSocketWrapper.EnumToOpCode(nativeResult.MessageType), nativeResult.EndOfMessage, nativeResult.Count);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000CCE2 File Offset: 0x0000AEE2
		internal Task CloseAsync(int status, string description, CancellationToken cancel)
		{
			return this.WebSocket.CloseOutputAsync((WebSocketCloseStatus)status, description, cancel);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000CCF4 File Offset: 0x0000AEF4
		private Task RedirectSendToCloseAsync(ArraySegment<byte> buffer, CancellationToken cancel)
		{
			if (buffer.Array == null || buffer.Count == 0)
			{
				return this.CloseAsync(1000, string.Empty, cancel);
			}
			if (buffer.Count >= 2)
			{
				int num = ((int)buffer.Array[buffer.Offset] << 8) | (int)buffer.Array[buffer.Offset + 1];
				string @string = Encoding.UTF8.GetString(buffer.Array, buffer.Offset + 2, buffer.Count - 2);
				return this.CloseAsync(num, @string, cancel);
			}
			throw new ArgumentOutOfRangeException("buffer");
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000CD8C File Offset: 0x0000AF8C
		private static WebSocketMessageType OpCodeToEnum(int messageType)
		{
			switch (messageType)
			{
			case 1:
				return WebSocketMessageType.Text;
			case 2:
				return WebSocketMessageType.Binary;
			default:
				if (messageType != 8)
				{
					throw new ArgumentOutOfRangeException("messageType", messageType, string.Empty);
				}
				return WebSocketMessageType.Close;
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000CDCC File Offset: 0x0000AFCC
		private static int EnumToOpCode(WebSocketMessageType webSocketMessageType)
		{
			switch (webSocketMessageType)
			{
			case WebSocketMessageType.Text:
				return 1;
			case WebSocketMessageType.Binary:
				return 2;
			case WebSocketMessageType.Close:
				return 8;
			default:
				throw new ArgumentOutOfRangeException("webSocketMessageType", webSocketMessageType, string.Empty);
			}
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000CE0C File Offset: 0x0000B00C
		internal void Cancel()
		{
			try
			{
				this._cancellationTokenSource.Cancel(false);
			}
			catch (ObjectDisposedException)
			{
			}
			catch (AggregateException ex)
			{
				this._trace.WriteError(Resources.Trace_WebSocketException, ex);
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000CE5C File Offset: 0x0000B05C
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000CE65 File Offset: 0x0000B065
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				this._cancellationTokenSource.Dispose();
			}
		}

		// Token: 0x040000E7 RID: 231
		private const string TraceName = "Microsoft.Owin.Host.SystemWeb.WebSockets.OwinWebSocketWrapper";

		// Token: 0x040000E8 RID: 232
		private readonly IDictionary<string, object> _environment;

		// Token: 0x040000E9 RID: 233
		private readonly CancellationTokenSource _cancellationTokenSource;

		// Token: 0x040000EA RID: 234
		private readonly WebSocketContext _context;

		// Token: 0x040000EB RID: 235
		private readonly ITrace _trace;
	}
}
