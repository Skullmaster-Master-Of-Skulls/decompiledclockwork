using System;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Util;

namespace System.Web.WebSockets
{
	/// <summary>Represents a real-time full-duplex connection between a web server and a client in an ASP.NET application.</summary>
	// Token: 0x020001B6 RID: 438
	public sealed class AspNetWebSocket : WebSocket, IAsyncAbortableWebSocket
	{
		// Token: 0x06001683 RID: 5763 RVA: 0x00047648 File Offset: 0x00045848
		internal AspNetWebSocket(IWebSocketPipe pipe, string subProtocol)
		{
			this._pipe = pipe;
			this._subProtocol = subProtocol;
			if (this._pipe == null)
			{
				this.Abort();
			}
		}

		/// <summary>Gets a status code that indicates why an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> object was closed.</summary>
		/// <returns>The status code.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The object was previously disposed.</exception>
		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06001684 RID: 5764 RVA: 0x0004769C File Offset: 0x0004589C
		public override WebSocketCloseStatus? CloseStatus
		{
			get
			{
				this.ThrowIfDisposed();
				WebSocketCloseStatus closeStatus = this._closeStatus;
				if (closeStatus == (WebSocketCloseStatus)(-1))
				{
					return null;
				}
				return new WebSocketCloseStatus?(closeStatus);
			}
		}

		/// <summary>Gets a status message that explains why an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> object was closed.</summary>
		/// <returns>The status message.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The object was previously disposed.</exception>
		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06001685 RID: 5765 RVA: 0x000476CA File Offset: 0x000458CA
		public override string CloseStatusDescription
		{
			get
			{
				this.ThrowIfDisposed();
				return this._closeStatusDescription;
			}
		}

		/// <summary>Gets a value that indicates the open or closed state of an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> object.</summary>
		/// <returns>The current state.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The object was previously disposed.</exception>
		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06001686 RID: 5766 RVA: 0x000476D8 File Offset: 0x000458D8
		public override WebSocketState State
		{
			get
			{
				this.ThrowIfDisposed();
				return this._state;
			}
		}

