using System;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000CC RID: 204
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	internal sealed class SocketEventSelectAsyncResult : AsyncResult
	{
		// Token: 0x06000651 RID: 1617 RVA: 0x0001A8F0 File Offset: 0x000198F0
		internal SocketEventSelectAsyncResult(Socket socket, SoapTcpSocketEvents events, AsyncCallback callback, object state)
			: base(callback, state)
		{
			this._socket = socket;
			this._waitHandle = new ManualResetEvent(false);
			if (SocketEventSelectAsyncResult.WSAEventSelect(this._socket.Handle, this._waitHandle.SafeWaitHandle, events) == 0)
			{
				lock (this)
				{
					this._registeredWaitHandle = ThreadPool.RegisterWaitForSingleObject(this._waitHandle, new WaitOrTimerCallback(this.OnSignalled), null, -1, true);
					return;
				}
			}
			base.Complete(true, new SocketException(SocketEventSelectAsyncResult.WSAGetLastError()));
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x0001A998 File Offset: 0x00019998
		internal SoapTcpSocketEvents Events
		{
			get
			{
				if (this._events == SoapTcpSocketEvents.NONE)
				{
					if (this._socket.Handle == this._invalidHandle)
					{
						this._events = SoapTcpSocketEvents.FD_CLOSE;
					}
					else
					{
						IntPtr intPtr = IntPtr.Zero;
						try
						{
							intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(SocketEventSelectAsyncResult.WSANETWORKEVENTS)));
							if (SocketEventSelectAsyncResult.WSAEnumNetworkEvents(this._socket.Handle, this._waitHandle.SafeWaitHandle, intPtr) == 0)
							{
								this._events = (SoapTcpSocketEvents)((SocketEventSelectAsyncResult.WSANETWORKEVENTS)Marshal.PtrToStructure(intPtr, typeof(SocketEventSelectAsyncResult.WSANETWORKEVENTS))).lNetworkEvents;
							}
							else
							{
								if (!(this._socket.Handle == this._invalidHandle))
								{
									int num = SocketEventSelectAsyncResult.WSAGetLastError();
									throw new SocketException(SocketEventSelectAsyncResult.WSAGetLastError());
								}
								this._events = SoapTcpSocketEvents.FD_CLOSE;
							}
						}
						finally
						{
							this._waitHandle.Close();
							this._waitHandle = null;
							if (intPtr != IntPtr.Zero)
							{
								Marshal.FreeHGlobal(intPtr);
							}
						}
					}
				}
				return this._events;
			}
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x0001AAA8 File Offset: 0x00019AA8
		private void OnSignalled(object state, bool timedOut)
		{
			lock (this)
			{
				this._registeredWaitHandle.Unregister(null);
				this._registeredWaitHandle = null;
			}
			if (timedOut)
			{
				base.Complete(false, new TimeoutException());
				return;
			}
			base.Complete(false);
		}

		// Token: 0x06000654 RID: 1620
		[DllImport("ws2_32")]
		private static extern int WSAEventSelect(IntPtr s, SafeWaitHandle hEventObject, SoapTcpSocketEvents lNetworkEvents);

		// Token: 0x06000655 RID: 1621
		[DllImport("ws2_32")]
		private static extern int WSAEnumNetworkEvents(IntPtr s, SafeWaitHandle hEventObject, IntPtr lpNetworkEvents);

		// Token: 0x06000656 RID: 1622
		[DllImport("ws2_32")]
		private static extern int WSAGetLastError();

		// Token: 0x0400051F RID: 1311
		private SoapTcpSocketEvents _events;

		// Token: 0x04000520 RID: 1312
		private Socket _socket;

		// Token: 0x04000521 RID: 1313
		private RegisteredWaitHandle _registeredWaitHandle;

		// Token: 0x04000522 RID: 1314
		private ManualResetEvent _waitHandle;

		// Token: 0x04000523 RID: 1315
		private IntPtr _invalidHandle = new IntPtr(-1);

		// Token: 0x020000CD RID: 205
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		private struct WSANETWORKEVENTS
		{
			// Token: 0x04000524 RID: 1316
			public int lNetworkEvents;

			// Token: 0x04000525 RID: 1317
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 9)]
			public int[] iErrorCode;
		}
	}
}
