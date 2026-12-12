using System;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading.Tasks;
using System.Web.Util;

namespace System.Web.WebSockets
{
	// Token: 0x020001BE RID: 446
	[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
	internal sealed class WebSocketPipe : IWebSocketPipe
	{
		// Token: 0x06001703 RID: 5891 RVA: 0x000484AB File Offset: 0x000466AB
		internal WebSocketPipe(IUnmanagedWebSocketContext context, IPerfCounters perfCounters)
		{
			this._context = context;
			this._perfCounters = perfCounters;
		}

		// Token: 0x06001704 RID: 5892 RVA: 0x000484C4 File Offset: 0x000466C4
		public Task WriteFragmentAsync(ArraySegment<byte> buffer, bool isUtf8Encoded, bool isFinalFragment)
		{
			TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
			PinnedArraySegment<byte> pinnedBuffer = new PinnedArraySegment<byte>(buffer);
			WebSocketPipe.CompletionCallback completionCallback = delegate(int hrError, int cbIO, bool fUtf8Encoded, bool fFinalFragment, bool fClose)
			{
				try
				{
					WebSocketPipe.ThrowExceptionForHR(hrError);
					tcs.TrySetResult(null);
				}
				catch (Exception ex)
				{
					tcs.TrySetException(ex);
				}
				finally
				{
					pinnedBuffer.Dispose();
				}
			};
			IntPtr intPtr = GCUtil.RootObject(completionCallback);
			this._perfCounters.IncrementCounter(AppPerfCounter.REQUEST_BYTES_OUT_WEBSOCKETS, pinnedBuffer.Count);
			int count = pinnedBuffer.Count;
			bool flag;
			int num = this._context.WriteFragment(pinnedBuffer.Pointer, ref count, true, isUtf8Encoded, isFinalFragment, WebSocketPipe._asyncThunkAddress, intPtr, out flag);
			if (!flag)
			{
				WebSocketPipe.AsyncCallbackThunk(num, intPtr, count, isUtf8Encoded, isFinalFragment, false);
			}
			return tcs.Task;
		}

		// Token: 0x06001705 RID: 5893 RVA: 0x00048568 File Offset: 0x00046768
		public Task WriteCloseFragmentAsync(WebSocketCloseStatus closeStatus, string statusDescription)
		{
			TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
			WebSocketPipe.CompletionCallback completionCallback = delegate(int hrError, int cbIO, bool fUtf8Encoded, bool fFinalFragment, bool fClose)
			{
				try
				{
					WebSocketPipe.ThrowExceptionForHR(hrError);
					tcs.TrySetResult(null);
				}
				catch (Exception ex)
				{
					tcs.TrySetException(ex);
				}
			};
			IntPtr intPtr = GCUtil.RootObject(completionCallback);
			bool flag;
			int num = this._context.SendConnectionClose(true, (ushort)closeStatus, statusDescription, WebSocketPipe._asyncThunkAddress, intPtr, out flag);
			if (!flag)
			{
				WebSocketPipe.AsyncCallbackThunk(num, intPtr, 0, true, true, false);
			}
			return tcs.Task;
		}

		// Token: 0x06001706 RID: 5894 RVA: 0x000485D0 File Offset: 0x000467D0
		public Task<WebSocketReceiveResult> ReadFragmentAsync(ArraySegment<byte> buffer)
		{
			TaskCompletionSource<WebSocketReceiveResult> tcs = new TaskCompletionSource<WebSocketReceiveResult>();
			PinnedArraySegment<byte> pinnedBuffer = new PinnedArraySegment<byte>(buffer);
			WebSocketPipe.CompletionCallback completionCallback = delegate(int hrError, int cbIO, bool fUtf8Encoded, bool fFinalFragment, bool fClose)
			{
				try
				{
					WebSocketPipe.ThrowExceptionForHR(hrError);
					WebSocketCloseStatus? webSocketCloseStatus = null;
					string text = null;
					WebSocketMessageType webSocketMessageType = (fUtf8Encoded ? WebSocketMessageType.Text : WebSocketMessageType.Binary);
					if (fClose)
					{
						webSocketMessageType = WebSocketMessageType.Close;
						WebSocketCloseStatus webSocketCloseStatus2;
						this.GetCloseStatus(out webSocketCloseStatus2, out text);
						webSocketCloseStatus = new WebSocketCloseStatus?(webSocketCloseStatus2);
					}
					else
					{
						this._perfCounters.IncrementCounter(AppPerfCounter.REQUEST_BYTES_IN_WEBSOCKETS, cbIO);
					}
					tcs.TrySetResult(new WebSocketReceiveResult(cbIO, webSocketMessageType, fFinalFragment, webSocketCloseStatus, text));
				}
				catch (Exception ex)
				{
					tcs.TrySetException(ex);
				}
				finally
				{
					pinnedBuffer.Dispose();
				}
			};
			IntPtr intPtr = GCUtil.RootObject(completionCallback);
			int count = pinnedBuffer.Count;
			bool flag;
			bool flag2;
			bool flag3;
			bool flag4;
			int num = this._context.ReadFragment(pinnedBuffer.Pointer, ref count, true, out flag, out flag2, out flag3, WebSocketPipe._asyncThunkAddress, intPtr, out flag4);
			if (!flag4)
			{
				WebSocketPipe.AsyncCallbackThunk(num, intPtr, count, flag, flag2, flag3);
			}
			return tcs.Task;
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x00048668 File Offset: 0x00046868
		private unsafe void GetCloseStatus(out WebSocketCloseStatus closeStatus, out string closeStatusDescription)
		{
			ushort num;
			IntPtr zero;
			ushort num2;
			int closeStatus2 = this._context.GetCloseStatus(out num, out zero, out num2);
			if (closeStatus2 == -2147023728)
			{
				num = 0;
				zero = IntPtr.Zero;
			}
			else
			{
				WebSocketPipe.ThrowExceptionForHR(closeStatus2);
			}
			closeStatus = (WebSocketCloseStatus)num;
			if (zero != IntPtr.Zero)
			{
				closeStatusDescription = new string((char*)(void*)zero, 0, (int)num2);
				return;
			}
			closeStatusDescription = null;
		}

		// Token: 0x06001708 RID: 5896 RVA: 0x000486C2 File Offset: 0x000468C2
		public void CloseTcpConnection()
		{
			this._context.CloseTcpConnection();
		}

		// Token: 0x06001709 RID: 5897 RVA: 0x000486D0 File Offset: 0x000468D0
		private static void AsyncCallbackThunk(int hrError, IntPtr pvCompletionContext, int cbIO, bool fUtf8Encoded, bool fFinalFragment, bool fClose)
		{
			WebSocketPipe.CompletionCallback completionCallback = (WebSocketPipe.CompletionCallback)GCUtil.UnrootObject(pvCompletionContext);
			completionCallback(hrError, cbIO, fUtf8Encoded, fFinalFragment, fClose);
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x000486F6 File Offset: 0x000468F6
		private static void ThrowExceptionForHR(int hrError)
		{
			if (hrError < 0)
			{
				throw new WebSocketException(hrError);
			}
		}

		// Token: 0x040016C3 RID: 5827
		private static readonly WebSocketPipe.CompletionCallbackThunk _asyncThunk = new WebSocketPipe.CompletionCallbackThunk(WebSocketPipe.AsyncCallbackThunk);

		// Token: 0x040016C4 RID: 5828
		private static readonly IntPtr _asyncThunkAddress = Marshal.GetFunctionPointerForDelegate(WebSocketPipe._asyncThunk);

		// Token: 0x040016C5 RID: 5829
		private readonly IUnmanagedWebSocketContext _context;

		// Token: 0x040016C6 RID: 5830
		private readonly IPerfCounters _perfCounters;

		// Token: 0x0200091D RID: 2333
		// (Invoke) Token: 0x0600690C RID: 26892
		private delegate void CompletionCallback(int hrError, int cbIO, bool fUtf8Encoded, bool fFinalFragment, bool fClose);

		// Token: 0x0200091E RID: 2334
		// (Invoke) Token: 0x06006910 RID: 26896
		private delegate void CompletionCallbackThunk(int hrError, IntPtr pvCompletionContext, int cbIO, bool fUtf8Encoded, bool fFinalFragment, bool fClose);
	}
}