		/// <summary>Gets the name of an application-specific protocol that a remote client and a server can use to exchange data over an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> connection.</summary>
		/// <returns>The name of the protocol.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The object was previously disposed.</exception>
		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06001687 RID: 5767 RVA: 0x000476E6 File Offset: 0x000458E6
		public override string SubProtocol
		{
			get
			{
				this.ThrowIfDisposed();
				return this._subProtocol;
			}
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06001688 RID: 5768 RVA: 0x000476F4 File Offset: 0x000458F4
		internal CountdownTask PendingOperationCounter
		{
			get
			{
				return this._pendingOperationCounter;
			}
		}

		/// <summary>Cancels any pending I/O operations on the <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> object and sets the state of the object so that it cannot be used to start additional I/O operations.</summary>
		/// <exception cref="T:System.ObjectDisposedException">The object was previously disposed.</exception>
		// Token: 0x06001689 RID: 5769 RVA: 0x000476FC File Offset: 0x000458FC
		public override void Abort()
		{
			this.Abort(true, false);
		}

		// Token: 0x0600168A RID: 5770 RVA: 0x00047708 File Offset: 0x00045908
		private void Abort(bool throwIfDisposed, bool isDisposing = false)
		{
			object stateLockObj = this._stateLockObj;
			lock (stateLockObj)
			{
				if (throwIfDisposed)
				{
					this.ThrowIfDisposed();
				}
				try
				{
					if (WebSocket.IsStateTerminal(this._state))
					{
						return;
					}
					this._state = WebSocketState.Aborted;
				}
				finally
				{
					if (isDisposing)
					{
						this._disposed = true;
					}
				}
			}
			if (this._pipe != null)
			{
				this._pipe.CloseTcpConnection();
			}
		}

		// Token: 0x0600168B RID: 5771 RVA: 0x0004778C File Offset: 0x0004598C
		internal Task AbortAsync()
		{
			this.Abort(false, false);
			if (Interlocked.Exchange(ref this._abortAsyncCalled, 1) == 0)
			{
				this._pendingOperationCounter.MarkOperationCompleted();
			}
			return this._pendingOperationCounter.Task;
		}

		/// <summary>Sends an asynchronous message to a client to close the connection. If the server initiates the request to close the connection, the method waits for the client to acknowledge the request before it returns.</summary>
		/// <param name="closeStatus">The status code of the close operation.</param>
		/// <param name="statusDescription">The status message of the close operation.</param>
		/// <param name="cancellationToken">The object that cancels a pending operation.</param>
		/// <returns>A reference to the operation.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> object was previously disposed.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> object is in an aborted state.-or-Sending operations are unavailable.-or-Receiving operations are unavailable.</exception>
		// Token: 0x0600168C RID: 5772 RVA: 0x000477BA File Offset: 0x000459BA
		public override Task CloseAsync(WebSocketCloseStatus closeStatus, string statusDescription, CancellationToken cancellationToken)
		{
			return this.CloseAsyncImpl(closeStatus, statusDescription, cancellationToken, true)();
		}

		// Token: 0x0600168D RID: 5773 RVA: 0x000477CC File Offset: 0x000459CC
		private Func<Task> CloseAsyncImpl(WebSocketCloseStatus closeStatus, string statusDescription, CancellationToken cancellationToken, bool performValidation = true)
		{
			AspNetWebSocket.<>c__DisplayClass30_0 CS$<>8__locals1 = new AspNetWebSocket.<>c__DisplayClass30_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.sendCloseTaskFunc = null;
			CS$<>8__locals1.receiveCloseTaskFunc = null;
			if (performValidation)
			{
				AspNetWebSocket.ValidateCloseStatusCodeAndDescription(closeStatus, ref statusDescription);
			}
			object stateLockObj = this._stateLockObj;
			lock (stateLockObj)
			{
				if (performValidation)
				{
					this.ThrowIfDisposed();
					this.ThrowIfAborted();
					this.ThrowIfSendUnavailable(true);
					this.ThrowIfReceiveUnavailable(true);
				}
				if (this._sendState != AspNetWebSocket.ChannelState.Closed)
				{
					CS$<>8__locals1.sendCloseTaskFunc = this.CloseOutputAsyncImpl(closeStatus, statusDescription, cancellationToken, false);
				}
				if (this._receiveState != AspNetWebSocket.ChannelState.Closed)
				{
					ArraySegment<byte> arraySegment = new ArraySegment<byte>(new byte[123]);
					CS$<>8__locals1.receiveCloseTaskFunc = this.ReceiveAsyncImpl(arraySegment, cancellationToken, false);
				}
				if (CS$<>8__locals1.sendCloseTaskFunc == null && CS$<>8__locals1.receiveCloseTaskFunc == null)
				{
					return AspNetWebSocket._completedTaskFunc;
				}
			}
			return delegate
			{
				AspNetWebSocket.<>c__DisplayClass30_0.<<CloseAsyncImpl>b__0>d <<CloseAsyncImpl>b__0>d;
				<<CloseAsyncImpl>b__0>d.<>t__builder = AsyncTaskMethodBuilder.Create();
				<<CloseAsyncImpl>b__0>d.<>4__this = CS$<>8__locals1;
				<<CloseAsyncImpl>b__0>d.<>1__state = -1;
				<<CloseAsyncImpl>b__0>d.<>t__builder.Start<AspNetWebSocket.<>c__DisplayClass30_0.<<CloseAsyncImpl>b__0>d>(ref <<CloseAsyncImpl>b__0>d);
				return <<CloseAsyncImpl>b__0>d.<>t__builder.Task;
			};
		}

		/// <summary>Sends an asynchronous message to a client to close the connection. If the server initiates the request to close the connection, the method returns without waiting for a response.</summary>
		/// <param name="closeStatus">The status code of the close operation.</param>
		/// <param name="statusDescription">The status message of the close operation.</param>
		/// <param name="cancellationToken">The object that cancels a pending operation.</param>
		/// <returns>A reference to the operation.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The object was previously disposed.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> object is in an aborted state.-or-Sending operations are unavailable.</exception>
		// Token: 0x0600168E RID: 5774 RVA: 0x000478B4 File Offset: 0x00045AB4
		public override Task CloseOutputAsync(WebSocketCloseStatus closeStatus, string statusDescription, CancellationToken cancellationToken)
		{
			return this.CloseOutputAsyncImpl(closeStatus, statusDescription, cancellationToken, true)();
		}

		// Token: 0x0600168F RID: 5775 RVA: 0x000478C8 File Offset: 0x00045AC8
		private Func<Task> CloseOutputAsyncImpl(WebSocketCloseStatus closeStatus, string statusDescription, CancellationToken cancellationToken, bool performValidation = true)
		{
			AspNetWebSocket.<>c__DisplayClass32_0 CS$<>8__locals1 = new AspNetWebSocket.<>c__DisplayClass32_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.closeStatus = closeStatus;
			CS$<>8__locals1.statusDescription = statusDescription;
			CS$<>8__locals1.cancellationToken = cancellationToken;
			if (performValidation)
			{
				AspNetWebSocket.ValidateCloseStatusCodeAndDescription(CS$<>8__locals1.closeStatus, ref CS$<>8__locals1.statusDescription);
			}
			object stateLockObj = this._stateLockObj;
			lock (stateLockObj)
			{
				if (performValidation)
				{
					this.ThrowIfDisposed();
					this.ThrowIfAborted();
					this.ThrowIfSendUnavailable(true);
				}
				if (this._sendState == AspNetWebSocket.ChannelState.Closed)
				{
					return AspNetWebSocket._completedTaskFunc;
				}
				this._sendState = AspNetWebSocket.ChannelState.Busy;
				this._pendingOperationCounter.MarkOperationPending();
			}
			return delegate
			{
				AspNetWebSocket.<>c__DisplayClass32_0.<<CloseOutputAsyncImpl>b__0>d <<CloseOutputAsyncImpl>b__0>d;
				<<CloseOutputAsyncImpl>b__0>d.<>t__builder = AsyncTaskMethodBuilder.Create();
				<<CloseOutputAsyncImpl>b__0>d.<>4__this = CS$<>8__locals1;
				<<CloseOutputAsyncImpl>b__0>d.<>1__state = -1;
				<<CloseOutputAsyncImpl>b__0>d.<>t__builder.Start<AspNetWebSocket.<>c__DisplayClass32_0.<<CloseOutputAsyncImpl>b__0>d>(ref <<CloseOutputAsyncImpl>b__0>d);
				return <<CloseOutputAsyncImpl>b__0>d.<>t__builder.Task;
			};
		}

		/// <summary>Releases all resources used by an <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> object.</summary>
		// Token: 0x06001690 RID: 5776 RVA: 0x00047984 File Offset: 0x00045B84
		public override void Dispose()
		{
			throw new NotSupportedException(SR.GetString("AspNetWebSocket_DisposeNotSupported"));
		}

		// Token: 0x06001691 RID: 5777 RVA: 0x00047995 File Offset: 0x00045B95
		internal void DisposeInternal()
		{
			this.Abort(false, true);
		}

		/// <summary>Receives a single message fragment from a remote client.</summary>
		/// <param name="buffer">The array that contains the message data.</param>
		/// <param name="cancellationToken">The object that cancels a pending operation.</param>
		/// <returns>A reference to the task of receiving a message.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> object was previously disposed.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> object is in an aborted state.-or-Receiving operations are unavailable.</exception>
		// Token: 0x06001692 RID: 5778 RVA: 0x0004799F File Offset: 0x00045B9F
		public override Task<WebSocketReceiveResult> ReceiveAsync(ArraySegment<byte> buffer, CancellationToken cancellationToken)
		{
			return this.ReceiveAsyncImpl(buffer, cancellationToken, true)();
		}

		// Token: 0x06001693 RID: 5779 RVA: 0x000479B0 File Offset: 0x00045BB0
		private Func<Task<WebSocketReceiveResult>> ReceiveAsyncImpl(ArraySegment<byte> buffer, CancellationToken cancellationToken, bool performValidation = true)
		{
			AspNetWebSocket.<>c__DisplayClass36_0 CS$<>8__locals1 = new AspNetWebSocket.<>c__DisplayClass36_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.buffer = buffer;
			CS$<>8__locals1.cancellationToken = cancellationToken;
			object stateLockObj = this._stateLockObj;
			lock (stateLockObj)
			{
				if (performValidation)
				{
					this.ThrowIfDisposed();
					this.ThrowIfAborted();
					this.ThrowIfReceiveUnavailable(false);
				}
				this._receiveState = AspNetWebSocket.ChannelState.Busy;
				this._pendingOperationCounter.MarkOperationPending();
			}
			return delegate
			{
				AspNetWebSocket.<>c__DisplayClass36_0.<<ReceiveAsyncImpl>b__0>d <<ReceiveAsyncImpl>b__0>d;
				<<ReceiveAsyncImpl>b__0>d.<>t__builder = AsyncTaskMethodBuilder<WebSocketReceiveResult>.Create();
				<<ReceiveAsyncImpl>b__0>d.<>4__this = CS$<>8__locals1;
				<<ReceiveAsyncImpl>b__0>d.<>1__state = -1;
				<<ReceiveAsyncImpl>b__0>d.<>t__builder.Start<AspNetWebSocket.<>c__DisplayClass36_0.<<ReceiveAsyncImpl>b__0>d>(ref <<ReceiveAsyncImpl>b__0>d);
				return <<ReceiveAsyncImpl>b__0>d.<>t__builder.Task;
			};
		}

		/// <summary>Sends a single message fragment to a remote client.</summary>
		/// <param name="buffer">The array that contains the message data.</param>
		/// <param name="messageType">The message type.</param>
		/// <param name="endOfMessage">
		///       <see langword="true" /> to indicate that a fragment is the end of a complete message; otherwise, <see langword="false" />.</param>
		/// <param name="cancellationToken">The object that cancels a pending operation.</param>
		/// <returns>A reference to the task of sending a message.</returns>
		/// <exception cref="T:System.ObjectDisposedException">The <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> object is disposed.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Web.WebSockets.AspNetWebSocket" /> object is in an aborted state.-or-Sending operations are unavailable.</exception>
		// Token: 0x06001694 RID: 5780 RVA: 0x00047A3C File Offset: 0x00045C3C
		public override Task SendAsync(ArraySegment<byte> buffer, WebSocketMessageType messageType, bool endOfMessage, CancellationToken cancellationToken)
		{
			return this.SendAsyncImpl(buffer, messageType, endOfMessage, cancellationToken, true)();
		}

		// Token: 0x06001695 RID: 5781 RVA: 0x00047A50 File Offset: 0x00045C50
		private Func<Task> SendAsyncImpl(ArraySegment<byte> buffer, WebSocketMessageType messageType, bool endOfMessage, CancellationToken cancellationToken, bool performValidation = true)
		{
			AspNetWebSocket.<>c__DisplayClass38_0 CS$<>8__locals1 = new AspNetWebSocket.<>c__DisplayClass38_0();
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.buffer = buffer;
			CS$<>8__locals1.messageType = messageType;
			CS$<>8__locals1.endOfMessage = endOfMessage;
			CS$<>8__locals1.cancellationToken = cancellationToken;
			if (performValidation)
			{
				AspNetWebSocket.ValidateSendMessageType(CS$<>8__locals1.messageType);
			}
			object stateLockObj = this._stateLockObj;
			lock (stateLockObj)
			{
				if (performValidation)
				{
					this.ThrowIfDisposed();
					this.ThrowIfAborted();
					this.ThrowIfSendUnavailable(false);
				}
				this._sendState = AspNetWebSocket.ChannelState.Busy;
				this._pendingOperationCounter.MarkOperationPending();
			}
			return delegate
			{
				AspNetWebSocket.<>c__DisplayClass38_0.<<SendAsyncImpl>b__0>d <<SendAsyncImpl>b__0>d;
				<<SendAsyncImpl>b__0>d.<>t__builder = AsyncTaskMethodBuilder.Create();
				<<SendAsyncImpl>b__0>d.<>4__this = CS$<>8__locals1;
				<<SendAsyncImpl>b__0>d.<>1__state = -1;
				<<SendAsyncImpl>b__0>d.<>t__builder.Start<AspNetWebSocket.<>c__DisplayClass38_0.<<SendAsyncImpl>b__0>d>(ref <<SendAsyncImpl>b__0>d);
				return <<SendAsyncImpl>b__0>d.<>t__builder.Task;
			};
		}

		// Token: 0x06001696 RID: 5782 RVA: 0x00047AF8 File Offset: 0x00045CF8
		internal static void ValidateCloseStatusCodeAndDescription(WebSocketCloseStatus closeStatus, ref string statusDescription)
		{
			if (closeStatus < WebSocketCloseStatus.NormalClosure || closeStatus > (WebSocketCloseStatus)65535 || closeStatus == (WebSocketCloseStatus)1004 || closeStatus == (WebSocketCloseStatus)1006 || closeStatus == WebSocketCloseStatus.MandatoryExtension || closeStatus == (WebSocketCloseStatus)1015)
			{
				throw new ArgumentOutOfRangeException("closeStatus");
			}
			if (closeStatus == WebSocketCloseStatus.Empty)
			{
				if (statusDescription == string.Empty)
				{
					statusDescription = null;
				}
				if (statusDescription != null)
				{
					throw new ArgumentException(SR.GetString("AspNetWebSocket_CloseStatusEmptyButCloseDescriptionNonNull"), "statusDescription");
				}
			}
			else if (statusDescription != null)
			{
				int byteCount = Encoding.UTF8.GetByteCount(statusDescription);
				if (byteCount > 123)
				{
					throw new ArgumentException(SR.GetString("AspNetWebSocket_CloseDescriptionTooLong", new object[] { 123 }), "statusDescription");
				}
			}
			else
			{
				statusDescription = string.Empty;
			}
		}

		// Token: 0x06001697 RID: 5783 RVA: 0x00047BB4 File Offset: 0x00045DB4
		private static void ValidateSendMessageType(WebSocketMessageType messageType)
		{
			if (messageType <= WebSocketMessageType.Binary)
			{
				return;
			}
			throw new ArgumentException(SR.GetString("AspNetWebSocket_SendMessageTypeInvalid"), "messageType");
		}

		// Token: 0x06001698 RID: 5784 RVA: 0x00047BCF File Offset: 0x00045DCF
		private void ThrowIfDisposed()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
		}

		// Token: 0x06001699 RID: 5785 RVA: 0x00047BEA File Offset: 0x00045DEA
		private void ThrowIfAborted()
		{
			if (this._state == WebSocketState.Aborted)
			{
				throw new WebSocketException(WebSocketError.InvalidState);
			}
		}

		// Token: 0x0600169A RID: 5786 RVA: 0x00047C00 File Offset: 0x00045E00
		private void ThrowIfSendUnavailable(bool allowClosed = false)
		{
			AspNetWebSocket.ChannelState sendState = this._sendState;
			if (sendState == AspNetWebSocket.ChannelState.Busy)
			{
				throw new InvalidOperationException(SR.GetString("AspNetWebSocket_SendInProgress"));
			}
			if (sendState != AspNetWebSocket.ChannelState.Closed)
			{
				return;
			}
			if (!allowClosed)
			{
				throw new InvalidOperationException(SR.GetString("AspNetWebSocket_CloseAlreadySent"));
			}
		}

		// Token: 0x0600169B RID: 5787 RVA: 0x00047C40 File Offset: 0x00045E40
		private void ThrowIfReceiveUnavailable(bool allowClosed = false)
		{
			AspNetWebSocket.ChannelState receiveState = this._receiveState;
			if (receiveState == AspNetWebSocket.ChannelState.Busy)
			{
				throw new InvalidOperationException(SR.GetString("AspNetWebSocket_ReceiveInProgress"));
			}
			if (receiveState != AspNetWebSocket.ChannelState.Closed)
			{
				return;
			}
			if (!allowClosed)
			{
				throw new InvalidOperationException(SR.GetString("AspNetWebSocket_CloseAlreadyReceived"));
			}
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x00047C80 File Offset: 0x00045E80
		private async Task<T> DoWork<T>(Func<Task<T>> taskDelegate, CancellationToken cancellationToken)
		{
			IDisposable cancellationTokenRegistration = null;
			T t;
			try
			{
				try
				{
					if (cancellationToken.IsCancellationRequested)
					{
						t = default(T);
					}
					else
					{
						Task<T> task = taskDelegate();
						if (!task.IsCompleted && cancellationToken.CanBeCanceled)
						{
							cancellationTokenRegistration = cancellationToken.Register(delegate
							{
								this.Abort(false, false);
							});
						}
						T t2 = await task.ConfigureAwait(false);
						t = t2;
					}
				}
				finally
				{
					this._pendingOperationCounter.MarkOperationCompleted();
					if (cancellationTokenRegistration != null)
					{
						cancellationTokenRegistration.Dispose();
					}
					cancellationToken.ThrowIfCancellationRequested();
				}
			}
			catch
			{
				this.Abort(false, false);
				throw;
			}
			return t;
		}

		// Token: 0x0600169D RID: 5789 RVA: 0x00047CD4 File Offset: 0x00045ED4
		internal Task DoWork(Func<Task> taskDelegate, CancellationToken cancellationToken)
		{
			AspNetWebSocket.<>c__DisplayClass46_0 CS$<>8__locals1 = new AspNetWebSocket.<>c__DisplayClass46_0();
			CS$<>8__locals1.taskDelegate = taskDelegate;
			return this.DoWork<object>(delegate
			{
				AspNetWebSocket.<>c__DisplayClass46_0.<<DoWork>b__0>d <<DoWork>b__0>d;
				<<DoWork>b__0>d.<>t__builder = AsyncTaskMethodBuilder<object>.Create();
				<<DoWork>b__0>d.<>4__this = CS$<>8__locals1;
				<<DoWork>b__0>d.<>1__state = -1;
				<<DoWork>b__0>d.<>t__builder.Start<AspNetWebSocket.<>c__DisplayClass46_0.<<DoWork>b__0>d>(ref <<DoWork>b__0>d);
				return <<DoWork>b__0>d.<>t__builder.Task;
			}, cancellationToken);
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x00047D01 File Offset: 0x00045F01
		Task IAsyncAbortableWebSocket.AbortAsync()
		{
			return this.AbortAsync();
		}

		// Token: 0x040016A8 RID: 5800
		private const int _maxCloseMessageByteCount = 123;

		// Token: 0x040016A9 RID: 5801
		private static readonly Task _completedTask = Task.FromResult<object>(null);

		// Token: 0x040016AA RID: 5802
		private static readonly Func<Task> _completedTaskFunc = () => AspNetWebSocket._completedTask;

		// Token: 0x040016AB RID: 5803
		private const WebSocketCloseStatus CLOSE_STATUS_NOT_SET = (WebSocketCloseStatus)(-1);

		// Token: 0x040016AC RID: 5804
		private WebSocketCloseStatus _closeStatus = (WebSocketCloseStatus)(-1);

		// Token: 0x040016AD RID: 5805
		private string _closeStatusDescription;

		// Token: 0x040016AE RID: 5806
		private bool _disposed;

		// Token: 0x040016AF RID: 5807
		private readonly IWebSocketPipe _pipe;

		// Token: 0x040016B0 RID: 5808
		private readonly string _subProtocol;

		// Token: 0x040016B1 RID: 5809
		private int _abortAsyncCalled;

		// Token: 0x040016B2 RID: 5810
		private CountdownTask _pendingOperationCounter = new CountdownTask(1);

		// Token: 0x040016B3 RID: 5811
		internal AspNetWebSocket.ChannelState _receiveState;

		// Token: 0x040016B4 RID: 5812
		internal AspNetWebSocket.ChannelState _sendState;

		// Token: 0x040016B5 RID: 5813
		internal WebSocketState _state = WebSocketState.Open;

		// Token: 0x040016B6 RID: 5814
		private readonly object _stateLockObj = new object();

		// Token: 0x02000914 RID: 2324
		internal enum ChannelState
		{
			// Token: 0x04003731 RID: 14129
			Ready,
			// Token: 0x04003732 RID: 14130
			Busy,
			// Token: 0x04003733 RID: 14131
			Closed
		}
	}
}
